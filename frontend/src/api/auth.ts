import type {
  AuthChallenge,
  AuthSession,
  LoginRequest,
  RegisterRequest,
  ResendOtpRequest,
  VerifyOtpRequest,
} from '../types/api'
import { apiRequest } from './client'

export function startRegistration(body: RegisterRequest): Promise<AuthChallenge> {
  return apiRequest<AuthChallenge>('/api/auth/register', { method: 'POST', body })
}

export function verifyRegistration(body: VerifyOtpRequest): Promise<AuthSession> {
  return apiRequest<AuthSession>('/api/auth/register/verify', { method: 'POST', body })
}

export function startLogin(body: LoginRequest): Promise<AuthChallenge> {
  return apiRequest<AuthChallenge>('/api/auth/login', { method: 'POST', body })
}

export function verifyLogin(body: VerifyOtpRequest): Promise<AuthSession> {
  return apiRequest<AuthSession>('/api/auth/login/verify', { method: 'POST', body })
}

export function resendOtp(body: ResendOtpRequest): Promise<AuthChallenge> {
  return apiRequest<AuthChallenge>('/api/auth/otp/resend', { method: 'POST', body })
}

export function getSession(): Promise<AuthSession> {
  return apiRequest<AuthSession>('/api/auth/session', { auth: true })
}

export function logoutRequest(): Promise<void> {
  return apiRequest<void>('/api/auth/logout', { method: 'POST', auth: true })
}
