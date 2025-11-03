import { useMemo } from 'react'

function parseJwt(token) {
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const jsonPayload = decodeURIComponent(
      atob(base64)
        .split('')
        .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join('')
    )
    return JSON.parse(jsonPayload)
  } catch {
    return null
  }
}

export default function useAuth() {
  const token = localStorage.getItem('token')

  return useMemo(() => {
    if (!token) return { isAuth: false, correo: null, rol: null }

    const decoded = parseJwt(token)

    const rol =
      decoded?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
      decoded?.rol ||
      null

    const correo =
      decoded?.['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
      decoded?.correo ||
      null

    return {
      isAuth: true,
      rol,
      correo,
    }
  }, [token])
}

  
