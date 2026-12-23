import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { changePassword, getMyActivity, getMySubmissions, getProfile, updateProfile } from '../api/me'
import { clearSubjectApproval, markSubjectApproved } from '../api/subjects'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { ThemeModeSelector } from '../components/ThemeToggle'
import { EmptyState, ListSkeleton, Skeleton } from '../components/ui/Feedback'
import {
  BookOpenIcon,
  CheckIcon,
  ClipboardCheckIcon,
  TargetIcon,
  UploadIcon,
} from '../components/ui/Icons'
import { ProgressBar, StatCard } from '../components/ui/StatCard'
import { useToast } from '../components/ui/toastContext'
import { formatDate, resourceStatusLabels } from '../lib/format'
import {
  averageSubjectGrade,
  parseGradeInput,
  setApprovedSubjectGrade,
  SUBJECT_GRADES,
} from '../lib/subjects'
import type {
  ApprovedSubject,
  MyActivity,
  MySubmissions,
  SubmissionKind,
  UserProfile,
} from '../types/api'

type Tab = 'summary' | 'submissions' | 'account'

const tabs: { id: Tab; label: string }[] = [
  { id: 'summary', label: 'Resumen' },
  { id: 'submissions', label: 'Mis aportes' },
  { id: 'account', label: 'Cuenta' },
]

const kindLabels: Record<SubmissionKind, string> = {
  Resource: 'Apunte',
  Exam: 'Examen',
  Guide: 'Guía',
}

const statusStyles: Record<string, string> = {
  Approved: 'bg-success-soft text-success',
  Pending: 'bg-warning-soft text-warning',
  Rejected: 'bg-danger-soft text-danger',
}

