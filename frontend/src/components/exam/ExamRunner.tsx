import { useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { ApiError } from '../../api/client'
import { gradeExam, recordExamAttempt } from '../../api/exams'
import { useAuth } from '../../auth/authContext'
import type { ExamAnswer, ExamGradeResponse, ExamItem, ExamItemResult, ExamSection } from '../../types/api'
import { Alert } from '../Alert'
import { MathText } from '../MathText'
import { EyeIcon } from '../ui/Icons'

export interface ExamBlock {
  examId: string
  examTitle: string
  section: ExamSection
}

interface ExamRunnerProps {
  title: string
  subtitle?: string
  blocks: ExamBlock[]
  onBack?: () => void
  backLabel?: string
}

const scaleLabels: Record<string, string> = {
  unlam_ingles: 'Escala de Inglés (UNLaM)',
  porcentaje: 'Escala porcentual',
}

function keyOf(examId: string, itemKey: string): string {
  return `${examId}|${itemKey}`
}

function scaleLabel(name: string): string {
  return scaleLabels[name] ?? `Escala ${name}`
}

export function ExamRunner({ title, subtitle, blocks, onBack, backLabel = 'Volver' }: ExamRunnerProps) {
  const { isAuthenticated } = useAuth()
  const [answers, setAnswers] = useState<Record<string, string>>({})
  const [openText, setOpenText] = useState<Record<string, string>>({})
  const [result, setResult] = useState<ExamGradeResponse | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [saveStatus, setSaveStatus] = useState<'idle' | 'saving' | 'saved' | 'error'>('idle')

  const graded = result !== null

  const resultsByKey = useMemo(() => {
    const map: Record<string, ExamItemResult> = {}
    result?.results.forEach((item) => {
      map[keyOf(item.examId, item.itemKey)] = item
    })
    return map
  }, [result])

  const totalItems = blocks.reduce((acc, block) => acc + block.section.items.length, 0)

  const setAnswer = (examId: string, itemKey: string, value: string) => {
    setAnswers((previous) => ({ ...previous, [keyOf(examId, itemKey)]: value }))
  }

  const handleGrade = async () => {
    setError(null)

    const payload: ExamAnswer[] = []
    for (const block of blocks) {
      for (const item of block.section.items) {
        const value = answers[keyOf(block.examId, item.key)]
        if (value !== undefined && value.trim() !== '') {
          payload.push({ examId: block.examId, itemKey: item.key, value })
        }
      }
    }

    if (payload.length === 0) {
      setError('Respondé al menos un ítem antes de corregir.')
      return
    }

    setSubmitting(true)
    try {
      const response = await gradeExam({ answers: payload })
      setResult(response)
      window.scrollTo({ top: 0, behavior: 'smooth' })

      if (isAuthenticated && payload.length > 0) {
        setSaveStatus('saving')
        const byExam = new Map<string, ExamAnswer[]>()
        for (const answer of payload) {
          const group = byExam.get(answer.examId) ?? []
          group.push(answer)
          byExam.set(answer.examId, group)
        }

        void Promise.all(
          [...byExam.entries()].map(([examId, examAnswers]) =>
            recordExamAttempt(examId, { answers: examAnswers }),
          ),
        )
          .then(() => setSaveStatus('saved'))
          .catch(() => setSaveStatus('error'))
      }
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'No se pudo corregir el examen.')
    } finally {
      setSubmitting(false)
    }
  }

  const handleReset = () => {
    setAnswers({})
    setOpenText({})
    setResult(null)
    setError(null)
    setSaveStatus('idle')
  }

  return (
    <section>
      <header className="mb-6 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-bold text-primary">{title}</h1>
          {subtitle && <p className="text-sm text-muted">{subtitle}</p>}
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

      {result && (
        <div className="mb-6 rounded-xl border border-highlight-border bg-highlight-soft p-5">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div>
              <p className="text-sm font-medium text-highlight-text">Resultado</p>
              <p className="text-3xl font-bold text-highlight-text">Nota {result.grade}</p>
              <p className="text-sm text-highlight-text">
                {result.score} / {result.total} puntos · {result.percentage}%
              </p>
            </div>
            <div className="text-right text-sm text-highlight-text">
              <p>{scaleLabel(result.scaleName)}</p>
              {result.total === 0 && <p>Sin ítems corregidos.</p>}
              {isAuthenticated ? (
                <p className="mt-2 text-xs font-medium" aria-live="polite">
                  {saveStatus === 'saving' && 'Guardando progreso…'}
                  {saveStatus === 'saved' && 'Progreso guardado'}
                  {saveStatus === 'error' && 'No se pudo guardar el progreso'}
                  {saveStatus === 'idle' && ' '}
                </p>
              ) : (
                <Link to="/login" className="mt-2 inline-block text-xs font-semibold text-highlight-text underline">
                  Iniciá sesión para guardar tu progreso
                </Link>
              )}
            </div>
          </div>
        </div>
      )}

      <div className="space-y-6">
        {blocks.map((block, index) => (
          <SectionCard
            key={`${block.examId}-${block.section.id}-${index}`}
            block={block}
            answers={answers}
            openText={openText}
            resultsByKey={resultsByKey}
            graded={graded}
            onAnswer={setAnswer}
            onOpenText={(key, value) => setOpenText((previous) => ({ ...previous, [key]: value }))}
          />
        ))}
      </div>

      <footer className="mt-8 flex flex-wrap items-center gap-3">
        {!graded ? (
          <button
            type="button"
            onClick={handleGrade}
            disabled={submitting}
            className="rounded-lg bg-highlight px-5 py-2.5 text-sm font-semibold text-white shadow-accent transition-colors hover:bg-highlight-hover disabled:cursor-not-allowed disabled:opacity-60"
          >
            {submitting ? 'Corrigiendo…' : 'Corregir'}
          </button>
        ) : (
          <button
            type="button"
            onClick={handleReset}
            className="rounded-lg bg-highlight px-5 py-2.5 text-sm font-semibold text-white shadow-accent transition-colors hover:bg-highlight-hover"
          >
            Reintentar
          </button>
        )}
        <span className="text-sm text-muted">
          {totalItems} ítems · respondidos: {Object.values(answers).filter((value) => value.trim() !== '').length}
        </span>
      </footer>
    </section>
  )
}

