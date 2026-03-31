import api from './client'

export interface Publicacao {
  id: string
  corteId: string
  corteVideoTitulo: string
  plataforma: string
  status: string
  publicadoEm: string | null
  urlPublicada: string | null
  erroMensagem: string | null
  tentativas: number
  criadoEm: string
}

export const publicacoesApi = {
  listar: (pagina = 1, tamanhoPagina = 20) =>
    api.get<Publicacao[]>('/api/publicacoes', { params: { pagina, tamanhoPagina } }).then((r) => r.data),

  retentar: (id: string) =>
    api.post(`/api/publicacoes/${id}/retentar`),
}
