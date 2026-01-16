/**
 * @file v-data-table.component.ts
 * @description Vuetify v-data-table component wrapper for Playwright.
 * Handles Vuetify 2.5 data table interactions including sorting, pagination, and selection.
 * @module pages/common/components/vuetify
 *
 * Source Files Referenced (from xfit repo):
 * - Various Vue components using v-data-table for lists and grids
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for VDataTableComponent
 */
export interface VDataTableOptions {
  /** CSS selector for the table container */
  containerSelector?: string;
  /** Whether rows are selectable */
  selectable?: boolean;
  /** Whether the table has expandable rows */
  expandable?: boolean;
  /** Whether the table uses virtual scrolling */
  virtualScrolling?: boolean;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for Vuetify v-data-table elements.
 * Handles sorting, filtering, pagination, row selection, and expansion.
 *
 * @example
 * ```typescript
 * const table = new VDataTableComponent(page, '[data-testid="patients-table"]');
 * await table.waitForLoaded();
 * await table.sortByColumn('Name');
 * await table.clickRow(0);
 * ```
 */
export class VDataTableComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: VDataTableOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** Table wrapper */
  readonly wrapper: Locator;

  /** Table header */
  readonly header: Locator;

  /** Header row */
  readonly headerRow: Locator;

  /** All header cells */
  readonly headerCells: Locator;

  /** Table body */
  readonly body: Locator;

  /** All data rows (excluding empty/loading rows) */
  readonly rows: Locator;

  /** Loading indicator */
  readonly loadingIndicator: Locator;

  /** Progress bar */
  readonly progressBar: Locator;

  /** No data message */
  readonly noDataMessage: Locator;

  /** Select all checkbox in header */
  readonly selectAllCheckbox: Locator;

  /** Footer */
  readonly footer: Locator;

  /** Pagination controls */
  readonly pagination: Locator;

  /** Items per page selector */
  readonly itemsPerPage: Locator;

  /** Page info text */
  readonly pageInfo: Locator;

  constructor(page: Page, containerOrSelector: Locator | string, options: VDataTableOptions = {}) {
    this.page = page;
    this.options = {
      containerSelector: '.v-data-table',
      selectable: false,
      expandable: false,
      virtualScrolling: false,
      timeout: 30000,
      ...options
    };

    // Set container based on input type
    if (typeof containerOrSelector === 'string') {
      this.container = page.locator(containerOrSelector);
    } else {
      this.container = containerOrSelector;
    }

    // Initialize locators for Vuetify v-data-table structure
    this.wrapper = this.container.locator('.v-data-table__wrapper');
    this.header = this.container.locator('.v-data-table-header, thead');
    this.headerRow = this.header.locator('tr');
    this.headerCells = this.headerRow.locator('th');
    this.body = this.container.locator('tbody');
    this.rows = this.body.locator('tr:not(.v-data-table__empty-wrapper tr):not(.v-data-table__progress)');
    this.loadingIndicator = this.container.locator('.v-data-table__progress, .v-progress-linear');
    this.progressBar = this.container.locator('.v-progress-linear');
    this.noDataMessage = this.container.locator('.v-data-table__empty-wrapper');
    this.selectAllCheckbox = this.headerRow.locator('.v-simple-checkbox, input[type="checkbox"]');
    this.footer = this.container.locator('.v-data-footer');
    this.pagination = this.footer.locator('.v-data-footer__pagination');
    this.itemsPerPage = this.footer.locator('.v-data-footer__select');
    this.pageInfo = this.footer.locator('.v-data-footer__pagination');
  }

  // ============================================
  // LOADING STATE METHODS
  // ============================================

  /**
   * Wait for table to finish loading
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForLoaded(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;

    // Wait for loading indicator to disappear
    await this.loadingIndicator
      .waitFor({ state: 'hidden', timeout: waitTimeout })
      .catch(() => { });

    await this.progressBar
      .waitFor({ state: 'hidden', timeout: waitTimeout })
      .catch(() => { });

    // Wait for either rows or no-data message
    await Promise.race([
      this.rows.first().waitFor({ state: 'visible', timeout: waitTimeout }),
      this.noDataMessage.waitFor({ state: 'visible', timeout: waitTimeout })
    ]).catch(() => { });
  }

  /**
   * Check if table is loading
   * @returns Promise resolving to true if loading
   */
  async isLoading(): Promise<boolean> {
    return await this.loadingIndicator.isVisible().catch(() => false) ||
      await this.progressBar.isVisible().catch(() => false);
  }

