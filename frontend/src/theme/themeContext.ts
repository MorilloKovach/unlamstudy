import { createContext, useContext } from 'react'
import { getSystemPrefersDark, resolveTheme } from '../lib/theme'
import type { ResolvedTheme, ThemeMode } from '../lib/theme'

export interface ThemeContextValue {
  mode: ThemeMode
  resolvedTheme: ResolvedTheme
  setMode: (mode: ThemeMode) => void
  cycleMode: () => void
}

export const ThemeContext = createContext<ThemeContextValue | undefined>(undefined)

/**
 * Acceso al tema activo. Fuera de `ThemeProvider` devuelve un valor seguro de
 * solo lectura para que componentes aislados (tests, storybooks) no fallen.
 */
export function useTheme(): ThemeContextValue {
  const context = useContext(ThemeContext)

  if (context) return context

  return {
    mode: 'system',
    resolvedTheme: resolveTheme('system', getSystemPrefersDark()),
    setMode: () => {},
    cycleMode: () => {},
  }
}
