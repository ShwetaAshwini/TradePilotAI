import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { Bookmark, Plus, RefreshCw, Trash2 } from 'lucide-react'
import {
  addWatchlistItem,
  createWatchlist,
  deleteWatchlist,
  deleteWatchlistItem,
  getWatchlists,
  searchInstruments,
} from '../services/api'
import InstrumentQuoteAction from '../components/InstrumentQuoteAction'

export default function WatchlistPage() {
  const [name, setName] = useState('')
  const [selectedInstruments, setSelectedInstruments] = useState<Record<string, string>>({})
  const [createError, setCreateError] = useState('')
  const [listError, setListError] = useState('')
  const [pendingAction, setPendingAction] = useState('')
  const isMutating = Boolean(pendingAction)
  const client = useQueryClient()
  const query = useQuery({ queryKey: ['watchlists'], queryFn: getWatchlists, retry: false })
  const instruments = useQuery({
    queryKey: ['watchlist-instrument-options'],
    queryFn: () => searchInstruments(),
    retry: false,
  })

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setCreateError('')
    const normalizedName = name.trim()

    if (!normalizedName) {
      setCreateError('Enter a name for your watchlist.')
      return
    }

    setPendingAction('create')
    try {
      await createWatchlist(normalizedName)
      setName('')
      await client.invalidateQueries({ queryKey: ['watchlists'] })
    } catch (ex) {
      setCreateError(ex instanceof Error ? ex.message : 'Could not create watchlist.')
    } finally {
      setPendingAction('')
    }
  }

  async function removeWatchlist(id: string) {
    setListError('')
    setPendingAction(`delete-watchlist:${id}`)
    try {
      await deleteWatchlist(id)
      await client.invalidateQueries({ queryKey: ['watchlists'] })
    } catch (ex) {
      setListError(ex instanceof Error ? ex.message : 'Could not delete watchlist.')
    } finally {
      setPendingAction('')
    }
  }

  async function addItem(event: React.FormEvent<HTMLFormElement>, watchlistId: string) {
    event.preventDefault()
    const instrumentId = selectedInstruments[watchlistId]
    if (!instrumentId) return

    setListError('')
    setPendingAction(`add-item:${watchlistId}`)
    try {
      await addWatchlistItem(watchlistId, instrumentId)
      setSelectedInstruments(current => ({ ...current, [watchlistId]: '' }))
      await client.invalidateQueries({ queryKey: ['watchlists'] })
    } catch (ex) {
      setListError(ex instanceof Error ? ex.message : 'Could not add instrument to watchlist.')
    } finally {
      setPendingAction('')
    }
  }

  async function removeItem(watchlistId: string, itemId: string) {
    setListError('')
    setPendingAction(`delete-item:${itemId}`)
    try {
      await deleteWatchlistItem(watchlistId, itemId)
      await client.invalidateQueries({ queryKey: ['watchlists'] })
    } catch (ex) {
      setListError(ex instanceof Error ? ex.message : 'Could not remove instrument from watchlist.')
    } finally {
      setPendingAction('')
    }
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Saved instruments for your account</p>
          <h1>Watchlists</h1>
        </div>
      </div>

      <div className="notice" role="note">
        <span>Choose from the curated India and US stock catalogue. Fetch a quote on any saved symbol to request current provider data; freshness varies by exchange and subscription.</span>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><Bookmark size={18} /></span>
            <div><p>New list</p><h2>Create watchlist</h2></div>
          </div>
          <label className="notes-field">
            Name
            <input
              value={name}
              onChange={event => setName(event.target.value)}
              disabled={pendingAction === 'create'}
              required
              maxLength={100}
              aria-describedby={createError ? 'watchlist-create-error' : undefined}
            />
          </label>
          {createError && <p className="form-error" id="watchlist-create-error" role="alert">{createError}</p>}
          <button className="primary-button" type="submit" disabled={isMutating}>
            {pendingAction === 'create' ? 'Creating…' : 'Create watchlist'}
          </button>
        </form>

        <article className="panel result-card">
          <div className="tool-title">
            <span><Bookmark size={18} /></span>
            <div>
              <p>Saved lists</p>
              <h2>{query.isPending ? 'Loading watchlists…' : `${query.data?.length ?? 0} watchlists`}</h2>
            </div>
          </div>

          {listError && <p className="form-error" role="alert">{listError}</p>}
          {query.isPending && <div className="empty-result" role="status">Loading your watchlists…</div>}
          {query.isError && (
            <div className="notice warning" role="alert">
              <span>{query.error instanceof Error ? query.error.message : 'Watchlists are unavailable.'}</span>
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
            <div className="empty-result" role="status">You have no watchlists yet. Create one to get started.</div>
          )}
          {instruments.isError && (
            <div className="notice warning" role="alert">
              <span>{instruments.error instanceof Error ? instruments.error.message : 'Instrument catalog is unavailable.'}</span>
              <button
                className="inline-action"
                type="button"
                disabled={instruments.isFetching}
                onClick={() => { void instruments.refetch() }}
              >
                <RefreshCw size={14} /> Retry catalog
              </button>
            </div>
          )}
          {!instruments.isPending && !instruments.isError && instruments.data?.length === 0 && (
            <p className="empty-text" role="status">No instruments are currently available to add.</p>
          )}

          <div className="journal-list">
            {query.data?.map(list => (
              <section className="watchlist-card" key={list.id} aria-labelledby={`watchlist-${list.id}`}>
                <div className="journal-row">
                  <div>
                    <strong id={`watchlist-${list.id}`}>{list.name}</strong>
                    <small>{list.items.length} instruments</small>
                  </div>
                  <div><small>{new Date(list.createdAtUtc).toLocaleDateString()}</small></div>
                  <button
                    type="button"
                    aria-label={`Delete ${list.name}`}
                    disabled={isMutating}
                    onClick={() => { void removeWatchlist(list.id) }}
                  >
                    <Trash2 size={15} />
                  </button>
                </div>

                <form className="watchlist-item-form" onSubmit={event => { void addItem(event, list.id) }}>
                  <label>
                    <span className="visually-hidden">Instrument to add to {list.name}</span>
                    <select
                      value={selectedInstruments[list.id] ?? ''}
                      onChange={event => setSelectedInstruments(current => ({ ...current, [list.id]: event.target.value }))}
                      disabled={instruments.isPending || instruments.isError || isMutating}
                    >
                      <option value="">
                        {instruments.isPending ? 'Loading instruments…' : 'Select an instrument'}
                      </option>
                      {instruments.data?.map(instrument => (
                        <option key={instrument.id} value={instrument.id}>
                          {instrument.symbol} · {instrument.exchangeCode} — {instrument.name}
                        </option>
                      ))}
                    </select>
                  </label>
                  <button
                    className="select-button"
                    type="submit"
                    disabled={!selectedInstruments[list.id] || isMutating || instruments.isError || instruments.data?.length === 0}
                  >
                    <Plus size={14} /> {pendingAction === `add-item:${list.id}` ? 'Adding…' : 'Add instrument'}
                  </button>
                </form>

                {list.items.length === 0
                  ? <p className="watchlist-empty">No instruments in this list yet.</p>
                  : (
                    <div className="watchlist-items">
                      {list.items.map(item => (
                        <div className="watchlist-quote-row" key={item.id}>
                          <div className="watchlist-item-row">
                            <div>
                              <strong>{item.symbol}</strong>
                              <small>{item.name} · {item.exchangeCode}</small>
                            </div>
                            <button
                              type="button"
                              aria-label={`Remove ${item.symbol} from ${list.name}`}
                              disabled={isMutating}
                              onClick={() => { void removeItem(list.id, item.id) }}
                            >
                              <Trash2 size={14} />
                            </button>
                          </div>
                          <InstrumentQuoteAction symbol={item.symbol} exchangeCode={item.exchangeCode} />
                        </div>
                      ))}
                    </div>
                  )}
              </section>
            ))}
          </div>
        </article>
      </div>
    </div>
  )
}
