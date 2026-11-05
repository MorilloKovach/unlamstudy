import { useCallback, useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { getMyActivity } from '../api/me'
import { addMySubject, getSubjectsByYear, removeMySubject } from '../api/subjects'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { SubjectCard } from '../components/subjects/SubjectCard'
import { CardSkeleton } from '../components/ui/Feedback'
import {
  BookOpenIcon,
  ClipboardCheckIcon,
  FileTextIcon,
  StarIcon,
  TargetIcon,
} from '../components/ui/Icons'
import { ProgressBar, StatCard } from '../components/ui/StatCard'
import { useToast } from '../components/ui/toastContext'
import type { MyActivity, Subject } from '../types/api'

const todayLabel = new Date().toLocaleDateString('es-AR', {
  weekday: 'long',
  day: 'numeric',
  month: 'long',
})

export function DashboardPage() {
  const { user, isAuthenticated } = useAuth()
  const { showToast } = useToast()
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [activity, setActivity] = useState<MyActivity | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [filter, setFilter] = useState('')

  useEffect(() => {
    let active = true

    const load = async () => {
      const [subjectsResult, activityResult] = await Promise.allSettled([
        getSubjectsByYear(1),
        isAuthenticated ? getMyActivity() : Promise.resolve(null),
      ])

      if (!active) return

      if (subjectsResult.status === 'fulfilled') {
        setSubjects(subjectsResult.value)
        setError(null)
      } else {
        setError('No se pudieron cargar las materias. Verificá que la API esté disponible.')
      }

      if (activityResult.status === 'fulfilled' && activityResult.value) {
        setActivity(activityResult.value)
      }

      setLoading(false)
    }

    void load()
    return () => {
      active = false
    }
  }, [isAuthenticated])

  const handleToggleMine = useCallback(
    async (subject: Subject) => {
      try {
        if (subject.isMine) {
          await removeMySubject(subject.id)
          showToast('info', `Quitaste ${subject.name} de tus materias.`)
        } else {
          await addMySubject(subject.id)
          showToast('success', `Agregaste ${subject.name} a tus materias.`)
        }
        setSubjects((current) =>
          current.map((item) =>
            item.id === subject.id ? { ...item, isMine: !subject.isMine } : item,
          ),
        )
      } catch (cause) {
        showToast(
          'error',
          cause instanceof Error ? cause.message : 'No se pudo actualizar tus materias.',
        )
      }
    },
    [showToast],
  )

  const filtered = useMemo(() => {
    const term = filter.trim().toLowerCase()
    if (!term) return subjects
    return subjects.filter(
      (subject) =>
        subject.name.toLowerCase().includes(term) || subject.code.toLowerCase().includes(term),
    )
  }, [filter, subjects])

  const mySubjects = filtered.filter((subject) => subject.isMine)
  const otherSubjects = filtered.filter((subject) => !subject.isMine)
  const summary = activity?.summary

  return (
    <div className="space-y-8">
      <header className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">
            {todayLabel}
          </p>
          <h1 className="page-title mt-1">
            {isAuthenticated ? `Hola, ${user?.fullName.split(/\s+/)[0] ?? ''}` : 'Materias de primer año'}
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Ingeniería en Informática · UNLaM
          </p>
        </div>

        {isAuthenticated && (
          <div className="flex flex-wrap gap-2">
            <Link to="/resources/new" className="btn btn-secondary btn-sm">
              + Compartir apunte
            </Link>
            <Link to="/buscar" className="btn btn-primary btn-sm">
              Buscar material
            </Link>
          </div>
        )}
      </header>

      {!isAuthenticated && (
        <div className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-brand-100 bg-gradient-to-r from-brand-50 to-white p-5">
          <div>
            <p className="font-semibold text-slate-900">Creá tu cuenta institucional</p>
            <p className="text-sm text-slate-500">
              Guardá tu progreso, marcá tus materias y sumá reputación compartiendo apuntes.
            </p>
          </div>
          <div className="flex gap-2">
            <Link to="/login" className="btn btn-secondary btn-sm">Ingresar</Link>
            <Link to="/register" className="btn btn-primary btn-sm">Registrarme</Link>
          </div>
        </div>
      )}

      {isAuthenticated && summary && (
        <section className="grid grid-cols-2 gap-3 lg:grid-cols-4">
          <StatCard
            label="Exámenes rendidos"
            value={summary.examAttempts}
            hint={`Promedio ${summary.averageExamGrade || '—'}/10`}
            icon={<ClipboardCheckIcon className="h-5 w-5" />}
          />
          <StatCard
            label="Guías completadas"
            value={summary.guidesCompleted}
            hint={`${summary.averageGuidePercentage}% de aciertos`}
            icon={<BookOpenIcon className="h-5 w-5" />}
            tone="emerald"
          />
          <StatCard
            label="Puntos ganados"
            value={summary.totalPointsEarned}
            hint={`sobre ${summary.totalPointsPossible} posibles`}
            icon={<TargetIcon className="h-5 w-5" />}
            tone="sky"
          />
          <StatCard
            label="Reputación"
            value={user?.reputationPoints ?? 0}
            hint="por aportes aprobados"
            icon={<StarIcon className="h-5 w-5" />}
            tone="amber"
          />
        </section>
      )}

      {isAuthenticated && activity && activity.subjects.length > 0 && (
        <section className="card p-5">
          <div className="mb-4 flex items-center justify-between">
            <h2 className="section-title">Tu progreso por materia</h2>
            <Link to="/perfil" className="text-sm font-semibold text-brand-700 hover:underline">
              Ver detalle
            </Link>
          </div>
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {activity.subjects.slice(0, 6).map((subject) => (
              <Link
                key={subject.subjectId}
                to={`/subjects/${subject.subjectId}`}
                className="rounded-xl border border-slate-100 p-3 transition-colors hover:border-brand-200 hover:bg-brand-50/30"
              >
                <div className="flex items-center justify-between gap-2">
                  <p className="truncate text-sm font-semibold text-slate-800">{subject.subjectName}</p>
                  <span className="badge bg-slate-100 text-slate-600">{subject.subjectCode}</span>
                </div>
                <div className="mt-2">
                  <ProgressBar
                    value={subject.averageGrade * 10}
                    label={`${subject.guidesCompleted} guías · ${subject.examsTaken} exámenes`}
                    tone={subject.averageGrade >= 7 ? 'emerald' : subject.averageGrade >= 4 ? 'amber' : 'brand'}
                  />
                </div>
              </Link>
            ))}
          </div>
        </section>
      )}

      {error && (
        <Alert variant="error">{error}</Alert>
      )}

      <section>
        <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="section-title">
              {isAuthenticated && mySubjects.length > 0 ? 'Mis materias' : 'Todas las materias'}
            </h2>
            <p className="text-sm text-slate-500">Elegí una materia para ver apuntes, guías y exámenes.</p>
          </div>

          <div className="relative w-full sm:w-64">
            <span className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400">
              <svg viewBox="0 0 20 20" fill="currentColor" className="h-4 w-4">
                <path fillRule="evenodd" d="M9 3.5a5.5 5.5 0 1 0 0 11 5.5 5.5 0 0 0 0-11ZM2 9a7 7 0 1 1 12.45 4.39l3.08 3.08a.75.75 0 1 1-1.06 1.06l-3.08-3.08A7 7 0 0 1 2 9Z" clipRule="evenodd" />
              </svg>
            </span>
            <input
              type="search"
              value={filter}
              onChange={(event) => setFilter(event.target.value)}
              placeholder="Filtrar materias…"
              className="input pl-9"
              aria-label="Filtrar materias"
            />
          </div>
        </div>

        {loading && (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {Array.from({ length: 6 }).map((_, index) => (
              <CardSkeleton key={index} />
            ))}
          </div>
        )}

        {!loading && filtered.length === 0 && (
          <Alert variant="info">
            {filter ? 'No hay materias que coincidan con tu búsqueda.' : 'Todavía no hay materias cargadas.'}
          </Alert>
        )}

        {!loading && filtered.length > 0 && (
          <>
            {isAuthenticated && mySubjects.length > 0 && (
              <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                {mySubjects.map((subject) => (
                  <SubjectCard
                    key={subject.id}
                    subject={subject}
                    showMenu={isAuthenticated}
                    onToggleMine={handleToggleMine}
                  />
                ))}
              </div>
            )}

            {isAuthenticated && mySubjects.length > 0 && otherSubjects.length > 0 && (
              <h3 className="mb-3 mt-8 text-sm font-semibold uppercase tracking-wide text-slate-400">
                Otras materias
              </h3>
            )}

            {(!isAuthenticated || mySubjects.length === 0) && (
              <p className="mb-3 text-xs text-slate-500">
                {isAuthenticated
                  ? 'Marcá tus materias desde el menú de cada tarjeta para verlas primero.'
                  : 'Ingresá para marcar las materias que estás cursando.'}
              </p>
            )}

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {(isAuthenticated && mySubjects.length > 0 ? otherSubjects : filtered).map((subject) => (
                <SubjectCard
                  key={subject.id}
                  subject={subject}
                  showMenu={isAuthenticated}
                  onToggleMine={handleToggleMine}
                />
              ))}
            </div>
          </>
        )}
      </section>

      {isAuthenticated && (
        <section className="grid gap-4 md:grid-cols-3">
          <Link
            to="/resources/new"
            className="card group flex items-center gap-4 p-5 transition-all hover:-translate-y-0.5 hover:border-brand-200"
          >
            <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-brand-50 text-brand-700">
              <FileTextIcon className="h-5 w-5" />
            </span>
            <div>
              <p className="font-semibold text-slate-900 group-hover:text-brand-700">Compartir un apunte</p>
              <p className="text-xs text-slate-500">Sumá 10 puntos al ser aprobado</p>
            </div>
          </Link>
          <Link
            to="/exams/import"
            className="card group flex items-center gap-4 p-5 transition-all hover:-translate-y-0.5 hover:border-brand-200"
          >
            <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-emerald-50 text-emerald-700">
              <ClipboardCheckIcon className="h-5 w-5" />
            </span>
            <div>
              <p className="font-semibold text-slate-900 group-hover:text-brand-700">Importar examen</p>
              <p className="text-xs text-slate-500">Cargá un parcial o final</p>
            </div>
          </Link>
          <Link
            to="/guides/import"
            className="card group flex items-center gap-4 p-5 transition-all hover:-translate-y-0.5 hover:border-brand-200"
          >
            <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-amber-50 text-amber-700">
              <BookOpenIcon className="h-5 w-5" />
            </span>
            <div>
              <p className="font-semibold text-slate-900 group-hover:text-brand-700">Importar guía</p>
              <p className="text-xs text-slate-500">Creá una guía interactiva</p>
            </div>
          </Link>
        </section>
      )}
    </div>
  )
}
