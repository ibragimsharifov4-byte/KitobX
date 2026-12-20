import { ArrowLeft, Check, CheckCheck, Paperclip, Send, MessageCircle, BookOpen, ChevronDown } from 'lucide-react'
import { Reader } from './Community.jsx'
import { t } from './languages.js'
import { toast } from './Settings.jsx'
import { useEffect, useRef, useState } from 'react'
import { api, session } from './api.js'
import Handovers from './Handovers.jsx'

export function userId() {
  return session()?.id
}

function Avatar({ person, avatarUrl, online }) {
  const [failed, setFailed] = useState(null)
  const initials = (person || '?').trim().split(/\s+/).slice(0,2).map(x => x[0]).join('')
  return <span className="peer-avatar" aria-hidden="true">
    {avatarUrl && failed !== avatarUrl ? <img src={avatarUrl} alt="" onError={() => setFailed(avatarUrl)}/> : initials}
    {online && <i/>}
  </span>
}

// Older API versions only send the participant's name.
function usePeer(chat) {
  const [peer, setPeer] = useState(null)
  const id = chat?.id
  const legacy = !!chat && !('personId' in chat)
  useEffect(() => {
    if (!legacy) return
    let active = true
    api('conversationparticipants?ConversationId=' + id).then(async members => {
      const other = members.find(p => p.userId !== userId())
      if (!active || !other) return
      const data = await api('community/reader/' + other.userId)
      if (active) setPeer({ id, personId: other.userId, avatarUrl: data.avatarUrl })
    }).catch(() => {})
    return () => { active = false }
  }, [legacy, id])
  return legacy && peer?.id === id ? { ...chat, ...peer } : chat
}

const clock = value => new Date(value).toLocaleTimeString([], { hour:'2-digit', minute:'2-digit' })
const day = value => new Date(value).toDateString()
const dateLabel = value => day(value) === day(Date.now()) ? t("Сегодня") : new Date(value).toLocaleDateString()

function Thread({ chat, onOpen }) {
  const c = usePeer(chat)
  const last = c.last
  return <button className="thread" onClick={() => onOpen(c)}>
    <Avatar {...c}/>
    <span className="thread-copy">
      <strong>{c.person || c.title}</strong>
      <span>{last ? <>{last.mine && t("Вы") + ': '}{last.type === 1 ? t("Фото") : last.text}</> : c.title}</span>
    </span>
    <span className="thread-stats">
      {last && <time>{day(last.createdAt) === day(Date.now()) ? clock(last.createdAt) : dateLabel(last.createdAt)}</time>}
      {c.unread > 0 ? <b>{c.unread}</b> : c.online && <small>{t("● Онлайн")}</small>}
    </span>
  </button>
}

export function ChatList({ chats, onOpen, refresh }) {
  if (chats === false) return <p role="alert">{t("Чаты недоступны")} <button onClick={refresh}>{t("Повторить загрузку")}</button></p>
  return <section className="inbox">
    <h2><MessageCircle />{t("Мои чаты")}</h2>
    {!chats ? <p>{t("Загружаем чаты…")}</p> : !chats.length && <p>{t("Пока нет чатов.")}</p>}
    {chats?.map(c => <Thread key={c.id} chat={c} onOpen={onOpen}/>)}
  </section>
}

function ChatPhoto({ id }) {
  const [src, setSrc] = useState('')
  useEffect(() => {
    const controller = new AbortController()
    let url
    fetch('/api/bookimages/chat/' + id, { headers: { Authorization: 'Bearer ' + session()?.token }, signal: controller.signal })
      .then(r => r.ok ? r.blob() : Promise.reject())
      .then(file => { url = URL.createObjectURL(file); setSrc(url) })
      .catch(() => setSrc(null))
    return () => { controller.abort(); if (url) URL.revokeObjectURL(url) }
  }, [id])
  if (!src) return src === null ? t("Фото недоступно") : '…'
  return <a href={src} target="_blank" rel="noreferrer"><img src={src} alt={t("Фото в чате")}/></a>
}

