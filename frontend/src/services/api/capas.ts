import api from './client'

export interface CapaConfig {
  id: string
  plataforma: string
  fundoImagemPath?: string | null
  backgroundColor: string
  textoAutomatico: boolean
  textoCustom?: string | null
  textoX: number
  textoY: number
  fonteTamanho: number
  fonteCor: string
  fonteFamilia: string
  alinhamentoTexto: string
  textoMaxLargura: number
  textoMaxLinhas: number
  nome?: string | null
}

export const capasApi = {
  listar: () => api.get<CapaConfig[]>('/api/layout/capa').then((r) => r.data),
  getPorPlataforma: (plataforma: string) =>
    api.get<CapaConfig>(`/api/layout/capa/${plataforma}`).then((r) => r.data),
  salvar: (plataforma: string, payload: Partial<CapaConfig>) =>
    api.put(`/api/layout/capa/${plataforma}`, payload),
}
