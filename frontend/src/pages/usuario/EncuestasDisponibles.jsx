import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Navbar from "../../components/Navbar"


function EncuestasDisponibles() {
  const [encuestas, setEncuestas] = useState([])
  const [error, setError] = useState('')
  const navigate = useNavigate()

  useEffect(() => {
    const cargarEncuestas = async () => {
      try {
        const token = localStorage.getItem('token')
        const res = await fetch('http://localhost:5028/api/Encuestas/disponibles', {
          headers: { Authorization: `Bearer ${token}` }
        })

        if (!res.ok) throw new Error(await res.text())

        const data = await res.json()
        setEncuestas(data)
      } catch (err) {
        console.error('❌ Error al cargar encuestas:', err)
        setError('No se pudieron cargar las encuestas disponibles.')
      }
    }

    cargarEncuestas()
  }, [])

  const irAEncuesta = (id) => {
    navigate(`/usuario/encuesta/${id}`)
  }

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-3xl mx-auto">
        <h2 className="text-2xl font-bold mb-4">Encuestas Disponibles</h2>

        {error && <p className="text-red-500 mb-4">{error}</p>}
        {encuestas.length === 0 && !error && (
          <p className="text-gray-600">No hay encuestas disponibles en este momento.</p>
        )}

        <ul className="space-y-4">
          {encuestas.map((encuesta) => (
            <li key={encuesta.id} className="border rounded p-4 bg-white shadow">
              <h3 className="text-lg font-semibold">{encuesta.nombre}</h3>
              <p className="text-sm text-gray-600">{encuesta.descripcion}</p>
              <button
                onClick={() => irAEncuesta(encuesta.id)}
                className="mt-2 bg-blue-600 text-white px-4 py-1 rounded hover:bg-blue-700 transition"
              >
                Responder
              </button>
            </li>
          ))}
        </ul>
      </div>
    </>
  )
}

export default EncuestasDisponibles
