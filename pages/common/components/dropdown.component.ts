/**
 * @file dropdown.component.ts
 * @description Component wrapper for dropdown/select interactions.
 * Handles both standard HTML selects and Vuetify v-select components.
 * @module pages/common/components
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Editors/DocumentSelect.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Editors/DocumentCombobox.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Controls/NhSelectAllDropdown.vue
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for DropdownComponent
 */
export interface DropdownOptions {
  /** Whether this is a Vuetify component */
  isVuetify?: boolean;
  /** Whether multiple selection is allowed */
  multiple?: boolean;
  /** Whether the dropdown uses virtual scrolling */
  virtualScrolling?: boolean;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for interacting with dropdown/select fields.
 * Supports standard HTML selects, Vuetify v-select, and v-combobox components.
 *
 * @example
 * ```typescript
 * const dropdown = new DropdownComponent(page, page.getByLabel('State'));
 * await dropdown.selectByText('California');
 * const selected = await dropdown.getSelectedText();
 * ```
 */
export class DropdownComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: DropdownOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** The input/select element */
  readonly input: Locator;

  /** The dropdown arrow/toggle button */
  readonly dropdownToggle: Locator;

  /** The dropdown menu container (appears in document body for Vuetify) */
  readonly menu: Locator;

  /** All options/items in the dropdown */
  readonly menuItems: Locator;

  /** Clear button for clearing selection */
  readonly clearButton: Locator;

  /** Search input within the dropdown (for searchable dropdowns) */
  readonly searchInput: Locator;

  /** Loading indicator within dropdown */
  readonly loadingIndicator: Locator;

  /** No data message */
  readonly noDataMessage: Locator;

  constructor(page: Page, containerOrSelector: Locator | string, options: DropdownOptions = {}) {
    this.page = page;
    this.options = {
      isVuetify: true,
      multiple: false,
      virtualScrolling: false,
      timeout: 10000,
      ...options
    };

    // Set container based on input type
    if (typeof containerOrSelector === 'string') {
      this.container = page.locator(containerOrSelector);
    } else {
      this.container = containerOrSelector;
    }

    // Initialize locators based on component type
    if (this.options.isVuetify) {
      this.input = this.container.locator('.v-select__selections, input');
      this.dropdownToggle = this.container.locator('.v-input__append-inner, .v-input__icon--append');
      // Vuetify menus appear in the body with menuable__content__active class
      this.menu = page.locator('.v-menu__content.menuable__content__active, .v-autocomplete__content');
      this.menuItems = this.menu.locator('.v-list-item, [role="option"]');
      this.clearButton = this.container.locator('.v-input__icon--clear');
      this.searchInput = this.container.locator('input[type="text"]');
      this.loadingIndicator = this.menu.locator('.v-progress-circular, .v-progress-linear');
      this.noDataMessage = this.menu.locator('.v-list-item--disabled:has-text("No data"), .v-list__empty');
    } else {
      this.input = this.container.locator('select');
      this.dropdownToggle = this.container; // Native select doesn't have separate toggle
      this.menu = this.container.locator('option');
      this.menuItems = this.menu;
      this.clearButton = this.container.locator('[aria-label="clear"]');
      this.searchInput = this.container.locator('input[type="text"]');
      this.loadingIndicator = this.container.locator('.loading');
      this.noDataMessage = this.container.locator('.no-options');
    }
  }

  // ============================================
  // SELECTION METHODS
  // ============================================

  /**
   * Select an option by its visible text
   * @param text - Text of the option to select
   * @param exact - Whether to match text exactly (default: false)
   */
  async selectByText(text: string, exact: boolean = false): Promise<void> {
    await this.open();
    await this.waitForOptionsLoaded();

    let option: Locator;
    if (exact) {
      option = this.menuItems.filter({ hasText: text }).locator(`text="${text}"`);
    } else {
      option = this.menuItems.filter({ hasText: text }).first();
    }

    await option.scrollIntoViewIfNeeded();
    await option.click();

    // Wait for menu to close (for single select)
    if (!this.options.multiple) {
      await this.waitForClosed();
    }
  }

