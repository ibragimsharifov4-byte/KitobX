import { t } from './languages.js'
import { useEffect, useRef, useState } from 'react'
import { api } from './api.js'

export const exchangeComment = 'Какую книгу обменять, обсудим в чате.'
const statuses = [t("Ожидает ответа"), t("Принято"), t("Отклонено"), t("Обмен завершён")]

export default function Notifications({ open, onOpen, onChat, Modal, onClose, activity, refresh }) {
  const [items, setItems] = useState(null)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [answerError, setAnswerError] = useState('')
  const version = useRef(0)

  const load = async () => {
    const current = ++version.current
    try {
      const data = await api('exchangerequests/notifications')
      if (current === version.current) {
        setItems(data)
        setError('')
        return data
      }
    } catch {
      if (current === version.current) setError(t("Не удалось обновить уведомления."))
    }
  }

  useEffect(() => {
    load()
    setAnswerError('')
    const timer = setInterval(load, 10000)
    return () => { clearInterval(timer); version.current++ }
  }, [open])

  const answer = async (item, status) => {
    setBusy(true)
    setAnswerError('')
    let accepted = false
    try {
      await api('exchangerequests/' + item.id, { status }, 'PUT')
      accepted = status === 1
    } catch (e) {
      setAnswerError(e.message)
    } finally {
      const updated = await load()
      setBusy(false)
      if (accepted) {
        refresh()
        const request = updated?.find(x => x.id === item.id)
        if (request?.conversationId) openChat(request)
      }
    }
  }

  const openChat = item => onChat({ kind: 'chat', id: item.conversationId, title: item.person + ' · ' + item.title })
  const notices = activity?.notices || []
  const unread = activity?.chats?.filter(c => c.unread) || []
  const pending = (items?.filter(item => item.incoming && item.status === 0).length || 0) +
    notices.filter(n => !n.isRead).length + unread.length
  const seen = () => api('community/seen/' + notices[0].id, {}).then(refresh).catch(e => setError(e.message))
  return <>
    <button className="bell" onClick={onOpen} aria-label={t("Уведомления")}>
      <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
        <path d="M5 10a7 7 0 0 1 14 0c0 5 2 5 2 7H3c0-2 2-2 2-7M10 20q2 3 4 0M12 2v1"/>
      </svg>{t("Уведомления")} {pending > 0 && <span>{pending}</span>}
    </button>
    {open && <Modal full onClose={onClose}>
      <h2>{t("Уведомления")}</h2>
      {unread.map(c => <button className="offer row" key={c.id} onClick={() => onChat({ kind: 'chat', ...c })}>
        {c.person} · {c.title} (+{c.unread}) ↗
      </button>)}
      {notices.length > 0 && <details open={notices.some(n => !n.isRead)}>
        <summary>{t("События ·")} {notices.filter(n => !n.isRead).length}</summary>
        <button className="text-link" onClick={seen}>{t("Отметить прочитанными")}</button>
        {notices.map(n => <p className="event" key={n.id}>{!n.isRead && '● '}{t(n.text)} <button aria-label={t("Удалить")} onClick={()=>api('notifications/'+n.id,null,'DELETE').then(refresh).catch(e=>setError(e.message))}>{t("Удалить")}</button> <small>{new Date(n.createdAt).toLocaleString()}</small></p>)}
      </details>}
      <p>{t("Предложения обмена")}</p>
      {error && <p role="alert">{error} <button onClick={load}>{t("Повторить")}</button></p>}
      {answerError && <p role="alert">{answerError}</p>}
      {!error && !items && <p>{t("Загрузка…")}</p>}
      {items?.length === 0 && <p className="notice">{t("Пока нет предложений обмена.")}</p>}
      {items?.map(item => <article className="exchange" key={item.id}>
        <small>{item.incoming ? t("От кого") : t("Кому")} · {item.person} · {new Date(item.createdAt).toLocaleString('ru-RU')}</small>
        <h3>{item.title}</h3>
        {item.comment === exchangeComment ?
          item.status === 0 && <p>{t(item.comment)}</p> :
          <p>{item.incoming ? t("Предлагают взамен") : t("Ты предлагаешь")} — {item.comment}</p>}
        {item.incoming && item.status === 0 ?
          <div className="actions">
            <button className="button button-primary" disabled={busy} onClick={() => answer(item, 1)}>{t("Принять")}</button>
            <button className="button button-outline" disabled={busy} onClick={() => answer(item, 2)}>{t("Отклонить")}</button>
          </div> :
          <div className="offer">
            <strong>{statuses[item.status]}</strong>
            {item.conversationId && <button className="button button-primary" onClick={() => openChat(item)}>{t("Открыть чат")}</button>}
          </div>}
      </article>)}
    </Modal>}
  </>
}
