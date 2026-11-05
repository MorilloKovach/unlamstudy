import { useMemo } from 'react'
import { renderToString } from 'katex'

interface MathSegment {
  math: boolean
  value: string
}

// Fórmulas en línea con $...$ o \(...\); el resto del texto se muestra tal cual.
const mathPattern = /(\\\([\s\S]+?\\\)|\$[^$\n]+?\$)/g

function splitSegments(text: string): MathSegment[] {
  const segments: MathSegment[] = []
  let lastIndex = 0

  for (const match of text.matchAll(mathPattern)) {
    const index = match.index ?? 0
    const raw = match[0]

    if (index > lastIndex) {
      segments.push({ math: false, value: text.slice(lastIndex, index) })
    }

    const value = raw.startsWith('\\(') ? raw.slice(2, -2) : raw.slice(1, -1)
    segments.push({ math: true, value })
    lastIndex = index + raw.length
  }

  if (lastIndex < text.length) {
    segments.push({ math: false, value: text.slice(lastIndex) })
  }

  return segments
}

/**
 * Texto con fórmulas LaTeX en línea: lo que esté entre $...$ o \(...\) se renderiza con KaTeX;
 * el resto se muestra como texto normal (respetando los saltos de línea del contenedor).
 */
export function MathText({ text, className }: { text: string; className?: string }) {
  const segments = useMemo(() => splitSegments(text), [text])

  if (segments.length === 1 && !segments[0].math) {
    return <span className={className}>{text}</span>
  }

  return (
    <span className={className}>
      {segments.map((segment, index) =>
        segment.math ? (
          <span
            key={index}
            dangerouslySetInnerHTML={{
              __html: renderToString(segment.value, { throwOnError: false }),
            }}
          />
        ) : (
          <span key={index}>{segment.value}</span>
        ),
      )}
    </span>
  )
}
