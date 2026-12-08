const configuredApiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()
const API_BASE_URL = (configuredApiBaseUrl || (import.meta.env.DEV
  ? 'http://localhost:5167/api/v1'
  : 'https://tradepilotai-production-8be535bf.up.railway.app/api/v1')).replace(/\/+$/, '')

async function getErrorMessage(response: Response, fallback: string) {
  const body = await response.text()
  try {
    const payload = JSON.parse(body) as {
      error?: string
      message?: string
      title?: string
      errors?: Record<string, string[]>
    }
    const validationErrors = payload.errors ? Object.values(payload.errors).flat().join(' ') : ''
    return payload.error ?? payload.message ?? (validationErrors || payload.title || fallback)
  } catch {
    return body.trim() && !body.trimStart().startsWith('<') ? body : fallback
  }
}

function authHeaders() {
  const token = localStorage.getItem('tradepilot_access_token')
  return token ? { Authorization: `Bearer ${token}` } : {}
}

async function apiFetch(path:string, init:RequestInit={}) {
  const headers = new Headers(init.headers)
  const authorization = authHeaders().Authorization
  if (authorization) headers.set('Authorization', authorization)
  return fetch(`${API_BASE_URL}${path}`, { ...init, headers })
}

export type AuthResponse = {
  accessToken:string
  accessTokenExpiresAtUtc:string
  refreshToken:string
  refreshTokenExpiresAtUtc:string
  user:{ id:string; email:string; displayName:string|null; roles:string[] }
}

