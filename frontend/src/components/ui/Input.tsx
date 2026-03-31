import React from 'react'

interface InputProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string
  error?: string
}

export function Input({ label, error, style, ...props }: InputProps) {
  const [focused, setFocused] = React.useState(false)

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 5 }}>
      {label && (
        <label
          style={{
            fontSize: 13,
            fontWeight: 500,
            color: '#a1a1aa',
          }}
        >
          {label}
        </label>
      )}
      <input
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        style={{
          background: '#09090b',
          border: `1px solid ${error ? '#ef4444' : focused ? '#6366f1' : '#27272a'}`,
          borderRadius: 6,
          padding: '8px 12px',
          color: '#fafafa',
          fontSize: 14,
          outline: 'none',
          width: '100%',
          boxSizing: 'border-box',
          boxShadow: focused ? '0 0 0 2px rgba(99,102,241,0.2)' : 'none',
          transition: 'border-color 0.15s, box-shadow 0.15s',
          ...style,
        }}
        {...props}
      />
      {error && (
        <span style={{ fontSize: 12, color: '#ef4444' }}>{error}</span>
      )}
    </div>
  )
}

interface SelectProps extends React.SelectHTMLAttributes<HTMLSelectElement> {
  label?: string
  error?: string
  children: React.ReactNode
}

export function Select({ label, error, style, children, ...props }: SelectProps) {
  const [focused, setFocused] = React.useState(false)

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 5 }}>
      {label && (
        <label style={{ fontSize: 13, fontWeight: 500, color: '#a1a1aa' }}>
          {label}
        </label>
      )}
      <select
        onFocus={() => setFocused(true)}
        onBlur={() => setFocused(false)}
        style={{
          background: '#09090b',
          border: `1px solid ${error ? '#ef4444' : focused ? '#6366f1' : '#27272a'}`,
          borderRadius: 6,
          padding: '8px 12px',
          color: '#fafafa',
          fontSize: 14,
          outline: 'none',
          width: '100%',
          boxSizing: 'border-box',
          boxShadow: focused ? '0 0 0 2px rgba(99,102,241,0.2)' : 'none',
          transition: 'border-color 0.15s, box-shadow 0.15s',
          cursor: 'pointer',
          ...style,
        }}
        {...props}
      >
        {children}
      </select>
      {error && (
        <span style={{ fontSize: 12, color: '#ef4444' }}>{error}</span>
      )}
    </div>
  )
}
