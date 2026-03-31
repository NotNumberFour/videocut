import { useState } from 'react'
import { authApi, type AuthResult } from '../services/api/auth'

interface AuthState {
  user: Omit<AuthResult, 'token'> | null
  token: string | null
}

function loadState(): AuthState {
  try {
    const user = localStorage.getItem('user')
    const token = localStorage.getItem('token')
    return { user: user ? JSON.parse(user) : null, token }
  } catch {
    return { user: null, token: null }
  }
}

export function useAuth() {
  const [state, setState] = useState<AuthState>(loadState)

  const saveAuth = (result: AuthResult) => {
    const { token, ...user } = result
    localStorage.setItem('token', token)
    localStorage.setItem('user', JSON.stringify(user))
    setState({ user, token })
  }

  const login = async (email: string, senha: string) => {
    const result = await authApi.login(email, senha)
    saveAuth(result)
    return result
  }

  const register = async (nome: string, email: string, senha: string) => {
    const result = await authApi.register(nome, email, senha)
    saveAuth(result)
    return result
  }

  const logout = () => {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    setState({ user: null, token: null })
  }

  return { user: state.user, token: state.token, isAuthenticated: !!state.token, login, register, logout }
}
