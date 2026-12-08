import { Link, Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from './layouts/AppLayout'
import DashboardPage from './pages/DashboardPage'
import MarketOverviewPage from './pages/MarketOverviewPage'
import StockExplorerPage from './pages/StockExplorerPage'
import RiskCalculatorPage from './pages/RiskCalculatorPage'
import TechnicalAnalysisPage from './pages/TechnicalAnalysisPage'
import LoginPage from './pages/LoginPage'
import TradingJournalPage from './pages/TradingJournalPage'
import PortfolioPage from './pages/PortfolioPage'
import WatchlistPage from './pages/WatchlistPage'
import ScannerPage from './pages/ScannerPage'
import AiAssistantPage from './pages/AiAssistantPage'
import StrategyLabPage from './pages/StrategyLabPage'
import NewsPage from './pages/NewsPage'
import LearningPage from './pages/LearningPage'
import SubscriptionPage from './pages/SubscriptionPage'
import SettingsPage from './pages/SettingsPage'

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const token = localStorage.getItem('tradepilot_access_token')
  return token ? children : <Navigate to="/login" replace />
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<AppLayout />}>
        <Route path="/" element={<Navigate to="/dashboard" replace />} />
        <Route path="/dashboard" element={<DashboardPage />} />
        <Route path="/market-overview" element={<MarketOverviewPage />} />
        <Route path="/stock-explorer" element={<StockExplorerPage />} />
        <Route path="/risk-calculator" element={<RiskCalculatorPage />} />
        <Route path="/risk" element={<Navigate to="/risk-calculator" replace />} />
        <Route path="/technical" element={<TechnicalAnalysisPage />} />
        <Route path="/scanner" element={<ScannerPage />} />
        <Route path="/ai" element={<AiAssistantPage />} />
        <Route path="/watchlists" element={<ProtectedRoute><WatchlistPage /></ProtectedRoute>} />
        <Route path="/journal" element={<ProtectedRoute><TradingJournalPage /></ProtectedRoute>} />
        <Route path="/portfolio" element={<ProtectedRoute><PortfolioPage /></ProtectedRoute>} />
        <Route path="/strategy" element={<StrategyLabPage />} />
        <Route path="/news" element={<NewsPage />} />
        <Route path="/learn" element={<LearningPage />} />
        <Route path="/subscription" element={<SubscriptionPage />} />
        <Route path="/settings" element={<SettingsPage />} />
      </Route>
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  )
}

function NotFoundPage() {
  return (
    <main className="auth-page">
      <section className="panel auth-card">
        <p className="eyebrow">404 - Page not found</p>
        <h1>This page does not exist.</h1>
        <Link className="primary-link" to="/dashboard">Return to dashboard</Link>
      </section>
    </main>
  )
}
