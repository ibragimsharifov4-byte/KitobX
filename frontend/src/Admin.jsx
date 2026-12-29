import { X as CloseIcon } from 'lucide-react'
import { useState, useEffect, useRef } from 'react'
import { api, session } from './api.js'
import { statuses } from './Community.jsx'
import './admin.css'

const pages = ['Обзор', 'Пользователи', 'Объявления', 'Жалобы', 'Категории']
const paths = [
  'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
  'M12 8a4 4 0 1 1-8 0 4 4 0 0 1 8 0 M1 21v-2a7 5 0 0 1 14 0v2 M16 4a4 4 0 0 1 0 8M18 15q5 1 5 6',
  'M12 6Q6 3 2 5v15q4-2 10 1 6-3 10-1V5q-4-2-10 1v15',
  'M5 22V3q5-3 9 0t7 0v11q-4 3-8 0t-8 0',
  'M3 6V4h7l2 3h9v13H3z',
  'M3 7h17l-4-4m4 4-4 4M21 17H4l4-4m-4 4 4 4',
  'M21 11a9 9 0 1 0-2 7M21 4v7h-7',
  'M3 21L21 3M7 3h14v14'
]
function Icon({ i }) {
  return <svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round"><path d={paths[i]}/></svg>
}
const date = value => value ? new Date(value).toLocaleDateString('ru-RU', { timeZone: 'Asia/Dushanbe', day: 'numeric', month:'short' }) : '—'
const initials = name => name.trim().split(/\s+/).slice(0,2).map(s => s[0]).join('').toUpperCase() || '?'
const matches = (value, text) => value.toLowerCase().includes(text.toLowerCase().trim())

function Traffic({ data }) {
  const [metric, setMetric] = useState('browsers')
  const [day, setDay] = useState(29)
  const days = Array.from({ length: 30 }, (_, i) => {
    const key = new Date(Date.parse(data.today) - (29-i)*86400000).toISOString().slice(0,10)
    const item = data.daily.find(x => x.day === key)
    const value = !data.firstDay || key < data.firstDay ? null : item?.[metric] || 0
    return { key, value, label: date(key) + ' · ' + (value ?? 'нет данных') }
  })
  const max = Math.max(1, ...days.map(d => d.value || 0))
  return <section className="panel traffic">
    <div className="panel-head">
      <div><h2>Посещаемость</h2><small>{date(days[0].key)} — {date(data.today)} · Душанбе</small></div>
      <div className="switcher">
        <button aria-pressed={metric === 'browsers'} onClick={() => setMetric('browsers')}>Браузеры</button>
        <button aria-pressed={metric === 'accounts'} onClick={() => setMetric('accounts')}>Аккаунты</button>
      </div>
    </div>
    <div className="chart-label">{metric === 'accounts' ? 'Уникальные аккаунты' : 'Уникальные браузеры'} за 30 дней · <b>{data[metric]}</b> <strong>{days[day].label}</strong></div>
    <div className="plot">
      <span>{max}</span><span>0</span>
      {days.map((d,i) => <button key={d.key} aria-label={d.label} title={d.label} onMouseEnter={() => setDay(i)} onFocus={() => setDay(i)} onClick={() => setDay(i)}>
        <i className={d.value == null ? 'missing' : ''} style={{ height: d.value == null ? '100%' : Math.max(1.5, d.value / max * 100) + '%' }} />
        {[0,5,10,15,20,25,29].includes(i) && <small>{d.key.slice(-2)}</small>}
      </button>)}
    </div>
    <small>По дням · {metric === 'accounts' ? 'Один аккаунт учитывается один раз в день на всех устройствах.' : 'Повторные визиты в одном браузере за день не суммируются.'} Штриховка — нет данных.</small>
  </section>
}

function Avatar({ name, url }) {
  const [failed, setFailed] = useState(null)
  return <span className="avatar" title={name}>
    {url && failed !== url ? <img src={url} alt="" loading="lazy" onError={() => setFailed(url)} /> : initials(name || '')}
  </span>
}

function Dialog({ title, close, children }) {
  const ref = useRef(null)
  useEffect(() => { ref.current.showModal() }, [])
  return <dialog ref={ref} onCancel={close}>
    <button className="modal-close" aria-label="Закрыть" onClick={close}><CloseIcon size={20} strokeWidth={3} aria-hidden="true" /></button>
    <h2>{title}</h2>{children}
  </dialog>
}

