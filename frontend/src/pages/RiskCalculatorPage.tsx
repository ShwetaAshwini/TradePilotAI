import { useState } from 'react'
import { Calculator, ShieldCheck } from 'lucide-react'
import { calculateRisk, type RiskResult } from '../services/api'

export default function RiskCalculatorPage() {
  const [direction,setDirection]=useState('LONG')
  const [currency,setCurrency]=useState('INR')
  const [balance,setBalance]=useState(100000)
  const [risk,setRisk]=useState(1)
  const [entry,setEntry]=useState(100)
  const [stop,setStop]=useState(98)
  const [target,setTarget]=useState(104)
  const [cost,setCost]=useState(0.1)
  const [result,setResult]=useState<RiskResult|null>(null)
  const [error,setError]=useState('')

  async function submit(e:React.FormEvent) { e.preventDefault(); setError(''); try { setResult(await calculateRisk({accountBalance:balance,accountCurrency:currency,riskPercentage:risk,entryPrice:entry,stopLossPrice:stop,targetPrice:target,direction,transactionCostPerShare:cost})) } catch (ex) { setError(ex instanceof Error?ex.message:'Calculation failed') } }

  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Position sizing</p><h1>Risk Calculator</h1></div></div><div className="tool-grid"><form className="panel tool-form" onSubmit={submit}><div className="tool-title"><span><Calculator size={18}/></span><div><p>Trade setup</p><h2>Calculate position size</h2></div></div>
    <div className="form-grid"><label>Account currency<select value={currency} onChange={e=>setCurrency(e.target.value)}><option>INR</option><option>USD</option></select></label><label>Direction<select value={direction} onChange={e=>setDirection(e.target.value)}><option>LONG</option><option>SHORT</option></select></label><label>Account balance<input type="number" value={balance} onChange={e=>setBalance(Number(e.target.value))}/></label><label>Risk percentage<input type="number" step="0.1" value={risk} onChange={e=>setRisk(Number(e.target.value))}/></label><label>Entry price<input type="number" step="0.01" value={entry} onChange={e=>setEntry(Number(e.target.value))}/></label><label>Stop-loss price<input type="number" step="0.01" value={stop} onChange={e=>setStop(Number(e.target.value))}/></label><label>Target price<input type="number" step="0.01" value={target} onChange={e=>setTarget(Number(e.target.value))}/></label><label>Cost per share<input type="number" step="0.01" value={cost} onChange={e=>setCost(Number(e.target.value))}/></label></div>
    {error&&<p className="form-error">{error}</p>}<button className="primary-button" type="submit">Calculate risk</button></form><article className="panel result-card"><div className="tool-title"><span><ShieldCheck size={18}/></span><div><p>Calculated output</p><h2>Trade risk summary</h2></div></div>{result?<div className="result-list"><div><span>Maximum risk</span><strong>{result.accountCurrency} {result.maximumMonetaryRisk.toLocaleString()}</strong></div><div><span>Position quantity</span><strong>{result.positionQuantity.toLocaleString()}</strong></div><div><span>Position value</span><strong>{result.accountCurrency} {result.positionValue.toLocaleString()}</strong></div><div><span>Risk/reward</span><strong>{result.riskRewardRatio.toFixed(2)} : 1</strong></div><div><span>Gross profit</span><strong className="positive">{result.accountCurrency} {result.potentialGrossProfit.toLocaleString()}</strong></div><div><span>Gross loss</span><strong className="negative">{result.accountCurrency} {result.potentialGrossLoss.toLocaleString()}</strong></div></div>:<div className="empty-result">Enter a trade setup and calculate a position size.</div>}<small>Actual execution may differ due to slippage, gaps and fees.</small></article></div></div>
}
