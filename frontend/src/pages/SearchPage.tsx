import { useEffect, useMemo, useState } from 'react'
import type { ComponentType } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { searchAll } from '../api/discovery'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { EmptyState, ListSkeleton, Skeleton } from '../components/ui/Feedback'
import {
  BookOpenIcon,
  ClipboardCheckIcon,
  FileTextIcon,
  SearchIcon,
} from '../components/ui/Icons'
import { formatDate } from '../lib/format'
import type { SearchResult, SearchResultKind, SearchResults, Subject } from '../types/api'

const kindMeta: Record<
  SearchResultKind,
  {
    label: string
    icon: ComponentType<{ className?: string }>
    tone: string
    href: (item: SearchResult) => string
  }
> = {
  Subject: {
    label: 'Materia',
    icon: BookOpenIcon,
    tone: 'bg-brand-50 text-brand-700',
    href: (item) => `/subjects/${item.id}`,
  },
  Guide: {
    label: 'Guía',
    icon: BookOpenIcon,
    tone: 'bg-emerald-50 text-emerald-700',
    href: (item) => `/guides/${item.id}`,
  },
  Exam: {
    label: 'Examen',
    icon: ClipboardCheckIcon,
    tone: 'bg-amber-50 text-amber-700',
    href: (item) => `/exams/${item.id}`,
  },
  Resource: {
    label: 'Apunte',
    icon: FileTextIcon,
    tone: 'bg-sky-50 text-sky-700',
    href: (item) => item.url ?? `/subjects/${item.subjectId}`,
  },
}

type Filter = 'All' | SearchResultKind

const filters: { id: Filter; label: string }[] = [
  { id: 'All', label: 'Todo' },
  { id: 'Subject', label: 'Materias' },
  { id: 'Guide', label: 'Guías' },
  { id: 'Exam', label: 'Exámenes' },
  { id: 'Resource', label: 'Apuntes' },
]

