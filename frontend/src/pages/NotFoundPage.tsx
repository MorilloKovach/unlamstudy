import { Link } from 'react-router-dom'
import { CompassIcon } from '../components/ui/Icons'

export function NotFoundPage() {
  return (
    <section className="mx-auto flex max-w-lg flex-col items-center py-12 text-center">
      <span className="flex h-20 w-20 items-center justify-center rounded-3xl bg-emerald-50 text-emerald-700">
        <CompassIcon className="h-9 w-9" />
      </span>
      <p className="mt-6 text-xs font-semibold uppercase tracking-widest text-emerald-700">Error 404</p>
      <h1 className="mt-2 text-3xl font-bold tracking-tight text-slate-900">
        No encontramos esta página
      </h1>
      <p className="mt-2 max-w-sm text-sm leading-relaxed text-slate-500">
        Puede que el enlace esté roto o que el contenido ya no esté disponible.
      </p>
      <div className="mt-7 flex flex-wrap justify-center gap-2">
        <Link to="/" className="btn btn-primary">
          Volver al inicio
        </Link>
        <Link to="/buscar" className="btn btn-secondary">
          Buscar material
        </Link>
      </div>
    </section>
  )
}
