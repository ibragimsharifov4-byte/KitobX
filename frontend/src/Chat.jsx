import { ChatOffers } from './Market.jsx'
import { HubConnectionBuilder, HttpTransportType } from '@microsoft/signalr'
import { session as currentSession, authHeaders as liveHeaders } from './api.js'
import { ArrowLeft, Check, CheckCheck, Paperclip, Send, MessageCircle, BookOpen, ChevronDown } from 'lucide-react'
import { Reader } from './Community.jsx'
import { t } from './languages.js'
import { toast } from './Settings.jsx'
import { useEffect, useRef, useState } from 'react'
import { api, session, authHeaders } from './api.js'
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
    fetch('/api/bookimages/chat/' + id, { headers: authHeaders(session()?.token), signal: controller.signal })
      .then(r => r.ok ? r.blob() : Promise.reject())
      .then(file => { url = URL.createObjectURL(file); setSrc(url) })
      .catch(() => setSrc(null))
    return () => { controller.abort(); if (url) URL.revokeObjectURL(url) }
  }, [id])
  if (!src) return src === null ? t("Фото недоступно") : '…'
  return <a href={src} target="_blank" rel="noreferrer"><img src={src} alt={t("Фото в чате")}/></a>
}

export function Chat({ onBack, refresh, id, title, info, ads, reload }) {
  const [editing,edit]=useState(null)
  const [search,find]=useState('')
  const [hits,show]=useState([])
  useEffect(()=>{
    if(!search.trim()){show([]);return}
    const req=new AbortController()
    const timer=setTimeout(()=>api('messages/page?conversationId='+id+'&text='+encodeURIComponent(search.trim()),null,'GET',req.signal)
      .then(page=>show(page.items)).catch(e=>{if(!req.signal.aborted)toast(e.message)}),300)
    return ()=>{clearTimeout(timer);req.abort()}
  },[id,search])
  function revise(key,value){
    const patch=items=>value===null?items.filter(m=>m.id!==key):items.map(m=>m.id===key?{...m,text:value}:m)
    setMessages(patch)
    show(patch)
  }
  async function remove(key){
    if(!confirm(t('Удалить сообщение?')))return
    try{await api('messages/'+key,null,'DELETE');revise(key,null)}catch(e){toast(e.message)}
  }
  const [messages, setMessages] = useState([])
  const [items, setItems] = useState([])
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const box = useRef(null)
  const fileInput = useRef(null)
  const peer = usePeer(info)
  const [profile, setProfile] = useState(false)
  const live = useRef(null)
  const [typing, setTyping] = useState(false)
  const pendingRead = useRef(0)
  const lastId = useRef(0)
  const request = useRef(null)
  const loading = useRef(false)
  const older = useRef(false)
  const scroll = useRef(null)
  const load = async (before = false) => {
    const signal = request.current?.signal
    if (!signal || signal.aborted || loading.current || document.hidden) return
    loading.current = true
    try {
      const cursor = before ? '&beforeId=' + messages[0].id : lastId.current ? '&afterId=' + lastId.current : ''
      const page = await api('messages/page?conversationId=' + id + '&pageSize=40' + cursor, null, 'GET', signal)
      if (signal.aborted) return
      const data = before || !lastId.current ? page.items.reverse() : page.items
      if (before || !lastId.current) older.current = page.hasNextPage
      if (data.length) {
        const view = box.current
        if (before) {
          scroll.current = view.scrollHeight - view.scrollTop
          setMessages(previous => [...data, ...previous])
        } else {
          if (!lastId.current || view.scrollHeight - view.scrollTop - view.clientHeight < 100 || data.at(-1).senderId === userId()) scroll.current = 0
          lastId.current = data.at(-1).id
          setMessages(previous => [...previous, ...data])
        }
      }
      if (!before && data.some(m => !m.isRead && m.senderId !== userId())) pendingRead.current = lastId.current
      if (pendingRead.current) {
        await api('community/read/' + id + '/' + pendingRead.current, {}, 'POST', signal)
        pendingRead.current = 0
        refresh()
      }
      setError('')
    } catch {
      if (!signal.aborted) setError(t("Не удалось обновить сообщения. Пробуем снова…"))
    } finally { loading.current = false }
  }
  const loadDeals = async () => {
    const signal = request.current?.signal
    if (!signal || signal.aborted || document.hidden) return
    try { setItems((await api('handovers/page?conversationId=' + id + '&pageSize=100', null, 'GET', signal)).items) }
    catch { if (!signal.aborted) setError(t("Не удалось обновить сообщения. Пробуем снова…")) }
  }
  useEffect(() => {
    request.current = new AbortController()
    const update = () => { load(); loadDeals() }
    update()
    const hub = new HubConnectionBuilder().withUrl('/api/live', {
      transport: HttpTransportType.LongPolling, headers: liveHeaders(currentSession()?.token)
    }).withAutomaticReconnect().build()
    live.current = hub
    let reset
    hub.on('revision',(chat,key,value)=>{if(+chat===+id)revise(key,value)})
    hub.on('changed', key => { if (+key === +id) load() })
    hub.on('typing', key => {
      if (+key !== +id) return
      setTyping(true)
      clearTimeout(reset)
      reset = setTimeout(() => setTyping(false), 3000)
    })
    hub.onreconnected(update)
    hub.start().catch(() => {})
    const timer = setInterval(() => load(), 10000)
    const dealsTimer = setInterval(loadDeals, 30000)
    document.addEventListener('visibilitychange', update)
    return () => {
      request.current.abort()
      clearTimeout(reset)
      hub.stop()
      clearInterval(timer)
      clearInterval(dealsTimer)
      document.removeEventListener('visibilitychange', update)
    }
  }, [id])
  useEffect(() => {
    if (scroll.current !== null) box.current.scrollTop = box.current.scrollHeight - scroll.current
    scroll.current = null
  }, [messages.length])
  const send = async file => {
    if (busy || (!file && !text.trim())) return
    setBusy(true)
    try {
      if (file) {
        const form = new FormData()
        form.append('file', file)
        await api('bookimages/chat/' + id, form)
      } else {
        const body={conversationId:id,text:text.trim(),type:0,isRead:false}
        if(editing){
          await api('messages/'+editing,body,'PUT')
          revise(editing,body.text)
          edit(null)
        }else await api('messages',body)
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
    <details className="chat-search"><summary>{t('Поиск в чате')}</summary>
      <input type="search" value={search} onChange={e=>find(e.target.value)} aria-label={t('Поиск в чате')}/>
      {hits.map(m=><div key={m.id}>{dateLabel(m.createdAt)} · {m.text}</div>)}
    </details>
    {profile && peer?.personId && <section className="peer-profile"><Reader key={peer.personId} id={peer.personId}/></section>}
    {peer?.personId && <ChatOffers key={peer.personId} person={peer.personId}/>}
    <Handovers chat={id} items={items} ads={ads} reload={() => Promise.all([loadDeals(), reload()])}/>
    {error && <p role="alert">{error}</p>}
    <div className="chat" ref={box} onScroll={e => { if (older.current && e.currentTarget.scrollTop < 50) load(true) }}>
      {!messages.length && <div className="chat-topic"><BookOpen size={18}/>{peer?.title || title}</div>}
      {messages.map((m,i) => {
        const mine = m.senderId === userId()
        return <div key={m.id}>
          {(!i || day(messages[i-1].createdAt) !== day(m.createdAt)) && <div className="chat-day">{dateLabel(m.createdAt)}</div>}
          <p className={mine ? 'mine' : ''}>
            {m.type === 1 ? <ChatPhoto id={m.id}/> : m.text}
            {m.type===0 && <small className="chat-actions">
              <button onClick={()=>{edit(null);setText('› '+m.text.slice(0,140)+'\n')}}>{t('Ответить')}</button>
              {mine && <><button onClick={()=>{edit(m.id);setText(m.text)}}>{t('Изменить')}</button>
              <button onClick={()=>remove(m.id)}>{t('Удалить')}</button></>}
            </small>}
            <small>{clock(m.createdAt)}{mine && (m.isRead || m.id <= info?.lastReadId ? <CheckCheck aria-label={t("· Прочитано")}/> : <Check aria-label={t("· Отправлено")}/>)}</small>
          </p>
        </div>
      })}
    </div>
    <form className="chat-send composer" onSubmit={e => { e.preventDefault(); send() }}>
      <button type="button" aria-label={t("Фото")} disabled={busy} onClick={() => fileInput.current.click()}><Paperclip /></button>
      <input hidden ref={fileInput} type="file" accept="image/jpeg,image/png,image/webp" disabled={busy}
        onChange={e => { if(e.target.files[0]) send(e.target.files[0]); e.target.value = '' }}/>
      {editing && <button type="button" onClick={()=>{edit(null);setText('')}}>{t('Отмена')}</button>}
      {typing && <small>{t("печатает…")}</small>}
      <input value={text} maxLength={4000} disabled={busy} onChange={e => { setText(e.target.value); live.current?.send("Typing", +id).catch(() => {}) }} placeholder={t("Сообщение…")} />
      <button type="submit" aria-label={t("Отправить")} disabled={busy || !text.trim()}>{editing?t('Сохранить правку'):<Send />}</button>
    </form>
  </>
}