export function SearchPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const initialQuery = searchParams.get('q') ?? ''
  const [query, setQuery] = useState(initialQuery)
  const [debounced, setDebounced] = useState(initialQuery)
  const [results, setResults] = useState<SearchResults | null>(null)
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [loading, setLoading] = useState(initialQuery.trim().length >= 2)
  const [error, setError] = useState<string | null>(null)
  const [filter, setFilter] = useState<Filter>('All')

  useEffect(() => {
    getSubjectsByYear(1).then(setSubjects).catch(() => setSubjects([]))
  }, [])

  useEffect(() => {
    const timer = window.setTimeout(() => {
      const term = query.trim()

      if (term.length >= 2) {
        if (term !== debounced) {
          setLoading(true)
          setError(null)
          setSearchParams({ q: term }, { replace: true })
        }
      } else {
        setSearchParams({}, { replace: true })
        setResults(null)
        setError(null)
        setLoading(false)
      }

      setDebounced(term)
    }, 350)

    return () => window.clearTimeout(timer)
  }, [debounced, query, setSearchParams])

  useEffect(() => {
    if (debounced.length < 2) return

    let active = true

    searchAll(debounced, 12)
      .then((data) => {
        if (active) setResults(data)
      })
      .catch(() => {
        if (active) setError('No se pudo completar la búsqueda. Intentá de nuevo.')
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [debounced])

  const filtered = useMemo(() => {
    if (!results) return []
    return filter === 'All'
      ? results.results
      : results.results.filter((result) => result.kind === filter)
  }, [filter, results])

  const counts = useMemo(() => {
    const map: Record<string, number> = {}
    for (const result of results?.results ?? []) {
      map[result.kind] = (map[result.kind] ?? 0) + 1
    }
    return map
  }, [results])

  return (
    <div className="space-y-6">
      <header>
        <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">Búsqueda global</p>
        <h1 className="page-title mt-1">Encontrá lo que necesitás</h1>
        <p className="mt-1 text-sm text-slate-500">
          Buscá por materia, título o descripción en apuntes, guías y exámenes.
        </p>
      </header>

      <div className="card p-3 sm:p-4">
        <div className="relative">
          <span className="pointer-events-none absolute left-4 top-1/2 -translate-y-1/2 text-slate-400">
            <svg viewBox="0 0 20 20" fill="currentColor" className="h-5 w-5">
              <path fillRule="evenodd" d="M9 3.5a5.5 5.5 0 1 0 0 11 5.5 5.5 0 0 0 0-11ZM2 9a7 7 0 1 1 12.45 4.39l3.08 3.08a.75.75 0 1 1-1.06 1.06l-3.08-3.08A7 7 0 0 1 2 9Z" clipRule="evenodd" />
            </svg>
          </span>
          <input
            type="search"
            autoFocus
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Ej.: álgebra, parcial 1, matrices…"
            className="input border-transparent bg-slate-50 py-3 pl-11 pr-4 text-base shadow-none"
          />
          {query && (
            <button
              type="button"
              onClick={() => setQuery('')}
              className="absolute right-3 top-1/2 -translate-y-1/2 rounded-md p-1 text-slate-400 hover:bg-slate-200 hover:text-slate-600"
              aria-label="Limpiar búsqueda"
            >
              ×
            </button>
          )}
        </div>

        <div className="mt-3 flex gap-1 overflow-x-auto">
          {filters.map((item) => {
            const count = item.id === 'All' ? results?.total ?? 0 : counts[item.id] ?? 0
            return (
              <button
                key={item.id}
                type="button"
                onClick={() => setFilter(item.id)}
                className={`shrink-0 rounded-lg px-3 py-1.5 text-sm font-medium transition-colors ${
                  filter === item.id
                    ? 'bg-brand-50 text-brand-700'
                    : 'text-slate-500 hover:bg-slate-100 hover:text-slate-800'
                }`}
              >
                {item.label}
                {results && (
                  <span className="ml-1.5 text-[10px] font-bold text-slate-400">{count}</span>
                )}
              </button>
            )
          })}
        </div>
      </div>

      {error && <Alert variant="error">{error}</Alert>}

      {loading && <ListSkeleton rows={5} />}

      {!loading && debounced.length > 0 && debounced.length < 2 && (
        <Alert variant="info">Escribí al menos dos caracteres para buscar.</Alert>
      )}

      {!loading && results && results.total === 0 && (
        <EmptyState
          icon={<SearchIcon className="h-7 w-7" />}
          title={`Sin resultados para “${results.query}”`}
          description="Probá con otra palabra o revisá la ortografía. También podés explorar las materias."
          action={
            <Link to="/dashboard" className="btn btn-primary btn-sm">
              Ver materias
            </Link>
          }
        />
      )}

      {!loading && filtered.length > 0 && (
        <section>
          <p className="mb-3 text-sm text-slate-500">
            {results?.total} {results?.total === 1 ? 'resultado' : 'resultados'} para{' '}
            <span className="font-semibold text-slate-700">“{results?.query}”</span>
          </p>
          <div className="space-y-2">
            {filtered.map((result) => {
              const meta = kindMeta[result.kind]
              const Icon = meta.icon
              const external = result.kind === 'Resource'
              return (
                <Link
                  key={`${result.kind}-${result.id}`}
                  to={meta.href(result)}
                  target={external ? '_blank' : undefined}
                  rel={external ? 'noreferrer' : undefined}
                  className="card group flex items-start gap-4 p-4 transition-all hover:-translate-y-0.5 hover:border-brand-200 hover:shadow-md"
                >
                  <span className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl ${meta.tone}`}>
                    <Icon className="h-5 w-5" />
                  </span>
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className={`badge ${meta.tone}`}>{meta.label}</span>
                      {result.kind !== 'Subject' && (
                        <span className="text-xs font-medium text-slate-400">{result.subjectName}</span>
                      )}
                    </div>
                    <h2 className="mt-1 font-semibold text-slate-900 group-hover:text-brand-700">
                      {result.title}
                    </h2>
                    <p className="mt-0.5 line-clamp-1 text-sm text-slate-500">{result.subtitle}</p>
                    <p className="mt-1 text-xs text-slate-400">{formatDate(result.createdAt)}</p>
                  </div>
                  <span className="mt-3 shrink-0 text-slate-300 transition-transform group-hover:translate-x-0.5 group-hover:text-brand-500">
                    →
                  </span>
                </Link>
              )
            })}
          </div>
        </section>
      )}

      {!loading && !results && (
        <section className="grid gap-6 lg:grid-cols-[1.4fr_0.6fr]">
          <div>
            <h2 className="section-title mb-3">Explorá por materia</h2>
            <div className="grid gap-3 sm:grid-cols-2">
              {subjects.slice(0, 6).map((subject) => (
                <Link
                  key={subject.id}
                  to={`/subjects/${subject.id}`}
                  className="card group flex items-center justify-between gap-3 p-4 transition-all hover:border-brand-200"
                >
                  <div className="min-w-0">
                    <span className="badge bg-brand-50 text-brand-700">{subject.code}</span>
                    <p className="mt-1 truncate font-semibold text-slate-900 group-hover:text-brand-700">
                      {subject.name}
                    </p>
                  </div>
                  <span className="text-slate-300 group-hover:text-brand-500">→</span>
                </Link>
              ))}
              {subjects.length === 0 && (
                <div className="card p-4">
                  <Skeleton className="h-4 w-16" />
                  <Skeleton className="mt-2 h-5 w-2/3" />
                </div>
              )}
            </div>
          </div>

          <div className="card h-fit p-5">
            <h2 className="section-title">Búsquedas frecuentes</h2>
            <p className="mt-1 text-sm text-slate-500">Atajos para empezar.</p>
            <div className="mt-4 flex flex-wrap gap-2">
              {['Álgebra', 'Matrices', 'Parcial 1', 'Inglés', 'Análisis', 'Programación'].map((term) => (
                <button
                  key={term}
                  type="button"
                  onClick={() => setQuery(term)}
                  className="rounded-full border border-slate-200 px-3 py-1.5 text-xs font-medium text-slate-600 transition-colors hover:border-brand-200 hover:bg-brand-50 hover:text-brand-700"
                >
                  {term}
                </button>
              ))}
            </div>
          </div>
        </section>
      )}
    </div>
  )
}
