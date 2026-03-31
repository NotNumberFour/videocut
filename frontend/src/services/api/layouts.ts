import api from './client'

export interface LayoutConfig {
  id: string | null
  plataforma: string
  canvasLargura: number
  canvasAltura: number
  fundoImagemPath?: string | null
  fundoCor: string
  videoX: number
  videoY: number
  videoLargura: number
  videoAltura: number
  videoBordaRaio: number
  capaImagemPath?: string | null
  capaGerarTitulo: boolean
  capaTituloFonte: string
  capaTituloTamanho: number
  capaTituloCor: string
  capaTituloCorFundo: string
  capaTituloX: number
  capaTituloY: number
  capaTituloLarguraMax: number
  capaTituloLinhasMax: number
  capaTituloAlinhamento: string
  nome?: string | null
}

export const layoutsApi = {
  listar: () => api.get<LayoutConfig[]>('/api/layout').then((r) => r.data),
  getPorPlataforma: (plataforma: string) =>
    api.get<LayoutConfig>(`/api/layout/${plataforma}`).then((r) => r.data),
  salvar: (plataforma: string, payload: Partial<LayoutConfig>) =>
    api.put(`/api/layout/${plataforma}`, payload),
}
