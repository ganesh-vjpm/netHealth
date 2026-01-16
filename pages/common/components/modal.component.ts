/**
 * @file modal.component.ts
 * @description Component wrapper for modal/dialog interactions.
 * Handles both custom modals and Vuetify v-dialog components.
 * @module pages/common/components
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/App/Modal.vue
 * - xfit/NetHealth.EHR.Web/App/Components/App/ModalContainer.vue
 * - Various modal components in xfit/NetHealth.EHR.Web/App/Components/Modals/
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for ModalComponent
 */
export interface ModalOptions {
  /** CSS selector for the modal container */
  containerSelector?: string;
  /** Whether this is a Vuetify dialog */
  isVuetifyDialog?: boolean;
  /** Timeout for modal operations in milliseconds */
  timeout?: number;
  /** Whether to wait for animations to complete */
  waitForAnimations?: boolean;
}

/**
 * Component wrapper for interacting with modals and dialogs.
 * Supports both custom modal implementations and Vuetify v-dialog components.
 *
 * @example
 * ```typescript
 * const modal = new ModalComponent(page);
 * await modal.waitForOpen();
 * await modal.setFieldValue('Name', 'John Doe');
 * await modal.clickButton('Save');
 * await modal.waitForClose();
 * ```
 */
export class ModalComponent {
  protected readonly page: Page;
  protected readonly options: ModalOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** Modal container/overlay */
  readonly container: Locator;

  /** Modal content area */
  readonly content: Locator;

  /** Modal header/title area */
  readonly header: Locator;

  /** Modal title text */
  readonly title: Locator;

  /** Close button (X) in header */
  readonly closeButton: Locator;

  /** Modal body/content area */
  readonly body: Locator;

  /** Modal footer with action buttons */
  readonly footer: Locator;

  /** Backdrop/overlay behind modal */
  readonly backdrop: Locator;

  /** Loading indicator within modal */
  readonly loadingIndicator: Locator;

  constructor(page: Page, options: ModalOptions = {}) {
    this.page = page;
    this.options = {
      containerSelector: '.reveal-modal.active, .v-dialog--active, [role="dialog"], .modal.show',
      isVuetifyDialog: false,
      timeout: 30000,
      waitForAnimations: true,
      ...options
    };

    // Modal container
    this.container = page.locator(this.options.containerSelector!);

    // Custom modal locators (based on Modal.vue)
    this.content = this.container.locator('.modal-content, .reveal-modal, .v-card, .v-dialog');
    this.header = this.container.locator('.modal-header, h2, .v-card__title, .v-toolbar');
    this.title = this.container.locator('h2, .modal-title, .v-card__title, .v-toolbar__title');
    this.closeButton = this.container.locator('.modal-close, [aria-label="Close"], .v-btn--icon:has(.fa-times), button:has-text("x")');
    this.body = this.container.locator('.modal-slot-content, .modal-body, .v-card__text');
    this.footer = this.container.locator('.modal-slot-footer, .modal-footer, .v-card__actions');
    this.backdrop = page.locator('.reveal-modal-bg-standalone, .v-overlay__scrim, .modal-backdrop');
    this.loadingIndicator = this.container.locator('.v-progress-circular, .v-progress-linear, .loading-spinner');
  }

  // ============================================
  // MODAL STATE METHODS
  // ============================================

  /**
   * Wait for modal to be fully open and visible
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForOpen(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.container.waitFor({ state: 'visible', timeout: waitTimeout });

    if (this.options.waitForAnimations) {
      // Wait for any open animations to complete
      await this.page.waitForTimeout(300);
    }

    // Wait for loading to complete if present
    await this.loadingIndicator.waitFor({ state: 'hidden', timeout: 5000 }).catch(() => { });
  }

  /**
   * Wait for modal to be closed
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForClose(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.container.waitFor({ state: 'hidden', timeout: waitTimeout });

    if (this.options.waitForAnimations) {
      // Wait for any close animations to complete
      await this.page.waitForTimeout(200);
    }
  }

  /**
   * Check if modal is currently open
   * @returns Promise resolving to true if modal is visible
   */
  async isOpen(): Promise<boolean> {
    return await this.container.isVisible().catch(() => false);
  }

  /**
   * Wait for loading indicator to disappear within modal
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForLoaded(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;
    await this.loadingIndicator.waitFor({ state: 'hidden', timeout: waitTimeout }).catch(() => { });
  }

  // ============================================
  // MODAL ACTIONS
  // ============================================

  /**
   * Close the modal using the close button
   */
  async close(): Promise<void> {
    if (await this.closeButton.isVisible()) {
      await this.closeButton.click();
      await this.waitForClose();
    }
  }

  /**
   * Close the modal by clicking the backdrop
   */
  async closeByBackdrop(): Promise<void> {
    await this.backdrop.click({ position: { x: 10, y: 10 } });
    await this.waitForClose();
  }

  /**
   * Close the modal by pressing Escape key
   */
  async closeByEscape(): Promise<void> {
    await this.page.keyboard.press('Escape');
    await this.waitForClose();
  }

  /**
   * Click a button in the modal by text
   * @param buttonText - Text of the button to click
   */
  async clickButton(buttonText: string): Promise<void> {
    const button = this.container.getByRole('button', { name: buttonText });
    await button.click();
  }

  /**
   * Click the primary/submit button
   */
  async clickPrimaryButton(): Promise<void> {
    const primaryButton = this.footer.locator('.v-btn--primary, .button-primary, [type="submit"], .btn-primary');
    await primaryButton.click();
  }

  /**
   * Click the cancel/secondary button
   */
  async clickCancelButton(): Promise<void> {
    const cancelButton = this.container.getByRole('button', { name: /cancel|close|dismiss/i });
    await cancelButton.click();
    await this.waitForClose();
  }

