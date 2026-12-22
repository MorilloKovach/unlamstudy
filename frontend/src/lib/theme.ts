export type ThemeMode = 'system' | 'light' | 'dark'
export type ResolvedTheme = 'light' | 'dark'

/** Clave de localStorage compartida con el script inline anti-FOUC de index.html. */
export const THEME_STORAGE_KEY = 'unlam-study-theme'
export const SYSTEM_THEME_QUERY = '(prefers-color-scheme: dark)'

export const THEME_COLORS: Record<ResolvedTheme, string> = {
  light: '#059669',
  dark: '#0a0a0a',
}

export const THEME_MODE_LABELS: Record<ThemeMode, string> = {
  system: 'Sistema',
  light: 'Claro',
  dark: 'Oscuro',
}

export function isThemeMode(value: unknown): value is ThemeMode {
  return value === 'system' || value === 'light' || value === 'dark'
}

function getBrowserStorage(): Storage | null {
  try {
    if (typeof window === 'undefined') return null
    return window.localStorage
  } catch {
    return null
  }
}

/**
 * Lee la preferencia guardada. Si localStorage está bloqueado, no existe o el
 * valor es inválido, cae en `system` sin lanzar errores.
 */
export function readStoredThemeMode(storage?: Storage | null): ThemeMode {
  try {
    const target = storage === undefined ? getBrowserStorage() : storage
    if (!target) return 'system'
    const raw = target.getItem(THEME_STORAGE_KEY)
    return isThemeMode(raw) ? raw : 'system'
  } catch {
    return 'system'
  }
}

/** Persiste la preferencia. Devuelve false si el almacenamiento no está disponible. */
export function writeStoredThemeMode(mode: ThemeMode, storage?: Storage | null): boolean {
  try {
    const target = storage === undefined ? getBrowserStorage() : storage
    if (!target) return false
    target.setItem(THEME_STORAGE_KEY, mode)
    return true
  } catch {
    return false
  }
}

export function getSystemPrefersDark(
  matcher?: Pick<MediaQueryList, 'matches'> | null,
): boolean {
  try {
    if (matcher !== undefined) return Boolean(matcher?.matches)
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') return false
    return window.matchMedia(SYSTEM_THEME_QUERY).matches
  } catch {
    return false
  }
}

export function resolveTheme(mode: ThemeMode, systemPrefersDark: boolean): ResolvedTheme {
  if (mode === 'system') return systemPrefersDark ? 'dark' : 'light'
  return mode
}

/** Ciclo del toggle compacto: sistema → claro → oscuro → sistema. */
export function nextThemeMode(mode: ThemeMode): ThemeMode {
  if (mode === 'system') return 'light'
  if (mode === 'light') return 'dark'
  return 'system'
}

/** Aplica el tema resuelto al documento y sincroniza `color-scheme` y `theme-color`. */
export function applyTheme(theme: ResolvedTheme, doc?: Document): void {
  try {
    const target = doc ?? (typeof document !== 'undefined' ? document : null)
    const root = target?.documentElement
    if (!target || !root) return

    root.setAttribute('data-theme', theme)
    root.style.setProperty('color-scheme', theme)

    const meta = target.querySelector('meta[name="theme-color"]')
    if (meta) meta.setAttribute('content', THEME_COLORS[theme])
  } catch {
    // Aplicar el tema nunca debe romper el render.
  }
}

export function initTheme(
  storage?: Storage | null,
  doc?: Document,
): { mode: ThemeMode; theme: ResolvedTheme } {
  const mode = readStoredThemeMode(storage)
  const theme = resolveTheme(mode, getSystemPrefersDark())
  applyTheme(theme, doc)
  return { mode, theme }
}
