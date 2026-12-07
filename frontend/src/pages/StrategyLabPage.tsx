import { useState } from 'react'
import { FlaskConical } from 'lucide-react'

export default function StrategyLabPage() {
  const [entry,setEntry]=useState(100)
  const [stop,setStop]=useState(98)
  const [target,setTarget]=useState(104)
  const [quantity,setQuantity]=useState(100)
  const reward=(target-entry)*quantity
  const risk=(entry-stop)*quantity
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Educational backtest workspace</p><h1>Strategy Lab</h1></div></div><div className="tool-grid"><article className="panel tool-form"><div className="tool-title"><span><FlaskConical size={18}/></span><div><p>Simple trade model</p><h2>Risk/reward scenario</h2></div></div><div className="form-grid"><label>Entry<input type="number" value={entry} onChange={e=>setEntry(Number(e.target.value))}/></label><label>Stop-loss<input type="number" value={stop} onChange={e=>setStop(Number(e.target.value))}/></label><label>Target<input type="number" value={target} onChange={e=>setTarget(Number(e.target.value))}/></label><label>Quantity<input type="number" value={quantity} onChange={e=>setQuantity(Number(e.target.value))}/></label></div></article><article className="panel result-card"><div className="tool-title"><span><FlaskConical size={18}/></span><div><p>Calculated scenario</p><h2>Position outcome</h2></div></div><div className="result-list"><div><span>Risk</span><strong className="negative">{risk.toLocaleString()}</strong></div><div><span>Reward</span><strong className="positive">{reward.toLocaleString()}</strong></div><div><span>Risk/reward</span><strong>{risk>0?(reward/risk).toFixed(2):'—'} : 1</strong></div></div><small>Local simulation · No historical execution guarantees</small></article></div></div>
}
