import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { ArrowDownRight, ArrowUpRight, RefreshCw } from 'lucide-react'
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { getInstrumentHistory, getMarketOverview, getPortfolioHoldings, getStoredUser } from '../services/api'

export default function DashboardPage() {
  const [marketRegion, setMarketRegion] = useState('IN')
  const timezone = marketRegion === 'US' ? 'America/New_York' : 'Asia/Kolkata'
  const market = useQuery({ queryKey: ['market-overview', marketRegion], queryFn: () => getMarketOverview(marketRegion), retry: false })
  const indices = market.data ?? []
  const benchmark = indices[0]
  const history = useQuery({
    queryKey: ['instrument-history', benchmark?.name, benchmark?.exchange, '1D'],
    queryFn: () => {
      if (!benchmark) throw new Error('Market index is unavailable')
      return getInstrumentHistory(benchmark.name, benchmark.exchange, '1D')
    },
    enabled: Boolean(benchmark),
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
  const snapshotTime = benchmark
    ? new Intl.DateTimeFormat(marketRegion === 'US' ? 'en-US' : 'en-IN', {
      dateStyle: 'medium',
      timeStyle: 'short',
      timeZone: timezone,
    }).format(new Date(benchmark.dataTimestampUtc))
    : 'Market snapshot'
  const topMovers = [...indices]
    .sort((left, right) => Math.abs(right.percentageChange) - Math.abs(left.percentageChange))
    .slice(0, 3)
  const investedByCurrency = new Map<string, number>()
  portfolio.data?.forEach(holding => {
    const currency = holding.exchangeCode === 'NASDAQ' || holding.exchangeCode === 'NYSE' ? 'USD' : 'INR'
    investedByCurrency.set(currency, (investedByCurrency.get(currency) ?? 0) + holding.investedValue)
  })
  const positiveQuotes = indices.filter(index => index.percentageChange > 0).length
  const simulated = benchmark?.dataMode.toLowerCase() === 'simulated'

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{snapshotTime} · {market.isError ? 'Market snapshot unavailable' : 'Market snapshot'}</p>
          <h1>Welcome, {firstName}</h1>
        </div>
        <div className="dashboard-market-controls">
          <label>
            <span className="visually-hidden">Market</span>
            <select aria-label="Market" value={marketRegion} onChange={event => setMarketRegion(event.target.value)}>
              <option value="IN">India</option>
              <option value="US">United States</option>
            </select>
          </label>
          <button type="button" className="select-button" disabled={market.isFetching} onClick={() => {
            void market.refetch()
            if (benchmark) void history.refetch()
          }}>
            <RefreshCw size={14} /> {market.isFetching ? 'Updating…' : 'Refresh'}
          </button>
        </div>
      </div>

      {simulated && benchmark && (
        <div className="notice warning" role="status">
          <span><strong>SIMULATED DATA</strong> — {benchmark.dataSource}. Prices are for demonstration and are not live market data.</span>
        </div>
      )}
      {market.isError && (
        <div className="notice warning" role="alert">
          <span>
            <strong>Market data unavailable.</strong> No sample prices are shown.{' '}
            {market.error instanceof Error ? market.error.message : 'Check your connection and try again.'}
          </span>
          <button className="inline-action" type="button" onClick={() => {
            void market.refetch()
            if (benchmark) void history.refetch()
          }}><RefreshCw size={14} /> Retry</button>
        </div>
      )}

      <section className="indices" aria-label="Selected equity quotes">
        {market.isPending && <DashboardMessage>Loading provider quotes…</DashboardMessage>}
        {!market.isPending && !market.isError && indices.length === 0 && <DashboardMessage>No provider quotes are available.</DashboardMessage>}
        {indices.map(index => {
          const positive = index.percentageChange >= 0
          const numberFormat = new Intl.NumberFormat(index.currency === 'INR' ? 'en-IN' : 'en-US', { maximumFractionDigits: 2 })
          return (
            <article className="metric-card" key={index.name}>
              <div><span>{index.name}</span><small>{index.exchange} · {index.currency}</small></div>
              <strong>{numberFormat.format(index.value)}</strong>
              <span className={positive ? 'positive' : 'negative'}>
                {positive ? <ArrowUpRight size={15} /> : <ArrowDownRight size={15} />}
                {positive ? '+' : ''}{index.percentageChange.toFixed(2)}%
              </span>
              <small className="quote-freshness">{index.dataMode}</small>
              <small className="quote-freshness">{index.dataMode}</small>
            </article>
          )
        })}
      </section>

      <section className="dashboard-grid">
        <article className="panel chart-panel">
          <div className="panel-heading">
            <div><p>Provider history · daily bars</p><h2>{benchmark?.name ?? 'Market history'}</h2></div>
            <Link className="text-button" to="/market-overview">All quotes</Link>
          </div>
          {market.isPending && <DashboardMessage>Loading provider quotes…</DashboardMessage>}
          {(market.isError || history.isError) && (
            <DashboardMessage>
              {history.isError && !market.isError && history.error instanceof Error
                ? history.error.message
                : 'Price history is unavailable.'}
            </DashboardMessage>
          )}
          {benchmark && history.isLoading && <DashboardMessage>Loading provider price history…</DashboardMessage>}
          {!market.isPending && !market.isError && !benchmark && <DashboardMessage>No price history is available.</DashboardMessage>}
          {history.data?.candles.length === 0 && <DashboardMessage>No price history is available.</DashboardMessage>}
          {history.data && history.data.candles.length > 0 && (
            <>
              <p className="quote-freshness">{history.data.dataSource} · {history.data.dataMode}</p>
              <div className="chart">
                <ResponsiveContainer width="100%" height="100%">
                  <AreaChart data={history.data.candles.map(candle => ({
                    date: new Intl.DateTimeFormat(marketRegion === 'US' ? 'en-US' : 'en-IN', {
                      day: '2-digit',
                      month: 'short',
                      timeZone: timezone,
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
            </>
          )}
        </article>

        <aside className="panel market-pulse">
          <p className="eyebrow">Market pulse</p>
          <h2>{indices.length ? `${positiveQuotes} of ${indices.length} selected stocks positive` : 'Market snapshot'}</h2>
          <p className="pulse-copy">
            {benchmark
              ? `${benchmark.name} is ${benchmark.percentageChange >= 0 ? 'up' : 'down'} ${Math.abs(benchmark.percentageChange).toFixed(2)}% in the current provider quote.`
              : market.isError ? 'Market summary is unavailable right now.' : 'Waiting for market data.'}
          </p>
          {benchmark && <small>{benchmark.dataMode} · retrieved {new Date(benchmark.dataTimestampUtc).toLocaleTimeString()}</small>}
          <Link className="primary-link" to="/ai">Open AI assistant</Link>
          <small className="disclaimer">Educational information only · Not investment advice</small>
        </aside>
      </section>

      <section className="bottom-grid">
        <article className="panel dashboard-panel">
          <div className="panel-heading">
            <div><p>Provider quotes</p><h2>Largest selected moves</h2></div>
            <Link className="text-button" to="/scanner">Open scanner</Link>
          </div>
          {market.isPending && <DashboardMessage>Loading provider quotes…</DashboardMessage>}
          {market.isError && <DashboardMessage>Provider quotes are unavailable.</DashboardMessage>}
          {!market.isPending && !market.isError && topMovers.length === 0 && <DashboardMessage>No provider quotes are available.</DashboardMessage>}
          {topMovers.length > 0 && (
            <>
              <div className="stock-list">
                {topMovers.map(item => (
                  <StockRow
                    key={item.name}
                    name={item.name}
                    symbol={item.exchange}
                    price={item.value.toLocaleString(item.currency === 'INR' ? 'en-IN' : 'en-US', { maximumFractionDigits: 2 })}
                    change={`${item.percentageChange > 0 ? '+' : ''}${item.percentageChange.toFixed(2)}%`}
                    negative={item.percentageChange < 0}
                  />
                ))}
              </div>
              <small className="disclaimer">Quotes are for market context; verify data mode and provider timestamps before use.</small>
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
              <small>{portfolio.data.length} open {portfolio.data.length === 1 ? 'position' : 'positions'} · cost basis by currency</small>
              {portfolio.data.length === 0
                ? <span>No holdings yet. Add a transaction to get started.</span>
                : [...investedByCurrency.entries()].map(([currency, value]) => (
                  <strong key={currency}>
                    {new Intl.NumberFormat(currency === 'INR' ? 'en-IN' : 'en-US', {
                    style: 'currency',
                    currency,
                    maximumFractionDigits: 2,
                  }).format(value)}
                  </strong>
                ))}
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
