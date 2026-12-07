import { Outlet, NavLink, useNavigate } from 'react-router-dom'
import { useState } from 'react'
import { getStoredUser, logout } from '../services/api'
import {
  LayoutDashboard, CandlestickChart, ScanLine, Activity, Bot, Calculator,
  NotebookPen, BriefcaseBusiness, FlaskConical, Newspaper, GraduationCap,
  CreditCard, Settings, Search, Bell, Sun,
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
  const [search, setSearch] = useState('')
  const [theme, setTheme] = useState<'dark' | 'light'>('dark')
  const user = getStoredUser()
  const initials = (user?.displayName || user?.email || 'Guest').slice(0, 2).toUpperCase()

  function submitSearch(event: React.FormEvent) {
    event.preventDefault()
    const symbol = search.trim()
    if (symbol) navigate(`/stock-explorer?query=${encodeURIComponent(symbol)}`)
  }

  function toggleTheme() {
    const next = theme === 'dark' ? 'light' : 'dark'
    setTheme(next)
    document.documentElement.dataset.theme = next
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand"><span className="brand-mark">TP</span><div><strong>TradePilot</strong><span>AI</span></div></div>
        <nav aria-label="Primary navigation">
          {navigation.map(([label, path, Icon]) => (
            <NavLink key={path} to={path} className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}>
              <Icon size={18} /><span>{label}</span>
            </NavLink>
          ))}
        </nav>
        <div className="plan-card"><span>Free plan</span><strong>Usage 12%</strong><div><i /></div></div>
      </aside>
      <div className="workspace">
        <header className="topbar">
          <form className="global-search" onSubmit={submitSearch}>
            <Search size={17} />
            <input value={search} onChange={event => setSearch(event.target.value)} aria-label="Search stocks" placeholder="Search symbol or company" />
            <kbd>⌘ K</kbd>
          </form>
          <div className="top-actions"><button type="button" aria-label="Toggle theme" onClick={toggleTheme}><Sun size={18} /></button><button type="button" aria-label="Notifications" onClick={() => navigate('/settings')}><Bell size={18} /><i /></button>{user ? <button type="button" className="avatar avatar-button" title="Sign out" onClick={() => { logout(); navigate('/login') }}>{initials}</button> : <button type="button" className="avatar avatar-button" title="Sign in" onClick={() => navigate('/login')}>IN</button>}</div>
        </header>
        <main><Outlet /></main>
      </div>
    </div>
  )
}
