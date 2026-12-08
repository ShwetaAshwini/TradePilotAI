import { useState } from 'react'
import { Calculator, ShieldCheck } from 'lucide-react'
import { calculateRisk, type RiskResult } from '../services/api'

type RiskForm = {
  currency: string
  direction: string
  balance: string
  riskPercentage: string
  entry: string
  stop: string
  target: string
  transactionCost: string
}

const initialForm: RiskForm = {
  currency: 'INR',
  direction: 'LONG',
  balance: '100000',
  riskPercentage: '1',
  entry: '100',
  stop: '98',
  target: '104',
  transactionCost: '0.1',
}

export default function RiskCalculatorPage() {
  const [form, setForm] = useState(initialForm)
  const [result, setResult] = useState<RiskResult | null>(null)
  const [calculatedFor, setCalculatedFor] = useState<RiskForm | null>(null)
  const [error, setError] = useState('')
  const [isLoading, setIsLoading] = useState(false)

  function updateField(field: keyof RiskForm, value: string) {
    setForm(current => ({ ...current, [field]: value }))
  }

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    const values = {
      accountBalance: Number(form.balance),
      riskPercentage: Number(form.riskPercentage),
      entryPrice: Number(form.entry),
      stopLossPrice: Number(form.stop),
      targetPrice: Number(form.target),
      transactionCostPerShare: Number(form.transactionCost),
    }

    if (Object.values(values).some(value => !Number.isFinite(value))) {
      setError('Enter valid numbers for every trade value.')
      return
    }
    if (values.accountBalance <= 0 || values.entryPrice <= 0 || values.stopLossPrice <= 0 || values.targetPrice <= 0) {
      setError('Account balance and prices must be greater than zero.')
      return
    }
    if (values.riskPercentage <= 0 || values.riskPercentage > 10) {
      setError('Risk percentage must be greater than zero and no more than 10%.')
      return
    }
    if (values.transactionCostPerShare < 0) {
      setError('Transaction cost per share cannot be negative.')
      return
    }

    setIsLoading(true)
    setResult(null)
    setCalculatedFor(null)
    try {
      const calculation = await calculateRisk({
        ...values,
        accountCurrency: form.currency,
        direction: form.direction,
      })
      setResult(calculation)
      setCalculatedFor({ ...form })
    } catch (ex) {
      setError(ex instanceof Error ? ex.message : 'Risk calculation failed.')
    } finally {
      setIsLoading(false)
    }
  }

  const resultCurrency = result?.accountCurrency ?? form.currency
  const moneyFormat = new Intl.NumberFormat(resultCurrency === 'INR' ? 'en-IN' : 'en-US', {
    style: 'currency',
    currency: resultCurrency,
    maximumFractionDigits: 2,
  })

  return (
    <div className="dashboard">
      <div className="page-heading">
        <div>
          <p className="eyebrow">Position sizing</p>
          <h1>Risk Calculator</h1>
        </div>
      </div>

      <div className="notice warning" role="note">
        <span><strong>ESTIMATE ONLY</strong> — prices and costs must use the selected currency. Gaps, slippage and execution can increase actual losses.</span>
      </div>

      <div className="tool-grid">
        <form className="panel tool-form" onSubmit={submit}>
          <div className="tool-title">
            <span><Calculator size={18} /></span>
            <div><p>Trade setup</p><h2>Calculate position size</h2></div>
          </div>
          <div className="form-grid">
            <label>
              Account currency
              <select value={form.currency} onChange={event => updateField('currency', event.target.value)} disabled={isLoading}>
                <option value="INR">INR</option>
                <option value="USD">USD</option>
              </select>
            </label>
            <label>
              Direction
              <select value={form.direction} onChange={event => updateField('direction', event.target.value)} disabled={isLoading}>
                <option value="LONG">Long</option>
                <option value="SHORT">Short</option>
              </select>
            </label>
            <label>
              Account balance
              <input
                type="number"
                min="0.01"
                step="0.01"
                value={form.balance}
                onChange={event => updateField('balance', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Risk percentage (max 10%)
              <input
                type="number"
                min="0.01"
                max="10"
                step="0.01"
                value={form.riskPercentage}
                onChange={event => updateField('riskPercentage', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Entry price
              <input
                type="number"
                min="0.01"
                step="0.01"
                value={form.entry}
                onChange={event => updateField('entry', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Stop-loss price
              <input
                type="number"
                min="0.01"
                step="0.01"
                value={form.stop}
                onChange={event => updateField('stop', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Target price
              <input
                type="number"
                min="0.01"
                step="0.01"
                value={form.target}
                onChange={event => updateField('target', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
            <label>
              Transaction cost per share, per side
              <input
                type="number"
                min="0"
                step="0.01"
                value={form.transactionCost}
                onChange={event => updateField('transactionCost', event.target.value)}
                required
                disabled={isLoading}
              />
            </label>
          </div>
          {error && <p className="form-error" role="alert">{error}</p>}
          <button className="primary-button" type="submit" disabled={isLoading}>
            {isLoading ? 'Calculating…' : 'Calculate risk'}
          </button>
        </form>

        <article className="panel result-card" aria-live="polite">
          <div className="tool-title">
            <span><ShieldCheck size={18} /></span>
            <div><p>Calculated output</p><h2>Trade risk summary</h2></div>
          </div>
          {isLoading && <div className="empty-result" role="status">Calculating position size…</div>}
          {!isLoading && result && (
            <>
              {calculatedFor && (
                <p className="calculation-criteria">
                  Last calculated: {calculatedFor.direction} · Entry {moneyFormat.format(Number(calculatedFor.entry))} ·
                  {' '}Stop {moneyFormat.format(Number(calculatedFor.stop))} ·
                  {' '}Target {moneyFormat.format(Number(calculatedFor.target))} ·
                  {' '}Risk {calculatedFor.riskPercentage}%
                </p>
              )}
              <div className="result-list">
                <div><span>Maximum risk budget</span><strong>{moneyFormat.format(result.maximumMonetaryRisk)}</strong></div>
                <div><span>Risk per share</span><strong>{moneyFormat.format(result.riskPerShare)}</strong></div>
                <div><span>Position quantity</span><strong>{new Intl.NumberFormat().format(result.positionQuantity)}</strong></div>
                <div><span>Position value</span><strong>{moneyFormat.format(result.positionValue)}</strong></div>
                <div><span>Risk / reward</span><strong>{result.riskRewardRatio.toFixed(2)} : 1</strong></div>
                <div><span>Gross profit at target</span><strong className="positive">{moneyFormat.format(result.potentialGrossProfit)}</strong></div>
                <div><span>Gross loss at stop</span><strong className="negative">{moneyFormat.format(result.potentialGrossLoss)}</strong></div>
                <div><span>Estimated round-trip costs</span><strong>{moneyFormat.format(result.estimatedTransactionCosts)}</strong></div>
                <div><span>Estimated net profit</span><strong className="positive">{moneyFormat.format(result.estimatedNetProfit)}</strong></div>
                <div><span>Estimated net loss</span><strong className="negative">{moneyFormat.format(result.estimatedNetLoss)}</strong></div>
              </div>
            </>
          )}
          {!isLoading && !result && !error && (
            <div className="empty-result" role="status">Enter a trade setup and calculate a position size.</div>
          )}
          <small>Mathematical estimate only. Actual execution can differ because of slippage, gaps, liquidity and fees.</small>
        </article>
      </div>
    </div>
  )
}
