import type {
  SaveUnitProposalRequest,
  SubjectUnitOverview,
  UnitProposal,
  UnitProposalItem,
} from '../types/api'

/** Límites que también valida la API al recibir la propuesta. */
export const UNIT_TITLE_MAX_LENGTH = 200
export const UNIT_MAX_NUMBER = 999
export const UNIT_MAX_ITEMS = 100
export const UNIT_CHANGE_SUMMARY_MAX_LENGTH = 300

/** Fila editable del formulario de estructura de unidades. */
export interface UnitProposalDraft {
  key: string
  /** Unidad existente que se conserva, o `null` si la unidad es nueva. */
  existingUnitId: string | null
  unitNumber: string
  title: string
}

let draftSequence = 0

export function createDraftKey(): string {
  draftSequence += 1
  return `unit-draft-${draftSequence}`
}

export function createUnitDraft(unitNumber = 1): UnitProposalDraft {
  return {
    key: createDraftKey(),
    existingUnitId: null,
    unitNumber: String(unitNumber),
    title: '',
  }
}

/** Convierte las unidades publicadas en borradores iniciales, ordenados por número. */
export function buildDraftsFromUnits(units: SubjectUnitOverview[]): UnitProposalDraft[] {
  return [...units]
    .sort((left, right) => left.unitNumber - right.unitNumber)
    .map((unit) => ({
      key: createDraftKey(),
      existingUnitId: unit.id,
      unitNumber: String(unit.unitNumber),
      title: unit.title,
    }))
}

/** Convierte una propuesta pendiente en borradores para editarla. */
export function buildDraftsFromProposal(proposal: UnitProposal): UnitProposalDraft[] {
  return [...proposal.units]
    .sort((left, right) => left.unitNumber - right.unitNumber)
    .map((unit) => ({
      key: createDraftKey(),
      existingUnitId: unit.existingUnitId,
      unitNumber: String(unit.unitNumber),
      title: unit.title,
    }))
}

/** Siguiente número sugerido al agregar una fila. */
export function nextDraftNumber(drafts: UnitProposalDraft[]): number {
  const numbers = drafts
    .map((draft) => Number(draft.unitNumber.trim()))
    .filter((number) => Number.isInteger(number) && number > 0)

  return numbers.length === 0 ? 1 : Math.max(...numbers) + 1
}

export type UnitProposalValidation =
  | { ok: true; units: UnitProposalItem[] }
  | { ok: false; error: string }

/**
 * Valida los borradores con las mismas reglas que el dominio: al menos una unidad,
 * números enteros y únicos, títulos no vacíos y sin repetir, y referencias únicas
 * a unidades existentes. Devuelve los ítems listos para enviar a la API.
 */
export function validateUnitDrafts(drafts: UnitProposalDraft[]): UnitProposalValidation {
  if (drafts.length === 0) {
    return { ok: false, error: 'La propuesta debe incluir al menos una unidad.' }
  }

  if (drafts.length > UNIT_MAX_ITEMS) {
    return {
      ok: false,
      error: `La propuesta no puede incluir más de ${UNIT_MAX_ITEMS} unidades.`,
    }
  }

  const units: UnitProposalItem[] = []
  const usedNumbers = new Set<number>()
  const usedTitles = new Set<string>()
  const usedExistingIds = new Set<string>()

  for (const [index, draft] of drafts.entries()) {
    const label = `Unidad ${index + 1}`
    const numberText = draft.unitNumber.trim()

    if (!/^\d+$/.test(numberText)) {
      return {
        ok: false,
        error: `${label}: el número debe ser un entero entre 1 y ${UNIT_MAX_NUMBER}.`,
      }
    }

    const unitNumber = Number(numberText)

    if (unitNumber < 1 || unitNumber > UNIT_MAX_NUMBER) {
      return {
        ok: false,
        error: `${label}: el número debe estar entre 1 y ${UNIT_MAX_NUMBER}.`,
      }
    }

    if (usedNumbers.has(unitNumber)) {
      return { ok: false, error: `Hay más de una unidad con el número ${unitNumber}.` }
    }

    const title = draft.title.trim()

    if (title.length === 0) {
      return { ok: false, error: `${label}: el título es obligatorio.` }
    }

    if (title.length > UNIT_TITLE_MAX_LENGTH) {
      return {
        ok: false,
        error: `${label}: el título no puede superar los ${UNIT_TITLE_MAX_LENGTH} caracteres.`,
      }
    }

    const normalizedTitle = title.toLowerCase()

    if (usedTitles.has(normalizedTitle)) {
      return {
        ok: false,
        error: `Hay más de una unidad con el título “${title}”.`,
      }
    }

    if (draft.existingUnitId) {
      if (usedExistingIds.has(draft.existingUnitId)) {
        return {
          ok: false,
          error: 'No se puede referenciar dos veces la misma unidad existente.',
        }
      }

      usedExistingIds.add(draft.existingUnitId)
    }

    usedNumbers.add(unitNumber)
    usedTitles.add(normalizedTitle)
    units.push({
      existingUnitId: draft.existingUnitId,
      unitNumber,
      title,
    })
  }

  units.sort((left, right) => left.unitNumber - right.unitNumber)
  return { ok: true, units }
}

/** Arma el cuerpo que espera la API a partir de los borradores validados. */
export function buildUnitProposalRequest(
  units: UnitProposalItem[],
  changeSummary: string,
): SaveUnitProposalRequest {
  const trimmedSummary = changeSummary.trim()

  return {
    units,
    changeSummary: trimmedSummary === '' ? null : trimmedSummary,
  }
}

/**
 * Detecta un conflicto que la API resolvería con 409: una unidad omitida que
 * tiene apuntes se conserva y no puede ceder su número a otra unidad propuesta.
 */
export function findPreservedNumberConflict(
  drafts: UnitProposalDraft[],
  publishedUnits: SubjectUnitOverview[],
): string | null {
  const referencedIds = new Set(
    drafts
      .map((draft) => draft.existingUnitId)
      .filter((id): id is string => id !== null),
  )
  const preservedUnits = publishedUnits.filter(
    (unit) => unit.resourceCount > 0 && !referencedIds.has(unit.id),
  )

  for (const draft of drafts) {
    const number = Number(draft.unitNumber.trim())
    const preserved = preservedUnits.find((unit) => unit.unitNumber === number)

    if (preserved) {
      return (
        `La unidad ${preserved.unitNumber} (“${preserved.title}”) tiene apuntes y se ` +
        'conservará aunque no la incluyas. No podés usar ese número para otra unidad.'
      )
    }
  }

  return null
}
