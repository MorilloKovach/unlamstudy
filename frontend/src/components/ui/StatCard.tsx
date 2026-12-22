import type { ReactNode } from 'react'

export function StatCard({
  label,
  value,
  hint,
  icon,
  tone = 'brand',
}: {
  label: string
  value: ReactNode
  hint?: string
  icon?: ReactNode
  tone?: 'brand' | 'emerald' | 'amber' | 'sky' | 'slate'
}) {
  const tones = {
    brand: 'bg-accent-soft text-accent-text',
    emerald: 'bg-success-soft text-success',
    amber: 'bg-warning-soft text-warning',
    sky: 'bg-info-soft text-info',
    slate: 'bg-inset text-secondary',
  }

  return (
    <div className="card p-5">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="truncate text-xs font-medium uppercase tracking-wide text-muted">{label}</p>
          <p className="mt-1 text-2xl font-bold tracking-tight text-primary">{value}</p>
          {hint && <p className="mt-1 text-xs text-muted">{hint}</p>}
        </div>
        {icon && (
          <span
            className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl ${tones[tone]}`}
            aria-hidden="true"
          >
            {icon}
          </span>
        )}
      </div>
    </div>
  )
}

export function ProgressBar({
  value,
  label,
  tone = 'brand',
}: {
  value: number
  label?: string
  tone?: 'brand' | 'emerald' | 'amber'
}) {
  const colors = {
    brand: 'bg-accent',
    emerald: 'bg-success-solid',
    amber: 'bg-warning-solid',
  }
  const clamped = Math.max(0, Math.min(100, Math.round(value)))

  return (
    <div>
      {label && (
        <div className="mb-1.5 flex items-center justify-between text-xs">
          <span className="font-medium text-secondary">{label}</span>
          <span className="font-semibold text-primary">{clamped}%</span>
        </div>
      )}
      <div className="h-2 overflow-hidden rounded-full bg-inset">
        <div
          className={`h-full rounded-full transition-all duration-500 ${colors[tone]}`}
          style={{ width: `${clamped}%` }}
          role="progressbar"
          aria-valuenow={clamped}
          aria-valuemin={0}
          aria-valuemax={100}
        />
      </div>
    </div>
  )
}
