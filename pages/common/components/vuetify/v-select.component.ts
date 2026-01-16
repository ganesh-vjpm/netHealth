/**
 * @file v-select.component.ts
 * @description Vuetify v-select component wrapper for Playwright.
 * Handles Vuetify 2.5 select component interactions with proper class handling.
 * @module pages/common/components/vuetify
 *
 * Source Files Referenced (from xfit repo):
 * - Various Vue components using v-select
 * - xfit/NetHealth.EHR.Web/App/Components/Editors/DocumentSelect.vue
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for VSelectComponent
 */
export interface VSelectOptions {
  /** Whether the select allows multiple selections */
  multiple?: boolean;
  /** Whether the select is clearable */
  clearable?: boolean;
  /** Whether the select has chips for selections */
  chips?: boolean;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for Vuetify v-select elements.
 * Handles the specific DOM structure and dynamic classes of Vuetify selects.
 *
 * @example
 * ```typescript
 * const select = new VSelectComponent(page, page.getByLabel('Status'));
 * await select.selectByText('Active');
 * const value = await select.getSelectedText();
 * ```
 */
export class VSelectComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: VSelectOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** The v-select wrapper element */
  readonly wrapper: Locator;

  /** The selections container showing selected values */
  readonly selections: Locator;

  /** Individual selection items (text or chips) */
  readonly selectionItems: Locator;

  /** The dropdown arrow icon */
  readonly dropdownIcon: Locator;

  /** Clear button (if clearable) */
  readonly clearButton: Locator;

  /** The dropdown menu (appears in body when open) */
  readonly menu: Locator;

  /** All items in the dropdown menu */
  readonly menuItems: Locator;

  /** Input field (for type-to-search) */
  readonly input: Locator;

  /** Label element */
  readonly label: Locator;

  /** Error messages */
  readonly errorMessages: Locator;

  constructor(page: Page, containerOrSelector: Locator | string, options: VSelectOptions = {}) {
    this.page = page;
    this.options = {
      multiple: false,
      clearable: false,
      chips: false,
      timeout: 10000,
      ...options
    };

    // Set container based on input type
    if (typeof containerOrSelector === 'string') {
      this.container = page.locator(containerOrSelector);
    } else {
      this.container = containerOrSelector;
    }

    // Initialize locators for Vuetify v-select structure
    this.wrapper = this.container.locator('.v-select, .v-input');
    this.selections = this.container.locator('.v-select__selections');
    this.selectionItems = this.container.locator('.v-select__selection, .v-chip');
    this.dropdownIcon = this.container.locator('.v-input__append-inner .v-icon, .v-input__icon--append');
    this.clearButton = this.container.locator('.v-input__icon--clear .v-icon');
    this.input = this.container.locator('input');
    this.label = this.container.locator('.v-label, label');
    this.errorMessages = this.container.locator('.v-messages__message');

    // Menu appears in document body with menuable__content__active class
    this.menu = page.locator('.v-menu__content.menuable__content__active');
    this.menuItems = this.menu.locator('.v-list-item');
  }

  // ============================================
  // SELECTION METHODS
  // ============================================

  /**
   * Select an option by its visible text
   * @param text - Text of the option to select
   * @param exact - Whether to match exactly (default: false)
   */
  async selectByText(text: string, exact: boolean = false): Promise<void> {
    await this.open();
    await this.waitForMenuItems();

    let item: Locator;
    if (exact) {
      item = this.menuItems.filter({ hasText: text }).locator(`:has-text("${text}")`).first();
    } else {
      item = this.menuItems.filter({ hasText: text }).first();
    }

    await item.scrollIntoViewIfNeeded();
    await item.click();

    if (!this.options.multiple) {
      await this.waitForMenuClosed();
    }
  }

  /**
   * Select an option by its index (0-based)
   * @param index - Index of the option to select
   */
  async selectByIndex(index: number): Promise<void> {
    await this.open();
    await this.waitForMenuItems();

    const item = this.menuItems.nth(index);
    await item.scrollIntoViewIfNeeded();
    await item.click();

    if (!this.options.multiple) {
      await this.waitForMenuClosed();
    }
  }

