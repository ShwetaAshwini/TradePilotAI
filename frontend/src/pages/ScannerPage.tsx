import { useState } from 'react'
import { ArrowDownRight, ArrowUpRight, RefreshCw, ScanLine } from 'lucide-react'
import { getInstrumentQuote, type InstrumentQuote } from '../services/api'
import InstrumentSelector from '../components/InstrumentSelector'

export default function ScannerPage() {
  const [exchange, setExchange] = useState('NSE')
  const [symbol, setSymbol] = useState('RELIANCE')
  const [trend, setTrend] = useState('ALL')
  const [minimum, setMinimum] = useState('0')
  const [quote, setQuote] = useState<InstrumentQuote | null>(null)
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function runScan() {
    setError('')
    const minimumChangePercent = minimum.trim() === '' ? Number.NaN : Number(minimum)
    if (!Number.isFinite(minimumChangePercent) || minimumChangePercent < 0) {
      setError('Enter a non-negative minimum percentage change.')
      return
    }
    if (!symbol) {
      setError('Choose a stock symbol.')
      return
    }

    setIsLoading(true)
    setQuote(null)
    try {
      setQuote(await getInstrumentQuote(symbol, exchange))
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Market quote is unavailable.')
    } finally {
      setIsLoading(false)
    }
  }

  function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void runScan()
  }

  const matchesFilters = quote !== null &&
    Math.abs(quote.changePercent) >= Number(minimum) &&
    (trend === 'ALL' || (trend === 'BULLISH' ? quote.changePercent > 0 : quote.changePercent < 0))
  const currency = exchange === 'NASDAQ' || exchange === 'NYSE' ? 'USD' : 'INR'
  const price = quote && new Intl.NumberFormat(currency === 'INR' ? 'en-IN' : 'en-US', {
    style: 'currency',
    currency,
    maximumFractionDigits: 2,
  }).format(quote.price)

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">On-demand provider quote and threshold check</p>
          <h1>Market Scanner</h1>
        </div>
      </div>

      <div className="notice" role="note">
        <span>Checks one selected stock per request; this is not a full-market scan or a trading recommendation. Quote freshness depends on exchange coverage and your Alpha Vantage plan.</span>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><ScanLine size={18} /></span>
            <div><p>Quote check</p><h2>Filter a selected stock</h2></div>
          </div>
          <div className="form-grid">
            <label>
              Exchange and currency
              <select value={exchange} onChange={event => {
                setExchange(event.target.value)
                setSymbol('')
                setQuote(null)
              }} disabled={isLoading}>
                <option value="NSE">NSE · INR</option><option value="BSE">BSE · INR</option>
                <option value="NASDAQ">NASDAQ · USD</option><option value="NYSE">NYSE · USD</option>
              </select>
            </label>
            <label>
              Stock symbol
              <InstrumentSelector
                exchangeCode={exchange}
                value={symbol}
                onChange={nextSymbol => {
                  setSymbol(nextSymbol)
                  setQuote(null)
                }}
                disabled={isLoading}
              />
            </label>
            <label>
              Direction
              <select value={trend} onChange={event => setTrend(event.target.value)} disabled={isLoading}>
                <option value="ALL">Any movement</option>
                <option value="BULLISH">Positive</option>
                <option value="BEARISH">Negative</option>
              </select>
            </label>
            <label>
              Minimum absolute change %
              <input
                type="number"
                min="0"
                step="0.1"
                value={minimum}
                onChange={event => setMinimum(event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
          </div>
          {error && (
            <div className="notice warning" role="alert">
              <span>{error}</span>
              <button className="inline-action" type="button" disabled={isLoading} onClick={() => { void runScan() }}>
                <RefreshCw size={14} /> Retry
              </button>
            </div>
          )}
          <button className="primary-button" type="submit" disabled={isLoading || !symbol}>
            {isLoading ? 'Fetching provider quote…' : 'Fetch quote and check'}
          </button>
        </form>

        <article className="panel result-card" aria-live="polite">
          <div className="tool-title">
            <span><ScanLine size={18} /></span>
            <div><p>Latest response</p><h2>{isLoading ? 'Fetching…' : quote ? (matchesFilters ? 'Matches filters' : 'Does not match filters') : 'No quote yet'}</h2></div>
          </div>
          {isLoading && <div className="empty-result" role="status">Requesting the selected stock quote…</div>}
          {!isLoading && !quote && !error && <div className="empty-result" role="status">Select a symbol and fetch its provider quote.</div>}
          {quote && (
            <div className="live-quote-result">
              <p>{quote.symbol} · {quote.exchangeCode}</p>
              <strong>{price}</strong>
              <span className={quote.changePercent >= 0 ? 'positive' : 'negative'}>
                {quote.changePercent >= 0 ? <ArrowUpRight size={15} /> : <ArrowDownRight size={15} />}
                {quote.changePercent > 0 ? '+' : ''}{quote.changePercent.toFixed(2)}%
              </span>
              <small>{quote.dataSource} · {quote.dataMode}</small>
              <small>Latest trading day: {quote.latestTradingDay} · Retrieved {new Date(quote.retrievedAtUtc).toLocaleTimeString()}</small>
            </div>
          )}
        </article>
      </div>
    </div>
  )
}
