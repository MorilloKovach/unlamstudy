import { useCallback, useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getExam, getExamsBySubject } from '../api/exams'
import { getSubjectsByYear } from '../api/subjects'
import { Alert } from '../components/Alert'
import { ExamRunner } from '../components/exam/ExamRunner'
import type { ExamBlock } from '../components/exam/ExamRunner'
import { RefreshIcon } from '../components/ui/Icons'
import type { ExamDetail } from '../types/api'

type PracticeMode = 'quick' | 'mixed'

function pickRandom<T>(items: T[], count: number): T[] {
  const copy = [...items]
  for (let i = copy.length - 1; i > 0; i -= 1) {
    const j = Math.floor(Math.random() * (i + 1))
    const temp = copy[i]
    copy[i] = copy[j]
    copy[j] = temp
  }
  return copy.slice(0, Math.max(0, count))
}

export function ExamPracticePage() {
  const { subjectId, mode } = useParams<{ subjectId: string; mode: string }>()
  const resolvedMode: PracticeMode = mode === 'mixed' ? 'mixed' : 'quick'

  return <Practice key={`${subjectId}-${resolvedMode}`} subjectId={subjectId} mode={resolvedMode} />
}

function Practice({ subjectId, mode }: { subjectId?: string; mode: PracticeMode }) {
  const navigate = useNavigate()
  const [blocks, setBlocks] = useState<ExamBlock[]>([])
  const [subjectName, setSubjectName] = useState<string>('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const generate = useCallback(
    (details: ExamDetail[]) => {
      if (details.length === 0) {
        setBlocks([])
        return
      }

      if (mode === 'mixed') {
        const chosen = pickRandom(details, Math.min(3, details.length))
        const next: ExamBlock[] = chosen
          .map((exam) => {
            const section = pickRandom(exam.sections, 1)[0]
            return section ? { examId: exam.id, examTitle: exam.title, section } : null
          })
          .filter((block): block is ExamBlock => block !== null)
        setBlocks(next)
        return
      }

      const exam = pickRandom(details, 1)[0]
      const sections = pickRandom(exam.sections, Math.min(2, exam.sections.length))
      setBlocks(sections.map((section) => ({ examId: exam.id, examTitle: exam.title, section })))
    },
    [mode],
  )

  useEffect(() => {
    if (!subjectId) {
      return
    }

    let active = true

    Promise.all([getSubjectsByYear(1), getExamsBySubject(subjectId)])
      .then(async ([subjects, summaries]) => {
        if (!active) return
        setSubjectName(subjects.find((subject) => subject.id === subjectId)?.name ?? '')
        const details = await Promise.all(summaries.map((summary) => getExam(summary.id)))
        if (active) {
          generate(details)
          setError(null)
        }
      })
      .catch(() => {
        if (active) {
          setError('No se pudo preparar la práctica. Verificá que la API esté disponible.')
        }
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [subjectId, generate])

  const title = mode === 'mixed' ? 'Práctica mixta' : 'Práctica rápida'
  const subtitle = subjectName ? `${subjectName} · ${blocks.length} sección(es)` : undefined

  if (loading) {
    return <p className="text-slate-500">Preparando la práctica…</p>
  }

  if (error) {
    return <Alert variant="error">{error}</Alert>
  }

  if (blocks.length === 0) {
    return (
      <section>
        <Alert variant="info">No hay exámenes aprobados para practicar en esta materia todavía.</Alert>
      </section>
    )
  }

  return (
    <div>
      <ExamRunner
        key={blocks.map((block) => `${block.examId}-${block.section.id}`).join('|')}
        title={title}
        subtitle={subtitle}
        blocks={blocks}
        onBack={() => navigate(`/subjects/${subjectId}`)}
        backLabel="Volver a la materia"
      />
      <div className="mt-4">
        <button
          type="button"
          onClick={() => window.location.reload()}
          className="inline-flex items-center gap-2 rounded-lg border border-slate-300 px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-100"
        >
          <RefreshIcon className="h-4 w-4" />
          Otra práctica
        </button>
      </div>
    </div>
  )
}
