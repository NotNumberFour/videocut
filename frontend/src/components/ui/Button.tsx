import React from 'react'
import { Spinner } from './Spinner'

type ButtonVariant = 'primary' | 'secondary' | 'ghost' | 'danger'
type ButtonSize = 'sm' | 'md' | 'lg'

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant
  size?: ButtonSize
  loading?: boolean
  children: React.ReactNode
}

const variantBase: Record<ButtonVariant, React.CSSProperties> = {
  primary: {
    background: '#6366f1',
    color: '#fff',
    border: '1px solid #6366f1',
  },
  secondary: {
    background: '#27272a',
    color: '#fafafa',
    border: '1px solid #3f3f46',
  },
  ghost: {
    background: 'transparent',
    color: '#a1a1aa',
    border: '1px solid transparent',
  },
  danger: {
    background: 'transparent',
    color: '#ef4444',
    border: '1px solid #ef4444',
  },
}

const sizeStyles: Record<ButtonSize, React.CSSProperties> = {
  sm: { padding: '4px 12px', fontSize: 13, height: 30 },
  md: { padding: '6px 16px', fontSize: 14, height: 36 },
  lg: { padding: '10px 24px', fontSize: 15, height: 44 },
}

export function Button({
  variant = 'primary',
  size = 'md',
  loading = false,
  disabled,
  children,
  style,
  ...props
}: ButtonProps) {
  const isDisabled = disabled || loading

  return (
    <button
      disabled={isDisabled}
      style={{
        display: 'inline-flex',
        alignItems: 'center',
        justifyContent: 'center',
        gap: 6,
        fontWeight: 500,
        borderRadius: 6,
        cursor: isDisabled ? 'not-allowed' : 'pointer',
        opacity: isDisabled ? 0.6 : 1,
        transition: 'background 0.15s, opacity 0.15s',
        whiteSpace: 'nowrap',
        ...variantBase[variant],
        ...sizeStyles[size],
        ...style,
      }}
      onMouseEnter={(e) => {
        if (isDisabled) return
        const el = e.currentTarget
        if (variant === 'primary') el.style.background = '#4f46e5'
        if (variant === 'secondary') el.style.background = '#3f3f46'
        if (variant === 'ghost') el.style.background = '#27272a'
        if (variant === 'danger') el.style.background = 'rgba(239,68,68,0.1)'
      }}
      onMouseLeave={(e) => {
        if (isDisabled) return
        const el = e.currentTarget
        if (variant === 'primary') el.style.background = '#6366f1'
        if (variant === 'secondary') el.style.background = '#27272a'
        if (variant === 'ghost') el.style.background = 'transparent'
        if (variant === 'danger') el.style.background = 'transparent'
      }}
      {...props}
    >
      {loading && <Spinner size={14} />}
      {children}
    </button>
  )
}
