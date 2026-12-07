import { Check, CreditCard } from 'lucide-react'

export default function SubscriptionPage() {
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Plan selection</p><h1>Subscription</h1></div></div><div className="notice warning"><CreditCard size={18}/><span><strong>Billing not configured.</strong> Plans below are informational only; no payment is collected.</span></div><section className="plan-grid">{[
    ['Free','₹0','5 AI requests','Basic watchlists','Risk calculator'],
    ['Pro','₹499 / month','100 AI requests','Advanced scanner','Portfolio and journal'],
  ].map(([name,price,...features])=><article className="panel plan-card-large" key={name}><p>{name}</p><h2>{price}</h2><ul>{features.map(feature=><li key={feature}><Check size={15}/>{feature}</li>)}</ul><button className="primary-button" disabled>{name==='Free'?'Current plan':'Payment integration pending'}</button></article>)}</section></div>
}
