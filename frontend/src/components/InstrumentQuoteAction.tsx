import { useState } from 'react'
import { RefreshCw } from 'lucide-react'
import { getInstrumentQuote, type InstrumentQuote } from '../services/api'

type Props = {
  symbol: string
  exchangeCode: string
  onQuote?: (quote: InstrumentQuote) => void
}

export default function InstrumentQuoteAction({ symbol, exchangeCode, onQuote }: Props) {
  const [quote, setQuote] = useState<InstrumentQuote | null>(null)
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function fetchQuote() {
    setError('')
    setQuote(null)
    setIsLoading(true)
    try {
      const result = await getInstrumentQuote(symbol, exchangeCode)
      setQuote(result)
      onQuote?.(result)
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Latest quote is unavailable.')
    } finally {
      setIsLoading(false)
    }
  }

  function formatMoney(value: number) {
    const currency = exchangeCode === 'NASDAQ' || exchangeCode === 'NYSE' ? 'USD' : 'INR'
    return new Intl.NumberFormat(currency === 'INR' ? 'en-IN' : 'en-US', {
      style: 'currency',
      currency,
      maximumFractionDigits: 2,
    }).format(value)
  }

  return (
    <div className="quote-action">
      <button
        className="select-button"
        type="button"
        onClick={() => { void fetchQuote() }}
        disabled={isLoading}
      >
        {isLoading ? 'Fetching…' : <><RefreshCw size={13} /> Fetch latest quote</>}
      </button>
      {error && <span className="quote-error" role="alert">{error}</span>}
      {quote && (
        <span className="quote-result" role="status">
          <strong>{formatMoney(quote.price)}</strong>
          <span className={quote.changePercent >= 0 ? 'positive' : 'negative'}>
            {quote.changePercent >= 0 ? '+' : ''}{quote.changePercent.toFixed(2)}%
          </span>
          <small>{quote.dataSource} · {quote.dataMode} · Trading day {quote.latestTradingDay}</small>
        </span>
      )}
    </div>
  )
}
