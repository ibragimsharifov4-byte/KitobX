import { useEffect, useState } from 'react'
import { api } from './api.js'
import { t } from './languages.js'
import { toast } from './Settings.jsx'
import './market.css'

const tabs = ['Бронирования','Предложения цены','Мои подписки','Обмен книгами','Аналитика']
const status = { pending:'Ожидает ответа', approved:'Подтверждено', rejected:'Отклонено', cancelled:'Отменено', expired:'Срок истёк', completed:'Завершено', handover:'Передача', accepted:'Принято', countered:'Встречная цена', closed:'Закрыто' }
const date = value => new Date(value).toLocaleString(document.documentElement.lang)
const watch = {term:'', city:'', maxPrice:null, sellerId:null, paused:false}

export function ListingTools({ad, token, mine}) {
  const [info,set] = useState(null)
  const [busy,lock] = useState(false)
  const load = () => api('market/listing/'+ad.id).then(set)
  useEffect(() => { load().catch(e=>toast(e.message)) }, [ad.id,ad.price])
  async function send(action) {
    lock(true)
    try { await action(); await load(); toast(t('Сохранено')) }
    catch(e){ toast(e.message) }
    finally { lock(false) }
  }
  if (!info?.prices) return null
  const old = info.prices[0]?.oldPrice
  return <div className="market-tools">
    {info.prices.length > 0 && <details><summary>{t('История цены')} {old > ad.price && <b>−{Math.round(100*(old-ad.price)/old)}%</b>}</summary>
      {info.prices.map(p=><p key={p.changedAt}>{date(p.changedAt)} · {p.oldPrice} → {p.newPrice} TJS
        <meter min="0" max={Math.max(1,...info.prices.map(x=>x.newPrice))} value={p.newPrice}/></p>)}</details>}
    {token && !mine && <>
      <button className="button button-outline" disabled={busy} onClick={()=>send(()=>info.watchId
        ? api('market/watches/'+info.watchId,null,'DELETE')
        : api('market/watches/0',{...watch,sellerId:ad.userId},'PUT'))}>{t(info.watchId?'Отписаться':'Подписаться')} · {info.followers}</button>
      {ad.status===0 && [0,3].includes(ad.type) && <details><summary>{t('Предложить цену')}</summary>
        <form onSubmit={e=>{ e.preventDefault(); const amount=+e.currentTarget.elements.amount.value; send(()=>api('market/offers/send',{listingId:ad.id,amount})) }}>
          <input type="number" aria-label="TJS" name="amount" min="0.01" max="10000000" step="0.01" placeholder="TJS" required/>
          <button disabled={busy} className="button button-primary">{t('Отправить')}</button>
        </form></details>}
    </>}
  </div>
}

export function Suggestions({q}) {
  const [list,set]=useState([])
  useEffect(()=>{
    set([])
    if(q.trim().length<2) return
    const request=new AbortController()
    const timer=setTimeout(()=>api('market/suggest?q='+encodeURIComponent(q.trim()),null,'GET',request.signal).then(set).catch(()=>{}),300)
    return ()=>{clearTimeout(timer);request.abort()}
  },[q])
  return <datalist id="titles">{[...new Set(list)].map(v=><option key={v} value={v}/>)}</datalist>
}

function Stats({data}) {
  const total=data.listings.reduce((n,x)=>n+x.viewsCount,0)
  function exportCsv(){
    const rows=data.listings.map(x=>[x.id,x.viewsCount,x.favorites,x.holds,x.deals].join(','))
    const a=document.createElement('a')
    a.href=URL.createObjectURL(new Blob([['id,views_total,favorites,reservations,deals',...rows].join('\n')],{type:'text/csv'}))
    a.download='kitobx.csv';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000)
  }
  return <>
    <article><strong>{t('Просмотры за всё время')} · {total}</strong><span>{t('Завершено')} · {data.completed}</span><span>{t('Подписчики')} · {data.followers}</span>
      <button onClick={exportCsv}>CSV ↓</button></article>
    {data.daily.map(d=><div key={d.day}>{new Date(d.day).toLocaleDateString()} <meter value={d.count} max={data.completed}/> {d.count}</div>)}
    {data.listings.map(x=><article key={x.id}><b>{x.title}</b><span>{t('Просмотры за всё время')} · {x.viewsCount}</span>
      <span>{t('Избранное')} · {x.favorites}</span><span>{t('Бронирования')} · {x.holds}</span><span>{t('Завершено')} · {x.deals}</span></article>)}
  </>
}

