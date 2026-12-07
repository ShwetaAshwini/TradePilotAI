import { useQuery } from '@tanstack/react-query'
import { Search } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { searchInstruments } from '../services/api'

export default function StockExplorerPage() {
  const [searchParams] = useSearchParams()
  const [queryText,setQueryText]=useState(searchParams.get('query') ?? '')
  const [exchange,setExchange]=useState('')
  const query=useQuery({queryKey:['instruments',queryText,exchange],queryFn:()=>searchInstruments(queryText,exchange),retry:false})

  useEffect(() => {
    const query = searchParams.get('query')
    if (query !== null) setQueryText(query)
  }, [searchParams])

  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Searchable instrument catalogue</p><h1>Stock Explorer</h1></div></div>
    <div className="notice"><span><strong>SIMULATED DATA</strong> — sample instruments are provided for development only.</span></div>
    <div className="stock-toolbar"><label><Search size={17}/><input value={queryText} onChange={e=>setQueryText(e.target.value)} placeholder="Company name or symbol"/></label><select value={exchange} onChange={e=>setExchange(e.target.value)}><option value="">All exchanges</option><option>NSE</option><option>NASDAQ</option></select></div>
    <section className="panel explorer-results"><div className="panel-heading"><div><p>Results</p><h2>{query.data?.length ?? 0} instruments</h2></div></div>{query.isError&&<p className="empty-text">Backend unavailable.</p>}<div className="stock-list">{query.data?.map(item=><div className="stock-row" key={item.id}><div className="stock-logo">{item.symbol.slice(0,2)}</div><div><strong>{item.name}</strong><small>{item.symbol} · {item.exchangeCode}</small></div><div><strong>{item.instrumentType}</strong><span className="positive">{item.sector ?? '—'}</span></div></div>)}</div></section>
  </div>
}
