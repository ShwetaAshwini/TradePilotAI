import { useState } from 'react'
import { Activity, ShieldCheck } from 'lucide-react'
import { calculateTechnicalAnalysis, type TechnicalAnalysisResult } from '../services/api'

export default function TechnicalAnalysisPage() {
  const [symbol, setSymbol] = useState('RELIANCE')
  const [exchange, setExchange] = useState('NSE')
  const [timeframe, setTimeframe] = useState('1D')
  const [result, setResult] = useState<TechnicalAnalysisResult | null>(null)
  const [error, setError] = useState('')

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    const closes = [100,102,101,104,106,105,108,110,109,112,114,113,116,118,117,119,121,120,123,125,124,127,129,128]
    const candles = closes.map((close, index) => ({
      close,
      high: close + 1,
      low: close - 1,
      volume: 100000 + (index * 2500),
    }))
    try {
      setResult(await calculateTechnicalAnalysis(symbol, { symbol, exchange, timeframe, candles }))
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Technical analysis failed')
    }
  }

  return (
    <div className="dashboard">
      <div className="page-heading"><div><p className="eyebrow">Indicator workspace</p><h1>Technical Analysis</h1></div></div>
      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title"><span><Activity size={18} /></span><div><p>Calculated analysis</p><h2>Run indicator study</h2></div></div>
          <div className="form-grid">
            <label>Symbol<input value={symbol} onChange={event => setSymbol(event.target.value.toUpperCase())} required /></label>
            <label>Exchange<select value={exchange} onChange={event => setExchange(event.target.value)}><option>NSE</option><option>NASDAQ</option><option>BSE</option></select></label>
            <label>Timeframe<select value={timeframe} onChange={event => setTimeframe(event.target.value)}><option>1D</option><option>1W</option><option>1M</option></select></label>
          </div>
          {error && <p className="form-error">{error}</p>}
          <button className="primary-button" type="submit">Calculate indicators</button>
        </form>
        <article className="panel result-card">
          <div className="tool-title"><span><ShieldCheck size={18} /></span><div><p>Indicator output</p><h2>Market structure</h2></div></div>
          {result ? (
            <div className="result-list">
              {result.indicators.map(indicator => (
                <div key={indicator.name}><span>{indicator.name}<small>{indicator.interpretation}</small></span><strong>{indicator.value === null ? 'N/A' : indicator.value.toFixed(2)}</strong></div>
              ))}
            </div>
          ) : <div className="empty-result">Select a symbol and calculate the supported indicators.</div>}
          {result && <small>{result.dataSource} · {result.dataMode}</small>}
        </article>
      </div>
    </div>
  )
}
