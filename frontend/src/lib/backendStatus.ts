import { useSyncExternalStore } from 'react'

export type BackendStatus = 'online' | 'waking' | 'offline'

export interface BackendStatusDetails {
  label: string
  shortLabel: string
  description: string
}

export const BACKEND_STATUS_DETAILS: Record<BackendStatus, BackendStatusDetails> = {
  online: {
    label: 'Servidor activo',
    shortLabel: 'Activo',
    description: 'La API responde con normalidad.',
  },
  waking: {
    label: 'Servidor despertando',
    shortLabel: 'Iniciando…',
    description: 'El servidor se está iniciando; puede tardar unos segundos.',
  },
  offline: {
    label: 'Servidor no disponible',
    shortLabel: 'Sin conexión',
    description:
      'No se pudo contactar al servidor. Revisá tu conexión o intentá nuevamente más tarde.',
  },
}

/** Tiempo a partir del cual una petición se considera lenta (posible cold start). */
export const BACKEND_WAKING_THRESHOLD_MS = 2_800

interface PendingRequest {
  timer: ReturnType<typeof setTimeout> | null
  slow: boolean
}

let status: BackendStatus = 'waking'
let nextRequestId = 0
const pendingRequests = new Map<number, PendingRequest>()
const listeners = new Set<() => void>()

function setStatus(next: BackendStatus): void {
  if (next === status) return

  status = next
  for (const listener of listeners) listener()
}

export function getBackendStatus(): BackendStatus {
  return status
}

export function subscribeToBackendStatus(listener: () => void): () => void {
  listeners.add(listener)
  return () => {
    listeners.delete(listener)
  }
}

/** Estado global del backend, actualizado por el sondeo y las llamadas HTTP. */
export function useBackendStatus(): BackendStatus {
  return useSyncExternalStore(subscribeToBackendStatus, getBackendStatus, getBackendStatus)
}

/**
 * Registra una petición en curso. Si tarda más que el umbral, el estado pasa a
 * "waking"; al completarse informa si el backend respondió.
 */
export function beginBackendRequest(): (reachable: boolean) => void {
  const id = nextRequestId
  nextRequestId += 1

  const pending: PendingRequest = { timer: null, slow: false }
  pending.timer = setTimeout(() => {
    pending.slow = true
    setStatus('waking')
  }, BACKEND_WAKING_THRESHOLD_MS)

  pendingRequests.set(id, pending)

  let settled = false
  return (reachable: boolean) => {
    if (settled) return
    settled = true

    if (pending.timer !== null) clearTimeout(pending.timer)
    pendingRequests.delete(id)

    if (!reachable) {
      setStatus('offline')
      return
    }

    const hasSlowRequest = [...pendingRequests.values()].some((request) => request.slow)
    setStatus(hasSlowRequest ? 'waking' : 'online')
  }
}

/** Reinicia el estado global; se usa en las pruebas. */
export function resetBackendStatus(next: BackendStatus = 'waking'): void {
  for (const request of pendingRequests.values()) {
    if (request.timer !== null) clearTimeout(request.timer)
  }

  pendingRequests.clear()
  setStatus(next)
}
