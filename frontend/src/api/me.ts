import type { MyActivity, MySubmissions, UserProfile } from '../types/api'
import { apiRequest } from './client'

export function getProfile(): Promise<UserProfile> {
  return apiRequest<UserProfile>('/api/me', { auth: true })
}

export function updateProfile(fullName: string): Promise<UserProfile> {
  return apiRequest<UserProfile>('/api/me', {
    method: 'PUT',
    body: { fullName },
    auth: true,
  })
}

export function changePassword(currentPassword: string, newPassword: string): Promise<void> {
  return apiRequest<void>('/api/me/password', {
    method: 'PUT',
    body: { currentPassword, newPassword },
    auth: true,
  })
}

export function getMyActivity(): Promise<MyActivity> {
  return apiRequest<MyActivity>('/api/me/activity', { auth: true })
}

export function getMySubmissions(): Promise<MySubmissions> {
  return apiRequest<MySubmissions>('/api/me/submissions', { auth: true })
}