export function ProfilePage() {
  const { refreshProfile } = useAuth()
  const { showToast } = useToast()
  const [profile, setProfile] = useState<UserProfile | null>(null)
  const [activity, setActivity] = useState<MyActivity | null>(null)
  const [submissions, setSubmissions] = useState<MySubmissions | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [tab, setTab] = useState<Tab>('summary')

  useEffect(() => {
    let active = true

    Promise.allSettled([getProfile(), getMyActivity(), getMySubmissions()]).then(
      ([profileResult, activityResult, submissionsResult]) => {
        if (!active) return

        if (profileResult.status === 'fulfilled') {
          setProfile(profileResult.value)
          setError(null)
        } else {
          setError('No se pudo cargar tu perfil. Probá recargar la página.')
        }

        if (activityResult.status === 'fulfilled') setActivity(activityResult.value)
        if (submissionsResult.status === 'fulfilled') setSubmissions(submissionsResult.value)
        setLoading(false)
      },
    )

    return () => {
      active = false
    }
  }, [])

  const handleProfileSaved = (updated: UserProfile) => {
    setProfile(updated)
    void refreshProfile().catch(() => undefined)
    showToast('success', 'Tus datos se actualizaron correctamente.')
  }

  const handleGradeUpdated = (subjectId: string, grade: number | null) => {
    setProfile((current) => {
      if (!current) return current

      const approvedSubjects = setApprovedSubjectGrade(current.approvedSubjects, subjectId, grade)
      return {
        ...current,
        approvedSubjects,
        averageSubjectGrade: averageSubjectGrade(approvedSubjects),
      }
    })
  }

  const handleApprovalRemoved = (subjectId: string) => {
    setProfile((current) => {
      if (!current) return current

      const approvedSubjects = current.approvedSubjects.filter(
        (subject) => subject.subjectId !== subjectId,
      )
      return {
        ...current,
        approvedSubjects,
        approvedSubjectCount: approvedSubjects.length,
        averageSubjectGrade: averageSubjectGrade(approvedSubjects),
      }
    })
  }

  if (loading) {
    return (
      <div className="space-y-5">
        <div className="card flex items-center gap-4 p-6">
          <Skeleton className="h-16 w-16 rounded-2xl" />
          <div className="flex-1 space-y-2">
            <Skeleton className="h-6 w-1/3" />
            <Skeleton className="h-4 w-1/2" />
          </div>
        </div>
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
          {Array.from({ length: 4 }).map((_, index) => (
            <Skeleton key={index} className="h-24" />
          ))}
        </div>
        <ListSkeleton rows={3} />
      </div>
    )
  }

  if (error || !profile) {
    return <Alert variant="error">{error ?? 'No se pudo cargar el perfil.'}</Alert>
  }

  const initials = profile.fullName
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase() ?? '')
    .join('')

  return (
    <div className="space-y-6">
      <header className="card relative overflow-hidden p-6 sm:p-7">
        <div className="pointer-events-none absolute -right-16 -top-16 h-48 w-48 rounded-full bg-accent-soft blur-2xl" />
        <div className="relative flex flex-wrap items-center gap-5">
          <span className="flex h-16 w-16 items-center justify-center rounded-2xl bg-gradient-to-br from-emerald-600 to-emerald-900 text-xl font-bold text-white shadow-card">
            {initials || <BookOpenIcon className="h-6 w-6" />}
          </span>
          <div className="min-w-0 flex-1">
            <div className="flex flex-wrap items-center gap-2">
              <h1 className="text-2xl font-bold tracking-tight text-primary">{profile.fullName}</h1>
              <span className="badge bg-accent-soft text-accent-text">{roleLabel(profile.role)}</span>
            </div>
            <p className="mt-0.5 truncate text-sm text-muted">{profile.email}</p>
            <p className="mt-1 text-xs text-faint">Miembro desde {formatDate(profile.createdAt)}</p>
          </div>
          <div className="flex gap-2">
            <div className="rounded-xl bg-warning-soft px-4 py-2 text-center">
              <p className="text-xl font-bold text-warning">{profile.reputationPoints}</p>
              <p className="text-[10px] font-semibold uppercase tracking-wide text-warning">
                Reputación
              </p>
            </div>
            <div className="rounded-xl bg-success-soft px-4 py-2 text-center">
              <p className="text-xl font-bold text-success">{profile.approvedContributions}</p>
              <p className="text-[10px] font-semibold uppercase tracking-wide text-success">
                Aportes
              </p>
            </div>
            <div className="rounded-xl bg-info-soft px-4 py-2 text-center">
              <p className="text-xl font-bold text-info">
                {profile.averageSubjectGrade === null
                  ? '—'
                  : profile.averageSubjectGrade.toLocaleString('es-AR', {
                      minimumFractionDigits: 2,
                      maximumFractionDigits: 2,
                    })}
              </p>
              <p className="text-[10px] font-semibold uppercase tracking-wide text-info">
                Promedio · {profile.approvedSubjectCount}{' '}
                {profile.approvedSubjectCount === 1 ? 'materia' : 'materias'}
              </p>
            </div>
          </div>
        </div>
      </header>

      <div className="flex gap-1 rounded-xl border border-line bg-surface p-1 shadow-card">
        {tabs.map((item) => (
          <button
            key={item.id}
            type="button"
            onClick={() => setTab(item.id)}
            className={`flex-1 rounded-lg px-4 py-2.5 text-sm font-semibold transition-colors ${
              tab === item.id ? 'bg-accent text-white shadow-sm' : 'text-secondary hover:bg-inset'
            }`}
          >
            {item.label}
          </button>
        ))}
      </div>

      <div className="animate-fade-in">
        {tab === 'summary' && (
          <SummaryTab
            activity={activity}
            profile={profile}
            onGradeUpdated={handleGradeUpdated}
            onApprovalRemoved={handleApprovalRemoved}
          />
        )}
        {tab === 'submissions' && <SubmissionsTab submissions={submissions} />}
        {tab === 'account' && <AccountTab profile={profile} onSaved={handleProfileSaved} />}
      </div>
    </div>
  )
}

function SummaryTab({
  activity,
  profile,
  onGradeUpdated,
  onApprovalRemoved,
}: {
  activity: MyActivity | null
  profile: UserProfile
  onGradeUpdated: (subjectId: string, grade: number | null) => void
  onApprovalRemoved: (subjectId: string) => void
}) {
  return (
    <div className="space-y-6">
      <ApprovedSubjectsCard
        profile={profile}
        onGradeUpdated={onGradeUpdated}
        onApprovalRemoved={onApprovalRemoved}
      />

      {activity ? (
        <ActivityDetails activity={activity} />
      ) : (
        <Alert variant="info">Todavía no pudimos cargar tu actividad.</Alert>
      )}
    </div>
  )
}

