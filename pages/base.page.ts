/**
 * @file base.page.ts
 * @description Abstract base page class for all Page Objects in the framework.
 * Provides common functionality, locators, and utility methods.
 * @module pages
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Abstract base page class that all page objects should extend.
 * Provides common locators for loading spinners, toast notifications, and error messages.
 *
 * @abstract
 * @example
 * ```typescript
 * export class DashboardPage extends BasePage {
 *   get urlPattern(): RegExp {
 *     return /\/dashboard/;
 *   }
 *
 *   async isLoaded(): Promise<boolean> {
 *     return await this.dashboardTitle.isVisible();
 *   }
 * }
 * ```
 */
export abstract class BasePage {
  protected readonly page: Page;

  // ============================================
  // COMMON LOCATORS - Shared across all pages
  // ============================================

  /**
   * Loading spinner locator - matches various loading indicators in the application
   * Includes Vuetify progress circular, custom loading overlays, and data-testid patterns
   */
  protected readonly loadingSpinner: Locator;

  /**
   * Toast notification locator - matches Vuetify snackbar and custom toast components
   * Used for success, warning, and error notifications
   */
  protected readonly toastNotification: Locator;

  /**
   * Error message locator - matches Vuetify alerts and custom error displays
   */
  protected readonly errorMessage: Locator;

  /**
   * Global loading overlay - full page loading indicator
   */
  protected readonly loadingOverlay: Locator;

  /**
   * Progress bar locator - linear progress indicators
   */
  protected readonly progressBar: Locator;

  constructor(page: Page) {
    this.page = page;

    // Loading indicators
    this.loadingSpinner = page.locator(
      '[data-testid="loading-spinner"], ' +
      '.v-progress-circular, ' +
      '.loading-overlay, ' +
      '.v-overlay--active .v-progress-circular, ' +
      '.loading-spinner'
    );

    this.loadingOverlay = page.locator(
      '.loading-overlay, ' +
      '.v-overlay--active, ' +
      '[data-testid="loading-overlay"]'
    );

    this.progressBar = page.locator(
      '.v-progress-linear, ' +
      '[role="progressbar"], ' +
      '[data-testid="progress-bar"]'
    );

    // Toast/Notification locators (based on NotificationSnackbar.vue)
    this.toastNotification = page.locator(
      '.v-snack, ' +
      '.v-snackbar, ' +
      '.toast-notification, ' +
      '[role="alert"]:not(.v-alert--error), ' +
      '.notify-success, ' +
      '.notify-error, ' +
      '.notify-warning'
    );

    // Error message locators
    this.errorMessage = page.locator(
      '.error-message, ' +
      '.v-alert--error, ' +
      '.v-alert--type-error, ' +
      '[data-testid="error-message"], ' +
      '.validation-error'
    );
  }

  // ============================================
  // ABSTRACT METHODS - Must be implemented by child classes
  // ============================================

  /**
   * URL pattern that identifies this page.
   * Each page must define a regex pattern that matches its URL.
   *
   * @abstract
   * @returns {RegExp} Regular expression matching the page URL
   * @example
   * get urlPattern(): RegExp {
   *   return /\/patients\/\d+\/demographics/;
   * }
   */
  abstract get urlPattern(): RegExp;

  /**
   * Verifies that the page is fully loaded and ready for interaction.
   * Each page must define its own criteria for being "loaded".
   *
   * @abstract
   * @returns {Promise<boolean>} True if page is loaded, false otherwise
   * @example
   * async isLoaded(): Promise<boolean> {
   *   return await this.pageTitle.isVisible() && await this.mainContent.isVisible();
   * }
   */
  abstract isLoaded(): Promise<boolean>;

  // ============================================
  // NAVIGATION METHODS
  // ============================================

  /**
   * Navigate to a specific URL path
   * @param path - The URL path to navigate to
   */
  async goto(path: string): Promise<void> {
    await this.page.goto(path);
    await this.page.waitForLoadState('networkidle');
  }

