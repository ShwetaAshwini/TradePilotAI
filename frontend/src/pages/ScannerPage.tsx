import { useState } from 'react'
import { ScanLine, ArrowUpRight, ArrowDownRight } from 'lucide-react'
import { scanMarket, type ScannerResult } from '../services/api'

export default function ScannerPage() {
  const [market,setMarket]=useState('IN')
  const [trend,setTrend]=useState('ALL')
  const [minimum,setMinimum]=useState(0)
  const [results,setResults]=useState<ScannerResult[]>([])
  const [error,setError]=useState('')

  async function submit(e:React.FormEvent) {
    e.preventDefault()
    setError('')
    try { setResults(await scanMarket({ market, trend, minimumChangePercent: minimum })) }
    catch(ex){ setError(ex instanceof Error?ex.message:'Scanner unavailable') }
  }

  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Mock momentum and trend screener</p><h1>Market Scanner</h1></div></div>
    <div className="tool-grid"><form className="panel tool-form" onSubmit={submit}><div className="tool-title"><span><ScanLine size={18}/></span><div><p>Screen setup</p><h2>Find market opportunities</h2></div></div><div className="form-grid"><label>Market<select value={market} onChange={e=>setMarket(e.target.value)}><option>IN</option><option>US</option></select></label><label>Trend<select value={trend} onChange={e=>setTrend(e.target.value)}><option>ALL</option><option>BULLISH</option><option>BEARISH</option></select></label><label>Minimum absolute change %<input type="number" min="0" step="0.1" value={minimum} onChange={e=>setMinimum(Number(e.target.value))}/></label></div>{error&&<p className="form-error">{error}</p>}<button className="primary-button">Run scan</button></form>
    <article className="panel result-card"><div className="tool-title"><span><ScanLine size={18}/></span><div><p>Scan output</p><h2>{results.length} matches</h2></div></div><div className="stock-list">{results.map(item=><div className="stock-row" key={`${item.exchangeCode}-${item.symbol}`}><div className="stock-logo">{item.symbol.slice(0,2)}</div><div><strong>{item.name}</strong><small>{item.symbol} · {item.exchangeCode}</small></div><div><strong>{item.lastPrice.toLocaleString()}</strong><span className={item.changePercent>=0?'positive':'negative'}>{item.changePercent>=0?<ArrowUpRight size={14}/>:<ArrowDownRight size={14}/>} {item.changePercent}%</span></div></div>)}</div>{results.length===0&&<div className="empty-result">Run a scan to review simulated candidates.</div>}<small>SIMULATED DATA · Educational screening only</small></article></div>
  </div>
}
