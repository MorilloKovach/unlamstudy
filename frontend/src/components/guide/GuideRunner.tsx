import { useRef, useState } from 'react'
import { ApiError } from '../../api/client'
import { checkGuideAnswer, recordGuideCompletion } from '../../api/guides'
import { useAuth } from '../../auth/authContext'
import type { GuideBlock, GuideDetail, GuideQuizKind, GuideTopic } from '../../types/api'
import { Alert } from '../Alert'

interface GuideRunnerProps {
  guide: GuideDetail
  onBack?: () => void
  backLabel?: string
}

type Phase = 'read' | 'trueFalse' | 'multipleChoice' | 'done'

interface Feedback {
  correct: boolean
  correctAnswer: string
  explanation: string
}

interface Score {
  correct: number
  total: number
}

type OptionState = 'idle' | 'chosen' | 'correct' | 'wrong'

const initialScore: Score = { correct: 0, total: 0 }

export function GuideRunner({ guide, onBack, backLabel = 'Volver' }: GuideRunnerProps) {
  const { isAuthenticated } = useAuth()
  const [topicIndex, setTopicIndex] = useState(0)
  const [phase, setPhase] = useState<Phase>('read')
  const [questionIndex, setQuestionIndex] = useState(0)
  const [chosen, setChosen] = useState<string | null>(null)
  const [feedback, setFeedback] = useState<Feedback | null>(null)
  const [checking, setChecking] = useState(false)
  const [showContent, setShowContent] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [tfScore, setTfScore] = useState<Score>(initialScore)
  const [mcScore, setMcScore] = useState<Score>(initialScore)
  const [saveStatus, setSaveStatus] = useState<'idle' | 'saving' | 'saved' | 'error'>('idle')
  const recordedRef = useRef(false)

  const topics = guide.topics
  const topic = topics[topicIndex]
  const totalQuestions = tfScore.total + mcScore.total

  const restart = () => {
    recordedRef.current = false
    setSaveStatus('idle')
    setTopicIndex(0)
    setPhase('read')
    setQuestionIndex(0)
    setChosen(null)
    setFeedback(null)
    setShowContent(false)
    setError(null)
    setTfScore(initialScore)
    setMcScore(initialScore)
  }

  // Guarda el resultado al completar la guía (una sola vez por intento y solo con sesión).
  const recordCompletion = () => {
    if (recordedRef.current) return
    recordedRef.current = true

    const correct = tfScore.correct + mcScore.correct
    const total = tfScore.total + mcScore.total
    if (!isAuthenticated || total === 0) return

    setSaveStatus('saving')
    recordGuideCompletion(guide.id, correct, total)
      .then(() => setSaveStatus('saved'))
      .catch(() => setSaveStatus('error'))
  }

  const goToTopicRead = (nextTopicIndex: number) => {
    setQuestionIndex(0)
    setChosen(null)
    setFeedback(null)
    setShowContent(false)
    window.scrollTo({ top: 0, behavior: 'smooth' })

    if (nextTopicIndex >= topics.length) {
      recordCompletion()
      setPhase('done')
      return
    }

    setTopicIndex(nextTopicIndex)
    setPhase('read')
  }

  const startQuestions = () => {
    setQuestionIndex(0)
    setChosen(null)
    setFeedback(null)
    setShowContent(false)
    setPhase(topic.trueFalse.length > 0 ? 'trueFalse' : 'multipleChoice')
  }

  /** Avanza a la siguiente pregunta, a la siguiente ronda o al próximo tema. */
  const advance = () => {
    const round = phase === 'trueFalse' ? topic.trueFalse : topic.multipleChoice
    setChosen(null)
    setFeedback(null)
    window.scrollTo({ top: 0, behavior: 'smooth' })

    if (questionIndex + 1 < round.length) {
      setQuestionIndex(questionIndex + 1)
      return
    }

    if (phase === 'trueFalse' && topic.multipleChoice.length > 0) {
      setPhase('multipleChoice')
      setQuestionIndex(0)
      return
    }

    goToTopicRead(topicIndex + 1)
  }

  const handleAnswer = async (kind: GuideQuizKind, index: number, answer: string) => {
    if (feedback || checking) return

    setError(null)
    setChosen(answer)
    setChecking(true)

    try {
      const result = await checkGuideAnswer(guide.id, {
        topicNumber: topic.number,
        block: kind,
        index,
        answer,
      })

      setFeedback(result)
      if (kind === 'TrueFalse') {
        setTfScore((score) => ({ correct: score.correct + (result.correct ? 1 : 0), total: score.total + 1 }))
      } else {
        setMcScore((score) => ({ correct: score.correct + (result.correct ? 1 : 0), total: score.total + 1 }))
      }
    } catch (err) {
      setChosen(null)
      setError(err instanceof ApiError ? err.message : 'No se pudo corregir la respuesta.')
    } finally {
      setChecking(false)
    }
  }

  return (
    <section>
      <header className="mb-6 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-primary">{guide.title}</h1>
          {guide.description && <p className="text-sm text-muted">{guide.description}</p>}
        </div>
        {onBack && (
          <button
            type="button"
            onClick={onBack}
            className="rounded-lg border border-line-strong px-3 py-2 text-sm font-medium text-secondary hover:bg-inset"
          >
            ← {backLabel}
          </button>
        )}
      </header>

      {error && (
        <div className="mb-4">
          <Alert variant="error">{error}</Alert>
        </div>
      )}

      {phase === 'done' ? (
        <DoneScreen
          tfScore={tfScore}
          mcScore={mcScore}
          totalQuestions={totalQuestions}
          topicCount={topics.length}
          isAuthenticated={isAuthenticated}
          saveStatus={saveStatus}
          onRestart={restart}
        />
      ) : (
        <>
          <TopicProgress topicIndex={topicIndex} topicCount={topics.length} phase={phase} />

          {phase === 'read' ? (
            <article className="rounded-2xl border border-line bg-surface p-6 shadow-card">
              <h2 className="text-xl font-semibold text-primary">
                {topic.number}. {topic.title}
              </h2>
              <div className="mt-4 space-y-4">
                {topic.content.map((block, index) => (
                  <BlockView key={index} block={block} />
                ))}
              </div>
              <button
                type="button"
                onClick={startQuestions}
                className="mt-6 rounded-lg bg-highlight px-4 py-2.5 text-sm font-semibold text-white shadow-accent hover:bg-highlight-hover"
              >
                Comenzar ronda de preguntas →
              </button>
            </article>
          ) : (
            <QuestionPhase
              topic={topic}
              phase={phase}
              questionIndex={questionIndex}
              chosen={chosen}
              feedback={feedback}
              checking={checking}
              showContent={showContent}
              onToggleContent={() => setShowContent((value) => !value)}
              onAnswer={handleAnswer}
              onNext={advance}
            />
          )}
        </>
      )}
    </section>
  )
}

