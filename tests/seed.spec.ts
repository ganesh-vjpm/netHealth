import { test, expect } from '../fixtures';

test('seed - setup authenticated session @setup', async ({ page }) => {
  // This test uses the saved authentication state
  await page.goto('/dashboard');

  });