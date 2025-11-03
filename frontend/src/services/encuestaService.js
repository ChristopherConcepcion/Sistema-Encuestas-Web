const API_URL = 'http://localhost:5028/api/Encuestas'

const crearEncuesta = async (data) => {
    const token = localStorage.getItem('token')
  
    const response = await fetch('http://localhost:5028/api/Encuestas', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(data),
    })
  
    if (!response.ok) {
      const errorText = await response.text()
      throw new Error('Error creando encuesta: ' + errorText)
    }
  
    return await response.json() // 👈 debe incluir el id
  }
  

export default {
  crearEncuesta
}