function TopicProgress({
  topicIndex,
  topicCount,
  phase,
}: {
  topicIndex: number
  topicCount: number
  phase: Phase
}) {
  const phaseLabel =
    phase === 'read' ? 'Lectura' : phase === 'trueFalse' ? 'Verdadero/Falso' : 'Multiple Choice'

  return (
    <div className="mb-4 flex flex-wrap items-center gap-2 text-sm">
      <span className="rounded-full bg-highlight-soft px-2.5 py-1 font-semibold text-highlight-text">
        Tema {topicIndex + 1} de {topicCount}
      </span>
      <span className="rounded-full bg-inset px-2.5 py-1 font-medium text-secondary">{phaseLabel}</span>
    </div>
  )
}

function QuestionPhase({
  topic,
  phase,
  questionIndex,
  chosen,
  feedback,
  checking,
  showContent,
  onToggleContent,
  onAnswer,
  onNext,
}: {
  topic: GuideTopic
  phase: Phase
  questionIndex: number
  chosen: string | null
  feedback: Feedback | null
  checking: boolean
  showContent: boolean
  onToggleContent: () => void
  onAnswer: (kind: GuideQuizKind, index: number, answer: string) => void
  onNext: () => void
}) {
  const isTrueFalse = phase === 'trueFalse'
  const round = isTrueFalse ? topic.trueFalse : topic.multipleChoice
  const hasNextRound = isTrueFalse && topic.multipleChoice.length > 0
  const lastQuestion = questionIndex + 1 >= round.length

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <h2 className="text-lg font-semibold text-primary">
          {topic.number}. {topic.title}
        </h2>
        <div className="flex items-center gap-2">
          <span className="text-sm text-muted">
            Pregunta {questionIndex + 1} de {round.length}
          </span>
          <button
            type="button"
            onClick={onToggleContent}
            className="rounded-lg border border-line-strong px-3 py-1.5 text-sm font-medium text-secondary hover:bg-inset"
          >
            {showContent ? 'Ocultar resumen' : 'Ver resumen'}
          </button>
        </div>
      </div>

      {showContent && (
        <article className="rounded-2xl border border-line bg-subtle p-5">
          <div className="space-y-4">
            {topic.content.map((block, index) => (
              <BlockView key={index} block={block} />
            ))}
          </div>
        </article>
      )}

      {isTrueFalse ? (
        <TrueFalseCard
          statement={topic.trueFalse[questionIndex].statement}
          questionIndex={questionIndex}
          chosen={chosen}
          feedback={feedback}
          checking={checking}
          onAnswer={onAnswer}
        />
      ) : (
        <MultipleChoiceCard
          prompt={topic.multipleChoice[questionIndex].prompt}
          options={topic.multipleChoice[questionIndex].options}
          questionIndex={questionIndex}
          chosen={chosen}
          feedback={feedback}
          checking={checking}
          onAnswer={onAnswer}
        />
      )}

      {feedback && (
        <button
          type="button"
          onClick={onNext}
          className="rounded-lg bg-highlight px-4 py-2.5 text-sm font-semibold text-white shadow-accent hover:bg-highlight-hover"
        >
          {lastQuestion ? (hasNextRound ? 'Ir a Multiple Choice →' : 'Ir al próximo tema →') : 'Siguiente pregunta →'}
        </button>
      )}
    </div>
  )
}

