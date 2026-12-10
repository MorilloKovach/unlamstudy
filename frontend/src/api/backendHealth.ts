import { beginBackendRequest } from '../lib/backendStatus'
import { apiUrl } from './client'

/** Tiempo máximo de espera para cada intento de sondeo. */
export const BACKEND_PROBE_TIMEOUT_MS = 60_000

/** Espera antes de reintentar cuando el primer sondeo falla. */
export const BACKEND_PROBE_RETRY_DELAY_MS = 5_000

let activeProbe: Promise<void> | null = null

/**
 * Sondea /health/live sin bloquear la UI ni propagar errores. Si el backend
 * está dormido, la petición queda pendiente y el indicador muestra "waking";
 * ante un fallo se reintenta una vez y se mantiene "waking", porque en Render
 * una falta de respuesta también puede ser un cold start.
 */
export function probeBackend(): Promise<void> {
  if (activeProbe) return activeProbe

  activeProbe = runProbe()
    .catch(() => undefined)
    .finally(() => {
      activeProbe = null
    })

  return activeProbe
}

async function runProbe(): Promise<void> {
  const complete = beginBackendRequest()

  let reachable = await fetchHealth()
  if (!reachable) {
    await delay(BACKEND_PROBE_RETRY_DELAY_MS)
    reachable = await fetchHealth()
  }

  complete(reachable)
}

async function fetchHealth(): Promise<boolean> {
  const controller = new AbortController()
  const timeout = setTimeout(() => controller.abort(), BACKEND_PROBE_TIMEOUT_MS)

  try {
    const response = await fetch(apiUrl('/health/live'), {
      method: 'GET',
      headers: { Accept: 'application/json' },
      cache: 'no-store',
      credentials: 'omit',
      signal: controller.signal,
    })

    // Evita tomar como válido un index.html servido por error desde el frontend.
    const contentType = response.headers.get('Content-Type') ?? ''
    return response.ok && contentType.includes('application/json')
  } catch {
    // Un backend dormido o inaccesible no debe generar ruido en consola.
    return false
  } finally {
    clearTimeout(timeout)
  }
}

function delay(milliseconds: number): Promise<void> {
  return new Promise((resolve) => {
    setTimeout(resolve, milliseconds)
  })
}
