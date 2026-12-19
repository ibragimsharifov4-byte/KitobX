import { Camera, Trash2, Star, UserRound, Check, LoaderCircle } from 'lucide-react'
import { t } from './languages.js'
import { useEffect, useState, useRef } from 'react'
import { api } from './api.js'
import { userId } from './Chat.jsx'
import Handovers from './Handovers.jsx'

export const statuses = [t("Активно"), t("Забронировано"), t("Продано"), t("Закрыто"), t("Обменено"), t("Подарено")]

export function Reader({ id, version, profile }) {
  const [person, setPerson] = useState(null)
  useEffect(() => {
    if (id) api('community/reader/' + id).then(setPerson).catch(() => setPerson(false))
  }, [id, version])
  if (!person) return profile ? <small>{person === false ? t("Оценки недоступны") : t("Загружаем профиль…")}</small> : null
  const reviews = person.reviews
  const average = reviews.length && reviews.reduce((sum, x) => sum + x.score, 0) / reviews.length
  return <section className="reader">
    {!profile && <><div className="person">
      {person.avatarUrl && <img src={person.avatarUrl} alt="" />}
      <div><strong>{person.name}</strong><small>{person.city}</small></div>
    </div>
    <p>{person.bio}</p></>}
    <div className="badges">
      {person.exchanges > 0 && <span>{t("Первый обмен")}</span>}
      {person.gifts >= 5 && <span>{t("Подарил 5 книг")}</span>}
      {reviews.length >= 3 && average >= 4.5 && <span>{t("Надёжный читатель")}</span>}
      {person.total >= 10 && <span>{t("Книжный эксперт")}</span>}
    </div>
    <details><summary>{profile ? <><Star />{reviews.length ? average.toFixed(1) : t("Пока нет оценок")} · {t("Отзывов")}: {reviews.length}</> : reviews.length ? '★ ' + average.toFixed(1) + ' · ' + reviews.length : t("Пока нет оценок")}</summary>
      <small>{t("Учитываются только отзывы после подтверждения обеих сторон.")}</small>
      {reviews.map((r,i) => <p key={i}>{'★'.repeat(r.score)} · {r.title}<br/>{r.comment}</p>)}
    </details>
  </section>
}

