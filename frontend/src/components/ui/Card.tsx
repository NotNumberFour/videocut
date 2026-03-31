import React from 'react'

interface CardProps {
  children: React.ReactNode
  style?: React.CSSProperties
  onClick?: () => void
  hoverable?: boolean
}

export function Card({ children, style, onClick, hoverable = false }: CardProps) {
  const [hovered, setHovered] = React.useState(false)

  return (
    <div
      onClick={onClick}
      onMouseEnter={() => hoverable && setHovered(true)}
      onMouseLeave={() => hoverable && setHovered(false)}
      style={{
        background: hovered ? '#1f1f23' : '#18181b',
        border: '1px solid #27272a',
        borderRadius: 8,
        padding: 20,
        boxShadow: '0 1px 3px rgba(0,0,0,0.3)',
        cursor: onClick ? 'pointer' : undefined,
        transition: 'background 0.15s',
        ...style,
      }}
    >
      {children}
    </div>
  )
}

interface CardHeaderProps {
  children: React.ReactNode
  style?: React.CSSProperties
}

export function CardHeader({ children, style }: CardHeaderProps) {
  return (
    <div
      style={{
        marginBottom: 16,
        paddingBottom: 16,
        borderBottom: '1px solid #27272a',
        ...style,
      }}
    >
      {children}
    </div>
  )
}

interface CardTitleProps {
  children: React.ReactNode
  style?: React.CSSProperties
}

export function CardTitle({ children, style }: CardTitleProps) {
  return (
    <h3
      style={{
        fontSize: 15,
        fontWeight: 600,
        color: '#fafafa',
        margin: 0,
        ...style,
      }}
    >
      {children}
    </h3>
  )
}