function TrueFalseCard({
  statement,
  questionIndex,
  chosen,
  feedback,
  checking,
  onAnswer,
}: {
  statement: string
  questionIndex: number
  chosen: string | null
  feedback: Feedback | null
  checking: boolean
  onAnswer: (kind: GuideQuizKind, index: number, answer: string) => void
}) {
  const options = [
    { value: 'true', label: 'Verdadero' },
    { value: 'false', label: 'Falso' },
  ]
  const correctValue = feedback?.correctAnswer === 'Verdadero' ? 'true' : 'false'

  return (
    <article className="rounded-2xl border border-line bg-surface p-6 shadow-card">
      <p className="font-medium text-primary">{statement}</p>

      <div className="mt-4 grid gap-3 sm:grid-cols-2">
        {options.map((option) => (
          <button
            key={option.value}
            type="button"
            disabled={checking || feedback !== null}
            onClick={() => onAnswer('TrueFalse', questionIndex, option.value)}
            className={`rounded-lg border px-4 py-3 text-sm font-medium disabled:opacity-70 ${optionClass(
              stateOf(chosen === option.value, feedback !== null && correctValue === option.value, feedback !== null),
            )}`}
          >
            {option.label}
          </button>
        ))}
      </div>

      {feedback && <FeedbackView feedback={feedback} />}
    </article>
  )
}

function MultipleChoiceCard({
  prompt,
  options,
  questionIndex,
  chosen,
  feedback,
  checking,
  onAnswer,
}: {
  prompt: string
  options: string[]
  questionIndex: number
  chosen: string | null
  feedback: Feedback | null
  checking: boolean
  onAnswer: (kind: GuideQuizKind, index: number, answer: string) => void
}) {
  return (
    <article className="rounded-2xl border border-line bg-surface p-6 shadow-card">
      <p className="font-medium text-primary">{prompt}</p>

      <div className="mt-4 space-y-3">
        {options.map((option, index) => (
          <button
            key={index}
            type="button"
            disabled={checking || feedback !== null}
            onClick={() => onAnswer('MultipleChoice', questionIndex, String(index))}
            className={`flex w-full items-center gap-3 rounded-lg border px-4 py-3 text-left text-sm font-medium disabled:opacity-70 ${optionClass(
              stateOf(
                chosen === String(index),
                feedback !== null && feedback.correctAnswer === option,
                feedback !== null,
              ),
            )}`}
          >
            <span className="flex h-6 w-6 shrink-0 items-center justify-center rounded-full border border-current text-xs font-semibold">
              {String.fromCharCode(65 + index)}
            </span>
            <span>{option}</span>
          </button>
        ))}
      </div>

      {feedback && <FeedbackView feedback={feedback} />}
    </article>
  )
}

/**
 * Calcula el estado visual de una opción: si ya respondió, marca la correcta y la elegida;
 * si todavía no respondió, marca la opción sobre la que se está por decidir.
 */
