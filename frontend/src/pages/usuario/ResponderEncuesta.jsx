import { useParams } from 'react-router-dom'
import { useEffect, useState } from 'react'
import Navbar from '../../components/Navbar'

function ResponderEncuesta() {
  const { id } = useParams()
  const [preguntas, setPreguntas] = useState([])
  const [respuestasUsuario, setRespuestasUsuario] = useState({})
  const [yaRespondida, setYaRespondida] = useState(false)
  const [error, setError] = useState('')
  const [mensaje, setMensaje] = useState('')

  useEffect(() => {
    const cargarDatos = async () => {
      try {
        const token = localStorage.getItem('token')

        const resPreguntas = await fetch(`http://localhost:5028/api/Preguntas/encuesta/${id}`, {
          headers: { Authorization: `Bearer ${token}` }
        })
        if (!resPreguntas.ok) throw new Error(await resPreguntas.text())
        const preguntasData = await resPreguntas.json()
        setPreguntas(preguntasData)

        const resRespuestas = await fetch(`http://localhost:5028/api/Respuestas/mis-respuestas`, {
          headers: { Authorization: `Bearer ${token}` }
        })
        const respuestas = await resRespuestas.json()

        const respuestasFiltradas = respuestas
          .filter(r => preguntasData.find(p => p.id === r.preguntaId))
          .reduce((acc, r) => {
            acc[r.preguntaId] = r.valor
            return acc
          }, {})

        if (Object.keys(respuestasFiltradas).length === preguntasData.length) {
          setYaRespondida(true)
        }

        setRespuestasUsuario(respuestasFiltradas)
      } catch (err) {
        console.error('❌ Error cargando encuesta:', err)
        setError('No se pudo cargar la encuesta.')
      }
    }

    cargarDatos()
  }, [id])

  const handleResponder = async () => {
    try {
      const token = localStorage.getItem('token')

      for (const pregunta of preguntas) {
        const valor = respuestasUsuario[pregunta.id]
        let body = { preguntaId: pregunta.id }

        if (pregunta.tipo === 'texto') {
          body.texto = valor
        } else if (pregunta.tipo === 'escala') {
          body.escala = parseInt(valor)
        } else if (pregunta.tipo === 'opcion') {
          body.opcionId = parseInt(valor)
        }

        const res = await fetch('http://localhost:5028/api/Respuestas', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify(body)
        })

        if (!res.ok) throw new Error(await res.text())
      }

      setMensaje('✅ Respuestas enviadas correctamente.')
      setYaRespondida(true)
    } catch (err) {
      console.error('❌ Error al enviar respuestas:', err)
      setError('No se pudieron enviar las respuestas.')
    }
  }

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-3xl mx-auto">
        <h2 className="text-2xl font-bold mb-6">Responder Encuesta #{id}</h2>
        {mensaje && <p className="text-green-600 mb-4">{mensaje}</p>}
        {error && <p className="text-red-500 mb-4">{error}</p>}

        {preguntas.map((pregunta) => (
          <div key={pregunta.id} className="mb-6">
            <label className="block font-semibold mb-1">{pregunta.texto}</label>

            {yaRespondida ? (
              <>
                {pregunta.tipo === 'texto' && (
                  <p className="italic text-gray-700 bg-gray-100 p-2 rounded">
                    {respuestasUsuario[pregunta.id]}
                  </p>
                )}

                {pregunta.tipo === 'escala' && (
                  <p className="text-blue-600 font-bold">Escala: {respuestasUsuario[pregunta.id]}</p>
                )}

                {pregunta.tipo === 'opcion' && (
                  <ul className="text-sm space-y-1">
                    {pregunta.opciones.map((op) => (
                      <li key={op.id}>
                        <input
                          type="radio"
                          checked={respuestasUsuario[pregunta.id] === String(op.id)}
                          disabled
                        />{" "}
                        {op.texto}
                      </li>
                    ))}
                  </ul>
                )}
              </>
            ) : (
              <>
                {pregunta.tipo === 'texto' && (
                  <textarea
                    className="w-full border px-3 py-2 rounded"
                    value={respuestasUsuario[pregunta.id] || ''}
                    onChange={(e) =>
                      setRespuestasUsuario(prev => ({ ...prev, [pregunta.id]: e.target.value }))
                    }
                    rows={3}
                  />
                )}

                {pregunta.tipo === 'escala' && (
                  <input
                    type="range"
                    min="1"
                    max="5"
                    value={respuestasUsuario[pregunta.id] || 3}
                    onChange={(e) =>
                      setRespuestasUsuario(prev => ({ ...prev, [pregunta.id]: e.target.value }))
                    }
                    className="w-full"
                  />
                )}

                {pregunta.tipo === 'opcion' && (
                  <ul className="text-sm space-y-1">
                    {pregunta.opciones.map((op) => (
                      <li key={op.id}>
                        <label className="flex items-center gap-2">
                          <input
                            type="radio"
                            name={`pregunta-${pregunta.id}`}
                            value={op.id}
                            checked={respuestasUsuario[pregunta.id] === String(op.id)}
                            onChange={(e) =>
                              setRespuestasUsuario(prev => ({ ...prev, [pregunta.id]: e.target.value }))
                            }
                          />
                          {op.texto}
                        </label>
                      </li>
                    ))}
                  </ul>
                )}
              </>
            )}
          </div>
        ))}

        {!yaRespondida && preguntas.length > 0 && (
          <button
            onClick={handleResponder}
            className="bg-blue-600 text-white px-4 py-2 rounded"
          >
            Enviar respuestas
          </button>
        )}
      </div>
    </>
  )
}

export default ResponderEncuesta
