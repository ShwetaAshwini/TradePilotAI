import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { login, register } from '../services/api'

export default function LoginPage() {
  const navigate = useNavigate()
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [displayName, setDisplayName] = useState('')
  const [error, setError] = useState('')

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    try {
      if (mode === 'login') await login(email, password)
      else await register(email, password, displayName)
      navigate('/dashboard')
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Authentication failed')
    }
  }

  return (
    <main className="auth-page">
      <form className="panel auth-card" onSubmit={submit}>
        <div className="brand auth-brand"><span className="brand-mark">TP</span><div><strong>TradePilot</strong><span>AI</span></div></div>
        <p className="eyebrow">{mode === 'login' ? 'Welcome back' : 'Create account'}</p>
        <h1>{mode === 'login' ? 'Sign in' : 'Register'}</h1>
        {mode === 'register' && <label>Display name<input value={displayName} onChange={event => setDisplayName(event.target.value)} required /></label>}
        <label>Email<input type="email" value={email} onChange={event => setEmail(event.target.value)} required /></label>
        <label>Password<input type="password" value={password} onChange={event => setPassword(event.target.value)} required minLength={10} /></label>
        {error && <p className="form-error">{error}</p>}
        <button className="primary-button" type="submit">{mode === 'login' ? 'Sign in' : 'Create account'}</button>
        <button className="text-button auth-switch" type="button" onClick={() => setMode(mode === 'login' ? 'register' : 'login')}>
          {mode === 'login' ? 'New to TradePilot? Create an account' : 'Already registered? Sign in'}
        </button>
      </form>
    </main>
  )
}
