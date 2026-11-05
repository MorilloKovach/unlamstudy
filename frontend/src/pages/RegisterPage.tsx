import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { AuthShell } from '../components/auth/AuthShell'
import { OtpForm } from '../components/auth/OtpForm'
import { PasswordInput } from '../components/PasswordInput'
import type { AuthChallenge } from '../types/api'

export function RegisterPage() {
  const { startRegistration, verifyRegistration, resendOtp } = useAuth()
  const navigate = useNavigate()
  const [step, setStep] = useState<'credentials' | 'code'>('credentials')
  const [challenge, setChallenge] = useState<AuthChallenge | null>(null)
  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [code, setCode] = useState('')
  const [cooldown, setCooldown] = useState(0)
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const [resending, setResending] = useState(false)

  useEffect(() => {
    if (cooldown <= 0) return

    const timer = window.setInterval(() => {
      setCooldown((current) => Math.max(0, current - 1))
    }, 1000)

    return () => window.clearInterval(timer)
  }, [cooldown])

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)

    if (!email.trim().toLowerCase().endsWith('@alumno.unlam.edu.ar')) {
      setError('El email debe pertenecer al dominio @alumno.unlam.edu.ar.')
      return
    }

    setLoading(true)
    try {
      const next = await startRegistration({
        email: email.trim(),
        password,
        fullName: fullName.trim(),
      })
      setChallenge(next)
      setCode('')
      setCooldown(next.resendAfterSeconds)
      setStep('code')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo completar el registro.')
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
      await verifyRegistration({ challengeId: challenge.challengeId, code })
      navigate('/dashboard', { replace: true })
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
      eyebrow={isCodeStep ? 'Verificación de correo' : 'Creá tu cuenta'}
      title={isCodeStep ? 'Confirmá tu correo' : 'Sumate a UNLaM Study'}
      subtitle={
        isCodeStep
          ? 'Enviamos un código al correo institucional para confirmar que la cuenta es tuya.'
          : 'Solo se aceptan emails institucionales de alumnos de la UNLaM.'
      }
      footer={
        <>
          ¿Ya tenés cuenta?{' '}
          <Link to="/login" className="font-semibold text-brand-700 hover:underline">
            Iniciá sesión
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
          submitLabel="Crear cuenta"
        />
      ) : (
        <form onSubmit={handleSubmit} className="space-y-4">
          {error && <Alert variant="error">{error}</Alert>}

          <div>
            <label htmlFor="fullName" className="label">
              Nombre completo
            </label>
            <input
              id="fullName"
              type="text"
              required
              value={fullName}
              onChange={(event) => setFullName(event.target.value)}
              placeholder="Juan Pérez"
              className="input"
              autoComplete="name"
              maxLength={200}
            />
          </div>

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
            <p className="mt-1 text-xs text-slate-400">
              Debe terminar en <span className="font-medium text-slate-500">@alumno.unlam.edu.ar</span>.
            </p>
          </div>

          <div>
            <label htmlFor="password" className="label">
              Contraseña
            </label>
            <PasswordInput
              id="password"
              autoComplete="new-password"
              required
              minLength={10}
              maxLength={72}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              placeholder="Mínimo 10 caracteres"
              className="input pr-11"
            />
            <p className="mt-1 text-xs text-slate-400">
              Usá al menos 10 caracteres. No uses la misma clave que en otros sitios.
            </p>
          </div>

          <button type="submit" disabled={loading} className="btn btn-primary w-full">
            {loading ? 'Enviando código…' : 'Crear cuenta y verificar correo'}
          </button>

          <p className="text-center text-xs leading-relaxed text-slate-400">
            Al registrarte aceptás compartir material con fines educativos y respetar las normas de
            la comunidad.
          </p>
        </form>
      )}
    </AuthShell>
  )
}
