import type { Subject, Unit } from '../types/api'
import { apiRequest } from './client'

/**
 * Lista las materias de un año. Envía el token si hay sesión iniciada, para que
 * cada materia llegue con `isMine` según lo que el alumno marcó.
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

/** Marca la materia como aprobada con la nota final indicada. */
export function markSubjectApproved(subjectId: string, grade: number): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/approval`, {
    method: 'PUT',
    body: { grade },
    auth: true,
  })
}

/** Quita la aprobación y la nota guardada de la materia. */
export function clearSubjectApproval(subjectId: string): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/approval`, {
    method: 'DELETE',
    auth: true,
  })
}