  /**
   * Wait for navigation to complete with optional URL pattern
   * @param urlPattern - Optional URL pattern to wait for
   */
  async waitForNavigation(urlPattern?: string): Promise<void> {
    if (urlPattern) {
      await this.page.waitForURL(urlPattern);
    }
    await this.page.waitForLoadState('networkidle');
  }

  // ============================================
  // LOADING STATE METHODS
  // ============================================

  /**
   * Wait for page to be fully loaded including network idle and loading indicators
   */
  async waitForPageLoad(): Promise<void> {
    await this.page.waitForLoadState('networkidle');
    await this.waitForLoadingToComplete();
  }

  /**
   * Wait for all loading spinners and overlays to disappear
   * @param timeout - Maximum time to wait in milliseconds (default: 30000)
   */
  async waitForLoadingToComplete(timeout: number = 30000): Promise<void> {
    // Wait for loading spinner to disappear
    await this.loadingSpinner
      .waitFor({ state: 'hidden', timeout })
      .catch(() => { /* Spinner may not exist, which is fine */ });

    // Wait for loading overlay to disappear
    await this.loadingOverlay
      .waitFor({ state: 'hidden', timeout })
      .catch(() => { /* Overlay may not exist, which is fine */ });
  }

  /**
   * Wait for network to be idle (no network activity for 500ms)
   * Replaces arbitrary waitForTimeout calls after network operations
   * @param timeout - Maximum time to wait in milliseconds (default: 10000)
   */
  async waitForNetworkIdle(timeout: number = 10000): Promise<void> {
    await this.page.waitForLoadState('networkidle', { timeout });
  }

  /**
   * Wait for a specific API response
   * Use this when you need to ensure a backend operation completes
   * @param urlPattern - URL pattern to match (string or RegExp)
   * @param timeout - Maximum time to wait in milliseconds (default: 15000)
   */
  async waitForApiResponse(urlPattern: string | RegExp, timeout: number = 15000): Promise<void> {
    await this.page.waitForResponse(
      resp => {
        const url = resp.url();
        const matches = typeof urlPattern === 'string'
          ? url.includes(urlPattern)
          : urlPattern.test(url);
        return matches && resp.status() === 200;
      },
      { timeout }
    );
  }

  /**
   * Wait for DOM to be stable (no changes for a short period)
   * Use this when waiting for dynamic content to finish loading
   * @param timeout - Maximum time to wait in milliseconds (default: 5000)
   */
  async waitForDOMStable(timeout: number = 5000): Promise<void> {
    await this.page.waitForLoadState('domcontentloaded');
    await this.page.evaluate(() => {
      return new Promise<void>(resolve => {
        let timer: number;
        const observer = new MutationObserver(() => {
          clearTimeout(timer);
          timer = window.setTimeout(() => {
            observer.disconnect();
            resolve();
          }, 200);
        });
        observer.observe(document.body, {
          childList: true,
          subtree: true,
          attributes: true
        });
        timer = window.setTimeout(() => {
          observer.disconnect();
          resolve();
        }, 200);
      });
    });
  }

  // ============================================
  // TOAST NOTIFICATION METHODS
  // ============================================

  /**
   * Get the text content of the currently visible toast notification
   * @returns Promise resolving to the toast message text
   */
  async getToastMessage(): Promise<string> {
    await this.toastNotification.waitFor({ state: 'visible', timeout: 10000 });
    return await this.toastNotification.textContent() || '';
  }

  /**
   * Wait for a toast notification to appear with specific text
   * @param text - Text to look for in the toast (partial match)
   * @param timeout - Maximum time to wait in milliseconds (default: 10000)
   */
  async waitForToastWithText(text: string, timeout: number = 10000): Promise<void> {
    await this.page.locator(`.v-snack, .toast-notification, [role="alert"]`)
      .filter({ hasText: text })
      .waitFor({ state: 'visible', timeout });
  }

