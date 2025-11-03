import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Navbar from '../../components/Navbar'

function MisEncuestas() {
  const [encuestas, setEncuestas] = useState([])
  const [error, setError] = useState('')
  const navigate = useNavigate()

  const cargar = async () => {
    try {
      const res = await fetch('http://localhost:5028/api/Encuestas', {
        headers: {
          Authorization: `Bearer ${localStorage.getItem('token')}`
        }
      })
      if (!res.ok) throw new Error(await res.text())
      const data = await res.json()
      setEncuestas(data)
    } catch (err) {
      console.error('❌ Error al cargar encuestas:', err)
      setError('No se pudieron cargar tus encuestas.')
    }
  }

  const eliminarEncuesta = async (id) => {
    if (!confirm('¿Estás seguro de que deseas eliminar esta encuesta?')) return

    try {
      const res = await fetch(`http://localhost:5028/api/Encuestas/${id}`, {
        method: 'DELETE',
        headers: {
          Authorization: `Bearer ${localStorage.getItem('token')}`
        }
      })
      if (!res.ok) throw new Error(await res.text())
      await cargar()
    } catch (err) {
      console.error('❌ Error al eliminar encuesta:', err)
      alert('No se pudo eliminar la encuesta.')
    }
  }

  useEffect(() => {
    cargar()
  }, [])

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-4xl mx-auto">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">📋 Mis Encuestas</h2>
          <button
            onClick={() => navigate('/admin')}
            className="text-sm text-blue-600 hover:underline"
          >
            ← Volver al panel
          </button>
        </div>

        {error && <p className="text-red-500 mb-4">{error}</p>}

        {encuestas.length === 0 ? (
          <p>No has creado ninguna encuesta todavía.</p>
        ) : (
          <div className="space-y-4">
            {encuestas.map((e) => (
              <div key={e.id} className="border p-4 rounded shadow">
                <h3 className="text-lg font-semibold">{e.nombre}</h3>
                <p className="text-sm text-gray-600 mb-2">Expira: {e.fechaExpiracion?.split('T')[0]}</p>
                <div className="flex gap-2 flex-wrap">
                  <button
                    onClick={() => navigate(`/admin/encuesta/${e.id}/resultados`)}
                    className="bg-blue-600 text-white px-3 py-1 rounded hover:bg-blue-700 transition text-sm"
                  >
                    📊 Ver resultados
                  </button>
                  <button
                    onClick={() => navigate(`/admin/encuesta/${e.id}/preguntas`)}
                    className="bg-gray-600 text-white px-3 py-1 rounded hover:bg-gray-700 transition text-sm"
                  >
                    ✏️ Gestionar preguntas
                  </button>
                  <button
                    onClick={() => navigate(`/admin/encuesta/${e.id}/editar`)}
                    className="bg-yellow-500 text-white px-3 py-1 rounded hover:bg-yellow-600 transition text-sm"
                  >
                    🛠️ Editar encuesta
                  </button>
                  <button
                    onClick={() => eliminarEncuesta(e.id)}
                    className="bg-red-600 text-white px-3 py-1 rounded hover:bg-red-700 transition text-sm"
                  >
                    🗑️ Eliminar
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </>
  )
}

export default MisEncuestas
