import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { Bookmark, Trash2 } from 'lucide-react'
import { createWatchlist, deleteWatchlist, getWatchlists } from '../services/api'

export default function WatchlistPage() {
  const [name, setName] = useState('')
  const [error, setError] = useState('')
  const client = useQueryClient()
  const query = useQuery({ queryKey:['watchlists'], queryFn:getWatchlists, retry:false })

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    try {
      await createWatchlist(name)
      setName('')
      await client.invalidateQueries({ queryKey:['watchlists'] })
    } catch (ex) { setError(ex instanceof Error ? ex.message : 'Could not create watchlist') }
  }

  async function remove(id:string) {
    await deleteWatchlist(id)
    await client.invalidateQueries({ queryKey:['watchlists'] })
  }

  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Owner-filtered lists</p><h1>Watchlists</h1></div></div>
    <div className="tool-grid"><form className="panel tool-form" onSubmit={submit}><div className="tool-title"><span><Bookmark size={18}/></span><div><p>New list</p><h2>Create watchlist</h2></div></div><label className="notes-field">Name<input value={name} onChange={e=>setName(e.target.value)} required maxLength={100}/></label>{error&&<p className="form-error">{error}</p>}<button className="primary-button">Create watchlist</button></form>
    <article className="panel result-card"><div className="tool-title"><span><Bookmark size={18}/></span><div><p>Saved lists</p><h2>{query.data?.length ?? 0} watchlists</h2></div></div>{query.isError&&<div className="empty-result">{query.error instanceof Error?query.error.message:'Unavailable'}</div>}<div className="journal-list">{query.data?.map(list=><div className="journal-row" key={list.id}><div><strong>{list.name}</strong><small>{list.items.length} instruments</small></div><div><small>{new Date(list.createdAtUtc).toLocaleDateString()}</small></div><button type="button" aria-label={`Delete ${list.name}`} onClick={()=>remove(list.id)}><Trash2 size={15}/></button></div>)}</div></article></div>
  </div>
}
