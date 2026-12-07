import { useQuery } from '@tanstack/react-query'
import { ArrowDownRight, ArrowUpRight, Globe2 } from 'lucide-react'
import { useState } from 'react'
import { getMarketOverview } from '../services/api'

export default function MarketOverviewPage() {
  const [market, setMarket] = useState('IN')
  const query = useQuery({ queryKey:['market-overview', market], queryFn:()=>getMarketOverview(market), retry:false })

  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Provider-backed market context</p><h1>Market Overview</h1></div><button className="select-button" onClick={()=>setMarket(market==='IN'?'US':'IN')}><Globe2 size={14}/> {market==='IN'?'India':'United States'}</button></div>
    {query.isError && <div className="notice warning"><strong>Market API unavailable.</strong> Start the backend and verify the configured base URL.</div>}
    {query.data && <div className="notice"><span><strong>SIMULATED DATA</strong> — {query.data[0].dataSource}. Values update only when the mock provider is running.</span></div>}
    <section className="indices">{query.data?.map(index => {const positive=index.percentageChange>=0; return <article className="metric-card" key={index.name}><div><span>{index.name}</span><small>{index.currency}</small></div><strong>{index.value.toLocaleString()}</strong><span className={positive?'positive':'negative'}>{positive?<ArrowUpRight size={15}/>:<ArrowDownRight size={15}/>} {index.percentageChange.toFixed(2)}%</span></article>})}</section>
  </div>
}
