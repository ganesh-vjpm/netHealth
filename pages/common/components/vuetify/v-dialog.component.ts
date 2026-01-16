/**
 * @file v-dialog.component.ts
 * @description Vuetify v-dialog component wrapper for Playwright.
 * Handles Vuetify 2.5 dialog/modal interactions.
 * @module pages/common/components/vuetify
 *
 * Source Files Referenced (from xfit repo):
 * - Various modal components in xfit/NetHealth.EHR.Web/App/Components/Modals/
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for VDialogComponent
 */
export interface VDialogOptions {
  /** Whether the dialog is persistent (no click-outside to close) */
  persistent?: boolean;
  /** Whether the dialog is fullscreen */
  fullscreen?: boolean;
  /** Timeout for operations in milliseconds */
  timeout?: number;
  /** Whether to wait for animations */
  waitForAnimations?: boolean;
}

/**
 * Component wrapper for Vuetify v-dialog elements.
 * Handles opening, closing, and interacting with Vuetify dialogs.
 *
 * @example
 * ```typescript
 * const dialog = new VDialogComponent(page);
 * await dialog.waitForOpen();
 * await dialog.fillField('Name', 'John Doe');
 * await dialog.clickButton('Save');
 * await dialog.waitForClose();
 * ```
 */
export class VDialogComponent {
  protected readonly page: Page;
  protected readonly options: VDialogOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** The active dialog */
  readonly dialog: Locator;

  /** Dialog overlay/backdrop */
  readonly overlay: Locator;

  /** Dialog card container */
  readonly card: Locator;

  /** Card title/header */
  readonly title: Locator;

  /** Card toolbar (alternative header) */
  readonly toolbar: Locator;

  /** Card text/body content */
  readonly content: Locator;

  /** Card actions/footer */
  readonly actions: Locator;

  /** Close button (X) */
  readonly closeButton: Locator;

  /** Loading indicator */
  readonly loadingIndicator: Locator;

  constructor(page: Page, options: VDialogOptions = {}) {
    this.page = page;
    this.options = {
      persistent: false,
      fullscreen: false,
      timeout: 30000,
      waitForAnimations: true,
      ...options
    };

    // Vuetify dialog structure
    this.dialog = page.locator('.v-dialog--active, .v-dialog.v-dialog--active');
    this.overlay = page.locator('.v-overlay--active, .v-dialog__content--active');
    this.card = this.dialog.locator('.v-card');
    this.title = this.dialog.locator('.v-card__title, .v-toolbar__title');
    this.toolbar = this.dialog.locator('.v-toolbar');
    this.content = this.dialog.locator('.v-card__text');
    this.actions = this.dialog.locator('.v-card__actions');
    this.closeButton = this.dialog.locator('[aria-label="Close"], .v-btn--icon:has(.mdi-close), .v-btn--icon:has(.fa-times)');
    this.loadingIndicator = this.dialog.locator('.v-progress-circular, .v-progress-linear');
  }

  // ============================================
  // DIALOG STATE METHODS
  // ============================================

  /**
   * Wait for dialog to be open
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForOpen(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.dialog.waitFor({ state: 'visible', timeout: waitTimeout });

    if (this.options.waitForAnimations) {
      await this.page.waitForTimeout(300); // Wait for open animation
    }

    // Wait for any loading to complete
    await this.loadingIndicator
      .waitFor({ state: 'hidden', timeout: 5000 })
      .catch(() => { });
  }

  /**
   * Wait for dialog to be closed
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForClose(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.dialog.waitFor({ state: 'hidden', timeout: waitTimeout });

    if (this.options.waitForAnimations) {
      await this.page.waitForTimeout(200); // Wait for close animation
    }
  }

  /**
   * Check if dialog is open
   * @returns Promise resolving to true if open
   */
  async isOpen(): Promise<boolean> {
    return await this.dialog.isVisible().catch(() => false);
  }

  /**
   * Wait for dialog content to be loaded
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForLoaded(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.loadingIndicator
      .waitFor({ state: 'hidden', timeout: waitTimeout })
      .catch(() => { });
  }

  // ============================================
  // CLOSE METHODS
  // ============================================

  /**
   * Close dialog by clicking close button
   */
  async close(): Promise<void> {
    if (await this.closeButton.isVisible()) {
      await this.closeButton.click();
      await this.waitForClose();
    }
  }

  /**
   * Close dialog by pressing Escape
   */
  async closeByEscape(): Promise<void> {
    if (!this.options.persistent) {
      await this.page.keyboard.press('Escape');
      await this.waitForClose();
    }
  }

  /**
   * Close dialog by clicking overlay/backdrop
   */
  async closeByOverlay(): Promise<void> {
    if (!this.options.persistent) {
      await this.overlay.click({ position: { x: 10, y: 10 } });
      await this.waitForClose();
    }
  }

  // ============================================
  // CONTENT METHODS
  // ============================================

  /**
   * Get dialog title text
   * @returns Promise resolving to title text
   */
  async getTitle(): Promise<string> {
    return await this.title.textContent() || '';
  }

  /**
   * Get dialog content text
   * @returns Promise resolving to content text
   */
  async getContentText(): Promise<string> {
    return await this.content.textContent() || '';
  }

  /**
   * Check if dialog contains specific text
   * @param text - Text to search for
   * @returns Promise resolving to true if found
   */
  async containsText(text: string): Promise<boolean> {
    const dialogText = await this.dialog.textContent();
    return dialogText?.includes(text) ?? false;
  }

