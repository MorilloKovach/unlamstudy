import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import {
  BACKEND_WAKING_THRESHOLD_MS,
  beginBackendRequest,
  getBackendStatus,
  resetBackendStatus,
} from './backendStatus'

beforeEach(() => {
  vi.useFakeTimers()
  resetBackendStatus()
})

afterEach(() => {
  resetBackendStatus()
  vi.useRealTimers()
})

describe('backendStatus', () => {
  it('pasa a online cuando una petición responde', () => {
    const complete = beginBackendRequest()

    complete(true)

    expect(getBackendStatus()).toBe('online')
  })

  it('pasa a waking cuando una petición supera el umbral y vuelve a online al responder', () => {
    beginBackendRequest()(true)

    const complete = beginBackendRequest()
    vi.advanceTimersByTime(BACKEND_WAKING_THRESHOLD_MS - 1)
    expect(getBackendStatus()).toBe('online')

    vi.advanceTimersByTime(1)
    expect(getBackendStatus()).toBe('waking')

    complete(true)
    expect(getBackendStatus()).toBe('online')
  })

  it('se mantiene en waking cuando la petición no puede alcanzar el backend', () => {
    beginBackendRequest()(true)

    beginBackendRequest()(false)

    expect(getBackendStatus()).toBe('waking')
  })

  it('mantiene waking si otra petición lenta sigue en curso', () => {
    const slowRequest = beginBackendRequest()
    vi.advanceTimersByTime(BACKEND_WAKING_THRESHOLD_MS)

    const fastRequest = beginBackendRequest()
    fastRequest(true)
    expect(getBackendStatus()).toBe('waking')

    slowRequest(true)
    expect(getBackendStatus()).toBe('online')
  })
})
