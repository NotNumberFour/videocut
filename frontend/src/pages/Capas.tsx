import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Layout } from '../components/Layout'
import { capasApi, type CapaConfig } from '../services/api/capas'

const PLATAFORMAS = ['TikTok', 'Instagram', 'YouTube']

const DEFAULT_CAPA: CapaConfig = {
  id: '',
  plataforma: 'TikTok',
  fundoImagemPath: '',
  backgroundColor: '#1a1a2e',
  textoAutomatico: true,
  textoCustom: '',
  textoX: 50,
  textoY: 900,
  fonteTamanho: 64,
  fonteCor: '#FFFFFF',
  fonteFamilia: 'Arial',
  alinhamentoTexto: 'center',
  textoMaxLargura: 980,
  textoMaxLinhas: 3,
  nome: '',
}

export function Capas() {
  const [capas, setCapas] = useState<CapaConfig[]>([])
  const [selectedPlatform, setSelectedPlatform] = useState('TikTok')
  const [capa, setCapa] = useState<CapaConfig>({ ...DEFAULT_CAPA })
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)

  const fetchCapas = async () => {
    setLoading(true)
    try {
      const data = await capasApi.listar()
      setCapas(data)
      const found = data.find((c) => c.plataforma === 'TikTok')
      if (found) setCapa(found)
      else setCapa({ ...DEFAULT_CAPA, plataforma: 'TikTok' })
    } catch (error) {
      alert('Erro ao listar capas: ' + (error as Error).message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchCapas() }, [])

  useEffect(() => {
    const existing = capas.find((c) => c.plataforma === selectedPlatform)
    if (existing) {
      setCapa(existing)
    } else {
      setCapa({ ...DEFAULT_CAPA, plataforma: selectedPlatform })
    }
  }, [selectedPlatform, capas])

  const handleInput = (key: keyof CapaConfig, value: string | number | boolean) => {
    setCapa((prev) => ({ ...prev, [key]: value }))
  }

  const handleSalvar = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    try {
      await capasApi.salvar(selectedPlatform, {
        fundoImagemPath: capa.fundoImagemPath,
        backgroundColor: capa.backgroundColor,
        textoAutomatico: capa.textoAutomatico,
        textoCustom: capa.textoCustom,
        textoX: capa.textoX,
        textoY: capa.textoY,
        fonteTamanho: capa.fonteTamanho,
        fonteCor: capa.fonteCor,
        fonteFamilia: capa.fonteFamilia,
        alinhamentoTexto: capa.alinhamentoTexto,
        textoMaxLargura: capa.textoMaxLargura,
        textoMaxLinhas: capa.textoMaxLinhas,
        nome: capa.nome,
      })
      alert('Configuração de capa salva com sucesso.')
      fetchCapas()
    } catch (error) {
      alert('Erro ao salvar capa: ' + (error as Error).message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Layout>
      <div style={{ display: 'flex', gap: 12, alignItems: 'baseline', marginBottom: 18 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Capas</h1>
        <span style={{ color: '#aaa' }}>Plataforma selecionada: {selectedPlatform}</span>
      </div>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando...</p>
      ) : (
        <>
          <div style={{ display: 'flex', gap: 8, marginBottom: 16 }}>
            {PLATAFORMAS.map((p) => (
              <button
                key={p}
                onClick={() => setSelectedPlatform(p)}
                style={{
                  background: selectedPlatform === p ? '#3b82f6' : '#1f2937',
                  color: '#fff', border: 'none', borderRadius: 8,
                  padding: '8px 14px', cursor: 'pointer'
                }}
              >{p}</button>
            ))}
          </div>

          <form onSubmit={handleSalvar} style={{ background: '#16213e', borderRadius: 12, padding: 20, maxWidth: 760 }}>
            <div style={{ display: 'grid', gap: 12 }}>
              <input value={capa.fundoImagemPath ?? ''} onChange={(e) => handleInput('fundoImagemPath', e.target.value)} placeholder="Fundo imagem path" style={inputStyle} />
              <input value={capa.backgroundColor} onChange={(e) => handleInput('backgroundColor', e.target.value)} placeholder="Cor de fundo" style={inputStyle} />

              <label style={labelStyle}><input type="checkbox" checked={capa.textoAutomatico} onChange={(e) => handleInput('textoAutomatico', e.target.checked)} /> Texto automático</label>
              <textarea value={capa.textoCustom ?? ''} onChange={(e) => handleInput('textoCustom', e.target.value)} placeholder="Texto custom" style={{ ...inputStyle, minHeight: 70 }} />

              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: 10 }}>
                <input type="number" value={capa.textoX} onChange={(e) => handleInput('textoX', Number(e.target.value))} placeholder="Texto X" style={inputStyle} />
                <input type="number" value={capa.textoY} onChange={(e) => handleInput('textoY', Number(e.target.value))} placeholder="Texto Y" style={inputStyle} />
              </div>

              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: 10 }}>
                <input type="number" value={capa.fonteTamanho} onChange={(e) => handleInput('fonteTamanho', Number(e.target.value))} placeholder="Fonte tamanho" style={inputStyle} />
                <input value={capa.fonteCor} onChange={(e) => handleInput('fonteCor', e.target.value)} placeholder="Fonte cor" style={inputStyle} />
              </div>

              <input value={capa.fonteFamilia} onChange={(e) => handleInput('fonteFamilia', e.target.value)} placeholder="Fonte família" style={inputStyle} />
              <input value={capa.alinhamentoTexto} onChange={(e) => handleInput('alinhamentoTexto', e.target.value)} placeholder="Alinhamento texto" style={inputStyle} />

              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: 10 }}>
                <input type="number" value={capa.textoMaxLargura} onChange={(e) => handleInput('textoMaxLargura', Number(e.target.value))} placeholder="Texto max largura" style={inputStyle} />
                <input type="number" value={capa.textoMaxLinhas} onChange={(e) => handleInput('textoMaxLinhas', Number(e.target.value))} placeholder="Texto max linhas" style={inputStyle} />
              </div>

              <input value={capa.nome ?? ''} onChange={(e) => handleInput('nome', e.target.value)} placeholder="Nome" style={inputStyle} />

              <button type="submit" disabled={saving} style={buttonStyle}>{saving ? 'Salvando...' : 'Salvar Capa'}</button>
            </div>
          </form>
        </>
      )}
    </Layout>
  )
}

const inputStyle: React.CSSProperties = {
  background: '#0f0f23', border: '1px solid #333', borderRadius: 8,
  padding: '10px 14px', color: '#eee', fontSize: 14, outline: 'none', width: '100%', boxSizing: 'border-box'
}

const labelStyle: React.CSSProperties = { color: '#eee', fontSize: 14, display: 'flex', alignItems: 'center', gap: 8 }
const buttonStyle: React.CSSProperties = { background: '#e94560', border: 'none', borderRadius: 8, color: '#fff', padding: '10px 16px', fontWeight: 600, cursor: 'pointer' }
