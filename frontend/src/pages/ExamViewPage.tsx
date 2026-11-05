import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getExam } from '../api/exams'
import { Alert } from '../components/Alert'
import { ExamRunner } from '../components/exam/ExamRunner'
import type { ExamBlock } from '../components/exam/ExamRunner'
import { examTypeLabels } from '../lib/format'
import type { ExamDetail } from '../types/api'

export function ExamViewPage() {
  const { examId } = useParams<{ examId: string }>()

  // La key fuerza el remount al cambiar de examen, evitando estado previo.
  return <ExamView key={examId} examId={examId} />
}

function ExamView({ examId }: { examId?: string }) {
  const navigate = useNavigate()
  const [exam, setExam] = useState<ExamDetail | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!examId) {
      return
    }

    let active = true
    getExam(examId)
      .then((data) => {
        if (active) {
          setExam(data)
          setError(null)
        }
      })
      .catch(() => {
        if (active) {
          setError('No se pudo cargar el examen. Puede que ya no esté disponible.')
        }
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [examId])

  if (loading) {
    return <p className="text-slate-500">Cargando examen…</p>
  }

  if (error || !exam) {
    return <Alert variant="error">{error ?? 'Examen no encontrado.'}</Alert>
  }

  const blocks: ExamBlock[] = exam.sections.map((section) => ({
    examId: exam.id,
    examTitle: exam.title,
    section,
  }))

  const subtitle = [exam.description, examTypeLabels[exam.examType], exam.model > 0 ? `Modelo ${exam.model}` : null]
    .filter(Boolean)
    .join(' · ')

  return (
    <ExamRunner
      title={exam.title}
      subtitle={subtitle}
      blocks={blocks}
      onBack={() => navigate(`/subjects/${exam.subjectId}`)}
      backLabel="Volver a la materia"
    />
  )
}
