import { THEME_MODE_LABELS, nextThemeMode } from '../lib/theme'
import type { ThemeMode } from '../lib/theme'
import { useTheme } from '../theme/themeContext'
import { MonitorIcon, MoonIcon, SunIcon } from './ui/Icons'

const modeIcons = {
  system: MonitorIcon,
  light: SunIcon,
  dark: MoonIcon,
} as const

const modeOptions: ThemeMode[] = ['system', 'light', 'dark']

/** Botón compacto del header: cicla sistema → claro → oscuro. */
export function ThemeToggle({ className = '' }: { className?: string }) {
  const { mode, cycleMode } = useTheme()
  const Icon = modeIcons[mode]
  const next = nextThemeMode(mode)
  const label = `Tema: ${THEME_MODE_LABELS[mode]}. Cambiar a ${THEME_MODE_LABELS[next]}`

  return (
    <button
      type="button"
      onClick={cycleMode}
      aria-label={label}
      title={label}
      className={`inline-flex h-9 w-9 shrink-0 items-center justify-center rounded-lg text-muted transition-colors hover:bg-inset hover:text-primary ${className}`.trim()}
    >
      <Icon className="h-[18px] w-[18px]" />
    </button>
  )
}

/** Selector de tres estados para la página de perfil. */
export function ThemeModeSelector() {
  const { mode, setMode } = useTheme()

  return (
    <div
      role="radiogroup"
      aria-label="Tema de la interfaz"
      className="inline-flex w-full rounded-xl border border-line bg-inset p-1 sm:w-auto"
    >
      {modeOptions.map((option) => {
        const Icon = modeIcons[option]
        const active = mode === option

        return (
          <button
            key={option}
            type="button"
            role="radio"
            aria-checked={active}
            onClick={() => setMode(option)}
            className={`flex flex-1 items-center justify-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold transition-colors sm:flex-none ${
              active
                ? 'bg-surface text-primary shadow-card'
                : 'text-muted hover:text-primary'
            }`}
          >
            <Icon className="h-4 w-4" />
            {THEME_MODE_LABELS[option]}
          </button>
        )
      })}
    </div>
  )
}
