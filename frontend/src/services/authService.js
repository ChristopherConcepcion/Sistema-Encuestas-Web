const API_URL = 'http://localhost:5028/api'; // cambia esto si tu backend usa otro puerto

const login = async (correo, contrasena) => {
  const response = await fetch(`${API_URL}/Usuarios/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ correo, contrasena }), // usa los mismos nombres exactos que el backend
  });
  

  if (!response.ok) {
    throw new Error('Error al iniciar sesión');
  }

  return await response.json(); // debe retornar { token, rol }
};

export default { login };
