import { useQuery } from '@tanstack/react-query'
import { Newspaper } from 'lucide-react'
import { getMarketNews } from '../services/api'

export default function NewsPage() {
  const news=useQuery({queryKey:['news'],queryFn:()=>getMarketNews('IN'),retry:false})
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Simulated market feed</p><h1>Market News</h1></div></div><div className="notice"><span><strong>SIMULATED DATA</strong> — headlines are educational placeholders, not live reporting.</span></div><section className="news-grid">{news.data?.map(item=><article className="panel news-card" key={item.id}><div className="news-icon"><Newspaper size={18}/></div><small>{item.category} · {new Date(item.publishedAtUtc).toLocaleString()}</small><h2>{item.headline}</h2><p>{item.summary}</p><span>{item.source}</span></article>)}</section></div>
}
