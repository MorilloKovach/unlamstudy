import type { CreateResourceRequest, Resource } from '../types/api'
import { apiRequest } from './client'

export function createResource(body: CreateResourceRequest): Promise<Resource> {
  return apiRequest<Resource>('/api/resources', { method: 'POST', body, auth: true })
}

export function getApprovedResourcesByUnit(unitId: string): Promise<Resource[]> {
  return apiRequest<Resource[]>(`/api/resources/unit/${unitId}`)
}
