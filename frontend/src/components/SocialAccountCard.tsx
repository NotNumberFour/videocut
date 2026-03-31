import { useEffect, useState } from 'react'
import { contasSociaisApi, type ContaSocial } from '../services/api/contasSociais'
import { useContaSocial } from '../hooks/useContaSocial'

const PLATFORM_COLORS: Record<string, string> = {
  TikTok: '#ff0050',
  Instagram: '#e1306c',
  YouTube: '#ff0000',
}

const PLATFORM_ICONS: Record<string, string> = {
  TikTok: '🎵',
  Instagram: '📸',
  YouTube: '▶️',
}

interface Props {
  platform: 'TikTok' | 'Instagram' | 'YouTube'
  initialConta: ContaSocial | null
  onStatusChange: () => void
}

export function SocialAccountCard({ platform, initialConta, onStatusChange }: Props) {
  const { state, connect } = useContaSocial(platform)
  const [conta, setConta] = useState<ContaSocial | null>(initialConta)
  const [disconnecting, setDisconnecting] = useState(false)

  useEffect(() => {
    setConta(initialConta)
  }, [initialConta])

  useEffect(() => {
    if (state === 'connected') {
      onStatusChange()
    }
  }, [state])

  const statusLower = conta?.status?.toLowerCase()
  const isConnected = statusLower === 'conectado' || state === 'connected'
  const isConnecting = statusLower === 'conectando' || state === 'connecting'

  const handleConnect = async () => {
    await connect()
  }

  const handleDisconnect = async () => {
    if (!conta?.id) return
    setDisconnecting(true)
    try {
      await contasSociaisApi.desconectar(conta.id)
      setConta(null)
      onStatusChange()
    } finally {
      setDisconnecting(false)
    }
  }

  const color = PLATFORM_COLORS[platform]
  const icon = PLATFORM_ICONS[platform]

  return (
    <div style={{
      background: '#16213e', borderRadius: 12, padding: 24,
      border: `2px solid ${isConnected ? '#00c853' : isConnecting ? '#ffa000' : '#2a2a4a'}`,
      minWidth: 280, transition: 'border-color 0.3s'
    }}>
      <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 16 }}>
        <span style={{ fontSize: 32 }}>{icon}</span>
        <div>
          <div style={{ fontWeight: 700, fontSize: 18, color }}>{platform}</div>
          {isConnected && conta?.nomeExibicao && (
            <div style={{ fontSize: 13, color: '#aaa' }}>{conta.nomeExibicao}</div>
          )}
        </div>
        <div style={{ marginLeft: 'auto' }}>
          {isConnected && (
            <span style={{
              background: '#00c853', color: '#fff', borderRadius: 20,
              padding: '2px 10px', fontSize: 12, fontWeight: 600
            }}>✓ Conectado</span>
          )}
          {isConnecting && (
            <span style={{
              background: '#ffa000', color: '#fff', borderRadius: 20,
              padding: '2px 10px', fontSize: 12, fontWeight: 600
            }}>⏳ Aguardando</span>
          )}
          {!isConnected && !isConnecting && (
            <span style={{
              background: '#333', color: '#aaa', borderRadius: 20,
              padding: '2px 10px', fontSize: 12
            }}>Desconectado</span>
          )}
        </div>
      </div>

      {isConnected && conta?.conectadoEm && (
        <div style={{ fontSize: 12, color: '#777', marginBottom: 12 }}>
          Conectado em {new Date(conta.conectadoEm).toLocaleDateString('pt-BR')}
        </div>
      )}

      {isConnecting && (
        <div style={{ fontSize: 13, color: '#ffa000', marginBottom: 12 }}>
          🌐 Browser aberto — faça login e aguarde...
        </div>
      )}

      <div style={{ display: 'flex', gap: 8 }}>
        {!isConnected && !isConnecting && (
          <button
            onClick={handleConnect}
            style={{
              background: color, color: '#fff', border: 'none',
              borderRadius: 8, padding: '8px 20px', cursor: 'pointer',
              fontWeight: 600, fontSize: 14
            }}
          >
            Conectar
          </button>
        )}
        {isConnected && (
          <button
            onClick={handleDisconnect}
            disabled={disconnecting}
            style={{
              background: 'transparent', color: '#f44336',
              border: '1px solid #f44336', borderRadius: 8,
              padding: '8px 20px', cursor: 'pointer', fontSize: 14
            }}
          >
            {disconnecting ? 'Desconectando...' : 'Desconectar'}
          </button>
        )}
      </div>
    </div>
  )
}
