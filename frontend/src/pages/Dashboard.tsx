import { useAuth } from '../hooks/useAuth'
import { Layout } from '../components/Layout'
import { Link } from 'react-router-dom'

export function Dashboard() {
  const { user } = useAuth()

  return (
    <Layout>
      <h1 style={{ color: '#eee', marginBottom: 8 }}>Olá, {user?.nome} 👋</h1>
      <p style={{ color: '#aaa', marginBottom: 32 }}>Bem-vindo ao VideoCut. Configure suas contas e canais para começar.</p>

      <div style={{ display: 'flex', gap: 20, flexWrap: 'wrap' }}>
        <DashCard
          to="/contas"
          icon="🔗"
          title="Contas Sociais"
          description="Conecte TikTok, Instagram e YouTube para publicação automática."
          color="#e94560"
        />
        <DashCard
          to="/canais"
          icon="📺"
          title="Canais do YouTube"
          description="Adicione canais para monitorar e gerar cortes automaticamente."
          color="#ff0000"
        />
      </div>
    </Layout>
  )
}

function DashCard({ to, icon, title, description, color }: {
  to: string; icon: string; title: string; description: string; color: string
}) {
  return (
    <Link to={to} style={{ textDecoration: 'none' }}>
      <div style={{
        background: '#16213e', borderRadius: 12, padding: 24,
        width: 260, border: '2px solid transparent', cursor: 'pointer',
        transition: 'border-color 0.2s',
      }}
        onMouseEnter={e => (e.currentTarget.style.borderColor = color)}
        onMouseLeave={e => (e.currentTarget.style.borderColor = 'transparent')}
      >
        <div style={{ fontSize: 40, marginBottom: 12 }}>{icon}</div>
        <div style={{ fontWeight: 700, fontSize: 18, color, marginBottom: 8 }}>{title}</div>
        <div style={{ color: '#aaa', fontSize: 14, lineHeight: 1.5 }}>{description}</div>
      </div>
    </Link>
  )
}
