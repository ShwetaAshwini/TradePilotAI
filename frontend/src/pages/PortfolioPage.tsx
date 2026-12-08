import { useState } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { BriefcaseBusiness, Trash2 } from 'lucide-react'
import {
  createPortfolioTransaction,
  deletePortfolioTransaction,
  getInstrumentQuote,
  getPortfolioHoldings,
  getPortfolioTransactions,
  type InstrumentQuote,
} from '../services/api'
import InstrumentSelector from '../components/InstrumentSelector'

export default function PortfolioPage() {
  const queryClient = useQueryClient()
  const holdings = useQuery({ queryKey:['portfolio','holdings'], queryFn:getPortfolioHoldings, retry:false })
  const transactions = useQuery({ queryKey:['portfolio','transactions'], queryFn:getPortfolioTransactions, retry:false })
  const [symbol, setSymbol] = useState('')
  const [exchangeCode, setExchangeCode] = useState('NSE')
  const [type, setType] = useState('BUY')
  const [quantity, setQuantity] = useState('')
  const [price, setPrice] = useState('')
  const [fees, setFees] = useState('')
  const [error, setError] = useState('')
  const [quote, setQuote] = useState<InstrumentQuote | null>(null)
  const [quoteError, setQuoteError] = useState('')
  const [isLoadingQuote, setIsLoadingQuote] = useState(false)
  const [pendingAction, setPendingAction] = useState('')
  const [deleteError, setDeleteError] = useState('')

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
      setPrice(String(result.price))
    } catch (ex) {
      setQuoteError(ex instanceof Error ? ex.message : 'Latest quote is unavailable.')
    } finally {
      setIsLoadingQuote(false)
    }
  }

  async function submit(event: React.FormEvent) {
    event.preventDefault()
    setError('')
    setPendingAction('create')
    try {
      await createPortfolioTransaction({
        symbol,
        exchangeCode,
        transactionType:type,
        quantity:Number(quantity),
        price:Number(price),
        fees:fees === '' ? 0 : Number(fees),
      })
      setSymbol('')
      setQuantity('')
      setPrice('')
      setFees('')
      setQuote(null)
      await Promise.all([
        queryClient.invalidateQueries({ queryKey:['portfolio','holdings'] }),
        queryClient.invalidateQueries({ queryKey:['portfolio','transactions'] }),
      ])
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Could not save transaction')
    } finally {
      setPendingAction('')
    }
  }

  async function remove(id:string) {
    setDeleteError('')
    setPendingAction(`delete:${id}`)
    try {
      await deletePortfolioTransaction(id)
      await Promise.all([
        queryClient.invalidateQueries({ queryKey:['portfolio','holdings'] }),
        queryClient.invalidateQueries({ queryKey:['portfolio','transactions'] }),
      ])
    } catch (ex) {
      setDeleteError(ex instanceof Error ? ex.message : 'Could not delete transaction')
    } finally {
      setPendingAction('')
    }
  }

  function formatMoney(value:number, exchange:string) {
    const currency = exchange === 'NASDAQ' || exchange === 'NYSE' ? 'USD' : 'INR'
    return new Intl.NumberFormat(currency === 'INR' ? 'en-IN' : 'en-US', {
      style:'currency',
      currency,
      maximumFractionDigits:2,
    }).format(value)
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
            <label>
              Exchange and currency
              <select value={exchangeCode} onChange={event => {
                setExchangeCode(event.target.value)
                setSymbol('')
                setQuote(null)
                setQuoteError('')
              }} disabled={Boolean(pendingAction) || isLoadingQuote}>
                <option value="NSE">NSE · INR</option><option value="BSE">BSE · INR</option>
                <option value="NASDAQ">NASDAQ · USD</option><option value="NYSE">NYSE · USD</option>
              </select>
            </label>
            <label>
              Stock symbol
              <InstrumentSelector
                exchangeCode={exchangeCode}
                value={symbol}
                onChange={nextSymbol => {
                  setSymbol(nextSymbol)
                  setQuote(null)
                  setQuoteError('')
                }}
                disabled={Boolean(pendingAction) || isLoadingQuote}
              />
            </label>
            <label>Type<select value={type} onChange={event => setType(event.target.value)} disabled={Boolean(pendingAction)}><option>BUY</option><option>SELL</option></select></label>
            <label>Quantity<input type="number" min="0.000001" step="0.000001" value={quantity} onChange={event => setQuantity(event.target.value)} required disabled={Boolean(pendingAction)} /></label>
            <label>Price<input type="number" min="0.000001" step="0.000001" value={price} onChange={event => setPrice(event.target.value)} required disabled={Boolean(pendingAction)} /></label>
            <label>Fees<input type="number" min="0" step="0.01" value={fees} onChange={event => setFees(event.target.value)} disabled={Boolean(pendingAction)} /></label>
          </div>
          <div className="quote-fetch-row">
            <button type="button" className="select-button" disabled={!symbol || Boolean(pendingAction) || isLoadingQuote} onClick={() => { void fetchQuote() }}>
              {isLoadingQuote ? 'Fetching latest quote…' : 'Fetch latest quote & fill price'}
            </button>
            {quote && <span role="status">{formatMoney(quote.price, quote.exchangeCode)} · {quote.dataMode}<small>Trading day {quote.latestTradingDay}</small></span>}
          </div>
          {quoteError && <p className="form-error" role="alert">{quoteError}</p>}
          {error && <p className="form-error" role="alert">{error}</p>}
          <button className="primary-button" type="submit" disabled={Boolean(pendingAction) || isLoadingQuote}>
            {pendingAction === 'create' ? 'Saving transaction…' : 'Save transaction'}
          </button>
        </form>
        <article className="panel result-card">
          <div className="tool-title"><span><BriefcaseBusiness size={18} /></span><div><p>Current holdings</p><h2>{holdings.data?.length ?? 0} positions</h2></div></div>
          {holdings.isError && <div className="empty-result">{holdings.error instanceof Error ? holdings.error.message : 'Holdings unavailable'}</div>}
          {holdings.isPending && <div className="empty-result" role="status">Loading holdings…</div>}
          {holdings.isError && <div className="empty-result" role="alert">{holdings.error instanceof Error ? holdings.error.message : 'Holdings unavailable'}</div>}
          {!holdings.isPending && !holdings.isError && holdings.data?.length === 0 && <div className="empty-result">No open positions.</div>}
          <div className="result-list">{holdings.data?.map(holding => (
            <div key={`${holding.exchangeCode}-${holding.symbol}`}><span>{holding.symbol}<small>{holding.quantity} units · {holding.exchangeCode}</small></span><strong>{formatMoney(holding.investedValue, holding.exchangeCode)}</strong></div>
          ))}</div>
        </article>
      </div>
      <article className="panel transaction-panel">
        <div className="panel-heading"><div><p>Audit trail</p><h2>Transactions</h2></div></div>
        {deleteError && <p className="form-error" role="alert">{deleteError}</p>}
        {transactions.isPending && <p className="empty-text" role="status">Loading transactions…</p>}
        {transactions.isError && <p className="form-error" role="alert">{transactions.error instanceof Error ? transactions.error.message : 'Transactions unavailable'}</p>}
        {!transactions.isPending && !transactions.isError && transactions.data?.length === 0 && <p className="empty-text">No transactions recorded.</p>}
        <div className="transaction-list">{transactions.data?.map(transaction => (
          <div className="transaction-row" key={transaction.id}>
            <strong>{transaction.symbol}</strong><span className={transaction.transactionType === 'BUY' ? 'positive' : 'negative'}>{transaction.transactionType}</span>
            <span>{transaction.quantity} @ {formatMoney(transaction.price, transaction.exchangeCode)}</span>
            <small>{new Date(transaction.transactionDateUtc).toLocaleDateString()}</small>
            <button type="button" aria-label={`Delete ${transaction.symbol} transaction`} disabled={Boolean(pendingAction)} onClick={() => { void remove(transaction.id) }}><Trash2 size={15} /></button>
          </div>
        ))}</div>
      </article>
    </div>
  )
}
