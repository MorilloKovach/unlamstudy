import { useEffect, useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ApiError } from '../api/client'
import { importExam } from '../api/exams'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { useAuth } from '../auth/authContext'
import type { Subject } from '../types/api'

const ENGLISH_SUBJECT_CODE = '00901'

const exampleJson = `{
  "evaluacion": "Mi parcial de prueba",
  "descripcion": "Tema 1",
  "tipo": "parcial_1",
  "modelo": 1,
  "escala": "porcentaje",
  "secciones": [
    {
      "id": "a",
      "tipo": "multiple_choice",
      "instruccion": "Elegí la opción correcta.",
      "puntos": 3,
      "items": [
        { "n": 1, "enunciado": "She ___ a doctor.", "opciones": ["is", "are", "am"], "respuesta": "is" }
      ]
    },
    {
      "id": "b",
      "tipo": "unscramble",
      "instruccion": "Ordená las palabras.",
      "puntos": 6,
      "items": [
        { "tokens": ["is", "this", "what"], "respuesta": "What is this?" }
      ]
    }
  ]
}`

const mathExampleJson = `{
  "evaluacion": "Práctica de matemática",
  "tipo": "parcial_1",
  "ejercicios": [
    {
      "numero": 1,
      "enunciado": "Sean los vectores de $\\\\mathbb{R}^3$ $\\\\vec{u} = (2, -1, -2)$ y $\\\\vec{v} = (k - 1, -k, -2)$.",
      "incisos": [
        {
          "inciso": "a",
          "descripcion": "Hallar $k \\\\in \\\\mathbb{R}$ para que $\\\\|\\\\operatorname{proj}_{\\\\vec{v}} \\\\vec{u}\\\\| = \\\\dfrac{4}{3}$.",
          "resolucion_detallada": "Paso 1: Se plantea $\\\\dfrac{|3k + 2|}{\\\\sqrt{2k^2 - 2k + 5}} = \\\\dfrac{4}{3}$.\\nPaso 2: Elevando al cuadrado queda $49k^2 + 140k - 44 = 0$.\\nPaso 3: Con la resolvente, $k = \\\\dfrac{2}{7}$ o $k = -\\\\dfrac{22}{7}$.",
          "respuesta_final": "$k = \\\\dfrac{2}{7}$ o $k = -\\\\dfrac{22}{7}$"
        }
      ]
    }
  ]
}`

export function ExamImportPage() {
  const { isModerator } = useAuth()
  const [subjects, setSubjects] = useState<Subject[]>([])
  const [subjectId, setSubjectId] = useState<string>('')
  const [content, setContent] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)

  const englishSubject = useMemo(
    () => subjects.find((subject) => subject.code === ENGLISH_SUBJECT_CODE),
    [subjects],
  )

  useEffect(() => {
    let active = true
    getSubjectsByYear(1)
      .then((data) => {
        if (!active) return
        setSubjects(data)
        const preferred = data.find((subject) => subject.code === ENGLISH_SUBJECT_CODE) ?? data[0]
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

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    setSuccess(null)

    if (!subjectId) {
      setError('Elegí una materia para el examen.')
      return
    }

    if (!content.trim()) {
      setError('Pegá el JSON del examen antes de importar.')
      return
    }

    setLoading(true)
    try {
      const exam = await importExam({ subjectId, content: content.trim() })
      setSuccess(
        `¡Listo! Se importó "${exam.title}" con ${exam.itemCount} ítems. Queda pendiente de aprobación por un moderador.`,
      )
      setContent('')
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo importar el examen.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="mx-auto max-w-3xl">
      <header className="mb-6">
        <h1 className="text-2xl font-bold text-primary">Importar examen</h1>
        <p className="mt-1 text-sm text-muted">
          Pegá el JSON del parcial. Se valida el formato y queda pendiente de moderación antes de publicarse.
        </p>
      </header>

      {error && (
        <div className="mb-4">
          <Alert variant="error">{error}</Alert>
        </div>
      )}
      {success && (
        <div className="mb-4">
          <Alert variant="success">
            {success}{' '}
            {isModerator && (
              <Link to="/moderation" className="font-semibold underline">
                Ir a moderación
              </Link>
            )}
          </Alert>
        </div>
      )}

      <form onSubmit={handleSubmit} className="space-y-5 rounded-xl border border-line bg-surface p-6 shadow-card">
        <div>
          <label htmlFor="subject" className="mb-1 block text-sm font-medium text-secondary">
            Materia
          </label>
          <select
            id="subject"
            value={subjectId}
            onChange={(event) => setSubjectId(event.target.value)}
            className="w-full rounded-lg border border-line-strong bg-subtle px-3 py-2 text-sm text-primary outline-none focus:border-highlight focus:ring-2 focus:ring-highlight-border"
          >
            {subjects.length === 0 && <option value="">Cargando materias…</option>}
            {subjects.map((subject) => (
              <option key={subject.id} value={subject.id}>
                {subject.name} ({subject.code})
              </option>
            ))}
          </select>
          {englishSubject && (
            <p className="mt-1 text-xs text-muted">
              Por defecto se sugiere {englishSubject.name}.
            </p>
          )}
        </div>

        <div>
          <div className="mb-1 flex flex-wrap items-center justify-between gap-2">
            <label htmlFor="content" className="block text-sm font-medium text-secondary">
              JSON del examen
            </label>
            <div className="flex items-center gap-3">
              <button
                type="button"
                onClick={() => setContent(exampleJson)}
                className="text-xs font-medium text-highlight-text hover:underline"
              >
                Ejemplo con opciones
              </button>
              <button
                type="button"
                onClick={() => setContent(mathExampleJson)}
                className="text-xs font-medium text-highlight-text hover:underline"
              >
                Ejemplo de desarrollo
              </button>
            </div>
          </div>
          <textarea
            id="content"
            value={content}
            onChange={(event) => setContent(event.target.value)}
            rows={16}
            spellCheck={false}
            placeholder='{ "evaluacion": "...", "secciones": [ ... ] }'
            className="w-full rounded-lg border border-line-strong bg-subtle px-3 py-2 font-mono text-xs text-primary outline-none placeholder:text-faint focus:border-highlight focus:ring-2 focus:ring-highlight-border"
          />
          <p className="mt-1 text-xs text-muted">
            También se acepta el formato de ejercicios de desarrollo: un arreglo "ejercicios" con "enunciado" e
            "incisos". Cada inciso puede traer su desarrollo paso a paso ("pasos": [...] o "resolucion_detallada" con
            líneas "Paso 1:", "Paso 2:", ...) y su "respuesta_final": el alumno los revela de a uno y después se
            autoevalúa. Los textos admiten fórmulas LaTeX en línea ($...$) para materias como matemática o física.
          </p>
        </div>

        <button
          type="submit"
          disabled={loading}
          className="w-full rounded-lg bg-highlight px-4 py-2.5 text-sm font-semibold text-white shadow-accent transition-colors hover:bg-highlight-hover disabled:cursor-not-allowed disabled:opacity-60"
        >
          {loading ? 'Importando…' : 'Importar examen'}
        </button>
      </form>
    </section>
  )
}
