import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { BriefcaseBusiness, Trash2 } from 'lucide-react'
import { createPortfolioTransaction, deletePortfolioTransaction, getPortfolioHoldings, getPortfolioTransactions } from '../services/api'

export default function PortfolioPage() {
  const queryClient = useQueryClient()
  const holdings = useQuery({ queryKey:['portfolio','holdings'], queryFn:getPortfolioHoldings, retry:false })
  const transactions = useQuery({ queryKey:['portfolio','transactions'], queryFn:getPortfolioTransactions, retry:false })
  const [symbol, setSymbol] = useState('')
  const [type, setType] = useState('BUY')
  const [quantity, setQuantity] = useState(0)
  const [price, setPrice] = useState(0)
  const [fees, setFees] = useState(0)
  const [error, setError] = useState('')

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    try {
      await createPortfolioTransaction({ symbol, exchangeCode:'NSE', transactionType:type, quantity, price, fees })
      setSymbol('')
      setQuantity(0)
      setPrice(0)
      setFees(0)
      await Promise.all([
        queryClient.invalidateQueries({ queryKey:['portfolio','holdings'] }),
        queryClient.invalidateQueries({ queryKey:['portfolio','transactions'] }),
      ])
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Could not save transaction')
    }
  }

  async function remove(id:string) {
    await deletePortfolioTransaction(id)
    await Promise.all([
      queryClient.invalidateQueries({ queryKey:['portfolio','holdings'] }),
      queryClient.invalidateQueries({ queryKey:['portfolio','transactions'] }),
    ])
  }

  const unauthenticated = !localStorage.getItem('tradepilot_access_token')

  return (
    <div className="dashboard">
      <div className="page-heading"><div><p className="eyebrow">Positions and cost basis</p><h1>My Portfolio</h1></div></div>
      {unauthenticated && <div className="notice warning"><strong>Authentication required.</strong>&nbsp;<a href="/login">Sign in</a> to manage your portfolio.</div>}
      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title"><span><BriefcaseBusiness size={18} /></span><div><p>New transaction</p><h2>Add BUY or SELL</h2></div></div>
          <div className="form-grid">
            <label>Symbol<input value={symbol} onChange={event => setSymbol(event.target.value.toUpperCase())} required /></label>
            <label>Type<select value={type} onChange={event => setType(event.target.value)}><option>BUY</option><option>SELL</option></select></label>
            <label>Quantity<input type="number" min="0.000001" step="0.000001" value={quantity} onChange={event => setQuantity(Number(event.target.value))} required /></label>
            <label>Price<input type="number" min="0.01" step="0.01" value={price} onChange={event => setPrice(Number(event.target.value))} required /></label>
            <label>Fees<input type="number" min="0" step="0.01" value={fees} onChange={event => setFees(Number(event.target.value))} /></label>
          </div>
          {error && <p className="form-error">{error}</p>}
          <button className="primary-button" type="submit">Save transaction</button>
        </form>
        <article className="panel result-card">
          <div className="tool-title"><span><BriefcaseBusiness size={18} /></span><div><p>Current holdings</p><h2>{holdings.data?.length ?? 0} positions</h2></div></div>
          {holdings.isError && <div className="empty-result">{holdings.error instanceof Error ? holdings.error.message : 'Holdings unavailable'}</div>}
          {holdings.data?.length === 0 && <div className="empty-result">No open positions.</div>}
          <div className="result-list">{holdings.data?.map(holding => (
            <div key={`${holding.exchangeCode}-${holding.symbol}`}><span>{holding.symbol}<small>{holding.quantity} units</small></span><strong>₹{holding.investedValue.toLocaleString()}</strong></div>
          ))}</div>
        </article>
      </div>
      <article className="panel transaction-panel">
        <div className="panel-heading"><div><p>Audit trail</p><h2>Transactions</h2></div></div>
        {transactions.data?.length === 0 && <p className="empty-text">No transactions recorded.</p>}
        <div className="transaction-list">{transactions.data?.map(transaction => (
          <div className="transaction-row" key={transaction.id}>
            <strong>{transaction.symbol}</strong><span className={transaction.transactionType === 'BUY' ? 'positive' : 'negative'}>{transaction.transactionType}</span>
            <span>{transaction.quantity} @ ₹{transaction.price.toLocaleString()}</span>
            <small>{new Date(transaction.transactionDateUtc).toLocaleDateString()}</small>
            <button type="button" aria-label={`Delete ${transaction.symbol} transaction`} onClick={() => remove(transaction.id)}><Trash2 size={15} /></button>
          </div>
        ))}</div>
      </article>
    </div>
  )
}
