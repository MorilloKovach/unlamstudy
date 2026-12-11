import type { SaveUnitProposalRequest, UnitProposal } from '../types/api'
import { apiRequest } from './client'

/** Propuestas de unidades que el usuario autenticado creó para la materia. */
export function getMyUnitProposals(subjectId: string): Promise<UnitProposal[]> {
  return apiRequest<UnitProposal[]>(`/api/subjects/${subjectId}/unit-proposals/mine`, {
    auth: true,
  })
}

export function createUnitProposal(
  subjectId: string,
  request: SaveUnitProposalRequest,
): Promise<UnitProposal> {
  return apiRequest<UnitProposal>(`/api/subjects/${subjectId}/unit-proposals`, {
    method: 'POST',
    body: request,
    auth: true,
  })
}

export function updateUnitProposal(
  subjectId: string,
  proposalId: string,
  request: SaveUnitProposalRequest,
): Promise<UnitProposal> {
  return apiRequest<UnitProposal>(
    `/api/subjects/${subjectId}/unit-proposals/${proposalId}`,
    {
      method: 'PUT',
      body: request,
      auth: true,
    },
  )
}

/** Cancela y elimina una propuesta propia que todavía está pendiente. */
export function cancelUnitProposal(subjectId: string, proposalId: string): Promise<void> {
  return apiRequest<void>(`/api/subjects/${subjectId}/unit-proposals/${proposalId}`, {
    method: 'DELETE',
    auth: true,
  })
}
