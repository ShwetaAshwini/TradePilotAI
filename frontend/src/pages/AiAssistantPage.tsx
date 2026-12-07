import { useState } from 'react'
import { Bot, Send } from 'lucide-react'
import { getAiBrief } from '../services/api'

export default function AiAssistantPage() {
  const [symbol,setSymbol]=useState('RELIANCE')
  const [message,setMessage]=useState('Analyze my risk outlook')
  const [reply,setReply]=useState('')
  const [disclosure,setDisclosure]=useState('')
  const [error,setError]=useState('')

  async function submit(e:React.FormEvent) {
    e.preventDefault()
    setError('')
    try { const result=await getAiBrief(message,symbol); setReply(result.reply); setDisclosure(result.riskDisclosure) }
    catch(ex){ setError(ex instanceof Error?ex.message:'AI brief unavailable') }
  }
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Structured educational assistant</p><h1>AI Assistant</h1></div></div><article className="panel ai-workspace"><div className="ai-header"><span><Bot size={20}/></span><div><strong>TradePilot AI Brief</strong><small>Mock provider · No live model connection</small></div></div><div className="ai-response">{reply||'Ask for a structured market, risk or learning brief.'}{disclosure&&<small>{disclosure}</small>}</div>{error&&<p className="form-error">{error}</p>}<form className="ai-form" onSubmit={submit}><input value={symbol} onChange={e=>setSymbol(e.target.value)} aria-label="Symbol"/><input value={message} onChange={e=>setMessage(e.target.value)} aria-label="Message" required/><button aria-label="Send"><Send size={17}/></button></form></article></div>
}