  /**
   * Click Save button and wait for modal to close
   */
  async save(): Promise<void> {
    await this.clickButton('Save');
    await this.waitForClose();
  }

  /**
   * Click Cancel button and wait for modal to close
   */
  async cancel(): Promise<void> {
    await this.clickCancelButton();
  }

  // ============================================
  // CONTENT METHODS
  // ============================================

  /**
   * Get the modal title text
   * @returns Promise resolving to title text
   */
  async getTitle(): Promise<string> {
    return await this.title.textContent() || '';
  }

  /**
   * Get all text content from modal body
   * @returns Promise resolving to body text
   */
  async getBodyText(): Promise<string> {
    return await this.body.textContent() || '';
  }

  /**
   * Check if modal contains specific text
   * @param text - Text to search for
   * @returns Promise resolving to true if text is found
   */
  async containsText(text: string): Promise<boolean> {
    const content = await this.container.textContent();
    return content?.includes(text) ?? false;
  }

  // ============================================
  // FORM METHODS
  // ============================================

  /**
   * Fill a text input field within the modal
   * @param labelOrPlaceholder - Label or placeholder text of the field
   * @param value - Value to enter
   */
  async fillField(labelOrPlaceholder: string, value: string): Promise<void> {
    const field = this.container.getByLabel(labelOrPlaceholder)
      .or(this.container.getByPlaceholder(labelOrPlaceholder));
    await field.fill(value);
  }

  /**
   * Set value for a field by label
   * @param label - Field label
   * @param value - Value to set
   */
  async setFieldValue(label: string, value: string): Promise<void> {
    const field = this.container.getByLabel(label);
    await field.fill(value);
  }

  /**
   * Get value from a field by label
   * @param label - Field label
   * @returns Promise resolving to field value
   */
  async getFieldValue(label: string): Promise<string> {
    const field = this.container.getByLabel(label);
    return await field.inputValue();
  }

  /**
   * Check a checkbox within the modal
   * @param label - Checkbox label
   */
  async checkCheckbox(label: string): Promise<void> {
    const checkbox = this.container.getByRole('checkbox', { name: label });
    await checkbox.check();
  }

  /**
   * Uncheck a checkbox within the modal
   * @param label - Checkbox label
   */
  async uncheckCheckbox(label: string): Promise<void> {
    const checkbox = this.container.getByRole('checkbox', { name: label });
    await checkbox.uncheck();
  }

  /**
   * Select a radio option within the modal
   * @param label - Radio button label
   */
  async selectRadio(label: string): Promise<void> {
    const radio = this.container.getByRole('radio', { name: label });
    await radio.check();
  }

  /**
   * Select an option from a dropdown within the modal
   * @param dropdownLabel - Label of the dropdown
   * @param optionText - Text of the option to select
   */
  async selectDropdownOption(dropdownLabel: string, optionText: string): Promise<void> {
    const dropdown = this.container.getByLabel(dropdownLabel);
    await dropdown.click();

    // Wait for menu to open
    const menuOption = this.page.locator('.v-menu__content.menuable__content__active .v-list-item')
      .filter({ hasText: optionText });
    await menuOption.click();
  }

  // ============================================
  // CONFIRMATION DIALOG METHODS
  // ============================================

  /**
   * Accept a confirmation dialog (click Yes/OK/Confirm)
   */
  async confirm(): Promise<void> {
    const confirmButton = this.container.getByRole('button', { name: /yes|ok|confirm|proceed/i });
    await confirmButton.click();
    await this.waitForClose();
  }

  /**
   * Decline a confirmation dialog (click No/Cancel)
   */
  async decline(): Promise<void> {
    const declineButton = this.container.getByRole('button', { name: /no|cancel|decline/i });
    await declineButton.click();
    await this.waitForClose();
  }

  // ============================================
  // VALIDATION METHODS
  // ============================================

  /**
   * Check if modal has validation errors
   * @returns Promise resolving to true if errors exist
   */
  async hasValidationErrors(): Promise<boolean> {
    const errors = this.container.locator('.v-messages__message.error--text, .validation-error, .error-message');
    return await errors.count() > 0;
  }

  /**
   * Get all validation error messages
   * @returns Promise resolving to array of error messages
   */
  async getValidationErrors(): Promise<string[]> {
    const errors = this.container.locator('.v-messages__message.error--text, .validation-error, .error-message');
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
   * Assert modal is open
   */
  async expectOpen(): Promise<void> {
    await expect(this.container).toBeVisible();
  }

  /**
   * Assert modal is closed
   */
  async expectClosed(): Promise<void> {
    await expect(this.container).not.toBeVisible();
  }

  /**
   * Assert modal has specific title
   * @param expectedTitle - Expected title text
   */
  async expectTitle(expectedTitle: string): Promise<void> {
    await expect(this.title).toHaveText(expectedTitle);
  }

  /**
   * Assert modal contains specific text
   * @param text - Expected text
   */
  async expectContainsText(text: string): Promise<void> {
    await expect(this.container).toContainText(text);
  }

  /**
   * Assert modal has no validation errors
   */
  async expectNoValidationErrors(): Promise<void> {
    const hasErrors = await this.hasValidationErrors();
    expect(hasErrors).toBe(false);
  }
}

/**
 * Specialized class for confirmation dialogs
 */
export class ConfirmationDialog extends ModalComponent {
  constructor(page: Page) {
    super(page, {
      containerSelector: '.v-dialog--active, .reveal-modal.active, [role="alertdialog"], [role="dialog"]',
      timeout: 10000
    });
  }

  /**
   * Get the confirmation message
   * @returns Promise resolving to message text
   */
  async getMessage(): Promise<string> {
    return await this.body.textContent() || '';
  }
}
