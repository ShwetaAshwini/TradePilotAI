import { useState } from 'react'
import { Bot, RefreshCw, Send } from 'lucide-react'
import { getAiBrief } from '../services/api'
import InstrumentSelector from '../components/InstrumentSelector'

export default function AiAssistantPage() {
  const [symbol, setSymbol] = useState('RELIANCE')
  const [exchange, setExchange] = useState('NSE')
  const [message, setMessage] = useState('Analyze my risk outlook')
  const [reply, setReply] = useState('')
  const [disclosure, setDisclosure] = useState('')
  const [responseMode, setResponseMode] = useState('')
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function runBrief() {
    setError('')
    const normalizedMessage = message.trim()
    if (!normalizedMessage) {
      setError('Enter a question or topic to analyze.')
      return
    }

    setIsLoading(true)
    setReply('')
    setDisclosure('')
    setResponseMode('')
    try {
      const result = await getAiBrief(normalizedMessage, symbol.trim().toUpperCase())
      setReply(result.reply)
      setDisclosure(result.riskDisclosure)
      setResponseMode(result.dataMode)
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'AI brief is unavailable.')
    } finally {
      setIsLoading(false)
    }
  }

  function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void runBrief()
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Structured educational assistant</p>
          <h1>AI Assistant</h1>
        </div>
      </div>

      <div className="notice warning" role="note">
        <span><strong>SIMULATED OUTPUT</strong> — no live AI model or market feed is connected. Responses are educational examples, not financial advice.</span>
      </div>

      <article className="panel ai-workspace">
        <div className="ai-header">
          <span><Bot size={20} /></span>
          <div><strong>TradePilot AI Brief</strong><small>Mock provider · Educational use only</small></div>
        </div>
        <div className="ai-response" aria-live="polite" aria-busy={isLoading}>
          {isLoading
            ? 'Preparing your educational brief…'
            : reply || 'Ask for a structured market, risk or learning brief.'}
          {disclosure && <small>{disclosure}</small>}
          {responseMode && <small>Data mode: {responseMode}</small>}
        </div>
        {error && (
          <div className="notice warning" role="alert">
            <span>{error}</span>
            <button
              className="inline-action"
              type="button"
              disabled={isLoading}
              onClick={() => { void runBrief() }}
            >
              <RefreshCw size={14} /> Retry
            </button>
          </div>
        )}
        <form className="ai-form" onSubmit={submit}>
          <label className="ai-symbol-field">
            <span className="visually-hidden">Exchange</span>
            <select
              aria-label="Exchange"
              value={exchange}
              onChange={event => {
                setExchange(event.target.value)
                setSymbol('')
              }}
              disabled={isLoading}
            >
              <option value="NSE">NSE</option>
              <option value="BSE">BSE</option>
              <option value="NASDAQ">NASDAQ</option>
              <option value="NYSE">NYSE</option>
            </select>
            <InstrumentSelector
              exchangeCode={exchange}
              value={symbol}
              onChange={setSymbol}
              disabled={isLoading}
              required={false}
              label="Optional symbol"
            />
          </label>
          <input
            value={message}
            onChange={event => setMessage(event.target.value)}
            aria-label="Message"
            required
            disabled={isLoading}
          />
          <button type="submit" aria-label="Send brief" disabled={isLoading || !message.trim()}>
            <Send size={17} />
          </button>
        </form>
      </article>
    </div>
  )
}
