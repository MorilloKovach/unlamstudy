import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getGuide } from '../api/guides'
import { Alert } from '../components/Alert'
import { GuideRunner } from '../components/guide/GuideRunner'
import type { GuideDetail } from '../types/api'

export function GuideViewPage() {
  const { guideId } = useParams<{ guideId: string }>()

  // La key fuerza el remount al cambiar de guía, evitando estado previo.
  return <GuideView key={guideId} guideId={guideId} />
}

function GuideView({ guideId }: { guideId?: string }) {
  const navigate = useNavigate()
  const [guide, setGuide] = useState<GuideDetail | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!guideId) {
      return
    }

    let active = true
    getGuide(guideId)
      .then((data) => {
        if (active) {
          setGuide(data)
          setError(null)
        }
      })
      .catch(() => {
        if (active) setError('No se pudo cargar la guía. Puede que no esté publicada.')
      })
      .finally(() => {
        if (active) setLoading(false)
      })

    return () => {
      active = false
    }
  }, [guideId])

  if (loading) {
    return <p className="text-slate-500">Cargando guía…</p>
  }

  if (error || !guide) {
    return <Alert variant="error">{error ?? 'Guía no encontrada.'}</Alert>
  }

  return (
    <GuideRunner
      guide={guide}
      onBack={() => navigate(`/subjects/${guide.subjectId}`)}
      backLabel="Volver a la materia"
    />
  )
}