function Directory({ entries, busy, run }) {
  const [section, setSection] = useState('categories')
  const [search, setSearch] = useState('')
  const [editing, setEditing] = useState(null)
  const [value, setValue] = useState('')
  const names = { categories:'Категории', genres:'Жанры', authors:'Авторы' }
  const label = x => x.name || x.fullName || ''
  const cancel = () => { setEditing(null); setValue('') }
  const submit = async e => {
    e.preventDefault()
    const name = value.trim()
    if (!name) return
    const body = section === 'authors' ? { fullName:name, biography:editing?.biography || '' } : { name, description:editing?.description || '' }
    if (entries[section].some(x => x.id !== editing?.id && label(x).trim().toLowerCase() === name.toLowerCase())) { alert('Такое название уже есть'); return }
    if (await run(section + (editing ? '/' + editing.id : ''), body, editing ? 'PUT' : 'POST', 'Сохранено')) cancel()
  }
  return <section className="panel">
    <div className="switcher">{Object.keys(names).map(key => <button key={key} aria-pressed={section === key} onClick={() => { cancel(); setSearch(''); setSection(key) }}>{names[key]}</button>)}</div>
    <form className="new-name" onSubmit={submit}>
      <input placeholder={section === 'authors' ? 'Имя автора' : 'Название'} required maxLength="80" value={value} onChange={e => setValue(e.target.value)} />
      <button className="solid" disabled={busy || !value.trim()}>{editing ? 'Сохранить' : 'Добавить'}</button>
      {editing && <button type="button" onClick={cancel}>Отмена</button>}
    </form>
    <input type="search" placeholder="Поиск в списке" value={search} onChange={e => setSearch(e.target.value)}/>
    {entries[section].filter(x => matches(label(x), search)).map(x => <div className="admin-line" key={x.id}>
      <b>{label(x)}</b>
      <button onClick={() => { setEditing(x); setValue(label(x)); window.scrollTo(0,0) }}>Изменить</button>
      {section === 'categories' && <button className="danger" disabled={busy || x.used > 0} title={x.used ? 'В категории есть книги' : 'Удалить пустую категорию'} onClick={async () => {
        if (confirm('Удалить пустую категорию «' + x.name + '»?') && await run('categories/' + x.id, null, 'DELETE', 'Категория удалена')) cancel()
      }}>{x.used ? 'Книг: ' + x.used : 'Удалить'}</button>}
    </div>)}
  </section>
}

