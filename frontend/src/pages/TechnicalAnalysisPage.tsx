import { useState } from 'react'
import { Activity, RefreshCw, ShieldCheck } from 'lucide-react'
import {
  calculateTechnicalAnalysis,
  getInstrumentHistory,
  type TechnicalAnalysisResult,
  type InstrumentHistory,
} from '../services/api'

type AnalysisOutput = {
  result: TechnicalAnalysisResult
  history: InstrumentHistory
}

export default function TechnicalAnalysisPage() {
  const [symbol, setSymbol] = useState('RELIANCE')
  const [exchange, setExchange] = useState('NSE')
  const [timeframe, setTimeframe] = useState('1D')
  const [analysis, setAnalysis] = useState<AnalysisOutput | null>(null)
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function runAnalysis() {
    setError('')
    const normalizedSymbol = symbol.trim().toUpperCase()
    if (!normalizedSymbol) {
      setError('Enter an instrument symbol.')
      return
    }

    setIsLoading(true)
    setAnalysis(null)
    try {
      const history = await getInstrumentHistory(normalizedSymbol, exchange, timeframe)
      if (history.candles.length === 0) throw new Error('No price history is available for this instrument.')

      const result = await calculateTechnicalAnalysis(normalizedSymbol, {
        symbol: normalizedSymbol,
        exchange,
        timeframe,
        candles: history.candles.map(({ close, high, low, volume }) => ({ close, high, low, volume })),
      })
      setAnalysis({ result, history })
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Technical analysis is unavailable.')
    } finally {
      setIsLoading(false)
    }
  }

  function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void runAnalysis()
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Calculated indicator workspace</p>
          <h1>Technical Analysis</h1>
        </div>
      </div>

      <div className="notice warning" role="note">
        <span><strong>SIMULATED DATA</strong> — indicators use sample price history and are not live trading signals.</span>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><Activity size={18} /></span>
            <div><p>Calculated analysis</p><h2>Run indicator study</h2></div>
          </div>
          <div className="form-grid">
            <label>
              Symbol
              <input
                value={symbol}
                onChange={event => setSymbol(event.target.value.toUpperCase())}
                maxLength={30}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Exchange
              <select value={exchange} onChange={event => setExchange(event.target.value)} disabled={isLoading}>
                <option value="NSE">NSE</option>
                <option value="NASDAQ">NASDAQ</option>
                <option value="BSE">BSE</option>
              </select>
            </label>
            <label>
              Timeframe
              <select value={timeframe} onChange={event => setTimeframe(event.target.value)} disabled={isLoading}>
                <option value="1D">1 day</option>
                <option value="1W">1 week</option>
                <option value="1M">1 month</option>
              </select>
            </label>
          </div>
          {error && (
            <div className="notice warning" role="alert">
              <span>{error}</span>
              <button
                className="inline-action"
                type="button"
                disabled={isLoading}
                onClick={() => { void runAnalysis() }}
              >
                <RefreshCw size={14} /> Retry
              </button>
            </div>
          )}
          <button className="primary-button" type="submit" disabled={isLoading}>
            {isLoading ? 'Calculating…' : 'Calculate indicators'}
          </button>
        </form>

        <article className="panel result-card" aria-live="polite">
          <div className="tool-title">
            <span><ShieldCheck size={18} /></span>
            <div><p>Indicator output</p><h2>Market structure</h2></div>
          </div>
          {isLoading && <div className="empty-result" role="status">Loading price history and calculating indicators…</div>}
          {!isLoading && !analysis && !error && (
            <div className="empty-result" role="status">Select a symbol and calculate the supported indicators.</div>
          )}
          {analysis && (
            <>
              <p className="calculation-criteria">
                {analysis.result.symbol} · {analysis.result.exchange} · {analysis.result.timeframe}
              </p>
              <div className="result-list">
                {analysis.result.indicators.map(indicator => {
                  const formattedValue = indicator.value === null
                    ? 'N/A'
                    : new Intl.NumberFormat(undefined, { maximumFractionDigits: 2 }).format(indicator.value)

                  return (
                    <div key={indicator.name}>
                      <span>{indicator.name}<small>{indicator.interpretation}</small></span>
                      <strong>{formattedValue}</strong>
                    </div>
                  )
                })}
              </div>
              <small>
                {analysis.history.dataSource} · {analysis.history.dataMode}. Values are educational calculations, not recommendations.
              </small>
            </>
          )}
        </article>
      </div>
    </div>
  )
}
