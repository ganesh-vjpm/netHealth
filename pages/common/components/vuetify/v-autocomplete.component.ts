/**
 * @file v-autocomplete.component.ts
 * @description Vuetify v-autocomplete component wrapper for Playwright.
 * Handles Vuetify 2.5 autocomplete/combobox component interactions.
 * @module pages/common/components/vuetify
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Controls/NhAutoComplete.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Editors/DocumentCombobox.vue
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for VAutocompleteComponent
 */
export interface VAutocompleteOptions {
  /** Whether the autocomplete allows multiple selections */
  multiple?: boolean;
  /** Whether the autocomplete allows free text input */
  allowFreeText?: boolean;
  /** Whether the autocomplete has chips for selections */
  chips?: boolean;
  /** Debounce time for search in milliseconds */
  searchDebounce?: number;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for Vuetify v-autocomplete elements.
 * Handles search, selection, and the specific behavior of autocomplete components.
 *
 * @example
 * ```typescript
 * const autocomplete = new VAutocompleteComponent(page, page.getByLabel('Patient'));
 * await autocomplete.search('John');
 * await autocomplete.selectByText('John Doe');
 * ```
 */
export class VAutocompleteComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: VAutocompleteOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** The input field for typing search queries */
  readonly input: Locator;

  /** The selections container showing selected values */
  readonly selections: Locator;

  /** Individual selection items (text or chips) */
  readonly selectionItems: Locator;

  /** Clear button */
  readonly clearButton: Locator;

  /** The dropdown menu */
  readonly menu: Locator;

  /** All items in the dropdown menu */
  readonly menuItems: Locator;

  /** Loading indicator in dropdown */
  readonly loadingIndicator: Locator;

  /** No data message */
  readonly noDataMessage: Locator;

  /** Select all item (if using NhAutoComplete) */
  readonly selectAllItem: Locator;

  /** Label element */
  readonly label: Locator;

  /** Error messages */
  readonly errorMessages: Locator;

  constructor(page: Page, containerOrSelector: Locator | string, options: VAutocompleteOptions = {}) {
    this.page = page;
    this.options = {
      multiple: false,
      allowFreeText: false,
      chips: false,
      searchDebounce: 300,
      timeout: 10000,
      ...options
    };

    // Set container based on input type
    if (typeof containerOrSelector === 'string') {
      this.container = page.locator(containerOrSelector);
    } else {
      this.container = containerOrSelector;
    }

    // Initialize locators for Vuetify v-autocomplete structure
    this.input = this.container.locator('input[type="text"]');
    this.selections = this.container.locator('.v-select__selections');
    this.selectionItems = this.container.locator('.v-select__selection, .v-chip');
    this.clearButton = this.container.locator('.v-input__icon--clear .v-icon');
    this.label = this.container.locator('.v-label, label');
    this.errorMessages = this.container.locator('.v-messages__message');

    // Menu appears in document body
    this.menu = page.locator('.v-menu__content.menuable__content__active, .v-autocomplete__content');
    this.menuItems = this.menu.locator('.v-list-item:not(.v-list-item--disabled)');
    this.loadingIndicator = this.menu.locator('.v-progress-circular, .v-progress-linear');
    this.noDataMessage = this.menu.locator('.v-list-item--disabled, .v-list__empty').filter({ hasText: /no data|no results|not found/i });
    this.selectAllItem = this.menu.locator('.v-list-item').filter({ hasText: /select all/i });
  }

  // ============================================
  // SEARCH METHODS
  // ============================================

  /**
   * Type to search/filter options
   * @param searchText - Text to search for
   * @param waitForResults - Whether to wait for results to load (default: true)
   */
  async search(searchText: string, waitForResults: boolean = true): Promise<void> {
    await this.input.click();
    await this.input.fill(searchText);

    if (waitForResults) {
      // Wait for debounce
      await this.page.waitForTimeout(this.options.searchDebounce!);
      await this.waitForResults();
    }
  }

  /**
   * Clear the search input
   */
  async clearSearch(): Promise<void> {
    await this.input.clear();
    await this.page.waitForTimeout(this.options.searchDebounce!);
  }

