/**
 * @file data-grid.component.ts
 * @description Component wrapper for data grid/table interactions.
 * Handles common data grid operations like sorting, filtering, pagination, and row selection.
 * @module pages/common/components
 *
 * Source Files Referenced (from xfit repo):
 * - Various Vue components using v-data-table
 */
import { Page, Locator, expect } from '@playwright/test';

/**
 * Configuration options for DataGridComponent
 */
export interface DataGridOptions {
  /** CSS selector or locator for the grid container */
  containerSelector?: string;
  /** Whether the grid uses virtual scrolling */
  virtualScrolling?: boolean;
  /** Timeout for grid operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for interacting with data grids and tables.
 * Supports both standard HTML tables and Vuetify v-data-table components.
 *
 * @example
 * ```typescript
 * const grid = new DataGridComponent(page, { containerSelector: '[data-testid="patient-grid"]' });
 * await grid.waitForGridLoaded();
 * await grid.clickRow(0);
 * const rowCount = await grid.getRowCount();
 * ```
 */
export class DataGridComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: DataGridOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** Table header row */
  readonly headerRow: Locator;

  /** Table body containing data rows */
  readonly tableBody: Locator;

  /** All data rows in the grid */
  readonly rows: Locator;

  /** Loading indicator within the grid */
  readonly loadingIndicator: Locator;

  /** No data message */
  readonly noDataMessage: Locator;

  /** Pagination controls */
  readonly pagination: Locator;

  /** Items per page selector */
  readonly itemsPerPage: Locator;

  constructor(page: Page, options: DataGridOptions = {}) {
    this.page = page;
    this.options = {
      containerSelector: '.v-data-table, [data-testid="data-grid"], table',
      virtualScrolling: false,
      timeout: 30000,
      ...options
    };

    this.container = page.locator(this.options.containerSelector!);
    this.headerRow = this.container.locator('thead tr, .v-data-table-header tr');
    this.tableBody = this.container.locator('tbody');
    this.rows = this.tableBody.locator('tr:not(.v-data-table__empty-wrapper tr)');
    this.loadingIndicator = this.container.locator('.v-data-table__progress, .v-progress-linear, [data-testid="grid-loading"]');
    this.noDataMessage = this.container.locator('.v-data-table__empty-wrapper, [data-testid="no-data"]');
    this.pagination = this.container.locator('.v-data-footer, .v-pagination, [data-testid="pagination"]');
    this.itemsPerPage = this.container.locator('.v-data-footer__select, [data-testid="items-per-page"]');
  }

  // ============================================
  // LOADING & STATE METHODS
  // ============================================

  /**
   * Wait for the grid to finish loading data
   * @param timeout - Maximum time to wait in milliseconds
   */
  async waitForGridLoaded(timeout?: number): Promise<void> {
    const waitTimeout = timeout ?? this.options.timeout!;

    // Wait for loading indicator to disappear
    await this.loadingIndicator
      .waitFor({ state: 'hidden', timeout: waitTimeout })
      .catch(() => { /* Loading indicator may not exist */ });

    // Wait for either rows or no-data message to be visible
    await Promise.race([
      this.rows.first().waitFor({ state: 'visible', timeout: waitTimeout }),
      this.noDataMessage.waitFor({ state: 'visible', timeout: waitTimeout })
    ]).catch(() => { /* Grid might be empty */ });
  }

  /**
   * Check if the grid is currently loading
   * @returns Promise resolving to true if loading
   */
  async isLoading(): Promise<boolean> {
    return await this.loadingIndicator.isVisible().catch(() => false);
  }

  /**
   * Check if the grid has no data
   * @returns Promise resolving to true if empty
   */
  async isEmpty(): Promise<boolean> {
    return await this.noDataMessage.isVisible().catch(() => false);
  }

  // ============================================
  // ROW OPERATIONS
  // ============================================

