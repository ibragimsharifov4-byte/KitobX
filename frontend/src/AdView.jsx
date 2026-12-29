import { ListingTools } from './Market.jsx'
import { X as CloseIcon } from 'lucide-react'
import { exchangeComment } from './Notifications.jsx'
import { Heart, MapPin, Clock3, Eye, Share2, Bookmark, ChevronLeft, ChevronRight, Expand, MessageCircle, Repeat, Phone, Flag } from 'lucide-react'
import { t, lang } from './languages.js'
import { toast } from './Settings.jsx'
import { Reader, statuses } from './Community.jsx'
import { useEffect, useState, useRef } from 'react'
import { api } from './api.js'
import { userId } from './Chat.jsx'

const plural = (n, a, b, c) => n % 10 === 1 && n % 100 !== 11 ? a : [2, 3, 4].includes(n % 10) && ![12, 13, 14].includes(n % 100) ? b : c

const timeAgo = date => {
  const minutes = Math.floor((Date.now() - new Date(date)) / 60000)
  if (minutes < 1) return t("только что")
  if (minutes < 60) return `${minutes} ${plural(minutes, t("минуту"), t("минуты"), t("минут"))} ${lang === 'en' ? 'ago' : lang === 'tg' ? 'пеш' : 'назад'}`
  const hours = Math.floor(minutes / 60)
  if (hours < 24) return `${hours} ${plural(hours, t("час"), t("часа"), t("часов"))} ${lang === 'en' ? 'ago' : lang === 'tg' ? 'пеш' : 'назад'}`
  const days = Math.floor(hours / 24)
  return `${days} ${plural(days, t("день"), t("дня"), t("дней"))} ${lang === 'en' ? 'ago' : lang === 'tg' ? 'пеш' : 'назад'}`
}