  /**
   * Wait for search results to load
   */
  async waitForResults(): Promise<void> {
    // Wait for loading to complete
    await this.loadingIndicator.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });

    // Wait for either items or no-data message
    await Promise.race([
      this.menuItems.first().waitFor({ state: 'visible', timeout: this.options.timeout }),
      this.noDataMessage.waitFor({ state: 'visible', timeout: this.options.timeout })
    ]).catch(() => { });
  }

  // ============================================
  // SELECTION METHODS
  // ============================================

  /**
   * Search and select an option by text
   * @param text - Text to search for and select
   */
  async searchAndSelect(text: string): Promise<void> {
    await this.search(text);
    await this.selectByText(text);
  }

  /**
   * Select an option by its visible text
   * @param text - Text of the option to select
   */
  async selectByText(text: string): Promise<void> {
    await this.ensureOpen();
    await this.waitForResults();

    const item = this.menuItems.filter({ hasText: text }).first();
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
    await this.ensureOpen();
    await this.waitForResults();

    const item = this.menuItems.nth(index);
    await item.scrollIntoViewIfNeeded();
    await item.click();

    if (!this.options.multiple) {
      await this.waitForMenuClosed();
    }
  }

  /**
   * Select the first available option
   */
  async selectFirst(): Promise<void> {
    await this.selectByIndex(0);
  }

  /**
   * Select multiple options
   * @param texts - Array of option texts to select
   */
  async selectMultiple(texts: string[]): Promise<void> {
    await this.ensureOpen();

    for (const text of texts) {
      await this.clearSearch();
      await this.search(text);

      const item = this.menuItems.filter({ hasText: text }).first();
      await item.scrollIntoViewIfNeeded();
      await item.click();
      await this.page.waitForTimeout(100);
    }

    await this.page.keyboard.press('Escape');
    await this.waitForMenuClosed();
  }

  /**
   * Select all available options (if select all is available)
   */
  async selectAll(): Promise<void> {
    await this.ensureOpen();
    await this.waitForResults();

    if (await this.selectAllItem.isVisible()) {
      await this.selectAllItem.click();
    }
  }

  /**
   * Enter free text value (for combobox mode)
   * @param text - Text to enter
   */
  async enterFreeText(text: string): Promise<void> {
    if (!this.options.allowFreeText) {
      console.warn('Free text entry may not be allowed for this autocomplete');
    }

    await this.input.fill(text);
    await this.input.press('Enter');
  }

  // ============================================
  // DESELECTION METHODS
  // ============================================

  /**
   * Clear all selections
   */
  async clear(): Promise<void> {
    if (await this.clearButton.isVisible().catch(() => false)) {
      await this.clearButton.click();
    } else if (this.options.chips) {
      // Remove all chips
      const chipCloseButtons = this.container.locator('.v-chip__close');
      const count = await chipCloseButtons.count();
      for (let i = count - 1; i >= 0; i--) {
        await chipCloseButtons.nth(i).click();
        await this.page.waitForTimeout(50);
      }
    }
  }

  /**
   * Remove a specific selection by text
   * @param text - Text of the selection to remove
   */
  async removeSelection(text: string): Promise<void> {
    if (this.options.chips) {
      const chip = this.container.locator('.v-chip').filter({ hasText: text });
      const closeButton = chip.locator('.v-chip__close');
      await closeButton.click();
    } else {
      // Toggle off by clicking in menu
      await this.ensureOpen();
      const item = this.menuItems.filter({ hasText: text }).first();
      if (await item.locator('.v-list-item--active').count() > 0) {
        await item.click();
      }
      await this.page.keyboard.press('Escape');
    }
  }

  // ============================================
  // OPEN/CLOSE METHODS
  // ============================================

  /**
   * Ensure the dropdown menu is open
   */
  async ensureOpen(): Promise<void> {
    if (!await this.isOpen()) {
      await this.input.click();
      await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
    }
  }

  /**
   * Close the dropdown menu
   */
  async close(): Promise<void> {
    if (await this.isOpen()) {
      await this.page.keyboard.press('Escape');
      await this.waitForMenuClosed();
    }
  }

  /**
   * Check if the dropdown menu is open
   * @returns Promise resolving to true if open
   */
  async isOpen(): Promise<boolean> {
    return await this.menu.isVisible().catch(() => false);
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
      // Check input value for single selection
      return await this.input.inputValue();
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
   * Get current search/input value
   * @returns Promise resolving to input value
   */
  async getSearchValue(): Promise<string> {
    return await this.input.inputValue();
  }

  /**
   * Get visible options (after search/filter)
   * @returns Promise resolving to array of visible option texts
   */
  async getVisibleOptions(): Promise<string[]> {
    await this.ensureOpen();
    await this.waitForResults();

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
   * Get the number of visible options
   * @returns Promise resolving to option count
   */
  async getVisibleOptionCount(): Promise<number> {
    await this.ensureOpen();
    await this.waitForResults();
    const count = await this.menuItems.count();
    await this.close();
    return count;
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if the autocomplete is disabled
   * @returns Promise resolving to true if disabled
   */
  async isDisabled(): Promise<boolean> {
    return await this.container.locator('.v-input--disabled').count() > 0;
  }

  /**
   * Check if the autocomplete is loading
   * @returns Promise resolving to true if loading
   */
  async isLoading(): Promise<boolean> {
    return await this.container.locator('.v-input--loading').count() > 0;
  }

  /**
   * Check if the autocomplete has a validation error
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
   * Check if the autocomplete has any selection
   * @returns Promise resolving to true if has selection
   */
  async hasSelection(): Promise<boolean> {
    const count = await this.selectionItems.count();
    return count > 0;
  }

  /**
   * Check if no results were found
   * @returns Promise resolving to true if no results
   */
  async hasNoResults(): Promise<boolean> {
    await this.ensureOpen();
    const noResults = await this.noDataMessage.isVisible().catch(() => false);
    await this.close();
    return noResults;
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert autocomplete has specific selected value
   * @param expectedText - Expected selected text
   */
  async expectSelectedText(expectedText: string): Promise<void> {
    const actualText = await this.getSelectedText();
    expect(actualText).toContain(expectedText);
  }

  /**
   * Assert autocomplete has no selection
   */
  async expectEmpty(): Promise<void> {
    const hasSelection = await this.hasSelection();
    expect(hasSelection).toBe(false);
  }

  /**
   * Assert autocomplete has error
   */
  async expectError(): Promise<void> {
    const hasError = await this.hasError();
    expect(hasError).toBe(true);
  }

  /**
   * Assert autocomplete has no error
   */
  async expectNoError(): Promise<void> {
    const hasError = await this.hasError();
    expect(hasError).toBe(false);
  }

  /**
   * Assert search returns results
   * @param searchText - Text to search for
   */
  async expectResultsFor(searchText: string): Promise<void> {
    await this.search(searchText);
    const count = await this.getVisibleOptionCount();
    expect(count).toBeGreaterThan(0);
  }

  /**
   * Assert search returns no results
   * @param searchText - Text to search for
   */
  async expectNoResultsFor(searchText: string): Promise<void> {
    await this.search(searchText);
    const hasNoResults = await this.hasNoResults();
    expect(hasNoResults).toBe(true);
  }
}
