import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

export function Register() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [nome, setNome] = useState('')
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      await register(nome, email, senha)
      navigate('/contas')
    } catch (err: any) {
      setError(err.response?.data?.error || 'Erro ao criar conta.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <h1 style={styles.title}>🎬 VideoCut</h1>
        <h2 style={styles.subtitle}>Criar Conta</h2>
        <form onSubmit={handleSubmit} style={styles.form}>
          <input
            type="text" placeholder="Seu nome" value={nome}
            onChange={e => setNome(e.target.value)}
            required style={styles.input}
          />
          <input
            type="email" placeholder="E-mail" value={email}
            onChange={e => setEmail(e.target.value)}
            required style={styles.input}
          />
          <input
            type="password" placeholder="Senha (mín. 6 caracteres)" value={senha}
            onChange={e => setSenha(e.target.value)}
            required minLength={6} style={styles.input}
          />
          {error && <div style={styles.error}>{error}</div>}
          <button type="submit" disabled={loading} style={styles.button}>
            {loading ? 'Criando...' : 'Criar Conta'}
          </button>
        </form>
        <p style={{ textAlign: 'center', marginTop: 16, color: '#aaa', fontSize: 14 }}>
          Já tem conta? <Link to="/login" style={{ color: '#e94560' }}>Entrar</Link>
        </p>
      </div>
    </div>
  )
}

const styles: Record<string, React.CSSProperties> = {
  container: {
    minHeight: '100vh', background: '#0f0f23',
    display: 'flex', alignItems: 'center', justifyContent: 'center',
  },
  card: {
    background: '#16213e', borderRadius: 12, padding: 40,
    width: '100%', maxWidth: 400, boxShadow: '0 4px 32px rgba(0,0,0,0.4)',
  },
  title: { textAlign: 'center', color: '#e94560', margin: '0 0 4px', fontSize: 28 },
  subtitle: { textAlign: 'center', color: '#eee', margin: '0 0 28px', fontWeight: 400 },
  form: { display: 'flex', flexDirection: 'column', gap: 14 },
  input: {
    background: '#0f0f23', border: '1px solid #333', borderRadius: 8,
    padding: '12px 16px', color: '#eee', fontSize: 15, outline: 'none',
  },
  button: {
    background: '#e94560', color: '#fff', border: 'none', borderRadius: 8,
    padding: '12px', fontSize: 16, fontWeight: 600, cursor: 'pointer',
  },
  error: {
    background: '#2d1b1b', color: '#f44336', borderRadius: 6,
    padding: '8px 12px', fontSize: 14,
  },
}