export default function AdView({ ad, photos, favorite, refresh, photo, priceText, conditions, listingTypes, token, onLogin, onChat, onChanged }) {
  const [index, setIndex] = useState(0)
  const [busy, setBusy] = useState(false)
  const toggleFavorite = async () => {
    if (!token) return onLogin()
    setBusy(true)
    try {
      if (favorite) await api('favorites/' + favorite.id, null, 'DELETE')
      else await api('favorites', { bookListingId: ad.id })
      await refresh()
    } catch (e) { toast(e.message) }
    finally { setBusy(false) }
  }
  const report = async () => {
    if (!token) return onLogin()
    const comment = prompt(t("Что не так с объявлением?"))
    if (!comment?.trim()) return
    try {
      await api('reports', { bookListingId: ad.id, reason: 3, comment, status: 0 })
      toast(t("Жалоба отправлена"))
    } catch (e) { toast(e.message) }
  }
  const [info, setInfo] = useState(ad)
  const price = priceText(info)
  const [likeId, setLikeId] = useState(null)
  const [editing, setEditing] = useState(false)
  const [saving, setSaving] = useState(false)
  const [editError, setEditError] = useState('')
  const real = typeof ad.id === 'number'

  useEffect(() => {
    if (!real) return
    api(`booklistings/${ad.id}/view`, {}).then(() => api('booklistings/' + ad.id)).then(data => setInfo(i => ({ ...i, viewsCount: data.viewsCount }))).catch(() => {})
    if (token) api(`booklikes?BookId=${ad.bookId}&UserId=${userId()}`).then(list => setLikeId(list?.[0]?.id ?? null)).catch(() => {})
  }, [])

  const like = async () => {
    if (!token) return onLogin()
    if (!real) return
    try {
      if (likeId) {
        await api('booklikes/' + likeId, null, 'DELETE')
        setLikeId(null)
        setInfo(i => ({ ...i, likesCount: Math.max(0, i.likesCount - 1) }))
      } else {
        setLikeId(await api('booklikes', { bookId: ad.bookId }))
        setInfo(i => ({ ...i, likesCount: i.likesCount + 1 }))
      }
    } catch (e) { toast(e.message) }
  }

  const updateListing = async e => {
    e.preventDefault()
    const form = new FormData(e.currentTarget)
    setSaving(true)
    setEditError('')
    try {
      const changes = {
        bookId: ad.bookId,
        price: Number(form.get('price') || 0),
        city: form.get('city'), district: form.get('district'),
        phone: form.get('phone'),
        whatsApp: form.get('whatsApp'),
        condition: Number(form.get('condition')),
        type: Number(form.get('type')),
        status: Number(form.get('status'))
      }
      await api(`booklistings/${ad.id}`, changes, 'PUT')
      setInfo(current => ({ ...current, ...changes }))
      setEditing(false)
      toast(t("Объявление обновлено ✅"))
      onChanged?.()
    } catch (e) {
      setEditError(e.message || t("Не удалось сохранить изменения"))
    } finally {
      setSaving(false)
    }
  }

  const deleteListing = async () => {
    if (!confirm(t("Удалить это объявление? Это действие нельзя отменить."))) return
    try {
      await api(`booklistings/${ad.id}`, null, 'DELETE')
      toast(t("Объявление удалено ✅"))
      onChanged?.(true)
    } catch (e) { toast(e.message || t("Не удалось удалить объявление")) }
  }

  const share = async () => {
    const url = location.origin + location.pathname + '?ad=' + ad.id
    const text = `${ad.title} — ${price}`
    try {
      if (navigator.share) await navigator.share({ title: ad.title, text, url })
      else {
        await navigator.clipboard.writeText(text + ' ' + url)
        toast(t("Ссылка скопирована"))
      }
    } catch (e) {
      if (e.name !== 'AbortError') prompt(t("Скопируй ссылку"), url)
    }
  }

  const [sending, setSending] = useState(false)
  const [sent, setSent] = useState(false)
  const offerExchange = async () => {
    if (!token) return onLogin()
    if (sending || sent) return
    setSending(true)
    try {
      await api('exchangerequests', {
        bookListingId: ad.id, comment: exchangeComment, status: 0
      })
      setSent(true)
    } catch (e) { toast(e.message) }
    finally { setSending(false) }
  }

  let whatsApp = (info.whatsApp || '').replace(/\D/g, '')
  if (whatsApp.length === 9) whatsApp = '992' + whatsApp
  const digits = (info.phone || '').replace(/\D/g, '')
  const phone = digits.length === 9 ? '992' + digits : digits
  const mine = token && info.userId === userId()

  const viewer = useRef(null)
  const start = useRef(null)
  const pictures = photos.length ? photos : photo ? [photo] : []
  const move = step => setIndex((index + step + pictures.length) % pictures.length)
  const chat = <button className="button button-primary" disabled={!info.userId} onClick={() => onChat(info)}><MessageCircle />{t("Начать чат")}</button>
  const saveLabel = (favorite ? t("★ В избранном") : t("☆ В избранное")).slice(2)

  return <div className="ad-page">
    <div className="ad-main">
      {pictures.length > 0 && <div className="gallery">
        <button className="zoom" onClick={() => viewer.current.showModal()}
          onTouchStart={e => { start.current = e.touches[0] }}
          onTouchEnd={e => {
            if (!start.current || pictures.length < 2) return
            const dx = e.changedTouches[0].clientX - start.current.clientX
            const dy = e.changedTouches[0].clientY - start.current.clientY
            if (Math.abs(dx) > Math.max(45, Math.abs(dy))) move(dx < 0 ? 1 : -1)
          }}>
          <img src={pictures[index]} alt={ad.title} />
          <Expand />
        </button>
        <span className="photo-count" aria-live="polite">{index + 1} / {pictures.length}</span>
        {pictures.length > 1 && <>
          <button className="previous" aria-label={t("Предыдущее фото")} onClick={() => move(-1)}><ChevronLeft /></button>
          <button className="next" aria-label={t("Следующее фото")} onClick={() => move(1)}><ChevronRight /></button>
        </>}
        <dialog ref={viewer} className="viewer" onClick={e => e.currentTarget.close()}>
          <button className="modal-close" aria-label={t("Закрыть")}><CloseIcon size={20} strokeWidth={3} aria-hidden="true" /></button><img src={pictures[index]} alt={ad.title}/>
        </dialog>
      </div>}
      {pictures.length > 1 && <div className="thumbs">
        {pictures.map((url,i) => <button key={i} aria-pressed={index === i} onClick={() => setIndex(i)}><img src={url} alt={t("Фото") + ' ' + (i+1)}/></button>)}
      </div>}
      <h2 className="detail-title">{ad.title}</h2>
      {ad.author && <p className="detail-author">{ad.author}</p>}
      <div className="ad-meta">
        {(info.city || info.district) && <span><MapPin />{info.city} {info.district}</span>}
        {info.createdAt && <span><Clock3 />{timeAgo(info.createdAt)}</span>}
        <span><Eye />{info.viewsCount ?? 0}</span>
        <button onClick={like} aria-pressed={!!likeId} title={t("Нравится")}><Heart />{info.likesCount ?? 0}</button>
        <button onClick={share} aria-label={t("Поделиться")}><Share2 /><span>{t("Поделиться")}</span></button>
      </div>
    </div>
    <aside className="ad-side">
      <div className="ad-cost">
        <div><strong className="ad-price">{info.type === 3 ? priceText({...info,type:0}) : price}</strong>
          {info.type === 3 && <span className="trade"><Repeat />{t("или обмен")}</span>}
        </div>
        <button disabled={busy} onClick={toggleFavorite} aria-pressed={!!favorite} title={saveLabel} aria-label={saveLabel}><Bookmark /></button>
      </div>
      <span className="ad-status" data-active={info.status === 0}>{statuses[info.status]}</span>
      <Reader id={info.userId}/>
      {mine ? <div className="owner-tools">
        <p className="owner-caption">{t("Это твоё объявление")}</p>
        {(info.status <= 1 || info.status === 3) && <button className="button button-primary" onClick={() => setEditing(v => !v)}>{editing ? t("Закрыть редактирование") : t("✏️ Редактировать")}</button>}
        <button className="button button-danger" onClick={deleteListing}>{t("🗑 Удалить объявление")}</button>
        {editing && <form className="owner-edit-form" onSubmit={updateListing}>
          <label>{t("Город")}<input name="city" defaultValue={info.city || ''} required /></label>
          <label>{t("Район")}<input name="district" defaultValue={info.district || ''}/></label>
          <label>{t("Статус")}<select name="status" defaultValue={info.status}>{[0,1,3].map(i => <option key={i} value={i}>{statuses[i]}</option>)}</select></label>
          <label>{t("Цена, сомони")}<input name="price" type="number" min="0" step="0.5" defaultValue={info.price ?? 0} required /></label>
          <small>{t("Оставьте контакты пустыми, чтобы скрыть их")}</small>
          <label>{t("Телефон")}<input name="phone" defaultValue={info.phone || ''} /></label>
          <label>WhatsApp<input name="whatsApp" defaultValue={info.whatsApp || ''} /></label>
          <label>{t("Тип предложения")}<select name="type" defaultValue={info.type ?? 0}><option value="0">{t("Продажа")}</option><option value="1">{t("Обмен")}</option><option value="2">{t("Даром")}</option><option value="3">{t("Продажа и обмен")}</option></select></label>
          <label>{t("Состояние")}<select name="condition" defaultValue={info.condition ?? 1}><option value="0">{t("Новая")}</option><option value="1">{t("Хорошее")}</option><option value="2">{t("Есть следы использования")}</option><option value="3">{t("Повреждена")}</option></select></label>
          {editError && <p className="form-error">{editError}</p>}
          <button className="button button-primary" disabled={saving}>{saving ? t("Сохраняю…") : t("Сохранить изменения")}</button>
        </form>}
      </div> : <>
        {chat}
        {token && info.status === 0 && <Reservation key={ad.id} id={ad.id} />}
        {info.status === 0 && (info.type === 1 || info.type === 3) && (sent ?
          <p className="exchange-sent" role="status">{t("Запрос на обмен отправлен")} · {t("Ожидает ответа")}</p> :
          <button className="button button-outline" disabled={!real || sending} onClick={offerExchange}>
            <Repeat />{sending ? t("Отправляем…") : t("Предложить обмен")}
          </button>)}
        {/^992[0-9]{9}$/.test(phone) && <a className="button button-outline" href={'tel:+' + phone}><Phone />{t("Позвонить продавцу")}</a>}
        {whatsApp && <a className="button button-whatsapp" href={`https://wa.me/${whatsApp}?text=${encodeURIComponent(`Здравствуйте! Меня интересует книга «${ad.title}»`)}`} target="_blank" rel="noreferrer"><Phone />WhatsApp</a>}
        <button className="ad-report" onClick={report}><Flag />{t("Пожаловаться")}</button>
      </>}
    </aside>
    <section className="ad-description">
      <ListingTools key={ad.id} ad={info} mine={mine} token={token}/>
      <div className="detail-facts"><span>{t("Предложение")} <strong>{listingTypes[info.type]}</strong></span><span>{t("Состояние")} <strong>{conditions[info.condition]}</strong></span></div>
      <h3>{t("Описание")}</h3>
      <p>{ad.note || t("Свяжись с владельцем, чтобы уточнить подробности.")}</p>
    </section>
    {!mine && <div className="mobile-contact">{chat}</div>}
  </div>
}

