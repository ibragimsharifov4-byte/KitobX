import '@fontsource-variable/inter/wght.css'
import { MapPin, Tag, Repeat } from 'lucide-react'
import { Recovery } from './Access.jsx'
import { createPortal } from 'react-dom'
import { t } from './languages.js'
import Admin from './Admin.jsx'
import { Account, statuses } from './Community.jsx'
import { Photos, BookFields } from './BookFields.jsx'
import Settings, { toast } from './Settings.jsx'
import { useEffect, useMemo, useRef, useState } from 'react'
import { api, session } from './api.js'
import { Chat, ChatList, userId } from './Chat.jsx'
import Notifications from './Notifications.jsx'
import AdView from './AdView.jsx'

const adminPage = location.pathname.replace(/\/$/, '') === '/admin'

const regions = {
  'Душанбе': ['Душанбе'],
  'Согдийская область': ['Худжанд', 'Истаравшан', 'Исфара', 'Канибадам', 'Пенджикент', 'Гулистон', 'Бустон', 'Истиклол'],
  'Хатлонская область': ['Бохтар', 'Куляб', 'Левакант', 'Нурек', 'Дангара', 'Яван'],
  'ГБАО': ['Хорог', 'Мургаб', 'Рушан', 'Ишкашим'],
  'Районы республиканского подчинения': ['Вахдат', 'Гиссар', 'Турсунзаде', 'Рогун', 'Рудаки', 'Раштский район'],
}
const cityOptions = Object.entries(regions).map(([region, cities]) => <optgroup key={region} label={region}>{cities.map(c => <option key={c}>{c}</option>)}</optgroup>)
const priceText = ad => ad.type === 2 ? t("Бесплатно") : ad.type === 1 ? t("Обмен") : `${ad.price ?? 0} ${t("сомони")}${ad.type === 3 ? ' ' + t("или обмен") : ''}`

const listingTypes = [t("Продажа"), t("Обмен"), t("Даром"), t("Продажа и обмен")]
const cardConditions = [t("Новое"), t("Хорошее состояние"), t("Есть следы использования"), t("Повреждена")]
const conditions = [t("Новая"), t("Хорошее"), t("Читал(а), есть следы использования"), t("Повреждена")]
const palette = ['#315c50', '#b56b45', '#52658b', '#80614c', '#6f7650', '#875b70']

function AlertDialog(props) {
  return createPortal(<Modal {...props} />, document.body)
}

function Icon({ path }) {
  return <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true"><path d={path} /></svg>
}

function Modal({ onClose, full, wide, children }) {
  const ref = useRef(null)
  useEffect(() => {
    const dialog = ref.current
    if (!dialog) return
    dialog.showModal()
    const closeOnEscape = e => { if (e.target === dialog) onClose() }
    dialog.addEventListener('cancel', closeOnEscape)
    return () => dialog.removeEventListener('cancel', closeOnEscape)
  }, [])
  return <dialog ref={ref} className={wide ? 'screen full wide' : full ? 'screen full' : 'screen'}>
    <button className="modal-close" type="button" onClick={onClose} aria-label={t("Закрыть")}>×</button>
    {children}
  </dialog>
}

function Form({ button, onSubmit, children }) {
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const submit = async e => {
    e.preventDefault()
    setError('')
    setBusy(true)
    try { await onSubmit(Object.fromEntries(new FormData(e.currentTarget))) }
    catch (err) { setError(t(err.message) || t("Не удалось выполнить запрос")) }
    finally { setBusy(false) }
  }
  return <form onSubmit={submit} className="form-stack">
    {children}
    {error && <p className="form-error" role="alert">{error}</p>}
    <button className="button button-primary submit-button" disabled={busy}>{busy ? t("Подождите…") : button}</button>
  </form>
}

function BookCover({ book, index = 0 }) {
  const [failed, setFailed] = useState(false)
  return <span className="book-cover" style={{ '--cover': palette[index % palette.length] }}>
    {book.coverUrl && !failed ?
      <img src={book.coverUrl} alt={book.title} loading="lazy" onError={() => setFailed(true)} /> :
      <><span className="cover-mark">KITOBX</span><strong>{book.title}</strong><small>{book.author || '✦'}</small></>}
  </span>
}

