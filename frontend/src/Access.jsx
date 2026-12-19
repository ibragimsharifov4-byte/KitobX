import { useState } from 'react'
import { api } from './api.js'
import { t } from './languages.js'

export function Recovery({ reset, Form, onLogin, onForgot, onReset }) {
  const [sent, setSent] = useState(false)
  const submit = async data => {
    if (!reset) {
      await api('auth/forgot-password', { email: data.email.trim() })
      setSent(true)
      return
    }
    if (data.password !== data.repeat) throw Error(t('Пароли не совпадают'))
    await api('auth/reset-password', { ...reset, password: data.password })
    onReset()
  }
  return <>
    <h2>{t(reset ? 'Новый пароль' : 'Забыли пароль?')}</h2>
    {sent ? <p role="status">{t('Если на эту почту зарегистрирован аккаунт с паролем, придёт ссылка. Она действует 30 минут.')}</p> :
      <Form button={t(reset ? 'Сменить пароль' : 'Отправить ссылку')} onSubmit={submit}>
        {reset ? <>
          <label>{t('Новый пароль')}<input type="password" name="password" autoComplete="new-password" minLength="6" required /></label>
          <small>{t('Используй минимум 6 символов, заглавную и строчную буквы, цифру и спецсимвол.')}</small>
          <label>{t('Повтори пароль')}<input type="password" name="repeat" autoComplete="new-password" minLength="6" required /></label>
        </> : <label>{t('Электронная почта')}<input name="email" type="email" autoComplete="email" required maxLength="254" /></label>}
      </Form>}
    <div className="actions">
      <button className="text-link" onClick={onLogin}>{t('Вернуться ко входу')}</button>
      {reset && <button className="text-link" onClick={onForgot}>{t('Запросить новую ссылку')}</button>}
    </div>
  </>
}
