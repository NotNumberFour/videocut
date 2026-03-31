import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'

export function Login() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      await login(email, senha)
      navigate('/dashboard')
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { error?: string } } }
      setError(axiosErr.response?.data?.error ?? 'Erro ao fazer login.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div
      style={{
        minHeight: '100vh',
        background: '#09090b',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: 20,
      }}
    >
      <div
        style={{
          background: '#18181b',
          border: '1px solid #27272a',
          borderRadius: 8,
          padding: 40,
          width: '100%',
          maxWidth: 380,
          boxShadow: '0 4px 32px rgba(0,0,0,0.4)',
        }}
      >
        {/* Logo */}
        <div
          style={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            gap: 8,
            marginBottom: 28,
          }}
        >
          <div
            style={{
              width: 32,
              height: 32,
              background: '#6366f1',
              borderRadius: 7,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
            }}
          >
            <svg width="16" height="16" viewBox="0 0 24 24" fill="white">
              <polygon points="5 3 19 12 5 21 5 3" />
            </svg>
          </div>
          <span
            style={{
              fontWeight: 700,
              fontSize: 18,
              color: '#fafafa',
              letterSpacing: '-0.03em',
            }}
          >
            VideoCut
          </span>
        </div>

        <h2
          style={{
            fontSize: 20,
            fontWeight: 600,
            color: '#fafafa',
            marginBottom: 4,
            textAlign: 'center',
          }}
        >
          Entrar na conta
        </h2>
        <p
          style={{
            fontSize: 14,
            color: '#71717a',
            textAlign: 'center',
            marginBottom: 28,
          }}
        >
          Insira suas credenciais para continuar
        </p>

        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
          <Input
            type="email"
            label="E-mail"
            placeholder="voce@exemplo.com"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
          <Input
            type="password"
            label="Senha"
            placeholder="Sua senha"
            value={senha}
            onChange={(e) => setSenha(e.target.value)}
            required
          />

          {error && (
            <div
              style={{
                background: 'rgba(239,68,68,0.1)',
                border: '1px solid rgba(239,68,68,0.3)',
                borderRadius: 6,
                padding: '8px 12px',
                fontSize: 13,
                color: '#ef4444',
              }}
            >
              {error}
            </div>
          )}

          <Button
            type="submit"
            loading={loading}
            size="lg"
            style={{ marginTop: 4, width: '100%' }}
          >
            {loading ? 'Entrando...' : 'Entrar'}
          </Button>
        </form>

        <p
          style={{
            textAlign: 'center',
            marginTop: 20,
            fontSize: 14,
            color: '#71717a',
          }}
        >
          Nao tem conta?{' '}
          <Link
            to="/register"
            style={{
              color: '#6366f1',
              fontWeight: 500,
            }}
          >
            Criar conta
          </Link>
        </p>
      </div>
    </div>
  )
}
