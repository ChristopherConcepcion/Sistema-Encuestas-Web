import { BrowserRouter, Routes, Route } from 'react-router-dom'
import Login from './pages/Login'
import Registro from './pages/Registro'

// Admin
import AdminPanel from './pages/admin/AdminPanel'
import CrearEncuesta from './pages/admin/CrearEncuesta'
import GestionPreguntas from './pages/admin/GestionPreguntas'
import ResultadosEncuesta from './pages/admin/ResultadosEncuesta'
import MisEncuestas from './pages/admin/MisEncuestas'
import EditarEncuesta from './pages/admin/EditarEncuesta'
import EditarPregunta from './pages/admin/EditarPregunta'

// Usuario
import UsuarioPanel from './pages/usuario/UsuarioPanel'
import EncuestasDisponibles from './pages/usuario/EncuestasDisponibles'
import ResponderEncuesta from './pages/usuario/ResponderEncuesta'
import EncuestasRespondidas from './pages/usuario/EncuestasRespondidas'

import RutaProtegida from './components/RutaProtegida'

function App() {
  return (
    <BrowserRouter>
      <Routes>

        {/* 🔐 Autenticación */}
        <Route path="/" element={<Login />} />
        <Route path="/registro" element={<Registro />} />

        {/* 👑 Rutas de administrador */}
        <Route
          path="/admin"
          element={
            <RutaProtegida requiereRol="Administrador">
              <AdminPanel />
            </RutaProtegida>
          }
        />
        <Route
          path="/admin/crear"
          element={
            <RutaProtegida requiereRol="Administrador">
              <CrearEncuesta />
            </RutaProtegida>
          }
        />
        <Route
          path="/admin/encuesta/:id/preguntas"
          element={
            <RutaProtegida requiereRol="Administrador">
              <GestionPreguntas />
            </RutaProtegida>
          }
        />
        <Route
          path="/admin/encuesta/:encuestaId/resultados"
          element={
            <RutaProtegida requiereRol="Administrador">
              <ResultadosEncuesta />
            </RutaProtegida>
          }
        />
        <Route
          path="/admin/encuesta/:id/editar"
          element={
            <RutaProtegida requiereRol="Administrador">
              <EditarEncuesta />
            </RutaProtegida>
          }
        />
        
        <Route
          path="/admin/mis-encuestas"
          element={
            <RutaProtegida requiereRol="Administrador">
              <MisEncuestas />
            </RutaProtegida>
          }
        />

        <Route
          path="/admin/pregunta/:id/editar"
          element={
            <RutaProtegida requiereRol="Administrador">
              <EditarPregunta />
            </RutaProtegida>
          }
        />

        {/* 🙋 Rutas de usuario */}
        <Route
          path="/usuario"
          element={
            <RutaProtegida requiereRol="Usuario">
              <UsuarioPanel />
            </RutaProtegida>
          }
        />
        <Route
          path="/usuario/encuestas"
          element={
            <RutaProtegida requiereRol="Usuario">
              <EncuestasDisponibles />
            </RutaProtegida>
          }
        />
        <Route
          path="/usuario/encuesta/:id"
          element={
            <RutaProtegida requiereRol="Usuario">
              <ResponderEncuesta />
            </RutaProtegida>
          }
        />
        <Route
          path="/usuario/respondidas"
          element={
            <RutaProtegida requiereRol="Usuario">
              <EncuestasRespondidas />
            </RutaProtegida>
          }
        />


      </Routes>
    </BrowserRouter>
  )
}

export default App

