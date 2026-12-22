import { useCallback, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { ToastContext } from './toastContext'
import type { ToastKind } from './toastContext'
import { CheckIcon } from './Icons'

interface Toast {
  id: number
  kind: ToastKind
  message: string
}

const kindStyles: Record<ToastKind, { wrapper: string; icon: string; symbol: string }> = {
  success: {
    wrapper: 'border-success-border bg-elevated',
    icon: 'bg-success-soft text-success',
    symbol: '',
  },
  error: {
    wrapper: 'border-danger-border bg-elevated',
    icon: 'bg-danger-soft text-danger',
    symbol: '!',
  },
  info: {
    wrapper: 'border-info-border bg-elevated',
    icon: 'bg-info-soft text-info',
    symbol: 'i',
  },
}

let nextToastId = 1

export function ToastProvider({ children }: { children: ReactNode }) {
  const [toasts, setToasts] = useState<Toast[]>([])

  const dismiss = useCallback((id: number) => {
    setToasts((current) => current.filter((toast) => toast.id !== id))
  }, [])

  const showToast = useCallback(
    (kind: ToastKind, message: string) => {
      const id = nextToastId++
      setToasts((current) => [...current.slice(-3), { id, kind, message }])
      window.setTimeout(() => dismiss(id), 4500)
    },
    [dismiss],
  )

  const value = useMemo(() => ({ showToast }), [showToast])

  return (
    <ToastContext.Provider value={value}>
      {children}
      <div
        aria-live="polite"
        className="pointer-events-none fixed right-4 top-4 z-[100] flex w-[min(24rem,calc(100vw-2rem))] flex-col gap-2"
      >
        {toasts.map((toast) => {
          const styles = kindStyles[toast.kind]
          return (
            <div
              key={toast.id}
              className={`animate-fade-in pointer-events-auto flex items-start gap-3 rounded-xl border p-3.5 shadow-pop ${styles.wrapper}`}
            >
              <span
                className={`mt-0.5 flex h-6 w-6 shrink-0 items-center justify-center rounded-full text-xs font-bold ${styles.icon}`}
              >
                {toast.kind === 'success' ? <CheckIcon className="h-3.5 w-3.5" /> : styles.symbol}
              </span>
              <p className="flex-1 text-sm font-medium text-primary">{toast.message}</p>
              <button
                type="button"
                onClick={() => dismiss(toast.id)}
                aria-label="Cerrar notificación"
                className="rounded-md p-1 text-muted transition-colors hover:bg-inset hover:text-primary"
              >
                ×
              </button>
            </div>
          )
        })}
      </div>
    </ToastContext.Provider>
  )
}
