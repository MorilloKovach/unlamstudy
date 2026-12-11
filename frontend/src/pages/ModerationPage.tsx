import { useCallback, useEffect, useState } from 'react'
import type { ComponentType } from 'react'
import { Link } from 'react-router-dom'
import { ApiError } from '../api/client'
import {
  approveExam,
  approveGuide,
  approveNoteProposal,
  approveResource,
  approveUnitProposal,
  getPendingExams,
  getPendingGuides,
  getPendingNoteProposals,
  getPendingResources,
  getPendingUnitProposals,
  rejectExam,
  rejectGuide,
  rejectNoteProposal,
  rejectResource,
  rejectUnitProposal,
} from '../api/moderation'
import { useAuth } from '../auth/authContext'
import { Alert } from '../components/Alert'
import { MarkdownView } from '../components/markdown/MarkdownView'
import { EmptyState, ListSkeleton } from '../components/ui/Feedback'
import {
  BookOpenIcon,
  CheckIcon,
  ClipboardCheckIcon,
  FileTextIcon,
  LayersIcon,
  PencilIcon,
  RefreshIcon,
} from '../components/ui/Icons'
import { useToast } from '../components/ui/toastContext'
import { examTypeLabels, formatDate, resourceTypeLabels } from '../lib/format'
import type {
  ExamSummary,
  GuideSummary,
  NoteEditProposal,
  Resource,
  UnitProposal,
} from '../types/api'

type ModerationTab = 'resources' | 'proposals' | 'exams' | 'guides' | 'units'

const moderationTabs: {
  id: ModerationTab
  label: string
  icon: ComponentType<{ className?: string }>
}[] = [
  { id: 'resources', label: 'Apuntes', icon: FileTextIcon },
  { id: 'proposals', label: 'Propuestas', icon: PencilIcon },
  { id: 'exams', label: 'Exámenes', icon: ClipboardCheckIcon },
  { id: 'guides', label: 'Guías', icon: BookOpenIcon },
  { id: 'units', label: 'Unidades', icon: LayersIcon },
]

interface RejectTarget {
  id: string
  title: string
  reason: string
}

export function ModerationPage() {
  const [tab, setTab] = useState<ModerationTab>('resources')

  return (
    <div className="space-y-6">
      <header className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">Moderación</p>
          <h1 className="page-title mt-1">Panel de moderación</h1>
          <p className="mt-1 text-sm text-slate-500">
            Revisá los aportes pendientes de la comunidad. Al aprobar un apunte nuevo o una
            estructura de unidades, el autor gana 10 puntos; al aprobar una edición, 5.
          </p>
        </div>
        <span className="badge bg-amber-50 text-amber-700">Solo Moderadores y Admins</span>
      </header>

      <div className="flex gap-1 overflow-x-auto rounded-xl border border-slate-200 bg-white p-1 shadow-sm">
        {moderationTabs.map(({ id, label, icon: Icon }) => (
          <button
            key={id}
            type="button"
            onClick={() => setTab(id)}
            className={`flex shrink-0 items-center gap-2 rounded-lg px-4 py-2.5 text-sm font-semibold transition-colors ${
              tab === id ? 'bg-emerald-600 text-white shadow-sm' : 'text-slate-600 hover:bg-slate-100'
            }`}
          >
            <Icon className="h-4 w-4" />
            {label}
          </button>
        ))}
      </div>

      <div className="animate-fade-in">
        {tab === 'resources' && <ResourcesModeration />}
        {tab === 'proposals' && <ProposalsModeration />}
        {tab === 'exams' && <ExamsModeration />}
        {tab === 'guides' && <GuidesModeration />}
        {tab === 'units' && <UnitsModeration />}
      </div>
    </div>
  )
}