export async function login(email:string, password:string) {
  const response = await apiFetch('/auth/login', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({ email, password }) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Login failed. Please try again.'))
  const result = await response.json() as AuthResponse
  localStorage.setItem('tradepilot_access_token', result.accessToken)
  localStorage.setItem('tradepilot_refresh_token', result.refreshToken)
  localStorage.setItem('tradepilot_user', JSON.stringify(result.user))
  return result
}

export async function register(email:string, password:string, displayName:string) {
  const response = await apiFetch('/auth/register', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({ email, password, displayName }) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Registration failed. Please try again.'))
  const result = await response.json() as AuthResponse
  localStorage.setItem('tradepilot_access_token', result.accessToken)
  localStorage.setItem('tradepilot_refresh_token', result.refreshToken)
  localStorage.setItem('tradepilot_user', JSON.stringify(result.user))
  return result
}

export function logout() {
  localStorage.removeItem('tradepilot_access_token')
  localStorage.removeItem('tradepilot_refresh_token')
  localStorage.removeItem('tradepilot_user')
}

export function getStoredUser() {
  const value = localStorage.getItem('tradepilot_user')
  if (!value) return null
  try { return JSON.parse(value) as AuthResponse['user'] } catch { return null }
}

export async function getApiStatus() {
  const response = await fetch(`${API_BASE_URL}/system/status`)
  if (!response.ok) throw new Error('Backend is unavailable')
  return response.json() as Promise<{
    application: string
    status: string
    marketData: { providerName: string; dataMode: string; isAvailable: boolean }
    timestampUtc: string
  }>
}

export type MarketIndex = { name:string; exchange:string; currency:string; value:number; percentageChange:number; marketStatus:string; dataSource:string; dataMode:string; dataTimestampUtc:string }
export type PriceCandle = { timestampUtc:string; open:number; high:number; low:number; close:number; volume:number }
export type InstrumentHistory = { symbol:string; exchangeCode:string; timeframe:string; dataSource:string; dataMode:string; candles:PriceCandle[] }
export type InstrumentQuote = { symbol:string; exchangeCode:string; currency:string; price:number; open:number; high:number; low:number; previousClose:number; change:number; changePercent:number; volume:number; latestTradingDay:string; retrievedAtUtc:string; dataSource:string; dataMode:string }
export type Instrument = { id:string; symbol:string; name:string; exchangeCode:string; instrumentType:string; sector:string|null }
export type RiskResult = { maximumMonetaryRisk:number; riskPerShare:number; positionQuantity:number; positionValue:number; potentialGrossProfit:number; potentialGrossLoss:number; riskRewardRatio:number; estimatedTransactionCosts:number; estimatedNetProfit:number; estimatedNetLoss:number; accountCurrency:string; direction:string }
export type IndicatorResult = { name:string; value:number|null; secondaryValue:number|null; timeframe:string; interpretation:string; calculationTimestampUtc:string; sourceTimestampUtc:string|null }
export type TechnicalAnalysisResult = { symbol:string; exchange:string; timeframe:string; dataSource:string; dataMode:string; calculationTimestampUtc:string; indicators:IndicatorResult[] }
export type JournalEntry = { id:string; symbol:string; exchangeCode:string; direction:string; entryPrice:number; exitPrice:number|null; quantity:number; stopLoss:number|null; targetPrice:number|null; realizedPnl:number|null; fees:number|null; status:string; setup:string|null; notes:string|null; tradeDateUtc:string; createdAtUtc:string; updatedAtUtc:string|null }
export type CreateJournalEntryRequest = { symbol:string; exchangeCode:string; direction:'LONG'|'SHORT'; entryPrice:number; exitPrice:number|null; quantity:number; stopLoss:number|null; targetPrice:number|null; fees:number|null; status:'OPEN'|'CLOSED'|'CANCELLED'; notes:string|null }
export type PortfolioTransaction = { id:string; symbol:string; exchangeCode:string; transactionType:string; quantity:number; price:number; fees:number; transactionDateUtc:string; notes:string|null; createdAtUtc:string }
export type PortfolioHolding = { symbol:string; exchangeCode:string; quantity:number; averageCost:number; investedValue:number; realizedPnl:number; fees:number }
export type Watchlist = { id:string; name:string; createdAtUtc:string; items:WatchlistItem[] }
export type WatchlistItem = { id:string; instrumentId:string; symbol:string; name:string; exchangeCode:string; addedAtUtc:string }
export type ScannerResult = { symbol:string; name:string; exchangeCode:string; lastPrice:number; changePercent:number; volume:number; sector:string; signal:string; dataMode:string }
export type AiBrief = { reply:string; riskDisclosure:string; dataMode:string; timestampUtc:string }
export type MarketNews = { id:string; headline:string; summary:string; source:string; category:string; publishedAtUtc:string; dataMode:string }

export async function getMarketOverview(market='IN') {
  const response = await fetch(`${API_BASE_URL}/market/overview?market=${encodeURIComponent(market)}`)
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Market overview is unavailable'))
  return response.json() as Promise<MarketIndex[]>
}

export async function getInstrumentHistory(symbol:string, exchange='NSE', timeframe='1W') {
  const params = new URLSearchParams({ exchange, timeframe })
  const response = await fetch(`${API_BASE_URL}/instruments/${encodeURIComponent(symbol)}/history?${params}`)
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Market history is unavailable'))
  return response.json() as Promise<InstrumentHistory>
}

export async function getInstrumentQuote(symbol:string, exchange='NSE') {
  const params = new URLSearchParams({ exchange })
  const response = await fetch(`${API_BASE_URL}/instruments/${encodeURIComponent(symbol)}/quote?${params}`)
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Instrument quote is unavailable'))
  return response.json() as Promise<InstrumentQuote>
}

export async function searchInstruments(query='', exchange='') {
  const params = new URLSearchParams()
  if (query) params.set('query', query)
  if (exchange) params.set('exchange', exchange)
  const response = await fetch(`${API_BASE_URL}/instruments/search?${params}`)
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Instrument search is unavailable'))
  return response.json() as Promise<Instrument[]>
}

export async function calculateRisk(payload:unknown) {
  const response=await fetch(`${API_BASE_URL}/risk/calculate`,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(payload)})
  if(!response.ok) throw new Error(await getErrorMessage(response, 'Risk calculation failed'))
  return response.json() as Promise<RiskResult>
}

export async function calculateTechnicalAnalysis(symbol:string, payload:unknown) {
  const response=await fetch(`${API_BASE_URL}/instruments/${encodeURIComponent(symbol)}/indicators`,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(payload)})
  if(!response.ok) throw new Error(await getErrorMessage(response, 'Technical analysis failed'))
  return response.json() as Promise<TechnicalAnalysisResult>
}

