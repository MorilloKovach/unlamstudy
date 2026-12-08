import { createContext, useContext } from 'react'
import type {
  AuthChallenge,
  AuthUser,
  LoginRequest,
  LoginStartResult,
  RegisterRequest,
  ResendOtpRequest,
  VerifyOtpRequest,
} from '../types/api'

export interface AuthContextValue {
  user: AuthUser | null
  isAuthenticated: boolean
  isModerator: boolean
  /** true mientras se consulta la cookie de sesión al cargar la aplicación. */
  isLoading: boolean
  startLogin: (request: LoginRequest) => Promise<LoginStartResult>
  verifyLogin: (request: VerifyOtpRequest) => Promise<void>
  startRegistration: (request: RegisterRequest) => Promise<AuthChallenge>
  verifyRegistration: (request: VerifyOtpRequest) => Promise<void>
  resendOtp: (request: ResendOtpRequest) => Promise<AuthChallenge>
  logout: () => Promise<void>
  /** Vuelve a consultar el perfil para actualizar nombre y reputación. */
  refreshProfile: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined)

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth debe usarse dentro de <AuthProvider>.')
  }
  return context
}
