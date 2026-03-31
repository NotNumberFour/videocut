import api from './client'

export interface AuthResult {
  id: string
  nome: string
  email: string
  token: string
}

export const authApi = {
  register: (nome: string, email: string, senha: string) =>
    api.post<AuthResult>('/api/auth/register', { nome, email, senha }).then((r) => r.data),

  login: (email: string, senha: string) =>
    api.post<AuthResult>('/api/auth/login', { email, senha }).then((r) => r.data),
}
