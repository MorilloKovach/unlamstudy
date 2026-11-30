import ReactMarkdown from 'react-markdown'
import type { Components } from 'react-markdown'
import rehypeKatex from 'rehype-katex'
import remarkGfm from 'remark-gfm'
import remarkMath from 'remark-math'

interface MarkdownViewProps {
  content: string
  className?: string
}

const allowedLinkProtocols = new Set(['http:', 'https:'])

function safeHref(href: string | undefined): string | null {
  if (!href) return null

  try {
    const url = new URL(href)
    return allowedLinkProtocols.has(url.protocol) ? url.toString() : null
  } catch {
    return null
  }
}

/**
 * Renderiza Markdown sin HTML crudo (no se usa rehype-raw) y con enlaces
 * limitados a http/https. Las imágenes se muestran como texto alternativo para
 * evitar rastreo y contenido remoto no controlado.
 */
export function MarkdownView({ content, className = '' }: MarkdownViewProps) {
  const components: Components = {
    a({ href, children, ...props }) {
      const safe = safeHref(href)

      if (!safe) {
        return <span>{children}</span>
      }

      return (
        <a href={safe} target="_blank" rel="noopener noreferrer nofollow" {...props}>
          {children}
        </a>
      )
    },
    img({ alt }) {
      return alt ? <span className="markdown-image-alt">[Imagen: {alt}]</span> : null
    },
    table({ children, ...props }) {
      return (
        <div className="markdown-table-wrap">
          <table {...props}>{children}</table>
        </div>
      )
    },
  }

  return (
    <div className={`markdown-body ${className}`.trim()}>
      <ReactMarkdown
        remarkPlugins={[remarkGfm, remarkMath]}
        rehypePlugins={[rehypeKatex]}
        skipHtml
        components={components}
      >
        {content}
      </ReactMarkdown>
    </div>
  )
}
