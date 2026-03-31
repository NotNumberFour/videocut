import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Layout } from '../components/Layout'
import { cortesApi, type Corte } from '../services/api/cortes'

export function Cortes() {
  const [cortes, setCortes] = useState<Corte[]>([])
  const [loading, setLoading] = useState(true)
  const [pagina, setPagina] = useState(1)
  const [tamanhoPagina] = useState(20)
  const [editing, setEditing] = useState<Corte | null>(null)
  const [saving, setSaving] = useState(false)
  const [titulo, setTitulo] = useState('')
  const [descricao, setDescricao] = useState('')
  const [hashtags, setHashtags] = useState('')

  const fetchCortes = async () => {
    setLoading(true)
    try {
      const data = await cortesApi.listar(pagina, tamanhoPagina)
      setCortes(data)
    } catch (error) {
      alert('Erro ao carregar cortes: ' + (error as Error).message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchCortes()
  }, [pagina])

  const startEdit = (corte: Corte) => {
    setEditing(corte)
    setTitulo(corte.titulo ?? '')
    setDescricao(corte.descricao ?? '')
    setHashtags(corte.hashtags ?? '')
  }

  const cancelEdit = () => {
    setEditing(null)
    setTitulo('')
    setDescricao('')
    setHashtags('')
  }

  const submitEdit = async (event: FormEvent) => {
    event.preventDefault()
    if (!editing) return

    setSaving(true)
    try {
      await cortesApi.atualizar(editing.id, { titulo, descricao, hashtags })
      alert('Corte atualizado com sucesso')
      cancelEdit()
      fetchCortes()
    } catch (error) {
      alert('Erro ao atualizar corte: ' + (error as Error).message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Layout>
      <div style={{ display: 'flex', alignItems: 'baseline', gap: 16, marginBottom: 20 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Cortes</h1>
      </div>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando cortes...</p>
      ) : cortes.length === 0 ? (
        <p style={{ color: '#aaa' }}>Nenhum corte encontrado ainda.</p>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {cortes.map((corte) => (
            <div key={corte.id} style={{ background: '#16213e', borderRadius: 10, padding: 14 }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', flexWrap: 'wrap', gap: 8 }}>
                <div>
                  <div style={{ color: '#fff', fontWeight: 600 }}>{corte.titulo || '(sem título)'}</div>
                  <div style={{ color: '#9ca3af', fontSize: 13 }}>
                    {corte.videoTitulo} • {corte.plataforma} • {corte.inicioSegundos}s → {corte.fimSegundos}s ({corte.duracaoSegundos}s)
                  </div>
                  <div style={{ color: '#9ca3af', fontSize: 12 }}>
                    Criado em: {new Date(corte.criadoEm).toLocaleString()} • Status: {corte.status}
                  </div>
                </div>
                <button
                  onClick={() => startEdit(corte)}
                  style={{ ...buttonStyle, padding: '6px 12px', fontSize: 13 }}
                >Editar</button>
              </div>

              {corte.hashtags && <div style={{ marginTop: 8, color: '#8b5cf6', fontSize: 13 }}>#{corte.hashtags}</div>}
              {corte.descricao && <div style={{ marginTop: 6, color: '#aaa', fontSize: 13 }}>{corte.descricao}</div>}
            </div>
          ))}
        </div>
      )}

      <div style={{ display: 'flex', gap: 8, marginTop: 16 }}>
        <button disabled={pagina <= 1} onClick={() => setPagina((p) => Math.max(1, p - 1))} style={buttonStyle}>Anterior</button>
        <button disabled={cortes.length < tamanhoPagina} onClick={() => setPagina((p) => p + 1)} style={buttonStyle}>Próxima</button>
        <span style={{ color: '#aaa', alignSelf: 'center' }}>Página {pagina}</span>
      </div>

      {editing && (
        <form
          onSubmit={submitEdit}
          style={{ background: '#11131f', borderRadius: 12, padding: 18, marginTop: 22, maxWidth: 720 }}
        >
          <h2 style={{ color: '#fff', marginTop: 0 }}>Editar corte</h2>
          <div style={{ display: 'grid', gap: 10 }}>
            <input value={titulo} onChange={(e) => setTitulo(e.target.value)} placeholder="Título" style={inputStyle} />
            <textarea value={descricao} onChange={(e) => setDescricao(e.target.value)} placeholder="Descrição" style={{ ...inputStyle, minHeight: 80 }} />
            <input value={hashtags} onChange={(e) => setHashtags(e.target.value)} placeholder="Hashtags (separado por espaço)" style={inputStyle} />
            <div style={{ display: 'flex', gap: 10 }}>
              <button type="submit" disabled={saving} style={buttonStyle}>
                {saving ? 'Salvando...' : 'Salvar alterações'}
              </button>
              <button type="button" onClick={cancelEdit} style={{ ...buttonStyle, background: '#555' }}>
                Cancelar
              </button>
            </div>
          </div>
        </form>
      )}
    </Layout>
  )
}

const inputStyle: React.CSSProperties = {
  background: '#0f0f23', border: '1px solid #333', borderRadius: 8,
  padding: '10px 14px', color: '#eee', fontSize: 14, outline: 'none', width: '100%',
  boxSizing: 'border-box',
}

const buttonStyle: React.CSSProperties = {
  background: '#e94560', border: 'none', borderRadius: 8,
  color: '#fff', padding: '10px 16px', fontWeight: 600, cursor: 'pointer',
}