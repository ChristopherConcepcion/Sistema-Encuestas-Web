import { useNavigate } from 'react-router-dom'
import useAuth from '../hooks/useAuth'

export default function Navbar() {
  const navigate = useNavigate()
  const { correo, rol } = useAuth()

  const handleLogout = () => {
    localStorage.removeItem('token')
    navigate('/')
  }

  return (
    <div className="bg-blue-600 text-white px-6 py-3 flex justify-between items-center">
      <span className="font-semibold text-lg">
        👋 Bienvenido, {correo || 'Usuario'} ({rol})
      </span>
      <button
        onClick={handleLogout}
        className="bg-white text-blue-600 px-4 py-1 rounded hover:bg-gray-200 transition"
      >
        Cerrar sesión
      </button>
    </div>
  )
}
