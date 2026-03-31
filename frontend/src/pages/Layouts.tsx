import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Layout } from '../components/Layout'
import { layoutsApi, type LayoutConfig } from '../services/api/layouts'

const PLATAFORMAS = ['TikTok', 'Instagram', 'YouTube']

const defaultConfig: LayoutConfig = {
  id: null,
  plataforma: 'TikTok',
  canvasLargura: 1080,
  canvasAltura: 1920,
  fundoImagemPath: null,
  fundoCor: '#000000',
  videoX: 0,
  videoY: 0,
  videoLargura: 1080,
  videoAltura: 1920,
  videoBordaRaio: 0,
  capaImagemPath: null,
  capaGerarTitulo: true,
  capaTituloFonte: 'Arial',
  capaTituloTamanho: 72,
  capaTituloCor: '#FFFFFF',
  capaTituloCorFundo: '#00000099',
  capaTituloX: 40,
  capaTituloY: 1720,
  capaTituloLarguraMax: 1000,
  capaTituloLinhasMax: 3,
  capaTituloAlinhamento: 'center',
  nome: null,
}

export function Layouts() {
  const [configs, setConfigs] = useState<LayoutConfig[]>([])
  const [selected, setSelected] = useState('TikTok')
  const [config, setConfig] = useState<LayoutConfig>({ ...defaultConfig })
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)

  const fetchConfigs = async () => {
    setLoading(true)
    try {
      const data = await layoutsApi.listar()
      setConfigs(data)
      const initial = data.find((x) => x.plataforma === 'TikTok')
      setConfig(initial ? { ...initial } : { ...defaultConfig, plataforma: 'TikTok' })
    } catch (err) {
      alert('Erro ao carregar configurações de layout: ' + (err as Error).message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchConfigs() }, [])

  useEffect(() => {
    const chosen = configs.find((x) => x.plataforma === selected)
    setConfig(chosen ? { ...chosen } : { ...defaultConfig, plataforma: selected })
  }, [selected, configs])

  const handleChange = (key: keyof LayoutConfig, value: string | number | boolean) => {
    setConfig((prev) => ({ ...prev, [key]: value }))
  }

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    try {
      await layoutsApi.salvar(selected, {
        canvasLargura: config.canvasLargura,
        canvasAltura: config.canvasAltura,
        fundoImagemPath: config.fundoImagemPath,
        fundoCor: config.fundoCor,
        videoX: config.videoX,
        videoY: config.videoY,
        videoLargura: config.videoLargura,
        videoAltura: config.videoAltura,
        videoBordaRaio: config.videoBordaRaio,
        capaImagemPath: config.capaImagemPath,
        capaGerarTitulo: config.capaGerarTitulo,
        capaTituloFonte: config.capaTituloFonte,
        capaTituloTamanho: config.capaTituloTamanho,
        capaTituloCor: config.capaTituloCor,
        capaTituloCorFundo: config.capaTituloCorFundo,
        capaTituloX: config.capaTituloX,
        capaTituloY: config.capaTituloY,
        capaTituloLarguraMax: config.capaTituloLarguraMax,
        capaTituloLinhasMax: config.capaTituloLinhasMax,
        capaTituloAlinhamento: config.capaTituloAlinhamento,
        nome: config.nome,
      })
      alert('Layout salvo com sucesso.')
      fetchConfigs()
    } catch (err) {
      alert('Erro ao salvar layout: ' + (err as Error).message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Layout>
      <div style={{ display: 'flex', alignItems: 'baseline', gap: 16, marginBottom: 20 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Layouts</h1>
      </div>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando...</p>
      ) : (
        <>
          <div style={{ display: 'flex', gap: 10, marginBottom: 16 }}>
            {PLATAFORMAS.map((p) => (
              <button
                key={p}
                onClick={() => setSelected(p)}
                style={{
                  background: selected === p ? '#3b82f6' : '#1f2937',
                  color: '#fff', border: 'none', borderRadius: 8,
                  padding: '8px 14px', cursor: 'pointer'
                }}
              >{p}</button>
            ))}
          </div>

          <form onSubmit={handleSubmit} style={{ background: '#16213e', borderRadius: 12, padding: 20, maxWidth: 760 }}>
            <h2 style={{ color: '#fff', marginTop: 0 }}>Configurações {selected}</h2>

            <div style={{ display: 'grid', gap: 12 }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input type="number" value={config.canvasLargura} onChange={(e) => handleChange('canvasLargura', Number(e.target.value))} placeholder="Canvas Largura" style={inputStyle} />
                <input type="number" value={config.canvasAltura} onChange={(e) => handleChange('canvasAltura', Number(e.target.value))} placeholder="Canvas Altura" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input value={config.fundoImagemPath ?? ''} onChange={(e) => handleChange('fundoImagemPath', e.target.value)} placeholder="Fundo imagem path" style={inputStyle} />
                <input value={config.fundoCor} onChange={(e) => handleChange('fundoCor', e.target.value)} placeholder="Cor de fundo" style={inputStyle} />
              </div>

              <h3 style={{ color: '#fff' }}>Vídeo</h3>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input type="number" value={config.videoX} onChange={(e) => handleChange('videoX', Number(e.target.value))} placeholder="Video X" style={inputStyle} />
                <input type="number" value={config.videoY} onChange={(e) => handleChange('videoY', Number(e.target.value))} placeholder="Video Y" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input type="number" value={config.videoLargura} onChange={(e) => handleChange('videoLargura', Number(e.target.value))} placeholder="Video Largura" style={inputStyle} />
                <input type="number" value={config.videoAltura} onChange={(e) => handleChange('videoAltura', Number(e.target.value))} placeholder="Video Altura" style={inputStyle} />
              </div>
              <input type="number" value={config.videoBordaRaio} onChange={(e) => handleChange('videoBordaRaio', Number(e.target.value))} placeholder="Video Borda Raio" style={inputStyle} />

              <h3 style={{ color: '#fff' }}>Capa</h3>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input value={config.capaImagemPath ?? ''} onChange={(e) => handleChange('capaImagemPath', e.target.value)} placeholder="Capa imagem path" style={inputStyle} />
                <label style={{ color: '#eee', display: 'flex', alignItems: 'center', gap: 6 }}>
                  <input type="checkbox" checked={config.capaGerarTitulo} onChange={(e) => handleChange('capaGerarTitulo', e.target.checked)} /> Gerar título
                </label>
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input value={config.capaTituloFonte} onChange={(e) => handleChange('capaTituloFonte', e.target.value)} placeholder="Fonte título" style={inputStyle} />
                <input type="number" value={config.capaTituloTamanho} onChange={(e) => handleChange('capaTituloTamanho', Number(e.target.value))} placeholder="Tamanho título" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input value={config.capaTituloCor} onChange={(e) => handleChange('capaTituloCor', e.target.value)} placeholder="Cor título" style={inputStyle} />
                <input value={config.capaTituloCorFundo} onChange={(e) => handleChange('capaTituloCorFundo', e.target.value)} placeholder="Cor fundo título" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input type="number" value={config.capaTituloX} onChange={(e) => handleChange('capaTituloX', Number(e.target.value))} placeholder="Título X" style={inputStyle} />
                <input type="number" value={config.capaTituloY} onChange={(e) => handleChange('capaTituloY', Number(e.target.value))} placeholder="Título Y" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <input type="number" value={config.capaTituloLarguraMax} onChange={(e) => handleChange('capaTituloLarguraMax', Number(e.target.value))} placeholder="Largura max" style={inputStyle} />
                <input type="number" value={config.capaTituloLinhasMax} onChange={(e) => handleChange('capaTituloLinhasMax', Number(e.target.value))} placeholder="Linhas max" style={inputStyle} />
              </div>
              <input value={config.capaTituloAlinhamento} onChange={(e) => handleChange('capaTituloAlinhamento', e.target.value)} placeholder="Alinhamento" style={inputStyle} />
              <input value={config.nome ?? ''} onChange={(e) => handleChange('nome', e.target.value)} placeholder="Nome da configuração" style={inputStyle} />

              <button type="submit" disabled={saving} style={buttonStyle}>
                {saving ? 'Salvando...' : 'Salvar Layout'}
              </button>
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

const buttonStyle: React.CSSProperties = {
  background: '#e94560', border: 'none', borderRadius: 8,
  color: '#fff', padding: '10px 16px', fontWeight: 600, cursor: 'pointer'
}
