/**
 * @file v-menu.component.ts
 * @description Vuetify v-menu component wrapper for Playwright.
 * Handles Vuetify 2.5 menu/dropdown menu interactions.
 * @module pages/common/components/vuetify
 *
 * Source Files Referenced (from xfit repo):
 * - Various Vue components using v-menu for context menus and dropdowns
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for VMenuComponent
 */
export interface VMenuOptions {
  /** CSS selector for the activator element */
  activatorSelector?: string;
  /** Whether to close on content click */
  closeOnContentClick?: boolean;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for Vuetify v-menu elements.
 * Handles menu activation, item selection, and nested menus.
 *
 * @example
 * ```typescript
 * const menu = new VMenuComponent(page, page.getByRole('button', { name: 'Options' }));
 * await menu.open();
 * await menu.clickItem('Edit');
 * ```
 */
export class VMenuComponent {
  protected readonly page: Page;
  protected readonly activator: Locator;
  protected readonly options: VMenuOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** The menu content container */
  readonly menu: Locator;

  /** All menu items */
  readonly items: Locator;

  /** Dividers in the menu */
  readonly dividers: Locator;

  /** Subheaders in the menu */
  readonly subheaders: Locator;

  /** Disabled items */
  readonly disabledItems: Locator;

  constructor(page: Page, activatorOrSelector: Locator | string, options: VMenuOptions = {}) {
    this.page = page;
    this.options = {
      closeOnContentClick: true,
      timeout: 10000,
      ...options
    };

    // Set activator based on input type
    if (typeof activatorOrSelector === 'string') {
      this.activator = page.locator(activatorOrSelector);
    } else {
      this.activator = activatorOrSelector;
    }

    // Menu content appears in document body
    this.menu = page.locator('.v-menu__content.menuable__content__active');
    this.items = this.menu.locator('.v-list-item:not(.v-list-item--disabled)');
    this.dividers = this.menu.locator('.v-divider');
    this.subheaders = this.menu.locator('.v-subheader');
    this.disabledItems = this.menu.locator('.v-list-item--disabled');
  }

  // ============================================
  // OPEN/CLOSE METHODS
  // ============================================

  /**
   * Open the menu by clicking the activator
   */
  async open(): Promise<void> {
    if (await this.isOpen()) {
      return; // Already open
    }

    await this.activator.click();
    await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Close the menu
   */
  async close(): Promise<void> {
    if (!await this.isOpen()) {
      return; // Already closed
    }

    await this.page.keyboard.press('Escape');
    await this.menu.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });
  }

  /**
   * Check if menu is open
   * @returns Promise resolving to true if open
   */
  async isOpen(): Promise<boolean> {
    return await this.menu.isVisible().catch(() => false);
  }

