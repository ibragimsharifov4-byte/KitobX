import { t } from './languages.js'
import { toast } from './Settings.jsx'
import { useEffect, useRef, useState } from 'react'
import { api, session } from './api.js'
import Handovers from './Handovers.jsx'

export function userId() {
  return session()?.id
}

export function ChatList({ chats, onOpen, refresh }) {
  if (chats === false) return <p role="alert">{t("Чаты недоступны")} <button onClick={refresh}>{t("Повторить загрузку")}</button></p>
  return <><h2>{t("Мои чаты")}</h2>
    {!chats ? <p>{t("Загружаем чаты…")}</p> : !chats.length && <p>{t("Пока нет чатов.")}</p>}
    {chats?.map(c => <button className="offer row" key={c.id} onClick={() => onOpen(c)}>
      <span>{c.person} · {c.title}</span>
      <small>{c.online && t("● Онлайн")} {c.unread > 0 && '+' + c.unread}</small>↗
    </button>)}
  </>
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

export function Chat({ id, title, info, ads, reload }) {
  const [messages, setMessages] = useState([])
  const [items, setItems] = useState([])
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const box = useRef(null)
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
  return <><h2>{info?.person || title}</h2>
    <small>{info?.online && t("● Онлайн ·") + ' '}{title}</small>
    <Handovers chat={id} items={items} ads={ads} reload={() => Promise.all([load(), reload()])}/>
    {error && <p role="alert">{error}</p>}
    <div className="chat" ref={box}>{messages.map(m => <p key={m.id} className={m.senderId === userId() ? 'mine' : ''}>
      {m.type === 1 ? <ChatPhoto id={m.id}/> : m.text}
      <small>{new Date(m.createdAt).toLocaleTimeString([], { hour:'2-digit', minute:'2-digit' })}
        {m.senderId === userId() && (m.isRead ? ' ' + t("· Прочитано") : ' ' + t("· Отправлено"))}</small>
    </p>)}</div>
    <form className="chat-send" onSubmit={e => { e.preventDefault(); send() }}>
      <label className="attach" title={t("Фото")}>＋<input hidden type="file" accept="image/jpeg,image/png,image/webp" disabled={busy}
        onChange={e => { if(e.target.files[0]) send(e.target.files[0]); e.target.value = '' }}/></label>
      <input value={text} disabled={busy} onChange={e => setText(e.target.value)} placeholder={t("Сообщение…")} />
      <button className="button button-primary" disabled={busy}>{t("Отправить")}</button>
    </form>
  </>
}