function ResourcesModeration() {
  const { showToast } = useToast()
  const [resources, setResources] = useState<Resource[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<string | null>(null)
  const [rejectTarget, setRejectTarget] = useState<RejectTarget | null>(null)

  const load = useCallback(() => {
    return getPendingResources()
      .then((data) => {
        setResources(data)
        setError(null)
      })
      .catch(() => setError('No se pudieron cargar los recursos pendientes.'))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const handleApprove = async (resource: Resource) => {
    setBusyId(resource.id)
    setError(null)
    try {
      await approveResource(resource.id)
      setResources((current) => current.filter((item) => item.id !== resource.id))
      showToast('success', `Recurso aprobado: “${resource.title}”. +10 pts para su autor.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo aprobar el recurso.')
    } finally {
      setBusyId(null)
    }
  }

  const handleReject = async (resource: Resource, reason: string) => {
    setBusyId(resource.id)
    setError(null)
    try {
      await rejectResource(resource.id, reason.trim() ? reason.trim() : null)
      setResources((current) => current.filter((item) => item.id !== resource.id))
      setRejectTarget(null)
      showToast('info', `Recurso rechazado: “${resource.title}”.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo rechazar el recurso.')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div>
      <ModerationToolbar loading={loading} onRefresh={() => { setLoading(true); void load() }} />

      {error && <div className="mb-4"><Alert variant="error">{error}</Alert></div>}
      {loading && <ListSkeleton rows={3} />}

      {!loading && !error && resources.length === 0 && (
        <EmptyState icon={<CheckIcon className="h-7 w-7 text-emerald-600" />} title="No hay apuntes pendientes" description="Todo al día. Los nuevos aportes van a aparecer acá." />
      )}

      {!loading && resources.length > 0 && (
        <div className="space-y-3">
          {resources.map((resource) => (
            <article key={resource.id} className="card p-5">
              <div className="flex flex-wrap items-start justify-between gap-4">
                <div className="min-w-0">
                  <span className="badge bg-brand-50 text-brand-700">{resourceTypeLabels[resource.resourceType]}</span>
                  <h2 className="mt-2 font-semibold text-slate-900">{resource.title}</h2>
                  <p className="text-xs text-slate-400">Enviado el {formatDate(resource.createdAt)}</p>
                  {resource.resourceType === 'Note' ? (
                    <div className="mt-3 max-h-72 overflow-y-auto rounded-xl border border-slate-200 bg-slate-50 px-4 py-3">
                      <MarkdownView content={resource.content ?? ''} />
                    </div>
                  ) : resource.url ? (
                    <a
                      href={resource.url}
                      target="_blank"
                      rel="noreferrer noopener"
                      className="mt-2 inline-block break-all text-sm font-medium text-brand-600 hover:underline"
                    >
                      {resource.url}
                    </a>
                  ) : null}
                </div>
                <Actions
                  busy={busyId === resource.id}
                  onApprove={() => void handleApprove(resource)}
                  onReject={() => setRejectTarget({ id: resource.id, title: resource.title, reason: '' })}
                />
              </div>
            </article>
          ))}
        </div>
      )}

      <RejectDialog
        open={rejectTarget !== null}
        title={rejectTarget?.title ?? ''}
        busy={busyId !== null}
        onChange={(reason) => setRejectTarget((current) => (current ? { ...current, reason } : current))}
        onClose={() => setRejectTarget(null)}
        onConfirm={() => {
          const resource = resources.find((item) => item.id === rejectTarget?.id)
          if (resource && rejectTarget) void handleReject(resource, rejectTarget.reason)
        }}
      />
    </div>
  )
}

function ProposalsModeration() {
  const { showToast } = useToast()
  const [proposals, setProposals] = useState<NoteEditProposal[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<string | null>(null)
  const [rejectTarget, setRejectTarget] = useState<RejectTarget | null>(null)

  const load = useCallback(() => {
    return getPendingNoteProposals()
      .then((data) => {
        setProposals(data)
        setError(null)
      })
      .catch(() => setError('No se pudieron cargar las propuestas pendientes.'))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const handleApprove = async (proposal: NoteEditProposal) => {
    setBusyId(proposal.id)
    setError(null)
    try {
      await approveNoteProposal(proposal.id)
      setProposals((current) => current.filter((item) => item.id !== proposal.id))
      showToast(
        'success',
        `Edición aprobada: “${proposal.proposedTitle}”. +5 pts para ${proposal.authorName}.`,
      )
    } catch (cause) {
      setError(
        cause instanceof ApiError
          ? cause.message
          : 'No se pudo aprobar la propuesta. Si el apunte cambió, pedile al autor que la rehaga.',
      )
    } finally {
      setBusyId(null)
    }
  }

  const handleReject = async (proposal: NoteEditProposal, reason: string) => {
    setBusyId(proposal.id)
    setError(null)
    try {
      await rejectNoteProposal(proposal.id, reason.trim() ? reason.trim() : null)
      setProposals((current) => current.filter((item) => item.id !== proposal.id))
      setRejectTarget(null)
      showToast('info', `Propuesta rechazada: “${proposal.proposedTitle}”.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo rechazar la propuesta.')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div>
      <ModerationToolbar loading={loading} onRefresh={() => { setLoading(true); void load() }} />

      {error && <div className="mb-4"><Alert variant="error">{error}</Alert></div>}
      {loading && <ListSkeleton rows={3} />}

      {!loading && !error && proposals.length === 0 && (
        <EmptyState
          icon={<CheckIcon className="h-7 w-7 text-emerald-600" />}
          title="No hay propuestas pendientes"
          description="Las mejoras que envíen los alumnos van a aparecer acá para compararlas con la versión publicada."
        />
      )}

      {!loading && proposals.length > 0 && (
        <div className="space-y-4">
          {proposals.map((proposal) => (
            <article key={proposal.id} className="card overflow-hidden">
              <div className="flex flex-wrap items-start justify-between gap-4 border-b border-slate-100 px-5 py-4">
                <div className="min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="badge bg-brand-50 text-brand-700">Propuesta de edición</span>
                    <span className="text-[11px] font-medium text-slate-400">
                      {proposal.subjectName} · U{proposal.unitNumber}: {proposal.unitTitle}
                    </span>
                  </div>
                  <h2 className="mt-2 font-semibold text-slate-900">{proposal.proposedTitle}</h2>
                  <p className="text-xs text-slate-400">
                    Enviada por <span className="font-medium text-slate-600">{proposal.authorName}</span>{' '}
                    el {formatDate(proposal.createdAt)} · versión base {proposal.baseVersion}
                  </p>
                  {proposal.changeSummary && (
                    <p className="mt-2 rounded-lg bg-slate-50 px-3 py-2 text-sm text-slate-600">
                      <span className="font-semibold text-slate-700">Motivo: </span>
                      {proposal.changeSummary}
                    </p>
                  )}
                </div>
                <Actions
                  busy={busyId === proposal.id}
                  approveDisabled={proposal.isStale}
                  onApprove={() => void handleApprove(proposal)}
                  onReject={() =>
                    setRejectTarget({
                      id: proposal.id,
                      title: proposal.proposedTitle,
                      reason: '',
                    })
                  }
                />
              </div>

              {proposal.isStale && (
                <div className="border-b border-amber-200 bg-amber-50 px-5 py-3 text-sm text-amber-800">
                  El apunte ya está en la versión {proposal.currentVersion}, distinta de la versión{' '}
                  {proposal.baseVersion} sobre la que se creó esta propuesta. No se puede aprobar:
                  pedile al autor que la rehaga sobre el contenido vigente o rechazala.
                </div>
              )}

              <div className="grid gap-4 p-5 lg:grid-cols-2">
                <section className="rounded-xl border border-slate-200">
                  <header className="border-b border-slate-100 bg-slate-50 px-4 py-2">
                    <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                      Versión publicada · v{proposal.currentVersion}
                    </p>
                    <p className="mt-0.5 truncate text-sm font-medium text-slate-800">
                      {proposal.currentTitle}
                    </p>
                  </header>
                  <div className="max-h-[30rem] overflow-y-auto px-4 py-3">
                    <MarkdownView content={proposal.currentContent} />
                  </div>
                </section>

                <section className="rounded-xl border border-emerald-200">
                  <header className="border-b border-emerald-100 bg-emerald-50 px-4 py-2">
                    <p className="text-xs font-semibold uppercase tracking-wide text-emerald-700">
                      Propuesta
                    </p>
                    <p className="mt-0.5 truncate text-sm font-medium text-slate-800">
                      {proposal.proposedTitle}
                    </p>
                  </header>
                  <div className="max-h-[30rem] overflow-y-auto px-4 py-3">
                    <MarkdownView content={proposal.proposedContent} />
                  </div>
                </section>
              </div>
            </article>
          ))}
        </div>
      )}

      <RejectDialog
        open={rejectTarget !== null}
        title={rejectTarget?.title ?? ''}
        busy={busyId !== null}
        onChange={(reason) => setRejectTarget((current) => (current ? { ...current, reason } : current))}
        onClose={() => setRejectTarget(null)}
        onConfirm={() => {
          const proposal = proposals.find((item) => item.id === rejectTarget?.id)
          if (proposal && rejectTarget) void handleReject(proposal, rejectTarget.reason)
        }}
      />
    </div>
  )
}

function ExamsModeration() {
  const { showToast } = useToast()
  const [exams, setExams] = useState<ExamSummary[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<string | null>(null)
  const [rejectTarget, setRejectTarget] = useState<RejectTarget | null>(null)

  const load = useCallback(() => {
    return getPendingExams()
      .then((data) => {
        setExams(data)
        setError(null)
      })
      .catch(() => setError('No se pudieron cargar los exámenes pendientes.'))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const handleApprove = async (exam: ExamSummary) => {
    setBusyId(exam.id)
    setError(null)
    try {
      await approveExam(exam.id)
      setExams((current) => current.filter((item) => item.id !== exam.id))
      showToast('success', `Examen aprobado: “${exam.title}”. +10 pts para su autor.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo aprobar el examen.')
    } finally {
      setBusyId(null)
    }
  }

  const handleReject = async (exam: ExamSummary, reason: string) => {
    setBusyId(exam.id)
    setError(null)
    try {
      await rejectExam(exam.id, reason.trim() ? reason.trim() : null)
      setExams((current) => current.filter((item) => item.id !== exam.id))
      setRejectTarget(null)
      showToast('info', `Examen rechazado: “${exam.title}”.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo rechazar el examen.')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div>
      <ModerationToolbar loading={loading} onRefresh={() => { setLoading(true); void load() }} />

      {error && <div className="mb-4"><Alert variant="error">{error}</Alert></div>}
      {loading && <ListSkeleton rows={3} />}

      {!loading && !error && exams.length === 0 && (
        <EmptyState icon={<CheckIcon className="h-7 w-7 text-emerald-600" />} title="No hay exámenes pendientes" description="Todo al día. Los nuevos aportes van a aparecer acá." />
      )}

      {!loading && exams.length > 0 && (
        <div className="space-y-3">
          {exams.map((exam) => (
            <article key={exam.id} className="card p-5">
              <div className="flex flex-wrap items-start justify-between gap-4">
                <div className="min-w-0">
                  <span className="badge bg-amber-50 text-amber-700">
                    {examTypeLabels[exam.examType]}
                    {exam.model > 0 ? ` · Modelo ${exam.model}` : ''}
                  </span>
                  <h2 className="mt-2 font-semibold text-slate-900">{exam.title}</h2>
                  <p className="text-xs text-slate-400">
                    {exam.sectionCount} secciones · {exam.itemCount} ítems · {formatDate(exam.createdAt)}
                  </p>
                  {exam.description && <p className="mt-1 text-sm text-slate-600">{exam.description}</p>}
                </div>
                <Actions
                  busy={busyId === exam.id}
                  onApprove={() => void handleApprove(exam)}
                  onReject={() => setRejectTarget({ id: exam.id, title: exam.title, reason: '' })}
                />
              </div>
            </article>
          ))}
        </div>
      )}

      <RejectDialog
        open={rejectTarget !== null}
        title={rejectTarget?.title ?? ''}
        busy={busyId !== null}
        onChange={(reason) => setRejectTarget((current) => (current ? { ...current, reason } : current))}
        onClose={() => setRejectTarget(null)}
        onConfirm={() => {
          const exam = exams.find((item) => item.id === rejectTarget?.id)
          if (exam && rejectTarget) void handleReject(exam, rejectTarget.reason)
        }}
      />
    </div>
  )
}

function GuidesModeration() {
  const { showToast } = useToast()
  const { user } = useAuth()
  const [guides, setGuides] = useState<GuideSummary[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<string | null>(null)
  const [rejectTarget, setRejectTarget] = useState<RejectTarget | null>(null)

  const load = useCallback(() => {
    return getPendingGuides()
      .then((data) => {
        setGuides(data)
        setError(null)
      })
      .catch(() => setError('No se pudieron cargar las guías pendientes.'))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const handleApprove = async (guide: GuideSummary) => {
    setBusyId(guide.id)
    setError(null)
    try {
      await approveGuide(guide.id)
      setGuides((current) => current.filter((item) => item.id !== guide.id))
      showToast('success', `Guía aprobada: “${guide.title}”. +10 pts para su autor.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo aprobar la guía.')
    } finally {
      setBusyId(null)
    }
  }

  const handleReject = async (guide: GuideSummary, reason: string) => {
    setBusyId(guide.id)
    setError(null)
    try {
      await rejectGuide(guide.id, reason.trim() ? reason.trim() : null)
      setGuides((current) => current.filter((item) => item.id !== guide.id))
      setRejectTarget(null)
      showToast('info', `Guía rechazada: “${guide.title}”.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo rechazar la guía.')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div>
      <ModerationToolbar loading={loading} onRefresh={() => { setLoading(true); void load() }} />

      {error && <div className="mb-4"><Alert variant="error">{error}</Alert></div>}
      {loading && <ListSkeleton rows={3} />}

      {!loading && !error && guides.length === 0 && (
        <EmptyState icon={<CheckIcon className="h-7 w-7 text-emerald-600" />} title="No hay guías pendientes" description="Todo al día. Los nuevos aportes van a aparecer acá." />
      )}

      {!loading && guides.length > 0 && (
        <div className="space-y-3">
          {guides.map((guide) => {
            const isOwnGuide = guide.uploadedById === user?.userId

            return (
              <article key={guide.id} className="card p-5">
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div className="min-w-0">
                    <span className="badge bg-emerald-50 text-emerald-700">Guía de estudio</span>
                    <h2 className="mt-2 font-semibold text-slate-900">{guide.title}</h2>
                    <p className="text-xs text-slate-400">
                      {guide.topicCount} temas · {guide.questionCount} preguntas · {formatDate(guide.createdAt)}
                    </p>
                    {guide.description && <p className="mt-1 text-sm text-slate-600">{guide.description}</p>}
                    <Link to={`/guides/${guide.id}`} className="mt-2 inline-block text-sm font-semibold text-brand-600 hover:underline">
                      Previsualizar guía →
                    </Link>
                    {isOwnGuide && (
                      <p className="mt-2 rounded-lg bg-amber-50 px-3 py-2 text-xs text-amber-700">
                        Tu propia guía no puede aprobarse desde tu cuenta: necesita la revisión de otro
                        moderador o administrador.
                      </p>
                    )}
                  </div>
                  <Actions
                    busy={busyId === guide.id}
                    approveDisabled={isOwnGuide}
                    approveDisabledTitle="No podés aprobar tu propia guía: necesita otro moderador o admin."
                    onApprove={() => void handleApprove(guide)}
                    onReject={() => setRejectTarget({ id: guide.id, title: guide.title, reason: '' })}
                  />
                </div>
              </article>
            )
          })}
        </div>
      )}

      <RejectDialog
        open={rejectTarget !== null}
        title={rejectTarget?.title ?? ''}
        busy={busyId !== null}
        onChange={(reason) => setRejectTarget((current) => (current ? { ...current, reason } : current))}
        onClose={() => setRejectTarget(null)}
        onConfirm={() => {
          const guide = guides.find((item) => item.id === rejectTarget?.id)
          if (guide && rejectTarget) void handleReject(guide, rejectTarget.reason)
        }}
      />
    </div>
  )
}

function UnitsModeration() {
  const { showToast } = useToast()
  const { user } = useAuth()
  const [proposals, setProposals] = useState<UnitProposal[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [busyId, setBusyId] = useState<string | null>(null)
  const [rejectTarget, setRejectTarget] = useState<RejectTarget | null>(null)

  const load = useCallback(() => {
    return getPendingUnitProposals()
      .then((data) => {
        setProposals(data)
        setError(null)
      })
      .catch(() => setError('No se pudieron cargar las propuestas de unidades.'))
      .finally(() => setLoading(false))
  }, [])

  useEffect(() => {
    void load()
  }, [load])

  const handleApprove = async (proposal: UnitProposal) => {
    setBusyId(proposal.id)
    setError(null)
    try {
      await approveUnitProposal(proposal.id)
      setProposals((current) => current.filter((item) => item.id !== proposal.id))
      showToast(
        'success',
        `Estructura aprobada para “${proposal.subjectName}”. +10 pts para ${proposal.authorName}.`,
      )
    } catch (cause) {
      setError(
        cause instanceof ApiError
          ? cause.message
          : 'No se pudo aprobar la estructura. Revisá si alguna unidad conservada ocupa el mismo número.',
      )
    } finally {
      setBusyId(null)
    }
  }

  const handleReject = async (proposal: UnitProposal, reason: string) => {
    setBusyId(proposal.id)
    setError(null)
    try {
      await rejectUnitProposal(proposal.id, reason.trim() ? reason.trim() : null)
      setProposals((current) => current.filter((item) => item.id !== proposal.id))
      setRejectTarget(null)
      showToast('info', `Propuesta de unidades rechazada: “${proposal.subjectName}”.`)
    } catch (cause) {
      setError(cause instanceof ApiError ? cause.message : 'No se pudo rechazar la propuesta.')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div>
      <ModerationToolbar loading={loading} onRefresh={() => { setLoading(true); void load() }} />

      {error && <div className="mb-4"><Alert variant="error">{error}</Alert></div>}
      {loading && <ListSkeleton rows={3} />}

      {!loading && !error && proposals.length === 0 && (
        <EmptyState
          icon={<CheckIcon className="h-7 w-7 text-emerald-600" />}
          title="No hay propuestas de unidades pendientes"
          description="Las estructuras que propongan los alumnos van a aparecer acá para revisarlas."
        />
      )}

      {!loading && proposals.length > 0 && (
        <div className="space-y-3">
          {proposals.map((proposal) => {
            const isOwnProposal = proposal.authorId === user?.userId

            return (
              <article key={proposal.id} className="card p-5">
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="badge bg-brand-50 text-brand-700">
                        Estructura de unidades
                      </span>
                      <span className="text-[11px] font-medium text-slate-400">
                        {proposal.units.length}{' '}
                        {proposal.units.length === 1 ? 'unidad propuesta' : 'unidades propuestas'}
                      </span>
                    </div>
                    <h2 className="mt-2 font-semibold text-slate-900">{proposal.subjectName}</h2>
                    <p className="text-xs text-slate-400">
                      Enviada por{' '}
                      <span className="font-medium text-slate-600">{proposal.authorName}</span> el{' '}
                      {formatDate(proposal.createdAt)}
                      {proposal.updatedAt
                        ? ` · editada el ${formatDate(proposal.updatedAt)}`
                        : ''}
                    </p>
                    {proposal.changeSummary && (
                      <p className="mt-2 rounded-lg bg-slate-50 px-3 py-2 text-sm text-slate-600">
                        <span className="font-semibold text-slate-700">Motivo: </span>
                        {proposal.changeSummary}
                      </p>
                    )}

                    <ol className="mt-3 space-y-1">
                      {proposal.units.map((unit) => (
                        <li
                          key={`${proposal.id}-${unit.unitNumber}-${unit.title}`}
                          className="flex flex-wrap items-center gap-2 rounded-lg border border-slate-100 bg-white px-3 py-1.5 text-sm"
                        >
                          <span className="flex h-6 w-6 items-center justify-center rounded-md bg-brand-50 text-xs font-bold text-brand-700">
                            {unit.unitNumber}
                          </span>
                          <span className="text-slate-700">{unit.title}</span>
                          <span
                            className={`text-[10px] font-semibold uppercase tracking-wide ${
                              unit.existingUnitId ? 'text-sky-600' : 'text-emerald-600'
                            }`}
                          >
                            {unit.existingUnitId ? 'existente' : 'nueva'}
                          </span>
                        </li>
                      ))}
                    </ol>

                    <p className="mt-3 text-xs text-slate-400">
                      Al aprobar, las unidades con apuntes que no figuren en la propuesta se
                      conservan automáticamente.
                    </p>

                    {isOwnProposal && (
                      <p className="mt-2 rounded-lg bg-amber-50 px-3 py-2 text-xs text-amber-700">
                        Tu propia propuesta no puede aprobarse desde tu cuenta: necesita la revisión
                        de otro moderador o administrador.
                      </p>
                    )}
                  </div>
                  <Actions
                    busy={busyId === proposal.id}
                    approveDisabled={isOwnProposal}
                    approveDisabledTitle="No podés aprobar tu propia propuesta: necesita otro moderador o admin."
                    onApprove={() => void handleApprove(proposal)}
                    onReject={() =>
                      setRejectTarget({
                        id: proposal.id,
                        title: proposal.subjectName,
                        reason: '',
                      })
                    }
                  />
                </div>
              </article>
            )
          })}
        </div>
      )}

      <RejectDialog
        open={rejectTarget !== null}
        title={rejectTarget?.title ?? ''}
        busy={busyId !== null}
        onChange={(reason) => setRejectTarget((current) => (current ? { ...current, reason } : current))}
        onClose={() => setRejectTarget(null)}
        onConfirm={() => {
          const proposal = proposals.find((item) => item.id === rejectTarget?.id)
          if (proposal && rejectTarget) void handleReject(proposal, rejectTarget.reason)
        }}
      />
    </div>
  )
}

function ModerationToolbar({ loading, onRefresh }: { loading: boolean; onRefresh: () => void }) {
  return (
    <div className="mb-4 flex justify-end">
      <button
        type="button"
        onClick={onRefresh}
        disabled={loading}
        className="btn btn-secondary btn-sm"
      >
        <RefreshIcon className="h-3.5 w-3.5" />
        {loading ? 'Cargando…' : 'Refrescar'}
      </button>
    </div>
  )
}

function Actions({
  busy,
  approveDisabled = false,
  approveDisabledTitle = 'La propuesta está desactualizada',
  onApprove,
  onReject,
}: {
  busy: boolean
  approveDisabled?: boolean
  approveDisabledTitle?: string
  onApprove: () => void
  onReject: () => void
}) {
  return (
    <div className="flex shrink-0 gap-2">
      <button
        type="button"
        disabled={busy || approveDisabled}
        title={approveDisabled ? approveDisabledTitle : undefined}
        onClick={onApprove}
        className="btn btn-sm bg-emerald-600 text-white hover:bg-emerald-700"
      >
        Aprobar
      </button>
      <button type="button" disabled={busy} onClick={onReject} className="btn btn-danger btn-sm">
        Rechazar
      </button>
    </div>
  )
}

function RejectDialog({
  open,
  title,
  busy,
  onChange,
  onClose,
  onConfirm,
}: {
  open: boolean
  title: string
  busy: boolean
  onChange: (reason: string) => void
  onClose: () => void
  onConfirm: () => void
}) {
  if (!open) return null

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/40 px-4 backdrop-blur-sm" role="dialog" aria-modal="true">
      <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-6 shadow-2xl animate-fade-in">
        <h2 className="text-lg font-bold text-slate-900">Rechazar aporte</h2>
        <p className="mt-1 text-sm text-slate-500">
          Vas a rechazar <span className="font-semibold text-slate-700">“{title}”</span>. El motivo es
          opcional y lo verá su autor en “Mis aportes”.
        </p>
        <label className="label mt-4" htmlFor="reject-reason">Motivo (opcional)</label>
        <textarea
          id="reject-reason"
          rows={3}
          maxLength={500}
          placeholder="Ej.: el enlace no es accesible o el contenido no corresponde a la materia."
          className="input resize-none"
          onChange={(event) => onChange(event.target.value)}
          autoFocus
        />
        <div className="mt-5 flex justify-end gap-2">
          <button type="button" onClick={onClose} disabled={busy} className="btn btn-secondary">
            Cancelar
          </button>
          <button type="button" onClick={onConfirm} disabled={busy} className="btn btn-danger">
            {busy ? 'Rechazando…' : 'Confirmar rechazo'}
          </button>
        </div>
      </div>
    </div>
  )
}
