import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { NotebookPen, RefreshCw, Trash2 } from 'lucide-react'
import {
  createJournalEntry,
  deleteJournalEntry,
  getJournalEntries,
  getInstrumentQuote,
  type InstrumentQuote,
} from '../services/api'
import InstrumentSelector from '../components/InstrumentSelector'

export default function TradingJournalPage() {
  const queryClient = useQueryClient()
  const query = useQuery({ queryKey: ['journal'], queryFn: getJournalEntries, retry: false })
  const [symbol, setSymbol] = useState('')
  const [exchangeCode, setExchangeCode] = useState('NSE')
  const [direction, setDirection] = useState<'LONG' | 'SHORT'>('LONG')
  const [entryPrice, setEntryPrice] = useState('')
  const [quantity, setQuantity] = useState('')
  const [exitPrice, setExitPrice] = useState('')
  const [stopLoss, setStopLoss] = useState('')
  const [targetPrice, setTargetPrice] = useState('')
  const [fees, setFees] = useState('')
  const [status, setStatus] = useState<'OPEN' | 'CLOSED' | 'CANCELLED'>('OPEN')
  const [notes, setNotes] = useState('')
  const [quote, setQuote] = useState<InstrumentQuote | null>(null)
  const [quoteError, setQuoteError] = useState('')
  const [isLoadingQuote, setIsLoadingQuote] = useState(false)
  const [createError, setCreateError] = useState('')
  const [listError, setListError] = useState('')
  const [pendingAction, setPendingAction] = useState('')
  const isMutating = Boolean(pendingAction)

  async function fetchQuote() {
    setQuoteError('')
    setQuote(null)
    if (!symbol) {
      setQuoteError('Choose a stock before fetching its quote.')
      return
    }

    setIsLoadingQuote(true)
    try {
      const result = await getInstrumentQuote(symbol, exchangeCode)
      setQuote(result)
      setEntryPrice(String(result.price))
    } catch (ex) {
      setQuoteError(ex instanceof Error ? ex.message : 'Latest quote is unavailable.')
    } finally {
      setIsLoadingQuote(false)
    }
  }

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setCreateError('')
    const normalizedSymbol = symbol.trim().toUpperCase()
    if (!normalizedSymbol) {
      setCreateError('Enter an instrument symbol.')
      return
    }

    setPendingAction('create')
    try {
      await createJournalEntry({
        symbol: normalizedSymbol,
        exchangeCode,
        direction,
        entryPrice: Number(entryPrice),
        quantity: Number(quantity),
        exitPrice: status === 'CLOSED' ? Number(exitPrice) : null,
        stopLoss: stopLoss === '' ? null : Number(stopLoss),
        targetPrice: targetPrice === '' ? null : Number(targetPrice),
        fees: fees === '' ? null : Number(fees),
        status,
        notes: notes.trim() || null,
      })
      setSymbol('')
      setEntryPrice('')
      setQuantity('')
      setExitPrice('')
      setStopLoss('')
      setTargetPrice('')
      setFees('')
      setNotes('')
      setQuote(null)
      setQuoteError('')
      await queryClient.invalidateQueries({ queryKey: ['journal'] })
    } catch (ex) {
      setCreateError(ex instanceof Error ? ex.message : 'Could not save trade.')
    } finally {
      setPendingAction('')
    }
  }

  async function remove(id: string) {
    setListError('')
    setPendingAction(`delete:${id}`)
    try {
      await deleteJournalEntry(id)
      await queryClient.invalidateQueries({ queryKey: ['journal'] })
    } catch (ex) {
      setListError(ex instanceof Error ? ex.message : 'Could not delete trade.')
    } finally {
      setPendingAction('')
    }
  }

  function formatMoney(value: number, exchange: string) {
    const currency = exchange === 'NASDAQ' || exchange === 'NYSE' ? 'USD' : 'INR'
    return new Intl.NumberFormat(currency === 'INR' ? 'en-IN' : 'en-US', {
      style: 'currency',
      currency,
      maximumFractionDigits: 2,
    }).format(value)
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Performance records</p>
          <h1>Trading Journal</h1>
        </div>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><NotebookPen size={18} /></span>
            <div><p>New trade</p><h2>Record a journal entry</h2></div>
          </div>
          <div className="form-grid">
            <label>
              Symbol
              <InstrumentSelector
                exchangeCode={exchangeCode}
                value={symbol}
                onChange={nextSymbol => {
                  setSymbol(nextSymbol)
                  setQuote(null)
                  setQuoteError('')
                }}
                disabled={isMutating || isLoadingQuote}
              />
            </label>
            <label>
              Exchange and currency
              <select
                value={exchangeCode}
                onChange={event => {
                  setExchangeCode(event.target.value)
                  setSymbol('')
                  setQuote(null)
                  setQuoteError('')
                }}
                disabled={isMutating || isLoadingQuote}
              >
                <option value="NSE">NSE · INR</option>
                <option value="BSE">BSE · INR</option>
                <option value="NASDAQ">NASDAQ · USD</option>
                <option value="NYSE">NYSE · USD</option>
              </select>
            </label>
            <label>
              Direction
              <select value={direction} onChange={event => setDirection(event.target.value === 'SHORT' ? 'SHORT' : 'LONG')} disabled={isMutating}>
                <option value="LONG">Long</option>
                <option value="SHORT">Short</option>
              </select>
            </label>
            <label>
              Status
              <select
                value={status}
                onChange={event => setStatus(
                  event.target.value === 'CLOSED' ? 'CLOSED' : event.target.value === 'CANCELLED' ? 'CANCELLED' : 'OPEN',
                )}
                disabled={isMutating}
              >
                <option value="OPEN">Open</option>
                <option value="CLOSED">Closed</option>
                <option value="CANCELLED">Cancelled</option>
              </select>
            </label>
            <label>
              Entry price
              <input
                type="number"
                min="0.000001"
                step="0.000001"
                value={entryPrice}
                onChange={event => setEntryPrice(event.target.value)}
                required
                disabled={isMutating}
              />
            </label>
            <label>
              Quantity
              <input
                type="number"
                min="0.000001"
                step="0.000001"
                value={quantity}
                onChange={event => setQuantity(event.target.value)}
                required
                disabled={isMutating}
              />
            </label>
            <label>
              Exit price {status === 'CLOSED' && <span>(required for closed trades)</span>}
              <input
                type="number"
                min="0.000001"
                step="0.000001"
                value={exitPrice}
                onChange={event => setExitPrice(event.target.value)}
                required={status === 'CLOSED'}
                disabled={isMutating || status !== 'CLOSED'}
              />
            </label>
            <label>
              Stop-loss price
              <input
                type="number"
                min="0.000001"
                step="0.000001"
                value={stopLoss}
                onChange={event => setStopLoss(event.target.value)}
                disabled={isMutating}
              />
            </label>
            <label>
              Target price
              <input
                type="number"
                min="0.000001"
                step="0.000001"
                value={targetPrice}
                onChange={event => setTargetPrice(event.target.value)}
                disabled={isMutating}
              />
            </label>
            <label>
              Fees
              <input
                type="number"
                min="0"
                step="0.01"
                value={fees}
                onChange={event => setFees(event.target.value)}
                disabled={isMutating}
              />
            </label>
          </div>
          <div className="quote-fetch-row">
            <button
              className="select-button"
              type="button"
              disabled={!symbol || isMutating || isLoadingQuote}
              onClick={() => { void fetchQuote() }}
            >
              {isLoadingQuote ? 'Fetching latest quote…' : 'Fetch latest quote & fill entry price'}
            </button>
            {quote && (
              <span role="status">
                {formatMoney(quote.price, quote.exchangeCode)} · {quote.changePercent >= 0 ? '+' : ''}{quote.changePercent.toFixed(2)}%
                <small>{quote.dataSource} · {quote.dataMode} · Trading day {quote.latestTradingDay}</small>
              </span>
            )}
          </div>
          {quoteError && <p className="form-error" role="alert">{quoteError}</p>}
          <label className="notes-field">
            Notes
            <textarea value={notes} onChange={event => setNotes(event.target.value)} maxLength={4000} disabled={isMutating} />
          </label>
          {createError && <p className="form-error" role="alert">{createError}</p>}
          <button className="primary-button" type="submit" disabled={isMutating}>
            {pendingAction === 'create' ? 'Saving trade…' : 'Save trade'}
          </button>
        </form>

        <article className="panel result-card">
          <div className="tool-title">
            <span><NotebookPen size={18} /></span>
            <div>
              <p>Recent entries</p>
              <h2>{query.isPending ? 'Loading trades…' : `${query.data?.length ?? 0} trades`}</h2>
            </div>
          </div>
          {listError && <p className="form-error" role="alert">{listError}</p>}
          {query.isPending && <div className="empty-result" role="status">Loading your journal…</div>}
          {query.isError && (
            <div className="notice warning" role="alert">
              <span>{query.error instanceof Error ? query.error.message : 'Journal entries are unavailable.'}</span>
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
            <div className="empty-result" role="status">No trades recorded yet.</div>
          )}
          <div className="journal-list">
            {query.data?.map(entry => (
              <div className="journal-row" key={entry.id}>
                <div>
                  <strong>{entry.symbol}</strong>
                  <small>{entry.direction} · {entry.status} · {entry.exchangeCode}</small>
                  <small>{entry.quantity} shares at {formatMoney(entry.entryPrice, entry.exchangeCode)}</small>
                </div>
                <div>
                  <strong className={entry.realizedPnl === null ? '' : entry.realizedPnl >= 0 ? 'positive' : 'negative'}>
                    {entry.realizedPnl === null ? '—' : formatMoney(entry.realizedPnl, entry.exchangeCode)}
                  </strong>
                  <small>{new Date(entry.tradeDateUtc).toLocaleDateString()}</small>
                </div>
                <button
                  type="button"
                  aria-label={`Delete ${entry.symbol}`}
                  disabled={isMutating}
                  onClick={() => { void remove(entry.id) }}
                >
                  <Trash2 size={15} />
                </button>
              </div>
            ))}
          </div>
        </article>
      </div>
    </div>
  )
}
