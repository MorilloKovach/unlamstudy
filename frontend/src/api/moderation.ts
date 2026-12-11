import type {
  ExamSummary,
  GuideSummary,
  NoteEditProposal,
  Resource,
  UnitProposal,
} from '../types/api'
import { apiRequest } from './client'

export function getPendingResources(): Promise<Resource[]> {
  return apiRequest<Resource[]>('/api/moderation/pending-resources', { auth: true })
}

export function approveResource(resourceId: string): Promise<Resource> {
  return apiRequest<Resource>(`/api/moderation/resources/${resourceId}/approve`, {
    method: 'PATCH',
    auth: true,
  })
}

export function rejectResource(resourceId: string, reason: string | null): Promise<Resource> {
  return apiRequest<Resource>(`/api/moderation/resources/${resourceId}/reject`, {
    method: 'PATCH',
    body: { reason },
    auth: true,
  })
}

export function getPendingNoteProposals(): Promise<NoteEditProposal[]> {
  return apiRequest<NoteEditProposal[]>('/api/moderation/pending-note-proposals', { auth: true })
}

export function approveNoteProposal(proposalId: string): Promise<NoteEditProposal> {
  return apiRequest<NoteEditProposal>(
    `/api/moderation/note-proposals/${proposalId}/approve`,
    { method: 'PATCH', auth: true },
  )
}

export function rejectNoteProposal(
  proposalId: string,
  reason: string | null,
): Promise<NoteEditProposal> {
  return apiRequest<NoteEditProposal>(
    `/api/moderation/note-proposals/${proposalId}/reject`,
    { method: 'PATCH', body: { reason }, auth: true },
  )
}

export function getPendingExams(): Promise<ExamSummary[]> {
  return apiRequest<ExamSummary[]>('/api/moderation/pending-exams', { auth: true })
}

export function approveExam(examId: string): Promise<ExamSummary> {
  return apiRequest<ExamSummary>(`/api/moderation/exams/${examId}/approve`, {
    method: 'PATCH',
    auth: true,
  })
}

export function rejectExam(examId: string, reason: string | null): Promise<ExamSummary> {
  return apiRequest<ExamSummary>(`/api/moderation/exams/${examId}/reject`, {
    method: 'PATCH',
    body: { reason },
    auth: true,
  })
}

export function getPendingGuides(): Promise<GuideSummary[]> {
  return apiRequest<GuideSummary[]>('/api/moderation/pending-guides', { auth: true })
}

export function approveGuide(guideId: string): Promise<GuideSummary> {
  return apiRequest<GuideSummary>(`/api/moderation/guides/${guideId}/approve`, {
    method: 'PATCH',
    auth: true,
  })
}

export function rejectGuide(guideId: string, reason: string | null): Promise<GuideSummary> {
  return apiRequest<GuideSummary>(`/api/moderation/guides/${guideId}/reject`, {
    method: 'PATCH',
    body: { reason },
    auth: true,
  })
}

export function getPendingUnitProposals(): Promise<UnitProposal[]> {
  return apiRequest<UnitProposal[]>('/api/moderation/pending-unit-proposals', { auth: true })
}

export function approveUnitProposal(proposalId: string): Promise<UnitProposal> {
  return apiRequest<UnitProposal>(`/api/moderation/unit-proposals/${proposalId}/approve`, {
    method: 'PATCH',
    auth: true,
  })
}

export function rejectUnitProposal(
  proposalId: string,
  reason: string | null,
): Promise<UnitProposal> {
  return apiRequest<UnitProposal>(`/api/moderation/unit-proposals/${proposalId}/reject`, {
    method: 'PATCH',
    body: { reason },
    auth: true,
  })
}