  /**
   * Get the total number of rows in the grid
   * @returns Promise resolving to row count
   */
  async getRowCount(): Promise<number> {
    await this.waitForGridLoaded();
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
   * Get a row by text content (partial match)
   * @param text - Text to search for in the row
   * @returns Locator for the matching row
   */
  getRowByText(text: string): Locator {
    return this.rows.filter({ hasText: text });
  }

  /**
   * Click on a specific row by index
   * @param index - Row index (0-based)
   */
  async clickRow(index: number): Promise<void> {
    await this.waitForGridLoaded();
    await this.getRow(index).click();
  }

  /**
   * Click on a row containing specific text
   * @param text - Text to search for
   */
  async clickRowByText(text: string): Promise<void> {
    await this.waitForGridLoaded();
    await this.getRowByText(text).first().click();
  }

  /**
   * Double-click on a specific row by index
   * @param index - Row index (0-based)
   */
  async doubleClickRow(index: number): Promise<void> {
    await this.waitForGridLoaded();
    await this.getRow(index).dblclick();
  }

  /**
   * Get all text content from a specific row
   * @param index - Row index
   * @returns Promise resolving to array of cell texts
   */
  async getRowText(index: number): Promise<string[]> {
    await this.waitForGridLoaded();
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
  // CELL OPERATIONS
  // ============================================

  /**
   * Get a specific cell by row and column index
   * @param rowIndex - Row index (0-based)
   * @param columnIndex - Column index (0-based)
   * @returns Locator for the cell
   */
  getCell(rowIndex: number, columnIndex: number): Locator {
    return this.getRow(rowIndex).locator('td').nth(columnIndex);
  }

  /**
   * Get cell text by row and column index
   * @param rowIndex - Row index
   * @param columnIndex - Column index
   * @returns Promise resolving to cell text
   */
  async getCellText(rowIndex: number, columnIndex: number): Promise<string> {
    await this.waitForGridLoaded();
    return await this.getCell(rowIndex, columnIndex).textContent() || '';
  }

  /**
   * Get cell by column header name
   * @param rowIndex - Row index
   * @param columnName - Column header text
   * @returns Locator for the cell
   */
  async getCellByColumnName(rowIndex: number, columnName: string): Promise<Locator> {
    const columnIndex = await this.getColumnIndex(columnName);
    return this.getCell(rowIndex, columnIndex);
  }

  /**
   * Click on a specific cell
   * @param rowIndex - Row index
   * @param columnIndex - Column index
   */
  async clickCell(rowIndex: number, columnIndex: number): Promise<void> {
    await this.waitForGridLoaded();
    await this.getCell(rowIndex, columnIndex).click();
  }

  // ============================================
  // COLUMN OPERATIONS
  // ============================================

  /**
   * Get all column headers
   * @returns Promise resolving to array of header texts
   */
  async getColumnHeaders(): Promise<string[]> {
    const headers = this.headerRow.locator('th');
    const count = await headers.count();
    const texts: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await headers.nth(i).textContent();
      texts.push(text?.trim() || '');
    }

    return texts;
  }

  /**
   * Get column index by header name
   * @param columnName - Column header text
   * @returns Promise resolving to column index
   */
  async getColumnIndex(columnName: string): Promise<number> {
    const headers = await this.getColumnHeaders();
    const index = headers.findIndex(h => h.toLowerCase().includes(columnName.toLowerCase()));

    if (index === -1) {
      throw new Error(`Column "${columnName}" not found. Available columns: ${headers.join(', ')}`);
    }

    return index;
  }

  /**
   * Get all values from a specific column
   * @param columnIndex - Column index
   * @returns Promise resolving to array of cell values
   */
  async getColumnValues(columnIndex: number): Promise<string[]> {
    await this.waitForGridLoaded();
    const rowCount = await this.getRowCount();
    const values: string[] = [];

    for (let i = 0; i < rowCount; i++) {
      const text = await this.getCellText(i, columnIndex);
      values.push(text.trim());
    }

    return values;
  }

  // ============================================
  // SORTING OPERATIONS
  // ============================================

  /**
   * Sort grid by clicking column header
   * @param columnName - Column header text to sort by
   */
  async sortByColumn(columnName: string): Promise<void> {
    const header = this.headerRow.locator('th').filter({ hasText: columnName });
    await header.click();
    await this.waitForGridLoaded();
  }

  /**
   * Check if column is sorted ascending
   * @param columnName - Column header text
   * @returns Promise resolving to true if sorted ascending
   */
  async isColumnSortedAscending(columnName: string): Promise<boolean> {
    const header = this.headerRow.locator('th').filter({ hasText: columnName });
    const sortIcon = header.locator('.v-data-table-header__icon, .fa-sort-up, .sort-asc');
    return await sortIcon.isVisible().catch(() => false);
  }

  /**
   * Check if column is sorted descending
   * @param columnName - Column header text
   * @returns Promise resolving to true if sorted descending
   */
  async isColumnSortedDescending(columnName: string): Promise<boolean> {
    const header = this.headerRow.locator('th').filter({ hasText: columnName });
    const sortIcon = header.locator('.v-data-table-header__icon.desc, .fa-sort-down, .sort-desc');
    return await sortIcon.isVisible().catch(() => false);
  }

  // ============================================
  // SELECTION OPERATIONS
  // ============================================

  /**
   * Select a row by clicking its checkbox
   * @param index - Row index
   */
  async selectRow(index: number): Promise<void> {
    await this.waitForGridLoaded();
    const checkbox = this.getRow(index).locator('input[type="checkbox"], .v-simple-checkbox');
    await checkbox.click();
  }

  /**
   * Select all rows using header checkbox
   */
  async selectAllRows(): Promise<void> {
    const selectAllCheckbox = this.headerRow.locator('input[type="checkbox"], .v-simple-checkbox');
    await selectAllCheckbox.click();
  }

  /**
   * Check if a row is selected
   * @param index - Row index
   * @returns Promise resolving to true if selected
   */
  async isRowSelected(index: number): Promise<boolean> {
    const row = this.getRow(index);
    const isSelected = await row.evaluate(el => el.classList.contains('v-data-table__selected'));
    return isSelected;
  }

  /**
   * Get all selected rows
   * @returns Promise resolving to array of selected row indices
   */
  async getSelectedRowIndices(): Promise<number[]> {
    await this.waitForGridLoaded();
    const rowCount = await this.getRowCount();
    const selectedIndices: number[] = [];

    for (let i = 0; i < rowCount; i++) {
      if (await this.isRowSelected(i)) {
        selectedIndices.push(i);
      }
    }

    return selectedIndices;
  }

  // ============================================
  // PAGINATION OPERATIONS
  // ============================================

  /**
   * Go to next page
   */
  async nextPage(): Promise<void> {
    const nextButton = this.pagination.locator('[aria-label="Next page"], .v-data-footer__icons-after button:last-child');
    await nextButton.click();
    await this.waitForGridLoaded();
  }

  /**
   * Go to previous page
   */
  async previousPage(): Promise<void> {
    const prevButton = this.pagination.locator('[aria-label="Previous page"], .v-data-footer__icons-before button:last-child');
    await prevButton.click();
    await this.waitForGridLoaded();
  }

  /**
   * Go to a specific page number
   * @param pageNumber - Page number (1-based)
   */
  async goToPage(pageNumber: number): Promise<void> {
    const pageButton = this.pagination.locator(`button:has-text("${pageNumber}")`);
    await pageButton.click();
    await this.waitForGridLoaded();
  }

  /**
   * Get current page number
   * @returns Promise resolving to current page number
   */
  async getCurrentPage(): Promise<number> {
    const currentPage = this.pagination.locator('.v-pagination__item--active, [aria-current="true"]');
    const text = await currentPage.textContent();
    return parseInt(text || '1', 10);
  }

  /**
   * Set items per page
   * @param count - Number of items per page
   */
  async setItemsPerPage(count: number): Promise<void> {
    await this.itemsPerPage.click();
    const option = this.page.locator('.v-list-item, .v-menu__content .v-list-item').filter({ hasText: String(count) });
    await option.click();
    await this.waitForGridLoaded();
  }

  // ============================================
  // FILTERING OPERATIONS
  // ============================================

  /**
   * Filter grid by entering text in search input
   * @param searchText - Text to search for
   */
  async filterBySearch(searchText: string): Promise<void> {
    const searchInput = this.page.locator('[data-testid="grid-search"], .v-text-field input').first();
    await searchInput.fill(searchText);
    await this.waitForGridLoaded();
  }

  /**
   * Clear search filter
   */
  async clearSearch(): Promise<void> {
    const searchInput = this.page.locator('[data-testid="grid-search"], .v-text-field input').first();
    await searchInput.clear();
    await this.waitForGridLoaded();
  }

  // ============================================
  // ASSERTION HELPERS
  // ============================================

  /**
   * Assert grid has expected row count
   * @param expectedCount - Expected number of rows
   */
  async expectRowCount(expectedCount: number): Promise<void> {
    await this.waitForGridLoaded();
    await expect(this.rows).toHaveCount(expectedCount);
  }

  /**
   * Assert grid contains specific text
   * @param text - Text to search for
   */
  async expectContainsText(text: string): Promise<void> {
    await this.waitForGridLoaded();
    await expect(this.container).toContainText(text);
  }

  /**
   * Assert grid is empty
   */
  async expectEmpty(): Promise<void> {
    await expect(this.noDataMessage).toBeVisible();
  }

  /**
   * Assert grid is not empty
   */
  async expectNotEmpty(): Promise<void> {
    await this.waitForGridLoaded();
    const count = await this.getRowCount();
    expect(count).toBeGreaterThan(0);
  }
}
