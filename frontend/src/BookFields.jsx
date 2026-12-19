import { t } from './languages.js'
import { toast } from './Settings.jsx'
import { useEffect, useState } from 'react'

export function Photos({ files, change }) {
  const [urls, setUrls] = useState([])
  useEffect(() => {
    const previews = files.map(file => URL.createObjectURL(file))
    setUrls(previews)
    return () => previews.forEach(url => URL.revokeObjectURL(url))
  }, [files])
  const pick = e => {
    const next = [...files,...e.target.files]
    e.target.value = ''
    if (next.length > 5) return toast(t("Можно выбрать до пяти фотографий"))
    if (next.some(f => f.size > 6291456 || !['image/png','image/jpeg','image/webp'].includes(f.type))) return toast(t("Выбери JPG, PNG или WEBP до 6 МБ"))
    change(next)
  }
  return <>
    <div className="photo-pick">
      <label className="button button-outline">{t("Из галереи")}<input hidden multiple type="file" accept="image/jpeg,image/png,image/webp" onChange={pick}/></label>
      <label className="button button-outline">{t("Сделать фото")}<input hidden type="file" accept="image/*" capture="environment" onChange={pick}/></label>
      <small>{files.length} / 5</small>
    </div>
    <div className="thumbs">{urls.map((url,i) => <button key={url} type="button" onClick={() => change(files.filter((_,j) => j !== i))}>
      <img src={url} alt={t("Фото книги")}/> ×
    </button>)}</div>
  </>
}

export function BookFields() {
  return <>
    <label>{t("Название книги")}<input name="title" required/></label>
    <label>{t("Автор")}<input name="author"/></label>
    <label>{t("Язык")}<input name="language" defaultValue="Русский" required/></label>
    <label>{t("Год издания")}<input name="year" type="number" min="1" max="2100"/></label>
    <label>{t("Описание")}<input name="description" maxLength="1500"/></label>
  </>
}
