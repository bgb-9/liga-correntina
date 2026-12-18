import { expect, test } from '@playwright/test'

test('la portada muestra los 8 equipos', async ({ page }) => {
  await page.goto('/')

  await expect(page.getByRole('list', { name: 'Equipos' }).getByRole('listitem')).toHaveCount(8)
})

test('HU-1 muestra tarjetas con resultados, empates y pendientes', async ({ page }) => {
  await page.goto('/')

  await expect(page.getByRole('article')).toHaveCount(12)
  await expect(page.getByLabelText('Ganador: Camba Cuá FC')).toBeVisible()
  await expect(page.getByText('Empate').first()).toBeVisible()
  await expect(page.getByText('Pendiente').first()).toBeVisible()
})
