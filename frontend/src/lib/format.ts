import type {
  ExamStatus,
  ExamType,
  GuideStatus,
  ResourceStatus,
  ResourceType,
  UnitProposalStatus,
} from '../types/api'

export const resourceTypeLabels: Record<ResourceType, string> = {
  Drive: 'Google Drive',
  PdfLink: 'PDF',
  Video: 'Video',
  Summary: 'Resumen',
  Note: 'Apunte',
}

export const resourceStatusLabels: Record<ResourceStatus, string> = {
  Pending: 'Pendiente',
  Approved: 'Aprobado',
  Rejected: 'Rechazado',
}

export const resourceTypeOptions: ResourceType[] = ['Drive', 'PdfLink', 'Video', 'Summary']

export const examTypeLabels: Record<ExamType, string> = {
  Parcial1: '1° Parcial',
  Parcial2: '2° Parcial',
  Recuperatorio: 'Recuperatorio',
  Final: 'Final',
  Practica: 'Práctica',
}

export const examStatusLabels: Record<ExamStatus, string> = {
  Pending: 'Pendiente',
  Approved: 'Aprobado',
  Rejected: 'Rechazado',
}

export const guideStatusLabels: Record<GuideStatus, string> = {
  Pending: 'Pendiente',
  Approved: 'Aprobada',
  Rejected: 'Rechazada',
}

export const unitProposalStatusLabels: Record<UnitProposalStatus, string> = {
  Pending: 'Pendiente',
  Approved: 'Aprobada',
  Rejected: 'Rechazada',
}

export function formatDate(isoDate: string): string {
  return new Date(isoDate).toLocaleDateString('es-AR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}
