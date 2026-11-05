import type {
  LeaderboardEntry,
  PlatformStats,
  SearchResults,
  SubjectOverview,
} from '../types/api'
import { apiRequest } from './client'

export function getPlatformStats(): Promise<PlatformStats> {
  return apiRequest<PlatformStats>('/api/discovery/stats')
}

export function getLeaderboard(take = 10): Promise<LeaderboardEntry[]> {
  return apiRequest<LeaderboardEntry[]>(`/api/discovery/leaderboard?take=${take}`)
}

export function searchAll(query: string, limit = 6): Promise<SearchResults> {
  const params = new URLSearchParams({ q: query, limit: String(limit) })
  return apiRequest<SearchResults>(`/api/discovery/search?${params.toString()}`)
}

export function getSubjectOverview(subjectId: string): Promise<SubjectOverview> {
  return apiRequest<SubjectOverview>(`/api/subjects/${subjectId}/overview`, { auth: 'optional' })
}
