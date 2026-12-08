import { useState, type FormEvent } from 'react'
import { Bot, RefreshCw, Send, Trash2, UserRound } from 'lucide-react'
import { Link } from 'react-router-dom'
import './AiAssistantPage.css'
import { getAiBrief } from '../services/api'
import InstrumentSelector from '../components/InstrumentSelector'

type ChatMessage = {
  id: string
  role: 'assistant' | 'user'
  text: string
  timestampUtc: string
  dataMode?: string
  riskDisclosure?: string
}

const promptSuggestions = [
  'Review my risk plan',
  'Explain RSI and MACD',
  'Create a pre-trade checklist',
  'How should I check market data freshness?',
]

function createWelcomeMessage(): ChatMessage {
  return {
    id: 'welcome',
    role: 'assistant',
    text: 'I can explain trading concepts and provide educational checklists. Choose a prompt below or ask a question. I do not read your portfolio or provide personalized trade recommendations.',
    timestampUtc: new Date().toISOString(),
    dataMode: 'Guided demo',
  }
}

export default function AiAssistantPage() {
  const [symbol, setSymbol] = useState('RELIANCE')
  const [exchange, setExchange] = useState('NSE')
  const [draft, setDraft] = useState('')
  const [messages, setMessages] = useState<ChatMessage[]>([createWelcomeMessage()])
  const [error, setError] = useState('')
  const [failedPrompt, setFailedPrompt] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  async function runBrief(question = draft, isRetry = false) {
    const normalizedQuestion = question.trim()
    if (!normalizedQuestion) {
      setError('Enter a question or choose a suggested prompt.')
      return
    }

    setError('')
    if (!isRetry) {
      setMessages(current => [...current, {
        id: crypto.randomUUID(),
        role: 'user',
        text: normalizedQuestion,
        timestampUtc: new Date().toISOString(),
      }])
      setDraft('')
      setFailedPrompt('')
    }

    setIsLoading(true)
    try {
      const result = await getAiBrief(
        normalizedQuestion,
        symbol.trim().toUpperCase(),
        exchange,
      )
      setMessages(current => [...current, {
        id: crypto.randomUUID(),
        role: 'assistant',
        text: result.reply,
        timestampUtc: result.timestampUtc,
        dataMode: result.dataMode,
        riskDisclosure: result.riskDisclosure,
      }])
      setFailedPrompt('')
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'The assistant is unavailable.')
      setFailedPrompt(normalizedQuestion)
      setDraft(normalizedQuestion)
    } finally {
      setIsLoading(false)
    }
  }

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    void runBrief()
  }

  function clearConversation() {
    setMessages([createWelcomeMessage()])
    setDraft('')
    setError('')
    setFailedPrompt('')
  }

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Guided educational assistant</p>
          <h1>AI Assistant</h1>
        </div>
        <button
          className="select-button ai-clear-button"
          type="button"
          disabled={isLoading || messages.length === 1}
          onClick={clearConversation}
        >
          <Trash2 size={14} /> Clear conversation
        </button>
      </div>

      <div className="notice warning ai-assistant-notice" role="note">
        <span>
          <strong>SIMULATED ASSISTANT</strong> — responses use educational templates, not a connected AI model.
          No live quotes or personal portfolio data are used. See <Link to="/market-overview">Market Overview</Link> for provider data.
        </span>
      </div>

      <article className="panel ai-workspace">
        <div className="ai-header">
          <span><Bot size={20} /></span>
          <div><strong>TradePilot Learning Assistant</strong><small>Rule-based demo · Educational use only</small></div>
        </div>

        <div className="ai-context">
          <label>
            <span>Exchange</span>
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
          </label>
          <label className="ai-symbol-field">
            <span>Optional symbol context</span>
            <InstrumentSelector
              exchangeCode={exchange}
              value={symbol}
              onChange={setSymbol}
              disabled={isLoading}
              required={false}
              label="No symbol"
            />
          </label>
        </div>

        <div className="ai-prompts" aria-label="Suggested questions">
          {promptSuggestions.map(prompt => (
            <button
              key={prompt}
              type="button"
              className="ai-prompt-button"
              disabled={isLoading}
              onClick={() => {
                setDraft(prompt)
                setError('')
                setFailedPrompt('')
              }}
            >
              {prompt}
            </button>
          ))}
        </div>

        <div className="ai-thread" aria-live="polite" aria-busy={isLoading}>
          {messages.map(message => (
            <article className={`ai-message ${message.role}`} key={message.id}>
              <span className="ai-message-icon" aria-hidden="true">
                {message.role === 'assistant' ? <Bot size={15} /> : <UserRound size={15} />}
              </span>
              <div className="ai-message-content">
                <div className="ai-message-meta">
                  <strong>{message.role === 'assistant' ? 'TradePilot Assistant' : 'You'}</strong>
                  <time dateTime={message.timestampUtc}>
                    {new Intl.DateTimeFormat(undefined, { hour: 'numeric', minute: '2-digit' }).format(new Date(message.timestampUtc))}
                  </time>
                </div>
                <p>{message.text}</p>
                {message.dataMode && <small>{message.dataMode}</small>}
                {message.riskDisclosure && <small>{message.riskDisclosure}</small>}
              </div>
            </article>
          ))}
          {isLoading && (
            <div className="ai-thinking" role="status">
              <Bot size={15} /> Preparing an educational response…
            </div>
          )}
        </div>

        {error && (
          <div className="notice warning" role="alert">
            <span>{error}</span>
            {failedPrompt && (
              <button
                className="inline-action"
                type="button"
                disabled={isLoading}
                onClick={() => { void runBrief(failedPrompt, true) }}
              >
                <RefreshCw size={14} /> Retry
              </button>
            )}
          </div>
        )}

        <form className="ai-form" onSubmit={submit}>
          <textarea
            value={draft}
            onChange={event => setDraft(event.target.value)}
            aria-label="Ask an educational question"
            placeholder="Ask about risk, indicators, or trading concepts…"
            rows={2}
            maxLength={1000}
            disabled={isLoading}
          />
          <button type="submit" aria-label="Send question" disabled={isLoading || !draft.trim()}>
            <Send size={17} />
          </button>
        </form>
        <small className="ai-input-hint">{draft.length}/1000 · Press Send to submit. Conversation is cleared when you leave this page.</small>
      </article>
    </div>
  )
}
