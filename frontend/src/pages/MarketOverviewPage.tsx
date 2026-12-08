import { useQuery } from '@tanstack/react-query'
import { ArrowDownRight, ArrowUpRight, RefreshCw } from 'lucide-react'
import { useState } from 'react'
import { getMarketOverview } from '../services/api'

export default function MarketOverviewPage() {
  const [market, setMarket] = useState('IN')
  const query = useQuery({
    queryKey: ['market-overview', market],
    queryFn: () => getMarketOverview(market),
    retry: false,
  })
  const indices = query.data ?? []
  const primaryIndex = indices[0]
  const simulated = primaryIndex?.dataMode.toLowerCase() === 'simulated'

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Provider-sourced equity quotes</p>
          <h1>Market Overview</h1>
        </div>
        <div className="market-controls">
          <label>
            <span className="visually-hidden">Market</span>
            <select aria-label="Market" value={market} onChange={event => setMarket(event.target.value)}>
              <option value="IN">India</option>
              <option value="US">United States</option>
            </select>
          </label>
          <button
            type="button"
            className="select-button"
            disabled={query.isFetching}
            onClick={() => { void query.refetch() }}
          >
            <RefreshCw size={14} /> {query.isFetching ? 'Updating…' : 'Refresh quotes'}
          </button>
        </div>
      </div>

      <div className="notice" role="note">
        <span>
          Values are fetched from Alpha Vantage. US quote freshness follows your configured entitlement; India quotes are not represented as real-time. Check each card’s data mode and trading date.
        </span>
      </div>

      {simulated && primaryIndex && (
        <div className="notice warning" role="status">
          <span>
            <strong>SIMULATED DATA</strong> — {primaryIndex.dataSource}. Prices are for demonstration and are not live market data.
          </span>
        </div>
      )}

      {query.isError && (
        <div className="notice warning" role="alert">
          <span>
            <strong>Market data unavailable.</strong>{' '}
            {indices.length > 0
              ? 'Showing the last loaded values.'
              : query.error instanceof Error
                ? query.error.message
                : 'Please check your connection and try again.'}
          </span>
          <button
            className="inline-action"
            type="button"
            disabled={query.isFetching}
            onClick={() => { void query.refetch() }}
          >
            <RefreshCw size={14} /> Retry
          </button>
        </div>
      )}

      {query.isPending && <div className="dashboard-empty" role="status">Loading market indices…</div>}
      {!query.isPending && !query.isError && indices.length === 0 && (
        <div className="dashboard-empty" role="status">No market indices are available.</div>
      )}

      {indices.length > 0 && (
        <section className="indices" aria-label={`${market === 'IN' ? 'India' : 'United States'} market indices`}>
          {indices.map(index => {
            const positive = index.percentageChange >= 0
            const numberFormat = new Intl.NumberFormat(index.currency === 'INR' ? 'en-IN' : 'en-US', {
              maximumFractionDigits: 2,
            })

            return (
              <article className="metric-card" key={index.name}>
                <div><span>{index.name}</span><small>{index.exchange} · {index.currency}</small></div>
                <strong>{numberFormat.format(index.value)}</strong>
                <span className={positive ? 'positive' : 'negative'}>
                  {positive ? <ArrowUpRight size={15} /> : <ArrowDownRight size={15} />}
                  {positive ? '+' : ''}{index.percentageChange.toFixed(2)}%
                </span>
                <small className="quote-freshness">{index.dataMode} · Retrieved {new Date(index.dataTimestampUtc).toLocaleTimeString()}</small>
              </article>
            )
          })}
        </section>
      )}
    </div>
  )
}
