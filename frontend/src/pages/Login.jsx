import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import authService from '../services/authService'

function Login() {
  const [correo, setCorreo] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [error, setError] = useState('')
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    try {
      const response = await authService.login(correo, contrasena)

      const { token, rol } = response

      console.log('✅ Token:', token)
      console.log('✅ Rol recibido:', rol)

      localStorage.setItem('token', token)

      const rolNormalizado = rol?.toLowerCase()
      if (rolNormalizado === 'administrador') {
        navigate('/admin')
      } else if (rolNormalizado === 'usuario') {
        navigate('/usuario')
      } else {
        setError(`Rol no reconocido: ${rol}`)
        console.warn(`❌ Rol no reconocido: ${rol}`)
      }
    } catch (err) {
      console.error('❌ Error al iniciar sesión:', err)
      setError('Correo o contraseña incorrectos')
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100">
      <form onSubmit={handleSubmit} className="bg-white p-8 rounded shadow-md w-96">
        <h2 className="text-2xl font-bold mb-6 text-center">Iniciar Sesión</h2>

        {error && <p className="text-red-500 text-sm mb-4">{error}</p>}

        <div className="mb-4">
          <label htmlFor="correo" className="block text-sm mb-1">Correo</label>
          <input
            id="correo"
            name="correo"
            type="email"
            autoComplete="email"
            className="w-full border border-gray-300 rounded px-3 py-2"
            value={correo}
            onChange={(e) => setCorreo(e.target.value)}
            required
          />
        </div>

        <div className="mb-6">
          <label htmlFor="contrasena" className="block text-sm mb-1">Contraseña</label>
          <input
            id="contrasena"
            name="contrasena"
            type="password"
            autoComplete="current-password"
            className="w-full border border-gray-300 rounded px-3 py-2"
            value={contrasena}
            onChange={(e) => setContrasena(e.target.value)}
            required
          />
        </div>

        <button
          type="submit"
          className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700 transition"
        >
          Iniciar Sesión
        </button>

        <p className="text-sm mt-4 text-center">
          ¿No tienes cuenta? <Link to="/registro" className="text-blue-600 underline">Regístrate aquí</Link>
        </p>
      </form>
    </div>
  )
}

export default Login