  /**
   * Check if table is empty
   * @returns Promise resolving to true if empty
   */
  async isEmpty(): Promise<boolean> {
    return await this.noDataMessage.isVisible().catch(() => false);
  }

  // ============================================
  // ROW METHODS
  // ============================================

  /**
   * Get total number of rows
   * @returns Promise resolving to row count
   */
  async getRowCount(): Promise<number> {
    await this.waitForLoaded();
    return await this.rows.count();
  }

  /**
   * Get a specific row by index (0-based)
   * @param index - Row index
   * @returns Locator for the row
   */
  getRow(index: number): Locator {
    return this.rows.nth(index);
  }

  /**
   * Get row by text content
   * @param text - Text to search for in the row
   * @returns Locator for matching row
   */
  getRowByText(text: string): Locator {
    return this.rows.filter({ hasText: text });
  }

  /**
   * Click on a row by index
   * @param index - Row index
   */
  async clickRow(index: number): Promise<void> {
    await this.waitForLoaded();
    await this.getRow(index).click();
  }

  /**
   * Click on a row containing specific text
   * @param text - Text to search for
   */
  async clickRowByText(text: string): Promise<void> {
    await this.waitForLoaded();
    await this.getRowByText(text).first().click();
  }

  /**
   * Double-click on a row
   * @param index - Row index
   */
  async doubleClickRow(index: number): Promise<void> {
    await this.waitForLoaded();
    await this.getRow(index).dblclick();
  }

  /**
   * Get text content of a row
   * @param index - Row index
   * @returns Promise resolving to array of cell texts
   */
  async getRowText(index: number): Promise<string[]> {
    await this.waitForLoaded();
    const cells = this.getRow(index).locator('td');
    const count = await cells.count();
    const texts: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await cells.nth(i).textContent();
      texts.push(text?.trim() || '');
    }

