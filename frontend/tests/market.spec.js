import { test, expect } from '@playwright/test'
import { randomUUID } from 'node:crypto'

const base = process.env.KITOBX_TEST_URL
test.skip(!base, 'Requires an isolated test stack')
test.use({ launchOptions: process.env.CHROME_PATH ? {executablePath: process.env.CHROME_PATH} : {} })

test('catalog opens and guest can close login', async ({page})=>{
  await page.goto(base)
  await expect(page.getByLabel('Поиск книги')).toBeVisible()
  await page.locator('.button-dark').first().click()
  await expect(page.locator('dialog input[name=email]')).toBeVisible()
  await page.keyboard.press('Escape')
  await expect(page.locator('dialog[open]')).toHaveCount(0)
})

test('buyer logs in and saves a subscription',async({page,request})=>{
  const email=randomUUID()+'@example.test',password='Aa9!'+randomUUID()
  const result=await request.post(base+'/api/v1/auth/register',{data:{email,password,fullName:'Reader'}})
  expect(result.ok()).toBeTruthy()
  await page.goto(base)
  await page.locator('.button-dark').first().click()
  await page.locator('dialog input[name=email]').fill(email)
  await page.locator('dialog input[name=password]').fill(password)
  await page.getByText('Войти в аккаунт',{exact:true}).click()
  await expect(page.locator('dialog[open]')).toHaveCount(0)
  await page.getByText('Сделки и подписки',{exact:true}).first().click()
  const panel=page.locator('.market-panel')
  await panel.getByText('Мои подписки',{exact:true}).click()
  await panel.locator('input[name=term]').fill('KitobX')
  await panel.getByText('Подписаться',{exact:true}).click()
  await expect(panel.locator('article')).toContainText('KitobX')
  await panel.getByText('Аналитика',{exact:true}).click()
  await expect(panel.getByText('CSV ↓')).toBeVisible()
  await page.setViewportSize({width:375,height:812})
  expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBeTruthy()
})
