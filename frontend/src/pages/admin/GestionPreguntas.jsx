import { useParams, useNavigate } from 'react-router-dom'
import { useState, useEffect } from 'react'
import Navbar from '../../components/Navbar'

function GestionPreguntas() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [texto, setTexto] = useState('')
  const [tipo, setTipo] = useState('opcion')
  const [opciones, setOpciones] = useState([''])
  const [mensaje, setMensaje] = useState('')
  const [error, setError] = useState('')
  const [preguntas, setPreguntas] = useState([])

  const eliminarPregunta = async (preguntaId) => {
    if (!confirm('¿Deseas eliminar esta pregunta?')) return
    try {
      const token = localStorage.getItem('token')
      const res = await fetch(`http://localhost:5028/api/Preguntas/${preguntaId}`, {
        method: 'DELETE',
        headers: { Authorization: `Bearer ${token}` }
      })
      if (!res.ok) throw new Error(await res.text())
      await cargarPreguntas()
    } catch (err) {
      console.error('❌ Error al eliminar pregunta:', err)
      alert('No se pudo eliminar la pregunta.')
    }
  }

  const eliminarOpcion = async (opcionId) => {
    if (!confirm('¿Eliminar esta opción?')) return
    try {
      const token = localStorage.getItem('token')
      const res = await fetch(`http://localhost:5028/api/OpcionesRespuesta/${opcionId}`, {
        method: 'DELETE',
        headers: { Authorization: `Bearer ${token}` }
      })
      if (!res.ok) throw new Error(await res.text())
      await cargarPreguntas()
    } catch (err) {
      console.error('❌ Error al eliminar opción:', err)
      alert('No se pudo eliminar la opción.')
    }
  }

  const handleAgregarOpcion = () => {
    setOpciones([...opciones, ''])
  }

  const handleCambiarOpcion = (index, value) => {
    const nuevas = [...opciones]
    nuevas[index] = value
    setOpciones(nuevas)
  }

  const cargarPreguntas = async () => {
    try {
      const token = localStorage.getItem('token')
      const res = await fetch(`http://localhost:5028/api/Preguntas/encuesta/${id}`, {
        headers: { Authorization: `Bearer ${token}` }
      })
      if (!res.ok) throw new Error(await res.text())
      const preguntasData = await res.json()

      const preguntasConOpciones = await Promise.all(
        preguntasData.map(async (preg) => {
          if (preg.tipo === 'opcion') {
            const resOpciones = await fetch(`http://localhost:5028/api/OpcionesRespuesta/pregunta/${preg.id}`)
            const opciones = resOpciones.ok ? await resOpciones.json() : []
            return { ...preg, opciones }
          }
          return preg
        })
      )

      setPreguntas(preguntasConOpciones)
    } catch (err) {
      console.error('❌ Error al cargar preguntas:', err)
    }
  }

  useEffect(() => {
    cargarPreguntas()
  }, [id, mensaje])

  const handleEnviar = async (e) => {
    e.preventDefault()
    setMensaje('')
    setError('')
    try {
      const token = localStorage.getItem('token')
      const pregunta = {
        Texto: texto,
        Tipo: tipo,
        EncuestaId: parseInt(id)
      }

      const res = await fetch('http://localhost:5028/api/Preguntas', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify(pregunta)
      })

      if (!res.ok) throw new Error(await res.text())

      const nuevaPregunta = await res.json()
      const preguntaId = nuevaPregunta.id ?? nuevaPregunta.Id

      if (tipo === 'opcion') {
        const opcionesLimpias = opciones.filter((o) => o.trim() !== '')
        for (const opcionTexto of opcionesLimpias) {
          const opcion = {
            Texto: opcionTexto,
            PreguntaId: preguntaId
          }
          const resOpcion = await fetch('http://localhost:5028/api/OpcionesRespuesta', {
            method: 'POST',
            headers: {
              'Content-Type': 'application/json',
              Authorization: `Bearer ${token}`
            },
            body: JSON.stringify(opcion)
          })
          if (!resOpcion.ok) throw new Error(await resOpcion.text())
        }
      }

      setMensaje('✅ Pregunta y opciones guardadas correctamente.')
      setTexto('')
      setTipo('opcion')
      setOpciones([''])
      await cargarPreguntas()
    } catch (err) {
      console.error('❌ Error al guardar:', err)
      setError('Error al guardar la pregunta.')
    }
  }

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-2xl mx-auto">
        <h2 className="text-2xl font-bold mb-4">Agregar preguntas a la encuesta #{id}</h2>

        <form onSubmit={handleEnviar} className="space-y-4">
          <div>
            <label className="block text-sm font-medium">Texto de la pregunta</label>
            <input
              type="text"
              className="w-full border px-3 py-2 rounded"
              value={texto}
              onChange={(e) => setTexto(e.target.value)}
              required
            />
          </div>

          <div>
            <label className="block text-sm font-medium">Tipo de pregunta</label>
            <select
              className="w-full border px-3 py-2 rounded"
              value={tipo}
              onChange={(e) => setTipo(e.target.value)}
            >
              <option value="opcion">Opción múltiple</option>
              <option value="escala">Escala 1 a 5</option>
              <option value="texto">Respuesta libre (texto)</option>
            </select>
          </div>

          {tipo === 'opcion' && (
            <div>
              <label className="block text-sm font-medium mb-1">Opciones</label>
              {opciones.map((opcion, index) => (
                <input
                  key={index}
                  type="text"
                  className="w-full border px-3 py-2 rounded mb-2"
                  value={opcion}
                  onChange={(e) => handleCambiarOpcion(index, e.target.value)}
                  required
                />
              ))}
              <button
                type="button"
                onClick={handleAgregarOpcion}
                className="mt-2 text-sm text-blue-600"
              >
                ➕ Agregar opción
              </button>
            </div>
          )}

          {mensaje && <p className="text-green-600">{mensaje}</p>}
          {error && <p className="text-red-500">{error}</p>}

          <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded">
            Guardar pregunta
          </button>
        </form>

        <div className="mt-10">
          <h3 className="text-xl font-semibold mb-2">Preguntas registradas</h3>
          {preguntas.length === 0 && <p className="text-gray-500">No hay preguntas aún.</p>}

          <ul className="space-y-4">
            {preguntas.map((pregunta) => (
              <li key={pregunta.id} className="border p-4 rounded bg-gray-50">
                <div className="flex justify-between items-start">
                  <div>
                    <p className="font-medium">📝 {pregunta.texto}</p>
                    <p className="text-sm text-gray-600 mb-2">Tipo: {pregunta.tipo}</p>
                    {pregunta.tipo === 'opcion' && pregunta.opciones?.length > 0 && (
                      <ul className="mt-2 list-disc list-inside text-sm text-gray-700">
                        {pregunta.opciones.map((opcion) => (
                          <li key={opcion.id} className="flex justify-between">
                            <span>{opcion.texto}</span>
                            <button
                              onClick={() => eliminarOpcion(opcion.id)}
                              className="text-red-500 text-xs hover:underline ml-2"
                            >
                              Eliminar
                            </button>
                          </li>
                        ))}
                      </ul>
                    )}
                  </div>
                  <div className="flex flex-col gap-2 ml-4">
                    <button
                      onClick={() => navigate(`/admin/pregunta/${pregunta.id}/editar`)}
                      className="text-yellow-600 text-sm hover:underline"
                    >
                      ✏️ Editar
                    </button>
                    <button
                      onClick={() => eliminarPregunta(pregunta.id)}
                      className="text-red-600 text-sm hover:underline"
                    >
                      🗑️ Eliminar
                    </button>
                  </div>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </div>
    </>
  )
}

export default GestionPreguntas