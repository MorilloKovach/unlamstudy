import { useCallback, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import {
  getSession,
  logoutRequest,
  resendOtp as resendOtpRequest,
  startLogin as startLoginRequest,
  startRegistration as startRegistrationRequest,
  verifyLogin as verifyLoginRequest,
  verifyRegistration as verifyRegistrationRequest,
} from '../api/auth'
import { setCsrfToken } from '../api/client'
import { getProfile } from '../api/me'
import type {
  AuthChallenge,
  AuthUser,
  LoginRequest,
  LoginStartResult,
  RegisterRequest,
  ResendOtpRequest,
  UserProfile,
  VerifyOtpRequest,
} from '../types/api'
import { AuthContext } from './authContext'
import type { AuthContextValue } from './authContext'

function mergeProfile(current: AuthUser | null, profile: UserProfile): AuthUser | null {
  if (!current) return current

  return {
    ...current,
    fullName: profile.fullName,
    role: profile.role,
    reputationPoints: profile.reputationPoints,
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null)
  const [isLoading, setIsLoading] = useState(true)

  const applySession = useCallback((session: { user: AuthUser; csrfToken: string }) => {
    setCsrfToken(session.csrfToken)
    setUser(session.user)
  }, [])

  const startLogin = useCallback(
    async (request: LoginRequest): Promise<LoginStartResult> => {
      const result = await startLoginRequest(request)
      if (result.kind === 'session') {
        applySession(result.session)
      }
      return result
    },
    [applySession],
  )

  const verifyLogin = useCallback(
    async (request: VerifyOtpRequest) => {
      const session = await verifyLoginRequest(request)
      applySession(session)
    },
    [applySession],
  )

  const startRegistration = useCallback(async (request: RegisterRequest): Promise<AuthChallenge> => {
    return startRegistrationRequest(request)
  }, [])

  const verifyRegistration = useCallback(
    async (request: VerifyOtpRequest) => {
      const session = await verifyRegistrationRequest(request)
      applySession(session)
    },
    [applySession],
  )

  const resendOtp = useCallback(async (request: ResendOtpRequest): Promise<AuthChallenge> => {
    return resendOtpRequest(request)
  }, [])

  const logout = useCallback(async () => {
    try {
      await logoutRequest()
    } catch {
      // Aunque la API no responda, la sesión local debe cerrarse.
    } finally {
      setCsrfToken(null)
      setUser(null)
    }
  }, [])

  const refreshProfile = useCallback(async () => {
    const profile = await getProfile()
    setUser((current) => mergeProfile(current, profile))
  }, [])

  // Al cargar la app se consulta la cookie HttpOnly; nunca se confía en localStorage.
  useEffect(() => {
    let active = true

    getSession()
      .then((session) => {
        if (active) applySession(session)
      })
      .catch(() => {
        if (active) {
          setCsrfToken(null)
          setUser(null)
        }
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })

    return () => {
      active = false
    }
  }, [applySession])

  useEffect(() => {
    const handleUnauthorized = () => {
      setCsrfToken(null)
      setUser(null)
    }

    window.addEventListener('unlamstudy:unauthorized', handleUnauthorized)
    return () => window.removeEventListener('unlamstudy:unauthorized', handleUnauthorized)
  }, [])

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      isAuthenticated: user !== null,
      isModerator: user?.role === 'Moderator' || user?.role === 'Admin',
      isLoading,
      startLogin,
      verifyLogin,
      startRegistration,
      verifyRegistration,
      resendOtp,
      logout,
      refreshProfile,
    }),
    [
      user,
      isLoading,
      startLogin,
      verifyLogin,
      startRegistration,
      verifyRegistration,
      resendOtp,
      logout,
      refreshProfile,
    ],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
