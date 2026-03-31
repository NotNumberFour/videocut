import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Layout } from '../components/Layout'
import { videosApi, type Video, type VideoDetalhe } from '../services/api/videos'

const DEFAULT_PLATFORMS = ['tiktok', 'instagram', 'youtube']

export function Videos() {
  const [videos, setVideos] = useState<Video[]>([])
  const [loading, setLoading] = useState(true)
  const [submitting, setSubmitting] = useState(false)
  const [youtubeUrl, setYoutubeUrl] = useState('')
  const [platforms, setPlatforms] = useState<string[]>(['tiktok', 'instagram'])
  const [selectedVideo, setSelectedVideo] = useState<VideoDetalhe | null>(null)
  const [detailLoading, setDetailLoading] = useState(false)

  const fetchVideos = async () => {
    setLoading(true)
    try {
      setVideos(await videosApi.listar())
    } catch (error) {
      alert('Erro ao listar vídeos: ' + (error as Error).message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchVideos() }, [])

  const togglePlatform = (platform: string) =>
    setPlatforms((prev) =>
      prev.includes(platform)
        ? prev.filter((p) => p !== platform)
        : [...prev, platform]
    )

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (!youtubeUrl.trim()) return

    setSubmitting(true)
    try {
      const result = await videosApi.iniciarPipeline(youtubeUrl.trim(), platforms.length > 0 ? platforms : ['tiktok', 'instagram'])
      alert(`Pipeline iniciado: ${result.mensagem}`)
      setYoutubeUrl('')
      setPlatforms(['tiktok', 'instagram'])
      await fetchVideos()
      setSelectedVideo(null)
    } catch (error) {
      alert('Erro ao iniciar pipeline: ' + (error as Error).message)
    } finally {
      setSubmitting(false)
    }
  }

  const showDetails = async (videoId: string) => {
    setDetailLoading(true)
    try {
      setSelectedVideo(await videosApi.get(videoId))
    } catch (error) {
      alert('Erro ao carregar detalhes: ' + (error as Error).message)
    } finally {
      setDetailLoading(false)
    }
  }

  return (
    <Layout>
      <div style={{ display: 'flex', alignItems: 'center', gap: 16, marginBottom: 20 }}>
        <h1 style={{ color: '#eee', margin: 0 }}>Vídeos</h1>
      </div>

      <form
        onSubmit={handleSubmit}
        style={{
          background: '#16213e', borderRadius: 12, padding: 20,
          display: 'flex', flexDirection: 'column', gap: 10, marginBottom: 20,
          maxWidth: 720
        }}
      >
        <h3 style={{ margin: 0, color: '#fff' }}>Iniciar pipeline</h3>
        <input
          value={youtubeUrl}
          onChange={(e) => setYoutubeUrl(e.target.value)}
          placeholder="URL do vídeo do YouTube"
          style={inputStyle}
          required
        />

        <div style={{ display: 'flex', gap: 12, flexWrap: 'wrap' }}>
          {DEFAULT_PLATFORMS.map((platform) => (
            <label key={platform} style={{ color: '#eee', fontSize: 14, display: 'flex', gap: 6, alignItems: 'center' }}>
              <input
                type="checkbox"
                checked={platforms.includes(platform)}
                onChange={() => togglePlatform(platform)}
              />
              {platform}
            </label>
          ))}
        </div>

        <button type="submit" disabled={submitting} style={buttonStyle}>
          {submitting ? 'Iniciando...' : 'Iniciar Pipeline'}
        </button>
      </form>

      {loading ? (
        <p style={{ color: '#aaa' }}>Carregando vídeos...</p>
      ) : videos.length === 0 ? (
        <p style={{ color: '#aaa' }}>Nenhum vídeo encontrado. Inicie a pipeline com um link do YouTube.</p>
      ) : (
        <div style={{ display: 'grid', gap: 12 }}>
          {videos.map((video) => (
            <div key={video.id} style={{ background: '#16213e', borderRadius: 10, padding: 14, display: 'grid', gap: 8 }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start', gap: 10 }}>
                <div style={{ color: '#e0e0e0', fontWeight: 600, fontSize: 16 }}>{video.titulo || video.youtubeVideoId}</div>
                <button
                  onClick={() => showDetails(video.id)}
                  style={{ ...buttonStyle, padding: '6px 12px', width: 'auto', fontSize: 12 }}
                >
                  Ver detalhes
                </button>
              </div>
              <div style={{ color: '#9ca3af', fontSize: 13 }}>
                Status: <strong>{video.status}</strong> • Duração: {video.duracaoSegundos}s • Cortes: {video.totalCortes}
              </div>
              <div style={{ color: '#9ca3af', fontSize: 12 }}>
                Criado em: {new Date(video.criadoEm).toLocaleString()} • Baixado em: {video.baixadoEm ? new Date(video.baixadoEm).toLocaleString() : '—'}
              </div>
              {video.erroMensagem && <div style={{ color: '#f87171', fontSize: 13 }}>Erro: {video.erroMensagem}</div>}
            </div>
          ))}
        </div>
      )}

      {selectedVideo && (
        <div style={{ marginTop: 24, background: '#11131f', borderRadius: 12, padding: 18 }}>
          <h3 style={{ color: '#fff', marginTop: 0 }}>Detalhes do vídeo</h3>
          {detailLoading ? (
            <p style={{ color: '#aaa' }}>Carregando detalhes...</p>
          ) : (
            <>
              <p style={{ color: '#ccc', margin: '4px 0' }}>ID: {selectedVideo.id}</p>
              <p style={{ color: '#ccc', margin: '4px 0' }}>YouTube ID: {selectedVideo.youtubeVideoId}</p>
              <p style={{ color: '#ccc', margin: '4px 0' }}>Status: {selectedVideo.status}</p>
              <p style={{ color: '#ccc', margin: '4px 0' }}>Total de cortes: {selectedVideo.cortes.length}</p>

              {selectedVideo.cortes.length > 0 ? (
                <div style={{ marginTop: 12 }}>
                  <strong style={{ color: '#fff' }}>Cortes:</strong>
                  <ul style={{ margin: '8px 0', paddingLeft: 20, color: '#ccc' }}>
                    {selectedVideo.cortes.map((corte) => (
                      <li key={corte.id} style={{ marginBottom: 4 }}>
                        #{corte.id.slice(0, 8)}: {corte.plataforma} {corte.inicioSegundos}s → {corte.fimSegundos}s [{corte.status}]
                      </li>
                    ))}
                  </ul>
                </div>
              ) : (
                <p style={{ color: '#aaa', margin: 0 }}>Ainda não há cortes para este vídeo.</p>
              )}
            </>
          )}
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

const buttonStyle: React.CSSProperties = {
  background: '#e94560', border: 'none', borderRadius: 8,
  color: '#fff', padding: '10px 16px', fontWeight: 600, cursor: 'pointer',
  marginTop: 6,
}