  /**
   * Wait for menu to close
   */
  async waitForClose(): Promise<void> {
    await this.menu.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });
  }

  // ============================================
  // ITEM SELECTION METHODS
  // ============================================

  /**
   * Click a menu item by text
   * @param itemText - Text of the item to click
   */
  async clickItem(itemText: string): Promise<void> {
    await this.open();
    const item = this.items.filter({ hasText: itemText }).first();
    await item.click();

    if (this.options.closeOnContentClick) {
      await this.waitForClose();
    }
  }

  /**
   * Click a menu item by index (0-based)
   * @param index - Index of the item
   */
  async clickItemByIndex(index: number): Promise<void> {
    await this.open();
    await this.items.nth(index).click();

    if (this.options.closeOnContentClick) {
      await this.waitForClose();
    }
  }

  /**
   * Click a menu item by icon class
   * @param iconClass - Icon class (e.g., 'mdi-edit', 'fa-trash')
   */
  async clickItemByIcon(iconClass: string): Promise<void> {
    await this.open();
    const item = this.menu.locator(`.v-list-item:has(.${iconClass}), .v-list-item:has([class*="${iconClass}"])`);
    await item.click();

    if (this.options.closeOnContentClick) {
      await this.waitForClose();
    }
  }

  /**
   * Hover over a menu item (for nested menus)
   * @param itemText - Text of the item to hover
   */
  async hoverItem(itemText: string): Promise<void> {
    await this.open();
    const item = this.items.filter({ hasText: itemText }).first();
    await item.hover();
  }

  // ============================================
  // GETTER METHODS
  // ============================================

  /**
   * Get all menu item texts
   * @returns Promise resolving to array of item texts
   */
  async getItemTexts(): Promise<string[]> {
    await this.open();
    const count = await this.items.count();
    const texts: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await this.items.nth(i).textContent();
      if (text) {
        texts.push(text.trim());
      }
    }

    await this.close();
    return texts;
  }

  /**
   * Get the number of menu items
   * @returns Promise resolving to item count
   */
  async getItemCount(): Promise<number> {
    await this.open();
    const count = await this.items.count();
    await this.close();
    return count;
  }

  /**
   * Get a specific menu item locator by text
   * @param itemText - Item text
   * @returns Locator for the item
   */
  getItem(itemText: string): Locator {
    return this.items.filter({ hasText: itemText });
  }

  // ============================================
  // STATE METHODS
  // ============================================

  /**
   * Check if a menu item exists
   * @param itemText - Item text to search for
   * @returns Promise resolving to true if item exists
   */
  async hasItem(itemText: string): Promise<boolean> {
    await this.open();
    const item = this.items.filter({ hasText: itemText });
    const exists = await item.count() > 0;
    await this.close();
    return exists;
  }

  /**
   * Check if a menu item is disabled
   * @param itemText - Item text
   * @returns Promise resolving to true if disabled
   */
  async isItemDisabled(itemText: string): Promise<boolean> {
    await this.open();
    const disabledItem = this.disabledItems.filter({ hasText: itemText });
    const isDisabled = await disabledItem.count() > 0;
    await this.close();
    return isDisabled;
  }

  /**
   * Check if menu is empty
   * @returns Promise resolving to true if no items
   */
  async isEmpty(): Promise<boolean> {
    await this.open();
    const count = await this.items.count();
    await this.close();
    return count === 0;
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert menu is open
   */
  async expectOpen(): Promise<void> {
    await expect(this.menu).toBeVisible();
  }

  /**
   * Assert menu is closed
   */
  async expectClosed(): Promise<void> {
    await expect(this.menu).not.toBeVisible();
  }

  /**
   * Assert menu has specific item
   * @param itemText - Expected item text
   */
  async expectHasItem(itemText: string): Promise<void> {
    const hasItem = await this.hasItem(itemText);
    expect(hasItem).toBe(true);
  }

  /**
   * Assert menu has specific number of items
   * @param expectedCount - Expected item count
   */
  async expectItemCount(expectedCount: number): Promise<void> {
    const count = await this.getItemCount();
    expect(count).toBe(expectedCount);
  }

  /**
   * Assert menu item is disabled
   * @param itemText - Item text
   */
  async expectItemDisabled(itemText: string): Promise<void> {
    const isDisabled = await this.isItemDisabled(itemText);
    expect(isDisabled).toBe(true);
  }

  /**
   * Assert menu item is enabled
   * @param itemText - Item text
   */
  async expectItemEnabled(itemText: string): Promise<void> {
    const isDisabled = await this.isItemDisabled(itemText);
    expect(isDisabled).toBe(false);
  }
}

/**
 * Context menu component (right-click menu)
 */
export class VContextMenuComponent extends VMenuComponent {
  constructor(page: Page, options: VMenuOptions = {}) {
    // Context menu doesn't have a fixed activator
    super(page, 'body', options);
  }

  /**
   * Open context menu at specific coordinates
   * @param x - X coordinate
   * @param y - Y coordinate
   */
  async openAt(x: number, y: number): Promise<void> {
    await this.page.mouse.click(x, y, { button: 'right' });
    await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Open context menu on a specific element
   * @param element - Element locator to right-click
   */
  async openOnElement(element: Locator): Promise<void> {
    await element.click({ button: 'right' });
    await this.menu.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Override open method - context menus don't use activator
   */
  async open(): Promise<void> {
    // Context menu requires right-click, use openOnElement or openAt instead
    console.warn('Context menu requires openOnElement() or openAt() instead of open()');
  }
}