function ActivityDetails({ activity }: { activity: MyActivity }) {
  const { summary, recent, subjects } = activity

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
        <StatCard
          label="Exámenes"
          value={summary.examAttempts}
          hint="intentos guardados"
          icon={<ClipboardCheckIcon className="h-5 w-5" />}
        />
        <StatCard
          label="Guías"
          value={summary.guidesCompleted}
          hint="completadas"
          icon={<BookOpenIcon className="h-5 w-5" />}
          tone="emerald"
        />
        <StatCard
          label="Promedio exámenes"
          value={summary.averageExamGrade || '—'}
          hint="sobre 10"
          icon={<TargetIcon className="h-5 w-5" />}
          tone="sky"
        />
        <StatCard
          label="Aciertos en guías"
          value={`${summary.averageGuidePercentage}%`}
          hint="promedio"
          icon={<CheckIcon className="h-5 w-5" />}
          tone="amber"
        />
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        <section className="card p-5">
          <h2 className="section-title">Actividad reciente</h2>
          <p className="mt-1 text-sm text-muted">Tus últimos exámenes y guías.</p>

          {recent.length === 0 ? (
            <div className="mt-4 rounded-xl border border-dashed border-line-strong p-6 text-center text-sm text-muted">
              Todavía no registraste actividad. ¡Empezá con una práctica!
            </div>
          ) : (
            <ul className="mt-4 space-y-2">
              {recent.slice(0, 8).map((item) => (
                <li key={`${item.type}-${item.targetId}-${item.createdAt}`}>
                  <Link
                    to={item.type === 'Exam' ? `/exams/${item.targetId}` : `/guides/${item.targetId}`}
                    className="flex items-center gap-3 rounded-xl border border-line-faint p-3 transition-colors hover:border-accent-border hover:bg-accent-soft/30"
                  >
                    <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-subtle text-muted">
                      {item.type === 'Exam' ? (
                        <ClipboardCheckIcon className="h-4 w-4" />
                      ) : (
                        <BookOpenIcon className="h-4 w-4" />
                      )}
                    </span>
                    <div className="min-w-0 flex-1">
                      <p className="truncate text-sm font-medium text-primary">{item.title}</p>
                      <p className="text-xs text-faint">
                        {item.subjectName} · {formatDate(item.createdAt)}
                      </p>
                    </div>
                    <span className="shrink-0 text-right">
                      <span className="block text-sm font-bold text-primary">
                        {item.type === 'Exam' ? `${item.grade ?? '—'}/10` : `${item.percentage}%`}
                      </span>
                      <span className="block text-[10px] text-faint">
                        {item.score}/{item.total}
                      </span>
                    </span>
                  </Link>
                </li>
              ))}
            </ul>
          )}
        </section>

        <section className="card p-5">
          <h2 className="section-title">Progreso por materia</h2>
          <p className="mt-1 text-sm text-muted">Tu promedio y actividad en cada materia.</p>

          {subjects.length === 0 ? (
            <div className="mt-4 rounded-xl border border-dashed border-line-strong p-6 text-center text-sm text-muted">
              Cuando rindas exámenes o completes guías vas a ver tu progreso acá.
            </div>
          ) : (
            <div className="mt-4 space-y-4">
              {subjects.map((subject) => (
                <Link
                  key={subject.subjectId}
                  to={`/subjects/${subject.subjectId}`}
                  className="block rounded-xl border border-line-faint p-3 transition-colors hover:border-accent-border hover:bg-accent-soft/30"
                >
                  <div className="mb-2 flex items-center justify-between gap-2">
                    <p className="truncate text-sm font-semibold text-primary">{subject.subjectName}</p>
                    <span className="badge bg-inset text-secondary">{subject.subjectCode}</span>
                  </div>
                  <ProgressBar
                    value={subject.averageGrade * 10}
                    label={`${subject.guidesCompleted} guías · ${subject.examsTaken} exámenes`}
                    tone={subject.averageGrade >= 7 ? 'emerald' : subject.averageGrade >= 4 ? 'amber' : 'brand'}
                  />
                </Link>
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  )
}

function ApprovedSubjectsCard({
  profile,
  onGradeUpdated,
  onApprovalRemoved,
}: {
  profile: UserProfile
  onGradeUpdated: (subjectId: string, grade: number | null) => void
  onApprovalRemoved: (subjectId: string) => void
}) {
  const formattedAverage =
    profile.averageSubjectGrade === null
      ? '—'
      : profile.averageSubjectGrade.toLocaleString('es-AR', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })

  return (
    <section className="card p-5">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <h2 className="section-title">Materias aprobadas</h2>
          <p className="mt-1 text-sm text-muted">
            Notas finales de acta, con o sin nota cargada. Podés editarlas sin desaprobar la materia.
          </p>
        </div>
        <div className="rounded-xl bg-info-soft px-4 py-2 text-center">
          <p className="text-xl font-bold text-info">{formattedAverage}</p>
          <p className="text-[10px] font-semibold uppercase tracking-wide text-info">
            Promedio · {profile.approvedSubjectCount}{' '}
            {profile.approvedSubjectCount === 1 ? 'materia' : 'materias'}
          </p>
        </div>
      </div>

      {profile.approvedSubjects.length === 0 ? (
        <div className="mt-4 rounded-xl border border-dashed border-line-strong p-6 text-center text-sm text-muted">
          Todavía no marcaste materias aprobadas. Podés hacerlo desde el menú de cada materia
          en el dashboard.
        </div>
      ) : (
        <ul className="mt-4 divide-y divide-line-faint">
          {profile.approvedSubjects.map((subject) => (
            <ApprovedSubjectRow
              key={subject.subjectId}
              subject={subject}
              onGradeUpdated={onGradeUpdated}
              onApprovalRemoved={onApprovalRemoved}
            />
          ))}
        </ul>
      )}
    </section>
  )
}

function ApprovedSubjectRow({
  subject,
  onGradeUpdated,
  onApprovalRemoved,
}: {
  subject: ApprovedSubject
  onGradeUpdated: (subjectId: string, grade: number | null) => void
  onApprovalRemoved: (subjectId: string) => void
}) {
  const { showToast } = useToast()
  const [grade, setGrade] = useState(subject.grade?.toString() ?? '')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const parsed = parseGradeInput(grade)
  const unchanged = parsed.ok && parsed.grade === subject.grade

  const handleSave = async () => {
    if (!parsed.ok) {
      setError(parsed.error)
      return
    }

    setError(null)
    setSaving(true)
    try {
      await markSubjectApproved(subject.subjectId, parsed.grade)
      onGradeUpdated(subject.subjectId, parsed.grade)
      showToast(
        'success',
        parsed.grade === null
          ? `${subject.name} quedó aprobada sin nota.`
          : `Guardamos la nota ${parsed.grade} de ${subject.name}.`,
      )
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No se pudo actualizar la nota.')
    } finally {
      setSaving(false)
    }
  }

  const handleRemove = async () => {
    setError(null)
    setSaving(true)
    try {
      await clearSubjectApproval(subject.subjectId)
      onApprovalRemoved(subject.subjectId)
      showToast('info', `Quitaste ${subject.name} de tus materias aprobadas.`)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No se pudo quitar la aprobación.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <li className="py-3">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <span className="badge bg-inset text-secondary">{subject.code}</span>
            <span className="text-xs text-faint">Año {subject.year}</span>
            {subject.grade === null ? (
              <span className="badge bg-warning-soft text-warning">Sin nota</span>
            ) : (
              <span className="badge bg-info-soft text-info">Nota {subject.grade}</span>
            )}
          </div>
          <Link
            to={`/subjects/${subject.subjectId}`}
            className="mt-1 block truncate text-sm font-semibold text-primary hover:text-accent-text"
          >
            {subject.name}
          </Link>
          <p className="text-xs text-faint">Aprobada el {formatDate(subject.approvedAt)}</p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <label className="sr-only" htmlFor={`approved-grade-${subject.subjectId}`}>
            Nota final de {subject.name}
          </label>
          <select
            id={`approved-grade-${subject.subjectId}`}
            value={grade}
            onChange={(event) => setGrade(event.target.value)}
            disabled={saving}
            className="input h-9 w-28 py-1 text-sm"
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
            onClick={() => void handleSave()}
            disabled={saving || unchanged}
            className="btn btn-primary btn-sm"
          >
            {saving ? 'Guardando…' : 'Guardar'}
          </button>
          <button
            type="button"
            onClick={() => void handleRemove()}
            disabled={saving}
            className="btn btn-secondary btn-sm text-danger"
          >
            Quitar
          </button>
        </div>
      </div>
      {error && <p className="mt-2 text-xs text-danger">{error}</p>}
    </li>
  )
}

function SubmissionsTab({ submissions }: { submissions: MySubmissions | null }) {
  const [filter, setFilter] = useState<'All' | 'Pending' | 'Approved' | 'Rejected'>('All')

  const filtered = useMemo(() => {
    if (!submissions) return []
    return filter === 'All'
      ? submissions.items
      : submissions.items.filter((item) => item.status === filter)
  }, [filter, submissions])

  if (!submissions) {
    return <Alert variant="info">No se pudieron cargar tus aportes.</Alert>
  }

  return (
    <div className="space-y-4">
      <div className="grid grid-cols-3 gap-3">
        <div className="card p-4 text-center">
          <p className="text-2xl font-bold text-warning">{submissions.pending}</p>
          <p className="text-xs font-medium text-muted">Pendientes</p>
        </div>
        <div className="card p-4 text-center">
          <p className="text-2xl font-bold text-success">{submissions.approved}</p>
          <p className="text-xs font-medium text-muted">Aprobados</p>
        </div>
        <div className="card p-4 text-center">
          <p className="text-2xl font-bold text-danger">{submissions.rejected}</p>
          <p className="text-xs font-medium text-muted">Rechazados</p>
        </div>
      </div>

      <div className="flex flex-wrap gap-1 rounded-xl border border-line bg-surface p-1">
        {(['All', 'Pending', 'Approved', 'Rejected'] as const).map((item) => (
          <button
            key={item}
            type="button"
            onClick={() => setFilter(item)}
            className={`rounded-lg px-3 py-1.5 text-sm font-medium transition-colors ${
              filter === item ? 'bg-accent-soft text-accent-text' : 'text-muted hover:bg-inset'
            }`}
          >
            {item === 'All' ? 'Todos' : resourceStatusLabels[item]}
          </button>
        ))}
      </div>

      {filtered.length === 0 ? (
        <EmptyState
          icon={<UploadIcon className="h-7 w-7" />}
          title={submissions.items.length === 0 ? 'Todavía no compartiste material' : 'No hay aportes en este estado'}
          description="Compartí un apunte, examen o guía y sumá reputación cuando sea aprobado."
          action={
            <Link to="/resources/new" className="btn btn-primary btn-sm">
              Compartir apunte
            </Link>
          }
        />
      ) : (
        <div className="space-y-2">
          {filtered.map((submission) => (
            <article key={`${submission.kind}-${submission.id}`} className="card p-4">
              <div className="flex flex-wrap items-start justify-between gap-3">
                <div className="min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="badge bg-inset text-secondary">{kindLabels[submission.kind]}</span>
                    <span className={`badge ${statusStyles[submission.status] ?? 'bg-inset text-secondary'}`}>
                      {resourceStatusLabels[submission.status]}
                    </span>
                    <span className="text-xs text-faint">{submission.subjectName}</span>
                  </div>
                  <h3 className="mt-1.5 font-semibold text-primary">{submission.title}</h3>
                  <p className="text-xs text-faint">
                    Enviado el {formatDate(submission.createdAt)}
                    {submission.reviewedAt ? ` · Revisado el ${formatDate(submission.reviewedAt)}` : ''}
                  </p>
                  {submission.status === 'Rejected' && submission.reviewNote && (
                    <div className="mt-2 rounded-lg border border-danger-border bg-danger-soft px-3 py-2 text-xs text-danger">
                      <span className="font-semibold">Motivo del rechazo:</span> {submission.reviewNote}
                    </div>
                  )}
                </div>
                <Link
                  to={
                    submission.kind === 'Guide'
                      ? `/guides/${submission.id}`
                      : submission.kind === 'Exam'
                        ? `/exams/${submission.id}`
                        : `/subjects/${submission.subjectId}`
                  }
                  className="btn btn-secondary btn-sm shrink-0"
                >
                  Ver
                </Link>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  )
}

function AccountTab({
  profile,
  onSaved,
}: {
  profile: UserProfile
  onSaved: (updated: UserProfile) => void
}) {
  const { showToast } = useToast()
  const [fullName, setFullName] = useState(profile.fullName)
  const [savingName, setSavingName] = useState(false)
  const [nameError, setNameError] = useState<string | null>(null)

  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [repeatPassword, setRepeatPassword] = useState('')
  const [savingPassword, setSavingPassword] = useState(false)
  const [passwordError, setPasswordError] = useState<string | null>(null)

  const handleName = async (event: FormEvent) => {
    event.preventDefault()
    setNameError(null)
    setSavingName(true)
    try {
      const updated = await updateProfile(fullName)
      onSaved(updated)
    } catch (cause) {
      setNameError(cause instanceof Error ? cause.message : 'No se pudo actualizar tu nombre.')
    } finally {
      setSavingName(false)
    }
  }

  const handlePassword = async (event: FormEvent) => {
    event.preventDefault()
    setPasswordError(null)

    if (newPassword !== repeatPassword) {
      setPasswordError('Las contraseñas nuevas no coinciden.')
      return
    }

    setSavingPassword(true)
    try {
      await changePassword(currentPassword, newPassword)
      setCurrentPassword('')
      setNewPassword('')
      setRepeatPassword('')
      showToast('success', 'Tu contraseña se actualizó correctamente.')
    } catch (cause) {
      setPasswordError(cause instanceof Error ? cause.message : 'No se pudo cambiar la contraseña.')
    } finally {
      setSavingPassword(false)
    }
  }

  return (
    <div className="grid gap-6 lg:grid-cols-2">
      <section className="card p-6">
        <h2 className="section-title">Datos personales</h2>
        <p className="mt-1 text-sm text-muted">Actualizá tu nombre visible en la comunidad.</p>

        {nameError && <div className="mt-4"><Alert variant="error">{nameError}</Alert></div>}

        <form onSubmit={handleName} className="mt-5 space-y-4">
          <div>
            <label className="label" htmlFor="profile-email">Email institucional</label>
            <input id="profile-email" value={profile.email} disabled className="input" />
            <p className="mt-1 text-xs text-faint">El email no se puede modificar.</p>
          </div>
          <div>
            <label className="label" htmlFor="profile-name">Nombre completo</label>
            <input
              id="profile-name"
              value={fullName}
              onChange={(event) => setFullName(event.target.value)}
              className="input"
              required
              maxLength={120}
            />
          </div>
          <button type="submit" disabled={savingName || fullName.trim() === profile.fullName} className="btn btn-primary">
            {savingName ? 'Guardando…' : 'Guardar cambios'}
          </button>
        </form>
      </section>

      <section className="card p-6">
        <h2 className="section-title">Seguridad</h2>
        <p className="mt-1 text-sm text-muted">Cambiá tu contraseña periódicamente.</p>

        {passwordError && <div className="mt-4"><Alert variant="error">{passwordError}</Alert></div>}

        <form onSubmit={handlePassword} className="mt-5 space-y-4">
          <div>
            <label className="label" htmlFor="current-password">Contraseña actual</label>
            <input
              id="current-password"
              type="password"
              value={currentPassword}
              onChange={(event) => setCurrentPassword(event.target.value)}
              className="input"
              required
              autoComplete="current-password"
            />
          </div>
          <div>
            <label className="label" htmlFor="new-password">Nueva contraseña</label>
            <input
              id="new-password"
              type="password"
              value={newPassword}
              onChange={(event) => setNewPassword(event.target.value)}
              className="input"
              required
              minLength={10}
              maxLength={72}
              autoComplete="new-password"
            />
            <p className="mt-1 text-xs text-faint">Mínimo 10 caracteres.</p>
          </div>
          <div>
            <label className="label" htmlFor="repeat-password">Repetir nueva contraseña</label>
            <input
              id="repeat-password"
              type="password"
              value={repeatPassword}
              onChange={(event) => setRepeatPassword(event.target.value)}
              className="input"
              required
              minLength={10}
              maxLength={72}
              autoComplete="new-password"
            />
          </div>
          <button type="submit" disabled={savingPassword} className="btn btn-primary">
            {savingPassword ? 'Actualizando…' : 'Cambiar contraseña'}
          </button>
        </form>
      </section>

      <section className="card p-6 lg:col-span-2">
        <h2 className="section-title">Apariencia</h2>
        <p className="mt-1 text-sm text-muted">
          Elegí cómo se ve la interfaz. El modo Sistema sigue la configuración de tu dispositivo.
        </p>
        <div className="mt-4">
          <ThemeModeSelector />
        </div>
      </section>
    </div>
  )
}

function roleLabel(role: UserProfile['role']): string {
  if (role === 'Admin') return 'Administrador'
  if (role === 'Moderator') return 'Moderador'
  return 'Estudiante'
}