  /**
   * Select an option by its value attribute
   * @param value - Value of the option to select
   */
  async selectByValue(value: string): Promise<void> {
    if (this.options.isVuetify) {
      await this.open();
      await this.waitForOptionsLoaded();

      const option = this.menuItems.locator(`[data-value="${value}"]`);
      await option.scrollIntoViewIfNeeded();
      await option.click();

      if (!this.options.multiple) {
        await this.waitForClosed();
      }
    } else {
      // Native select
      await this.input.selectOption({ value });
    }
  }

  /**
   * Select an option by its index (0-based)
   * @param index - Index of the option to select
   */
  async selectByIndex(index: number): Promise<void> {
    await this.open();
    await this.waitForOptionsLoaded();

    const option = this.menuItems.nth(index);
    await option.scrollIntoViewIfNeeded();
    await option.click();

    if (!this.options.multiple) {
      await this.waitForClosed();
    }
  }

  /**
   * Select multiple options by text (for multi-select dropdowns)
   * @param texts - Array of option texts to select
   */
  async selectMultiple(texts: string[]): Promise<void> {
    await this.open();
    await this.waitForOptionsLoaded();

    for (const text of texts) {
      const option = this.menuItems.filter({ hasText: text }).first();
      await option.scrollIntoViewIfNeeded();
      await option.click();
      await this.page.waitForTimeout(100); // Brief pause between selections
    }

    // Close menu after selecting all options
    await this.close();
  }

  /**
   * Select option from Vuetify dropdown with virtual scrolling
   * Handles lazy-loaded/virtualized lists
   * @param text - Text of the option to select
   * @returns Promise resolving to true if found and selected
   */
  async selectWithVirtualScroll(text: string): Promise<boolean> {
    await this.open();
    await this.waitForOptionsLoaded();

    const maxScrollAttempts = 50;
    let scrollAttempts = 0;

    while (scrollAttempts < maxScrollAttempts) {
      // Check if option is visible
      const option = this.menuItems.filter({ hasText: text }).first();
      if (await option.isVisible().catch(() => false)) {
        await option.scrollIntoViewIfNeeded();
        await option.click();
        if (!this.options.multiple) {
          await this.waitForClosed();
        }
        return true;
      }

      // Scroll down to load more options
      const itemCount = await this.menuItems.count();
      if (itemCount > 0) {
        await this.menuItems.last().scrollIntoViewIfNeeded();
        await this.page.waitForTimeout(200);
      }

      // Check if we've reached the end
      const newCount = await this.menuItems.count();
      if (newCount === itemCount) {
        // No new items loaded, option not found
        break;
      }

      scrollAttempts++;
    }

    console.warn(`Option "${text}" not found in dropdown`);
    return false;
  }

  // ============================================
  // DESELECTION METHODS
  // ============================================

  /**
   * Clear the current selection
   */
  async clear(): Promise<void> {
    if (await this.clearButton.isVisible().catch(() => false)) {
      await this.clearButton.click();
    } else {
      // For multiple select, might need to deselect each item
      await this.open();
      const selectedItems = this.menuItems.locator('.v-list-item--active');
      const count = await selectedItems.count();
      for (let i = 0; i < count; i++) {
        await selectedItems.first().click();
        await this.page.waitForTimeout(100);
      }
      await this.close();
    }
  }

  /**
   * Deselect an option by text (for multi-select)
   * @param text - Text of the option to deselect
   */
  async deselectByText(text: string): Promise<void> {
    await this.open();
    const option = this.menuItems.filter({ hasText: text }).first();
    if (await option.locator('.v-list-item--active, [aria-selected="true"]').isVisible().catch(() => false)) {
      await option.click();
    }
    await this.close();
  }

  // ============================================
  // OPEN/CLOSE METHODS
  // ============================================

