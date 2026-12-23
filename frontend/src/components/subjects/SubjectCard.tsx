import { useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { parseGradeInput, SUBJECT_GRADES } from '../../lib/subjects'
import type { Subject } from '../../types/api'

interface SubjectCardProps {
  subject: Subject
  /** Muestra el menú de tres puntos (solo con sesión iniciada). */
  showMenu: boolean
  onToggleMine: (subject: Subject) => Promise<void>
  onMarkApproved: (subject: Subject, grade: number | null) => Promise<void>
  onClearApproval: (subject: Subject) => Promise<void>
}

export function SubjectCard({
  subject,
  showMenu,
  onToggleMine,
  onMarkApproved,
  onClearApproval,
}: SubjectCardProps) {
  const [menuOpen, setMenuOpen] = useState(false)
  const [busy, setBusy] = useState(false)
  const [grade, setGrade] = useState(subject.grade?.toString() ?? '')
  const [error, setError] = useState<string | null>(null)
  const menuRef = useRef<HTMLDivElement>(null)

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

  const runAction = async (action: () => Promise<void>) => {
    setBusy(true)
    setError(null)
    try {
      await action()
      setMenuOpen(false)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No se pudo actualizar la materia.')
    } finally {
      setBusy(false)
    }
  }

  const handleSaveGrade = () => {
    const parsed = parseGradeInput(grade)
    if (!parsed.ok) {
      setError(parsed.error)
      return
    }

    void runAction(() => onMarkApproved(subject, parsed.grade))
  }

  const toggleMenu = () => {
    setError(null)
    if (!menuOpen) {
      setGrade(subject.grade?.toString() ?? '')
    }
    setMenuOpen((open) => !open)
  }

  return (
    <div className="card group relative transition-all hover:-translate-y-0.5 hover:border-accent-border hover:shadow-md">
      <Link to={`/subjects/${subject.id}`} className="block p-5">
        <div className="flex items-start justify-between gap-3">
          <span className="badge bg-accent-soft text-accent-text">{subject.code}</span>
          {subject.isApproved ? (
            <span className="badge bg-info-soft text-info">
              Aprobada{subject.grade !== null ? ` · Nota ${subject.grade}` : ' · Sin nota'}
            </span>
          ) : (
            subject.isMine && (
              <span className="badge bg-success-soft text-success">
                <span className="h-1.5 w-1.5 rounded-full bg-success-solid" />
                Cursando
              </span>
            )
          )}
        </div>
        <h2 className="mt-3 pr-6 font-semibold tracking-tight text-primary group-hover:text-accent-text">
          {subject.name}
        </h2>
        <p className="mt-1 text-sm text-muted">
          Año {subject.year} · {subject.units.length}{' '}
          {subject.units.length === 1 ? 'unidad' : 'unidades'}
        </p>
        <div className="mt-4 flex items-center justify-between border-t border-line-faint pt-3 text-xs">
          <span className="text-muted">Apuntes · guías · exámenes</span>
          <span className="font-semibold text-accent-text opacity-0 transition-opacity group-hover:opacity-100">
            Abrir →
          </span>
        </div>
      </Link>

      {showMenu && (
        <div ref={menuRef} className="absolute right-3 top-3">
          <button
            type="button"
            aria-label="Opciones de la materia"
            aria-haspopup="menu"
            aria-expanded={menuOpen}
            onClick={toggleMenu}
            className="rounded-full p-1.5 text-faint transition-colors hover:bg-inset hover:text-secondary"
          >
            <svg viewBox="0 0 20 20" fill="currentColor" className="h-5 w-5" aria-hidden="true">
              <circle cx="10" cy="4" r="1.75" />
              <circle cx="10" cy="10" r="1.75" />
              <circle cx="10" cy="16" r="1.75" />
            </svg>
          </button>

          {menuOpen && (
            <div
              role="menu"
              className="absolute right-0 z-20 mt-1 w-64 rounded-xl border border-line bg-elevated p-1 shadow-pop"
            >
              {subject.isApproved ? (
                <>
                  <div className="px-3 pb-1 pt-2">
                    <p className="text-xs font-semibold uppercase tracking-wide text-muted">
                      Nota final
                    </p>
                    <p className="mt-0.5 text-[11px] text-muted">
                      Opcional, entera de 4 a 10. No afecta tus exámenes.
                    </p>
                  </div>
                  <div className="flex items-center gap-2 px-2 pb-2">
                    <select
                      value={grade}
                      onChange={(event) => setGrade(event.target.value)}
                      disabled={busy}
                      aria-label={`Nota final de ${subject.name}`}
                      className="input h-9 flex-1 py-1 text-sm"
                    >
                      <option value="">Sin nota</option>
                      {SUBJECT_GRADES.map((value) => (
                        <option key={value} value={value}>
                          {value}
                        </option>
                      ))}
                    </select>
                    <button
                      type="button"
                      disabled={busy}
                      onClick={handleSaveGrade}
                      className="btn btn-primary btn-sm"
                    >
                      Guardar
                    </button>
                  </div>
                  <button
                    type="button"
                    role="menuitem"
                    disabled={busy}
                    onClick={() => void runAction(() => onClearApproval(subject))}
                    className="flex w-full items-center gap-2 rounded-lg px-3 py-2 text-left text-sm text-danger transition-colors hover:bg-danger-soft disabled:cursor-not-allowed disabled:opacity-60"
                  >
                    Quitar aprobación
                  </button>
                </>
              ) : (
                <>
                  <div className="px-3 pb-1 pt-2">
                    <p className="text-xs font-semibold uppercase tracking-wide text-muted">
                      Marcar como aprobada
                    </p>
                    <p className="mt-0.5 text-[11px] text-muted">
                      Podés dejarla sin nota o cargar una nota entera de 4 a 10.
                    </p>
                  </div>
                  <div className="flex items-center gap-2 px-2 pb-2">
                    <select
                      value={grade}
                      onChange={(event) => setGrade(event.target.value)}
                      disabled={busy}
                      aria-label={`Nota final de ${subject.name}`}
                      className="input h-9 flex-1 py-1 text-sm"
                    >
                      <option value="">Sin nota</option>
                      {SUBJECT_GRADES.map((value) => (
                        <option key={value} value={value}>
                          {value}
                        </option>
                      ))}
                    </select>
                    <button
                      type="button"
                      disabled={busy}
                      onClick={handleSaveGrade}
                      className="btn btn-primary btn-sm"
                    >
                      Aprobar
                    </button>
                  </div>
                  <div className="my-1 border-t border-line-faint" />
                  <button
                    type="button"
                    role="menuitem"
                    disabled={busy}
                    onClick={() => void runAction(() => onToggleMine(subject))}
                    className="flex w-full items-center gap-2 rounded-lg px-3 py-2 text-left text-sm text-secondary transition-colors hover:bg-inset disabled:cursor-not-allowed disabled:opacity-60"
                  >
                    <svg
                      viewBox="0 0 24 24"
                      fill={subject.isMine ? 'currentColor' : 'none'}
                      stroke="currentColor"
                      strokeWidth="1.5"
                      className={`h-4 w-4 ${subject.isMine ? 'text-warning-solid' : 'text-faint'}`}
                      aria-hidden="true"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M11.48 3.5a.56.56 0 0 1 1.04 0l2.13 5.11 5.52.44a.56.56 0 0 1 .32.99l-4.2 3.6 1.28 5.38a.56.56 0 0 1-.84.61L12 16.73l-4.73 2.9a.56.56 0 0 1-.84-.61l1.28-5.38-4.2-3.6a.56.56 0 0 1 .32-.99l5.52-.44 2.13-5.11Z"
                      />
                    </svg>
                    {subject.isMine ? 'Quitar de mis materias' : 'Agregar a mis materias'}
                  </button>
                </>
              )}

              {error && <p className="px-3 pb-2 pt-1 text-xs text-danger">{error}</p>}
            </div>
          )}
        </div>
      )}
    </div>
  )
}
