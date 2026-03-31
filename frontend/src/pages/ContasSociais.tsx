import { useEffect, useState, useCallback } from 'react'
import { Layout } from '../components/Layout'
import { SocialAccountCard } from '../components/SocialAccountCard'
import { contasSociaisApi, type ContaSocial, type Plataforma } from '../services/api/contasSociais'

const PLATAFORMAS: Plataforma[] = ['TikTok', 'Instagram', 'YouTube']

export function ContasSociais() {
  const [contas, setContas] = useState<ContaSocial[]>([])
  const [loading, setLoading] = useState(true)

  const fetchContas = useCallback(async () => {
    try {
      const data = await contasSociaisApi.listar()
      setContas(data)
    } catch {
      // ignore
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    fetchContas()
  }, [fetchContas])

  const getContaByPlatform = (platform: Plataforma) =>
    contas.find(c => c.plataforma === platform) ?? null

  return (
    <Layout>
      <h1 style={{ color: '#eee', marginBottom: 8 }}>Contas Sociais</h1>
      <p style={{ color: '#aaa', marginBottom: 32 }}>
        Conecte suas contas. Ao clicar em "Conectar", um browser será aberto na sua tela — faça login manualmente e aguarde a confirmação.
      </p>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando...</p>
      ) : (
        <div style={{ display: 'flex', gap: 20, flexWrap: 'wrap' }}>
          {PLATAFORMAS.map(platform => (
            <SocialAccountCard
              key={platform}
              platform={platform}
              initialConta={getContaByPlatform(platform)}
              onStatusChange={fetchContas}
            />
          ))}
        </div>
      )}
    </Layout>
  )
}
