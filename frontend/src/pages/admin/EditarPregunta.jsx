
import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Navbar from '../../components/Navbar'

function EditarPregunta() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [form, setForm] = useState({ texto: '', tipo: 'opcion' })
  const [opciones, setOpciones] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    const cargar = async () => {
      try {
        const token = localStorage.getItem('token')
        if (!token) {
          setError('No estás autenticado.')
          return
        }
  
        const res = await fetch(`http://localhost:5028/api/Preguntas/${id}`, {
          headers: { Authorization: `Bearer ${token}` }
        })
  
        if (!res.ok) throw new Error(await res.text())
        const pregunta = await res.json()
  
        setForm({ texto: pregunta.texto, tipo: pregunta.tipo })
  
        if (pregunta.tipo === 'opcion') {
          const resOpc = await fetch(`http://localhost:5028/api/OpcionesRespuesta/pregunta/${id}`, {
            headers: { Authorization: `Bearer ${token}` }
          })
          if (!resOpc.ok) throw new Error(await resOpc.text())
          const lista = await resOpc.json()
          setOpciones(lista.map(o => ({ id: o.id, texto: o.texto })))
        }
      } catch (err) {
        console.error('❌ Error cargando pregunta:', err)
        setError('No se pudo cargar la pregunta.')
      }
    }
  
    cargar()
  }, [id])
  

  const handleOpcionChange = (index, value) => {
    const nuevas = [...opciones]
    nuevas[index].texto = value
    setOpciones(nuevas)
  }

  const guardarOpcion = async (opcionId, texto) => {
    try {
      const token = localStorage.getItem('token')

      const opcion = {
        id: opcionId,
        texto,
        preguntaId: parseInt(id)
      }

      const res = await fetch(`http://localhost:5028/api/OpcionesRespuesta/${opcionId}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify(opcion)
      })

      if (!res.ok) throw new Error(await res.text())

      alert('✅ Opción actualizada.')
    } catch (err) {
      console.error('❌ Error actualizando opción:', err)
      alert('No se pudo actualizar la opción.')
    }
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    try {
      const token = localStorage.getItem('token')

      const res = await fetch(`http://localhost:5028/api/Preguntas/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({
          id: parseInt(id),
          texto: form.texto,
          tipo: form.tipo
        })
      })

      if (!res.ok) throw new Error(await res.text())

      navigate(-1)
    } catch (err) {
      setError('Error al actualizar la pregunta.')
    }
  }

  return (
    <>
      <Navbar />
      <div className="max-w-xl mx-auto p-6">
        <h2 className="text-2xl font-bold mb-4">🛠️ Editar Pregunta #{id}</h2>
        {error && <p className="text-red-500">{error}</p>}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium">Texto</label>
            <input
              type="text"
              className="w-full border px-3 py-2 rounded"
              value={form.texto}
              onChange={(e) => setForm({ ...form, texto: e.target.value })}
              required
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-500">Tipo (no editable)</label>
            <input
              type="text"
              disabled
              className="w-full border px-3 py-2 rounded bg-gray-100 text-gray-600"
              value={form.tipo}
            />
          </div>

          {form.tipo === 'opcion' && (
            <div>
              <label className="block text-sm font-medium">Opciones</label>
              {opciones.map((op, i) => (
                <div key={op.id} className="flex items-center gap-2 mb-2">
                  <input
                    type="text"
                    value={op.texto}
                    onChange={(e) => handleOpcionChange(i, e.target.value)}
                    className="w-full border px-3 py-2 rounded"
                  />
                  <button
                    type="button"
                    onClick={() => guardarOpcion(op.id, op.texto)}
                    className="bg-blue-500 text-white px-3 py-1 rounded text-sm"
                  >
                    Guardar
                  </button>
                </div>
              ))}
            </div>
          )}

          <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded">
            Guardar cambios
          </button>
        </form>
      </div>
    </>
  )
}

export default EditarPregunta
