import { useQuery } from '@tanstack/react-query'
import { ArrowDownRight, ArrowUpRight, BellRing, ShieldCheck, Sparkles } from 'lucide-react'
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { getApiStatus } from '../services/api'

const chartData = [
  { name: '09:15', value: 24120 }, { name: '10:00', value: 24210 }, { name: '11:00', value: 24180 },
  { name: '12:00', value: 24320 }, { name: '13:00', value: 24270 }, { name: '14:00', value: 24410 },
  { name: '15:30', value: 24460 },
]

const indices = [
  { name: 'NIFTY 50', value: '24,460.30', change: '+0.42%' },
  { name: 'SENSEX', value: '80,544.44', change: '+0.38%' },
  { name: 'NIFTY BANK', value: '52,321.15', change: '-0.12%' },
  { name: 'NIFTY IT', value: '37,814.20', change: '+0.67%' },
]

export default function DashboardPage() {
  const status = useQuery({ queryKey: ['api-status'], queryFn: getApiStatus, retry: false })

  return (
    <div className="dashboard">
      <div className="page-heading"><div><p className="eyebrow">Monday, 27 November</p><h1>Good morning, Alex</h1></div><div className="market-status"><span /> Markets open <small>IST · NSE/BSE</small></div></div>

      {status.isError && <div className="notice warning"><ShieldCheck size={18} /><span><strong>Backend unavailable.</strong> Start the API at <code>http://localhost:5167</code>. Displayed sample values are not live market data.</span></div>}
      {status.data?.marketData.dataMode === 'Simulated' && <div className="notice"><BellRing size={18} /><span><strong>SIMULATED DATA</strong> — {status.data.marketData.providerName}. No live prices are being displayed.</span></div>}

      <section className="indices" aria-label="Market indices">
        {indices.map((item) => {
          const positive = item.change.startsWith('+')
          return <article className="metric-card" key={item.name}><div><span>{item.name}</span><small>{positive ? 'INR' : 'INR'}</small></div><strong>{item.value}</strong><span className={positive ? 'positive' : 'negative'}>{positive ? <ArrowUpRight size={15} /> : <ArrowDownRight size={15} />}{item.change}</span></article>
        })}
      </section>

      <section className="dashboard-grid">
        <article className="panel chart-panel"><div className="panel-heading"><div><p>Market overview</p><h2>NIFTY 50</h2></div><button className="select-button">1D <span>⌄</span></button></div><div className="chart"><ResponsiveContainer width="100%" height="100%"><AreaChart data={chartData}><defs><linearGradient id="chartFill" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stopColor="#35d07f" stopOpacity={0.22}/><stop offset="1" stopColor="#35d07f" stopOpacity={0}/></linearGradient></defs><CartesianGrid stroke="#20252c" vertical={false}/><XAxis dataKey="name" stroke="#69737f" tickLine={false} axisLine={false}/><YAxis domain={['dataMin - 80', 'dataMax + 80']} orientation="right" stroke="#69737f" tickLine={false} axisLine={false}/><Tooltip contentStyle={{ background:'#15191e', border:'1px solid #293039', borderRadius:'8px' }}/><Area type="monotone" dataKey="value" stroke="#35d07f" strokeWidth={2} fill="url(#chartFill)"/></AreaChart></ResponsiveContainer></div></article>

        <aside className="panel ai-card"><div className="ai-icon"><Sparkles size={20}/></div><p>AI Market Brief</p><h2>Session is constructive</h2><ul><li>Momentum remains positive above the opening range.</li><li>IT and financials are leading broad-sector participation.</li><li>Watch for volatility around major resistance.</li></ul><button>Open AI analysis</button><small>Informational only · Simulated context</small></aside>
      </section>

      <section className="bottom-grid">
        <article className="panel"><div className="panel-heading"><div><p>Top movers</p><h2>Indian equities</h2></div><button className="text-button">View all</button></div><div className="stock-list"><StockRow name="Infosys" symbol="INFY" price="₹1,842.40" change="+2.1%"/><StockRow name="Reliance Industries" symbol="RELIANCE" price="₹3,128.10" change="-0.4%" negative/><StockRow name="HDFC Bank" symbol="HDFCBANK" price="₹1,912.65" change="+1.3%"/></div></article>
        <article className="panel"><div className="panel-heading"><div><p>Portfolio</p><h2>Performance</h2></div><button className="text-button">Details</button></div><div className="portfolio-value"><small>Total value</small><strong>₹842,650</strong><span>+₹12,420 · +1.49%</span></div></article>
      </section>
    </div>
  )
}

function StockRow({name,symbol,price,change,negative=false}:{name:string;symbol:string;price:string;change:string;negative?:boolean}) {
  return <div className="stock-row"><div className="stock-logo">{symbol.slice(0,2)}</div><div><strong>{name}</strong><small>{symbol}</small></div><div><strong>{price}</strong><span className={negative?'negative':'positive'}>{change}</span></div></div>
}
