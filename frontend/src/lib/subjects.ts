import type { ApprovedSubject, Subject } from '../types/api'

/** Notas enteras válidas para una materia aprobada. */
export const SUBJECT_GRADES = [4, 5, 6, 7, 8, 9, 10] as const

export const GRADE_ERROR = 'La nota debe ser un número entero entre 4 y 10.'

export interface SubjectGroups {
  /** Materias que el usuario está cursando actualmente. */
  inProgress: Subject[]
  /** Materias aprobadas, con o sin nota cargada. */
  approved: Subject[]
  /** Materias libres: ni en curso ni aprobadas. */
  catalog: Subject[]
}

/**
 * Separa las materias en grupos excluyentes. Si una materia llega con datos
 * contradictorios, la aprobación tiene prioridad para que nunca se mezcle con
 * "Mis materias".
 */
export function groupSubjects(subjects: Subject[]): SubjectGroups {
  const groups: SubjectGroups = { inProgress: [], approved: [], catalog: [] }

  for (const subject of subjects) {
    if (subject.isApproved) {
      groups.approved.push(subject)
    } else if (subject.isMine) {
      groups.inProgress.push(subject)
    } else {
      groups.catalog.push(subject)
    }
  }

  return groups
}

/** Filtra materias por nombre o código, sin distinguir mayúsculas ni espacios extremos. */
export function filterSubjects(subjects: Subject[], term: string): Subject[] {
  const normalized = term.trim().toLowerCase()
  if (!normalized) return subjects

  return subjects.filter(
    (subject) =>
      subject.name.toLowerCase().includes(normalized) ||
      subject.code.toLowerCase().includes(normalized),
  )
}

export type GradeParseResult =
  | { ok: true; grade: number | null }
  | { ok: false; error: string }

/**
 * Interpreta el valor de un selector de nota. El vacío significa "sin nota";
 * cualquier otro valor debe ser un entero entre 4 y 10.
 */
export function parseGradeInput(value: string): GradeParseResult {
  const normalized = value.trim()
  if (normalized === '') return { ok: true, grade: null }
  if (!/^\d+$/.test(normalized)) return { ok: false, error: GRADE_ERROR }

  const grade = Number(normalized)
  if (!Number.isInteger(grade) || grade < 4 || grade > 10) {
    return { ok: false, error: GRADE_ERROR }
  }

  return { ok: true, grade }
}

/** Promedio de notas cargadas, ignorando aprobadas sin nota. */
export function averageSubjectGrade(
  subjects: Array<Pick<ApprovedSubject, 'grade'>>,
): number | null {
  const grades = subjects
    .map((subject) => subject.grade)
    .filter((grade): grade is number => grade !== null)

  if (grades.length === 0) return null

  const average = grades.reduce((total, grade) => total + grade, 0) / grades.length
  return Math.round(average * 100) / 100
}

/** Actualiza la nota de una materia aprobada conservando el resto de sus datos. */
export function setApprovedSubjectGrade<T extends { subjectId: string; grade: number | null }>(
  subjects: T[],
  subjectId: string,
  grade: number | null,
): T[] {
  return subjects.map((subject) =>
    subject.subjectId === subjectId ? { ...subject, grade } : subject,
  )
}
