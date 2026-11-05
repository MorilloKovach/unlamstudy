import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getLeaderboard, getPlatformStats } from '../api/discovery'
import { getSubjectsByYear } from '../api/subjects'
import { useAuth } from '../auth/authContext'
import { Skeleton } from '../components/ui/Feedback'
import {
  ArrowRightIcon,
  BookOpenIcon,
  CheckIcon,
  ClipboardCheckIcon,
  FileTextIcon,
  TrophyIcon,
  UsersIcon,
} from '../components/ui/Icons'
import type { LeaderboardEntry, PlatformStats, Subject } from '../types/api'

const features = [
  {
    icon: <FileTextIcon className="h-6 w-6" />,
    title: 'Apuntes y recursos',
    description:
      'Material compartido por la comunidad y revisado por moderadores. Encontrá lo que necesitás por materia y unidad.',
  },
  {
    icon: <ClipboardCheckIcon className="h-6 w-6" />,
    title: 'Exámenes reales',
    description:
      'Practicá con parciales y finales de cátedra. La corrección es automática y te muestra en qué fallaste.',
  },
  {
    icon: <BookOpenIcon className="h-6 w-6" />,
    title: 'Guías interactivas',
    description:
      'Leé, respondé verdadero/falso y multiple choice. Seguí tu progreso y detectá los temas que necesitás repasar.',
  },
]

const trustItems = [
  'Solo emails institucionales',
  'Moderación comunitaria',
  'Corrección automática',
]

