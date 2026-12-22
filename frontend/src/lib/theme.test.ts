// @vitest-environment jsdom
import { afterEach, describe, expect, it, vi } from 'vitest'
import {
  applyTheme,
  getSystemPrefersDark,
  initTheme,
  isThemeMode,
  nextThemeMode,
  readStoredThemeMode,
  resolveTheme,
  THEME_COLORS,
  THEME_STORAGE_KEY,
  writeStoredThemeMode,
} from './theme'

function createMemoryStorage(initial: Record<string, string> = {}): Storage {
  const data = new Map(Object.entries(initial))
  return {
    get length() {
      return data.size
    },
    clear: () => data.clear(),
    getItem: (key) => data.get(key) ?? null,
    key: (index) => Array.from(data.keys())[index] ?? null,
    removeItem: (key) => {
      data.delete(key)
    },
    setItem: (key, value) => {
      data.set(key, String(value))
    },
  }
}

afterEach(() => {
  vi.restoreAllMocks()
  document.documentElement.removeAttribute('data-theme')
  document.documentElement.style.removeProperty('color-scheme')
  document.head.querySelector('meta[name="theme-color"]')?.remove()
})

describe('resolución de tema', () => {
  it('resuelve system según la preferencia del sistema operativo', () => {
    expect(resolveTheme('system', true)).toBe('dark')
    expect(resolveTheme('system', false)).toBe('light')
  })

  it('los temas explícitos ignoran la preferencia del sistema', () => {
    expect(resolveTheme('light', true)).toBe('light')
    expect(resolveTheme('dark', false)).toBe('dark')
  })

  it('cicla system → light → dark → system', () => {
    expect(nextThemeMode('system')).toBe('light')
    expect(nextThemeMode('light')).toBe('dark')
    expect(nextThemeMode('dark')).toBe('system')
  })

  it('valida los modos permitidos', () => {
    expect(isThemeMode('system')).toBe(true)
    expect(isThemeMode('light')).toBe(true)
    expect(isThemeMode('dark')).toBe(true)
    expect(isThemeMode('auto')).toBe(false)
    expect(isThemeMode(null)).toBe(false)
  })

  it('detecta prefers-color-scheme y tolera matchMedia ausente o bloqueado', () => {
    expect(getSystemPrefersDark({ matches: true })).toBe(true)
    expect(getSystemPrefersDark({ matches: false })).toBe(false)
    expect(getSystemPrefersDark(null)).toBe(false)
  })

  it('consulta window.matchMedia cuando no se inyecta un matcher', () => {
    const matchMedia = vi.fn().mockReturnValue({ matches: true })
    vi.stubGlobal('matchMedia', matchMedia)

    expect(getSystemPrefersDark()).toBe(true)
    expect(matchMedia).toHaveBeenCalledWith('(prefers-color-scheme: dark)')

    matchMedia.mockImplementation(() => {
      throw new Error('bloqueado')
    })
    expect(getSystemPrefersDark()).toBe(false)
    vi.unstubAllGlobals()
  })
})

describe('persistencia de tema', () => {
  it('usa system por defecto cuando no hay preferencia guardada', () => {
    expect(readStoredThemeMode(createMemoryStorage())).toBe('system')
  })

  it('lee los tres estados guardados', () => {
    for (const mode of ['system', 'light', 'dark'] as const) {
      const storage = createMemoryStorage({ [THEME_STORAGE_KEY]: mode })
      expect(readStoredThemeMode(storage)).toBe(mode)
    }
  })

  it('ignora valores inválidos y cae en system', () => {
    expect(readStoredThemeMode(createMemoryStorage({ [THEME_STORAGE_KEY]: 'neon' }))).toBe('system')
  })

  it('persiste light, dark y system en localStorage', () => {
    const storage = createMemoryStorage()

    expect(writeStoredThemeMode('light', storage)).toBe(true)
    expect(storage.getItem(THEME_STORAGE_KEY)).toBe('light')

    expect(writeStoredThemeMode('dark', storage)).toBe(true)
    expect(storage.getItem(THEME_STORAGE_KEY)).toBe('dark')

    expect(writeStoredThemeMode('system', storage)).toBe(true)
    expect(storage.getItem(THEME_STORAGE_KEY)).toBe('system')
  })

  it('tolera storage bloqueado al leer y escribir', () => {
    const blocked = {
      getItem: vi.fn(() => {
        throw new Error('SecurityError')
      }),
      setItem: vi.fn(() => {
        throw new Error('QuotaExceededError')
      }),
    } as unknown as Storage

    expect(readStoredThemeMode(blocked)).toBe('system')
    expect(writeStoredThemeMode('dark', blocked)).toBe(false)
  })

  it('tolera el acceso a window.localStorage bloqueado por el navegador', () => {
    vi.spyOn(window, 'localStorage', 'get').mockImplementation(() => {
      throw new Error('SecurityError')
    })

    expect(readStoredThemeMode()).toBe('system')
    expect(writeStoredThemeMode('dark')).toBe(false)
    expect(initTheme().mode).toBe('system')
  })

  it('funciona con storage nulo (modo privado sin almacenamiento)', () => {
    expect(readStoredThemeMode(null)).toBe('system')
    expect(writeStoredThemeMode('light', null)).toBe(false)
  })
})

describe('aplicación del tema al documento', () => {
  function createMeta() {
    const meta = document.createElement('meta')
    meta.setAttribute('name', 'theme-color')
    meta.setAttribute('content', THEME_COLORS.light)
    document.head.appendChild(meta)
    return meta
  }

  it('aplica data-theme, color-scheme y theme-color en modo oscuro', () => {
    const meta = createMeta()

    applyTheme('dark')

    expect(document.documentElement.getAttribute('data-theme')).toBe('dark')
    expect(document.documentElement.style.getPropertyValue('color-scheme')).toBe('dark')
    expect(meta.getAttribute('content')).toBe(THEME_COLORS.dark)
  })

  it('vuelve a claro y actualiza el theme-color', () => {
    const meta = createMeta()
    applyTheme('dark')

    applyTheme('light')

    expect(document.documentElement.getAttribute('data-theme')).toBe('light')
    expect(document.documentElement.style.getPropertyValue('color-scheme')).toBe('light')
    expect(meta.getAttribute('content')).toBe(THEME_COLORS.light)
  })

  it('initTheme lee la preferencia, la resuelve y la aplica', () => {
    const meta = createMeta()
    const storage = createMemoryStorage({ [THEME_STORAGE_KEY]: 'dark' })
    vi.stubGlobal('matchMedia', vi.fn().mockReturnValue({ matches: false }))

    const result = initTheme(storage)

    expect(result).toEqual({ mode: 'dark', theme: 'dark' })
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark')
    expect(meta.getAttribute('content')).toBe(THEME_COLORS.dark)
    vi.unstubAllGlobals()
  })

  it('initTheme en system respeta prefers-color-scheme oscuro', () => {
    const storage = createMemoryStorage()
    vi.stubGlobal('matchMedia', vi.fn().mockReturnValue({ matches: true }))

    const result = initTheme(storage)

    expect(result).toEqual({ mode: 'system', theme: 'dark' })
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark')
    vi.unstubAllGlobals()
  })
})
