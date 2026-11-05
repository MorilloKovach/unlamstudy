import type {
  CheckGuideAnswerRequest,
  CreateGuideRequest,
  GuideCheckResult,
  GuideCompletionResult,
  GuideDetail,
  GuideSource,
  GuideSummary,
  UpdateGuideRequest,
} from '../types/api'
import { apiRequest } from './client'

export function getGuidesBySubject(subjectId: string): Promise<GuideSummary[]> {
  return apiRequest<GuideSummary[]>(`/api/guides/subject/${subjectId}`)
}

export function getGuide(id: string): Promise<GuideDetail> {
  // Auth opcional: los moderadores pueden previsualizar guías aún no aprobadas.
  return apiRequest<GuideDetail>(`/api/guides/${id}`, { auth: 'optional' })
}

export function importGuide(body: CreateGuideRequest): Promise<GuideSummary> {
  return apiRequest<GuideSummary>('/api/guides', { method: 'POST', body, auth: true })
}

export function updateGuide(id: string, body: UpdateGuideRequest): Promise<GuideSummary> {
  return apiRequest<GuideSummary>(`/api/guides/${id}`, { method: 'PUT', body, auth: true })
}

export function getGuideSource(id: string): Promise<GuideSource> {
  return apiRequest<GuideSource>(`/api/guides/${id}/source`, { auth: true })
}

export function checkGuideAnswer(id: string, body: CheckGuideAnswerRequest): Promise<GuideCheckResult> {
  // Auth opcional por el mismo motivo: previsualización de guías pendientes por moderadores.
  return apiRequest<GuideCheckResult>(`/api/guides/${id}/check`, { method: 'POST', body, auth: 'optional' })
}

/** Persiste la guía completada con el resultado del alumno. */
export function recordGuideCompletion(
  id: string,
  correctAnswers: number,
  totalQuestions: number,
): Promise<GuideCompletionResult> {
  return apiRequest<GuideCompletionResult>(`/api/guides/${id}/completions`, {
    method: 'POST',
    body: { correctAnswers, totalQuestions },
    auth: true,
  })
}
