import type { ReactNode } from 'react'

type AlertVariant = 'error' | 'success' | 'info'

const variantClasses: Record<AlertVariant, string> = {
  error: 'border-danger-border bg-danger-soft text-danger',
  success: 'border-success-border bg-success-soft text-success',
  info: 'border-info-border bg-info-soft text-info',
}

export function Alert({ variant = 'info', children }: { variant?: AlertVariant; children: ReactNode }) {
  return (
    <div
      role={variant === 'error' ? 'alert' : 'status'}
      className={`rounded-lg border px-4 py-3 text-sm ${variantClasses[variant]}`}
    >
      {children}
    </div>
  )
}
