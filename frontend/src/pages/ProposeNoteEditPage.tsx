import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import { createNoteEditProposal, getApprovedNote } from '../api/resources'
import { Alert } from '../components/Alert'
import { MarkdownEditor } from '../components/markdown/MarkdownEditor'
import { Skeleton } from '../components/ui/Feedback'
import type { Resource } from '../types/api'

const MIN_TITLE = 5
const MAX_TITLE = 150
const MIN_CONTENT = 50
const MAX_CONTENT = 30_000
const MAX_SUMMARY = 300

export function ProposeNoteEditPage() {
  const { noteId } = useParams<{ noteId: string }>()
  const navigate = useNavigate()
  const [note, setNote] = useState<Resource | null>(null)
  const [title, setTitle] = useState('')
  const [content, setContent] = useState('')
  const [changeSummary, setChangeSummary] = useState('')
  const [loading, setLoading] = useState(true)
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState(false)

  useEffect(() => {
    if (!noteId) return

    let active = true
    getApprovedNote(noteId)
      .then((data) => {
        if (!active) return
        setNote(data)
        setTitle(data.title)
        setContent(data.content ?? '')
        setError(null)
      })
      .catch((cause) => {
        if (active) {
          setError(
            cause instanceof ApiError
              ? cause.message
              : 'No se pudo cargar el apunte para proponer una edición.',
          )
        }
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [noteId])

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (!note || !noteId) return

    setError(null)

    if (title.trim().length < MIN_TITLE) {
      setError(`El título debe tener al menos ${MIN_TITLE} caracteres.`)
      return
    }

    if (content.trim().length < MIN_CONTENT) {
      setError(`El contenido debe tener al menos ${MIN_CONTENT} caracteres.`)
      return
    }

    if (title.trim() === note.title && content.trim() === (note.content ?? '').trim()) {
      setError('Modificá al menos el título o el contenido para enviar una propuesta.')
      return
    }

    setSubmitting(true)
    try {
      await createNoteEditProposal(noteId, {
        title: title.trim(),
        content: content.trim(),
        changeSummary: changeSummary.trim() ? changeSummary.trim() : null,
      })
      setSuccess(true)
    } catch (cause) {
      setError(
        cause instanceof ApiError
          ? cause.message
          : 'No se pudo enviar la propuesta de edición.',
      )
    } finally {
      setSubmitting(false)
    }
  }

  if (loading) {
    return (
      <div className="mx-auto max-w-3xl space-y-4">
        <Skeleton className="h-8 w-64" />
        <Skeleton className="h-4 w-96" />
        <Skeleton className="h-[28rem] w-full" />
      </div>
    )
  }

  if (!note) {
    return (
      <div className="mx-auto max-w-2xl space-y-4">
        <Alert variant="error">
          {error ?? 'No se encontró el apunte que querés editar.'}
        </Alert>
        <button type="button" onClick={() => navigate(-1)} className="btn btn-secondary">
          ← Volver
        </button>
      </div>
    )
  }

  if (success) {
    return (
      <div className="mx-auto max-w-2xl">
        <div className="card p-6">
          <span className="badge bg-emerald-50 text-emerald-700">Propuesta enviada</span>
          <h1 className="mt-3 text-2xl font-bold text-slate-900">Tu propuesta quedó en revisión</h1>
          <p className="mt-2 text-sm text-slate-600">
            El apunte publicado sigue mostrando la versión aprobada. Cuando un moderador acepte tu
            propuesta, se actualizará el contenido y vas a sumar 5 puntos de reputación.
          </p>
          <p className="mt-2 text-xs text-slate-400">
            Podés tener una sola propuesta pendiente por apunte. Si necesitás corregirla, esperá la
            revisión.
          </p>
          <div className="mt-5 flex flex-wrap gap-2">
            <button type="button" onClick={() => navigate(-1)} className="btn btn-primary">
              Volver al apunte
            </button>
            <Link to="/dashboard" className="btn btn-secondary">
              Ir a mis materias
            </Link>
          </div>
        </div>
      </div>
    )
  }

  return (
    <div className="mx-auto max-w-3xl">
      <header className="mb-6">
        <nav className="mb-2 flex items-center gap-2 text-sm text-slate-400">
          <button type="button" onClick={() => navigate(-1)} className="hover:text-brand-700">
            ← Volver al apunte
          </button>
        </nav>
        <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">
          Edición colaborativa
        </p>
        <h1 className="page-title mt-1">Proponer una mejora</h1>
        <p className="mt-2 text-slate-500">
          Editá el contenido actual y explicá brevemente el cambio. La versión publicada no se
          modifica hasta que un moderador apruebe la propuesta.
        </p>
        <div className="mt-3 flex flex-wrap gap-2 text-xs text-slate-500">
          <span className="badge bg-slate-100 text-slate-600">Versión actual: {note.version ?? 1}</span>
          <span className="badge bg-slate-100 text-slate-600">
            Publicado el {new Date(note.createdAt).toLocaleDateString('es-AR')}
          </span>
        </div>
      </header>

      <form onSubmit={handleSubmit} className="space-y-5 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-6">
        {error && <Alert variant="error">{error}</Alert>}

        <div>
          <div className="flex items-baseline justify-between gap-2">
            <label htmlFor="title" className="label mb-0">
              Título
            </label>
            <span className="text-xs text-slate-400">
              {title.trim().length} / {MAX_TITLE}
            </span>
          </div>
          <input
            id="title"
            type="text"
            required
            minLength={MIN_TITLE}
            maxLength={MAX_TITLE}
            value={title}
            onChange={(event) => setTitle(event.target.value)}
            className="input mt-1"
          />
        </div>

        <div>
          <label htmlFor="content" className="label">
            Contenido propuesto
          </label>
          <MarkdownEditor
            id="content"
            value={content}
            onChange={setContent}
            minLength={MIN_CONTENT}
            maxLength={MAX_CONTENT}
            disabled={submitting}
          />
        </div>

        <div>
          <div className="flex items-baseline justify-between gap-2">
            <label htmlFor="summary" className="label mb-0">
              Motivo o resumen del cambio <span className="font-normal text-slate-400">(opcional)</span>
            </label>
            <span className="text-xs text-slate-400">
              {changeSummary.length} / {MAX_SUMMARY}
            </span>
          </div>
          <textarea
            id="summary"
            rows={3}
            maxLength={MAX_SUMMARY}
            value={changeSummary}
            onChange={(event) => setChangeSummary(event.target.value)}
            placeholder="Ej.: agrego un ejemplo de límite lateral y corrijo una fórmula."
            className="input mt-1 resize-none"
          />
        </div>

        <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs text-amber-800">
          El apunte publicado no cambia hasta que la propuesta sea aprobada. Si otra edición se
          aprueba antes, la tuya puede quedar desactualizada y el moderador deberá pedirte que la
          rehagas sobre la versión vigente.
        </div>

        <div className="flex flex-wrap gap-2">
          <button type="submit" disabled={submitting} className="btn btn-primary">
            {submitting ? 'Enviando propuesta…' : 'Enviar propuesta a revisión'}
          </button>
          <button
            type="button"
            onClick={() => navigate(-1)}
            disabled={submitting}
            className="btn btn-secondary"
          >
            Cancelar
          </button>
        </div>
      </form>
    </div>
  )
}
