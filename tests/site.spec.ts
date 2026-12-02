import { test, expect } from '@playwright/test';
import AxeBuilder from '@axe-core/playwright';

const PRIMARY_ROUTES = ['./', './features', './ecosystem', './privacy', './docs', './changelog', './download'];

test.describe('Ivo Website Quality Gates', () => {
  for (const route of PRIMARY_ROUTES) {
    test(`renders ${route} cleanly and passes axe-core a11y`, async ({ page }) => {
      const response = await page.goto(route);
      expect(response?.status()).toBe(200);

      const accessibilityScanResults = await new AxeBuilder({ page }).analyze();
      expect(accessibilityScanResults.violations).toEqual([]);
    });
  }

  test('interactive workspace demo switches between Chat, Code, and Blub', async ({ page }) => {
    await page.goto('./');
    await page.getByRole('button', { name: 'Code', exact: true }).click();
    await expect(page.getByText('Editor & Integrated Terminal')).toBeVisible();
    await page.getByRole('button', { name: 'Blub (Offline)' }).click();
    await expect(page.getByText(/I live right here in Ivo/i)).toBeVisible();
  });

  test('handles 404 route gracefully', async ({ page }) => {
    const response = await page.goto('./non-existent-route-12345');
    expect(response?.status()).toBe(404);
    await expect(page.getByRole('heading', { name: 'Page not found' })).toBeVisible();
  });

  test('respects prefers-reduced-motion', async ({ page }) => {
    await page.emulateMedia({ reducedMotion: 'reduce' });
    await page.goto('./');
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
  });

  test('keyboard navigation reaches skip link', async ({ page }) => {
    await page.goto('./');
    await page.keyboard.press('Tab');
    const skipLink = page.getByRole('link', { name: 'Skip to main content' });
    await expect(skipLink).toBeFocused();
  });
});