interface SectionCardProps {
  block: ExamBlock
  answers: Record<string, string>
  openText: Record<string, string>
  resultsByKey: Record<string, ExamItemResult>
  graded: boolean
  onAnswer: (examId: string, itemKey: string, value: string) => void
  onOpenText: (key: string, value: string) => void
}

function SectionCard({ block, answers, openText, resultsByKey, graded, onAnswer, onOpenText }: SectionCardProps) {
  const { examId, section } = block

  // Las secciones numeradas suelen ser ejercicios de desarrollo (matemática, física, etc.).
  const heading = /^\d+$/.test(section.id) ? `Ejercicio ${section.id}` : `Sección ${section.id.toUpperCase()}`

  return (
    <article className="rounded-xl border border-line bg-surface p-5 shadow-card">
      <header className="mb-4">
        <h2 className="text-lg font-semibold text-primary">{heading}</h2>
        {section.instruction && (
          <p className="mt-1 text-sm text-secondary">
            <MathText text={section.instruction} />
          </p>
        )}
        <p className="mt-1 text-xs uppercase tracking-wide text-muted">
          {section.items.length} ítems · {section.pointsPerItem} punto(s) c/u
        </p>
      </header>

      {section.passage && (
        <p className="mb-4 whitespace-pre-line rounded-lg bg-subtle p-4 text-sm leading-relaxed text-secondary">
          <MathText text={section.passage} />
        </p>
      )}

      <div className="space-y-4">
        {section.type === 'Dialogue' ? (
          <DialogueSection
            section={section}
            answers={answers}
            examId={examId}
            resultsByKey={resultsByKey}
            graded={graded}
            onAnswer={onAnswer}
          />
        ) : (
          section.items.map((item, index) => (
            <ItemCard
              key={item.key}
              section={section}
              item={item}
              index={index}
              result={resultsByKey[keyOf(examId, item.key)]}
              value={answers[keyOf(examId, item.key)] ?? ''}
              openValue={openText[keyOf(examId, item.key)] ?? ''}
              graded={graded}
              onAnswer={(itemKey, value) => onAnswer(examId, itemKey, value)}
              onOpenText={(itemKey, value) => onOpenText(keyOf(examId, itemKey), value)}
            />
          ))
        )}
      </div>
    </article>
  )
}

