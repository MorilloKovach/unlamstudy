import { useEffect } from 'react'
import { probeBackend } from '../api/backendHealth'
import { BACKEND_STATUS_DETAILS, useBackendStatus } from '../lib/backendStatus'
import type { BackendStatus } from '../lib/backendStatus'

const dotClass: Record<BackendStatus, string> = {
  online: 'bg-success-solid ring-success-solid/15',
  waking: 'bg-warning-solid ring-warning-solid/20',
}

/**
 * Indicador compacto del estado del backend. No bloquea el render: el sondeo
 * inicial es silencioso y el texto completo queda en el tooltip/aria-label.
 */
export function BackendStatusIndicator() {
  const status = useBackendStatus()
  const details = BACKEND_STATUS_DETAILS[status]

  useEffect(() => {
    void probeBackend()
  }, [])

  return (
    <div
      role="status"
      aria-live="polite"
      aria-label={`Estado del servidor: ${details.label}. ${details.description}`}
      tabIndex={0}
      className="group relative flex shrink-0 items-center gap-1.5 rounded-full px-1.5 py-1 text-[11px] font-medium text-muted outline-none transition-colors hover:bg-inset focus-visible:ring-2 focus-visible:ring-accent"
    >
      <span
        aria-hidden="true"
        className={`h-2 w-2 rounded-full ring-2 ${dotClass[status]} ${
          status === 'waking' ? 'animate-pulse' : ''
        }`}
      />
      <span className="hidden xl:inline">{details.shortLabel}</span>
      <span
        aria-hidden="true"
        className="pointer-events-none absolute right-0 top-full z-50 mt-2 w-44 rounded-xl border border-line bg-elevated p-3 text-left opacity-0 shadow-pop transition-opacity duration-150 group-hover:opacity-100 group-focus-within:opacity-100 sm:w-60"
      >
        <span className="flex items-center gap-1.5 text-xs font-semibold text-primary">
          <span className={`h-2 w-2 rounded-full ring-2 ${dotClass[status]}`} />
          {details.label}
        </span>
        <span className="mt-1 block text-[11px] font-normal leading-relaxed text-muted">
          {details.description}
        </span>
      </span>
    </div>
  )
}
