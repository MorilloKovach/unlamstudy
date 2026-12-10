// @vitest-environment jsdom
import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import type { AuthContextValue } from '../auth/authContext'
import { AuthContext } from '../auth/authContext'
import type { AuthUser } from '../types/api'
import { Layout } from './Layout'

vi.mock('../api/backendHealth', () => ({
  probeBackend: vi.fn().mockResolvedValue(undefined),
}))

function createAuthValue(user: AuthUser | null): AuthContextValue {
  return {
    user,
    isAuthenticated: user !== null,
    isModerator: user?.role === 'Moderator' || user?.role === 'Admin',
    isLoading: false,
    startLogin: vi.fn(),
    verifyLogin: vi.fn(),
    startRegistration: vi.fn(),
    verifyRegistration: vi.fn(),
    resendOtp: vi.fn(),
    logout: vi.fn(),
    refreshProfile: vi.fn(),
  }
}

function renderLayout(user: AuthUser | null) {
  return render(
    <MemoryRouter initialEntries={['/']}>
      <AuthContext.Provider value={createAuthValue(user)}>
        <Routes>
          <Route element={<Layout />}>
            <Route index element={<div>Inicio</div>} />
          </Route>
        </Routes>
      </AuthContext.Provider>
    </MemoryRouter>,
  )
}

function expectBefore(first: Element, second: Element) {
  expect(first.compareDocumentPosition(second) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy()
}

afterEach(cleanup)

describe('Layout', () => {
  it('ubica el indicador junto al ingreso cuando no hay sesión', () => {
    renderLayout(null)

    const header = screen.getByRole('banner')
    const indicator = screen.getByRole('status', { name: /estado del servidor/i })
    const loginLink = screen.getByRole('link', { name: 'Ingresar' })

    expect(header.contains(indicator)).toBe(true)
    expect(header.contains(loginLink)).toBe(true)
    expectBefore(indicator, loginLink)
  })

  it('ubica el indicador junto al menú del usuario cuando hay sesión', () => {
    renderLayout({
      userId: 'user-1',
      email: 'ana@example.com',
      fullName: 'Ana Perez',
      role: 'Student',
      reputationPoints: 5,
    })

    const indicator = screen.getByRole('status', { name: /estado del servidor/i })
    const userMenu = screen.getByRole('button', { name: /ana perez/i })

    expect(screen.queryByRole('link', { name: 'Ingresar' })).toBeNull()
    expectBefore(indicator, userMenu)
  })
})
