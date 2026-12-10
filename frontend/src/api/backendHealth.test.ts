import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import {
  BACKEND_WAKING_THRESHOLD_MS,
  getBackendStatus,
  resetBackendStatus,
} from '../lib/backendStatus'
import {
  BACKEND_PROBE_RETRY_DELAY_MS,
  BACKEND_PROBE_TIMEOUT_MS,
  probeBackend,
} from './backendHealth'

const fetchMock = vi.fn<(input: RequestInfo | URL, init?: RequestInit) => Promise<Response>>()

function healthyResponse(): Response {
  return {
    ok: true,
    status: 200,
    headers: { get: () => 'application/json' },
  } as unknown as Response
}

beforeEach(() => {
  resetBackendStatus()
  fetchMock.mockReset()
  vi.stubGlobal('fetch', fetchMock)
  vi.useFakeTimers()
})

afterEach(() => {
  vi.unstubAllGlobals()
  resetBackendStatus()
  vi.useRealTimers()
})

describe('probeBackend', () => {
  it('consulta /health/live y marca online cuando responde', async () => {
    fetchMock.mockResolvedValue(healthyResponse())

    await probeBackend()

    expect(fetchMock).toHaveBeenCalledTimes(1)
    expect(String(fetchMock.mock.calls[0]?.[0])).toContain('/health/live')
    expect(fetchMock.mock.calls[0]?.[1]).toMatchObject({
      method: 'GET',
      cache: 'no-store',
      credentials: 'omit',
    })
    expect(getBackendStatus()).toBe('online')
  })

  it('muestra waking mientras el sondeo sigue pendiente', async () => {
    fetchMock.mockResolvedValueOnce(healthyResponse())
    await probeBackend()

    let resolveProbe: (response: Response) => void = () => undefined
    fetchMock.mockReturnValueOnce(
      new Promise<Response>((resolve) => {
        resolveProbe = resolve
      }),
    )

    const probe = probeBackend()
    await vi.advanceTimersByTimeAsync(BACKEND_WAKING_THRESHOLD_MS)
    expect(getBackendStatus()).toBe('waking')

    resolveProbe(healthyResponse())
    await probe
    expect(getBackendStatus()).toBe('online')
  })

  it('reintenta una vez y se mantiene en waking sin errores ruidosos si no hay respuesta', async () => {
    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => undefined)
    fetchMock.mockRejectedValue(new TypeError('Failed to fetch'))

    const probe = probeBackend()
    await vi.advanceTimersByTimeAsync(BACKEND_PROBE_RETRY_DELAY_MS)
    await probe

    expect(fetchMock).toHaveBeenCalledTimes(2)
    expect(getBackendStatus()).toBe('waking')
    expect(consoleError).not.toHaveBeenCalled()
    consoleError.mockRestore()
  })

  it('se mantiene en waking cuando se agotan los timeouts de los dos intentos', async () => {
    fetchMock.mockImplementation(
      (_input, init) =>
        new Promise<Response>((_resolve, reject) => {
          init?.signal?.addEventListener('abort', () => {
            reject(new DOMException('The operation was aborted.', 'AbortError'))
          })
        }),
    )

    const probe = probeBackend()
    await vi.advanceTimersByTimeAsync(BACKEND_WAKING_THRESHOLD_MS)
    expect(getBackendStatus()).toBe('waking')

    await vi.advanceTimersByTimeAsync(BACKEND_PROBE_TIMEOUT_MS)
    await vi.advanceTimersByTimeAsync(BACKEND_PROBE_RETRY_DELAY_MS)
    await vi.advanceTimersByTimeAsync(BACKEND_PROBE_TIMEOUT_MS)
    await probe

    expect(fetchMock).toHaveBeenCalledTimes(2)
    expect(getBackendStatus()).toBe('waking')
  })

  it('no considera activo un HTML servido con status 200', async () => {
    fetchMock.mockResolvedValue({
      ok: true,
      status: 200,
      headers: { get: () => 'text/html' },
    } as unknown as Response)

    const probe = probeBackend()
    await vi.advanceTimersByTimeAsync(BACKEND_PROBE_RETRY_DELAY_MS)
    await probe

    expect(fetchMock).toHaveBeenCalledTimes(2)
    expect(getBackendStatus()).toBe('waking')
  })

  it('no duplica el sondeo si se vuelve a pedir mientras está en curso', async () => {
    let resolveProbe: (response: Response) => void = () => undefined
    fetchMock.mockReturnValueOnce(
      new Promise<Response>((resolve) => {
        resolveProbe = resolve
      }),
    )

    const firstProbe = probeBackend()
    const secondProbe = probeBackend()

    expect(fetchMock).toHaveBeenCalledTimes(1)
    resolveProbe(healthyResponse())
    await Promise.all([firstProbe, secondProbe])
    expect(getBackendStatus()).toBe('online')
  })
})