  /**
   * Open the dropdown menu
   */
  async open(): Promise<void> {
    if (await this.isOpen()) {
      return; // Already open
    }

    await this.container.click();
    await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Close the dropdown menu
   */
  async close(): Promise<void> {
    if (!await this.isOpen()) {
      return; // Already closed
    }

    // Press Escape or click outside
    await this.page.keyboard.press('Escape');
    await this.waitForClosed();
  }

  /**
   * Check if dropdown menu is open
   * @returns Promise resolving to true if open
   */
  async isOpen(): Promise<boolean> {
    return await this.menu.isVisible().catch(() => false);
  }

  /**
   * Wait for dropdown menu to close
   */
  async waitForClosed(): Promise<void> {
    await this.menu.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });
  }

  /**
   * Wait for options to be loaded
   */
  async waitForOptionsLoaded(): Promise<void> {
    // Wait for loading indicator to disappear
    await this.loadingIndicator.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });

    // Wait for at least one option or no-data message
    await Promise.race([
      this.menuItems.first().waitFor({ state: 'visible', timeout: this.options.timeout }),
      this.noDataMessage.waitFor({ state: 'visible', timeout: this.options.timeout })
    ]).catch(() => { });
  }

  // ============================================
  // GETTER METHODS
  // ============================================

  /**
   * Get the currently selected text
   * @returns Promise resolving to selected text
   */
  async getSelectedText(): Promise<string> {
    if (this.options.isVuetify) {
      const selections = this.container.locator('.v-select__selection, .v-chip__content');
      const count = await selections.count();

      if (count === 0) {
        return '';
      }

      if (this.options.multiple) {
        const texts: string[] = [];
        for (let i = 0; i < count; i++) {
          texts.push(await selections.nth(i).textContent() || '');
        }
        return texts.join(', ');
      }

      return await selections.first().textContent() || '';
    } else {
      // Native select
      const selectedOption = this.input.locator('option:checked');
      return await selectedOption.textContent() || '';
    }
  }

  /**
   * Get all selected values (for multi-select)
   * @returns Promise resolving to array of selected texts
   */
  async getSelectedValues(): Promise<string[]> {
    const selections = this.container.locator('.v-select__selection, .v-chip__content');
    const count = await selections.count();
    const values: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await selections.nth(i).textContent();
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
    await this.waitForOptionsLoaded();

    const options: string[] = [];
    const count = await this.menuItems.count();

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
    await this.waitForOptionsLoaded();
    const count = await this.menuItems.count();
    await this.close();
    return count;
  }

  // ============================================
  // SEARCH/FILTER METHODS
  // ============================================

  /**
   * Type to search/filter options (for searchable dropdowns)
   * @param searchText - Text to search for
   */
  async search(searchText: string): Promise<void> {
    await this.open();
    await this.searchInput.fill(searchText);
    await this.waitForOptionsLoaded();
  }

  /**
   * Clear the search input
   */
  async clearSearch(): Promise<void> {
    await this.searchInput.clear();
    await this.waitForOptionsLoaded();
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if the dropdown is disabled
   * @returns Promise resolving to true if disabled
   */
  async isDisabled(): Promise<boolean> {
    const isDisabled = await this.container.locator('.v-input--disabled, [disabled]').count();
    return isDisabled > 0;
  }

  /**
   * Check if dropdown has validation error
   * @returns Promise resolving to true if error exists
   */
  async hasError(): Promise<boolean> {
    const errorState = await this.container.locator('.v-input--error, .error--text').count();
    return errorState > 0;
  }

  /**
   * Get validation error message
   * @returns Promise resolving to error message text
   */
  async getErrorMessage(): Promise<string> {
    const errorMessage = this.container.locator('.v-messages__message, .error-message');
    if (await errorMessage.isVisible()) {
      return await errorMessage.textContent() || '';
    }
    return '';
  }

  /**
   * Check if dropdown has no options available
   * @returns Promise resolving to true if empty
   */
  async hasNoOptions(): Promise<boolean> {
    await this.open();
    const isEmpty = await this.noDataMessage.isVisible().catch(() => false);
    await this.close();
    return isEmpty;
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert dropdown has specific selected value
   * @param expectedText - Expected selected text
   */
  async expectSelectedText(expectedText: string): Promise<void> {
    const actualText = await this.getSelectedText();
    expect(actualText).toContain(expectedText);
  }

  /**
   * Assert dropdown contains specific option
   * @param optionText - Option text to look for
   */
  async expectContainsOption(optionText: string): Promise<void> {
    await this.open();
    await this.waitForOptionsLoaded();
    const option = this.menuItems.filter({ hasText: optionText });
    await expect(option).toBeVisible();
    await this.close();
  }

  /**
   * Assert dropdown is empty (has no selection)
   */
  async expectEmpty(): Promise<void> {
    const selectedText = await this.getSelectedText();
    expect(selectedText).toBe('');
  }
}