function Garland() {
  return <div className="garland" aria-hidden="true">
    {[0, 1, 2, 3, 4, 5].map(i => <svg key={i} viewBox="0 0 200 48">
      <path d="M0 0Q100 54 200 0" stroke="#413658" strokeWidth="2" fill="none" />
      {[20, 60, 100, 140, 180].map((x, j) =>
        <g key={x} transform={`translate(${x} ${.0027*x*(200-x)}) rotate(${(100-x)/4})`}>
          <rect x="-3" width="6" height="7" rx="1" fill="#413658"/>
          <ellipse cy="12" rx="5" ry="7" fill={['#ed4252','#fff399','#39aa93','#ffad39','#9570ed'][(i+j)%5]} />
        </g>)}
    </svg>)}
  </div>
}

export default function App() {
  const [token, setToken] = useState(() => session()?.token)
  const [catalog, setBooks] = useState([])
  const [categories, setCategories] = useState([])
  const [genres, setGenres] = useState([])
  const [bookId, setBookId] = useState('')
  const [photos, setPhotos] = useState([])
  const [me, setMe] = useState(null)
  const [items, setItems] = useState([])
  const [activity, setActivity] = useState(null)
  const [accountError, setAccountError] = useState('')
  const [more, setMore] = useState({})
  useEffect(() => {
    if (adminPage) return
    let lastDay = ''
    const visit = async () => {
      const day = new Date(Date.now() + 5 * 3600000).toISOString().slice(0, 10)
      if (document.hidden || day === lastDay) return
      try {
        await api('community/visit', {})
        lastDay = day
      } catch { /* Повторим при следующей проверке. */ }
    }
    visit()
    const timer = setInterval(visit, 60000)
    document.addEventListener('visibilitychange', visit)
    return () => {
      clearInterval(timer)
      document.removeEventListener('visibilitychange', visit)
    }
  }, [token])

  const [toastText, setToastText] = useState('')
  const [images, setImages] = useState([])
  const [ads, setAds] = useState([])
  const [filter, setFilter] = useState({ Title: '', CategoryId: '' })
  const [adFilter, setAdFilter] = useState({ City: '', Type: '' })
  const [modal, setModal] = useState(() => adminPage && !session() ? 'login' : null)
  useEffect(() => {
    const openReset = () => {
      if (!location.hash.startsWith('#reset=')) return
      const hash = new URLSearchParams(location.hash.slice(1))
      history.replaceState(null, '', location.pathname)
      setSharedId(null)
      setModal({ kind: 'reset', userId: hash.get('reset'), code: hash.get('code') || '' })
    }
    openReset()
    window.addEventListener('hashchange', openReset)
    return () => window.removeEventListener('hashchange', openReset)
  }, [])
  const [apiError, setApiError] = useState('')
  const [mobileMenu, setMobileMenu] = useState(false)
  const [inListings, setInListings] = useState(false)
  useEffect(() => {
    const scroll = () => {
      const listings = document.getElementById('listings')
      setInListings(!!listings && listings.getBoundingClientRect().top < 140)
    }
    scroll()
    window.addEventListener('scroll', scroll)
    return () => window.removeEventListener('scroll', scroll)
  }, [])
  useEffect(() => {
    if (!mobileMenu) return
    const escape = e => { if (e.key === 'Escape') setMobileMenu(false) }
    window.addEventListener('keydown', escape)
    return () => window.removeEventListener('keydown', escape)
  }, [mobileMenu])

  const [adError, setAdError] = useState('')
  const [loading, setLoading] = useState(true)
  const [authors, setAuthors] = useState({})
  const [sharedId, setSharedId] = useState(() => Number(new URLSearchParams(location.search).get('ad')))
  const loadAds = async () => {
    try {
      setAds(await api('booklistings') || [])
      setAdError('')
    } catch { setAdError(t("Не удалось загрузить объявления.")) }
  }
  const loadBooks = async () => {
    try {
      setBooks(await api('books') || [])
      setApiError('')
    } catch { setApiError(t("Не удалось загрузить каталог.")) }
  }
  const loadImages = () => api('bookimages').then(data => setImages(data || [])).catch(() => {})
  const photoOf = ad => images.find(i => i.bookListingId === ad.id)?.url || ad.photoUrl
  const reload = async () => {
    if (!token) return
    try {
      const [profile, deals] = await Promise.all([api('community/me'), api('handovers')])
      if (session()?.token !== token) return
      setMe(profile)
      setItems(deals)
      setAccountError('')
    } catch { setAccountError(t("Не удалось обновить профиль")) }
  }
  const refresh = async () => {
    if (!token) return
    try {
      const data = await api('community/activity')
      if (session()?.token === token) setActivity(data)
    } catch { setActivity({ error: true }) }
  }
  useEffect(() => {
    setMe(null)
    setActivity(null)
    setItems([])
    setAccountError('')
    if (!token) return
    reload()
    refresh()
    const timer = setInterval(refresh, 10000)
    return () => clearInterval(timer)
  }, [token])
  useEffect(() => {
    let timer
    const show = e => {
      setToastText(e.detail)
      clearTimeout(timer)
      timer = setTimeout(() => setToastText(''), 4200)
    }
    window.addEventListener('toast', show)
    return () => { clearTimeout(timer); window.removeEventListener('toast', show) }
  }, [])
  const account = (tab = 0) => {
    if (!token) return setModal('login')
    reload()
    loadAds()
    loadBooks()
    loadImages()
    setModal({ kind: 'account', tab })
  }
  const openChat = async ad => {
    if (!token) return setModal('login')
    try {
      const all = await api('conversationparticipants')
      const mine = new Set(all.filter(p => p.userId === userId()).map(p => p.conversationId))
      let id = all.find(p => p.userId === ad.userId && mine.has(p.conversationId))?.conversationId
      if (!id) {
        id = await api('conversations', { title: ad.title })
        await api('conversationparticipants', { conversationId: id, userId: ad.userId })
      }
      refresh()
      setModal({ kind: 'chat', id, title: ad.title })
    } catch (e) { toast(e.message) }
  }

  useEffect(() => {
    Promise.all([loadBooks(), loadAds()]).finally(() => setLoading(false))
    loadImages()
    api('categories').then(data => setCategories(data || [])).catch(() => {})
    api('genres').then(data => setGenres(data || [])).catch(() => {})
    Promise.all([api('authors'), api('bookauthors')]).then(([names, links]) => {
      const byId = new Map(names.map(a => [a.id, a.fullName]))
      const result = {}
      for (const link of links) {
        const name = byId.get(link.authorId)
        if (name) result[link.bookId] = [result[link.bookId], name].filter(Boolean).join(', ')
      }
      setAuthors(result)
    }).catch(() => {})
  }, [])

  useEffect(() => {
    const sync = () => {
      const next = session()?.token
      if (next !== token) {
        setToken(next)
        setModal(current => current?.kind === 'reset' || current === 'forgot' ? current : null)
        setBookId('')
        setPhotos([])
      }
    }
    window.addEventListener('logout', sync)
    window.addEventListener('storage', sync)
    const timer = token && setTimeout(sync, Math.max(0, (session()?.expires || 0) - Date.now() + 50))
    return () => {
      clearTimeout(timer)
      window.removeEventListener('logout', sync)
      window.removeEventListener('storage', sync)
    }
  }, [token])

  const books = useMemo(() => catalog.map(book => ({ ...book, author: authors[book.id] || book.authorName || book.author })), [catalog, authors])
  const bookById = useMemo(() => new Map(books.map(book => [book.id, book])), [books])
  const listings = ads.map(ad => {
    const book = bookById.get(ad.bookId)
    return { ...ad, title: ad.title || book?.title || t("Книга №") + ad.bookId, author: book?.author, photoUrl: photoOf(ad), note: book?.description }
  })
  const openAd = (ad, offered) => {
    if (ad) setModal({ kind: 'ad', ad: { ...ad, offered } })
    else toast(t("Обнови список объявлений"))
  }
  const search = filter.Title.trim().toLowerCase()
  const visibleAds = ads.filter(ad => {
    const book = bookById.get(ad.bookId)
    const text = [ad.title || book?.title, ad.author || book?.author].join(' ').toLowerCase()
    return ad.status <= 1 && text.includes(search) &&
      (!more.min || ad.price >= Number(more.min)) &&
      (!more.max || ad.price <= Number(more.max)) &&
      (!more.condition || String(ad.condition) === more.condition) &&
      (!more.language || book?.language === more.language) &&
      (!more.district || ad.district?.toLowerCase().includes(more.district.trim().toLowerCase())) &&
      (!filter.CategoryId || String(book?.categoryId) === filter.CategoryId) &&
      (!adFilter.City || ad.city === adFilter.City) &&
      (adFilter.Type === '' || ad.type === Number(adFilter.Type))
  })

  const close = () => {
    if (adminPage && !session()) return location.replace('/')
    setModal(null)
    setBookId('')
    setPhotos([])
    if (sharedId) {
      setSharedId(null)
      history.replaceState(null, '', location.pathname + '#listings')
    }
  }
  const logout = () => { localStorage.removeItem('token'); setToken(null) }
  const login = async data => {
    if (modal === 'register') await api('auth/register', data)
    const result = await api('auth/login', data)
    const accessToken = typeof result === 'string' ? result : result?.token || result?.accessToken
    if (!accessToken) throw new Error(t("Сервер не вернул токен авторизации"))
    localStorage.setItem('token', accessToken)
    setToken(accessToken)
    close()
  }
  const publish = async data => {
    if (!token) throw new Error(t("Сначала войди в аккаунт"))
    const cover = images.find(i => ads.some(a => a.bookId === Number(data.bookId) && a.id === i.bookListingId && (i.url.startsWith('/uploads/978') || i.url.startsWith('https://books.google.'))))?.url
    if (!photos.length && !cover) throw new Error(t("Сначала добавь фото книги"))
    let id = data.bookId
    if (!id) {
      id = await api('books', {
        title: data.title.trim(), description: data.description, language: data.language, year: Number(data.year), authorName: data.author,
        categoryId: Number(data.categoryId), genreId: Number(data.genreId),
      })
      setBookId(String(id))
      await loadBooks()
    }
    const listingId = await api('booklistings', {
      bookId: Number(id), type: Number(data.type), condition: Number(data.condition),
      price: Number(data.price || 0), city: data.city.trim(), district: data.district.trim(), phone: data.phone.trim(), whatsApp: data.whatsApp.trim(), status: 0,
    })
    try {
      if (!photos.length && cover) await api('bookimages', { bookListingId: listingId, url: cover })
      for (const photo of photos) {
        const form = new FormData()
        form.append('bookListingId', listingId)
        form.append('file', photo)
        await api('bookimages/upload', form)
      }
    } catch { toast(t("Объявление опубликовано, но не все фото загружены")) }
    await Promise.all([loadAds(), loadImages(), reload()])
    close()
  }
  const updateFilter = (set, key) => event => set(current => ({ ...current, [key]: event.target.value }))
  const shared = ads.find(ad => ad.id === sharedId)
  const selectedAd = modal?.kind === 'ad' ? modal.ad : !modal && shared ?
    { ...shared, note: bookById.get(shared.bookId)?.description, title: bookById.get(shared.bookId)?.title || t("Книга №") + shared.bookId } : null

  if (adminPage && token && !modal) {
    if (me?.admin) return <Admin ads={listings} books={books} categories={categories} me={me}
      logout={logout} error={adError || apiError}
      reload={() => Promise.all([loadAds(), loadBooks(), loadImages(), api('categories').then(setCategories)])}/>
    return <main className="notice"><h2>{accountError || (me ? 'Доступ только для администраторов' : 'Проверяем доступ…')}</h2>
      <a className="button button-primary" href="/">На сайт</a>
      {accountError && <button onClick={reload}>Повторить</button>}
    </main>
  }

  return <div className="reader-layout" id="top">
    {mobileMenu && <button className="menu-shade" aria-label={t("Закрыть")} onClick={() => setMobileMenu(false)} />}
    <aside className={mobileMenu ? 'reader-menu expanded' : 'reader-menu'} id="reader-menu">
      <div className="reader-logo" onClick={() => setMobileMenu(false)}>
        <a href="#top" className="brand" aria-label={t("KitobX — главная")}><svg className="hat" viewBox="0 0 50 35" aria-hidden="true"><path d="M5 25Q12 -8 32 4Q42 8 44 21L29 14L34 27Z" fill="#ec3446" stroke="#392638" strokeWidth="1.6"/><g fill="white" stroke="#392638" strokeWidth="1.5"><rect x="2" y="21" width="36" height="10" rx="5"/><circle cx="44" cy="22" r="5"/></g></svg><svg width="37" height="36" viewBox="0 0 40 36" fill="currentColor"><path d="M1 4Q11 2 19 10V34Q11 26 1 28ZM39 4Q29 2 21 10V34Q29 26 39 28Z"/><path fill="#9972fc" d="M23 7L31 0V18L23 24Z"/></svg>KitobX</a>
        <button className="menu-toggle" aria-label={t("Закрыть")}>×</button>
      </div>
      <nav onClick={() => setMobileMenu(false)}>
        <a href="#top" aria-current={!inListings ? 'page' : undefined}><Icon path="M3 10l9-8 9 8v11h-6v-7H9v7H3z" />{t("Главная")}</a>
        <a href="#listings" aria-current={inListings ? 'page' : undefined}><Icon path="M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z" />{t("Объявления")}</a>
        <button className="publish" onClick={() => setModal(token ? 'add' : 'login')}>{t("＋ Разместить книгу")}</button>
        <hr />
        <button onClick={() => account()}><Icon path="M16 7a4 4 0 1 1-8 0 4 4 0 1 1 8 0 M4 21a8 7 0 0 1 16 0" />{t("Профиль")}</button>
        <button onClick={() => account(1)}><Icon path="M5 19V5q0-2 2-2h12v18H7a2 2 0 0 1 0-4h12 M9 3v14" />{t("Мои книги")}</button>
        <button onClick={() => account(2)}><Icon path="M12 21L3 12C-2 5 7 0 12 6C17 0 26 5 21 12Z" />{t("Избранное")}</button>
        <button onClick={() => account(3)}><Icon path="M6 3h12v18l-6-5-6 5z" />{t("Хочу прочитать")}</button>
        <button onClick={() => account(4)}><Icon path="M3 7h18l-4-4 M21 17H3l4 4" />{t("Передачи")}</button>
        <hr />
        <button onClick={() => { if (token) refresh(); setModal(token ? 'chats' : 'login') }}><Icon path="M3 4h18v13H9l-6 4z M7 9h10 M7 13h6" />{t("Чаты")}</button>
        {token && <Notifications key={token} activity={activity} refresh={refresh} open={modal === 'notifications'} Modal={AlertDialog} onClose={close}
        onOpen={() => { setMobileMenu(false); setModal('notifications') }} onChat={setModal} />}
        {me?.admin && <a href="/admin"><Icon path="M12 2l9 4v5q0 7-9 11-9-4-9-11V6z M8 12l3 3 5-6" />{t("Управление")}</a>}
      </nav>
    </aside>
    <div className="app-shell">
    {toastText && createPortal(<div role="status" className="toast">{toastText}</div>, document.querySelector('dialog[open]') || document.body)}
    <header className="site-header">
      <button className="menu-toggle" onClick={() => setMobileMenu(true)} aria-label={t("Открыть меню")} aria-controls="reader-menu" aria-expanded={mobileMenu}>☰</button>
      <Settings />
      <button className="button button-dark" onClick={() => token ? logout() : setModal('login')}>{token ? t("Выйти") : t("Войти")}</button>
    </header>

    <main>
      <section className="hero">
        <Garland />
        <div>
          <div className="eyebrow">{t("KitobX · Зимняя книжная ярмарка")}</div>
          <h1>{t("Зима — время")}<br/>{t("читать")}</h1>
          <p>{t("Покупай, продавай и обменивай книги в своём городе.")}</p>
          <div className="actions">
            <a className="button button-dark" href="#listings">{t("Смотреть объявления ↗")}</a>
            <button className="button button-outline" onClick={() => setModal(token ? 'add' : 'login')}>{t("＋ Разместить книгу")}</button>
          </div>
        </div>
        <img src="/shelf.svg" alt="" />
      </section>

      <section className="listings-section" id="listings">
        <div className="section-heading"><div><div className="eyebrow">{t("ОБЪЯВЛЕНИЯ СООБЩЕСТВА")}</div><h2>{t("Книги ищут новых хозяев")}</h2><p>{t("Посмотри, чем готовы поделиться читатели.")}</p></div><button className="button button-primary" onClick={() => setModal(token ? 'add' : 'login')}>{t("＋ Разместить книгу")}</button></div>
        <div className="search-panel">
          <label className="search-field"><span></span><input aria-label={t("Поиск книги")} placeholder={t("Название книги или автор…")} value={filter.Title} onChange={updateFilter(setFilter, 'Title')} /></label>
          <label className="select-field"><span>{t("Категория")}</span><select aria-label={t("Категория")} value={filter.CategoryId} onChange={updateFilter(setFilter, 'CategoryId')}><option value="">{t("Все категории")}</option>{categories.map(category => <option key={category.id} value={category.id}>{t(category.name)}</option>)}</select></label>
        </div>
        {categories.length > 0 && <div className="category-chips" aria-label={t("Популярные категории")}>
          {categories.slice(0, 12).map(category => <button key={category.id} className={String(filter.CategoryId) === String(category.id) ? 'category-chip active' : 'category-chip'} onClick={() => setFilter(current => ({ ...current, CategoryId: String(current.CategoryId) === String(category.id) ? '' : String(category.id) }))}>{t(category.name)}</button>)}
        </div>}
        <div className="listing-filters">
          <label className="search-field"><span></span><select aria-label={t("Город")} value={adFilter.City} onChange={updateFilter(setAdFilter, 'City')}><option value="">{t("Все города")}</option>{cityOptions}</select></label>
          <select aria-label={t("Тип объявления")} value={adFilter.Type} onChange={updateFilter(setAdFilter, 'Type')}><option value="">{t("Все предложения")}</option>{listingTypes.map((type, index) => <option key={type} value={index}>{type}</option>)}</select>
        </div>
        <details className="extra">
          <summary>{t("Ещё фильтры")} {Object.values(more).filter(Boolean).length || ''}</summary>
          <div className="filter-grid">
            <input value={more.min || ''} type="number" min="0" placeholder={t("Цена от")} onChange={updateFilter(setMore,'min')}/>
            <input value={more.max || ''} type="number" min="0" placeholder={t("Цена до")} onChange={updateFilter(setMore,'max')}/>
            <select value={more.condition || ''} onChange={updateFilter(setMore,'condition')}><option value="">{t("Все состояния")}</option>{conditions.map((c,i) => <option key={c} value={i}>{c}</option>)}</select>
            <select value={more.language || ''} onChange={updateFilter(setMore,'language')}><option value="">{t("Все языки")}</option>{[...new Set(books.map(b => b.language).filter(Boolean))].map(l => <option key={l} value={l}>{t(l)}</option>)}</select>
            <input placeholder={t("Район")} value={more.district || ''} onChange={updateFilter(setMore,'district')}/>
            <button onClick={() => { setMore({}); setFilter({ Title:'', CategoryId:'' }); setAdFilter({ City:'', Type:'' }) }}>{t("Сбросить фильтры")}</button>
          </div>
        </details>
        {loading && <div className="skeleton" aria-label={t("Загрузка")}/>}
        {apiError && <p className="notice">{apiError} <button onClick={loadBooks}>{t("Повторить")}</button></p>}
        {adError ? <p className="notice">{adError} <button onClick={loadAds}>{t("Повторить")}</button></p> :
          !loading && sharedId && !shared ? <p className="notice">{t("Объявление по ссылке недоступно.")} <button onClick={close}>{t("Закрыть")}</button></p> :
          !visibleAds.length && <p className="notice">{loading ? t("Загружаем объявления…") : t("Пока нет подходящих объявлений.")}</p>}
        <div className="listing-grid">
          {visibleAds.map((ad, index) => {
            const book = bookById.get(ad.bookId)
            const title = ad.title || book?.title || `Книга №${ad.bookId}`
            const author = ad.author || book?.author || t("Автор не указан")
            const category = categories.find(c => c.id === book?.categoryId)
            const city = [ad.city, ad.district].filter(Boolean).join(' ')
            return <button className="listing-card" key={ad.id} onClick={() => setModal({ kind: 'ad', ad: { ...ad, title, author: ad.author || book?.author, note: ad.note || book?.description } })}>
              <BookCover book={{ title, author, coverUrl: photoOf(ad) || book?.coverUrl }} index={index} />
              <span className="card-badges">
                {ad.status === 1 && <span>{statuses[1]}</span>}
                {cardConditions[ad.condition] && <span>{cardConditions[ad.condition]}</span>}
              </span>
              <span className="card-title" title={title}>{title}</span>
              <span className="card-author" title={author}>{author}</span>
              <span className="listing-meta">
                {city && <span title={city}><MapPin />{city}</span>}
                {category && <span title={t(category.name)}><Tag />{t(category.name)}</span>}
              </span>
              <span className="card-offer">
                <span className="price-line">
                  {ad.type === 1 && <Repeat />}
                  {ad.type === 3 ? `${ad.price ?? 0} ${t("сомони")}` : priceText(ad)}
                </span>
                {ad.type === 3 && <span className="card-exchange"><Repeat />{t("или обмен")}</span>}
              </span>
            </button>
          })}
        </div>
      </section>

      <section className="benefits" id="how">
        <div className="benefit"><span>01</span><div><strong>{t("Найди нужную")}</strong><p>{t("По названию, категории или городу.")}</p></div></div>
        <div className="benefit"><span>02</span><div><strong>{t("Договорись с владельцем")}</strong><p>{t("Продажа, обмен или просто подарок.")}</p></div></div>
        <div className="benefit"><span>03</span><div><strong>{t("Передай дальше")}</strong><p>{t("Встречайтесь и делитесь историями.")}</p></div></div>
      </section>


    </main>

    <footer className="footer"><a href="#top" className="brand footer-brand"><svg className="hat" viewBox="0 0 50 35" aria-hidden="true"><path d="M5 25Q12 -8 32 4Q42 8 44 21L29 14L34 27Z" fill="#ec3446" stroke="#392638" strokeWidth="1.6"/><g fill="white" stroke="#392638" strokeWidth="1.5"><rect x="2" y="21" width="36" height="10" rx="5"/><circle cx="44" cy="22" r="5"/></g></svg><svg width="37" height="36" viewBox="0 0 40 36" fill="currentColor"><path d="M1 4Q11 2 19 10V34Q11 26 1 28ZM39 4Q29 2 21 10V34Q29 26 39 28Z"/><path fill="#9972fc" d="M23 7L31 0V18L23 24Z"/></svg>KitobX</a><p>{t("KitobX — у каждой книги есть следующая история.")}</p><a href="#top">{t("Наверх ↑")}</a></footer>

    {(modal === 'forgot' || modal?.kind === 'reset') && <Modal onClose={close}>
      <Recovery key={modal.kind || 'forgot'} reset={modal.kind ? { userId: modal.userId, code: modal.code } : null} Form={Form}
        onLogin={() => setModal('login')} onForgot={() => setModal('forgot')}
        onReset={() => { logout(); setModal('login'); toast(t('Пароль изменён. Войди заново.')) }} />
    </Modal>}
    {(modal === 'login' || modal === 'register') && <Modal onClose={close}><div className="modal-heading"><span className="eyebrow">{t("РАДЫ ТЕБЯ ВИДЕТЬ")}</span><h2>{modal === 'login' ? t("С возвращением!") : t("Создать аккаунт")}</h2><p>{modal === 'login' ? t("Войди, чтобы размещать объявления и находить книги.") : t("Зарегистрируйся, чтобы присоединиться к KitobX.")}</p></div><Form key={modal} button={modal === 'login' ? t("Войти в аккаунт") : t("Создать аккаунт")} onSubmit={login}>
      {modal === 'register' && <label className="field-label">{t("Имя и фамилия")}<input name="fullName" placeholder={t("Например, Али Рахимов")} required /><small>{t("Укажи имя, по которому тебя смогут узнать другие читатели.")}</small></label>}
      <label className="field-label">{t("Электронная почта")}<input name="email" type="email" placeholder="name@example.com" required /><small>{t("Используй действующий email для входа в аккаунт.")}</small></label>
      <label className="field-label">{t("Пароль")}<input name="password" type="password" minLength="6" placeholder={t("Не менее 6 символов")} required /><small>{t("Придумай пароль, который не используешь на других сайтах.")}</small></label>
      {modal === 'login' && <button type="button" className="forgot-link" onClick={() => setModal('forgot')}>{t('Забыли пароль?')}</button>}
    </Form>
    <p className="modal-switch">{modal === 'login' ? t("Впервые на KitobX?") : t("Уже есть аккаунт?")} <button onClick={() => setModal(modal === 'login' ? 'register' : 'login')}>{modal === 'login' ? t("Зарегистрироваться") : t("Войти")}</button></p></Modal>}

    {modal === 'add' && <Modal onClose={close}><div className="modal-heading"><span className="eyebrow">{t("НОВОЕ ПРЕДЛОЖЕНИЕ")}</span><h2>{t("Подать объявление")}</h2><p>{t("Заполни информацию о книге — так другим читателям будет проще её найти.")}</p></div>
      <Form button={t("Опубликовать объявление")} onSubmit={publish}>
        <Photos files={photos} change={setPhotos}/>
        <label className="field-label">{t("Книга")}<select name="bookId" value={bookId} onChange={e => setBookId(e.target.value)}><option value="">{t("＋ Добавить свою книгу")}</option>{books.map(book => <option key={book.id} value={book.id}>{book.title}</option>)}</select></label>
        {!bookId && <>
          <BookFields/>
          <label className="field-label">{t("Категория")}<select name="categoryId" required>{categories.map(c => <option key={c.id} value={c.id}>{t(c.name)}</option>)}</select></label>
          <label className="field-label">{t("Жанр")}<select name="genreId" required>{genres.map(g => <option key={g.id} value={g.id}>{t(g.name)}</option>)}</select></label>
        </>}
        <label className="field-label">{t("Что предлагаешь?")}<select name="type" defaultValue="0">{listingTypes.map((type, index) => <option key={type} value={index}>{type}</option>)}</select><small>{t("Продажа — укажи цену. Обмен — договорись о другой книге. Даром — цена будет нулевой.")}</small></label>
        <label className="field-label">{t("Состояние книги")}<select name="condition" defaultValue="1">{conditions.map((condition, index) => <option key={condition} value={index}>{condition}</option>)}</select><small>{t("Выбери состояние честно, чтобы у покупателя не было неожиданностей.")}</small></label>
        <label className="field-label">{t("Цена, сомони")}<input name="price" type="number" min="0" step="0.5" defaultValue="0" placeholder={t("Например, 35")} /><small>{t("Если отдаёшь бесплатно или предлагаешь обмен, оставь 0.")}</small></label>
        <label className="field-label">{t("Город")}<select name="city" required defaultValue=""><option value="" disabled>{t("Выбери город")}</option>{cityOptions}</select></label>
        <label className="field-label">{t("Район")}<input name="district" placeholder={t("Только район, без точного адреса")} maxLength="70"/></label>
        <label className="field-label">{t("Номер телефона")}<input name="phone" type="tel" placeholder="+992 900 00 00 00" required /></label>
        <label className="field-label">{t("Номер WhatsApp")}<input name="whatsApp" type="tel" placeholder="+992 900 00 00 00" required /><small>{t("Покупатели смогут написать тебе в WhatsApp одной кнопкой.")}</small></label>
      </Form>
    </Modal>}

    {modal?.kind === 'account' && <Modal full onClose={close}>
      {accountError && <p role="alert">{accountError} <button onClick={reload}>{t("Повторить")}</button></p>}
      <Account tab={modal.tab} me={me} ads={listings} items={items} cityOptions={cityOptions} openAd={openAd}
        reload={() => Promise.all([reload(),loadAds()])}/>
    </Modal>}
    <nav className="bottom-nav">
      <a href="#listings">{t("Книги")}</a><button onClick={() => account(2)}>{t("Избранное")}</button>
      <button className="plus" onClick={() => setModal(token ? 'add' : 'login')}>＋</button>
      <button onClick={() => setModal(token ? 'chats' : 'login')}>{t("Чаты")}</button><button onClick={() => account()}>{t("Профиль")}</button>
    </nav>
    {selectedAd && <Modal full wide onClose={close}><AdView key={selectedAd.id} ad={selectedAd} favorite={me?.favorites.find(f => f.bookListingId === selectedAd.id)} refresh={reload} photos={images.filter(i => i.bookListingId === selectedAd.id).map(i => i.url)} photo={photoOf(selectedAd) || bookById.get(selectedAd.bookId)?.coverUrl} priceText={priceText} conditions={conditions} listingTypes={listingTypes} token={token} onLogin={() => setModal('login')} onChat={openChat} onChanged={deleted => { loadAds(); if (deleted) close() }} /></Modal>}
    {modal === 'chats' && <Modal full onClose={close}><ChatList refresh={refresh} chats={activity?.error ? false : activity?.chats} onOpen={c => setModal({ kind: 'chat', id: c.id, title: c.title })} /></Modal>}
    {modal?.kind === 'chat' && <Modal full onClose={close}><Chat onBack={() => { refresh(); setModal('chats') }} info={activity?.chats?.find(c => c.id === modal.id)} ads={listings} reload={() => Promise.all([loadAds(),reload(),refresh()])} id={modal.id} title={modal.title} /></Modal>}
    </div>
  </div>
}
