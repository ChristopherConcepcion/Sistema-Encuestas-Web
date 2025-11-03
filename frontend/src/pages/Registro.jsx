import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'

function Registro() {
  const navigate = useNavigate()
  const [correo, setCorreo] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [rol, setRol] = useState('Usuario')
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
    setMensaje('')

    try {
      const response = await fetch('http://localhost:5028/api/Usuarios/registrar', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          Correo: correo,
          Contrasena: contrasena,
          Rol: rol
        })
      })

      if (!response.ok) {
        const errorText = await response.text()
        throw new Error(errorText)
      }

      setMensaje('✅ Usuario registrado correctamente.')
      setCorreo('')
      setContrasena('')
      setRol('Usuario')

      setTimeout(() => {
        navigate('/')
      }, 2000)

    } catch (err) {
      console.error('❌ Error:', err)
      setError('No se pudo registrar el usuario.')
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100">
      <form onSubmit={handleSubmit} className="bg-white p-8 rounded shadow-md w-96">
        <h2 className="text-2xl font-bold mb-6 text-center">Registro de Usuario</h2>

        {mensaje && <p className="text-green-600 text-sm mb-4">{mensaje}</p>}
        {error && <p className="text-red-500 text-sm mb-4">{error}</p>}

        <div className="mb-4">
          <label className="block text-sm mb-1">Correo</label>
          <input
            type="email"
            className="w-full border border-gray-300 rounded px-3 py-2"
            value={correo}
            onChange={(e) => setCorreo(e.target.value)}
            required
          />
        </div>

        <div className="mb-4">
          <label className="block text-sm mb-1">Contraseña</label>
          <input
            type="password"
            className="w-full border border-gray-300 rounded px-3 py-2"
            value={contrasena}
            onChange={(e) => setContrasena(e.target.value)}
            required
          />
        </div>

        <div className="mb-6">
          <label className="block text-sm mb-1">Rol</label>
          <select
            className="w-full border border-gray-300 rounded px-3 py-2"
            value={rol}
            onChange={(e) => setRol(e.target.value)}
          >
            <option value="Usuario">Usuario</option>
            <option value="Administrador">Administrador</option>
          </select>
        </div>

        <button
          type="submit"
          className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700 transition"
        >
          Registrarse
        </button>

        <p className="text-sm mt-4 text-center">
          ¿Ya tienes cuenta? <Link to="/" className="text-blue-600 underline">Inicia sesión</Link>
        </p>
      </form>
    </div>
  )
}

export default Registro