export function LandingPage() {
  const { isAuthenticated, user } = useAuth()
  const [stats, setStats] = useState<PlatformStats | null>(null)
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [leaderboard, setLeaderboard] = useState<LeaderboardEntry[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    let active = true

    Promise.allSettled([getPlatformStats(), getSubjectsByYear(1), getLeaderboard(5)])
      .then(([statsResult, subjectsResult, leaderboardResult]) => {
        if (!active) return
        if (statsResult.status === 'fulfilled') setStats(statsResult.value)
        if (subjectsResult.status === 'fulfilled') setSubjects(subjectsResult.value)
        if (leaderboardResult.status === 'fulfilled') setLeaderboard(leaderboardResult.value)
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [])

  const statItems = [
    { label: 'Materias', value: stats?.subjects ?? '—', icon: <BookOpenIcon className="h-5 w-5" /> },
    {
      label: 'Recursos aprobados',
      value: stats?.approvedResources ?? '—',
      icon: <FileTextIcon className="h-5 w-5" />,
    },
    {
      label: 'Exámenes',
      value: stats?.approvedExams ?? '—',
      icon: <ClipboardCheckIcon className="h-5 w-5" />,
    },
    {
      label: 'Estudiantes',
      value: stats?.students ?? '—',
      icon: <UsersIcon className="h-5 w-5" />,
    },
  ]

  return (
    <div className="space-y-16 pb-8">
      <section className="relative overflow-hidden rounded-3xl border border-institutional-200 bg-gradient-to-br from-white via-white to-emerald-50 px-6 py-12 shadow-sm sm:px-10 sm:py-16 lg:px-14">
        <div className="pointer-events-none absolute -right-24 -top-24 h-80 w-80 rounded-full bg-emerald-100/70 blur-3xl" />
        <div className="pointer-events-none absolute -bottom-32 left-1/3 h-72 w-72 rounded-full bg-emerald-50 blur-3xl" />

        <div className="relative grid items-center gap-10 lg:grid-cols-[1.15fr_0.85fr]">
          <div>
            <span className="badge border border-emerald-200 bg-white/80 text-emerald-700 shadow-sm">
              <BookOpenIcon className="h-3.5 w-3.5" />
              Hecho por estudiantes de la UNLaM
            </span>

            <h1 className="mt-5 max-w-2xl text-4xl font-bold leading-[1.08] tracking-tight text-institutional-800 sm:text-5xl">
              Todo tu primer año, en{' '}
              <span className="text-emerald-700">un solo lugar.</span>
            </h1>

            <p className="mt-5 max-w-xl text-base leading-relaxed text-institutional-600">
              Apuntes, exámenes y guías de estudio de Ingeniería en Informática. Practicá, seguí tu
              progreso y aprendé junto a la comunidad.
            </p>

            <div className="mt-7 flex flex-wrap gap-3">
              <Link
                to={isAuthenticated ? '/dashboard' : '/register'}
                className="btn btn-primary"
              >
                {isAuthenticated ? `Ir a mis materias, ${firstName(user?.fullName)}` : 'Empezar gratis'}
                <ArrowRightIcon className="h-4 w-4" />
              </Link>
              <Link to="/dashboard" className="btn btn-secondary">
                Explorar materias
              </Link>
            </div>

            <div className="mt-8 flex flex-wrap gap-x-6 gap-y-2 text-xs font-medium text-institutional-600">
              {trustItems.map((item) => (
                <span key={item} className="inline-flex items-center gap-1.5">
                  <CheckIcon className="h-3.5 w-3.5 text-emerald-600" />
                  {item}
                </span>
              ))}
            </div>
          </div>

          <div className="relative hidden lg:block">
            <div className="absolute -right-4 -top-6 h-40 w-40 rounded-full bg-emerald-200/40 blur-2xl" />

            <div className="relative rotate-1 rounded-2xl border border-institutional-200 bg-white p-5 shadow-xl shadow-institutional-900/5">
              <div className="flex items-center justify-between gap-3">
                <span className="badge bg-emerald-50 text-emerald-700">
                  <CheckIcon className="h-3.5 w-3.5" />
                  Práctica completada
                </span>
                <span className="text-xs text-institutional-500">Álgebra · 1° parcial</span>
              </div>

              <div className="mt-4 flex items-end gap-2">
                <p className="text-4xl font-bold tracking-tight text-institutional-900">8,5</p>
                <p className="pb-1 text-sm text-institutional-500">Nota estimada · 17/20 puntos</p>
              </div>

              <div className="mt-4 h-2 overflow-hidden rounded-full bg-institutional-100">
                <div className="h-full w-[85%] rounded-full bg-gradient-to-r from-emerald-500 to-emerald-400" />
              </div>

              <div className="mt-5 grid grid-cols-3 gap-2 text-center">
                {[
                  ['12', 'temas'],
                  ['96', 'preguntas'],
                  ['3', 'guías'],
                ].map(([value, label]) => (
                  <div
                    key={label}
                    className="rounded-xl border border-institutional-100 bg-institutional-50 px-2 py-2"
                  >
                    <p className="text-sm font-semibold text-institutional-800">{value}</p>
                    <p className="text-[10px] uppercase tracking-wide text-institutional-400">
                      {label}
                    </p>
                  </div>
                ))}
              </div>
            </div>

            <div className="relative ml-auto -mt-3 w-64 -rotate-1 rounded-2xl border border-institutional-200 bg-white p-4 shadow-xl shadow-institutional-900/10">
              <div className="flex items-center gap-2">
                <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-emerald-50 text-emerald-700">
                  <TrophyIcon className="h-4 w-4" />
                </span>
                <div>
                  <p className="text-xs font-semibold text-institutional-800">Top de la semana</p>
                  <p className="text-[10px] text-institutional-500">Ranking por reputación</p>
                </div>
              </div>
              <p className="mt-2 truncate text-sm font-semibold text-institutional-800">
                {leaderboard[0]?.fullName ?? 'Comunidad UNLaM'}
              </p>
              <p className="text-xs text-institutional-500">
                {leaderboard[0]?.reputationPoints ?? 0} puntos ·{' '}
                {leaderboard[0]?.approvedContributions ?? 0} aportes
              </p>
            </div>
          </div>
        </div>
      </section>

      <section className="grid grid-cols-2 gap-3 sm:gap-4 lg:grid-cols-4">
        {statItems.map((item) => (
          <div key={item.label} className="card flex items-center gap-4 p-4 sm:p-5">
            <span className="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl bg-emerald-50 text-emerald-700">
              {item.icon}
            </span>
            <div className="min-w-0">
              <p className="text-xl font-bold tracking-tight text-institutional-900 sm:text-2xl">
                {item.value}
              </p>
              <p className="text-xs font-medium leading-snug text-institutional-500">{item.label}</p>
            </div>
          </div>
        ))}
      </section>

      <section>
        <div className="mb-6 max-w-2xl">
          <p className="text-xs font-semibold uppercase tracking-widest text-emerald-700">
            Una plataforma completa
          </p>
          <h2 className="mt-2 text-2xl font-bold tracking-tight text-institutional-900 sm:text-3xl">
            Estudiá mejor, no más horas
          </h2>
          <p className="mt-2 text-sm leading-relaxed text-institutional-500">
            Centralizamos el material de la carrera y te damos herramientas para practicar y medir tu
            progreso real.
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-3">
          {features.map((feature) => (
            <article
              key={feature.title}
              className="card group p-6 transition-all hover:-translate-y-0.5 hover:shadow-md"
            >
              <span className="flex h-12 w-12 items-center justify-center rounded-2xl bg-emerald-50 text-emerald-700 transition-transform group-hover:scale-105">
                {feature.icon}
              </span>
              <h3 className="mt-4 font-semibold text-institutional-900">{feature.title}</h3>
              <p className="mt-2 text-sm leading-relaxed text-institutional-500">
                {feature.description}
              </p>
            </article>
          ))}
        </div>
      </section>

      <section className="grid gap-6 lg:grid-cols-[1.2fr_0.8fr]">
        <div>
          <div className="mb-4 flex items-end justify-between gap-4">
            <div>
              <h2 className="section-title">Materias de primer año</h2>
              <p className="text-sm text-institutional-500">Elegí una materia y empezá a estudiar.</p>
            </div>
            <Link
              to="/dashboard"
              className="inline-flex items-center gap-1 text-sm font-semibold text-emerald-700 hover:underline"
            >
              Ver todas
              <ArrowRightIcon className="h-3.5 w-3.5" />
            </Link>
          </div>

          <div className="grid gap-3 sm:grid-cols-2">
            {loading &&
              Array.from({ length: 4 }).map((_, index) => (
                <div key={index} className="card p-4">
                  <Skeleton className="h-4 w-16" />
                  <Skeleton className="mt-3 h-5 w-3/4" />
                  <Skeleton className="mt-2 h-3 w-1/2" />
                </div>
              ))}

            {!loading &&
              subjects.slice(0, 6).map((subject) => (
                <Link
                  key={subject.id}
                  to={`/subjects/${subject.id}`}
                  className="card group flex items-center justify-between gap-3 p-4 transition-all hover:-translate-y-0.5 hover:border-emerald-200 hover:shadow-md"
                >
                  <div className="min-w-0">
                    <span className="badge bg-emerald-50 text-emerald-700">{subject.code}</span>
                    <h3 className="mt-1.5 truncate font-semibold text-institutional-900 group-hover:text-emerald-700">
                      {subject.name}
                    </h3>
                    <p className="text-xs text-institutional-400">{subject.units.length} unidades</p>
                  </div>
                  <span className="text-institutional-300 transition-transform group-hover:translate-x-0.5 group-hover:text-emerald-600">
                    <ArrowRightIcon className="h-4 w-4" />
                  </span>
                </Link>
              ))}

            {!loading && subjects.length === 0 && (
              <div className="card col-span-full flex flex-col items-center justify-center px-6 py-10 text-center">
                <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-emerald-50 text-emerald-700">
                  <BookOpenIcon className="h-5 w-5" />
                </span>
                <p className="mt-3 text-sm font-semibold text-institutional-800">
                  No pudimos cargar las materias
                </p>
                <p className="mt-1 text-xs text-institutional-500">
                  Revisá la conexión con el servidor e intentá de nuevo.
                </p>
              </div>
            )}
          </div>
        </div>

        <div className="card p-5">
          <div className="flex items-center justify-between gap-3">
            <h2 className="section-title">Top estudiantes</h2>
            <Link to="/ranking" className="text-sm font-semibold text-emerald-700 hover:underline">
              Ranking
            </Link>
          </div>
          <p className="mt-1 text-xs text-institutional-500">Reputación por aportes aprobados.</p>

          <ol className="mt-4 space-y-2">
            {loading &&
              Array.from({ length: 5 }).map((_, index) => (
                <li key={index} className="flex items-center gap-3 py-2">
                  <Skeleton className="h-8 w-8 rounded-full" />
                  <div className="flex-1 space-y-1.5">
                    <Skeleton className="h-3.5 w-2/3" />
                    <Skeleton className="h-3 w-1/3" />
                  </div>
                </li>
              ))}

            {!loading && leaderboard.length === 0 && (
              <li className="py-6 text-center text-sm text-institutional-500">
                Todavía no hay aportes aprobados.
              </li>
            )}

            {!loading &&
              leaderboard.map((entry) => (
                <li key={entry.userId} className="flex items-center gap-3 rounded-xl px-1 py-2">
                  <span
                    className={`flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-xs font-bold ${
                      entry.position === 1
                        ? 'bg-amber-100 text-amber-700'
                        : entry.position === 2
                          ? 'bg-slate-200 text-slate-700'
                          : entry.position === 3
                            ? 'bg-orange-100 text-orange-700'
                            : 'bg-slate-50 text-slate-500'
                    }`}
                  >
                    {entry.position}
                  </span>
                  <div className="min-w-0 flex-1">
                    <p className="truncate text-sm font-medium text-institutional-800">
                      {entry.fullName}
                    </p>
                    <p className="text-xs text-institutional-400">
                      {entry.approvedContributions} aportes
                    </p>
                  </div>
                  <span className="text-sm font-semibold text-institutional-700">
                    {entry.reputationPoints} pts
                  </span>
                </li>
              ))}
          </ol>
        </div>
      </section>

      <section className="relative overflow-hidden rounded-3xl border border-institutional-200 bg-white px-6 py-10 text-center shadow-sm sm:px-10">
        <div className="pointer-events-none absolute inset-x-0 -top-24 mx-auto h-48 w-96 rounded-full bg-emerald-100/60 blur-3xl" />
        <div className="relative">
          <h2 className="text-2xl font-bold tracking-tight text-institutional-900">
            Tu próximo parcial empieza acá
          </h2>
          <p className="mx-auto mt-2 max-w-xl text-sm text-institutional-500">
            Sumate a la comunidad, compartí tus apuntes y ayudá a que entre todos tengamos mejores
            materiales de estudio.
          </p>
          <div className="mt-6 flex flex-wrap justify-center gap-3">
            <Link to={isAuthenticated ? '/perfil' : '/register'} className="btn btn-primary">
              {isAuthenticated ? 'Ver mi progreso' : 'Crear mi cuenta'}
            </Link>
            <Link to="/ranking" className="btn btn-secondary">
              Ver ranking
            </Link>
          </div>
        </div>
      </section>
    </div>
  )
}

function firstName(fullName?: string): string {
  return fullName?.split(/\s+/)[0] ?? ''
}