interface ItemCardProps {
  section: ExamSection
  item: ExamItem
  index: number
  result?: ExamItemResult
  value: string
  openValue: string
  graded: boolean
  onAnswer: (itemKey: string, value: string) => void
  onOpenText: (itemKey: string, value: string) => void
}

function ItemCard({
  section,
  item,
  index,
  result,
  value,
  openValue,
  graded,
  onAnswer,
  onOpenText,
}: ItemCardProps) {
  return (
    <div className="rounded-lg border border-line-faint bg-subtle/60 p-4">
      <div className="mb-2 flex items-start justify-between gap-3">
        <p className="text-sm font-medium text-secondary">
          <span className="mr-2 text-faint">{index + 1}.</span>
          {item.prompt && <MathText text={item.prompt} />}
        </p>
        {graded && result && <ResultBadge correct={result.correct} />}
      </div>

      {section.type === 'MultipleChoice' && (
        <OptionsList
          name={item.key}
          options={item.options}
          value={value}
          disabled={graded}
          onChange={(option) => onAnswer(item.key, option)}
        />
      )}

      {section.type === 'ClozeChoice' && (
        <OptionsList
          name={item.key}
          options={item.options}
          value={value}
          disabled={graded}
          onChange={(option) => onAnswer(item.key, option)}
        />
      )}

      {section.type === 'Cloze' && (
        <TextAnswer
          value={value}
          disabled={graded}
          placeholder="Completá el hueco"
          onChange={(text) => onAnswer(item.key, text)}
        />
      )}

      {section.type === 'Matching' && (
        <select
          value={value}
          disabled={graded}
          onChange={(event) => onAnswer(item.key, event.target.value)}
          className="w-full rounded-lg border border-line-strong bg-surface px-3 py-2 text-sm text-primary outline-none focus:border-highlight focus:ring-2 focus:ring-highlight-border disabled:bg-inset disabled:text-muted"
        >
          <option value="">— Elegí una opción —</option>
          {section.options.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>
      )}

      {section.type === 'Unscramble' && (
        <UnscrambleAnswer
          jumbled={item.prompt ?? ''}
          value={value}
          disabled={graded}
          onChange={(text) => onAnswer(item.key, text)}
        />
      )}

      {section.type === 'Open' && (
        <OpenAnswer
          // La key remonta el ítem al corregir o reintentar, para reiniciar la resolución visible.
          key={graded ? `${item.key}-graded` : `${item.key}-editing`}
          value={openValue}
          selfValue={value}
          disabled={graded}
          onText={(text) => onOpenText(item.key, text)}
          onSelf={(mark) => onAnswer(item.key, mark)}
          model={item.model ?? result?.expected ?? undefined}
          steps={item.steps}
          answer={item.answer}
          points={item.points}
        />
      )}

      {graded && result && !result.correct && section.type !== 'Open' && (
        <p className="mt-2 text-xs text-secondary">
          Respuesta correcta:{' '}
          <span className="font-semibold text-success">
            <MathText text={result.expected} />
          </span>
        </p>
      )}
    </div>
  )
}

function OptionsList({
  name,
  options,
  value,
  disabled,
  onChange,
}: {
  name: string
  options: string[]
  value: string
  disabled: boolean
  onChange: (option: string) => void
}) {
  return (
    <div className="space-y-1">
      {options.map((option) => (
        <label
          key={option}
          className={`flex cursor-pointer items-center gap-2 rounded-lg border px-3 py-2 text-sm transition-colors ${
            value === option
              ? 'border-highlight-border-strong bg-highlight-soft'
              : 'border-line bg-surface hover:bg-subtle'
          } ${disabled ? 'cursor-default opacity-90' : ''}`}
        >
          <input
            type="radio"
            name={name}
            checked={value === option}
            disabled={disabled}
            onChange={() => onChange(option)}
            className="accent-highlight"
          />
          <span className="text-primary">
            <MathText text={option} />
          </span>
        </label>
      ))}
    </div>
  )
}

function TextAnswer({
  value,
  disabled,
  placeholder,
  onChange,
}: {
  value: string
  disabled: boolean
  placeholder: string
  onChange: (value: string) => void
}) {
  return (
    <input
      type="text"
      value={value}
      disabled={disabled}
      placeholder={placeholder}
      onChange={(event) => onChange(event.target.value)}
      className="w-full rounded-lg border border-line-strong bg-surface px-3 py-2 text-sm text-primary outline-none placeholder:text-faint focus:border-highlight focus:ring-2 focus:ring-highlight-border disabled:bg-inset disabled:text-muted"
    />
  )
}

function UnscrambleAnswer({
  jumbled,
  value,
  disabled,
  onChange,
}: {
  jumbled: string
  value: string
  disabled: boolean
  onChange: (value: string) => void
}) {
  const tokens = jumbled.split(/\s+/).filter(Boolean)

  return (
    <div className="space-y-2">
      {tokens.length > 0 && (
        <div className="flex flex-wrap gap-1.5">
          {tokens.map((token, index) => (
            <span
              key={`${token}-${index}`}
              className="rounded-md bg-inset px-2 py-1 text-xs font-medium text-secondary"
            >
              {token}
            </span>
          ))}
        </div>
      )}
      <TextAnswer
        value={value}
        disabled={disabled}
        placeholder="Escribí la oración ordenada"
        onChange={onChange}
      />
    </div>
  )
}

function OpenAnswer({
  value,
  selfValue,
  disabled,
  onText,
  onSelf,
  model,
  steps,
  answer,
  points,
}: {
  value: string
  selfValue: string
  disabled: boolean
  onText: (value: string) => void
  onSelf: (mark: string) => void
  model?: string
  steps?: string[]
  answer?: string | null
  points: number
}) {
  const modelText = model?.trim() ? model : undefined
  const stepList = (steps ?? []).map((step) => step.trim()).filter((step) => step.length > 0)
  const answerText = answer?.trim() ? answer : undefined

  // Revelado gradual del desarrollo: pasos de a uno y, al final, la respuesta.
  const progressive = stepList.length > 0 || answerText !== undefined
  const [revealedSteps, setRevealedSteps] = useState(0)
  const [revealedAnswer, setRevealedAnswer] = useState(false)
  const [revealed, setRevealed] = useState(false)

  // Al corregir o reintentar se muestra el desarrollo completo, para repasar.
  const visibleSteps = disabled ? stepList.length : revealedSteps
  const visibleAnswer = disabled || revealedAnswer
  const started = disabled || visibleSteps > 0 || revealedAnswer

  const handleReveal = () => {
    if (stepList.length > 0) {
      setRevealedSteps(1)
    } else {
      setRevealedAnswer(true)
    }
  }

  const partialPoints = Math.floor(points / 2)
  const marks: { value: string; label: string; dotClass: string }[] = [
    {
      value: 'correct',
      label: `Bien (+${points} pt${points === 1 ? '' : 's'})`,
      dotClass: 'bg-success-solid',
    },
    {
      value: 'partial',
      label:
        partialPoints > 0
          ? `Más o menos (+${partialPoints} pt${partialPoints === 1 ? '' : 's'})`
          : 'Más o menos',
      dotClass: 'bg-warning-solid',
    },
    {
      value: 'incorrect',
      label: 'No me salió (0 pts)',
      dotClass: 'bg-danger-solid',
    },
  ]

  return (
    <div className="space-y-3">
      <textarea
        value={value}
        disabled={disabled}
        rows={2}
        placeholder="Escribí tu respuesta (no se corrige automáticamente)"
        onChange={(event) => onText(event.target.value)}
        className="w-full rounded-lg border border-line-strong bg-surface px-3 py-2 text-sm text-primary outline-none placeholder:text-faint focus:border-highlight focus:ring-2 focus:ring-highlight-border disabled:bg-inset disabled:text-muted"
      />

      {progressive ? (
        <div className="space-y-2">
          {progressive && !disabled && (
            <p className="rounded-lg border border-warning-border bg-warning-soft px-3 py-2 text-xs text-warning">
              Agarrá papel y lápiz, hacé el desarrollo completo y después compará paso a paso.
            </p>
          )}

          {!started ? (
            <button
              type="button"
              onClick={handleReveal}
              className="inline-flex items-center gap-1.5 rounded-lg border border-highlight-border-strong bg-surface px-3 py-1.5 text-xs font-medium text-highlight-text transition-colors hover:bg-highlight-soft"
            >
              <EyeIcon className="h-3.5 w-3.5" />
              {stepList.length > 0 ? 'Mostrar desarrollo paso a paso' : 'Ver respuesta final'}
            </button>
          ) : (
            <>
              {stepList.slice(0, visibleSteps).map((step, index) => (
                <div key={index} className="rounded-lg border border-highlight-border bg-surface p-3">
                  <p className="mb-1 text-xs font-semibold uppercase tracking-wide text-highlight-text">
                    Paso {index + 1}
                  </p>
                  <p className="whitespace-pre-line text-sm leading-relaxed text-secondary">
                    <MathText text={step} />
                  </p>
                </div>
              ))}

              {!disabled && stepList.length > 0 && revealedSteps < stepList.length && (
                <button
                  type="button"
                  onClick={() => setRevealedSteps(revealedSteps + 1)}
                  className="rounded-lg border border-highlight-border-strong bg-surface px-3 py-1.5 text-xs font-medium text-highlight-text transition-colors hover:bg-highlight-soft"
                >
                  Ver paso {revealedSteps + 1} de {stepList.length}
                </button>
              )}

              {!disabled && revealedSteps >= stepList.length && answerText !== undefined && !revealedAnswer && (
                <button
                  type="button"
                  onClick={() => setRevealedAnswer(true)}
                  className="inline-flex items-center gap-1.5 rounded-lg border border-success-border-strong bg-surface px-3 py-1.5 text-xs font-medium text-success transition-colors hover:bg-success-soft"
                >
                  <EyeIcon className="h-3.5 w-3.5" />
                  Ver respuesta final
                </button>
              )}

              {answerText !== undefined && visibleAnswer && (
                <div className="rounded-lg border border-success-border bg-success-soft p-3">
                  <p className="mb-1 text-xs font-semibold uppercase tracking-wide text-success">
                    Respuesta final
                  </p>
                  <p className="text-sm font-medium text-secondary">
                    <MathText text={answerText} />
                  </p>
                </div>
              )}
            </>
          )}
        </div>
      ) : (
        modelText && (
          <div>
            {!disabled && (
              <button
                type="button"
                onClick={() => setRevealed((previous) => !previous)}
                className="text-xs font-medium text-highlight-text hover:underline"
              >
                {revealed ? 'Ocultar resolución' : 'Ver resolución'}
              </button>
            )}
            {(revealed || disabled) && (
              <div className="mt-2 rounded-lg border border-success-border bg-success-soft p-3">
                <p className="mb-1 text-xs font-semibold uppercase tracking-wide text-success">
                  Resolución modelo
                </p>
                <p className="whitespace-pre-line text-sm leading-relaxed text-secondary">
                  <MathText text={modelText} />
                </p>
              </div>
            )}
          </div>
        )
      )}

      <div>
        <p className="mb-1 text-xs font-medium text-muted">
          Autoevaluación (compará tu resolución con el desarrollo y elegí una opción):
        </p>
        <div className="flex flex-wrap gap-2">
          {marks.map((mark) => (
            <button
              key={mark.value}
              type="button"
              disabled={disabled}
              onClick={() => onSelf(mark.value)}
              className={`inline-flex items-center gap-1.5 rounded-lg border px-3 py-1.5 text-xs font-medium transition-colors ${
                selfValue === mark.value
                  ? 'border-highlight-border-strong bg-highlight-soft text-highlight-text'
                  : 'border-line-strong bg-surface text-secondary hover:bg-subtle'
              } ${disabled ? 'cursor-default' : ''}`}
            >
              <span className={`h-2 w-2 rounded-full ${mark.dotClass}`} aria-hidden="true" />
              {mark.label}
            </button>
          ))}
        </div>
      </div>
    </div>
  )
}

function DialogueSection({
  section,
  answers,
  examId,
  resultsByKey,
  graded,
  onAnswer,
}: {
  section: ExamSection
  answers: Record<string, string>
  examId: string
  resultsByKey: Record<string, ExamItemResult>
  graded: boolean
  onAnswer: (examId: string, itemKey: string, value: string) => void
}) {
  return (
    <div className="space-y-3">
      {section.options.length > 0 && (
        <div className="rounded-lg border border-dashed border-line-strong bg-surface p-3">
          <p className="mb-1 text-xs font-medium uppercase tracking-wide text-muted">Banco de preguntas</p>
          <ul className="list-inside list-disc text-sm text-secondary">
            {section.options.map((option) => (
              <li key={option}>
                <MathText text={option} />
              </li>
            ))}
          </ul>
        </div>
      )}

      <ol className="space-y-2">
        {section.script.map((turn, index) => {
          if (!turn.itemKey) {
            return (
              <li key={index} className="text-sm text-secondary">
                <span className="font-semibold">{turn.speaker}:</span> <MathText text={turn.text} />
              </li>
            )
          }

          const result = resultsByKey[keyOf(examId, turn.itemKey)]
          const value = answers[keyOf(examId, turn.itemKey)] ?? ''

          return (
            <li key={index} className="flex flex-wrap items-center gap-2 text-sm">
              <span className="font-semibold text-secondary">{turn.speaker}:</span>
              {turn.text && (
                <span className="text-secondary">
                  <MathText text={turn.text} />
                </span>
              )}
              <select
                value={value}
                disabled={graded}
                onChange={(event) => onAnswer(examId, turn.itemKey!, event.target.value)}
                className="min-w-[16rem] flex-1 rounded-lg border border-line-strong bg-surface px-3 py-2 text-sm text-primary outline-none focus:border-highlight focus:ring-2 focus:ring-highlight-border disabled:bg-inset disabled:text-muted"
              >
                <option value="">— Elegí una pregunta —</option>
                {section.options.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>
              {graded && result && <ResultBadge correct={result.correct} />}
              {graded && result && !result.correct && (
                <span className="text-xs text-secondary">
                  Correcta:{' '}
                  <span className="font-semibold text-success">
                    <MathText text={result.expected} />
                  </span>
                </span>
              )}
            </li>
          )
        })}
      </ol>
    </div>
  )
}

function ResultBadge({ correct }: { correct: boolean }) {
  return (
    <span
      className={`inline-flex shrink-0 items-center rounded-full px-2 py-0.5 text-xs font-semibold ${
        correct ? 'bg-success-soft text-success' : 'bg-danger-soft text-danger'
      }`}
    >
      {correct ? 'Correcto' : 'Incorrecto'}
    </span>
  )
}
