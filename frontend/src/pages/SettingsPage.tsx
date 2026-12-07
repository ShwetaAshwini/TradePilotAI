import { useState } from 'react'
import { Settings } from 'lucide-react'

export default function SettingsPage() {
  const [timezone,setTimezone]=useState(localStorage.getItem('tradepilot_timezone')||'Asia/Kolkata')
  const [currency,setCurrency]=useState(localStorage.getItem('tradepilot_currency')||'INR')
  const [saved,setSaved]=useState(false)
  function save(e:React.FormEvent) {
    e.preventDefault()
    localStorage.setItem('tradepilot_timezone',timezone)
    localStorage.setItem('tradepilot_currency',currency)
    setSaved(true)
  }
  return <div className="dashboard"><div className="page-heading"><div><p className="eyebrow">Application preferences</p><h1>Settings</h1></div></div><form className="panel tool-form settings-form" onSubmit={save}><div className="tool-title"><span><Settings size={18}/></span><div><p>Local preferences</p><h2>Regional settings</h2></div></div><div className="form-grid"><label>Timezone<select value={timezone} onChange={e=>setTimezone(e.target.value)}><option>Asia/Kolkata</option><option>America/New_York</option><option>UTC</option></select></label><label>Account currency<select value={currency} onChange={e=>setCurrency(e.target.value)}><option>INR</option><option>USD</option></select></label></div>{saved&&<p className="positive">Preferences saved on this device.</p>}<button className="primary-button">Save settings</button></form></div>
}
