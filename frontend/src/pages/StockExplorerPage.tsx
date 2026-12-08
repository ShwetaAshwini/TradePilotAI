import { useQuery } from '@tanstack/react-query'
import { RefreshCw, Search } from 'lucide-react'
import { useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { searchInstruments } from '../services/api'
import InstrumentQuoteAction from '../components/InstrumentQuoteAction'

export default function StockExplorerPage() {
  const [searchParams] = useSearchParams()
  const initialQuery = searchParams.get('query') ?? ''

  return <StockExplorerSearch key={initialQuery} initialQuery={initialQuery} />
}

function StockExplorerSearch({ initialQuery }: { initialQuery: string }) {
  const [searchParams, setSearchParams] = useSearchParams()
  const [queryText, setQueryText] = useState(initialQuery)
  const [exchange, setExchange] = useState('')
  const query = useQuery({
    queryKey: ['instruments', initialQuery, exchange],
    queryFn: () => searchInstruments(initialQuery, exchange),
    retry: false,
  })

  function submitSearch(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const nextParams = new URLSearchParams(searchParams)
    const normalizedQuery = queryText.trim()

    if (normalizedQuery) nextParams.set('query', normalizedQuery)
    else nextParams.delete('query')

    setSearchParams(nextParams, { replace: true })
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Searchable instrument catalogue</p>
          <h1>Stock Explorer</h1>
        </div>
      </div>

      <div className="notice" role="note">
        <span>The symbol catalogue is curated. Select <strong>Fetch latest quote</strong> on a stock to request provider data; freshness varies by exchange and subscription.</span>
      </div>

      <form className="stock-toolbar" onSubmit={submitSearch}>
        <label>
          <Search size={17} />
          <input
            aria-label="Company name or symbol"
            value={queryText}
            onChange={event => setQueryText(event.target.value)}
            placeholder="Company name or symbol"
          />
        </label>
        <select
          aria-label="Filter by exchange"
          value={exchange}
          onChange={event => setExchange(event.target.value)}
        >
          <option value="">All exchanges</option>
          <option value="NSE">NSE</option>
          <option value="BSE">BSE</option>
          <option value="NASDAQ">NASDAQ</option>
          <option value="NYSE">NYSE</option>
        </select>
        <button className="select-button" type="submit">
          <Search size={14} /> Search
        </button>
      </form>

      <section className="panel explorer-results" aria-labelledby="stock-results-heading">
        <div className="panel-heading">
          <div>
            <p>Results</p>
            <h2 id="stock-results-heading">
              {query.isPending ? 'Searching instruments…' : `${query.data?.length ?? 0} instruments`}
            </h2>
          </div>
        </div>

        {query.isPending && <p className="empty-text" role="status">Loading instruments…</p>}
        {query.isError && (
          <div className="notice warning" role="alert">
            <span>{query.error instanceof Error ? query.error.message : 'Instrument search is unavailable.'}</span>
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
        {!query.isPending && !query.isError && query.data?.length === 0 && (
          <p className="empty-text" role="status">No instruments found. Try a different symbol or exchange.</p>
        )}

        <div className="stock-list">
          {query.data?.map(item => (
            <div className="stock-item" key={item.id}>
              <div className="stock-row">
                <div className="stock-logo">{item.symbol.slice(0, 2)}</div>
                <div>
                  <strong>{item.name}</strong>
                  <small>{item.symbol} · {item.exchangeCode}</small>
                </div>
                <div><strong>{item.instrumentType}</strong><span>{item.sector ?? '—'}</span></div>
              </div>
              <InstrumentQuoteAction symbol={item.symbol} exchangeCode={item.exchangeCode} />
            </div>
          ))}
        </div>
      </section>
    </div>
  )
}
