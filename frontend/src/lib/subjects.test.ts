import { describe, expect, it } from 'vitest'
import type { ApprovedSubject, Subject } from '../types/api'
import {
  averageSubjectGrade,
  filterSubjects,
  groupSubjects,
  parseGradeInput,
  setApprovedSubjectGrade,
} from './subjects'

function buildSubject(overrides: Partial<Subject> & Pick<Subject, 'id'>): Subject {
  return {
    name: `Materia ${overrides.id}`,
    code: '03621',
    year: 1,
    units: [],
    isMine: false,
    isApproved: false,
    grade: null,
    ...overrides,
  }
}

function buildApproved(
  overrides: Partial<ApprovedSubject> & Pick<ApprovedSubject, 'subjectId'>,
): ApprovedSubject {
  return {
    name: `Materia ${overrides.subjectId}`,
    code: '03621',
    year: 1,
    grade: null,
    approvedAt: '2026-12-01T12:00:00Z',
    ...overrides,
  }
}

describe('groupSubjects', () => {
  it('separa en curso, aprobadas y catálogo sin mezclar aprobadas en Mis materias', () => {
    const groups = groupSubjects([
      buildSubject({ id: 'curso', isMine: true }),
      buildSubject({ id: 'aprobada', isApproved: true, grade: 8 }),
      buildSubject({ id: 'aprobada-sin-nota', isApproved: true }),
      buildSubject({ id: 'libre' }),
      buildSubject({ id: 'contradictoria', isMine: true, isApproved: true, grade: 9 }),
    ])

    expect(groups.inProgress.map((subject) => subject.id)).toEqual(['curso'])
    expect(groups.approved.map((subject) => subject.id)).toEqual([
      'aprobada',
      'aprobada-sin-nota',
      'contradictoria',
    ])
    expect(groups.catalog.map((subject) => subject.id)).toEqual(['libre'])
  })

  it('mantiene las materias de un solo estado en el grupo que corresponde', () => {
    const groups = groupSubjects([
      buildSubject({ id: 'libre', year: 2 }),
      buildSubject({ id: 'curso', isMine: true, year: 3 }),
    ])

    expect(groups.inProgress).toHaveLength(1)
    expect(groups.approved).toHaveLength(0)
    expect(groups.catalog[0]?.year).toBe(2)
  })
})

describe('filterSubjects', () => {
  const subjects = [
    buildSubject({ id: 'analisis', name: 'Análisis Matemático I', code: '03622' }),
    buildSubject({ id: 'programacion', name: 'Programación Inicial', code: '03623' }),
  ]

  it('filtra por nombre sin distinguir mayúsculas ni espacios extremos', () => {
    const result = filterSubjects(subjects, '  análisis  ')

    expect(result.map((subject) => subject.id)).toEqual(['analisis'])
  })

  it('filtra por código', () => {
    const result = filterSubjects(subjects, '03623')

    expect(result.map((subject) => subject.id)).toEqual(['programacion'])
  })

  it('devuelve todas las materias cuando el término está vacío', () => {
    expect(filterSubjects(subjects, '   ')).toBe(subjects)
  })
})

describe('parseGradeInput', () => {
  const validCases: Array<[string, number | null]> = [
    ['', null],
    ['   ', null],
    ['4', 4],
    ['7', 7],
    ['10', 10],
  ]

  for (const [value, expected] of validCases) {
    it(`acepta el valor "${value}"`, () => {
      expect(parseGradeInput(value)).toEqual({ ok: true, grade: expected })
    })
  }

  for (const value of ['3', '11', '0', '8.5', '4,5', 'abc', '-4']) {
    it(`rechaza la nota "${value}"`, () => {
      const result = parseGradeInput(value)

      expect(result.ok).toBe(false)
      if (!result.ok) {
        expect(result.error).toContain('4 y 10')
      }
    })
  }
})

describe('averageSubjectGrade', () => {
  it('ignora las materias aprobadas sin nota', () => {
    const subjects = [
      buildApproved({ subjectId: 'uno', grade: 8 }),
      buildApproved({ subjectId: 'dos', grade: null }),
      buildApproved({ subjectId: 'tres', grade: 9 }),
    ]

    expect(averageSubjectGrade(subjects)).toBe(8.5)
  })

  it('devuelve null cuando no hay notas cargadas', () => {
    expect(
      averageSubjectGrade([
        buildApproved({ subjectId: 'uno' }),
        buildApproved({ subjectId: 'dos' }),
      ]),
    ).toBeNull()
    expect(averageSubjectGrade([])).toBeNull()
  })

  it('redondea el promedio a dos decimales', () => {
    expect(
      averageSubjectGrade([
        buildApproved({ subjectId: 'uno', grade: 8 }),
        buildApproved({ subjectId: 'dos', grade: 8 }),
        buildApproved({ subjectId: 'tres', grade: 9 }),
      ]),
    ).toBe(8.33)
  })
})

describe('setApprovedSubjectGrade', () => {
  it('edita la nota sin desaprobar ni modificar la fecha de aprobación', () => {
    const approvedAt = '2026-11-15T10:30:00Z'
    const subjects = [
      buildApproved({ subjectId: 'uno', grade: null, approvedAt }),
      buildApproved({ subjectId: 'dos', grade: 7 }),
    ]

    const updated = setApprovedSubjectGrade(subjects, 'uno', 10)

    expect(updated[0]).toMatchObject({ subjectId: 'uno', grade: 10, approvedAt })
    expect(updated[1]).toBe(subjects[1])
    expect(subjects[0]?.grade).toBeNull()
  })

  it('permite volver a dejar una materia aprobada sin nota', () => {
    const subjects = [buildApproved({ subjectId: 'uno', grade: 9 })]

    const updated = setApprovedSubjectGrade(subjects, 'uno', null)

    expect(updated[0]?.grade).toBeNull()
  })
})
