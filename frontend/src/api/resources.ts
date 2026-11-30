import type {
  CreateNoteEditProposalRequest,
  CreateNoteRequest,
  CreateResourceRequest,
  NoteEditProposal,
  Resource,
} from '../types/api'
import { apiRequest } from './client'

/** Flujo heredado de enlaces externos. La interfaz nueva prioriza los apuntes Markdown. */
export function createResource(body: CreateResourceRequest): Promise<Resource> {
  return apiRequest<Resource>('/api/resources', { method: 'POST', body, auth: true })
}

/** Crea un apunte Markdown. Queda pendiente hasta que un moderador lo apruebe. */
export function createNote(body: CreateNoteRequest): Promise<Resource> {
  return apiRequest<Resource>('/api/resources/notes', { method: 'POST', body, auth: true })
}

export function getApprovedResourcesByUnit(unitId: string): Promise<Resource[]> {
  return apiRequest<Resource[]>(`/api/resources/unit/${unitId}`)
}

/** Devuelve un apunte aprobado con su contenido para precargar el editor. */
export function getApprovedNote(noteId: string): Promise<Resource> {
  return apiRequest<Resource>(`/api/resources/${noteId}`)
}

/** Propone una edición sobre un apunte aprobado. No modifica el apunte publicado. */
export function createNoteEditProposal(
  noteId: string,
  body: CreateNoteEditProposalRequest,
): Promise<NoteEditProposal> {
  return apiRequest<NoteEditProposal>(`/api/resources/${noteId}/proposals`, {
    method: 'POST',
    body,
    auth: true,
  })
}
