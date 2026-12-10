import { useEffect } from 'react'
import { probeBackend } from '../api/backendHealth'
import { BACKEND_STATUS_DETAILS, useBackendStatus } from '../lib/backendStatus'
import type { BackendStatus } from '../lib/backendStatus'

const dotClass: Record<BackendStatus, string> = {
  online: 'bg-emerald-500 ring-emerald-500/15',
  waking: 'bg-amber-500 ring-amber-500/20',
  offline: 'bg-rose-500 ring-rose-500/15',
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
      className="group relative flex shrink-0 items-center gap-1.5 rounded-full px-1.5 py-1 text-[11px] font-medium text-slate-500 outline-none transition-colors hover:bg-slate-100 focus-visible:ring-2 focus-visible:ring-brand-500"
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
        className="pointer-events-none absolute right-0 top-full z-50 mt-2 w-44 rounded-xl border border-slate-200 bg-white p-3 text-left opacity-0 shadow-xl shadow-slate-900/10 transition-opacity duration-150 group-hover:opacity-100 group-focus-within:opacity-100 sm:w-60"
      >
        <span className="flex items-center gap-1.5 text-xs font-semibold text-slate-900">
          <span className={`h-2 w-2 rounded-full ring-2 ${dotClass[status]}`} />
          {details.label}
        </span>
        <span className="mt-1 block text-[11px] font-normal leading-relaxed text-slate-500">
          {details.description}
        </span>
      </span>
    </div>
  )
}
