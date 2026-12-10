import { Suspense, useEffect, useRef, useState } from 'react'
import type { ReactNode } from 'react'
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/authContext'
import { BackendStatusIndicator } from './BackendStatusIndicator'
import { ProjectDisclaimer } from './ProjectDisclaimer'
import { Spinner } from './ui/Feedback'
import { BookOpenIcon, StarIcon } from './ui/Icons'

const navigation = [
  { to: '/', label: 'Inicio', end: true },
  { to: '/dashboard', label: 'Materias' },
  { to: '/buscar', label: 'Buscar' },
  { to: '/ranking', label: 'Ranking' },
]

const currentYear = new Date().getFullYear()

function navLinkClass({ isActive }: { isActive: boolean }): string {
  const base = 'rounded-lg px-3 py-2 text-sm font-medium transition-colors'
  return isActive
    ? `${base} bg-brand-50 text-brand-700`
    : `${base} text-slate-600 hover:bg-slate-100 hover:text-slate-900`
}

function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase() ?? '')
    .join('')
}

export function Layout() {
  const { user, isAuthenticated, isModerator, logout } = useAuth()
  const navigate = useNavigate()
  const [menuOpen, setMenuOpen] = useState(false)
  const [mobileOpen, setMobileOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement>(null)

  const closeMenus = () => {
    setMenuOpen(false)
    setMobileOpen(false)
  }

  useEffect(() => {
    if (!menuOpen) return

    const handlePointerDown = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setMenuOpen(false)
      }
    }
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setMenuOpen(false)
    }

    document.addEventListener('mousedown', handlePointerDown)
    document.addEventListener('keydown', handleKeyDown)
    return () => {
      document.removeEventListener('mousedown', handlePointerDown)
      document.removeEventListener('keydown', handleKeyDown)
    }
  }, [menuOpen])

  const handleLogout = async () => {
    closeMenus()
    await logout()
    navigate('/')
  }

  return (
    <div className="flex min-h-screen flex-col">
      <header className="sticky top-0 z-40 border-b border-slate-200/80 bg-white/85 backdrop-blur-lg">
        <div className="container-page flex h-16 items-center gap-4">
          <Link to="/" onClick={closeMenus} className="flex shrink-0 items-center gap-2.5">
            <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-gradient-to-br from-emerald-500 to-emerald-800 text-white shadow-sm">
              <BookOpenIcon className="h-5 w-5" />
            </span>
            <span className="hidden leading-tight sm:block">
              <span className="block text-[15px] font-bold tracking-tight text-slate-900">
                UNLaM Study
              </span>
              <span className="block text-[10px] font-medium uppercase tracking-widest text-slate-500">
                Ingeniería Informática
              </span>
            </span>
          </Link>

          <nav onClick={closeMenus} className="hidden flex-1 items-center gap-1 md:flex">
            {navigation.map((item) => (
              <NavLink key={item.to} to={item.to} end={item.end} className={navLinkClass}>
                {item.label}
              </NavLink>
            ))}
            {isModerator && (
              <NavLink to="/moderation" className={navLinkClass}>
                Moderación
              </NavLink>
            )}
          </nav>

          <div className="ml-auto flex items-center gap-2">
            <BackendStatusIndicator />

            {isAuthenticated && (
              <Link
                to="/perfil"
                onClick={closeMenus}
                className="hidden items-center gap-2 rounded-xl border border-slate-200 bg-white px-2.5 py-1.5 transition-colors hover:border-brand-200 hover:bg-brand-50/50 sm:flex"
              >
                <span className="flex h-7 w-7 items-center justify-center rounded-lg bg-brand-100 text-xs font-bold text-brand-700">
                  {initials(user?.fullName ?? '')}
                </span>
                <span className="max-w-[10rem] truncate text-xs font-semibold text-slate-700">
                  {user?.reputationPoints ?? 0} pts
                </span>
              </Link>
            )}

            {isAuthenticated ? (
              <div ref={menuRef} className="relative">
                <button
                  type="button"
                  onClick={() => setMenuOpen((open) => !open)}
                  aria-haspopup="menu"
                  aria-expanded={menuOpen}
                  className="flex items-center gap-2 rounded-xl px-2 py-1.5 transition-colors hover:bg-slate-100"
                >
                  <span className="flex h-8 w-8 items-center justify-center rounded-full bg-gradient-to-br from-slate-700 to-slate-900 text-xs font-bold text-white">
                    {initials(user?.fullName ?? '')}
                  </span>
                  <span className="hidden max-w-[9rem] truncate text-sm font-medium text-slate-700 lg:block">
                    {user?.fullName}
                  </span>
                  <svg viewBox="0 0 20 20" fill="currentColor" className="h-4 w-4 text-slate-400">
                    <path
                      fillRule="evenodd"
                      d="M5.23 7.21a.75.75 0 0 1 1.06.02L10 11.17l3.71-3.94a.75.75 0 1 1 1.08 1.04l-4.25 4.5a.75.75 0 0 1-1.08 0l-4.25-4.5a.75.75 0 0 1 .02-1.06Z"
                      clipRule="evenodd"
                    />
                  </svg>
                </button>

                {menuOpen && (
                  <div
                    role="menu"
                    onClick={closeMenus}
                    className="absolute right-0 mt-2 w-64 rounded-2xl border border-slate-200 bg-white p-2 shadow-xl shadow-slate-900/10"
                  >
                    <div className="border-b border-slate-100 px-3 py-2.5">
                      <p className="truncate text-sm font-semibold text-slate-900">{user?.fullName}</p>
                      <p className="truncate text-xs text-slate-500">{user?.email}</p>
                      <div className="mt-2 flex items-center gap-2">
                        <span className="badge bg-amber-50 text-amber-700">
                          <StarIcon className="h-3.5 w-3.5" />
                          {user?.reputationPoints} pts
                        </span>
                        <span className="badge bg-slate-100 text-slate-600">{user?.role}</span>
                      </div>
                    </div>

                    <div className="py-1">
                      <MenuLink to="/perfil">Mi perfil y progreso</MenuLink>
                      <MenuLink to="/resources/new">Enviar recurso</MenuLink>
                      <MenuLink to="/exams/import">Importar examen</MenuLink>
                      <MenuLink to="/guides/import">Importar guía</MenuLink>
                      {isModerator && <MenuLink to="/moderation">Panel de moderación</MenuLink>}
                    </div>

                    <div className="border-t border-slate-100 pt-1">
                      <button
                        type="button"
                        role="menuitem"
                        onClick={handleLogout}
                        className="flex w-full items-center rounded-lg px-3 py-2 text-left text-sm font-medium text-red-600 transition-colors hover:bg-red-50"
                      >
                        Cerrar sesión
                      </button>
                    </div>
                  </div>
                )}
              </div>
            ) : (
              <div className="hidden items-center gap-2 sm:flex">
                <Link to="/login" className="btn btn-ghost btn-sm">
                  Ingresar
                </Link>
                <Link to="/register" className="btn btn-primary btn-sm">
                  Crear cuenta
                </Link>
              </div>
            )}

            <button
              type="button"
              onClick={() => setMobileOpen((open) => !open)}
              aria-label="Abrir menú"
              aria-expanded={mobileOpen}
              className="rounded-lg p-2 text-slate-500 transition-colors hover:bg-slate-100 md:hidden"
            >
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" className="h-5 w-5">
                {mobileOpen ? (
                  <path strokeLinecap="round" d="M6 6l12 12M18 6L6 18" />
                ) : (
                  <path strokeLinecap="round" d="M4 7h16M4 12h16M4 17h16" />
                )}
              </svg>
            </button>
          </div>
        </div>

        {mobileOpen && (
          <div onClick={closeMenus} className="border-t border-slate-100 bg-white px-4 py-3 md:hidden">
            <nav className="flex flex-col gap-1">
              {navigation.map((item) => (
                <NavLink key={item.to} to={item.to} end={item.end} className={navLinkClass}>
                  {item.label}
                </NavLink>
              ))}
              {isModerator && (
                <NavLink to="/moderation" className={navLinkClass}>
                  Moderación
                </NavLink>
              )}
              {!isAuthenticated && (
                <div className="mt-2 flex gap-2 border-t border-slate-100 pt-3">
                  <Link to="/login" className="btn btn-secondary flex-1">
                    Ingresar
                  </Link>
                  <Link to="/register" className="btn btn-primary flex-1">
                    Registrarse
                  </Link>
                </div>
              )}
            </nav>
          </div>
        )}
      </header>

      <main className="container-page flex-1 py-8">
        <Suspense
          fallback={
            <div className="card flex min-h-48 items-center justify-center p-8">
              <Spinner label="Cargando página…" />
            </div>
          }
        >
          <Outlet />
        </Suspense>
      </main>

      <footer className="mt-10 border-t border-slate-200 bg-white">
        <div className="container-page grid gap-8 py-10 sm:grid-cols-2 lg:grid-cols-4">
          <div className="sm:col-span-2">
            <div className="flex items-center gap-2.5">
              <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-emerald-600 text-white">
                <BookOpenIcon className="h-4 w-4" />
              </span>
              <span className="font-bold text-slate-900">UNLaM Study</span>
            </div>
            <p className="mt-3 max-w-sm text-sm leading-relaxed text-slate-500">
              La comunidad de estudio de Ingeniería en Informática de la UNLaM. Apuntes, exámenes y
              guías creados por estudiantes, para estudiantes.
            </p>
          </div>

          <div>
            <h3 className="text-xs font-semibold uppercase tracking-wider text-slate-500">Explorar</h3>
            <ul className="mt-3 space-y-2 text-sm">
              <li><Link to="/dashboard" className="text-slate-600 hover:text-brand-700">Materias</Link></li>
              <li><Link to="/buscar" className="text-slate-600 hover:text-brand-700">Búsqueda global</Link></li>
              <li><Link to="/ranking" className="text-slate-600 hover:text-brand-700">Ranking</Link></li>
            </ul>
          </div>

          <div>
            <h3 className="text-xs font-semibold uppercase tracking-wider text-slate-500">Comunidad</h3>
            <ul className="mt-3 space-y-2 text-sm">
              <li><Link to="/resources/new" className="text-slate-600 hover:text-brand-700">Compartir apunte</Link></li>
              <li><Link to="/exams/import" className="text-slate-600 hover:text-brand-700">Importar examen</Link></li>
              <li><Link to="/guides/import" className="text-slate-600 hover:text-brand-700">Importar guía</Link></li>
            </ul>
          </div>
        </div>

        <div className="border-t border-slate-100">
          <div className="container-page space-y-2 py-4 text-xs text-slate-500">
            <ProjectDisclaimer />
            <div className="flex flex-wrap items-center justify-between gap-2">
              <span>© {currentYear} UNLaM Study · Proyecto académico independiente</span>
              <span>Hecho por y para estudiantes</span>
            </div>
          </div>
        </div>
      </footer>
    </div>
  )
}

function MenuLink({ to, children }: { to: string; children: ReactNode }) {
  return (
    <Link
      to={to}
      role="menuitem"
      className="flex items-center rounded-lg px-3 py-2 text-sm text-slate-700 transition-colors hover:bg-slate-50"
    >
      {children}
    </Link>
  )
}
