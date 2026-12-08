import { useQuery } from '@tanstack/react-query'
import { RefreshCw } from 'lucide-react'
import { searchInstruments } from '../services/api'

type Props = {
  exchangeCode: string
  value: string
  onChange: (symbol: string) => void
  disabled?: boolean
  label?: string
  required?: boolean
}

export default function InstrumentSelector({
  exchangeCode,
  value,
  onChange,
  disabled = false,
  label = 'Select a listed stock',
  required = true,
}: Props) {
  const query = useQuery({
    queryKey: ['instruments', 'selector', exchangeCode],
    queryFn: () => searchInstruments('', exchangeCode),
    retry: false,
    staleTime: 5 * 60 * 1000,
  })

  return (
    <>
      <select
        value={value}
        onChange={event => onChange(event.target.value)}
        disabled={disabled || query.isPending || query.isError}
        required={required}
      >
        <option value="">
          {query.isPending ? 'Loading stock symbols…' : query.isError ? 'Stock symbols unavailable' : label}
        </option>
        {query.data?.map(instrument => (
          <option key={instrument.id} value={instrument.symbol}>
            {instrument.symbol} — {instrument.name}
          </option>
        ))}
      </select>
      {query.isError && (
        <span className="selector-error" role="alert">
          Could not load symbols.
          <button type="button" disabled={query.isFetching} onClick={() => { void query.refetch() }}>
            <RefreshCw size={12} /> Retry
          </button>
        </span>
      )}
    </>
  )
}
