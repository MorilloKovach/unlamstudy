import { useEffect, useMemo, useRef, useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError } from '../api/client'
import { importGuide } from '../api/guides'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { useAuth } from '../auth/authContext'
import type { GuideSummary, Subject } from '../types/api'

const INTRO_PROJECTS_SUBJECT_CODE = '03632'

const exampleJson = `{
  "titulo": "Mi resumen de la materia",
  "descripcion": "Resumen dividido en temas con rondas de preguntas.",
  "temas": [
    {
      "numero": 1,
      "titulo": "Primer tema",
      "contenido": [
        { "tipo": "subtitulo", "texto": "Un subtítulo" },
        { "tipo": "parrafo", "texto": "Un párrafo con el repaso del tema." },
        { "tipo": "lista", "items": ["Primera viñeta.", "Segunda viñeta."] }
      ],
      "verdadero_falso": [
        {
          "enunciado": "Esta afirmación es verdadera.",
          "respuesta": true,
          "explicacion": "Se muestra cuando el estudiante responde mal."
        }
      ],
      "multiple_choice": [
        {
          "enunciado": "¿Cuál es la opción correcta?",
          "opciones": ["La incorrecta", "La correcta", "Otra incorrecta"],
          "respuesta": "La correcta",
          "explicacion": "Se muestra cuando el estudiante responde mal."
        }
      ]
    }
  ]
}`

export function GuideImportPage() {
  const { isModerator } = useAuth()
  const fileInputRef = useRef<HTMLInputElement>(null)
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [subjectId, setSubjectId] = useState<string>('')
  const [content, setContent] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [imported, setImported] = useState<GuideSummary | null>(null)
  const [loading, setLoading] = useState(false)

  const suggestedSubject = useMemo(
    () => subjects.find((subject) => subject.code === INTRO_PROJECTS_SUBJECT_CODE),
    [subjects],
  )

  useEffect(() => {
    let active = true
    getSubjectsByYear(1)
      .then((data) => {
        if (!active) return
        setSubjects(data)
        const preferred = data.find((subject) => subject.code === INTRO_PROJECTS_SUBJECT_CODE) ?? data[0]
        if (preferred) {
          setSubjectId(preferred.id)
        }
      })
      .catch(() => {
        if (active) setError('No se pudieron cargar las materias.')
      })
    return () => {
      active = false
    }
  }, [])

  const handleFile = async (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0]
    if (!file) return

    try {
      setContent(await file.text())
      setError(null)
    } catch {
      setError('No se pudo leer el archivo.')
    } finally {
      event.target.value = ''
    }
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    setImported(null)

    if (!subjectId) {
      setError('Elegí una materia para la guía.')
      return
    }

    if (!content.trim()) {
      setError('Pegá el JSON de la guía antes de importar.')
      return
    }

    setLoading(true)
    try {
      const guide = await importGuide({ subjectId, content: content.trim() })
      setImported(guide)
      setContent('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo importar la guía.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="mx-auto max-w-3xl">
      <header className="mb-6">
        <h1 className="text-2xl font-bold text-slate-900">Importar guía de estudio</h1>
        <p className="mt-1 text-sm text-slate-500">
          Pegá (o subí) el JSON de tu resumen dividido en temas, con sus rondas de Verdadero/Falso y Multiple
          Choice.{' '}
          {isModerator
            ? 'Como moderador, la guía se publica directamente y podés editarla después.'
            : 'Queda pendiente de aprobación por un moderador antes de publicarse.'}
        </p>
      </header>

      {error && (
        <div className="mb-4">
          <Alert variant="error">{error}</Alert>
        </div>
      )}
      {imported && (
        <div className="mb-4">
          <Alert variant="success">
            ¡Listo! Se importó &quot;{imported.title}&quot; con {imported.topicCount} temas y{' '}
            {imported.questionCount} preguntas.{' '}
            {imported.status === 'Approved' ? (
              <Link to={`/guides/${imported.id}`} className="font-semibold underline">
                Ver guía
              </Link>
            ) : (
              <>Queda pendiente de aprobación por un moderador.</>
            )}
          </Alert>
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-5 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
        <div>
          <label htmlFor="subject" className="mb-1 block text-sm font-medium text-slate-700">
            Materia
          </label>
          <select
            id="subject"
            value={subjectId}
            onChange={(event) => setSubjectId(event.target.value)}
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 outline-none focus:border-indigo-500 focus:ring-2 focus:ring-indigo-200"
          >
            {subjects.length === 0 && <option value="">Cargando materias…</option>}
            {subjects.map((subject) => (
              <option key={subject.id} value={subject.id}>
                {subject.name} ({subject.code})
              </option>
            ))}
          </select>
          {suggestedSubject && (
            <p className="mt-1 text-xs text-slate-400">Por defecto se sugiere {suggestedSubject.name}.</p>
          )}
        </div>

        <div>
          <div className="mb-1 flex flex-wrap items-center justify-between gap-2">
            <label htmlFor="content" className="block text-sm font-medium text-slate-700">
              JSON de la guía
            </label>
            <div className="flex items-center gap-3">
              <button
                type="button"
                onClick={() => fileInputRef.current?.click()}
                className="text-xs font-medium text-slate-500 hover:underline"
              >
                Subir archivo .json
              </button>
              <button
                type="button"
                onClick={() => setContent(exampleJson)}
                className="text-xs font-medium text-indigo-600 hover:underline"
              >
                Cargar ejemplo
              </button>
            </div>
          </div>
          <input
            ref={fileInputRef}
            type="file"
            accept=".json,application/json"
            onChange={handleFile}
            className="hidden"
          />
          <textarea
            id="content"
            value={content}
            onChange={(event) => setContent(event.target.value)}
            rows={16}
            spellCheck={false}
            placeholder='{ "titulo": "...", "temas": [ ... ] }'
            className="w-full rounded-lg border border-slate-300 px-3 py-2 font-mono text-xs text-slate-900 outline-none focus:border-indigo-500 focus:ring-2 focus:ring-indigo-200"
          />
        </div>

        <button
          type="submit"
          disabled={loading}
          className="w-full rounded-lg bg-indigo-600 px-4 py-2.5 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-60"
        >
          {loading ? 'Importando…' : 'Importar guía'}
        </button>
      </form>
    </section>
  )
}
