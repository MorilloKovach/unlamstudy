import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { AuthShell } from '../components/auth/AuthShell'
import { OtpForm } from '../components/auth/OtpForm'
import { PasswordInput } from '../components/PasswordInput'
import type { AuthChallenge } from '../types/api'

export function LoginPage() {
  const { startLogin, verifyLogin, resendOtp } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [step, setStep] = useState<'credentials' | 'code'>('credentials')
  const [challenge, setChallenge] = useState<AuthChallenge | null>(null)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [code, setCode] = useState('')
  const [cooldown, setCooldown] = useState(0)
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const [resending, setResending] = useState(false)

  const from = (location.state as { from?: string } | null)?.from ?? '/dashboard'

  useEffect(() => {
    if (cooldown <= 0) return

    const timer = window.setInterval(() => {
      setCooldown((current) => Math.max(0, current - 1))
    }, 1000)

    return () => window.clearInterval(timer)
  }, [cooldown])

  const handleCredentials = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    setLoading(true)
    try {
      const result = await startLogin({ email: email.trim(), password })
      if (result.kind === 'session') {
        navigate(from, { replace: true })
        return
      }

      setChallenge(result.challenge)
      setCode('')
      setCooldown(result.challenge.resendAfterSeconds)
      setStep('code')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo iniciar sesión.')
    } finally {
      setLoading(false)
    }
  }

  const handleVerify = async (event: FormEvent) => {
    event.preventDefault()
    if (!challenge) return

    setError(null)
    setLoading(true)
    try {
      await verifyLogin({ challengeId: challenge.challengeId, code })
      navigate(from, { replace: true })
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo verificar el código.')
    } finally {
      setLoading(false)
    }
  }

  const handleResend = async () => {
    if (!challenge) return

    setError(null)
    setResending(true)
    try {
      const next = await resendOtp({ challengeId: challenge.challengeId })
      setChallenge(next)
      setCooldown(next.resendAfterSeconds)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo reenviar el código.')
      if (err instanceof ApiError && err.retryAfterSeconds) {
        setCooldown(err.retryAfterSeconds)
      }
    } finally {
      setResending(false)
    }
  }

  const handleBack = () => {
    setStep('credentials')
    setChallenge(null)
    setCode('')
    setCooldown(0)
    setError(null)
  }

  const isCodeStep = step === 'code' && challenge !== null

  return (
    <AuthShell
      eyebrow={isCodeStep ? 'Verificación en dos pasos' : 'Bienvenido de nuevo'}
      title={isCodeStep ? 'Ingresá tu código' : 'Iniciar sesión'}
      subtitle={
        isCodeStep
          ? 'Para cuidar tu cuenta, cada tanto confirmamos que sos vos con un código enviado a tu correo institucional.'
          : 'Accedé con tu cuenta institucional. Solo te pediremos un código cuando haya pasado un mes desde la última verificación.'
      }
      footer={
        <>
          ¿No tenés cuenta?{' '}
          <Link to="/register" className="font-semibold text-brand-700 hover:underline">
            Registrate gratis
          </Link>
        </>
      }
    >
      {isCodeStep ? (
        <OtpForm
          email={challenge.email}
          code={code}
          onCodeChange={setCode}
          onSubmit={handleVerify}
          onResend={handleResend}
          onBack={handleBack}
          loading={loading}
          resending={resending}
          cooldown={cooldown}
          error={error}
          expiresAt={challenge.expiresAt}
          submitLabel="Ingresar"
        />
      ) : (
        <form onSubmit={handleCredentials} className="space-y-4">
          {error && <Alert variant="error">{error}</Alert>}

          <div>
            <label htmlFor="email" className="label">
              Email institucional
            </label>
            <input
              id="email"
              type="email"
              autoComplete="email"
              required
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              placeholder="nombre.apellido@alumno.unlam.edu.ar"
              className="input"
            />
          </div>

          <div>
            <label htmlFor="password" className="label">
              Contraseña
            </label>
            <PasswordInput
              id="password"
              autoComplete="current-password"
              required
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Tu contraseña"
              className="input pr-11"
            />
          </div>

          <button type="submit" disabled={loading} className="btn btn-primary w-full">
            {loading ? 'Ingresando…' : 'Ingresar'}
          </button>

          <p className="text-center text-xs leading-relaxed text-slate-400">
            Usá el email que te asignó la universidad. Si te pedimos un código, vence a los 10 minutos.
          </p>
        </form>
      )}
    </AuthShell>
  )
}
