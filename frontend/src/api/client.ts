import { beginBackendRequest } from '../lib/backendStatus'

const configuredApiUrl = import.meta.env.VITE_API_URL?.trim()
const API_BASE_URL =
  configuredApiUrl !== undefined
    ? configuredApiUrl.replace(/\/$/, '')
    : import.meta.env.DEV
      ? 'http://localhost:5074'
      : ''

let csrfToken: string | null = null

export function apiUrl(path: string): string {
  return `${API_BASE_URL}${path}`
}

/** Error lanzado cuando la API responde con un status distinto de 2xx. */
export class ApiError extends Error {
  readonly status: number
  readonly retryAfterSeconds?: number

  constructor(status: number, message: string, retryAfterSeconds?: number) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.retryAfterSeconds = retryAfterSeconds
  }
}

interface RequestOptions {
  method?: 'GET' | 'POST' | 'PATCH' | 'PUT' | 'DELETE'
  body?: unknown
  /**
   * Se conserva por compatibilidad con las llamadas existentes. La sesión ya no
   * viaja en el header Authorization: se envía automáticamente en la cookie.
   */
  auth?: boolean | 'optional'
}

/** Guarda en memoria el token CSRF devuelto por la API al iniciar sesión. */
export function setCsrfToken(token: string | null): void {
  csrfToken = token
}

export async function apiRequest<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const method = options.method ?? 'GET'
  const headers = new Headers()
  headers.set('Accept', 'application/json')

  if (options.body !== undefined) {
    headers.set('Content-Type', 'application/json')
  }

  if (method !== 'GET' && csrfToken) {
    headers.set('X-CSRF-Token', csrfToken)
  }

  let response: Response
  const completeBackendRequest = beginBackendRequest()
  try {
    response = await fetch(apiUrl(path), {
      method,
      headers,
      credentials: 'include',
      body: options.body === undefined ? undefined : JSON.stringify(options.body),
    })
  } catch {
    completeBackendRequest(false)
    throw new ApiError(0, 'No se pudo conectar con el servidor. ¿Está corriendo la API?')
  }

  // Un 5xx se interpreta como problema de disponibilidad; 4xx confirma que la API responde.
  completeBackendRequest(response.status < 500)

  if (!response.ok) {
    if (response.status === 401 && !path.startsWith('/api/auth/')) {
      window.dispatchEvent(new CustomEvent('unlamstudy:unauthorized'))
    }

    const retryAfter = Number(response.headers.get('Retry-After'))
    throw new ApiError(
      response.status,
      await extractErrorMessage(response),
      Number.isFinite(retryAfter) && retryAfter > 0 ? retryAfter : undefined,
    )
  }

  if (response.status === 204) {
    return undefined as T
  }

  const text = await response.text()
  return text ? (JSON.parse(text) as T) : (undefined as T)
}

async function extractErrorMessage(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as { detail?: string; title?: string }
    return problem.detail ?? problem.title ?? defaultMessage(response.status)
  } catch {
    return defaultMessage(response.status)
  }
}

function defaultMessage(status: number): string {
  if (status === 401) return 'Credenciales inválidas o sesión expirada.'
  if (status === 403) return 'No tenés permisos para realizar esta acción.'
  if (status === 404) return 'No se encontró el recurso solicitado.'
  if (status === 429) return 'Hiciste demasiados intentos. Esperá un momento.'
  if (status === 503) return 'El envío de correos no está disponible en este momento.'
  return `Ocurrió un error inesperado (${status}).`
}