function stateOf(isChosen: boolean, isCorrect: boolean, answered: boolean): OptionState {
  if (answered) {
    if (isCorrect) return 'correct'
    if (isChosen) return 'wrong'
    return 'idle'
  }

  return isChosen ? 'chosen' : 'idle'
}

function optionClass(state: OptionState): string {
  switch (state) {
    case 'correct':
      return 'border-success-border-strong bg-success-soft text-success'
    case 'wrong':
      return 'border-danger-border-strong bg-danger-soft text-danger'
    case 'chosen':
      return 'border-highlight-border-strong bg-highlight-soft text-highlight-text'
    default:
      return 'border-line-strong text-secondary hover:bg-inset'
  }
}

function FeedbackView({ feedback }: { feedback: Feedback }) {
  return (
    <div
      className={`mt-4 rounded-lg border p-4 text-sm ${
        feedback.correct
          ? 'border-success-border bg-success-soft text-success'
          : 'border-danger-border bg-danger-soft text-danger'
      }`}
    >
      {feedback.correct ? (
        <p className="font-semibold">¡Correcto!</p>
      ) : (
        <div className="space-y-1">
          <p className="font-semibold">No era esa. La respuesta correcta es: {feedback.correctAnswer}</p>
          {feedback.explanation && <p>{feedback.explanation}</p>}
        </div>
      )}
    </div>
  )
}

function BlockView({ block }: { block: GuideBlock }) {
  if (block.type === 'Heading') {
    return <h3 className="font-semibold text-primary">{block.text}</h3>
  }

  if (block.type === 'List') {
    return (
      <ul className="list-disc space-y-1 pl-5 text-sm text-secondary">
        {block.items.map((item, index) => (
          <li key={index}>{item}</li>
        ))}
      </ul>
    )
  }

  return <p className="text-sm leading-relaxed text-secondary">{block.text}</p>
}

function DoneScreen({
  tfScore,
  mcScore,
  totalQuestions,
  topicCount,
  isAuthenticated,
  saveStatus,
  onRestart,
}: {
  tfScore: Score
  mcScore: Score
  totalQuestions: number
  topicCount: number
  isAuthenticated: boolean
  saveStatus: 'idle' | 'saving' | 'saved' | 'error'
  onRestart: () => void
}) {
  const correct = tfScore.correct + mcScore.correct
  const percentage = totalQuestions === 0 ? 0 : Math.round((correct / totalQuestions) * 100)

  return (
    <div className="rounded-2xl border border-highlight-border bg-highlight-soft p-6">
      <p className="text-sm font-medium text-highlight-text">Guía completada</p>
      <p className="mt-1 text-3xl font-bold text-highlight-text">
        {correct} / {totalQuestions} correctas
      </p>
      <p className="text-sm text-highlight-text">
        {percentage}% de aciertos en {topicCount} tema{topicCount === 1 ? '' : 's'}
      </p>

      <div className="mt-4 grid gap-3 sm:grid-cols-2">
        <div className="rounded-lg border border-highlight-border bg-surface px-4 py-3">
          <p className="text-sm font-medium text-secondary">Verdadero/Falso</p>
          <p className="text-lg font-semibold text-primary">
            {tfScore.correct} / {tfScore.total}
          </p>
        </div>
        <div className="rounded-lg border border-highlight-border bg-surface px-4 py-3">
          <p className="text-sm font-medium text-secondary">Multiple Choice</p>
          <p className="text-lg font-semibold text-primary">
            {mcScore.correct} / {mcScore.total}
          </p>
        </div>
      </div>

      <p className="mt-4 text-xs font-medium text-highlight-text" aria-live="polite">
        {!isAuthenticated && 'Iniciá sesión para guardar tu progreso.'}
        {isAuthenticated && saveStatus === 'saving' && 'Guardando progreso…'}
        {isAuthenticated && saveStatus === 'saved' && 'Progreso guardado.'}
        {isAuthenticated && saveStatus === 'error' && 'No se pudo guardar el progreso.'}
      </p>

      <button
        type="button"
        onClick={onRestart}
        className="mt-5 rounded-lg bg-highlight px-4 py-2.5 text-sm font-semibold text-white shadow-accent hover:bg-highlight-hover"
      >
        Repetir guía
      </button>
    </div>
  )
}
