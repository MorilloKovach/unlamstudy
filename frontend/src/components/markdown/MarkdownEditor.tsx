import { useRef, useState } from 'react'
import { MarkdownView } from './MarkdownView'

interface MarkdownEditorProps {
  id: string
  value: string
  onChange: (value: string) => void
  minLength?: number
  maxLength?: number
  placeholder?: string
  disabled?: boolean
}

type EditorTab = 'write' | 'preview'

const toolbarItems: {
  label: string
  title: string
  before: string
  after: string
  placeholder: string
}[] = [
  { label: 'B', title: 'Negrita', before: '**', after: '**', placeholder: 'texto' },
  { label: 'I', title: 'Cursiva', before: '_', after: '_', placeholder: 'texto' },
  { label: 'H2', title: 'Título de sección', before: '\n## ', after: '\n', placeholder: 'Título' },
  { label: '•', title: 'Lista con viñetas', before: '\n- ', after: '', placeholder: 'Ítem' },
  { label: '</>', title: 'Código en línea', before: '`', after: '`', placeholder: 'código' },
  { label: '[url]', title: 'Enlace', before: '[', after: '](https://)', placeholder: 'texto del enlace' },
  { label: '$x$', title: 'Fórmula en línea', before: '$', after: '$', placeholder: 'x^2' },
]

/**
 * Editor Markdown con vista previa y ayudas de formato. El contenido se envía
 * siempre como texto plano; la vista previa usa el mismo renderizador seguro
 * que la lectura pública.
 */
export function MarkdownEditor({
  id,
  value,
  onChange,
  minLength = 50,
  maxLength = 30_000,
  placeholder = 'Escribí tu apunte en Markdown…',
  disabled = false,
}: MarkdownEditorProps) {
  const [tab, setTab] = useState<EditorTab>('write')
  const textareaRef = useRef<HTMLTextAreaElement>(null)

  const insertSyntax = (before: string, after: string, placeholderText: string) => {
    const textarea = textareaRef.current
    if (!textarea || disabled) return

    const start = textarea.selectionStart
    const end = textarea.selectionEnd
    const selected = value.slice(start, end) || placeholderText
    const next = `${value.slice(0, start)}${before}${selected}${after}${value.slice(end)}`

    onChange(next)
    setTab('write')

    requestAnimationFrame(() => {
      textarea.focus()
      const selectionStart = start + before.length
      textarea.setSelectionRange(selectionStart, selectionStart + selected.length)
    })
  }

  const tooLong = value.length > maxLength
  const missing = value.length < minLength
  const counterClass = tooLong
    ? 'text-red-600'
    : missing
      ? 'text-amber-600'
      : 'text-emerald-600'

  return (
    <div className="overflow-hidden rounded-xl border border-slate-300 bg-white">
      <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-200 bg-slate-50 px-3 py-2">
        <div className="flex gap-1">
          <button
            type="button"
            onClick={() => setTab('write')}
            aria-selected={tab === 'write'}
            className={`rounded-lg px-3 py-1.5 text-xs font-semibold transition-colors ${
              tab === 'write' ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-500 hover:text-slate-800'
            }`}
          >
            Escribir
          </button>
          <button
            type="button"
            onClick={() => setTab('preview')}
            aria-selected={tab === 'preview'}
            className={`rounded-lg px-3 py-1.5 text-xs font-semibold transition-colors ${
              tab === 'preview' ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-500 hover:text-slate-800'
            }`}
          >
            Vista previa
          </button>
        </div>

        <div className="flex flex-wrap gap-0.5">
          {toolbarItems.map((item) => (
            <button
              key={item.label}
              type="button"
              title={item.title}
              aria-label={item.title}
              disabled={disabled || tab === 'preview'}
              onClick={() => insertSyntax(item.before, item.after, item.placeholder)}
              className="rounded-md px-2 py-1 text-xs font-semibold text-slate-500 transition-colors hover:bg-white hover:text-slate-900 disabled:opacity-40"
            >
              {item.label}
            </button>
          ))}
        </div>
      </div>

      {tab === 'write' ? (
        <textarea
          id={id}
          ref={textareaRef}
          value={value}
          disabled={disabled}
          maxLength={maxLength + 500}
          onChange={(event) => onChange(event.target.value)}
          placeholder={placeholder}
          spellCheck
          className="min-h-[22rem] w-full resize-y border-0 bg-white px-4 py-3 font-mono text-sm leading-6 text-slate-800 outline-none placeholder:text-slate-400 focus:ring-0"
        />
      ) : (
        <div className="min-h-[22rem] px-4 py-3">
          {value.trim() ? (
            <MarkdownView content={value} />
          ) : (
            <p className="text-sm text-slate-400">La vista previa va a aparecer acá.</p>
          )}
        </div>
      )}

      <div className="flex flex-wrap items-center justify-between gap-2 border-t border-slate-200 bg-slate-50 px-3 py-2 text-xs">
        <span className="text-slate-400">
          Markdown: <code>#</code> título, <code>**negrita**</code>, <code>-</code> listas,{' '}
          <code>|</code> tablas y <code>$...$</code> fórmulas.
        </span>
        <span className={counterClass}>
          {value.length.toLocaleString('es-AR')} / {maxLength.toLocaleString('es-AR')}
          {missing && value.length > 0 ? ` · faltan ${minLength - value.length}` : ''}
        </span>
      </div>
    </div>
  )
}
