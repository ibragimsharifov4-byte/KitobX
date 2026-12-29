import { isbn } from './isbn.js'
import { api } from './api.js'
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
  const [busy,setBusy]=useState(false)
  async function lookup(input) {
    const code=isbn(input.value)
    input.setCustomValidity(input.value && !code?t('Проверь ISBN'):'')
    if(!code){input.reportValidity();return}
    input.value=code
    const form=input.form
    try {
      const page=await api('books/page?isbn='+code)
      const book=page.items.find(b=>isbn(b.isbn||'')===code)
      if(!book)return toast(t('Книга не найдена'))
      if(!form.isConnected||input.value!==code)return
      for(const key of ['title','author','year','language','description']){
        const field=form.elements.namedItem(key)
        if(field&&!field.value)field.value=book[key==='author'?'authorName':key]||''
      }
    } catch(e){toast(e.message)}
  }
  async function scan(e) {
    const file=e.target.files[0], form=e.target.form
    e.target.value=''
    if(!file)return
    if(file.size>6291456 || !['image/jpeg','image/png','image/webp'].includes(file.type))return toast(t('Выбери JPG, PNG или WEBP до 6 МБ'))
    setBusy(true)
    let worker,timer,image,expired=false
    try {
      image=await createImageBitmap(file)
      if(image.width*image.height>24000000)throw Error()
      if(window.BarcodeDetector){
        const codes=await new BarcodeDetector({formats:['ean_13']}).detect(image).catch(()=>[])
        const code=codes.map(x=>isbn(x.rawValue)).find(Boolean)
        if(code){const field=form.elements.namedItem('isbn');field.value=code;await lookup(field);return}
      }
      const {createWorker}=await import('tesseract.js')
      const run=async()=>{
        worker=await createWorker(['rus','eng'],1,{workerPath:'/ocr/worker.min.js',corePath:'/ocr/core.js',langPath:'/ocr'})
        if(expired){await worker.terminate();return []}
        const {data}=await worker.recognize(file)
        return data.text.split('\n').map(x=>x.trim()).filter(x=>x.length>2)
      }
      const lines=await Promise.race([run(),new Promise((_,reject)=>{timer=setTimeout(()=>{expired=true;reject()},45000)})])
      if(!lines.length)throw Error()
      if(!form.isConnected)return
      for(const [i,key] of ['title','author'].entries()){
        const field=form.elements.namedItem(key)
        if(!field.value)field.value=lines[i]||''
      }
      toast(t('Проверь название и автора'))
    }catch{toast(t('Не удалось распознать обложку'))}
    finally{clearTimeout(timer);image?.close();worker?.terminate();setBusy(false)}
  }
  return <>
    <details><summary>{t('Заполнить по фото или ISBN')}</summary>
      <label>ISBN<input name="isbn" maxLength="24" onChange={e=>e.target.setCustomValidity(!e.target.value||isbn(e.target.value)?'':t('Проверь ISBN'))} onBlur={e=>{if(e.target.value)lookup(e.target)}} /></label>
      <label className="button button-outline">{busy?t('Загрузка…'):t('Распознать обложку')}<input disabled={busy} hidden type="file" accept="image/jpeg,image/png,image/webp" onChange={scan}/></label>
    </details>
    <label>{t("Название книги")}<input name="title" required/></label>
    <label>{t("Автор")}<input name="author"/></label>
    <label>{t("Язык")}<input name="language" defaultValue="Русский" required/></label>
    <label>{t("Год издания")}<input name="year" type="number" min="1" max="2100"/></label>
    <label>{t("Описание")}<input name="description" maxLength="1500"/></label>
  </>
}