  /**
   * Select multiple options by text
   * @param texts - Array of option texts to select
   */
  async selectMultiple(texts: string[]): Promise<void> {
    await this.open();
    await this.waitForMenuItems();

    for (const text of texts) {
      const item = this.menuItems.filter({ hasText: text }).first();
      await item.scrollIntoViewIfNeeded();
      await item.click();
      await this.page.waitForTimeout(100);
    }

    // Close menu after selection
    await this.page.keyboard.press('Escape');
    await this.waitForMenuClosed();
  }

  /**
   * Select the first available option
   */
  async selectFirst(): Promise<void> {
    await this.selectByIndex(0);
  }

  /**
   * Select the last available option
   */
  async selectLast(): Promise<void> {
    await this.open();
    await this.waitForMenuItems();

    const count = await this.menuItems.count();
    await this.selectByIndex(count - 1);
  }

  // ============================================
  // DESELECTION METHODS
  // ============================================

  /**
   * Clear the current selection
   */
  async clear(): Promise<void> {
    if (this.options.clearable && await this.clearButton.isVisible().catch(() => false)) {
      await this.clearButton.click();
    } else if (this.options.multiple) {
      // For multiple select, click each selected item to deselect
      await this.open();
      const activeItems = this.menuItems.locator('.v-list-item--active');
      const count = await activeItems.count();
      for (let i = 0; i < count; i++) {
        await activeItems.first().click();
        await this.page.waitForTimeout(50);
      }
      await this.page.keyboard.press('Escape');
    }
  }

  /**
   * Deselect a specific option by text (for multi-select)
   * @param text - Text of the option to deselect
   */
  async deselectByText(text: string): Promise<void> {
    if (this.options.chips) {
      // Click the close button on the chip
      const chip = this.container.locator('.v-chip').filter({ hasText: text });
      const closeButton = chip.locator('.v-chip__close');
      await closeButton.click();
    } else {
      // Open menu and click the selected item to deselect
      await this.open();
      const item = this.menuItems.filter({ hasText: text }).first();
      if (await item.locator('.v-list-item--active, [aria-selected="true"]').count() > 0) {
        await item.click();
      }
      await this.page.keyboard.press('Escape');
    }
  }

  // ============================================
  // OPEN/CLOSE METHODS
  // ============================================

  /**
   * Open the dropdown menu
   */
  async open(): Promise<void> {
    if (await this.isOpen()) {
      return;
    }

    await this.selections.click();
    await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Close the dropdown menu
   */
  async close(): Promise<void> {
    if (!await this.isOpen()) {
      return;
    }

    await this.page.keyboard.press('Escape');
    await this.waitForMenuClosed();
  }

  /**
   * Check if the dropdown menu is open
   * @returns Promise resolving to true if open
   */
  async isOpen(): Promise<boolean> {
    return await this.menu.isVisible().catch(() => false);
  }

  /**
   * Wait for menu items to be loaded
   */
  async waitForMenuItems(): Promise<void> {
    await this.menuItems.first().waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Wait for menu to close
   */
  async waitForMenuClosed(): Promise<void> {
    await this.menu.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });
  }

  // ============================================
  // GETTER METHODS
  // ============================================

  /**
   * Get the currently selected text
   * @returns Promise resolving to selected text
   */
  async getSelectedText(): Promise<string> {
    const items = this.selectionItems;
    const count = await items.count();

    if (count === 0) {
      return '';
    }

    if (this.options.multiple) {
      const texts: string[] = [];
      for (let i = 0; i < count; i++) {
        const text = await items.nth(i).textContent();
        if (text) {
          texts.push(text.trim());
        }
      }
      return texts.join(', ');
    }

    return await items.first().textContent() || '';
  }

