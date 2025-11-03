import { useNavigate } from 'react-router-dom'
import Navbar from "../../components/Navbar"

function UsuarioPanel() {
  const navigate = useNavigate()

  return (
    <>
      <Navbar />
      <div className="p-6 text-xl">
        🙋‍♂️ Bienvenido, usuario
        <div className="mt-4 space-y-3">
          <button
            onClick={() => navigate('/usuario/encuestas')}
            className="bg-blue-600 text-white px-4 py-2 rounded hover:bg-blue-700 transition"
          >
            📋 Ver encuestas disponibles
          </button>

          <button
            onClick={() => navigate('/usuario/respondidas')}
            className="bg-gray-600 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
          >
            ✅ Ver encuestas respondidas
          </button>
        </div>
      </div>
    </>
  )
}

export default UsuarioPanel

