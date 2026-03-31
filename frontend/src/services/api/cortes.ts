import api from './client'

export interface Corte {
  id: string
  videoFonteId: string
  videoTitulo: string
  plataforma: string
  inicioSegundos: number
  fimSegundos: number
  duracaoSegundos: number
  arquivoPath: string | null
  thumbnailPath: string | null
  titulo: string | null
  descricao: string | null
  hashtags: string | null
  status: string
  criadoEm: string
}

export const cortesApi = {
  listar: (pagina = 1, tamanhoPagina = 20) =>
    api.get<Corte[]>('/api/cortes', { params: { pagina, tamanhoPagina } }).then((r) => r.data),

  listarPorVideo: (videoId: string) =>
    api.get<Corte[]>(`/api/cortes/video/${videoId}`).then((r) => r.data),

  atualizar: (id: string, data: { titulo?: string; descricao?: string; hashtags?: string }) =>
    api.put(`/api/cortes/${id}`, data),
}
