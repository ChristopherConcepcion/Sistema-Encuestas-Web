import { useEffect, useState } from 'react'
import Navbar from '../../components/Navbar'
import { useNavigate } from 'react-router-dom'

function EncuestasRespondidas() {
  const [encuestas, setEncuestas] = useState([])
  const [error, setError] = useState('')
  const navigate = useNavigate()

  useEffect(() => {
    const cargar = async () => {
      try {
        const token = localStorage.getItem('token')
        const res = await fetch('http://localhost:5028/api/Encuestas/respondidas', {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if (!res.ok) throw new Error(await res.text())

        const data = await res.json()
        setEncuestas(data)
      } catch (err) {
        console.error('❌ Error cargando encuestas respondidas:', err)
        setError('No se pudieron cargar tus encuestas respondidas.')
      }
    }

    cargar()
  }, [])

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-4xl mx-auto">
        <h2 className="text-2xl font-bold mb-4">📋 Encuestas Respondidas</h2>

        {error && <p className="text-red-500">{error}</p>}

        {encuestas.length === 0 ? (
          <p>No has respondido ninguna encuesta todavía.</p>
        ) : (
          <div className="space-y-4">
            {encuestas.map((e) => (
              <div key={e.id} className="border p-4 rounded shadow">
                <h3 className="text-lg font-semibold">{e.nombre}</h3>
                <p className="text-sm text-gray-600">Expira: {e.fechaExpiracion?.split('T')[0]}</p>
                <button
                  onClick={() => navigate(`/usuario/encuesta/${e.id}`)}
                  className="mt-2 bg-blue-600 text-white px-3 py-1 rounded hover:bg-blue-700 text-sm"
                >
                  📄 Ver detalles
                </button>
              </div>
            ))}
          </div>
        )}
      </div>
    </>
  )
}

export default EncuestasRespondidas
