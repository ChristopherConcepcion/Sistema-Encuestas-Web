import { Navigate } from 'react-router-dom'
import useAuth from '../hooks/useAuth'

export default function RutaProtegida({ children, requiereRol }) {
  const { isAuth, rol } = useAuth()

  if (!isAuth) return <Navigate to="/" />
  if (requiereRol && rol?.toLowerCase() !== requiereRol.toLowerCase()) {
    return <Navigate to="/" />
  }

  return children
}