export function Chat({ onBack, id, title, info, ads, reload }) {
  const [messages, setMessages] = useState([])
  const [items, setItems] = useState([])
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const box = useRef(null)
  const fileInput = useRef(null)
  const peer = usePeer(info)
  const [profile, setProfile] = useState(false)
  const load = async () => {
    try {
      const [data, deals] = await Promise.all([api('messages?ConversationId=' + id), api('handovers')])
      setMessages(data)
      setItems(deals)
      if (!document.hidden && data.some(m => !m.isRead && m.senderId !== userId()))
        await api('community/read/' + id + '/' + data.at(-1).id, {})
      setError('')
    } catch { setError(t("Не удалось обновить сообщения. Пробуем снова…")) }
  }
  useEffect(() => {
    load()
    const timer = setInterval(load, 3000)
    return () => clearInterval(timer)
  }, [id])
  useEffect(() => { box.current.scrollTop = box.current.scrollHeight }, [messages.length])
  const send = async file => {
    if (busy || (!file && !text.trim())) return
    setBusy(true)
    try {
      if (file) {
        const form = new FormData()
        form.append('file', file)
        await api('bookimages/chat/' + id, form)
      } else {
        await api('messages', { conversationId: id, text: text.trim(), type: 0, isRead: false })
        setText('')
      }
      await load()
    } catch (err) { toast(err.message) }
    finally { setBusy(false) }
  }
  return <>
    <header className="chat-head">
      <button onClick={onBack} aria-label={t("К диалогам")}><ArrowLeft /></button>
      <button className="peer-button" disabled={!peer?.personId} aria-expanded={profile} onClick={() => setProfile(!profile)}>
        <Avatar {...peer} person={peer?.person || title}/>
        <span className="thread-copy"><strong>{peer?.person || title}</strong>
          <span>{peer?.online && t("● Онлайн ·") + ' '}{peer?.title || title}</span>
        </span>
        {peer?.personId && <ChevronDown size={17}/>}
      </button>
    </header>
    {profile && peer?.personId && <section className="peer-profile"><Reader key={peer.personId} id={peer.personId}/></section>}
    <Handovers chat={id} items={items} ads={ads} reload={() => Promise.all([load(), reload()])}/>
    {error && <p role="alert">{error}</p>}
    <div className="chat" ref={box}>
      {!messages.length && <div className="chat-topic"><BookOpen size={18}/>{peer?.title || title}</div>}
      {messages.map((m,i) => {
        const mine = m.senderId === userId()
        return <div key={m.id}>
          {(!i || day(messages[i-1].createdAt) !== day(m.createdAt)) && <div className="chat-day">{dateLabel(m.createdAt)}</div>}
          <p className={mine ? 'mine' : ''}>
            {m.type === 1 ? <ChatPhoto id={m.id}/> : m.text}
            <small>{clock(m.createdAt)}{mine && (m.isRead ? <CheckCheck aria-label={t("· Прочитано")}/> : <Check aria-label={t("· Отправлено")}/>)}</small>
          </p>
        </div>
      })}
    </div>
    <form className="chat-send composer" onSubmit={e => { e.preventDefault(); send() }}>
      <button type="button" aria-label={t("Фото")} disabled={busy} onClick={() => fileInput.current.click()}><Paperclip /></button>
      <input hidden ref={fileInput} type="file" accept="image/jpeg,image/png,image/webp" disabled={busy}
        onChange={e => { if(e.target.files[0]) send(e.target.files[0]); e.target.value = '' }}/>
      <input value={text} disabled={busy} onChange={e => setText(e.target.value)} placeholder={t("Сообщение…")} />
      <button type="submit" aria-label={t("Отправить")} disabled={busy || !text.trim()}><Send /></button>
    </form>
  </>
}
