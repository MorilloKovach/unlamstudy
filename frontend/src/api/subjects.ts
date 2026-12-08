import type { Subject, Unit } from '../types/api'
import { apiRequest } from './client'

/**
 * Lista todas las materias del plan. Envía la cookie de sesión si existe, para
 * que cada materia llegue con `isMine` o `isApproved` según el usuario.
 */
export function getAllSubjects(): Promise<Subject[]> {
  return apiRequest<Subject[]>('/api/subjects/all', { auth: 'optional' })
}

/**
 * Lista las materias de un año. Se mantiene para los selectores de importación
 * y otras pantallas que solo necesitan el plan de un año.
 */
export function getSubjectsByYear(year: number): Promise<Subject[]> {
  return apiRequest<Subject[]>(`/api/subjects?year=${year}`, { auth: 'optional' })
}

export function getSubjectUnits(subjectId: string): Promise<Unit[]> {
  return apiRequest<Unit[]>(`/api/subjects/${subjectId}/units`)
}

/** Agrega la materia a "Mis materias" del usuario autenticado. */
export function addMySubject(subjectId: string): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/mine`, { method: 'POST', auth: true })
}

/** Quita la materia de "Mis materias" del usuario autenticado. */
export function removeMySubject(subjectId: string): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/mine`, { method: 'DELETE', auth: true })
}

/**
 * Marca la materia como aprobada o actualiza su nota. La nota es opcional:
 * `null` deja la materia aprobada pero fuera del promedio.
 */
export function markSubjectApproved(subjectId: string, grade: number | null): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/approval`, {
    method: 'PUT',
    body: { grade },
    auth: true,
  })
}

/** Quita la aprobación; la materia queda libre y no pasa a "Mis materias". */
export function clearSubjectApproval(subjectId: string): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/approval`, {
    method: 'DELETE',
    auth: true,
  })
}