  /**
   * Wait for toast notification to appear and then disappear
   * @param appearTimeout - Time to wait for toast to appear (default: 10000)
   * @param disappearTimeout - Time to wait for toast to disappear (default: 10000)
   */
  async waitForToastToComplete(appearTimeout: number = 10000, disappearTimeout: number = 10000): Promise<void> {
    await this.toastNotification.waitFor({ state: 'visible', timeout: appearTimeout });
    await this.toastNotification.waitFor({ state: 'hidden', timeout: disappearTimeout });
  }

  /**
   * Dismiss toast notification by clicking the dismiss button
   */
  async dismissToast(): Promise<void> {
    const dismissButton = this.toastNotification.getByRole('button', { name: /dismiss|close/i });
    if (await dismissButton.isVisible()) {
      await dismissButton.click();
    }
  }

  /**
   * Check if a success toast is visible
   * @returns Promise resolving to true if success toast is visible
   */
  async isSuccessToastVisible(): Promise<boolean> {
    const successToast = this.page.locator('.notify-success, .v-snack.success, [role="alert"].success');
    return await successToast.isVisible().catch(() => false);
  }

  /**
   * Check if an error toast is visible
   * @returns Promise resolving to true if error toast is visible
   */
  async isErrorToastVisible(): Promise<boolean> {
    const errorToast = this.page.locator('.notify-error, .v-snack.error, [role="alert"].error');
    return await errorToast.isVisible().catch(() => false);
  }

  /**
   * Check if a warning toast is visible
   * @returns Promise resolving to true if warning toast is visible
   */
  async isWarningToastVisible(): Promise<boolean> {
    const warningToast = this.page.locator('.notify-warning, .v-snack.warning, [role="alert"].warning');
    return await warningToast.isVisible().catch(() => false);
  }

  // ============================================
  // ERROR HANDLING METHODS
  // ============================================

  /**
   * Check if an error message is currently displayed
   * @returns Promise resolving to true if error is visible
   */
  async hasError(): Promise<boolean> {
    return await this.errorMessage.isVisible().catch(() => false);
  }

  /**
   * Get all visible error messages
   * @returns Promise resolving to array of error message texts
   */
  async getErrorMessages(): Promise<string[]> {
    const errors = await this.errorMessage.all();
    const messages: string[] = [];
    for (const error of errors) {
      const text = await error.textContent();
      if (text) {
        messages.push(text.trim());
      }
    }
    return messages;
  }

  /**
   * Wait for validation errors to appear
   * @param timeout - Maximum time to wait in milliseconds (default: 5000)
   */
  async waitForValidationErrors(timeout: number = 5000): Promise<void> {
    await this.page.locator('.v-messages__message, .validation-error, .error--text')
      .first()
      .waitFor({ state: 'visible', timeout });
  }

  // ============================================
  // ELEMENT INTERACTION METHODS
  // ============================================

  /**
   * Wait for element to be visible
   * @param locator - Element locator
   * @param timeout - Maximum time to wait in milliseconds (default: 10000)
   */
  async waitForElement(locator: Locator, timeout: number = 10000): Promise<void> {
    await locator.waitFor({ state: 'visible', timeout });
  }

  /**
   * Click element with automatic waiting
   * @param locator - Element locator to click
   */
  async clickElement(locator: Locator): Promise<void> {
    await this.waitForElement(locator);
    await locator.click();
  }

  /**
   * Fill input field with text
   * @param locator - Input field locator
   * @param text - Text to enter
   */
  async fillInput(locator: Locator, text: string): Promise<void> {
    await this.waitForElement(locator);
    await locator.fill(text);
  }

  /**
   * Get text content from an element
   * @param locator - Element locator
   * @returns Promise resolving to the text content
   */
  async getTextContent(locator: Locator): Promise<string> {
    await this.waitForElement(locator);
    return await locator.textContent() || '';
  }

