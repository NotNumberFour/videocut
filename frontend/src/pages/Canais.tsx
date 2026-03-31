import { useState, useEffect } from 'react'
import type { FormEvent } from 'react'
import { Layout } from '../components/Layout'
import { canaisApi, type Canal } from '../services/api/canais'

const ALL_PLATFORMS = ['TikTok', 'Instagram', 'YouTube']

export function Canais() {
  const [canais, setCanais] = useState<Canal[]>([])
  const [loading, setLoading] = useState(true)
  const [showForm, setShowForm] = useState(false)
  const [saving, setSaving] = useState(false)

  const [channelId, setChannelId] = useState('')
  const [nome, setNome] = useState('')
  const [intervalo, setIntervalo] = useState(60)
  const [plataformas, setPlataformas] = useState<string[]>(['TikTok', 'Instagram', 'YouTube'])

  const fetchCanais = async () => {
    try {
      setCanais(await canaisApi.listar())
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchCanais() }, [])

  const togglePlatform = (p: string) =>
    setPlataformas(prev => prev.includes(p) ? prev.filter(x => x !== p) : [...prev, p])

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setSaving(true)
    try {
      await canaisApi.adicionar({
        youtubeChannelId: channelId,
        nome,
        intervaloMinutos: intervalo,
        plataformasDestino: plataformas,
      })
      setChannelId(''); setNome(''); setIntervalo(60)
      setPlataformas(['TikTok', 'Instagram', 'YouTube'])
      setShowForm(false)
      fetchCanais()
    } finally {
      setSaving(false)
    }
  }

  const handleRemove = async (id: string) => {
    if (!confirm('Remover este canal?')) return
    await canaisApi.remover(id)
    fetchCanais()
  }

  return (
    <Layout>
      <div style={{ display: 'flex', alignItems: 'center', gap: 16, marginBottom: 24 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Canais do YouTube</h1>
        <button
          onClick={() => setShowForm(v => !v)}
          style={{
            marginLeft: 'auto', background: '#e94560', color: '#fff',
            border: 'none', borderRadius: 8, padding: '8px 20px',
            cursor: 'pointer', fontWeight: 600
          }}
        >
          {showForm ? 'Cancelar' : '+ Adicionar Canal'}
        </button>
      </div>

      {showForm && (
        <form onSubmit={handleSubmit} style={{
          background: '#16213e', borderRadius: 12, padding: 24,
          marginBottom: 24, display: 'flex', flexDirection: 'column', gap: 14, maxWidth: 500
        }}>
          <h3 style={{ color: '#eee', margin: 0 }}>Novo Canal</h3>
          <input
            placeholder="ID do canal (ex: UCxxxxxx)" value={channelId}
            onChange={e => setChannelId(e.target.value)} required
            style={inputStyle}
          />
          <input
            placeholder="Nome do canal" value={nome}
            onChange={e => setNome(e.target.value)} required
            style={inputStyle}
          />
          <div>
            <label style={{ color: '#aaa', fontSize: 13 }}>Verificar a cada (minutos)</label>
            <input
              type="number" value={intervalo} min={15} max={1440}
              onChange={e => setIntervalo(Number(e.target.value))}
              style={{ ...inputStyle, marginTop: 6 }}
            />
          </div>
          <div>
            <label style={{ color: '#aaa', fontSize: 13, display: 'block', marginBottom: 8 }}>
              Publicar em:
            </label>
            <div style={{ display: 'flex', gap: 12 }}>
              {ALL_PLATFORMS.map(p => (
                <label key={p} style={{ color: '#eee', fontSize: 14, cursor: 'pointer', display: 'flex', gap: 6, alignItems: 'center' }}>
                  <input
                    type="checkbox" checked={plataformas.includes(p)}
                    onChange={() => togglePlatform(p)}
                  />
                  {p}
                </label>
              ))}
            </div>
          </div>
          <button type="submit" disabled={saving} style={{
            background: '#e94560', color: '#fff', border: 'none',
            borderRadius: 8, padding: '10px', fontWeight: 600, cursor: 'pointer'
          }}>
            {saving ? 'Salvando...' : 'Adicionar Canal'}
          </button>
        </form>
      )}

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando...</p>
      ) : canais.length === 0 ? (
        <p style={{ color: '#666' }}>Nenhum canal cadastrado ainda.</p>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {canais.map(c => (
            <div key={c.id} style={{
              background: '#16213e', borderRadius: 10, padding: '16px 20px',
              display: 'flex', alignItems: 'center', gap: 16
            }}>
              <span style={{ fontSize: 28 }}>📺</span>
              <div style={{ flex: 1 }}>
                <div style={{ fontWeight: 600, color: '#eee' }}>{c.nome}</div>
                <div style={{ fontSize: 13, color: '#777' }}>
                  {c.youtubeChannelId} · {c.intervaloMinutos}min · {c.plataformasDestino.join(', ')}
                </div>
              </div>
              <span style={{
                background: c.ativo ? '#00c853' : '#555', color: '#fff',
                borderRadius: 20, padding: '2px 10px', fontSize: 12
              }}>
                {c.ativo ? 'Ativo' : 'Inativo'}
              </span>
              <button
                onClick={() => handleRemove(c.id)}
                style={{
                  background: 'transparent', color: '#f44336',
                  border: '1px solid #f44336', borderRadius: 6,
                  padding: '4px 12px', cursor: 'pointer', fontSize: 13
                }}
              >
                Remover
              </button>
            </div>
          ))}
        </div>
      )}
    </Layout>
  )
}

const inputStyle: React.CSSProperties = {
  background: '#0f0f23', border: '1px solid #333', borderRadius: 8,
  padding: '10px 14px', color: '#eee', fontSize: 14, outline: 'none', width: '100%',
  boxSizing: 'border-box',
}
