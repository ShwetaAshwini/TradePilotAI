import { GraduationCap, CheckCircle2 } from 'lucide-react'

const courses=[
  ['Position Sizing','Learn risk-per-trade calculations and position quantity controls.','Beginner'],
  ['Candlestick Structure','Understand common patterns without using them as guaranteed signals.','Beginner'],
  ['Risk/Reward','Compare expected reward with maximum planned loss.','Intermediate'],
  ['Portfolio Diversification','Study concentration, sector and asset allocation fundamentals.','Intermediate'],
]

export default function LearningPage() {
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Education center</p><h1>Learning Center</h1></div></div><section className="learning-grid">{courses.map(([title,summary,level])=><article className="panel learning-card" key={title}><div className="news-icon"><GraduationCap size={18}/></div><small>{level}</small><h2>{title}</h2><p>{summary}</p><button className="text-button"><CheckCircle2 size={15}/> Start lesson</button></article>)}</section></div>
}
