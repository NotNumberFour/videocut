import { useState, useEffect, useRef } from 'react'
import { contasSociaisApi } from '../services/api/contasSociais'

type ConnectionState = 'idle' | 'connecting' | 'connected' | 'error'

export function useContaSocial(platform: string) {
  const [state, setState] = useState<ConnectionState>('idle')
  const [conectadoEm, setConectadoEm] = useState<string | null>(null)
  const pollingRef = useRef<ReturnType<typeof setInterval> | null>(null)

  const stopPolling = () => {
    if (pollingRef.current) {
      clearInterval(pollingRef.current)
      pollingRef.current = null
    }
  }

  const startPolling = () => {
    stopPolling()
    pollingRef.current = setInterval(async () => {
      try {
        const { status, conectadoEm: dt } = await contasSociaisApi.status(platform)
        if (status === 'conectado') {
          setState('connected')
          setConectadoEm(dt)
          stopPolling()
        }
      } catch {
        stopPolling()
        setState('error')
      }
    }, 2000)
  }

  const connect = async () => {
    try {
      setState('connecting')
      await contasSociaisApi.conectar(platform)
      startPolling()
    } catch {
      setState('error')
    }
  }

  useEffect(() => () => stopPolling(), [])

  return { state, conectadoEm, connect }
}
