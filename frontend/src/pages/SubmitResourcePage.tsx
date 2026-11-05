import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { ApiError } from '../api/client'
import { createResource } from '../api/resources'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { resourceTypeLabels, resourceTypeOptions } from '../lib/format'
import type { ResourceType, Subject } from '../types/api'

const inputClass =
  'w-full rounded-lg border border-slate-300 px-3 py-2 text-slate-900 outline-none focus:border-indigo-500 focus:ring-2 focus:ring-indigo-200'

const initialType: ResourceType = 'Drive'

export function SubmitResourcePage() {
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [unitId, setUnitId] = useState('')
  const [title, setTitle] = useState('')
  const [url, setUrl] = useState('')
  const [resourceType, setResourceType] = useState<ResourceType>(initialType)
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
          label: `${subject.name} · U${unit.unitNumber}: ${unit.title}`,
        })),
      ),
    [subjects],
  )

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    setSuccess(null)

    if (!unitId) {
      setError('Elegí una unidad.')
      return
    }

    setLoading(true)
    try {
      await createResource({ unitId, title: title.trim(), url: url.trim(), resourceType })
      setSuccess('¡Listo! Tu recurso quedó pendiente de aprobación por un moderador.')
      setTitle('')
      setUrl('')
      setResourceType(initialType)
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo enviar el recurso.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="mx-auto max-w-2xl">
      <h1 className="mb-1 text-2xl font-bold text-slate-900">Enviar un recurso</h1>
      <p className="mb-6 text-slate-500">
        Compartí un apunte, video o resumen. Quedará visible una vez que un moderador lo apruebe.
      </p>

      <form onSubmit={handleSubmit} className="space-y-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        {error && <Alert variant="error">{error}</Alert>}
        {success && <Alert variant="success">{success}</Alert>}

        <div>
          <label htmlFor="unit" className="mb-1 block text-sm font-medium text-slate-700">
            Unidad
          </label>
          <select
            id="unit"
            required
            value={unitId}
            onChange={(event) => setUnitId(event.target.value)}
            className={inputClass}
          >
            <option value="">Seleccioná una unidad…</option>
            {unitOptions.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label htmlFor="title" className="mb-1 block text-sm font-medium text-slate-700">
            Título
          </label>
          <input
            id="title"
            type="text"
            required
            maxLength={200}
            value={title}
            onChange={(event) => setTitle(event.target.value)}
            placeholder="Resumen del primer parcial"
            className={inputClass}
          />
        </div>

        <div>
          <label htmlFor="url" className="mb-1 block text-sm font-medium text-slate-700">
            Enlace
          </label>
          <input
            id="url"
            type="url"
            required
            value={url}
            onChange={(event) => setUrl(event.target.value)}
            placeholder="https://drive.google.com/..."
            className={inputClass}
          />
        </div>

        <div>
          <label htmlFor="type" className="mb-1 block text-sm font-medium text-slate-700">
            Tipo de recurso
          </label>
          <select
            id="type"
            value={resourceType}
            onChange={(event) => setResourceType(event.target.value as ResourceType)}
            className={inputClass}
          >
            {resourceTypeOptions.map((type) => (
              <option key={type} value={type}>
                {resourceTypeLabels[type]}
              </option>
            ))}
          </select>
        </div>

        <button
          type="submit"
          disabled={loading}
          className="w-full rounded-lg bg-indigo-600 px-4 py-2 font-semibold text-white transition-colors hover:bg-indigo-700 disabled:opacity-60"
        >
          {loading ? 'Enviando…' : 'Enviar recurso'}
        </button>
      </form>
    </div>
  )
}
