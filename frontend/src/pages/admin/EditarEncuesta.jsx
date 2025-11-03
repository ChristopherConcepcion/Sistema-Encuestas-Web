import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Navbar from '../../components/Navbar'

function EditarEncuesta() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [form, setForm] = useState({
    nombre: '',
    descripcion: '',
    esPublica: false,
    fechaExpiracion: ''
  })
  const [error, setError] = useState('')

  useEffect(() => {
    const cargar = async () => {
      try {
        const res = await fetch(`http://localhost:5028/api/Encuestas/${id}`, {
          headers: {
            Authorization: `Bearer ${localStorage.getItem('token')}`
          }
        })
        if (!res.ok) throw new Error(await res.text())
        const data = await res.json()

        setForm({
          nombre: data.nombre,
          descripcion: data.descripcion,
          esPublica: data.esPublica,
          fechaExpiracion: data.fechaExpiracion?.split('T')[0]
        })
      } catch (err) {
        setError('No se pudo cargar la encuesta.')
      }
    }

    cargar()
  }, [id])

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')

    try {
      const res = await fetch(`http://localhost:5028/api/Encuestas/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${localStorage.getItem('token')}`
        },
        body: JSON.stringify({
          id: parseInt(id),
          nombre: form.nombre,
          descripcion: form.descripcion,
          esPublica: form.esPublica,
          fechaExpiracion: form.fechaExpiracion
        })
      })

      if (!res.ok) throw new Error(await res.text())
      navigate('/admin/mis-encuestas')
    } catch (err) {
      console.error(err)
      setError('No se pudo actualizar la encuesta.')
    }
  }

  return (
    <>
      <Navbar />
      <div className="max-w-xl mx-auto p-6">
        <h2 className="text-2xl font-bold mb-4">🛠️ Editar Encuesta</h2>
        {error && <p className="text-red-500">{error}</p>}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium">Título</label>
            <input
              type="text"
              className="w-full border px-3 py-2 rounded"
              value={form.nombre}
              onChange={(e) => setForm({ ...form, nombre: e.target.value })}
              required
            />
          </div>

          <div>
            <label className="block text-sm font-medium">Descripción</label>
            <textarea
              className="w-full border px-3 py-2 rounded"
              rows={3}
              value={form.descripcion}
              onChange={(e) => setForm({ ...form, descripcion: e.target.value })}
            />
          </div>

          <div>
            <label className="block text-sm font-medium">Visibilidad</label>
            <select
              className="w-full border px-3 py-2 rounded"
              value={form.esPublica ? 'publica' : 'privada'}
              onChange={(e) =>
                setForm({ ...form, esPublica: e.target.value === 'publica' })
              }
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
              value={form.fechaExpiracion}
              onChange={(e) => setForm({ ...form, fechaExpiracion: e.target.value })}
              required
            />
          </div>

          <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded">
            Guardar cambios
          </button>
        </form>
      </div>
    </>
  )
}

export default EditarEncuesta
