import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { ArrowDownRight, ArrowUpRight, RefreshCw } from 'lucide-react'
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { getInstrumentHistory, getMarketOverview, getPortfolioHoldings, getStoredUser, scanMarket } from '../services/api'

export default function DashboardPage() {
  const market = useQuery({ queryKey: ['market-overview', 'IN'], queryFn: () => getMarketOverview('IN'), retry: false })
  const indices = market.data ?? []
  const benchmark = indices.find(index => index.name === 'NIFTY 50') ?? indices[0]
  const history = useQuery({
    queryKey: ['instrument-history', benchmark?.name, benchmark?.exchange, '1W'],
    queryFn: () => {
      if (!benchmark) throw new Error('Market index is unavailable')
      return getInstrumentHistory(benchmark.name, benchmark.exchange, '1W')
    },
    enabled: Boolean(benchmark),
    retry: false,
  })
  const movers = useQuery({
    queryKey: ['dashboard', 'movers'],
    queryFn: () => scanMarket({ market: 'IN', trend: 'ALL', minimumChangePercent: 0 }),
    retry: false,
  })
  const user = getStoredUser()
  const isAuthenticated = Boolean(localStorage.getItem('tradepilot_access_token'))
  const portfolio = useQuery({
    queryKey: ['portfolio', 'holdings'],
    queryFn: getPortfolioHoldings,
    enabled: isAuthenticated,
    retry: false,
  })

  const firstName = user?.displayName?.trim().split(/\s+/)[0] || user?.email.split('@')[0] || 'Trader'
  const snapshotDate = benchmark
    ? new Intl.DateTimeFormat('en-IN', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      timeZone: 'Asia/Kolkata',
    }).format(new Date(benchmark.dataTimestampUtc))
    : 'Market snapshot'
  const topMovers = [...(movers.data ?? [])]
    .sort((left, right) => Math.abs(right.changePercent) - Math.abs(left.changePercent))
    .slice(0, 3)
  const totalInvested = portfolio.data?.reduce((total, holding) => total + holding.investedValue, 0) ?? 0
  const positiveIndices = indices.filter(index => index.percentageChange > 0).length
  const simulated = benchmark?.dataMode.toLowerCase() === 'simulated'
  const sessionLabel = simulated
    ? 'Simulated market'
    : benchmark?.marketStatus ?? (market.isError ? 'Status unavailable' : 'Loading market status')

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{snapshotDate} · India</p>
          <h1>Welcome, {firstName}</h1>
        </div>
        <div className="market-status">
          <span className={!simulated && benchmark?.marketStatus.toLowerCase() === 'open' ? '' : 'closed'} />
          {sessionLabel}
          <small>IST · {benchmark?.exchange ?? 'NSE/BSE'}</small>
        </div>
      </div>

      {simulated && benchmark && (
        <div className="notice warning" role="status">
          <span><strong>SIMULATED DATA</strong> — {benchmark.dataSource}. Prices are for demonstration and are not live market data.</span>
        </div>
      )}
      {market.isError && (
        <div className="notice warning" role="alert">
          <span><strong>Market data unavailable.</strong> No sample prices are shown. Check your connection and try again.</span>
          <button className="inline-action" type="button" onClick={() => {
            void market.refetch()
            void movers.refetch()
            if (benchmark) void history.refetch()
          }}><RefreshCw size={14} /> Retry</button>
        </div>
      )}

      <section className="indices" aria-label="Market indices">
        {market.isPending && <DashboardMessage>Loading market indices…</DashboardMessage>}
        {!market.isPending && !market.isError && indices.length === 0 && <DashboardMessage>No market indices are available.</DashboardMessage>}
        {indices.map(index => {
          const positive = index.percentageChange >= 0
          const numberFormat = new Intl.NumberFormat(index.currency === 'INR' ? 'en-IN' : 'en-US', { maximumFractionDigits: 2 })
          return (
            <article className="metric-card" key={index.name}>
              <div><span>{index.name}</span><small>{index.currency}</small></div>
              <strong>{numberFormat.format(index.value)}</strong>
              <span className={positive ? 'positive' : 'negative'}>
                {positive ? <ArrowUpRight size={15} /> : <ArrowDownRight size={15} />}
                {positive ? '+' : ''}{index.percentageChange.toFixed(2)}%
              </span>
            </article>
          )
        })}
      </section>

      <section className="dashboard-grid">
        <article className="panel chart-panel">
          <div className="panel-heading">
            <div><p>Recent price samples · 1 week</p><h2>{benchmark?.name ?? 'Market history'}</h2></div>
            <Link className="text-button" to="/market-overview">All indices</Link>
          </div>
          {market.isPending && <DashboardMessage>Loading price history…</DashboardMessage>}
          {(market.isError || history.isError) && <DashboardMessage>Price history is unavailable.</DashboardMessage>}
          {benchmark && history.isLoading && <DashboardMessage>Loading price history…</DashboardMessage>}
          {!market.isPending && !market.isError && !benchmark && <DashboardMessage>No price history is available.</DashboardMessage>}
          {history.data?.candles.length === 0 && <DashboardMessage>No price history is available.</DashboardMessage>}
          {history.data && history.data.candles.length > 0 && (
            <div className="chart">
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart data={history.data.candles.map(candle => ({
                  date: new Intl.DateTimeFormat('en-IN', {
                    day: '2-digit',
                    month: 'short',
                    timeZone: 'Asia/Kolkata',
                  }).format(new Date(candle.timestampUtc)),
                  value: candle.close,
                }))}>
                  <defs>
                    <linearGradient id="chartFill" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="0" stopColor="#35d07f" stopOpacity={0.22} />
                      <stop offset="1" stopColor="#35d07f" stopOpacity={0} />
                    </linearGradient>
                  </defs>
                  <CartesianGrid stroke="#20252c" vertical={false} />
                  <XAxis dataKey="date" stroke="#69737f" tickLine={false} axisLine={false} />
                  <YAxis domain={['dataMin - 80', 'dataMax + 80']} orientation="right" stroke="#69737f" tickLine={false} axisLine={false} />
                  <Tooltip contentStyle={{ background: '#15191e', border: '1px solid #293039', borderRadius: '8px' }} />
                  <Area type="monotone" dataKey="value" stroke="#35d07f" strokeWidth={2} fill="url(#chartFill)" />
                </AreaChart>
              </ResponsiveContainer>
            </div>
          )}
        </article>

        <aside className="panel market-pulse">
          <p className="eyebrow">Market pulse</p>
          <h2>{indices.length ? `${positiveIndices} of ${indices.length} indices positive` : 'Market snapshot'}</h2>
          <p className="pulse-copy">
            {benchmark
              ? `${benchmark.name} is ${benchmark.percentageChange >= 0 ? 'up' : 'down'} ${Math.abs(benchmark.percentageChange).toFixed(2)}% in the current provider snapshot.`
              : market.isError ? 'Market summary is unavailable right now.' : 'Waiting for market data.'}
          </p>
          {benchmark && <small>Last updated {new Date(benchmark.dataTimestampUtc).toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit', timeZone: 'Asia/Kolkata' })} IST</small>}
          <Link className="primary-link" to="/ai">Open AI assistant</Link>
          <small className="disclaimer">Educational information only · Not investment advice</small>
        </aside>
      </section>

      <section className="bottom-grid">
        <article className="panel dashboard-panel">
          <div className="panel-heading">
            <div><p>Market scanner</p><h2>Largest moves</h2></div>
            <Link className="text-button" to="/scanner">Open scanner</Link>
          </div>
          {movers.isPending && <DashboardMessage>Loading scanner results…</DashboardMessage>}
          {movers.isError && <DashboardMessage>Scanner results are unavailable.</DashboardMessage>}
          {!movers.isPending && !movers.isError && topMovers.length === 0 && <DashboardMessage>No scanner results are available.</DashboardMessage>}
          {topMovers.length > 0 && (
            <>
              <div className="stock-list">
                {topMovers.map(item => (
                  <StockRow
                    key={item.symbol}
                    name={item.name}
                    symbol={item.symbol}
                    price={item.lastPrice.toLocaleString('en-IN', { maximumFractionDigits: 2 })}
                    change={`${item.changePercent > 0 ? '+' : ''}${item.changePercent.toFixed(2)}%`}
                    negative={item.changePercent < 0}
                  />
                ))}
              </div>
              <small className="disclaimer">SIMULATED DATA · Educational screening only</small>
            </>
          )}
        </article>

        <article className="panel dashboard-panel">
          <div className="panel-heading">
            <div><p>My portfolio</p><h2>{isAuthenticated ? 'Invested capital' : 'Your positions'}</h2></div>
            <Link className="text-button" to={isAuthenticated ? '/portfolio' : '/login'}>{isAuthenticated ? 'Details' : 'Sign in'}</Link>
          </div>
          {!isAuthenticated && <DashboardMessage>Sign in to see your personal holdings and portfolio summary.</DashboardMessage>}
          {isAuthenticated && portfolio.isPending && <DashboardMessage>Loading portfolio…</DashboardMessage>}
          {isAuthenticated && portfolio.isError && <DashboardMessage>{portfolio.error instanceof Error ? portfolio.error.message : 'Portfolio is unavailable.'}</DashboardMessage>}
          {isAuthenticated && portfolio.data && (
            <div className="portfolio-value">
              <small>{portfolio.data.length} open {portfolio.data.length === 1 ? 'position' : 'positions'} · cost basis</small>
              <strong>{new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 2 }).format(totalInvested)}</strong>
              {portfolio.data.length === 0 && <span>No holdings yet. Add a transaction to get started.</span>}
            </div>
          )}
        </article>
      </section>
    </div>
  )
}

function DashboardMessage({ children }: { children: React.ReactNode }) {
  return <div className="dashboard-empty">{children}</div>
}

function StockRow({ name, symbol, price, change, negative = false }: { name: string; symbol: string; price: string; change: string; negative?: boolean }) {
  return (
    <div className="stock-row">
      <div className="stock-logo">{symbol.slice(0, 2)}</div>
      <div><strong>{name}</strong><small>{symbol}</small></div>
      <div><strong>{price}</strong><span className={negative ? 'negative' : 'positive'}>{change}</span></div>
    </div>
  )
}
