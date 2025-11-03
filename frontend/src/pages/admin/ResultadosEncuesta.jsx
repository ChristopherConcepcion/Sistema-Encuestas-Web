import { useParams } from 'react-router-dom'
import { useEffect, useState } from 'react'
import Navbar from '../../components/Navbar'

function ResultadosEncuesta() {
  const { encuestaId } = useParams()
  const [analisis, setAnalisis] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    const cargarAnalisis = async () => {
      try {
        const res = await fetch(`http://localhost:5028/api/Analisis/encuesta/${encuestaId}`)
        if (!res.ok) throw new Error(await res.text())
        const data = await res.json()
        setAnalisis(data)
      } catch (err) {
        console.error('❌ Error al cargar análisis:', err)
        setError('No se pudieron cargar los resultados.')
      }
    }

    cargarAnalisis()
  }, [encuestaId])

  const exportar = (tipo) => {
    const url = `http://localhost:5028/api/Analisis/exportar/${tipo}/${encuestaId}`
    window.open(url, '_blank')
  }

  return (
    <>
      <Navbar />
      <div className="p-6 max-w-5xl mx-auto">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-2xl font-bold">Resultados de Encuesta #{encuestaId}</h2>
          <div className="space-x-2">
            <button
              onClick={() => exportar('pdf')}
              className="bg-red-600 text-white px-3 py-1 rounded hover:bg-red-700 transition text-sm"
            >
              Exportar PDF
            </button>
            <button
              onClick={() => exportar('excel')}
              className="bg-green-600 text-white px-3 py-1 rounded hover:bg-green-700 transition text-sm"
            >
              Exportar Excel
            </button>
          </div>
        </div>

        {error && <p className="text-red-500">{error}</p>}

        {analisis.map((pregunta) => (
          <div key={pregunta.preguntaId} className="mb-8 border-b pb-4">
            <h3 className="text-lg font-semibold mb-1">📝 {pregunta.texto}</h3>
            <p className="text-sm text-gray-600 mb-2">Tipo: {pregunta.tipo}</p>

            {/* OPCIÓN (Multiple) */}
            {pregunta.tipo === 'opcion' && Array.isArray(pregunta.resultado) && (
              <table className="table-auto border w-full text-sm">
                <thead>
                  <tr className="bg-gray-200">
                    <th className="border px-3 py-1">Opción</th>
                    <th className="border px-3 py-1">Votos</th>
                    <th className="border px-3 py-1">%</th>
                  </tr>
                </thead>
                <tbody>
                  {pregunta.resultado.map((op, index) => (
                    <tr key={index}>
                      <td className="border px-3 py-1">{op.texto ?? op.Texto}</td>
                      <td className="border px-3 py-1 text-center">{op.votos ?? op.Votos}</td>
                      <td className="border px-3 py-1 text-center">{op.porcentaje ?? op.Porcentaje ?? 0}%</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            {/* ESCALA */}
            {pregunta.tipo === 'escala' && (
              <p className="text-blue-700 text-sm">
                🔢 Promedio: <strong>{pregunta.resultado.promedio ?? pregunta.resultado.Promedio}</strong>
              </p>
            )}

            {/* TEXTO */}
            {pregunta.tipo === 'texto' && Array.isArray(pregunta.resultado) && (
              <ul className="list-disc pl-5 text-sm">
                {pregunta.resultado.map((r, i) => (
                  <li key={i} className="mb-1">{r}</li>
                ))}
              </ul>
            )}
          </div>
        ))}
      </div>
    </>
  )
}

export default ResultadosEncuesta


