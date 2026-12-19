export function session() {
  const token = localStorage.getItem('token')
  if (!token) return null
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

export async function api(url, body, method) {
  const token = url.startsWith('auth/') ? null : session()?.token
  const isFile = body instanceof FormData
  const headers = isFile ? {} : { 'Content-Type': 'application/json' }
  if (token) headers.Authorization = 'Bearer ' + token
  const res = await fetch('/api/' + url, { method: method || (body ? 'POST' : 'GET'), headers, body: isFile ? body : body && JSON.stringify(body) })
  if (res.status === 429) throw new Error('Слишком много запросов. Подожди минуту.')
  const json = await res.json().catch(() => null)
  if (res.status === 401 || json?.statusCode === 401) {
    if (token && token === localStorage.getItem('token') && url !== 'auth/login') {
      localStorage.removeItem('token')
      window.dispatchEvent(new Event('logout'))
    }
    throw new Error(url === 'auth/login' ? 'Проверь почту и пароль' : 'Войди снова')
  }
  if (res.status === 204) return
  if (!json) throw new Error('Сервер недоступен')
  if (!res.ok || json.statusCode >= 400) throw new Error(json.message || json.title || 'Ошибка запроса')
  return json.data
}
