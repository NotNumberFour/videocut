import api from './client'

export interface Canal {
  id: string
  youtubeChannelId: string
  nome: string
  ativo: boolean
  intervaloMinutos: number
  plataformasDestino: string[]
}

export const canaisApi = {
  listar: () =>
    api.get<Canal[]>('/api/canais').then((r) => r.data),

  adicionar: (data: {
    youtubeChannelId: string
    nome: string
    intervaloMinutos: number
    plataformasDestino: string[]
  }) => api.post<Canal>('/api/canais', data).then((r) => r.data),

  remover: (id: string) =>
    api.delete(`/api/canais/${id}`),
}