function Reservation({ id }) {
  const [hold, setHold] = useState(null)
  const [busy, setBusy] = useState(false)
  const [now, setNow] = useState(Date.now())
  const url = 'reservations/' + id
  useEffect(() => {
    const request = new AbortController()
    api(url, null, 'GET', request.signal).then(setHold).catch(e => { if (!request.signal.aborted) toast(e.message) })
    const timer = setInterval(() => setNow(Date.now()), 1000)
    return () => { request.abort(); clearInterval(timer) }
  }, [url])
  if (!hold) return null
  const seconds = Math.max(0, Math.ceil((new Date(hold.expiresAt) - now) / 1000))
  async function change() {
    setBusy(true)
    try { setHold(await api(url, null, seconds ? 'DELETE' : 'POST')); setNow(Date.now()) }
    catch (e) { toast(e.message) }
    finally { setBusy(false) }
  }
  return <button className="button" disabled={busy || (!!seconds && !hold.mine)} onClick={change}>
    {seconds ? (hold.mine ? t(hold.approved?'Подтверждено':'Ожидает ответа')+' · '+t('Отменить бронь') : t('Забронировано')) + ' · ' + Math.floor(seconds / 60) + ':' + String(seconds % 60).padStart(2, '0') : t('Забронировать')}
  </button>
}