  /**
   * Check if element is visible
   * @param locator - Element locator
   * @returns Promise resolving to true if visible
   */
  async isVisible(locator: Locator): Promise<boolean> {
    try {
      await locator.waitFor({ state: 'visible', timeout: 5000 });
      return true;
    } catch {
      return false;
    }
  }

  /**
   * Enter date into a date field with proper formatting
   * Handles clearing existing content and typing with delay for reliability
   * @param locator - Date field locator
   * @param text - Date text to enter (e.g., "01/15/2024")
   */
  async enterDateField(locator: Locator, text: string): Promise<void> {
    await locator.waitFor({ state: 'visible' });
    await locator.click();
    await locator.press('Control+A');
    await locator.press('Backspace');
    await locator.type(text, { delay: 30 });
    await locator.blur();
  }

  /**
   * Find and select value from a Vuetify dropdown menu
   * Handles scrolling through large lists with virtual scrolling
   * @param value - Text value to select
   * @returns Promise resolving to true if value was found and selected
   */
  async findAndSelectDropdownValue(value: string): Promise<boolean> {
    const lastElement = "//div[contains(@class,'menuable__content__active')]/div/div/div/div";
    const xpathValue = `//div[contains(@class,'fixed menuable__content__active')]/div/div/div/div[contains(text(),'${value}')]/../..`;

    while (true) {
      const lenCount = await this.page.locator(`xpath=${lastElement}`).count();
      const elementCount = await this.page.locator(`xpath=${xpathValue}`).count();

      if (elementCount === 1) {
        await this.page.locator(`xpath=${xpathValue}`).scrollIntoViewIfNeeded();
        break;
      } else {
        await this.page.locator(`xpath=(${lastElement})[${lenCount}]`).scrollIntoViewIfNeeded();
        await this.page.waitForTimeout(300);
        const lenAfter = await this.page.locator(`xpath=${lastElement}`).count();
        if (lenCount === lenAfter) {
          if (elementCount !== 1) {
            console.info(`Dropdown element not found with value: ${value}`);
            return false;
          }
          break;
        }
      }
    }

    await this.page.locator(`xpath=${xpathValue}`).click();
    console.info(`Dropdown option clicked with value: ${value}`);
    return true;
  }

  /**
   * Wait for element to appear then disappear (for transient elements like notifications)
   * @param locator - Element locator
   * @param appearTimeout - Time to wait for element to appear (default: 10000)
   * @param disappearTimeout - Time to wait for element to disappear (default: 5000)
   */
  async waitForTransientElement(locator: Locator, appearTimeout: number = 10000, disappearTimeout: number = 5000): Promise<void> {
    await locator.waitFor({ state: 'visible', timeout: appearTimeout });
    await locator.waitFor({ state: 'hidden', timeout: disappearTimeout });
  }

  // ============================================
  // SCREENSHOT & DEBUGGING METHODS
  // ============================================

  /**
   * Take a screenshot with timestamp
   * @param name - Descriptive name for the screenshot
   */
  async takeScreenshot(name: string): Promise<void> {
    await this.page.screenshot({
      path: `screenshots/${name}-${Date.now()}.png`,
      fullPage: true
    });
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert that the page is loaded (using child class's isLoaded implementation)
   * @param timeout - Maximum time to wait for page to load (default: 30000)
   */
  async expectPageLoaded(timeout: number = 30000): Promise<void> {
    const startTime = Date.now();
    while (Date.now() - startTime < timeout) {
      if (await this.isLoaded()) {
        return;
      }
      await this.page.waitForTimeout(100);
    }
    throw new Error(`Page did not load within ${timeout}ms`);
  }

  /**
   * Assert that the URL matches the page's URL pattern
   */
  async expectCorrectUrl(): Promise<void> {
    await expect(this.page).toHaveURL(this.urlPattern);
  }

  /**
   * Assert that no error messages are displayed
   */
  async expectNoErrors(): Promise<void> {
    await expect(this.errorMessage).not.toBeVisible();
  }
}
