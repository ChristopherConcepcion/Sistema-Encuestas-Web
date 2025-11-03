import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import encuestaService from "../../services/encuestaService"


function CrearEncuesta() {
  const navigate = useNavigate()
  const [titulo, setTitulo] = useState('')
  const [descripcion, setDescripcion] = useState('')
  const [visibilidad, setVisibilidad] = useState('privada')
  const [expiracion, setExpiracion] = useState('')
  const [error, setError] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
  
    try {
      const nuevaEncuesta = await encuestaService.crearEncuesta({
        Nombre: titulo,
        Descripcion: descripcion,
        EsPublica: visibilidad === 'publica',
        FechaExpiracion: expiracion
      })
  
      console.log('✅ Encuesta creada:', nuevaEncuesta) // 👈 esto ayuda para confirmar en consola
  
      navigate(`/admin/encuesta/${nuevaEncuesta.id}/preguntas`)
    } catch (err) {
      console.error('Error al crear encuesta:', err)
      setError('No se pudo crear la encuesta.')
    }
  }
  
  

  return (
    <div className="max-w-xl mx-auto mt-10 bg-white p-6 rounded shadow">
      <h2 className="text-2xl font-bold mb-4">Crear Encuesta</h2>

      {error && <p className="text-red-500 text-sm mb-4">{error}</p>}

      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label className="block text-sm font-medium">Título</label>
          <input
            type="text"
            className="w-full border px-3 py-2 rounded"
            value={titulo}
            onChange={(e) => setTitulo(e.target.value)}
            required
          />
        </div>

        <div>
          <label className="block text-sm font-medium">Descripción</label>
          <textarea
            className="w-full border px-3 py-2 rounded"
            value={descripcion}
            onChange={(e) => setDescripcion(e.target.value)}
            rows={3}
          />
        </div>

        <div>
          <label className="block text-sm font-medium">Visibilidad</label>
          <select
            className="w-full border px-3 py-2 rounded"
            value={visibilidad}
            onChange={(e) => setVisibilidad(e.target.value)}
          >
            <option value="publica">Pública</option>
            <option value="privada">Privada</option>
          </select>
        </div>

        <div>
          <label className="block text-sm font-medium">Fecha de expiración</label>
          <input
            type="date"
            className="w-full border px-3 py-2 rounded"
            value={expiracion}
            onChange={(e) => setExpiracion(e.target.value)}
            required
          />
        </div>

        <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded">
          Crear Encuesta
        </button>
      </form>
    </div>
  )
}

export default CrearEncuesta
