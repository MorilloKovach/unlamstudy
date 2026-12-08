import { useCallback, useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { getMyActivity } from '../api/me'
import {
  addMySubject,
  clearSubjectApproval,
  getAllSubjects,
  markSubjectApproved,
  removeMySubject,
} from '../api/subjects'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { SubjectCard } from '../components/subjects/SubjectCard'
import { CardSkeleton } from '../components/ui/Feedback'
import {
  BookOpenIcon,
  ClipboardCheckIcon,
  FileTextIcon,
  MedalIcon,
  SearchIcon,
  StarIcon,
  TargetIcon,
} from '../components/ui/Icons'
import { ProgressBar, StatCard } from '../components/ui/StatCard'
import { useToast } from '../components/ui/toastContext'
import { averageSubjectGrade, filterSubjects, groupSubjects } from '../lib/subjects'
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
        getAllSubjects(),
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
      if (subject.isApproved) {
        throw new Error('La materia ya está aprobada. Quitá la aprobación si querés cursarla.')
      }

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
    },
    [showToast],
  )

  const handleMarkApproved = useCallback(
    async (subject: Subject, grade: number | null) => {
      await markSubjectApproved(subject.id, grade)
      setSubjects((current) =>
        current.map((item) =>
          item.id === subject.id
            ? { ...item, isMine: false, isApproved: true, grade }
            : item,
        ),
      )
      showToast(
        'success',
        grade === null
          ? `Marcaste ${subject.name} como aprobada sin nota.`
          : `Marcaste ${subject.name} como aprobada con nota ${grade}.`,
      )
    },
    [showToast],
  )

  const handleClearApproval = useCallback(
    async (subject: Subject) => {
      await clearSubjectApproval(subject.id)
      setSubjects((current) =>
        current.map((item) =>
          item.id === subject.id
            ? { ...item, isMine: false, isApproved: false, grade: null }
            : item,
        ),
      )
      showToast(
        'info',
        `${subject.name} quedó libre. Agregala a "Mis materias" si la volvés a cursar.`,
      )
    },
    [showToast],
  )

  const filtered = useMemo(() => filterSubjects(subjects, filter), [filter, subjects])
  const { inProgress, approved, catalog } = useMemo(() => groupSubjects(filtered), [filtered])
  const approvedAverage = useMemo(
    () => averageSubjectGrade(subjects.filter((subject) => subject.isApproved)),
    [subjects],
  )
  const searching = filter.trim().length > 0
  const summary = activity?.summary

  return (
    <div className="space-y-8">
      <header className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">
            {todayLabel}
          </p>
          <h1 className="page-title mt-1">
            {isAuthenticated ? `Hola, ${user?.fullName.split(/\s+/)[0] ?? ''}` : 'Materias de la carrera'}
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
              {isAuthenticated ? 'Mis materias' : 'Materias de la carrera'}
            </h2>
            <p className="text-sm text-slate-500">
              {isAuthenticated
                ? 'Las materias que estás cursando tienen prioridad. Las aprobadas están en la sección siguiente.'
                : 'Elegí una materia para ver apuntes, guías y exámenes.'}
            </p>
          </div>

          <div className="relative w-full sm:w-64">
            <span className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-400">
              <SearchIcon className="h-4 w-4" />
            </span>
            <input
              type="search"
              value={filter}
              onChange={(event) => setFilter(event.target.value)}
              placeholder="Filtrar por nombre o código…"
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
            {searching ? 'No hay materias que coincidan con tu búsqueda.' : 'Todavía no hay materias cargadas.'}
          </Alert>
        )}

        {!loading && filtered.length > 0 && !isAuthenticated && (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {catalog.map((subject) => (
              <SubjectCard
                key={subject.id}
                subject={subject}
                showMenu={false}
                onToggleMine={handleToggleMine}
                onMarkApproved={handleMarkApproved}
                onClearApproval={handleClearApproval}
              />
            ))}
          </div>
        )}

        {!loading && filtered.length > 0 && isAuthenticated && (
          <div className="space-y-8">
            {(!searching || inProgress.length > 0) && (
              <div>
                <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2">
                    <h3 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
                      En curso
                    </h3>
                    <span className="badge bg-emerald-50 text-emerald-700">
                      {inProgress.length} {inProgress.length === 1 ? 'materia' : 'materias'}
                    </span>
                  </div>
                  <p className="text-xs text-slate-400">Tu vista principal</p>
                </div>

                {inProgress.length === 0 ? (
                  <div className="rounded-2xl border border-dashed border-slate-300 bg-white px-5 py-6 text-center">
                    <p className="text-sm font-medium text-slate-700">
                      Todavía no marcaste materias en curso.
                    </p>
                    <p className="mt-1 text-xs text-slate-500">
                      Usá el menú de cada tarjeta para agregarlas a “Mis materias”.
                    </p>
                  </div>
                ) : (
                  <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                    {inProgress.map((subject) => (
                      <SubjectCard
                        key={subject.id}
                        subject={subject}
                        showMenu
                        onToggleMine={handleToggleMine}
                        onMarkApproved={handleMarkApproved}
                        onClearApproval={handleClearApproval}
                      />
                    ))}
                  </div>
                )}
              </div>
            )}

            {(!searching || approved.length > 0) && (
              <div className="rounded-2xl border border-sky-100 bg-sky-50/30 p-4 sm:p-5">
                <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2">
                    <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-sky-100 text-sky-700">
                      <MedalIcon className="h-4 w-4" />
                    </span>
                    <div>
                      <h3 className="text-sm font-semibold uppercase tracking-wide text-sky-800">
                        Materias aprobadas
                      </h3>
                      <p className="text-xs text-sky-700/70">
                        {approvedAverage === null
                          ? 'Todavía no cargaste notas finales.'
                          : `Promedio ${approvedAverage.toLocaleString('es-AR', {
                              minimumFractionDigits: 2,
                              maximumFractionDigits: 2,
                            })} · Las materias sin nota no promedian.`}
                      </p>
                    </div>
                  </div>
                  <span className="badge bg-white text-sky-700 ring-1 ring-sky-100">
                    {approved.length} {approved.length === 1 ? 'materia' : 'materias'}
                  </span>
                </div>

                {approved.length === 0 ? (
                  <div className="rounded-xl border border-dashed border-sky-200 bg-white/70 px-5 py-6 text-center">
                    <p className="text-sm font-medium text-slate-700">
                      Todavía no tenés materias aprobadas.
                    </p>
                    <p className="mt-1 text-xs text-slate-500">
                      Podés aprobar cualquier materia desde el menú de su tarjeta, con o sin nota.
                    </p>
                  </div>
                ) : (
                  <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                    {approved.map((subject) => (
                      <SubjectCard
                        key={subject.id}
                        subject={subject}
                        showMenu
                        onToggleMine={handleToggleMine}
                        onMarkApproved={handleMarkApproved}
                        onClearApproval={handleClearApproval}
                      />
                    ))}
                  </div>
                )}
              </div>
            )}

            {(!searching || catalog.length > 0) && (
              <div>
                <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2">
                    <h3 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
                      Explorar materias
                    </h3>
                    <span className="badge bg-slate-100 text-slate-600">
                      {catalog.length} {catalog.length === 1 ? 'materia' : 'materias'}
                    </span>
                  </div>
                  <p className="text-xs text-slate-400">
                    Aprobalas o agregalas a “Mis materias” desde su menú.
                  </p>
                </div>

                {catalog.length === 0 ? (
                  <div className="rounded-2xl border border-dashed border-slate-200 bg-white px-5 py-6 text-center text-sm text-slate-500">
                    Ya marcaste todas las materias del plan.
                  </div>
                ) : (
                  <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                    {catalog.map((subject) => (
                      <SubjectCard
                        key={subject.id}
                        subject={subject}
                        showMenu
                        onToggleMine={handleToggleMine}
                        onMarkApproved={handleMarkApproved}
                        onClearApproval={handleClearApproval}
                      />
                    ))}
                  </div>
                )}
              </div>
            )}
          </div>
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
