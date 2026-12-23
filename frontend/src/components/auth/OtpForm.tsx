import type { FormEvent } from 'react'
import { Alert } from '../Alert'

export function OtpForm({
  email,
  code,
  onCodeChange,
  onSubmit,
  onResend,
  onBack,
  loading,
  resending,
  cooldown,
  error,
  expiresAt,
  submitLabel = 'Verificar código',
}: {
  email: string
  code: string
  onCodeChange: (value: string) => void
  onSubmit: (event: FormEvent) => void
  onResend: () => void
  onBack: () => void
  loading: boolean
  resending: boolean
  cooldown: number
  error: string | null
  expiresAt: string
  submitLabel?: string
}) {
  const expiresLabel = new Date(expiresAt).toLocaleTimeString('es-AR', {
    hour: '2-digit',
    minute: '2-digit',
  })

  return (
    <form onSubmit={onSubmit} className="space-y-4">
      {error && <Alert variant="error">{error}</Alert>}

      <div className="rounded-2xl border border-success-border bg-success-soft p-4">
        <p className="text-sm font-semibold text-success">Revisá tu correo institucional</p>
        <p className="mt-1 text-sm leading-relaxed text-secondary">
          Enviamos un código de 6 dígitos a <span className="font-semibold">{email}</span>. Vence a
          las {expiresLabel}.
        </p>
      </div>

      <div>
        <label htmlFor="otp-code" className="label">
          Código de verificación
        </label>
        <input
          id="otp-code"
          type="text"
          inputMode="numeric"
          autoComplete="one-time-code"
          autoFocus
          required
          value={code}
          onChange={(event) => onCodeChange(event.target.value.replace(/\D/g, '').slice(0, 6))}
          placeholder="000000"
          maxLength={6}
          pattern="[0-9]{6}"
          aria-describedby="otp-help"
          className="input text-center text-2xl font-semibold tracking-[0.35em]"
        />
        <p id="otp-help" className="mt-1 text-xs text-muted">
          Ingresá los 6 dígitos que recibiste. El código es personal y no se comparte.
        </p>
      </div>

      <button
        type="submit"
        disabled={loading || code.length !== 6}
        className="btn btn-primary w-full"
      >
        {loading ? 'Verificando…' : submitLabel}
      </button>

      <div className="flex flex-col items-center gap-2 text-center text-xs text-muted">
        <button
          type="button"
          onClick={onResend}
          disabled={resending || cooldown > 0}
          className="font-semibold text-accent-text transition-colors hover:underline disabled:cursor-not-allowed disabled:text-faint disabled:no-underline"
        >
          {resending
            ? 'Enviando otro código…'
            : cooldown > 0
              ? `Reenviar código en ${cooldown}s`
              : 'Reenviar código'}
        </button>
        <button
          type="button"
          onClick={onBack}
          className="font-medium text-muted transition-colors hover:text-primary"
        >
          Cambiar email o contraseña
        </button>
      </div>
    </form>
  )
}
