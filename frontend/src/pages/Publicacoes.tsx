import { useEffect, useState } from 'react'
import { Layout } from '../components/Layout'
import { publicacoesApi, type Publicacao } from '../services/api/publicacoes'

export function Publicacoes() {
  const [publicacoes, setPublicacoes] = useState<Publicacao[]>([])
  const [loading, setLoading] = useState(true)
  const [pagina, setPagina] = useState(1)
  const [tamanhoPagina] = useState(20)
  const [retentandoId, setRetentandoId] = useState<string | null>(null)

  const fetchPublicacoes = async () => {
    setLoading(true)
    try {
      const data = await publicacoesApi.listar(pagina, tamanhoPagina)
      setPublicacoes(data)
    } catch (error) {
      alert('Erro ao carregar publicações: ' + (error as Error).message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchPublicacoes() }, [pagina])

  const handleRetentar = async (id: string) => {
    if (!confirm('Retentar publicação agora?')) return
    setRetentandoId(id)
    try {
      await publicacoesApi.retentar(id)
      alert('Retry iniciado com sucesso.')
      fetchPublicacoes()
    } catch (error) {
      alert('Falha ao retentar: ' + (error as Error).message)
    } finally {
      setRetentandoId(null)
    }
  }

  return (
    <Layout>
      <div style={{ display: 'flex', alignItems: 'baseline', gap: 16, marginBottom: 20 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Publicações</h1>
        <span style={{ color: '#aaa' }}>Página {pagina}</span>
      </div>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando publicações...</p>
      ) : publicacoes.length === 0 ? (
        <p style={{ color: '#aaa' }}>Nenhuma publicação encontrada.</p>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {publicacoes.map((p) => (
            <div key={p.id} style={{ background: '#16213e', borderRadius: 10, padding: 14 }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', gap: 10, alignItems: 'start', flexWrap: 'wrap' }}>
                <div>
                  <div style={{ color: '#fff', fontWeight: 600 }}>{p.corteVideoTitulo || '(sem título)'}</div>
                  <div style={{ color: '#9ca3af', fontSize: 13 }}>
                    {p.plataforma} • {p.status} • {p.tentativas} tentativas
                  </div>
                  <div style={{ color: '#9ca3af', fontSize: 12 }}>
                    Criado em: {new Date(p.criadoEm).toLocaleString()}  
                    {p.publicadoEm ? ` • Publicado em: ${new Date(p.publicadoEm).toLocaleString()}` : ''}
                  </div>
                  {p.urlPublicada && (
                    <a href={p.urlPublicada} target="_blank" rel="noreferrer" style={{ color: '#7dd3fc', fontSize: 12 }}>
                      Abrir publicação
                    </a>
                  )}
                </div>

                <button
                  onClick={() => handleRetentar(p.id)}
                  disabled={p.status.toLowerCase() === 'pendente' || retentandoId === p.id}
                  style={{
                    background: p.status.toLowerCase() === 'erro' ? '#f97316' : '#4b5563',
                    border: 'none', color: '#fff', borderRadius: 8,
                    fontWeight: 600, cursor: 'pointer', padding: '8px 14px'
                  }}
                >
                  {retentandoId === p.id ? 'Retentando...' : 'Retentar'}
                </button>
              </div>

              {p.erroMensagem && <div style={{ marginTop: 8, color: '#f87171', fontSize: 13 }}>Erro: {p.erroMensagem}</div>}
            </div>
          ))}
        </div>
      )}

      <div style={{ display: 'flex', gap: 8, marginTop: 16 }}>
        <button onClick={() => setPagina((x) => Math.max(1, x - 1))} disabled={pagina === 1} style={buttonStyle}>Anterior</button>
        <button onClick={() => setPagina((x) => x + 1)} disabled={publicacoes.length < tamanhoPagina} style={buttonStyle}>Próxima</button>
      </div>
    </Layout>
  )
}

const buttonStyle: React.CSSProperties = {
  background: '#e94560', border: 'none', borderRadius: 8,
  color: '#fff', padding: '10px 16px', fontWeight: 600, cursor: 'pointer'
}
