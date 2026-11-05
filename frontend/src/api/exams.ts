import type {
  CreateExamRequest,
  ExamAttemptResult,
  ExamDetail,
  ExamGradeResponse,
  ExamSummary,
  GradeExamRequest,
} from '../types/api'
import { apiRequest } from './client'

export function getExamsBySubject(subjectId: string): Promise<ExamSummary[]> {
  return apiRequest<ExamSummary[]>(`/api/exams/subject/${subjectId}`)
}

export function getExam(id: string): Promise<ExamDetail> {
  return apiRequest<ExamDetail>(`/api/exams/${id}`)
}

export function importExam(body: CreateExamRequest): Promise<ExamSummary> {
  return apiRequest<ExamSummary>('/api/exams', { method: 'POST', body, auth: true })
}

export function gradeExam(body: GradeExamRequest): Promise<ExamGradeResponse> {
  return apiRequest<ExamGradeResponse>('/api/exams/grade', { method: 'POST', body })
}

/** Registra un intento corregido para el progreso del alumno. */
export function recordExamAttempt(
  examId: string,
  body: GradeExamRequest,
): Promise<ExamAttemptResult> {
  return apiRequest<ExamAttemptResult>(`/api/exams/${examId}/attempts`, {
    method: 'POST',
    body,
    auth: true,
  })
}
