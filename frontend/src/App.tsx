import { Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from './layouts/AppLayout'
import DashboardPage from './pages/DashboardPage'
import MarketOverviewPage from './pages/MarketOverviewPage'
import StockExplorerPage from './pages/StockExplorerPage'
import RiskCalculatorPage from './pages/RiskCalculatorPage'
import TechnicalAnalysisPage from './pages/TechnicalAnalysisPage'
import ComingSoonPage from './pages/ComingSoonPage'
import LoginPage from './pages/LoginPage'
import TradingJournalPage from './pages/TradingJournalPage'
import PortfolioPage from './pages/PortfolioPage'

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
        <Route path="/scanner" element={<ComingSoonPage title="Market Scanner" />} />
        <Route path="/ai" element={<ComingSoonPage title="AI Assistant" />} />
        <Route path="/journal" element={<ProtectedRoute><TradingJournalPage /></ProtectedRoute>} />
        <Route path="/portfolio" element={<ProtectedRoute><PortfolioPage /></ProtectedRoute>} />
        <Route path="/strategy" element={<ComingSoonPage title="Strategy Lab" />} />
        <Route path="/news" element={<ComingSoonPage title="Market News" />} />
        <Route path="/learn" element={<ComingSoonPage title="Learning Center" />} />
        <Route path="/subscription" element={<ComingSoonPage title="Subscription" />} />
        <Route path="/settings" element={<ComingSoonPage title="Settings" />} />
      </Route>
      <Route path="*" element={<Navigate to="/dashboard" replace />} />
    </Routes>
  )
}
