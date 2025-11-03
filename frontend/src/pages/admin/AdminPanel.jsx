import { useNavigate } from 'react-router-dom'
import Navbar from '../../components/Navbar'

function AdminPanel() {
  const navigate = useNavigate()

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-2xl mx-auto">
        <h2 className="text-2xl font-bold mb-6">🎩 Panel de administrador</h2>
        <div className="flex flex-col gap-4">
          <button
            onClick={() => navigate('/admin/crear')}
            className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700 transition"
          >
            ➕ Crear nueva encuesta
          </button>

          <button
            onClick={() => navigate('/admin/mis-encuestas')}
            className="bg-green-600 text-white px-4 py-2 rounded hover:bg-green-700 transition"
          >
            📋 Ver mis encuestas
          </button>
        </div>
      </div>
    </>
  )
}

export default AdminPanel
