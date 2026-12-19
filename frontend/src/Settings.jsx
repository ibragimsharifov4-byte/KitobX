import { useEffect, useState } from 'react'
import { lang } from './languages.js'

export function toast(message) {
  window.dispatchEvent(new CustomEvent('toast', { detail: message }))
}

export default function Settings() {
  const [dark, setDark] = useState(localStorage.getItem('dark') === 'true')
  const [snow, setSnow] = useState(localStorage.getItem('snow') !== 'false')
  useEffect(() => {
    document.documentElement.classList.toggle('dark', dark)
    localStorage.setItem('dark', dark)
    localStorage.setItem('snow', snow)
  }, [dark, snow])
  return <>
    <div className="settings">
      <button aria-label={{ru:'Тёмная тема',tg:'Мавзуи торик',en:'Dark mode'}[lang]} aria-pressed={dark} onClick={() => setDark(!dark)}>{dark ? '☀' : '☾'}</button>
      <button aria-label={{ru:'Снег',tg:'Барф',en:'Snow'}[lang]} aria-pressed={snow} onClick={() => setSnow(!snow)}>❄</button>
      <select aria-label="Language" value={lang} onChange={e => { localStorage.setItem('language', e.target.value); location.reload() }}>
        <option value="ru">RU</option><option value="tg">TJ</option><option value="en">EN</option>
      </select>
    </div>
    {snow && <div className="snow" aria-hidden="true"/>}
  </>
}
