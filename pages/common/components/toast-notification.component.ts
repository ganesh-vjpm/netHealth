/**
 * @file toast-notification.component.ts
 * @description Component wrapper for toast notification interactions.
 * Handles Vuetify v-snackbar and custom notification components.
 * @module pages/common/components
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/App/NotificationSnackbar.vue
 * - xfit/NetHealth.EHR.Web/App/Components/App/NotificationContainer.vue
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Notification types matching the application's NotificationType enum
 */
export enum NotificationType {
  Success = 'success',
  Warning = 'warning',
  Error = 'error',
  Info = 'info'
}

/**
 * Configuration options for ToastNotificationComponent
 */
export interface ToastNotificationOptions {
  /** Timeout for waiting for notifications in milliseconds */
  timeout?: number;
  /** Whether to auto-dismiss notifications */
  autoDismissTimeout?: number;
}

/**
 * Component wrapper for interacting with toast notifications.
 * Supports Vuetify v-snackbar and custom NotificationSnackbar components.
 *
 * @example
 * ```typescript
 * const toast = new ToastNotificationComponent(page);
 * await toast.waitForNotification();
 * const message = await toast.getMessage();
 * await toast.dismiss();
 * ```
 */
export class ToastNotificationComponent {
  protected readonly page: Page;
  protected readonly options: ToastNotificationOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** Main notification container */
  readonly container: Locator;

  /** Success notification */
  readonly successNotification: Locator;

  /** Warning notification */
  readonly warningNotification: Locator;

  /** Error notification */
  readonly errorNotification: Locator;

  /** Info notification */
  readonly infoNotification: Locator;

  /** Notification title */
  readonly title: Locator;

  /** Notification message body */
  readonly message: Locator;

  /** Extended message (details) */
  readonly extendedMessage: Locator;

  /** Dismiss button */
  readonly dismissButton: Locator;

  /** Details/View More button */
  readonly detailsButton: Locator;

  /** Notification icon */
  readonly icon: Locator;

  constructor(page: Page, options: ToastNotificationOptions = {}) {
    this.page = page;
    this.options = {
      timeout: 10000,
      autoDismissTimeout: 5000,
      ...options
    };

    // Main container (matches NotificationSnackbar.vue structure)
    this.container = page.locator(
      '.v-snack, ' +
      '.v-snackbar, ' +
      '[role="alert"], ' +
      '.toast-notification'
    );

    // Type-specific notifications
    this.successNotification = page.locator('.notify-success, .v-snack--success, [role="alert"].success');
    this.warningNotification = page.locator('.notify-warning, .v-snack--warning, [role="alert"].warning');
    this.errorNotification = page.locator('.notify-error, .v-snack--error, [role="alert"].error');
    this.infoNotification = page.locator('.notify-info, .v-snack--info, [role="alert"].info');

    // Content elements (based on NotificationSnackbar.vue)
    this.title = this.container.locator('.notify-title, strong');
    this.message = this.container.locator('.notify-body, .v-snack__content');
    this.extendedMessage = this.container.locator('.notify-body-extended');
    this.dismissButton = this.container.getByRole('button', { name: /dismiss|close/i });
    this.detailsButton = this.container.getByRole('button', { name: /details|view more/i });
    this.icon = this.container.locator('.notify-icon, .v-icon');
  }

  // ============================================
  // WAIT METHODS
  // ============================================

  /**
   * Wait for any notification to appear
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForNotification(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.container.waitFor({ state: 'visible', timeout: waitTimeout });
  }

  /**
   * Wait for a notification with specific text
   * @param text - Text to look for (partial match)
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForNotificationWithText(text: string, timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.container.filter({ hasText: text }).waitFor({ state: 'visible', timeout: waitTimeout });
  }

  /**
   * Wait for a success notification
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForSuccess(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.successNotification.waitFor({ state: 'visible', timeout: waitTimeout });
  }

  /**
   * Wait for a warning notification
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForWarning(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.warningNotification.waitFor({ state: 'visible', timeout: waitTimeout });
  }

  /**
   * Wait for an error notification
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForError(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.errorNotification.waitFor({ state: 'visible', timeout: waitTimeout });
  }

  /**
   * Wait for notification to disappear
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForDismiss(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.container.waitFor({ state: 'hidden', timeout: waitTimeout });
  }

  /**
   * Wait for notification to appear and then auto-dismiss
   * @param appearTimeout - Time to wait for notification to appear
   * @param dismissTimeout - Time to wait for notification to dismiss
   */
  async waitForNotificationCycle(appearTimeout?: number, dismissTimeout?: number): Promise<void> {
    const appear = appearTimeout ?? this.options.timeout!;
    const dismiss = dismissTimeout ?? this.options.autoDismissTimeout!;

    await this.waitForNotification(appear);
    await this.waitForDismiss(dismiss);
  }

  // ============================================
  // STATE METHODS
  // ============================================

  /**
   * Check if any notification is currently visible
   * @returns Promise resolving to true if visible
   */
  async isVisible(): Promise<boolean> {
    return await this.container.isVisible().catch(() => false);
  }

