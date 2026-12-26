import { t } from './languages.js'

export function session() {
  const token = localStorage.getItem('token')
  if (!token) return null
  if (token.startsWith('session:')) {
    const [, id, time] = token.split(':')
    if (id && Number(time) > Date.now()) return { token, id, expires: Number(time) }
    localStorage.removeItem('token')
    return null
  }
  try {
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const data = JSON.parse(atob(payload))
    const id = data['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
    const expires = data.exp * 1000
    if (id && expires > Date.now()) return { token, id, expires }
  } catch {}
  localStorage.removeItem('token')
  return null
}

export function authHeaders(token) {
  return token && !token.startsWith('session:') ? { Authorization: 'Bearer ' + token } : { 'X-KitobX': 'browser' }
}

export async function pages(url, signal) {
  const rows = []
  for (let page = 1; ; page++) {
    const result = await api(url + (url.includes('?') ? '&' : '?') + 'PageSize=100&PageNumber=' + page, null, 'GET', signal)
    rows.push(...result.items)
    if (!result.hasNextPage) return rows
  }
}

export async function api(url, body, method, signal) {
  const token = url.startsWith('auth/') ? null : session()?.token
  const isFile = body instanceof FormData
  const headers = isFile ? {} : { 'Content-Type': 'application/json' }
  if (token || url === 'auth/login' || url === 'auth/refresh' || url === 'auth/logout') Object.assign(headers, authHeaders(token))
  let res
  try {
    res = await fetch('/api/v1/' + url, { method: method || (body ? 'POST' : 'GET'), headers, signal, keepalive: url === 'auth/logout', body: isFile ? body : body && JSON.stringify(body) })
  } catch (error) {
    if (error.name === 'AbortError') throw error
    throw new Error(t('Сервер недоступен'))
  }
  if (res.status === 429) throw new Error(t('Слишком много запросов. Подожди минуту.'))
  const json = await res.json().catch(() => null)
  if (res.status === 401 || json?.statusCode === 401) {
    if (token && token === localStorage.getItem('token') && url !== 'auth/login') {
      localStorage.removeItem('token')
      window.dispatchEvent(new Event('logout'))
    }
    throw new Error(t(url === 'auth/login' ? 'Проверь почту и пароль' : 'Войди снова'))
  }
  if (res.status === 204) return
  if (!json) throw new Error(t(res.status === 403 ? 'Нет доступа' : 'Сервер недоступен'))
  if (!res.ok || json.statusCode >= 400) throw new Error(t(json.message || json.title || 'Ошибка запроса'))
  return json.data
}
