/**
 * Seed test for Playwright Agents
 * This test sets up the environment and serves as an example for agent-generated tests
 */
import { test, expect } from '../fixtures';

test('seed - setup authenticated session @setup', async ({ page }) => {
  // This test uses the saved authentication state
  await page.goto('/dashboard');
  
  // Verify successful authentication
  await expect(page).toHaveURL(/.*dashboard/);
  await expect(page.getByRole('heading', { name: 'Dashboard' })).toBeVisible();
  
  // Verify user is logged in
  await expect(page.getByRole('button', { name: 'Profile' })).toBeVisible();
});