export function Account({ me, ads, items, reload, openAd, cityOptions, tab }) {
  const [error, setError] = useState('')
  const [saved, setSaved] = useState(false)
  const [busy, setBusy] = useState(false)
  const input = useRef(null)
  const [preview, setPreview] = useState(null)
  const [photoError, setPhotoError] = useState('')
  const [brokenPhoto, setBrokenPhoto] = useState('')
  const [uploading, setUploading] = useState(false)
  const [nameError, setNameError] = useState(false)
  useEffect(() => {
    if (preview?.startsWith('blob:')) return () => URL.revokeObjectURL(preview)
  }, [preview])
  if (!me) return <p>{t("Загружаем профиль…")}</p>
  const run = async action => {
    setBusy(true)
    setError('')
    try { await action(); await reload() }
    catch (e) { setError(e.message) }
    finally { setBusy(false) }
  }
  const avatar = preview ?? me.avatarUrl
  const clearPhoto = (value, message = '') => {
    input.current.value = ''
    setPreview(value)
    setPhotoError(message)
    setSaved(false)
  }
  const pickPhoto = e => {
    const file = e.target.files[0]
    if (!file) return
    if (file.size < 12 || file.size > 6291456 || !['image/jpeg','image/png','image/webp'].includes(file.type))
      return clearPhoto(null, t("Выбери JPG, PNG или WEBP до 6 МБ"))
    setPhotoError('')
    setPreview(URL.createObjectURL(file))
  }
  const save = e => {
    e.preventDefault()
    const data = new FormData(e.currentTarget)
    if (!String(data.get('name')).trim()) return setNameError(true)
    setSaved(false)
    run(async () => {
      let avatarUrl = avatar || ''
      if (data.get('file').size) {
        setUploading(true)
        try { avatarUrl = await api('bookimages/avatar', data) }
        finally { setUploading(false) }
      }
      await api('community/me', { name: data.get('name'), city: data.get('city'), bio: data.get('bio'), avatarUrl }, 'PUT')
      clearPhoto(avatarUrl)
      setSaved(true)
    })
  }
  const list = ads.filter(a => tab === 1 ? a.userId === userId() : me.favorites.some(f => f.bookListingId === a.id))
  const titles = [t("Профиль"), t("Мои книги"), t("Избранное"), t("Хочу прочитать"), t("Передачи")]
  return <div className="account">
    <h2>{titles[tab]}</h2>
    {tab === 0 && <header className="account-header">
      <div className="account-avatar">
        {avatar && avatar !== brokenPhoto ? <img src={avatar} alt={t("Фото профиля")} onError={() => {
          if (avatar.startsWith('blob:')) clearPhoto(null, t("Не удалось открыть фото"))
          else setBrokenPhoto(avatar)
        }}/> : me.name?.trim()[0]?.toUpperCase() || <UserRound />}
      </div>
      <div className="account-identity">
        <strong>{me.name}</strong>
        <Reader id={userId()} version={me} profile />
      </div>
      <div className="photo-actions">
        <button type="button" disabled={busy} onClick={() => input.current.click()}><Camera />{avatar ? t("Изменить фото") : t("Загрузить фото")}</button>
        {avatar && <button type="button" disabled={busy} onClick={() => clearPhoto('')}><Trash2 />{t("Удалить фото")}</button>}
        <small>{t("Выбери JPG, PNG или WEBP до 6 МБ")}</small>
        {photoError && <span role="alert">{photoError}</span>}
        {avatar && avatar === brokenPhoto && <span role="alert">{t("Не удалось открыть фото")}</span>}
      </div>
    </header>}
    {error && <p role="alert">{error}</p>}
    {tab === 0 && <form className="account-form" onChange={() => { setSaved(false); setError('') }} onSubmit={save}>
      <input hidden ref={input} type="file" name="file" accept="image/jpeg,image/png,image/webp" onChange={pickPhoto}/>
      <h3>{t("Личная информация")}</h3>
      <label>{t("Имя")}
        <input name="name" required maxLength="70" defaultValue={me.name} placeholder={t("Введите имя")} aria-invalid={nameError}
          onInvalid={() => setNameError(true)} onChange={() => setNameError(false)} disabled={busy}/>
        {nameError && <span role="alert">{t("Введите имя")}</span>}
      </label>
      <label>{t("Город")}<select name="city" disabled={busy} defaultValue={me.city || ''}><option value="">{t("Не указан")}</option>{cityOptions}</select></label>
      <label className="account-bio">{t("О себе")}<textarea name="bio" rows="3" disabled={busy} maxLength="500" placeholder={t("Какие книги вы любите?")} defaultValue={me.bio}/></label>
      <button disabled={busy} className="account-save" aria-live="polite">
        {busy ? <LoaderCircle /> : <Check />}
        {uploading ? t("Загрузка фото…") : busy ? t("Сохраняю…") : saved ? t("Сохранено ✓").replace(' ✓','') : t("Сохранить")}
      </button>
    </form>}
    {(tab === 1 || tab === 2) && <>
      {!list.length && <p>{t("Здесь пока нет книг.")}</p>}
      {list.map(a => <button className="offer row" key={a.id} onClick={() => openAd(a)}>
        {a.photoUrl && <img src={a.photoUrl} alt=""/>}{a.title}<small>{statuses[a.status]} ↗</small>
      </button>)}
    </>}
    {tab === 3 && <>
      <p>{t("Добавь название. Сообщим, когда появится подходящая книга.")}</p>
      <form className="chat-send" onSubmit={e => {
        e.preventDefault()
        const form = e.currentTarget
        run(async () => { await api('community/wishes', { title: form.elements.book.value }); form.reset() })
      }}>
        <input name="book" required minLength="2" maxLength="150" placeholder={t("Название книги")}/>
        <button disabled={busy} className="button button-primary">{t("Добавить")}</button>
      </form>
      {me.wishes.map(w => <div key={w.id} className="offer">{w.title}<button onClick={() => run(() => api('community/wishes/' + w.id, null, 'DELETE'))}>{t("Убрать")}</button></div>)}
      <h3>{t("Взаимный обмен")}</h3>
      <small>{t("Ищем тех, кто предлагает желаемую книгу и ищет одну из твоих.")}</small>
      {me.matches.map((m,i) => <button className="offer row" key={i} onClick={() => openAd(ads.find(a => a.id === m.id), m.offered)}>{m.title} ⇄ {m.offered} ↗</button>)}
    </>}
    {tab === 4 && <Handovers items={items} ads={ads} reload={reload} />}
  </div>
}
