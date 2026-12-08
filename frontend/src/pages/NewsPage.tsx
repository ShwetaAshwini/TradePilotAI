import { useQuery } from '@tanstack/react-query'
import { Newspaper, RefreshCw } from 'lucide-react'
import { getMarketNews } from '../services/api'

export default function NewsPage() {
  const news = useQuery({ queryKey: ['news', 'IN'], queryFn: () => getMarketNews('IN'), retry: false })
  const stories = news.data ?? []

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Simulated market feed</p>
          <h1>Market News</h1>
        </div>
      </div>

      <div className="notice warning" role="note">
        <span><strong>SIMULATED DATA</strong> — headlines are educational placeholders, not live reporting.</span>
      </div>

      {news.isError && (
        <div className="notice warning" role="alert">
          <span>
            <strong>Market news unavailable.</strong>{' '}
            {stories.length > 0 ? 'Showing the last loaded stories.' : 'Check your connection and try again.'}
          </span>
          <button
            className="inline-action"
            type="button"
            disabled={news.isFetching}
            onClick={() => { void news.refetch() }}
          >
            <RefreshCw size={14} /> Retry
          </button>
        </div>
      )}

      <section className="news-grid" aria-label="Market news stories">
        {news.isPending && <div className="dashboard-empty" role="status">Loading market news…</div>}
        {!news.isPending && !news.isError && stories.length === 0 && (
          <div className="dashboard-empty" role="status">No market stories are available.</div>
        )}
        {stories.map(item => {
          const publishedAt = new Date(item.publishedAtUtc)
          const publishedLabel = Number.isNaN(publishedAt.getTime())
            ? 'Date unavailable'
            : publishedAt.toLocaleString()

          return (
            <article className="panel news-card" key={item.id}>
              <div className="news-icon"><Newspaper size={18} /></div>
              <small>{item.category} · {publishedLabel}</small>
              <h2>{item.headline}</h2>
              <p>{item.summary}</p>
              <span>{item.source}</span>
            </article>
          )
        })}
      </section>
    </div>
  )
}
