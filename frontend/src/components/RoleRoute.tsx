import { Navigate, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/authContext'
import type { UserRole } from '../types/api'
import { Spinner } from './ui/Feedback'

export function RoleRoute({ roles }: { roles: UserRole[] }) {
  const { user, isLoading } = useAuth()

  if (isLoading) {
    return (
      <div className="container-page py-20">
        <Spinner label="Verificando tus permisos…" />
      </div>
    )
  }

  if (!user) {
    return <Navigate to="/login" replace />
  }

  if (!roles.includes(user.role)) {
    return <Navigate to="/dashboard" replace />
  }

  return <Outlet />
}
