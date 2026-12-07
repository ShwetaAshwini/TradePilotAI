import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { NotebookPen, Trash2 } from 'lucide-react'
import { createJournalEntry, deleteJournalEntry, getJournalEntries } from '../services/api'

export default function TradingJournalPage() {
  const queryClient = useQueryClient()
  const query = useQuery({ queryKey:['journal'], queryFn:getJournalEntries, retry:false })
  const [symbol, setSymbol] = useState('')
  const [direction, setDirection] = useState('LONG')
  const [entryPrice, setEntryPrice] = useState(0)
  const [quantity, setQuantity] = useState(0)
  const [exitPrice, setExitPrice] = useState<number | ''>('')
  const [status, setStatus] = useState('OPEN')
  const [notes, setNotes] = useState('')
  const [error, setError] = useState('')

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    try {
      await createJournalEntry({
        symbol, exchangeCode:'NSE', direction, entryPrice, quantity,
        exitPrice: exitPrice === '' ? null : exitPrice,
        status, notes: notes || null,
      })
      setSymbol('')
      setEntryPrice(0)
      setQuantity(0)
      setExitPrice('')
      setNotes('')
      await queryClient.invalidateQueries({ queryKey:['journal'] })
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Could not save trade')
    }
  }

  async function remove(id:string) {
    await deleteJournalEntry(id)
    await queryClient.invalidateQueries({ queryKey:['journal'] })
  }

  return (
    <div className="dashboard">
      <div className="page-heading"><div><p className="eyebrow">Performance records</p><h1>Trading Journal</h1></div></div>
      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title"><span><NotebookPen size={18} /></span><div><p>New trade</p><h2>Record a journal entry</h2></div></div>
          <div className="form-grid">
            <label>Symbol<input value={symbol} onChange={event => setSymbol(event.target.value.toUpperCase())} required /></label>
            <label>Direction<select value={direction} onChange={event => setDirection(event.target.value)}><option>LONG</option><option>SHORT</option></select></label>
            <label>Entry price<input type="number" min="0.01" step="0.01" value={entryPrice} onChange={event => setEntryPrice(Number(event.target.value))} required /></label>
            <label>Quantity<input type="number" min="0.000001" step="0.000001" value={quantity} onChange={event => setQuantity(Number(event.target.value))} required /></label>
            <label>Exit price<input type="number" min="0.01" step="0.01" value={exitPrice} onChange={event => setExitPrice(event.target.value === '' ? '' : Number(event.target.value))} /></label>
            <label>Status<select value={status} onChange={event => setStatus(event.target.value)}><option>OPEN</option><option>CLOSED</option><option>CANCELLED</option></select></label>
          </div>
          <label className="notes-field">Notes<textarea value={notes} onChange={event => setNotes(event.target.value)} /></label>
          {error && <p className="form-error">{error}</p>}
          <button className="primary-button" type="submit">Save trade</button>
        </form>
        <article className="panel result-card">
          <div className="tool-title"><span><NotebookPen size={18} /></span><div><p>Recent entries</p><h2>{query.data?.length ?? 0} trades</h2></div></div>
          {query.isError && <div className="empty-result">{query.error instanceof Error ? query.error.message : 'Journal unavailable'}{!localStorage.getItem('tradepilot_access_token') && <><br /><a href="/login">Sign in</a></>}</div>}
          {query.data?.length === 0 && <div className="empty-result">No trades recorded yet.</div>}
          <div className="journal-list">{query.data?.map(entry => (
            <div className="journal-row" key={entry.id}>
              <div><strong>{entry.symbol}</strong><small>{entry.direction} · {entry.status}</small></div>
              <div><strong>{entry.realizedPnl == null ? '—' : `₹${entry.realizedPnl.toLocaleString()}`}</strong><small>{new Date(entry.tradeDateUtc).toLocaleDateString()}</small></div>
              <button type="button" aria-label={`Delete ${entry.symbol}`} onClick={() => remove(entry.id)}><Trash2 size={15} /></button>
            </div>
          ))}</div>
        </article>
      </div>
    </div>
  )
}
