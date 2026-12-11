import { describe, expect, it } from 'vitest'
import type { SubjectUnitOverview, UnitProposal } from '../types/api'
import {
  buildDraftsFromProposal,
  buildDraftsFromUnits,
  buildUnitProposalRequest,
  createUnitDraft,
  findPreservedNumberConflict,
  nextDraftNumber,
  validateUnitDrafts,
} from './unitProposals'

function publishedUnit(
  id: string,
  unitNumber: number,
  title: string,
  resourceCount = 0,
): SubjectUnitOverview {
  return { id, unitNumber, title, resourceCount }
}

describe('buildDraftsFromUnits', () => {
  it('ordena las unidades publicadas y conserva su Id', () => {
    const drafts = buildDraftsFromUnits([
      publishedUnit('unit-2', 2, 'Conjuntos'),
      publishedUnit('unit-1', 1, 'Lógica'),
    ])

    expect(drafts.map((draft) => draft.unitNumber)).toEqual(['1', '2'])
    expect(drafts.map((draft) => draft.existingUnitId)).toEqual(['unit-1', 'unit-2'])
    expect(drafts.map((draft) => draft.title)).toEqual(['Lógica', 'Conjuntos'])
    expect(new Set(drafts.map((draft) => draft.key)).size).toBe(2)
  })
})

describe('buildDraftsFromProposal', () => {
  it('convierte los ítems de una propuesta pendiente en borradores', () => {
    const proposal = {
      units: [
        { existingUnitId: 'unit-2', unitNumber: 3, title: 'Conjuntos y relaciones' },
        { existingUnitId: null, unitNumber: 1, title: 'Introducción' },
      ],
    } as UnitProposal

    const drafts = buildDraftsFromProposal(proposal)

    expect(drafts.map((draft) => draft.unitNumber)).toEqual(['1', '3'])
    expect(drafts[0].existingUnitId).toBeNull()
    expect(drafts[1].existingUnitId).toBe('unit-2')
  })
})

describe('nextDraftNumber', () => {
  it('sugiere uno cuando no hay borradores', () => {
    expect(nextDraftNumber([])).toBe(1)
  })

  it('toma el máximo número válido y suma uno', () => {
    const drafts = [
      { ...createUnitDraft(2), unitNumber: 'sin número' },
      createUnitDraft(7),
    ]

    expect(nextDraftNumber(drafts)).toBe(8)
  })
})

describe('validateUnitDrafts', () => {
  it('rechaza una propuesta vacía', () => {
    const result = validateUnitDrafts([])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('al menos una unidad')
  })

  it('acepta unidades válidas, ordena y recorta los títulos', () => {
    const result = validateUnitDrafts([
      { ...createUnitDraft(2), title: '  Conjuntos  ' },
      { ...createUnitDraft(1), title: 'Lógica' },
    ])

    expect(result.ok).toBe(true)
    if (result.ok) {
      expect(result.units).toEqual([
        { existingUnitId: null, unitNumber: 1, title: 'Lógica' },
        { existingUnitId: null, unitNumber: 2, title: 'Conjuntos' },
      ])
    }
  })

  it('rechaza números repetidos', () => {
    const result = validateUnitDrafts([
      { ...createUnitDraft(1), title: 'Lógica' },
      { ...createUnitDraft(1), title: 'Conjuntos' },
    ])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('número 1')
  })

  it('rechaza títulos repetidos sin distinguir mayúsculas', () => {
    const result = validateUnitDrafts([
      { ...createUnitDraft(1), title: 'Lógica' },
      { ...createUnitDraft(2), title: 'lógica' },
    ])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('título')
  })

  it.each(['', '0', '-1', '1.5', 'abc', '1000'])(
    'rechaza el número inválido %s',
    (unitNumber) => {
      const result = validateUnitDrafts([
        { key: 'draft', existingUnitId: null, unitNumber, title: 'Unidad' },
      ])

      expect(result.ok).toBe(false)
    },
  )

  it('rechaza títulos vacíos', () => {
    const result = validateUnitDrafts([{ ...createUnitDraft(1), title: '   ' }])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('título es obligatorio')
  })

  it('rechaza títulos demasiado largos', () => {
    const result = validateUnitDrafts([
      { ...createUnitDraft(1), title: 'x'.repeat(201) },
    ])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('200')
  })

  it('rechaza referencias repetidas a la misma unidad existente', () => {
    const result = validateUnitDrafts([
      { ...createUnitDraft(1), existingUnitId: 'unit-1', title: 'Lógica' },
      { ...createUnitDraft(2), existingUnitId: 'unit-1', title: 'Conjuntos' },
    ])

    expect(result.ok).toBe(false)
    if (!result.ok) expect(result.error).toContain('misma unidad existente')
  })
})

describe('buildUnitProposalRequest', () => {
  it('envía null cuando el resumen está vacío', () => {
    const request = buildUnitProposalRequest([], '   ')

    expect(request.changeSummary).toBeNull()
  })

  it('recorta el resumen', () => {
    const request = buildUnitProposalRequest([], '  Actualizo el temario  ')

    expect(request.changeSummary).toBe('Actualizo el temario')
  })
})

describe('findPreservedNumberConflict', () => {
  const published = [
    publishedUnit('unit-1', 1, 'Lógica', 2),
    publishedUnit('unit-2', 2, 'Conjuntos'),
  ]

  it('detecta cuando una unidad con apuntes se omite y otra ocupa su número', () => {
    const drafts = [{ ...createUnitDraft(1), title: 'Introducción' }]

    const error = findPreservedNumberConflict(drafts, published)

    expect(error).toContain('La unidad 1')
    expect(error).toContain('se conservará')
  })

  it('no reporta conflicto si la unidad con apuntes sigue en la propuesta', () => {
    const drafts = [
      { ...createUnitDraft(1), existingUnitId: 'unit-1', title: 'Lógica' },
    ]

    expect(findPreservedNumberConflict(drafts, published)).toBeNull()
  })

  it('no reporta conflicto si la unidad omitida no tiene apuntes', () => {
    const drafts = [{ ...createUnitDraft(2), title: 'Relaciones' }]

    expect(findPreservedNumberConflict(drafts, published)).toBeNull()
  })
})
