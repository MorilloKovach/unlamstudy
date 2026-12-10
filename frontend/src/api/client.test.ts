// @vitest-environment jsdom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { getBackendStatus, resetBackendStatus } from '../lib/backendStatus'
import { ApiError, apiRequest } from './client'

const fetchMock = vi.fn<(input: RequestInfo | URL, init?: RequestInit) => Promise<Response>>()

function mockResponse(status: number, body?: unknown): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    headers: { get: () => null },
    text: vi.fn().mockResolvedValue(body === undefined ? '' : JSON.stringify(body)),
    json: vi.fn().mockResolvedValue(body),
  } as unknown as Response
}

beforeEach(() => {
  resetBackendStatus()
  fetchMock.mockReset()
  vi.stubGlobal('fetch', fetchMock)
})

afterEach(() => {
  vi.unstubAllGlobals()
  resetBackendStatus()
})

describe('apiRequest y el estado del backend', () => {
  it('marca online cuando una llamada normal responde', async () => {
    fetchMock.mockResolvedValue(mockResponse(200, { value: 42 }))

    await expect(apiRequest('/api/test')).resolves.toEqual({ value: 42 })
    expect(getBackendStatus()).toBe('online')
  })

  it('se mantiene en waking ante un fallo de red sin alterar el ApiError existente', async () => {
    fetchMock.mockRejectedValue(new TypeError('Failed to fetch'))

    await expect(apiRequest('/api/test')).rejects.toMatchObject({
      name: 'ApiError',
      status: 0,
    })
    expect(getBackendStatus()).toBe('waking')
  })

  it('se mantiene en waking cuando la API devuelve un error de disponibilidad', async () => {
    fetchMock.mockResolvedValue(mockResponse(503))

    await expect(apiRequest('/api/test')).rejects.toBeInstanceOf(ApiError)
    expect(getBackendStatus()).toBe('waking')
  })

  it('mantiene online ante errores 4xx y conserva el evento de sesión expirada', async () => {
    const unauthorizedHandler = vi.fn()
    window.addEventListener('unlamstudy:unauthorized', unauthorizedHandler)
    fetchMock.mockResolvedValue(mockResponse(401, { title: 'No autorizado' }))

    await expect(apiRequest('/api/private')).rejects.toMatchObject({ status: 401 })

    expect(unauthorizedHandler).toHaveBeenCalledTimes(1)
    expect(getBackendStatus()).toBe('online')
    window.removeEventListener('unlamstudy:unauthorized', unauthorizedHandler)
  })
})
