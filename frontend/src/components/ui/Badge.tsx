import React from 'react'

type BadgeVariant = 'success' | 'error' | 'warning' | 'info' | 'default' | 'blue' | 'gray'

interface BadgeProps {
  variant?: BadgeVariant
  children: React.ReactNode
  dot?: boolean
  style?: React.CSSProperties
}

const variantStyles: Record<BadgeVariant, React.CSSProperties> = {
  success: { background: 'rgba(34,197,94,0.15)', color: '#22c55e', borderColor: 'rgba(34,197,94,0.3)' },
  error: { background: 'rgba(239,68,68,0.15)', color: '#ef4444', borderColor: 'rgba(239,68,68,0.3)' },
  warning: { background: 'rgba(245,158,11,0.15)', color: '#f59e0b', borderColor: 'rgba(245,158,11,0.3)' },
  info: { background: 'rgba(59,130,246,0.15)', color: '#3b82f6', borderColor: 'rgba(59,130,246,0.3)' },
  blue: { background: 'rgba(59,130,246,0.15)', color: '#3b82f6', borderColor: 'rgba(59,130,246,0.3)' },
  gray: { background: 'rgba(113,113,122,0.15)', color: '#71717a', borderColor: 'rgba(113,113,122,0.3)' },
  default: { background: 'rgba(99,102,241,0.15)', color: '#6366f1', borderColor: 'rgba(99,102,241,0.3)' },
}

const dotColors: Record<BadgeVariant, string> = {
  success: '#22c55e',
  error: '#ef4444',
  warning: '#f59e0b',
  info: '#3b82f6',
  blue: '#3b82f6',
  gray: '#71717a',
  default: '#6366f1',
}

export function Badge({ variant = 'default', children, dot = false, style }: BadgeProps) {
  const vs = variantStyles[variant]
  return (
    <span
      style={{
        display: 'inline-flex',
        alignItems: 'center',
        gap: 5,
        padding: '2px 8px',
        borderRadius: 4,
        fontSize: 12,
        fontWeight: 500,
        border: '1px solid',
        whiteSpace: 'nowrap',
        ...vs,
        ...style,
      }}
    >
      {dot && (
        <span
          style={{
            width: 6,
            height: 6,
            borderRadius: '50%',
            background: dotColors[variant],
            flexShrink: 0,
          }}
        />
      )}
      {children}
    </span>
  )
}
