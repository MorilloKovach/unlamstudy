import { useEffect, useState } from 'react'
import { getLeaderboard } from '../api/discovery'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { ListSkeleton } from '../components/ui/Feedback'
import { MedalIcon, SproutIcon, TrophyIcon } from '../components/ui/Icons'
import type { LeaderboardEntry } from '../types/api'

export function RankingPage() {
  const { user } = useAuth()
  const [entries, setEntries] = useState<LeaderboardEntry[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let active = true

    getLeaderboard(50)
      .then((data) => {
        if (active) {
          setEntries(data)
          setError(null)
        }
      })
      .catch(() => {
        if (active) setError('No se pudo cargar el ranking. Intentá de nuevo más tarde.')
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [])

  const podium = entries.slice(0, 3)
  const rest = entries.slice(3)

  return (
    <div className="space-y-8">
      <header className="text-center">
        <span className="badge bg-amber-50 text-amber-700">
          <TrophyIcon className="h-3.5 w-3.5" />
          Comunidad UNLaM
        </span>
        <h1 className="page-title mt-3">Ranking de estudiantes</h1>
        <p className="mx-auto mt-2 max-w-xl text-sm text-slate-500">
          La reputación se gana compartiendo apuntes, exámenes y guías que la comunidad aprueba.
          Cada aporte aprobado suma 10 puntos.
        </p>
      </header>

      {error && <Alert variant="error">{error}</Alert>}

      {loading && <ListSkeleton rows={6} />}

      {!loading && entries.length === 0 && !error && (
        <div className="card px-6 py-14 text-center">
          <span className="mx-auto flex h-14 w-14 items-center justify-center rounded-2xl bg-emerald-50 text-emerald-700">
            <SproutIcon className="h-7 w-7" />
          </span>
          <h2 className="mt-3 font-semibold text-slate-900">El ranking está esperando su primer aporte</h2>
          <p className="mt-1 text-sm text-slate-500">Compartí material y empezá a sumar reputación.</p>
        </div>
      )}

      {!loading && podium.length > 0 && (
        <section className="grid items-end gap-3 sm:grid-cols-3">
          {[podium[1], podium[0], podium[2]].filter(Boolean).map((entry) => {
            const isWinner = entry.position === 1
            const isCurrentUser = user?.userId === entry.userId
            const heights = isWinner ? 'sm:pt-0' : 'sm:pt-8'
            const medalTones = [
              'bg-amber-100 text-amber-700',
              'bg-slate-200 text-slate-600',
              'bg-orange-100 text-orange-700',
            ]

            return (
              <article
                key={entry.userId}
                className={`card relative overflow-hidden p-6 text-center transition-transform hover:-translate-y-1 ${heights} ${
                  isWinner ? 'border-amber-200 bg-gradient-to-b from-amber-50/80 to-white' : ''
                } ${isCurrentUser ? 'ring-2 ring-brand-300' : ''}`}
              >
                {isWinner && (
                  <div className="pointer-events-none absolute inset-x-0 -top-10 mx-auto h-24 w-40 rounded-full bg-amber-200/40 blur-2xl" />
                )}
                <div className="relative">
                  <span
                    className={`mx-auto flex h-10 w-10 items-center justify-center rounded-full ${
                      medalTones[entry.position - 1] ?? 'bg-slate-100 text-slate-500'
                    }`}
                  >
                    <MedalIcon className="h-5 w-5" />
                  </span>
                  <div
                    className={`mx-auto mt-3 flex h-14 w-14 items-center justify-center rounded-full text-lg font-bold text-white ${
                      isWinner
                        ? 'bg-gradient-to-br from-amber-400 to-amber-600'
                        : 'bg-gradient-to-br from-slate-500 to-slate-700'
                    }`}
                  >
                    {initials(entry.fullName)}
                  </div>
                  <h2 className="mt-3 truncate font-semibold text-slate-900">{entry.fullName}</h2>
                  <p className="text-xs text-slate-400">{entry.approvedContributions} aportes aprobados</p>
                  <p className={`mt-3 text-2xl font-bold ${isWinner ? 'text-amber-600' : 'text-slate-700'}`}>
                    {entry.reputationPoints} pts
                  </p>
                  {isCurrentUser && <span className="badge mt-2 bg-brand-50 text-brand-700">Vos</span>}
                </div>
              </article>
            )
          })}
        </section>
      )}

      {!loading && rest.length > 0 && (
        <section className="card overflow-hidden">
          <div className="border-b border-slate-100 px-5 py-4">
            <h2 className="section-title">Posiciones 4 a {entries.length}</h2>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead>
                <tr className="border-b border-slate-100 bg-slate-50/60 text-xs uppercase tracking-wide text-slate-400">
                  <th className="px-5 py-3 font-semibold">#</th>
                  <th className="px-5 py-3 font-semibold">Estudiante</th>
                  <th className="px-5 py-3 text-right font-semibold">Aportes</th>
                  <th className="px-5 py-3 text-right font-semibold">Reputación</th>
                </tr>
              </thead>
              <tbody>
                {rest.map((entry) => {
                  const isCurrentUser = user?.userId === entry.userId
                  return (
                    <tr
                      key={entry.userId}
                      className={`border-b border-slate-50 last:border-0 ${
                        isCurrentUser ? 'bg-brand-50/50' : 'hover:bg-slate-50/60'
                      }`}
                    >
                      <td className="px-5 py-3 font-semibold text-slate-400">{entry.position}</td>
                      <td className="px-5 py-3">
                        <div className="flex items-center gap-2">
                          <span className="flex h-8 w-8 items-center justify-center rounded-full bg-slate-100 text-xs font-bold text-slate-600">
                            {initials(entry.fullName)}
                          </span>
                          <span className="font-medium text-slate-800">{entry.fullName}</span>
                          {isCurrentUser && <span className="badge bg-brand-50 text-brand-700">Vos</span>}
                        </div>
                      </td>
                      <td className="px-5 py-3 text-right text-slate-500">{entry.approvedContributions}</td>
                      <td className="px-5 py-3 text-right font-semibold text-slate-800">
                        {entry.reputationPoints} pts
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </section>
      )}

      <section className="rounded-2xl border border-dashed border-slate-300 bg-white px-6 py-5 text-center">
        <p className="text-sm font-semibold text-slate-800">¿Cómo subo en el ranking?</p>
        <p className="mx-auto mt-1 max-w-2xl text-sm text-slate-500">
          Compartí apuntes, importá exámenes o creá guías de estudio. Cuando un moderador aprueba tu
          aporte, ganás 10 puntos de reputación.
        </p>
      </section>
    </div>
  )
}

function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase() ?? '')
    .join('')
}
