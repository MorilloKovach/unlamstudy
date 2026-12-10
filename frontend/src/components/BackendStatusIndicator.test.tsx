// @vitest-environment jsdom
import { cleanup, render, screen } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { probeBackend } from '../api/backendHealth'
import { resetBackendStatus } from '../lib/backendStatus'
import type { BackendStatus } from '../lib/backendStatus'
import { BackendStatusIndicator } from './BackendStatusIndicator'

vi.mock('../api/backendHealth', () => ({
  probeBackend: vi.fn().mockResolvedValue(undefined),
}))

const probeBackendMock = vi.mocked(probeBackend)

beforeEach(() => {
  resetBackendStatus()
  probeBackendMock.mockClear()
})

afterEach(() => {
  cleanup()
  resetBackendStatus()
})

describe('BackendStatusIndicator', () => {
  const states: Array<[BackendStatus, string, RegExp]> = [
    ['online', 'Servidor activo', /La API responde con normalidad/i],
    ['waking', 'Servidor despertando', /El servidor se está iniciando/i],
    ['offline', 'Servidor no disponible', /No se pudo contactar al servidor/i],
  ]

  for (const [status, label, description] of states) {
    it(`muestra el estado ${status} con su mensaje accesible`, () => {
      resetBackendStatus(status)
      render(<BackendStatusIndicator />)

      const indicator = screen.getByRole('status', { name: /estado del servidor/i })

      expect(indicator.getAttribute('aria-label')).toContain(label)
      expect(indicator.getAttribute('aria-label')).toMatch(description)
      expect(screen.getByText(label)).toBeTruthy()
      expect(screen.getByText(description)).toBeTruthy()
    })
  }

  it('dispara el ping silencioso al montar', () => {
    render(<BackendStatusIndicator />)

    expect(probeBackendMock).toHaveBeenCalledTimes(1)
  })
})
