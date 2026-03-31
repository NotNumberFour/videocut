import api from './client'

export type Plataforma = 'TikTok' | 'Instagram' | 'YouTube'

export interface ContaSocial {
  id: string
  plataforma: Plataforma
  nomeExibicao: string
  status: 'desconectado' | 'conectando' | 'conectado'
  conectadoEm: string | null
}

export interface StatusConexao {
  status: string
  conectadoEm: string | null
}

export const contasSociaisApi = {
  listar: () =>
    api.get<ContaSocial[]>('/api/contas-sociais').then((r) => r.data),

  conectar: (platform: string) =>
    api.post<{ contaId: string; status: string }>(`/api/contas-sociais/${platform}/conectar`).then((r) => r.data),

  status: (platform: string) =>
    api.get<StatusConexao>(`/api/contas-sociais/${platform}/status`).then((r) => r.data),

  desconectar: (id: string) =>
    api.delete(`/api/contas-sociais/${id}`),
}
