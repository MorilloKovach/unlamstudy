import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import { getGuideSource, updateGuide } from '../api/guides'
import { Alert } from '../components/Alert'
import { guideStatusLabels } from '../lib/format'
import type { GuideSource } from '../types/api'

export function GuideEditPage() {
  const { guideId } = useParams<{ guideId: string }>()

  // La key fuerza el remount al cambiar de guía, evitando estado previo.
  return <GuideEdit key={guideId} guideId={guideId} />
}

function GuideEdit({ guideId }: { guideId?: string }) {
  const [source, setSource] = useState<GuideSource | null>(null)
  const [content, setContent] = useState('')
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [saved, setSaved] = useState(false)
  const [reloadToken, setReloadToken] = useState(0)

  useEffect(() => {
    if (!guideId) {
      return
    }

    let active = true
    getGuideSource(guideId)
      .then((data) => {
        if (!active) return
        setSource(data)
        setContent(data.content)
        setError(null)
        setSaved(false)
      })
      .catch((err) => {
        if (active) {
          setError(err instanceof ApiError ? err.message : 'No se pudo cargar la guía para editar.')
        }
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [guideId, reloadToken])

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()

    if (!guideId) {
      return
    }

    if (!content.trim()) {
      setError('El JSON de la guía no puede estar vacío.')
      return
    }

    setSaving(true)
    setSaved(false)
    setError(null)

    try {
      const updated = await updateGuide(guideId, { content: content.trim() })
      setSaved(true)
      setSource((current) =>
        current
          ? { ...current, title: updated.title, description: updated.description, content: content.trim() }
          : current,
      )
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo guardar la guía.')
    } finally {
      setSaving(false)
    }
  }

  if (loading) {
    return <p className="text-muted">Cargando guía…</p>
  }

  if (!source) {
    return (
      <div className="space-y-4">
        <Alert variant="error">{error ?? 'No se encontró la guía.'}</Alert>
        <Link to="/moderation" className="text-sm font-medium text-highlight-text hover:underline">
          ← Volver a moderación
        </Link>
      </div>
    )
  }

  return (
    <section className="mx-auto max-w-3xl">
      <header className="mb-6">
        <h1 className="text-2xl font-bold text-primary">Editar guía</h1>
        <p className="mt-1 text-sm text-muted">
          Editá el JSON y guardá los cambios. El recorrido del estudiante se actualiza al instante.
        </p>
      </header>

      {error && (
        <div className="mb-4">
          <Alert variant="error">{error}</Alert>
        </div>
      )}
      {saved && (
        <div className="mb-4">
          <Alert variant="success">
            Cambios guardados.{' '}
            <Link to={`/guides/${source.id}`} className="font-semibold underline">
              Ver guía
            </Link>
          </Alert>
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-5 rounded-xl border border-line bg-surface p-6 shadow-card">
        <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
          <div>
            <p className="font-medium text-primary">{source.title}</p>
            <p className="text-xs text-muted">Estado: {guideStatusLabels[source.status]}</p>
          </div>
          <div className="flex gap-3">
            <Link to={`/guides/${source.id}`} className="font-medium text-highlight-text hover:underline">
              Ver guía
            </Link>
            <button
              type="button"
              onClick={() => {
                setLoading(true)
                setReloadToken((token) => token + 1)
              }}
              className="font-medium text-muted hover:text-primary hover:underline"
            >
              Restablecer
            </button>
          </div>
        </div>

        <textarea
          value={content}
          onChange={(event) => setContent(event.target.value)}
          rows={24}
          spellCheck={false}
          className="w-full rounded-lg border border-line-strong bg-subtle px-3 py-2 font-mono text-xs text-primary outline-none focus:border-highlight focus:ring-2 focus:ring-highlight-border"
        />

        <button
          type="submit"
          disabled={saving}
          className="w-full rounded-lg bg-highlight px-4 py-2.5 text-sm font-semibold text-white shadow-accent transition-colors hover:bg-highlight-hover disabled:cursor-not-allowed disabled:opacity-60"
        >
          {saving ? 'Guardando…' : 'Guardar cambios'}
        </button>
      </form>
    </section>
  )
}
