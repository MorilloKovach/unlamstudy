/**
 * Aclaración legal/comunitaria visible en el pie y en las pantallas de acceso.
 * Mantener el texto en un solo lugar para que no se desincronice.
 */
export function ProjectDisclaimer({ className = '' }: { className?: string }) {
  return (
    <p className={`text-xs leading-relaxed text-slate-500 ${className}`.trim()}>
      UNLaM Study es un proyecto independiente desarrollado por estudiantes para la comunidad de
      Ingeniería Informática de la UNLaM. No es un sistema oficial ni está avalado formalmente por la
      universidad.
    </p>
  )
}