    return texts;
  }

  // ============================================
  // CELL METHODS
  // ============================================

  /**
   * Get cell by row and column index
   * @param rowIndex - Row index
   * @param columnIndex - Column index
   * @returns Locator for the cell
   */
  getCell(rowIndex: number, columnIndex: number): Locator {
    return this.getRow(rowIndex).locator('td').nth(columnIndex);
  }

  /**
   * Get cell text
   * @param rowIndex - Row index
   * @param columnIndex - Column index
   * @returns Promise resolving to cell text
   */
  async getCellText(rowIndex: number, columnIndex: number): Promise<string> {
    await this.waitForLoaded();
    return await this.getCell(rowIndex, columnIndex).textContent() || '';
  }

  /**
   * Get cell by column header name
   * @param rowIndex - Row index
   * @param columnName - Column header text
   * @returns Promise resolving to cell locator
   */
  async getCellByColumnName(rowIndex: number, columnName: string): Promise<Locator> {
    const columnIndex = await this.getColumnIndex(columnName);
    return this.getCell(rowIndex, columnIndex);
  }

  /**
   * Click on a cell
   * @param rowIndex - Row index
   * @param columnIndex - Column index
   */
  async clickCell(rowIndex: number, columnIndex: number): Promise<void> {
    await this.waitForLoaded();
    await this.getCell(rowIndex, columnIndex).click();
  }

  // ============================================
  // COLUMN METHODS
  // ============================================

  /**
   * Get all column headers
   * @returns Promise resolving to array of header texts
   */
  async getColumnHeaders(): Promise<string[]> {
    const count = await this.headerCells.count();
    const headers: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await this.headerCells.nth(i).textContent();
      headers.push(text?.trim() || '');
    }

    return headers;
  }

  /**
   * Get column index by header name
   * @param columnName - Column header text
   * @returns Promise resolving to column index
   */
  async getColumnIndex(columnName: string): Promise<number> {
    const headers = await this.getColumnHeaders();
    const index = headers.findIndex(h =>
      h.toLowerCase().includes(columnName.toLowerCase())
    );

    if (index === -1) {
      throw new Error(`Column "${columnName}" not found. Available: ${headers.join(', ')}`);
    }

    return index;
  }

  /**
   * Get all values from a column
   * @param columnIndex - Column index
   * @returns Promise resolving to array of cell values
   */
  async getColumnValues(columnIndex: number): Promise<string[]> {
    await this.waitForLoaded();
    const rowCount = await this.getRowCount();
    const values: string[] = [];

    for (let i = 0; i < rowCount; i++) {
      const text = await this.getCellText(i, columnIndex);
      values.push(text.trim());
    }

    return values;
  }

  // ============================================
  // SORTING METHODS
  // ============================================

  /**
   * Sort by column (click header)
   * @param columnName - Column header text
   */
  async sortByColumn(columnName: string): Promise<void> {
    const header = this.headerCells.filter({ hasText: columnName }).first();
    await header.click();
    await this.waitForLoaded();
  }

  /**
   * Sort column ascending
   * @param columnName - Column header text
   */
  async sortAscending(columnName: string): Promise<void> {
    if (await this.isColumnSortedDescending(columnName)) {
      await this.sortByColumn(columnName); // Click to toggle
    } else if (!await this.isColumnSortedAscending(columnName)) {
      await this.sortByColumn(columnName); // Click to sort ascending
    }
  }

  /**
   * Sort column descending
   * @param columnName - Column header text
   */
  async sortDescending(columnName: string): Promise<void> {
    if (await this.isColumnSortedAscending(columnName)) {
      await this.sortByColumn(columnName); // Click to toggle to descending
    } else if (!await this.isColumnSortedDescending(columnName)) {
      await this.sortByColumn(columnName);
      await this.sortByColumn(columnName); // Click twice to get to descending
    }
  }

  /**
   * Check if column is sorted ascending
   * @param columnName - Column header text
   * @returns Promise resolving to true if sorted ascending
   */
  async isColumnSortedAscending(columnName: string): Promise<boolean> {
    const header = this.headerCells.filter({ hasText: columnName });
    const sortIcon = header.locator('.v-data-table-header__icon');
    const iconClass = await sortIcon.getAttribute('class') || '';
    return iconClass.includes('asc') || (await sortIcon.locator('.mdi-arrow-up').count() > 0);
  }

  /**
   * Check if column is sorted descending
   * @param columnName - Column header text
   * @returns Promise resolving to true if sorted descending
   */
  async isColumnSortedDescending(columnName: string): Promise<boolean> {
    const header = this.headerCells.filter({ hasText: columnName });
    const sortIcon = header.locator('.v-data-table-header__icon');
    const iconClass = await sortIcon.getAttribute('class') || '';
    return iconClass.includes('desc') || (await sortIcon.locator('.mdi-arrow-down').count() > 0);
  }

  // ============================================
  // SELECTION METHODS
  // ============================================

  /**
   * Select a row by clicking its checkbox
   * @param index - Row index
   */
  async selectRow(index: number): Promise<void> {
    await this.waitForLoaded();
    const checkbox = this.getRow(index).locator('.v-simple-checkbox, input[type="checkbox"]');
    await checkbox.click();
  }

  /**
   * Select all rows
   */
  async selectAll(): Promise<void> {
    await this.selectAllCheckbox.click();
  }

  /**
   * Deselect all rows
   */
  async deselectAll(): Promise<void> {
    // If checkbox is checked, click to uncheck
    const isChecked = await this.selectAllCheckbox.locator('.v-icon--active, [aria-checked="true"]').count() > 0;
    if (isChecked) {
      await this.selectAllCheckbox.click();
    }
  }

  /**
   * Check if row is selected
   * @param index - Row index
   * @returns Promise resolving to true if selected
   */
  async isRowSelected(index: number): Promise<boolean> {
    const row = this.getRow(index);
    return await row.locator('.v-data-table__selected').count() > 0 ||
      await row.locator('[aria-selected="true"]').count() > 0;
  }

  /**
   * Get indices of all selected rows
   * @returns Promise resolving to array of selected row indices
   */
  async getSelectedRowIndices(): Promise<number[]> {
    await this.waitForLoaded();
    const rowCount = await this.getRowCount();
    const selected: number[] = [];

    for (let i = 0; i < rowCount; i++) {
      if (await this.isRowSelected(i)) {
        selected.push(i);
      }
    }

    return selected;
  }

  // ============================================
  // EXPANSION METHODS
  // ============================================

  /**
   * Expand a row (click expand button)
   * @param index - Row index
   */
  async expandRow(index: number): Promise<void> {
    if (!this.options.expandable) {
      console.warn('Table may not have expandable rows');
    }

    const expandButton = this.getRow(index).locator('.v-data-table__expand-icon, [aria-label="expand"]');
    await expandButton.click();
  }

  /**
   * Collapse a row
   * @param index - Row index
   */
  async collapseRow(index: number): Promise<void> {
    const expandButton = this.getRow(index).locator('.v-data-table__expand-icon--active, [aria-expanded="true"]');
    if (await expandButton.count() > 0) {
      await expandButton.click();
    }
  }

  /**
   * Check if row is expanded
   * @param index - Row index
   * @returns Promise resolving to true if expanded
   */
  async isRowExpanded(index: number): Promise<boolean> {
    const row = this.getRow(index);
    return await row.locator('.v-data-table__expand-icon--active').count() > 0;
  }

  // ============================================
  // PAGINATION METHODS
  // ============================================

  /**
   * Go to next page
   */
  async nextPage(): Promise<void> {
    const nextButton = this.footer.locator('.v-data-footer__icons-after button:last-child, [aria-label="Next page"]');
    await nextButton.click();
    await this.waitForLoaded();
  }

  /**
   * Go to previous page
   */
  async previousPage(): Promise<void> {
    const prevButton = this.footer.locator('.v-data-footer__icons-before button:last-child, [aria-label="Previous page"]');
    await prevButton.click();
    await this.waitForLoaded();
  }

  /**
   * Set items per page
   * @param count - Number of items per page
   */
  async setItemsPerPage(count: number): Promise<void> {
    await this.itemsPerPage.click();
    const option = this.page.locator('.v-menu__content.menuable__content__active .v-list-item')
      .filter({ hasText: String(count) });
    await option.click();
    await this.waitForLoaded();
  }

  /**
   * Get current page info text
   * @returns Promise resolving to page info text (e.g., "1-10 of 100")
   */
  async getPageInfo(): Promise<string> {
    return await this.pageInfo.textContent() || '';
  }

  // ============================================
  // SEARCH/FILTER METHODS
  // ============================================

  /**
   * Filter table using search input
   * @param searchText - Text to search for
   */
  async search(searchText: string): Promise<void> {
    const searchInput = this.page.locator('.v-text-field input[type="text"]').first();
    await searchInput.fill(searchText);
    await this.waitForLoaded();
  }

  /**
   * Clear search filter
   */
  async clearSearch(): Promise<void> {
    const searchInput = this.page.locator('.v-text-field input[type="text"]').first();
    await searchInput.clear();
    await this.waitForLoaded();
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert table has expected row count
   * @param expectedCount - Expected number of rows
   */
  async expectRowCount(expectedCount: number): Promise<void> {
    await this.waitForLoaded();
    await expect(this.rows).toHaveCount(expectedCount);
  }

  /**
   * Assert table contains text
   * @param text - Expected text
   */
  async expectContainsText(text: string): Promise<void> {
    await this.waitForLoaded();
    await expect(this.container).toContainText(text);
  }

  /**
   * Assert table is empty
   */
  async expectEmpty(): Promise<void> {
    await expect(this.noDataMessage).toBeVisible();
  }

  /**
   * Assert table is not empty
   */
  async expectNotEmpty(): Promise<void> {
    await this.waitForLoaded();
    const count = await this.getRowCount();
    expect(count).toBeGreaterThan(0);
  }

  /**
   * Assert column is sorted ascending
   * @param columnName - Column header text
   */
  async expectColumnSortedAscending(columnName: string): Promise<void> {
    const isSorted = await this.isColumnSortedAscending(columnName);
    expect(isSorted).toBe(true);
  }

  /**
   * Assert column is sorted descending
   * @param columnName - Column header text
   */
  async expectColumnSortedDescending(columnName: string): Promise<void> {
    const isSorted = await this.isColumnSortedDescending(columnName);
    expect(isSorted).toBe(true);
  }
}
