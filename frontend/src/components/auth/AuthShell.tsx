import { Link } from 'react-router-dom'
import type { ReactNode } from 'react'
import { ProjectDisclaimer } from '../ProjectDisclaimer'
import { BookOpenIcon, CheckIcon } from '../ui/Icons'

/**
 * Marco visual compartido por las pantallas de ingreso y registro.
 * En escritorio muestra un panel de marca; en móvil prioriza el formulario.
 */
export function AuthShell({
  eyebrow,
  title,
  subtitle,
  children,
  footer,
}: {
  eyebrow: string
  title: string
  subtitle: string
  children: ReactNode
  footer: ReactNode
}) {
  return (
    <div className="mx-auto grid max-w-5xl overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-xl shadow-slate-900/5 lg:grid-cols-[0.95fr_1.05fr]">
      <aside className="relative hidden overflow-hidden bg-gradient-to-br from-brand-950 via-brand-900 to-brand-700 p-10 text-white lg:flex lg:flex-col lg:justify-between">
        <div className="pointer-events-none absolute -right-20 -top-20 h-64 w-64 rounded-full bg-brand-400/20 blur-3xl" />
        <div className="pointer-events-none absolute -bottom-24 -left-16 h-64 w-64 rounded-full bg-sky-400/10 blur-3xl" />

        <div className="relative">
          <Link to="/" className="inline-flex items-center gap-2.5">
            <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-white/10 text-white backdrop-blur">
              <BookOpenIcon className="h-5 w-5" />
            </span>
            <span className="text-sm font-bold tracking-tight">UNLaM Study</span>
          </Link>

          <h2 className="mt-14 text-3xl font-bold leading-tight tracking-tight">
            Todo el material de la carrera, organizado para vos.
          </h2>
          <p className="mt-4 text-sm leading-relaxed text-brand-100/90">
            Apuntes, exámenes y guías interactivas creados por estudiantes de Ingeniería en
            Informática.
          </p>

          <ul className="mt-8 space-y-3 text-sm">
            {[
              'Practicá con parciales y finales reales',
              'Seguí tu progreso materia por materia',
              'Sumá reputación compartiendo material',
            ].map((item) => (
              <li key={item} className="flex items-center gap-3">
                <span className="flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-emerald-400/20 text-emerald-200">
                  <CheckIcon className="h-3 w-3" />
                </span>
                <span className="text-brand-100/90">{item}</span>
              </li>
            ))}
          </ul>
        </div>

        <div className="relative mt-12 rounded-2xl border border-white/10 bg-white/5 p-4 backdrop-blur">
          <p className="text-xs leading-relaxed text-brand-100/90">
            “Entre todos armamos los materiales que faltaban. Es la forma más simple de devolverle
            algo a la comunidad.”
          </p>
          <p className="mt-3 text-[11px] font-semibold uppercase tracking-widest text-brand-300">
            Comunidad UNLaM
          </p>
        </div>
      </aside>

      <div className="p-6 sm:p-10">
        <Link to="/" className="mb-8 inline-flex items-center gap-2 lg:hidden">
          <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-emerald-600 text-white">
            <BookOpenIcon className="h-4 w-4" />
          </span>
          <span className="text-sm font-bold tracking-tight text-slate-900">UNLaM Study</span>
        </Link>

        <p className="text-xs font-semibold uppercase tracking-widest text-brand-600">{eyebrow}</p>
        <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">{title}</h1>
        <p className="mt-1 text-sm leading-relaxed text-slate-500">{subtitle}</p>

        <div className="mt-7">{children}</div>

        <div className="mt-7 border-t border-slate-100 pt-5 text-center text-sm text-slate-500">
          {footer}
        </div>

        <div className="mt-4">
          <ProjectDisclaimer className="text-center" />
        </div>
      </div>
    </div>
  )
}
