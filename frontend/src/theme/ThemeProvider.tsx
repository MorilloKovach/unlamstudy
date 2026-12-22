import { useCallback, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import {
  applyTheme,
  getSystemPrefersDark,
  nextThemeMode,
  readStoredThemeMode,
  resolveTheme,
  SYSTEM_THEME_QUERY,
  THEME_STORAGE_KEY,
  writeStoredThemeMode,
} from '../lib/theme'
import type { ThemeMode } from '../lib/theme'
import { ThemeContext } from './themeContext'
import type { ThemeContextValue } from './themeContext'

/**
 * Mantiene la preferencia de tema (sistema / claro / oscuro), la aplica al
 * documento y sincroniza cambios del sistema operativo y entre pestañas.
 */
export function ThemeProvider({ children }: { children: ReactNode }) {
  const [mode, setModeState] = useState<ThemeMode>(() => readStoredThemeMode())
  const [systemPrefersDark, setSystemPrefersDark] = useState<boolean>(() => getSystemPrefersDark())

  const resolvedTheme = resolveTheme(mode, systemPrefersDark)

  useEffect(() => {
    applyTheme(resolvedTheme)
  }, [resolvedTheme])

  // Sigue los cambios del sistema operativo mientras el modo sea `system`.
  useEffect(() => {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') return

    let mediaQuery: MediaQueryList
    try {
      mediaQuery = window.matchMedia(SYSTEM_THEME_QUERY)
    } catch {
      return
    }

    const handleChange = (event: MediaQueryListEvent) => {
      setSystemPrefersDark(event.matches)
    }

    if (typeof mediaQuery.addEventListener === 'function') {
      mediaQuery.addEventListener('change', handleChange)
      return () => mediaQuery.removeEventListener('change', handleChange)
    }

    // Safari antiguo
    if (typeof mediaQuery.addListener === 'function') {
      mediaQuery.addListener(handleChange)
      return () => mediaQuery.removeListener(handleChange)
    }
  }, [])

  // Mantiene varias pestañas sincronizadas cuando cambia la preferencia guardada.
  useEffect(() => {
    if (typeof window === 'undefined') return

    const handleStorage = (event: StorageEvent) => {
      if (event.key !== null && event.key !== THEME_STORAGE_KEY) return
      setModeState(readStoredThemeMode())
    }

    window.addEventListener('storage', handleStorage)
    return () => window.removeEventListener('storage', handleStorage)
  }, [])

  const setMode = useCallback((next: ThemeMode) => {
    setModeState(next)
    writeStoredThemeMode(next)
  }, [])

  const cycleMode = useCallback(() => {
    const next = nextThemeMode(mode)
    setMode(next)
  }, [mode, setMode])

  const value = useMemo<ThemeContextValue>(
    () => ({ mode, resolvedTheme, setMode, cycleMode }),
    [mode, resolvedTheme, setMode, cycleMode],
  )

  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>
}