  /**
   * Check if a success notification is visible
   * @returns Promise resolving to true if visible
   */
  async isSuccessVisible(): Promise<boolean> {
    return await this.successNotification.isVisible().catch(() => false);
  }

  /**
   * Check if a warning notification is visible
   * @returns Promise resolving to true if visible
   */
  async isWarningVisible(): Promise<boolean> {
    return await this.warningNotification.isVisible().catch(() => false);
  }

  /**
   * Check if an error notification is visible
   * @returns Promise resolving to true if visible
   */
  async isErrorVisible(): Promise<boolean> {
    return await this.errorNotification.isVisible().catch(() => false);
  }

  /**
   * Get the current notification type
   * @returns Promise resolving to NotificationType or null
   */
  async getType(): Promise<NotificationType | null> {
    if (await this.isSuccessVisible()) return NotificationType.Success;
    if (await this.isWarningVisible()) return NotificationType.Warning;
    if (await this.isErrorVisible()) return NotificationType.Error;
    if (await this.infoNotification.isVisible().catch(() => false)) return NotificationType.Info;
    return null;
  }

  // ============================================
  // CONTENT METHODS
  // ============================================

  /**
   * Get the notification title text
   * @returns Promise resolving to title text
   */
  async getTitle(): Promise<string> {
    if (await this.title.isVisible().catch(() => false)) {
      return await this.title.textContent() || '';
    }
    return '';
  }

  /**
   * Get the notification message text
   * @returns Promise resolving to message text
   */
  async getMessage(): Promise<string> {
    return await this.message.textContent() || '';
  }

  /**
   * Get the extended/detailed message text
   * @returns Promise resolving to extended message text
   */
  async getExtendedMessage(): Promise<string> {
    if (await this.extendedMessage.isVisible().catch(() => false)) {
      return await this.extendedMessage.textContent() || '';
    }
    return '';
  }

  /**
   * Get all text content from the notification
   * @returns Promise resolving to full notification text
   */
  async getFullText(): Promise<string> {
    return await this.container.textContent() || '';
  }

  /**
   * Check if notification contains specific text
   * @param text - Text to search for
   * @returns Promise resolving to true if found
   */
  async containsText(text: string): Promise<boolean> {
    const fullText = await this.getFullText();
    return fullText.includes(text);
  }

  // ============================================
  // ACTION METHODS
  // ============================================

  /**
   * Dismiss the notification by clicking dismiss button
   */
  async dismiss(): Promise<void> {
    if (await this.dismissButton.isVisible()) {
      await this.dismissButton.click();
      await this.waitForDismiss();
    }
  }

  /**
   * View notification details (click Details button)
   */
  async viewDetails(): Promise<void> {
    if (await this.detailsButton.isVisible()) {
      await this.detailsButton.click();
      // Wait for extended message to appear
      await this.extendedMessage.waitFor({ state: 'visible', timeout: 5000 });
    }
  }

  /**
   * Click on the notification (for clickable notifications)
   */
  async click(): Promise<void> {
    await this.container.click();
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert notification is visible
   */
  async expectVisible(): Promise<void> {
    await expect(this.container).toBeVisible();
  }

  /**
   * Assert notification is not visible
   */
  async expectNotVisible(): Promise<void> {
    await expect(this.container).not.toBeVisible();
  }

  /**
   * Assert notification contains specific text
   * @param text - Expected text
   */
  async expectContainsText(text: string): Promise<void> {
    await expect(this.container).toContainText(text);
  }

  /**
   * Assert notification has specific message
   * @param expectedMessage - Expected message text
   */
  async expectMessage(expectedMessage: string): Promise<void> {
    await expect(this.message).toContainText(expectedMessage);
  }

  /**
   * Assert success notification is shown
   */
  async expectSuccess(): Promise<void> {
    await expect(this.successNotification).toBeVisible();
  }

  /**
   * Assert success notification with specific message
   * @param message - Expected message
   */
  async expectSuccessWithMessage(message: string): Promise<void> {
    await this.expectSuccess();
    await this.expectContainsText(message);
  }

  /**
   * Assert warning notification is shown
   */
  async expectWarning(): Promise<void> {
    await expect(this.warningNotification).toBeVisible();
  }

  /**
   * Assert warning notification with specific message
   * @param message - Expected message
   */
  async expectWarningWithMessage(message: string): Promise<void> {
    await this.expectWarning();
    await this.expectContainsText(message);
  }

  /**
   * Assert error notification is shown
   */
  async expectError(): Promise<void> {
    await expect(this.errorNotification).toBeVisible();
  }

  /**
   * Assert error notification with specific message
   * @param message - Expected message
   */
  async expectErrorWithMessage(message: string): Promise<void> {
    await this.expectError();
    await this.expectContainsText(message);
  }

  /**
   * Assert notification type
   * @param expectedType - Expected notification type
   */
  async expectType(expectedType: NotificationType): Promise<void> {
    const actualType = await this.getType();
    expect(actualType).toBe(expectedType);
  }
}
