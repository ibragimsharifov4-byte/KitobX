import { t } from './languages.js'
import { toast } from './Settings.jsx'
import { useState } from 'react'
import { api } from './api.js'
import { userId } from './Chat.jsx'

export default function Handovers({ items, chat, ads, reload }) {
  const [selected, setSelected] = useState('')
  const [offers, setOffers] = useState({})
  const [busy, setBusy] = useState(false)
  const choices = ads.filter(ad => ad.userId === userId() && ad.status <= 1 && !items.some(h => h.listingId === ad.id))
  const book = choices.find(ad => String(ad.id) === selected)
  const send = async (path, body = {}) => {
    setBusy(true)
    try {
      await api('handovers' + path, body)
      setSelected('')
      await reload()
    } catch (e) { toast(e.message) }
    finally { setBusy(false) }
  }
  return <section className="deals">
    {chat && choices.length > 0 && <details>
      <summary>{t("Передача книги")}</summary>
      <p>{t("Выбери свою книгу, только если уже передал её собеседнику. После его подтверждения вы оба сможете оставить отзыв.")}</p>
      <form className="form-stack" onSubmit={e => {
        e.preventDefault()
        send('', { listingId: book.id, conversationId: chat, kind: Number(e.currentTarget.elements.kind.value) })
      }}>
        <select aria-label={t("Переданная книга")} value={selected} required onChange={e => setSelected(e.target.value)}>
          <option value="">{t("Выбери объявление")}</option>
          {choices.map(a => <option key={a.id} value={a.id}>{a.title} · №{a.id}</option>)}
        </select>
        {book && <select name="kind" key={book.id}>
          {[t("Продажа"), t("Обмен"), t("Даром")].map((label, i) => (book.type === i || (book.type === 3 && i !== 2)) && <option key={i} value={i}>{label}</option>)}
        </select>}
        <button disabled={busy || !book} className="button button-primary">{t("Я передал книгу")}</button>
      </form>
    </details>}
    {!chat && !items.length && <p>{t("Здесь появятся передачи книг из чатов.")}</p>}
    {items.filter(x => !chat || x.conversationId === chat).map(x => <article className="deal" key={x.id}>
      <strong>{x.title} · {[t("Продажа"), t("Обмен"), t("Даром")][x.kind]}</strong>
      <small>{x.partner} · {new Date(x.createdAt).toLocaleDateString()}</small>
      {!x.confirmedAt ? <>
        <p>{x.owner ? t("Ожидаем подтверждения получателя") : t("Книга уже у тебя? Подтверди только после получения.")}</p>
        {!x.owner && x.kind === 1 && <label>{t("Вторая книга по брони собеседника")}
          <select value={offers[x.id] || ''} onChange={e => setOffers({ ...offers, [x.id]:e.target.value })}>
            <option value="">{t("Без второго объявления")}</option>
            {choices.filter(a => a.status === 0 && [1,3].includes(a.type)).map(a => <option key={a.id} value={a.id}>{a.title}</option>)}
          </select></label>}
        {!x.owner && <button className="button button-primary" disabled={busy} onClick={() => send('/' + x.id + '/confirm' + (offers[x.id] ? '?offeredId=' + offers[x.id] : ''))}>{t("Книгу получил")}</button>}
        <button className="button button-danger" disabled={busy} onClick={() => send('/' + x.id + '/cancel')}>{x.owner ? t("Отменить") : t("Не получил")}</button>
      </> : x.rated ? <p>{t("✓ Отзыв сохранён")}</p> : <details>
        <summary>{t("Передача подтверждена · Оставить отзыв")}</summary>
        <form className="form-stack" onSubmit={e => {
          e.preventDefault()
          const data = new FormData(e.currentTarget)
          send('/' + x.id + '/review', { score: Number(data.get('score')), comment: data.get('comment') })
        }}>
          <select name="score" required defaultValue=""><option value="">{t("Оценка")}</option>{[5,4,3,2,1].map(n => <option key={n} value={n}>{'★'.repeat(n)}</option>)}</select>
          <input name="comment" maxLength="500" placeholder={t("Как прошла встреча?")} />
          <button className="button button-primary" disabled={busy}>{t("Опубликовать отзыв")}</button>
        </form>
      </details>}
    </article>)}
  </section>
}
