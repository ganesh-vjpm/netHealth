/**
 * Page Object Helper Utilities
 * Common helper functions for page object interactions
 */

import { Page, Locator } from '@playwright/test';

/**
 * Wait for network to be idle
 */
export async function waitForNetworkIdle(page: Page, timeout: number = 5000): Promise<void> {
  await page.waitForLoadState('networkidle', { timeout });
}

/**
 * Wait for a specific element and then click it
 */
export async function waitAndClick(locator: Locator, timeout: number = 10000): Promise<void> {
  await locator.waitFor({ state: 'visible', timeout });
  await locator.click();
}

/**
 * Fill an input field with retry logic
 */
export async function fillWithRetry(
  locator: Locator,
  text: string,
  retries: number = 3
): Promise<void> {
  for (let i = 0; i < retries; i++) {
    try {
      await locator.waitFor({ state: 'visible', timeout: 5000 });
      await locator.fill(text);
      return;
    } catch (error) {
      if (i === retries - 1) throw error;
      await new Promise(resolve => setTimeout(resolve, 1000));
    }
  }
}

/**
 * Scroll element into view before interacting
 */
export async function scrollIntoView(locator: Locator): Promise<void> {
  await locator.scrollIntoViewIfNeeded();
}

/**
 * Get text content with trimming
 */
export async function getTrimmedText(locator: Locator): Promise<string> {
  const text = await locator.textContent();
  return text?.trim() || '';
}

/**
 * Check if element exists (doesn't throw if not found)
 */
export async function elementExists(locator: Locator, timeout: number = 2000): Promise<boolean> {
  try {
    await locator.waitFor({ state: 'attached', timeout });
    return true;
  } catch {
    return false;
  }
}

/**
 * Wait for element to disappear
 */
export async function waitForElementToDisappear(
  locator: Locator,
  timeout: number = 10000
): Promise<void> {
  await locator.waitFor({ state: 'hidden', timeout });
}

/**
 * Select dropdown option by visible text
 */
export async function selectByLabel(
  selectLocator: Locator,
  label: string
): Promise<void> {
  await selectLocator.selectOption({ label });
}

/**
 * Take screenshot with timestamp
 */
export async function takeTimestampedScreenshot(
  page: Page,
  name: string,
  dir: string = 'screenshots'
): Promise<void> {
  const timestamp = new Date().toISOString().replace(/[:.]/g, '-');
  await page.screenshot({
    path: `${dir}/${name}-${timestamp}.png`,
    fullPage: true
  });
}

/**
 * Handle popup windows
 */
export async function handlePopup(
  page: Page,
  triggerAction: () => Promise<void>
): Promise<Page> {
  const popupPromise = page.waitForEvent('popup');
  await triggerAction();
  const popup = await popupPromise;
  await popup.waitForLoadState('load');
  return popup;
}

/**
 * Retry an action multiple times
 */
export async function retryAction<T>(
  action: () => Promise<T>,
  retries: number = 3,
  delayMs: number = 1000
): Promise<T> {
  for (let i = 0; i < retries; i++) {
    try {
      return await action();
    } catch (error) {
      if (i === retries - 1) throw error;
      await new Promise(resolve => setTimeout(resolve, delayMs));
    }
  }
  throw new Error('Retry action failed');
}