export default function Market({fields,refresh}) {
  const [tab,select]=useState(0)
  const [days,period]=useState(30)
  const [data,set]=useState(null)
  const [revision,reload]=useState(0)
  const [busy,lock]=useState(false)
  const [edit,change]=useState(null)
  const [error,fail]=useState('')
  useEffect(()=>{
    const req=new AbortController()
    set(null);fail('')
    api(tab===4?'market/stats?days='+days:tab===3?'market/cycles':'market',null,'GET',req.signal)
      .then(set).catch(e=>{if(!req.signal.aborted)fail(e.message)})
    return ()=>req.abort()
  },[tab,days,revision])
  async function act(path,body={},method='POST'){
    lock(true)
    try { await api(path,body,method); change(null); reload(n=>n+1); toast(t('Сохранено')); await refresh() }
    catch(e){toast(e.message)}
    finally{lock(false)}
  }
  const rows=tab===3?data:data?.[['holds','offers','watches'][tab]]
  const initial=edit||{...watch,term:fields.search,city:fields.city||'',maxPrice:fields.maxPrice||null}
  return <section className="market-panel">
    <h2>{t('Сделки и подписки')}</h2>
    <nav>{tabs.map((name,i)=><button key={name} aria-pressed={i===tab} onClick={()=>{if(i!==tab){set(null);select(i)}}}>{t(name)}</button>)}</nav>
    {tab===4 && <select aria-label={t('Период')} value={days} onChange={e=>period(+e.target.value)}>{[1,7,30,90].map(n=><option key={n} value={n}>{n} · {t('Дней')}</option>)}</select>}
    {tab===2 && <form key={initial.id||0} onSubmit={e=>{
      e.preventDefault()
      const f=Object.fromEntries(new FormData(e.currentTarget))
      act('market/watches/'+(initial.id||0),{...initial,...f,maxPrice:f.maxPrice?+f.maxPrice:null},'PUT')
    }}>
      <input name="term" placeholder={t('Книга')} defaultValue={initial.term}/>
      <input name="city" placeholder={t('Город')} defaultValue={initial.city}/>
      <input name="maxPrice" type="number" min="0" step="0.01" placeholder={t('Цена до')} defaultValue={initial.maxPrice??''}/>
      <button disabled={busy}>{t(edit?'Сохранить':'Подписаться')}</button>
      {edit && <button type="button" onClick={()=>change(null)}>{t('Отмена')}</button>}
    </form>}
    {error?<p role="alert">{error}</p>:!data?<p role="status">{t('Загрузка…')}</p>:tab===4?<Stats data={data}/>:!rows?.length?<p>{t('Пока ничего нет')}</p>:rows.map(x=>{
      const path='reservations/'+x.listingId
      const offer=(action,amount=x.amount)=>act('market/offers/'+action,{listingId:x.listingId,previousId:x.id,amount})
      return <article key={x.id||x.key}>
        {x.title && <a href={'/?ad='+x.listingId}>{x.title}</a>}
        {x.amount && <strong>{x.amount} TJS</strong>}
        {x.status && <small>{t(status[x.status.toLowerCase()])} · {date(x.expiresAt)}</small>}
        {tab===0 && x.seller && x.status==='pending' && <>
          <button disabled={busy} onClick={()=>act(path+'/'+x.id+'/approve')}>{t('Принять')} · 24h</button>
          <button disabled={busy} onClick={()=>act(path+'/'+x.id+'/reject')}>{t('Отклонить')}</button></>}
        {tab===0 && !x.seller && ['pending','approved'].includes(x.status) && <button disabled={busy} onClick={()=>act(path,null,'DELETE')}>{t('Отменить бронь')}</button>}
        {tab===1 && !x.mine && x.status==='Pending' && <>
          <button disabled={busy} onClick={()=>offer('accept')}>{t('Принять')}</button>
          <button disabled={busy} onClick={()=>offer('reject')}>{t('Отклонить')}</button>
          <form onSubmit={e=>{e.preventDefault();offer('send',+e.currentTarget.elements.amount.value)}}>
            <input required name="amount" type="number" step="0.01" min="0.01" placeholder="TJS"/><button disabled={busy}>{t('Встречная цена')}</button>
          </form></>}
        {tab===2 && <>
          <b>{x.seller||[x.term,x.city,x.maxPrice!=null?x.maxPrice+' TJS':''].filter(Boolean).join(' · ')}</b>
          {!x.sellerId && <button onClick={()=>change(x)}>{t('Изменить')}</button>}
          <button disabled={busy} onClick={()=>act('market/watches/'+x.id,{...x,paused:!x.paused},'PUT')}>{t(x.paused?'Возобновить':'Пауза')}</button>
          <button disabled={busy} onClick={()=>act('market/watches/'+x.id,null,'DELETE')}>{t('Отписаться')}</button></>}
        {tab===3 && <>
          <a href={'/?ad='+x.listingId}>{x.titles.join(' → ')}</a><span>{t('Принято')} · {x.accepted}/{x.titles.length}</span>
          {!x.mine && [true,false].map(v=><button disabled={busy} key={String(v)} onClick={()=>act('market/cycles/'+x.key+'?accept='+v)}>{t(v?'Принять':'Отклонить')}</button>)}</>}
      </article>
    })}
  </section>
}

export function ChatOffers({person}) {
  const [offers,set]=useState([])
  useEffect(()=>{
    const req=new AbortController()
    api('market',null,'GET',req.signal).then(data=>set(data.offers.filter(o=>o.partnerId===person))).catch(()=>{})
    return ()=>req.abort()
  },[person])
  if(!offers.length)return null
  return <details className="market-tools"><summary>{t('Предложения цены')} · {offers.length}</summary>
    {offers.map(o=><p key={o.id}>{o.title} · {o.amount} TJS · {t(status[o.status.toLowerCase()])}</p>)}</details>
}
