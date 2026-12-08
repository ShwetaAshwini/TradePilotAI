import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { login, register } from '../services/api'

export default function LoginPage() {
  const navigate = useNavigate()
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [displayName, setDisplayName] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    if (mode === 'register') {
      const meetsPasswordRequirements = password.length >= 10 &&
        /[a-z]/.test(password) &&
        /[A-Z]/.test(password) &&
        /\d/.test(password) &&
        /[^A-Za-z0-9]/.test(password)
      if (!meetsPasswordRequirements) {
        setError('Use at least 10 characters, including uppercase and lowercase letters, a number, and a symbol.')
        return
      }
      if (password !== confirmPassword) {
        setError('Passwords do not match.')
        return
      }
    }

    setIsSubmitting(true)
    try {
      if (mode === 'login') await login(email, password)
      else await register(email, password, displayName)
      navigate('/dashboard')
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Authentication failed')
    } finally {
      setIsSubmitting(false)
    }
  }

  function switchMode() {
    setMode(mode === 'login' ? 'register' : 'login')
    setError('')
    setPassword('')
    setConfirmPassword('')
  }

  return (
    <main className="auth-page">
      <form className="panel auth-card" onSubmit={submit} aria-busy={isSubmitting}>
        <div className="brand auth-brand"><span className="brand-mark">TP</span><div><strong>TradePilot</strong><span>AI</span></div></div>
        <p className="eyebrow">{mode === 'login' ? 'Welcome back' : 'Create account'}</p>
        <h1>{mode === 'login' ? 'Sign in' : 'Register'}</h1>
        {mode === 'register' && <label>Display name<input autoComplete="name" value={displayName} onChange={event => setDisplayName(event.target.value)} required /></label>}
        <label>Email<input type="email" autoComplete="email" value={email} onChange={event => setEmail(event.target.value)} required /></label>
        <label>Password<input type="password" autoComplete={mode === 'login' ? 'current-password' : 'new-password'} value={password} onChange={event => setPassword(event.target.value)} required minLength={mode === 'register' ? 10 : undefined} /></label>
        {mode === 'register' && (
          <>
            <p className="password-hint">At least 10 characters, with uppercase and lowercase letters, a number, and a symbol.</p>
            <label>Confirm password<input type="password" autoComplete="new-password" value={confirmPassword} onChange={event => setConfirmPassword(event.target.value)} required /></label>
          </>
        )}
        {error && <p className="form-error" role="alert">{error}</p>}
        {mode === 'login' && error === 'Invalid email or password.' && (
          <p className="password-hint">
            Check your email and password. Accounts created while production used temporary storage may need to be registered again.
          </p>
        )}
        <button className="primary-button" type="submit" disabled={isSubmitting}>{isSubmitting ? 'Please wait...' : mode === 'login' ? 'Sign in' : 'Create account'}</button>
        <button className="text-button auth-switch" type="button" onClick={switchMode} disabled={isSubmitting}>
          {mode === 'login' ? 'New to TradePilot? Create an account' : 'Already registered? Sign in'}
        </button>
      </form>
    </main>
  )
}
