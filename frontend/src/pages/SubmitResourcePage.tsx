import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { ApiError } from '../api/client'
import { createNote } from '../api/resources'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { MarkdownEditor } from '../components/markdown/MarkdownEditor'
import type { Subject } from '../types/api'

const MIN_TITLE = 5
const MAX_TITLE = 150
const MIN_CONTENT = 50
const MAX_CONTENT = 30_000

const example = `# Límites y continuidad

## Idea central
Una función es **continua** en un punto si el límite coincide con el valor de la función.

- Límite lateral izquierdo
- Límite lateral derecho

> Si ambos límites coinciden, el límite existe.

## Ejemplo
$\\lim_{x \\to 2} (3x + 1) = 7$

| Concepto | Fórmula |
| --- | --- |
| Derivada | $f'(x)$ |
`

export function SubmitResourcePage() {
  const [searchParams] = useSearchParams()
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [unitId, setUnitId] = useState(searchParams.get('unitId') ?? '')
  const [title, setTitle] = useState('')
  const [content, setContent] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    let active = true
    getSubjectsByYear(1)
      .then((data) => {
        if (active) setSubjects(data)
      })
      .catch(() => {
        if (active) setError('No se pudieron cargar las materias.')
      })
    return () => {
      active = false
    }
  }, [])

  const unitOptions = useMemo(
    () =>
      subjects.flatMap((subject) =>
        subject.units.map((unit) => ({
          value: unit.id,
          subjectId: subject.id,
          label: `${subject.name} · U${unit.unitNumber}: ${unit.title}`,
        })),
      ),
    [subjects],
  )

  const selectedUnit = unitOptions.find((option) => option.value === unitId)
  const titleTooShort = title.trim().length > 0 && title.trim().length < MIN_TITLE
  const contentTooShort = content.trim().length > 0 && content.trim().length < MIN_CONTENT

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    setSuccess(null)

    if (!unitId) {
      setError('Elegí una unidad.')
      return
    }

    if (title.trim().length < MIN_TITLE) {
      setError(`El título debe tener al menos ${MIN_TITLE} caracteres.`)
      return
    }

    if (content.trim().length < MIN_CONTENT) {
      setError(`El contenido debe tener al menos ${MIN_CONTENT} caracteres.`)
      return
    }

    setLoading(true)
    try {
      await createNote({ unitId, title: title.trim(), content: content.trim() })
      setSuccess(
        '¡Listo! Tu apunte quedó pendiente de aprobación. Cuando un moderador lo apruebe, vas a sumar 10 puntos de reputación.',
      )
      setTitle('')
      setContent('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo enviar el apunte.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="mx-auto max-w-3xl">
      <header className="mb-6">
        <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">Aportes</p>
        <h1 className="page-title mt-1">Escribir un apunte</h1>
        <p className="mt-2 text-slate-500">
          Redactá el apunte en Markdown. Queda pendiente hasta que un moderador lo apruebe; recién
          entonces se muestra en la unidad y suma <strong className="text-slate-700">10 puntos</strong> a
          tu reputación.
        </p>
      </header>

      <form onSubmit={handleSubmit} className="space-y-5 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-6">
        {error && <Alert variant="error">{error}</Alert>}
        {success && (
          <Alert variant="success">
            {success}{' '}
            {selectedUnit && (
              <Link to={`/subjects/${selectedUnit.subjectId}`} className="font-semibold underline">
                Volver a la materia
              </Link>
            )}
          </Alert>
        )}

        <div>
          <label htmlFor="unit" className="label">
            Unidad
          </label>
          <select
            id="unit"
            required
            value={unitId}
            onChange={(event) => setUnitId(event.target.value)}
            className="input"
          >
            <option value="">Seleccioná una unidad…</option>
            {unitOptions.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
          {unitOptions.length === 0 && (
            <p className="mt-1 text-xs text-slate-400">Todavía no hay unidades disponibles.</p>
          )}
        </div>

        <div>
          <div className="flex items-baseline justify-between gap-2">
            <label htmlFor="title" className="label mb-0">
              Título
            </label>
            <span
              className={`text-xs ${
                titleTooShort ? 'text-amber-600' : 'text-slate-400'
              }`}
            >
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
            placeholder="Ej.: Límites y continuidad"
            className="input mt-1"
          />
        </div>

        <div>
          <div className="mb-1 flex items-baseline justify-between gap-2">
            <label htmlFor="content" className="label mb-0">
              Contenido
            </label>
            <button
              type="button"
              onClick={() => setContent(example)}
              className="text-xs font-semibold text-brand-700 hover:underline"
            >
              Usar ejemplo
            </button>
          </div>
          <MarkdownEditor
            id="content"
            value={content}
            onChange={setContent}
            minLength={MIN_CONTENT}
            maxLength={MAX_CONTENT}
            disabled={loading}
            placeholder={'# Tema principal\n\nDesarrollá el contenido, agregá ejemplos y fórmulas…'}
          />
          {contentTooShort && (
            <p className="mt-1 text-xs text-amber-600">
              El contenido debe tener al menos {MIN_CONTENT} caracteres.
            </p>
          )}
        </div>

        <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3 text-xs text-slate-500">
          El texto se guarda como Markdown crudo y se renderiza de forma segura. No se permite HTML,
          scripts ni enlaces con esquemas peligrosos. Límite: 5 aportes cada 15 minutos y 20 por día.
        </div>

        <button type="submit" disabled={loading} className="btn btn-primary w-full sm:w-auto">
          {loading ? 'Enviando…' : 'Enviar apunte a revisión'}
        </button>
      </form>
    </div>
  )
}
