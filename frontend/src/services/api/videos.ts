import api from './client'

export interface Video {
  id: string
  youtubeVideoId: string
  titulo: string
  duracaoSegundos: number
  status: string
  arquivoPath: string | null
  baixadoEm: string | null
  erroMensagem: string | null
  criadoEm: string
  totalCortes: number
}

export interface IniciarPipelineResult {
  videoId: string
  status: string
  mensagem: string
}

export interface CorteResumo {
  id: string
  plataforma: string
  inicioSegundos: number
  fimSegundos: number
  titulo?: string | null
  status: string
}

export interface VideoDetalhe {
  id: string
  youtubeVideoId: string
  titulo: string
  duracaoSegundos: number
  status: string
  arquivoPath: string | null
  baixadoEm: string | null
  erroMensagem: string | null
  criadoEm: string
  cortes: CorteResumo[]
}

export const videosApi = {
  listar: (pagina = 1, tamanhoPagina = 20) =>
    api.get<Video[]>('/api/videos', { params: { pagina, tamanhoPagina } }).then((r) => r.data),

  iniciarPipeline: (youtubeUrl: string, plataformas: string[] = ['tiktok', 'instagram']) =>
    api.post<IniciarPipelineResult>('/api/videos/iniciar', { youtubeUrl, plataformas }).then((r) => r.data),

  get: (id: string) =>
    api.get<VideoDetalhe>(`/api/videos/${id}`).then((r) => r.data),
}
