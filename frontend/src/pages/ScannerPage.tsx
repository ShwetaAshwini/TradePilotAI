import { useState } from 'react'
import { ArrowDownRight, ArrowUpRight, RefreshCw, ScanLine } from 'lucide-react'
import { scanMarket, type ScannerResult } from '../services/api'

type ScanCriteria = {
  market: string
  trend: string
  minimumChangePercent: number
}

export default function ScannerPage() {
  const [market, setMarket] = useState('IN')
  const [trend, setTrend] = useState('ALL')
  const [minimum, setMinimum] = useState('0')
  const [results, setResults] = useState<ScannerResult[]>([])
  const [lastCriteria, setLastCriteria] = useState<ScanCriteria | null>(null)
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function runScan() {
    setError('')
    const minimumChangePercent = minimum.trim() === '' ? Number.NaN : Number(minimum)

    if (!Number.isFinite(minimumChangePercent) || minimumChangePercent < 0) {
      setError('Enter a non-negative minimum percentage change.')
      return
    }

    const criteria = { market, trend, minimumChangePercent }
    setIsLoading(true)
    try {
      setResults(await scanMarket(criteria))
      setLastCriteria(criteria)
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Scanner is unavailable.')
    } finally {
      setIsLoading(false)
    }
  }

  function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void runScan()
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Simulated momentum and trend screener</p>
          <h1>Market Scanner</h1>
        </div>
      </div>

      <div className="notice warning" role="note">
        <span><strong>SIMULATED DATA</strong> — scanner candidates are examples, not live signals or investment recommendations.</span>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><ScanLine size={18} /></span>
            <div><p>Screen setup</p><h2>Find market opportunities</h2></div>
          </div>
          <div className="form-grid">
            <label>
              Market
              <select value={market} onChange={event => setMarket(event.target.value)}>
                <option value="IN">India</option>
                <option value="US">United States</option>
              </select>
            </label>
            <label>
              Trend
              <select value={trend} onChange={event => setTrend(event.target.value)}>
                <option value="ALL">All trends</option>
                <option value="BULLISH">Bullish</option>
                <option value="BEARISH">Bearish</option>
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
              />
            </label>
          </div>
          {error && (
            <div className="notice warning" role="alert">
              <span>
                {error}
                {lastCriteria && (results.length > 0
                  ? ' The last successful results are still shown.'
                  : ' The last successful scan had no matches.')}
              </span>
              <button
                className="inline-action"
                type="button"
                disabled={isLoading}
                onClick={() => { void runScan() }}
              >
                <RefreshCw size={14} /> Retry
              </button>
            </div>
          )}
          <button className="primary-button" type="submit" disabled={isLoading}>
            {isLoading ? 'Scanning…' : 'Run scan'}
          </button>
        </form>

        <article className="panel result-card" aria-live="polite">
          <div className="tool-title">
            <span><ScanLine size={18} /></span>
            <div>
              <p>Scan output</p>
              <h2>{isLoading ? 'Scanning…' : `${results.length} matches`}</h2>
            </div>
          </div>
          {lastCriteria && (
            <p className="scan-criteria">
              Last successful scan: {lastCriteria.market === 'IN' ? 'India' : 'United States'},
              {' '}{lastCriteria.trend.toLowerCase()} trend, minimum {lastCriteria.minimumChangePercent}% change.
            </p>
          )}
          {isLoading && <div className="empty-result" role="status">Scanning the selected market…</div>}
          {!isLoading && error && results.length === 0 && !lastCriteria && (
            <div className="empty-result">The scan could not be completed. Check your connection and retry.</div>
          )}
          {!isLoading && error && lastCriteria && results.length === 0 && (
            <div className="empty-result" role="status">The last successful scan had no matches. The latest scan failed.</div>
          )}
          {!isLoading && !error && !lastCriteria && (
            <div className="empty-result" role="status">Run a scan to review simulated candidates.</div>
          )}
          {!isLoading && !error && lastCriteria && results.length === 0 && (
            <div className="empty-result" role="status">No matches for these filters. Try adjusting the criteria.</div>
          )}
          <div className="stock-list">
            {results.map(item => {
              const positive = item.changePercent >= 0
              const numberFormat = new Intl.NumberFormat(undefined, { maximumFractionDigits: 2 })

              return (
                <div className="stock-row" key={`${item.exchangeCode}-${item.symbol}`}>
                  <div className="stock-logo">{item.symbol.slice(0, 2)}</div>
                  <div>
                    <strong>{item.name}</strong>
                    <small>{item.symbol} · {item.exchangeCode} · {item.signal}</small>
                  </div>
                  <div>
                    <strong>{numberFormat.format(item.lastPrice)}</strong>
                    <span className={positive ? 'positive' : 'negative'}>
                      {positive ? <ArrowUpRight size={14} /> : <ArrowDownRight size={14} />}
                      {positive ? '+' : ''}{item.changePercent}%
                    </span>
                  </div>
                </div>
              )
            })}
          </div>
          <small>Simulated educational screening only · Not investment advice</small>
        </article>
      </div>
    </div>
  )
}