  /**
   * Get all selected values as array
   * @returns Promise resolving to array of selected texts
   */
  async getSelectedValues(): Promise<string[]> {
    const items = this.selectionItems;
    const count = await items.count();
    const values: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await items.nth(i).textContent();
      if (text) {
        values.push(text.trim());
      }
    }

    return values;
  }

  /**
   * Get all available options
   * @returns Promise resolving to array of option texts
   */
  async getOptions(): Promise<string[]> {
    await this.open();
    await this.waitForMenuItems();

    const count = await this.menuItems.count();
    const options: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await this.menuItems.nth(i).textContent();
      if (text) {
        options.push(text.trim());
      }
    }

    await this.close();
    return options;
  }

  /**
   * Get the number of available options
   * @returns Promise resolving to option count
   */
  async getOptionCount(): Promise<number> {
    await this.open();
    await this.waitForMenuItems();
    const count = await this.menuItems.count();
    await this.close();
    return count;
  }

  /**
   * Get the label text
   * @returns Promise resolving to label text
   */
  async getLabel(): Promise<string> {
    return await this.label.textContent() || '';
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if the select is disabled
   * @returns Promise resolving to true if disabled
   */
  async isDisabled(): Promise<boolean> {
    return await this.container.locator('.v-input--disabled').count() > 0;
  }

  /**
   * Check if the select is readonly
   * @returns Promise resolving to true if readonly
   */
  async isReadonly(): Promise<boolean> {
    return await this.container.locator('.v-input--readonly').count() > 0;
  }

  /**
   * Check if the select has a validation error
   * @returns Promise resolving to true if error exists
   */
  async hasError(): Promise<boolean> {
    return await this.container.locator('.v-input--error, .error--text').count() > 0;
  }

  /**
   * Get validation error messages
   * @returns Promise resolving to array of error messages
   */
  async getErrorMessages(): Promise<string[]> {
    const messages: string[] = [];
    const count = await this.errorMessages.count();

    for (let i = 0; i < count; i++) {
      const text = await this.errorMessages.nth(i).textContent();
      if (text) {
        messages.push(text.trim());
      }
    }

    return messages;
  }

  /**
   * Check if the select has a value selected
   * @returns Promise resolving to true if has selection
   */
  async hasSelection(): Promise<boolean> {
    const count = await this.selectionItems.count();
    return count > 0;
  }

  /**
   * Check if specific option exists
   * @param text - Option text to search for
   * @returns Promise resolving to true if option exists
   */
  async hasOption(text: string): Promise<boolean> {
    await this.open();
    await this.waitForMenuItems();
    const option = this.menuItems.filter({ hasText: text });
    const exists = await option.count() > 0;
    await this.close();
    return exists;
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert select has specific selected value
   * @param expectedText - Expected selected text
   */
  async expectSelectedText(expectedText: string): Promise<void> {
    const actualText = await this.getSelectedText();
    expect(actualText).toContain(expectedText);
  }

  /**
   * Assert select contains specific option
   * @param optionText - Expected option text
   */
  async expectContainsOption(optionText: string): Promise<void> {
    const hasOption = await this.hasOption(optionText);
    expect(hasOption).toBe(true);
  }

  /**
   * Assert select is empty (has no selection)
   */
  async expectEmpty(): Promise<void> {
    const hasSelection = await this.hasSelection();
    expect(hasSelection).toBe(false);
  }

  /**
   * Assert select has error
   */
  async expectError(): Promise<void> {
    const hasError = await this.hasError();
    expect(hasError).toBe(true);
  }

  /**
   * Assert select has no error
   */
  async expectNoError(): Promise<void> {
    const hasError = await this.hasError();
    expect(hasError).toBe(false);
  }

  /**
   * Assert select is disabled
   */
  async expectDisabled(): Promise<void> {
    const isDisabled = await this.isDisabled();
    expect(isDisabled).toBe(true);
  }

  /**
   * Assert select is enabled
   */
  async expectEnabled(): Promise<void> {
    const isDisabled = await this.isDisabled();
    expect(isDisabled).toBe(false);
  }
}