export async function getJournalEntries() {
  const response = await apiFetch('/journal')
  if (!response.ok) throw new Error(response.status === 401
    ? 'Sign in to use the trading journal'
    : await getErrorMessage(response, 'Trading journal is unavailable'))
  return response.json() as Promise<JournalEntry[]>
}

export async function createJournalEntry(payload:CreateJournalEntryRequest) {
  const response = await apiFetch('/journal', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(payload) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not save trade'))
  return response.json() as Promise<JournalEntry>
}

export async function deleteJournalEntry(id:string) {
  const response = await apiFetch(`/journal/${id}`, { method:'DELETE' })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not delete trade'))
}

export async function getPortfolioHoldings() {
  const response = await apiFetch('/portfolio/holdings')
  if (!response.ok) throw new Error(response.status === 401 ? 'Sign in to view your portfolio' : 'Portfolio is unavailable')
  return response.json() as Promise<PortfolioHolding[]>
}

export async function getPortfolioTransactions() {
  const response = await apiFetch('/portfolio/transactions')
  if (!response.ok) throw new Error(response.status === 401 ? 'Sign in to view transactions' : 'Portfolio transactions are unavailable')
  return response.json() as Promise<PortfolioTransaction[]>
}

export async function createPortfolioTransaction(payload:unknown) {
  const response = await apiFetch('/portfolio/transactions', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(payload) })
  if (!response.ok) throw new Error((await response.json()).error ?? 'Could not save transaction')
  return response.json() as Promise<PortfolioTransaction>
}

export async function deletePortfolioTransaction(id:string) {
  const response = await apiFetch(`/portfolio/transactions/${id}`, { method:'DELETE' })
  if (!response.ok) throw new Error('Could not delete transaction')
}

export async function getWatchlists() {
  const response = await apiFetch('/watchlists')
  if (!response.ok) throw new Error(response.status === 401 ? 'Sign in to manage watchlists' : 'Watchlists unavailable')
  return response.json() as Promise<Watchlist[]>
}

export async function createWatchlist(name:string) {
  const response = await apiFetch('/watchlists', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({ name }) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not create watchlist'))
  return response.json() as Promise<Watchlist>
}

export async function deleteWatchlist(id:string) {
  const response = await apiFetch(`/watchlists/${id}`, { method:'DELETE' })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not delete watchlist'))
}

export async function addWatchlistItem(watchlistId:string, instrumentId:string) {
  const response = await apiFetch(`/watchlists/${watchlistId}/items`, {
    method:'POST',
    headers:{'Content-Type':'application/json'},
    body:JSON.stringify({ instrumentId }),
  })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not add instrument to watchlist'))
  return response.json() as Promise<WatchlistItem>
}

export async function deleteWatchlistItem(watchlistId:string, itemId:string) {
  const response = await apiFetch(`/watchlists/${watchlistId}/items/${itemId}`, { method:'DELETE' })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Could not remove instrument from watchlist'))
}

export async function scanMarket(payload:unknown) {
  const response = await apiFetch('/scanner', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(payload) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'Scanner unavailable'))
  return response.json() as Promise<ScannerResult[]>
}

export async function getAiBrief(message:string, symbol='', exchange='') {
  const response = await apiFetch('/ai/brief', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({ message, symbol, exchange }) })
  if (!response.ok) throw new Error(await getErrorMessage(response, 'AI brief unavailable'))
  return response.json() as Promise<AiBrief>
}

export async function getMarketNews(market='IN') {
  const response = await apiFetch(`/news?market=${encodeURIComponent(market)}`)
  if (!response.ok) throw new Error(await getErrorMessage(response, 'News unavailable'))
  return response.json() as Promise<MarketNews[]>
}