  // ============================================
  // BUTTON METHODS
  // ============================================

  /**
   * Click a button by text
   * @param buttonText - Button text
   */
  async clickButton(buttonText: string): Promise<void> {
    const button = this.dialog.getByRole('button', { name: buttonText });
    await button.click();
  }

  /**
   * Click primary/submit button
   */
  async clickPrimaryButton(): Promise<void> {
    const primaryButton = this.actions.locator('.v-btn--primary, .v-btn.primary, [type="submit"]').last();
    await primaryButton.click();
  }

  /**
   * Click cancel button
   */
  async clickCancelButton(): Promise<void> {
    const cancelButton = this.dialog.getByRole('button', { name: /cancel|close|dismiss/i });
    await cancelButton.click();
  }

  /**
   * Click OK button
   */
  async clickOkButton(): Promise<void> {
    const okButton = this.dialog.getByRole('button', { name: /ok|confirm|yes/i });
    await okButton.click();
  }

  /**
   * Save and close dialog
   */
  async save(): Promise<void> {
    await this.clickButton('Save');
    await this.waitForClose();
  }

  /**
   * Cancel and close dialog
   */
  async cancel(): Promise<void> {
    await this.clickCancelButton();
    await this.waitForClose();
  }

  // ============================================
  // FORM METHODS
  // ============================================

  /**
   * Fill a text field in the dialog
   * @param label - Field label
   * @param value - Value to enter
   */
  async fillField(label: string, value: string): Promise<void> {
    const field = this.dialog.getByLabel(label);
    await field.fill(value);
  }

  /**
   * Get field value
   * @param label - Field label
   * @returns Promise resolving to field value
   */
  async getFieldValue(label: string): Promise<string> {
    const field = this.dialog.getByLabel(label);
    return await field.inputValue();
  }

  /**
   * Check a checkbox
   * @param label - Checkbox label
   */
  async checkCheckbox(label: string): Promise<void> {
    const checkbox = this.dialog.getByRole('checkbox', { name: label });
    await checkbox.check();
  }

  /**
   * Uncheck a checkbox
   * @param label - Checkbox label
   */
  async uncheckCheckbox(label: string): Promise<void> {
    const checkbox = this.dialog.getByRole('checkbox', { name: label });
    await checkbox.uncheck();
  }

  /**
   * Select a radio option
   * @param label - Radio option label
   */
  async selectRadio(label: string): Promise<void> {
    const radio = this.dialog.getByRole('radio', { name: label });
    await radio.check();
  }

  /**
   * Select from a dropdown in the dialog
   * @param dropdownLabel - Dropdown label
   * @param optionText - Option to select
   */
  async selectDropdownOption(dropdownLabel: string, optionText: string): Promise<void> {
    const dropdown = this.dialog.getByLabel(dropdownLabel);
    await dropdown.click();

    const option = this.page.locator('.v-menu__content.menuable__content__active .v-list-item')
      .filter({ hasText: optionText });
    await option.click();
  }

  // ============================================
  // VALIDATION METHODS
  // ============================================

  /**
   * Check if dialog has validation errors
   * @returns Promise resolving to true if errors exist
   */
  async hasValidationErrors(): Promise<boolean> {
    const errors = this.dialog.locator('.v-messages__message.error--text, .error-message, .v-input--error');
    return await errors.count() > 0;
  }

  /**
   * Get all validation error messages
   * @returns Promise resolving to array of error messages
   */
  async getValidationErrors(): Promise<string[]> {
    const errors = this.dialog.locator('.v-messages__message.error--text, .error-message');
    const count = await errors.count();
    const messages: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await errors.nth(i).textContent();
      if (text) {
        messages.push(text.trim());
      }
    }

    return messages;
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert dialog is open
   */
  async expectOpen(): Promise<void> {
    await expect(this.dialog).toBeVisible();
  }

  /**
   * Assert dialog is closed
   */
  async expectClosed(): Promise<void> {
    await expect(this.dialog).not.toBeVisible();
  }

  /**
   * Assert dialog has specific title
   * @param expectedTitle - Expected title
   */
  async expectTitle(expectedTitle: string): Promise<void> {
    await expect(this.title).toContainText(expectedTitle);
  }

  /**
   * Assert dialog contains text
   * @param text - Expected text
   */
  async expectContainsText(text: string): Promise<void> {
    await expect(this.dialog).toContainText(text);
  }

  /**
   * Assert dialog has no validation errors
   */
  async expectNoValidationErrors(): Promise<void> {
    const hasErrors = await this.hasValidationErrors();
    expect(hasErrors).toBe(false);
  }
}

/**
 * Specialized class for confirmation dialogs
 */
export class VConfirmDialog extends VDialogComponent {
  constructor(page: Page) {
    super(page, {
      persistent: true,
      timeout: 10000
    });
  }

  /**
   * Confirm the action (click Yes/OK/Confirm)
   */
  async confirm(): Promise<void> {
    await this.clickOkButton();
    await this.waitForClose();
  }

  /**
   * Decline the action (click No/Cancel)
   */
  async decline(): Promise<void> {
    await this.clickCancelButton();
    await this.waitForClose();
  }

  /**
   * Get confirmation message
   * @returns Promise resolving to message text
   */
  async getMessage(): Promise<string> {
    return await this.getContentText();
  }
}