export default function Admin({ me, ads, books, categories, reload, logout, error }) {
  const [page, setPage] = useState(0)
  const [number, setNumber] = useState(1)
  const [data, setData] = useState(null)
  const [search, setSearch] = useState('')
  const [selected, setSelected] = useState(null)
  const [warning, setWarning] = useState('')
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState('')
  const [failure, setFailure] = useState('')
  const [genres, setGenres] = useState([])
  const [authors, setAuthors] = useState([])
  const [dark, setDark] = useState(localStorage.getItem('dark') === 'true')
  const dashboard = 'community/admin/page?pageNumber=' + number + '&search=' + encodeURIComponent(page === 1 ? search : '')
  const load = async () => {
    const [stats, genres, authors] = await Promise.all([api(dashboard), api('genres'), api('authors')])
    setData(stats)
    setGenres(genres)
    setAuthors(authors)
  }
  const refresh = async () => {
    setFailure('')
    setBusy(true)
    try { await Promise.all([load(), reload()]) }
    catch (e) { setFailure(e.message) }
    finally { setBusy(false) }
  }
  useEffect(() => {
    document.title = 'KitobX · Управление'
    const request = new AbortController()
    const delay = setTimeout(() => api(dashboard, null, 'GET', request.signal).then(setData).catch(e => {
      if (!request.signal.aborted) setFailure(e.message)
    }), 260)
    const timer = setInterval(() => {
      if (!document.hidden) api(dashboard).then(setData).catch(() => setFailure('Не удалось обновить статистику'))
    }, 60000)
    return () => { request.abort(); clearTimeout(delay); clearInterval(timer) }
  }, [dashboard])
  useEffect(() => {
    api('genres').then(setGenres).catch(e => setFailure(e.message))
    api('authors').then(setAuthors).catch(e => setFailure(e.message))
  }, [])
  useEffect(() => {
    document.documentElement.classList.toggle('dark', dark)
    localStorage.setItem('dark', dark)
  }, [dark])
  const go = i => {
    setNumber(1)
    setPage(i)
    setSearch('')
    setMessage('')
    setSelected(null)
    setFailure('')
    window.scrollTo(0,0)
  }
  const run = async (url, body = {}, method = 'POST', success = 'Готово') => {
    if (busy) return false
    setFailure('')
    setMessage('')
    setBusy(true)
    try {
      const result = await api(url, body, method)
      if (result === false) throw Error('Данные уже изменились. Обнови список.')
      setMessage(success)
      await refresh()
      return true
    } catch (e) { setFailure(e.message); return false }
    finally { setBusy(false) }
  }
  const select = id => { setSelected(id); setWarning(''); setMessage(''); setFailure('') }
  const person = data?.users.find(u => u.id === selected) || data?.reports.find(r => r.userId === selected)?.profile
  const count = page === 1 ? data?.userPages : data?.reportPages
  const pager = count > 1 && <div className="actions">
    <button disabled={number <= 1} onClick={() => setNumber(number-1)}>Назад</button>
    <span>{number} / {count}</span>
    <button disabled={number >= count} onClick={() => setNumber(number+1)}>Далее</button>
  </div>
  const myId = session()?.id
  const admin = data?.users.find(u => u.id === myId)
  const avatarOf = user => user?.avatarUrl ?? (user?.id === myId ? me.avatarUrl : null)
  const reports = data?.pendingReports
  const users = data?.users.filter(u => matches(u.fullName,search)) || []
  const listings = [...ads].sort((a,b) => b.id-a.id).filter(a => matches(a.title + ' ' + a.city,search))
  const entries = { categories:categories.map(c => ({ ...c, used: books.filter(b => b.categoryId === c.id).length })), genres, authors }
  const feedback = <>{(failure || error) && <p role="alert">{failure || error}</p>}{message && <p role="status">{message}</p>}</>
  const showAd = a => <div key={a.id} className="admin-line">
    {a.photoUrl && <img alt="" src={a.photoUrl}/>}
    <div className="grow"><a href={'/?ad=' + a.id} target="_blank" rel="noreferrer">{a.title} ↗</a>
      <small>{a.city} · {date(a.createdAt)}</small>
    </div>
    <span className={'tag ' + (a.status ? 'neutral' : '')}>{statuses[a.status]}</span>
    {page === 2 && a.status < 2 && <button disabled={busy} className="danger" onClick={() => {
      if (confirm('Снять с публикации «' + a.title + '»?')) run('community/admin/close/' + a.id, {}, 'POST', 'Снято с публикации')
    }}>Снять</button>}
  </div>
  return <div className="console">
    <aside>
      <a className="wordmark" href="/"><Icon i={2}/>KitobX <small>ADMIN</small></a>
      <nav>{pages.map((p,i) => <button key={p} aria-current={page === i ? 'page' : undefined} onClick={() => go(i)}>
        <Icon i={i}/>{p}{i === 3 && reports > 0 && <em>{reports}</em>}
      </button>)}</nav>
      <a className="back-site" href="/"><Icon i={7}/> На сайт</a>
    </aside>
    <main>
      <header>
        <h1>{pages[page]}</h1>
        <button title="Обновить" aria-label="Обновить" disabled={busy} onClick={refresh}><Icon i={6}/></button>
        <button aria-label="Тёмная тема" aria-pressed={dark} onClick={() => setDark(!dark)}>{dark ? '☀' : '☾'}</button>
        <Avatar name={me.name} url={admin ? avatarOf(admin) : me.avatarUrl} />
        <button onClick={() => { logout(); location.assign('/') }}>Выйти</button>
      </header>
      {!person && feedback}
      {!data && !failure && <p>Загружаем статистику…</p>}
      {data && page === 0 && <>
        <details className="panel"><summary>Журнал действий · Обработано событий {data.eventCount}</summary>
          {data.audit?.map((row,i)=><p key={i}>{date(row.created)} · {row.action} · {row.target} · {row.actor}</p>)}
        </details>
        <div className="metrics">{[
          ['Пользователи', data.usersCount, 'Всего аккаунтов', 1],
          ['Объявления', data.listings, 'Активных · ' + data.active + ' · Броней · ' + (data.holds ?? 0), 2],
          ['Обмены', data.exchanges, 'Подтверждено обеими сторонами', 5],
          ['Жалобы', reports, 'Ждут решения', 3]
        ].map(([label,value,hint,i]) => <div key={label}>
          <span><Icon i={i}/></span>{label}<strong>{value}</strong><small>{hint}</small>
        </div>)}</div>
        <Traffic data={data}/>
        <section className="panel">
          <div className="panel-head"><h2>Последние объявления</h2><button onClick={() => go(2)}>Все объявления ↗</button></div>
          {listings.slice(0,5).map(showAd)}
          {!listings.length && <p>Объявлений пока нет.</p>}
        </section>
      </>}
      {data && page === 1 && <section className="panel">
        <input type="search" placeholder="Поиск по имени или фамилии" value={search} onChange={e => {setNumber(1); setSearch(e.target.value)}}/>
        <small>Найдено · {data.filteredCount}</small>
        {users.map(u => <button key={u.id} className="admin-line" onClick={() => select(u.id)}>
          <Avatar name={u.fullName} url={avatarOf(u)} />
          <span className="grow">{u.fullName}<small>{u.city || 'Город не указан'} · Объявлений: {u.listings}</small></span>
          <span className={'tag ' + (u.locked ? 'blocked' : '')}>{u.admin ? 'Администратор' : u.locked ? 'Заблокирован' : 'Активен'}</span> ›
        </button>)}
        {pager}
        {!users.length && <p>Никого не нашли. Попробуй часть имени.</p>}
      </section>}
      {data && page === 2 && <section className="panel">
        <input type="search" placeholder="Книга или город" value={search} onChange={e => setSearch(e.target.value)}/>
        {listings.map(showAd)}
        {!listings.length && <p>Объявлений не найдено.</p>}
      </section>}
      {data && page === 3 && <section className="panel">
        {pager}
        {!data.reports.length && <p>Жалоб пока нет.</p>}
        {data.reports.map(r => <div className="admin-line" key={r.id}>
          <div className="grow"><a href={'/?ad=' + r.bookListingId} target="_blank" rel="noreferrer">{r.title} ↗</a>
            <small>От {r.reporter} · {date(r.createdAt)}</small><p>{r.comment}</p>
            <button onClick={() => select(r.userId)}>Владелец · {r.owner}</button>
          </div>
          {r.status ? <span className="tag">Рассмотрено</span> : <button disabled={busy} className="solid" onClick={() => run('community/admin/reports/' + r.id)}>Рассмотрено</button>}
        </div>)}
      </section>}
      {data && page === 4 && <Directory entries={entries} busy={busy} run={run}/>}
      {person && <Dialog title={<span className="admin-person"><Avatar name={person.fullName} url={avatarOf(person)} />{person.fullName}</span>} close={() => select(null)}>
        <small>{person.city || 'Город не указан'} · Последняя активность: {date(person.lastSeen)}</small>
        <p>{person.admin ? 'Администратор' : person.locked ? 'Заблокирован до ' + new Date(person.lockoutEnd).toLocaleDateString('ru-RU') : 'Активный аккаунт'}</p>
        {feedback}
        {!person.admin && <>
          <form className="warning-form" onSubmit={async e => {
            e.preventDefault()
            if (await run('community/admin/users/' + person.id + '/warn', { text:warning.trim() }, 'POST', 'Предупреждение добавлено в уведомления пользователя')) setWarning('')
          }}>
            <label>Предупреждение<textarea value={warning} required maxLength={500} placeholder="Что нарушено и как это исправить" onChange={e => setWarning(e.target.value)}/></label>
            <button className="solid" disabled={busy || !warning.trim()}>Отправить предупреждение</button>
          </form>
          <button className="danger" disabled={busy} onClick={() => {
            const action = person.locked ? 'Разблокировать' : 'Заблокировать на год'
            if (confirm(action + ' — ' + person.fullName + '?')) run('community/admin/users/' + person.id + '/' + !person.locked, {}, 'POST', 'Доступ изменён')
          }}>{person.locked ? 'Разблокировать' : 'Заблокировать на год'}</button>
        </>}
        <h3>Объявления · {person.listings}</h3>
        {ads.filter(a => a.userId === person.id).map(showAd)}
      </Dialog>}
    </main>
  </div>
}

