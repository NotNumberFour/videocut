import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { Login } from './pages/Login'
import { Register } from './pages/Register'
import { Dashboard } from './pages/Dashboard'
import { ContasSociais } from './pages/ContasSociais'
import { Canais } from './pages/Canais'
import { Videos } from './pages/Videos'
import { Cortes } from './pages/Cortes'
import { Publicacoes } from './pages/Publicacoes'
import { Layouts } from './pages/Layouts'
import { Capas } from './pages/Capas'
import { PrivateRoute } from './components/PrivateRoute'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/dashboard" element={<PrivateRoute><Dashboard /></PrivateRoute>} />
        <Route path="/videos" element={<PrivateRoute><Videos /></PrivateRoute>} />
        <Route path="/cortes" element={<PrivateRoute><Cortes /></PrivateRoute>} />
        <Route path="/publicacoes" element={<PrivateRoute><Publicacoes /></PrivateRoute>} />
        <Route path="/layouts" element={<PrivateRoute><Layouts /></PrivateRoute>} />
        <Route path="/capas" element={<PrivateRoute><Capas /></PrivateRoute>} />
        <Route path="/contas" element={<PrivateRoute><ContasSociais /></PrivateRoute>} />
        <Route path="/canais" element={<PrivateRoute><Canais /></PrivateRoute>} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
