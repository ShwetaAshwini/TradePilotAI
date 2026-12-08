import { Outlet, NavLink, useNavigate } from 'react-router-dom'
import { useEffect, useRef, useState } from 'react'
import { useQueryClient } from '@tanstack/react-query'
import { getStoredUser, logout } from '../services/api'
import {
  LayoutDashboard, CandlestickChart, ScanLine, Activity, Bot, Calculator,
  NotebookPen, BriefcaseBusiness, FlaskConical, Newspaper, GraduationCap,
  CreditCard, Settings, Search,
  Bookmark,
} from 'lucide-react'

const navigation = [
  ['Dashboard', '/dashboard', LayoutDashboard],
  ['Market Overview', '/market-overview', CandlestickChart],
  ['Stock Explorer', '/stock-explorer', Search],
  ['Watchlists', '/watchlists', Bookmark],
  ['Market Scanner', '/scanner', ScanLine],
  ['Technical Analysis', '/technical', Activity],
  ['AI Assistant', '/ai', Bot],
  ['Risk Calculator', '/risk', Calculator],
  ['Trading Journal', '/journal', NotebookPen],
  ['My Portfolio', '/portfolio', BriefcaseBusiness],
  ['Strategy Lab', '/strategy', FlaskConical],
  ['Market News', '/news', Newspaper],
  ['Learning Center', '/learn', GraduationCap],
  ['Subscription', '/subscription', CreditCard],
  ['Settings', '/settings', Settings],
] as const

export default function AppLayout() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [search, setSearch] = useState('')
  const searchInput = useRef<HTMLInputElement>(null)
  const user = getStoredUser()
  const initials = (user?.displayName || user?.email || 'Guest').slice(0, 2).toUpperCase()

  useEffect(() => {
    function handleSearchShortcut(event: KeyboardEvent) {
      if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
        event.preventDefault()
        searchInput.current?.focus()
      }
    }

    window.addEventListener('keydown', handleSearchShortcut)
    return () => window.removeEventListener('keydown', handleSearchShortcut)
  }, [])

  function submitSearch(event: React.FormEvent) {
    event.preventDefault()
    const symbol = search.trim()
    if (symbol) navigate(`/stock-explorer?query=${encodeURIComponent(symbol)}`)
  }

  function signOut() {
    logout()
    queryClient.clear()
    navigate('/login', { replace: true })
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand"><span className="brand-mark">TP</span><div><strong>TradePilot</strong><span>AI</span></div></div>
        <nav aria-label="Primary navigation">
          {navigation.map(([label, path, Icon]) => (
            <NavLink key={path} to={path} aria-label={label} title={label} className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}>
              <Icon size={18} /><span>{label}</span>
            </NavLink>
          ))}
        </nav>
      </aside>
      <div className="workspace">
        <header className="topbar">
          <form className="global-search" onSubmit={submitSearch}>
            <Search size={17} />
            <input ref={searchInput} value={search} onChange={event => setSearch(event.target.value)} aria-label="Search stocks" placeholder="Search symbol or company" />
            <kbd>Ctrl/Cmd + K</kbd>
          </form>
          <div className="top-actions">
            {user
              ? <button type="button" className="avatar avatar-button" aria-label={`Sign out ${user.displayName || user.email}`} title="Sign out" onClick={signOut}>{initials}</button>
              : <button type="button" className="avatar avatar-button" aria-label="Sign in" title="Sign in" onClick={() => navigate('/login')}>IN</button>}
          </div>
        </header>
        <main><Outlet /></main>
      </div>
    </div>
  )
}
