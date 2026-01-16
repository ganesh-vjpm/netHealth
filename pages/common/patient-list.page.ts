/**
 * @file patient-list.page.ts
 * @description Page Object for patient listing/grid functionality.
 * Handles patient data tables, sorting, filtering, pagination, and row interactions.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Patient/PatientSearchResultList.vue
 * - Various v-data-table implementations across the application
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/PatientSearchFacilityAdminPageObjects.cs
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Enum for sort direction
 */
export enum SortDirection {
  Ascending = 'asc',
  Descending = 'desc',
  None = 'none'
}

/**
 * Interface for patient list column configuration
 */
export interface PatientListColumn {
  /** Column name/header */
  name: string;
  /** Column field key */
  field: string;
  /** Whether column is sortable */
  sortable: boolean;
  /** Whether column is visible */
  visible: boolean;
}

/**
 * Interface for patient list row data
 */
export interface PatientListRow {
  /** Patient ID */
  patientId: string;
  /** Patient name */
  name: string;
  /** Patient date of birth */
  dateOfBirth?: string;
  /** Patient MRN */
  mrn?: string;
  /** Patient account number */
  accountNumber?: string;
  /** Patient status (active/inactive) */
  status?: string;
  /** Admission status */
  admissionStatus?: string;
  /** Any additional row data */
  [key: string]: string | undefined;
}

/**
 * Interface for pagination info
 */
export interface PaginationInfo {
  /** Current page number (1-based) */
  currentPage: number;
  /** Total number of pages */
  totalPages: number;
  /** Total number of items */
  totalItems: number;
  /** Items per page */
  itemsPerPage: number;
}

/**
 * Page Object for Patient List functionality.
 * Handles Vuetify v-data-table interactions for patient lists.
 *
 * @example
 * ```typescript
 * const patientList = new PatientListPage(page);
 * await patientList.sortByColumn('Name');
 * await patientList.selectPatient('John Doe');
 * ```
 */
export class PatientListPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern - patient lists appear on various pages */
  readonly urlPattern = /\/patient|\/search|\/list/i;

  // ============================================
  // LOCATORS - Data Table Container
  // ============================================

  /** Main data table container */
  readonly dataTable: Locator;

  /** Data table wrapper */
  readonly dataTableWrapper: Locator;

  /** Table loading overlay */
  readonly loadingOverlay: Locator;

  /** Loading progress indicator */
  readonly loadingProgress: Locator;

  // ============================================
  // LOCATORS - Table Header
  // ============================================

  /** Table header row */
  readonly tableHeader: Locator;

  /** All header cells */
  readonly headerCells: Locator;

  /** Sortable header cells */
  readonly sortableHeaders: Locator;

  /** Select all checkbox (if enabled) */
  readonly selectAllCheckbox: Locator;

  /** Header column filter inputs */
  readonly headerFilters: Locator;

  // ============================================
  // LOCATORS - Table Body
  // ============================================

  /** Table body */
  readonly tableBody: Locator;

  /** All data rows */
  readonly dataRows: Locator;

  /** Row checkboxes (for multi-select) */
  readonly rowCheckboxes: Locator;

  /** Selected rows */
  readonly selectedRows: Locator;

  /** Empty state message */
  readonly emptyStateMessage: Locator;

  /** No data message */
  readonly noDataMessage: Locator;

  // ============================================
  // LOCATORS - Pagination
  // ============================================

  /** Pagination container */
  readonly pagination: Locator;

  /** Items per page dropdown */
  readonly itemsPerPageDropdown: Locator;

  /** Current page display */
  readonly currentPageDisplay: Locator;

  /** Previous page button */
  readonly previousPageButton: Locator;

  /** Next page button */
  readonly nextPageButton: Locator;

  /** First page button */
  readonly firstPageButton: Locator;

  /** Last page button */
  readonly lastPageButton: Locator;

  /** Page number buttons */
  readonly pageNumberButtons: Locator;

  /** Pagination info text */
  readonly paginationInfo: Locator;

  // ============================================
  // LOCATORS - Search & Filter
  // ============================================

  /** Table search input */
  readonly tableSearchInput: Locator;

  /** Filter button/icon */
  readonly filterButton: Locator;

  /** Clear filters button */
  readonly clearFiltersButton: Locator;

  // ============================================
  // LOCATORS - Row Actions
  // ============================================

  /** Row action buttons container */
  readonly rowActions: Locator;

  /** View/Open button in row */
  readonly viewButton: Locator;

  /** Edit button in row */
  readonly editButton: Locator;

  /** Delete button in row */
  readonly deleteButton: Locator;

  /** More actions menu */
  readonly moreActionsMenu: Locator;

  // ============================================
  // LOCATORS - Column Customization
  // ============================================

  /** Column settings button */
  readonly columnSettingsButton: Locator;

  /** Column settings menu/dialog */
  readonly columnSettingsDialog: Locator;

  /** Column visibility checkboxes */
  readonly columnVisibilityCheckboxes: Locator;

  constructor(page: Page) {
    super(page);

    // Data Table Container
    this.dataTable = page.locator('.v-data-table, .patient-list-table, table.data-table');
    this.dataTableWrapper = page.locator('.v-data-table__wrapper');
    this.loadingOverlay = page.locator('.v-data-table__progress, .loading-overlay');
    this.loadingProgress = page.locator('.v-progress-linear, .v-progress-circular');

    // Table Header
    this.tableHeader = this.dataTable.locator('thead');
    this.headerCells = this.tableHeader.locator('th');
    this.sortableHeaders = this.tableHeader.locator('th.sortable, th[aria-sort]');
    this.selectAllCheckbox = this.tableHeader.locator('.v-simple-checkbox, input[type="checkbox"]');
    this.headerFilters = this.tableHeader.locator('input, .v-text-field');

    // Table Body
    this.tableBody = this.dataTable.locator('tbody');
    this.dataRows = this.tableBody.locator('tr:not(.v-data-table__empty-wrapper)');
    this.rowCheckboxes = this.dataRows.locator('.v-simple-checkbox, td input[type="checkbox"]');
    this.selectedRows = this.dataRows.locator('.v-data-table__selected, tr.selected');
    this.emptyStateMessage = page.locator('.v-data-table__empty-wrapper, .empty-state');
    this.noDataMessage = page.locator('text=/no data|no patients|no records/i');

    // Pagination
    this.pagination = page.locator('.v-data-footer, .v-pagination, .pagination');
    this.itemsPerPageDropdown = page.locator('.v-data-footer__select .v-select, [aria-label="Items per page"]');
    this.currentPageDisplay = page.locator('.v-data-footer__pagination, .current-page');
    this.previousPageButton = page.locator('.v-pagination__navigation').first().or(page.getByRole('button', { name: /previous/i }));
    this.nextPageButton = page.locator('.v-pagination__navigation').last().or(page.getByRole('button', { name: /next/i }));
    this.firstPageButton = page.getByRole('button', { name: /first/i });
    this.lastPageButton = page.getByRole('button', { name: /last/i });
    this.pageNumberButtons = page.locator('.v-pagination__item');
    this.paginationInfo = page.locator('.v-data-footer__pagination, .pagination-info');

    // Search & Filter
    this.tableSearchInput = page.locator('.v-data-table input[type="text"], .table-search input');
    this.filterButton = page.locator('.filter-button, [aria-label="Filter"]');
    this.clearFiltersButton = page.getByRole('button', { name: /clear filter/i });

    // Row Actions
    this.rowActions = this.dataRows.locator('.row-actions, .action-buttons');
    this.viewButton = page.locator('.view-btn, [aria-label="View"]');
    this.editButton = page.locator('.edit-btn, [aria-label="Edit"]');
    this.deleteButton = page.locator('.delete-btn, [aria-label="Delete"]');
    this.moreActionsMenu = page.locator('.more-actions, .v-menu');

    // Column Customization
    this.columnSettingsButton = page.locator('.column-settings, [aria-label="Column settings"]');
    this.columnSettingsDialog = page.locator('.column-settings-dialog, [role="dialog"]').filter({ hasText: /column/i });
    this.columnVisibilityCheckboxes = this.columnSettingsDialog.locator('input[type="checkbox"]');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Check if the patient list is loaded
   * @returns Promise resolving to true if loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.dataTable.waitFor({ state: 'visible', timeout: 10000 });
      await this.waitForTableLoaded();
      return true;
    } catch {
      return false;
    }
  }

  /**
   * Wait for table to finish loading
   */
  async waitForTableLoaded(): Promise<void> {
    await this.loadingOverlay.waitFor({ state: 'hidden', timeout: 15000 }).catch(() => {});
    await this.loadingProgress.waitFor({ state: 'hidden', timeout: 15000 }).catch(() => {});
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ACTIONS - Sorting
  // ============================================

  /**
   * Sort table by column name
   * @param columnName - Name of column to sort by
   * @param direction - Sort direction (optional, toggles if not specified)
   */
  async sortByColumn(columnName: string, direction?: SortDirection): Promise<void> {
    const header = this.headerCells.filter({ hasText: columnName });

    if (direction) {
      // Click until we get the desired direction
      const currentSort = await header.getAttribute('aria-sort');
      let clickCount = 0;
      const maxClicks = 3;

      while (clickCount < maxClicks) {
        const sort = await header.getAttribute('aria-sort');
        if (
          (direction === SortDirection.Ascending && sort === 'ascending') ||
          (direction === SortDirection.Descending && sort === 'descending') ||
          (direction === SortDirection.None && sort === 'none')
        ) {
          break;
        }
        await header.click();
        await this.waitForTableLoaded();
        clickCount++;
      }
    } else {
      await header.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Get current sort column and direction
   * @returns Promise resolving to object with column and direction
   */
  async getCurrentSort(): Promise<{ column: string; direction: SortDirection }> {
    const sortedHeader = this.headerCells.locator('[aria-sort="ascending"], [aria-sort="descending"]');

    if (await sortedHeader.count() === 0) {
      return { column: '', direction: SortDirection.None };
    }

    const column = await sortedHeader.textContent() || '';
    const sortAttr = await sortedHeader.getAttribute('aria-sort');
    const direction = sortAttr === 'ascending' ? SortDirection.Ascending : SortDirection.Descending;

    return { column: column.trim(), direction };
  }

  // ============================================
  // ACTIONS - Selection
  // ============================================

  /**
   * Select a patient row by name
   * @param patientName - Name of patient to select
   */
  async selectPatient(patientName: string): Promise<void> {
    const row = this.dataRows.filter({ hasText: patientName }).first();
    await row.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select a row by index (0-based)
   * @param index - Row index to select
   */
  async selectRowByIndex(index: number): Promise<void> {
    const row = this.dataRows.nth(index);
    await row.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Toggle row checkbox by patient name
   * @param patientName - Name of patient
   */
  async toggleRowCheckbox(patientName: string): Promise<void> {
    const row = this.dataRows.filter({ hasText: patientName });
    const checkbox = row.locator('.v-simple-checkbox, input[type="checkbox"]');
    await checkbox.click();
  }

  /**
   * Select all rows using header checkbox
   */
  async selectAllRows(): Promise<void> {
    const isChecked = await this.selectAllCheckbox.isChecked();
    if (!isChecked) {
      await this.selectAllCheckbox.click();
    }
  }

  /**
   * Deselect all rows
   */
  async deselectAllRows(): Promise<void> {
    const isChecked = await this.selectAllCheckbox.isChecked();
    if (isChecked) {
      await this.selectAllCheckbox.click();
    }
  }

  // ============================================
  // ACTIONS - Row Actions
  // ============================================

  /**
   * Click view button for a patient
   * @param patientName - Name of patient
   */
  async viewPatient(patientName: string): Promise<void> {
    const row = this.dataRows.filter({ hasText: patientName });
    await row.locator('.view-btn, [aria-label="View"], a').first().click();
    await this.waitForNavigation();
  }

  /**
   * Click edit button for a patient
   * @param patientName - Name of patient
   */
  async editPatient(patientName: string): Promise<void> {
    const row = this.dataRows.filter({ hasText: patientName });
    await row.locator('.edit-btn, [aria-label="Edit"]').click();
    await this.waitForNavigation();
  }

  /**
   * Get row actions for a patient
   * @param patientName - Name of patient
   * @returns Locator for the row's action buttons
   */
  getRowActions(patientName: string): Locator {
    return this.dataRows.filter({ hasText: patientName }).locator('.row-actions, .action-buttons');
  }

  // ============================================
  // ACTIONS - Pagination
  // ============================================

  /**
   * Go to next page
   */
  async goToNextPage(): Promise<void> {
    if (await this.nextPageButton.isEnabled()) {
      await this.nextPageButton.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Go to previous page
   */
  async goToPreviousPage(): Promise<void> {
    if (await this.previousPageButton.isEnabled()) {
      await this.previousPageButton.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Go to first page
   */
  async goToFirstPage(): Promise<void> {
    if (await this.firstPageButton.isVisible() && await this.firstPageButton.isEnabled()) {
      await this.firstPageButton.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Go to last page
   */
  async goToLastPage(): Promise<void> {
    if (await this.lastPageButton.isVisible() && await this.lastPageButton.isEnabled()) {
      await this.lastPageButton.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Go to a specific page number
   * @param pageNumber - Page number to navigate to (1-based)
   */
  async goToPage(pageNumber: number): Promise<void> {
    const pageButton = this.pageNumberButtons.filter({ hasText: pageNumber.toString() });
    if (await pageButton.isVisible()) {
      await pageButton.click();
      await this.waitForTableLoaded();
    }
  }

  /**
   * Set items per page
   * @param count - Number of items per page (e.g., 10, 25, 50, 100)
   */
  async setItemsPerPage(count: number): Promise<void> {
    await this.itemsPerPageDropdown.click();
    const option = this.page.locator('.v-list-item, [role="option"]').filter({ hasText: count.toString() });
    await option.click();
    await this.waitForTableLoaded();
  }

  // ============================================
  // ACTIONS - Search & Filter
  // ============================================

  /**
   * Search within the table
   * @param searchText - Text to search for
   */
  async searchInTable(searchText: string): Promise<void> {
    await this.tableSearchInput.fill(searchText);
    await this.page.waitForTimeout(300); // Debounce
    await this.waitForTableLoaded();
  }

  /**
   * Clear table search
   */
  async clearTableSearch(): Promise<void> {
    await this.tableSearchInput.clear();
    await this.waitForTableLoaded();
  }

  /**
   * Clear all filters
   */
  async clearAllFilters(): Promise<void> {
    if (await this.clearFiltersButton.isVisible()) {
      await this.clearFiltersButton.click();
      await this.waitForTableLoaded();
    }
  }

  // ============================================
  // GETTERS - Row Data
  // ============================================

  /**
   * Get total number of rows displayed
   * @returns Promise resolving to row count
   */
  async getRowCount(): Promise<number> {
    return await this.dataRows.count();
  }

  /**
   * Get data from a specific row by index
   * @param index - Row index (0-based)
   * @returns Promise resolving to PatientListRow
   */
  async getRowData(index: number): Promise<PatientListRow> {
    const row = this.dataRows.nth(index);
    const cells = row.locator('td');
    const cellCount = await cells.count();

    const rowData: PatientListRow = {
      patientId: await row.getAttribute('data-patient-id') || await cells.first().getAttribute('data-id') || '',
      name: await cells.nth(0).textContent() || '',
      status: (await row.getAttribute('class'))?.includes('inactive') ? 'inactive' : 'active'
    };

    // Get additional cell data based on column count
    if (cellCount > 1) {
      rowData.dateOfBirth = await cells.nth(1).textContent() || undefined;
    }
    if (cellCount > 2) {
      rowData.mrn = await cells.nth(2).textContent() || undefined;
    }
    if (cellCount > 3) {
      rowData.accountNumber = await cells.nth(3).textContent() || undefined;
    }

    return rowData;
  }

  /**
   * Get all row data from the table
   * @returns Promise resolving to array of PatientListRow
   */
  async getAllRowData(): Promise<PatientListRow[]> {
    const rowCount = await this.getRowCount();
    const rows: PatientListRow[] = [];

    for (let i = 0; i < rowCount; i++) {
      rows.push(await this.getRowData(i));
    }

    return rows;
  }

  /**
   * Get column headers
   * @returns Promise resolving to array of column names
   */
  async getColumnHeaders(): Promise<string[]> {
    const headers: string[] = [];
    const cellCount = await this.headerCells.count();

    for (let i = 0; i < cellCount; i++) {
      const text = await this.headerCells.nth(i).textContent();
      if (text) {
        headers.push(text.trim());
      }
    }

    return headers;
  }

  /**
   * Get cell value by row index and column name
   * @param rowIndex - Row index (0-based)
   * @param columnName - Column header name
   * @returns Promise resolving to cell value
   */
  async getCellValue(rowIndex: number, columnName: string): Promise<string> {
    const headers = await this.getColumnHeaders();
    const columnIndex = headers.findIndex(h => h.toLowerCase().includes(columnName.toLowerCase()));

    if (columnIndex === -1) {
      return '';
    }

    const row = this.dataRows.nth(rowIndex);
    const cell = row.locator('td').nth(columnIndex);
    return await cell.textContent() || '';
  }

  // ============================================
  // GETTERS - Pagination Info
  // ============================================

  /**
   * Get current pagination info
   * @returns Promise resolving to PaginationInfo
   */
  async getPaginationInfo(): Promise<PaginationInfo> {
    const infoText = await this.paginationInfo.textContent() || '';

    // Parse typical format: "1-10 of 100" or "Showing 1 to 10 of 100 entries"
    const match = infoText.match(/(\d+)[-\s]+(\d+)\s+of\s+(\d+)/i) ||
      infoText.match(/showing\s+(\d+)\s+to\s+(\d+)\s+of\s+(\d+)/i);

    if (match) {
      const startItem = parseInt(match[1], 10);
      const endItem = parseInt(match[2], 10);
      const totalItems = parseInt(match[3], 10);
      const itemsPerPage = endItem - startItem + 1;
      const currentPage = Math.ceil(startItem / itemsPerPage);
      const totalPages = Math.ceil(totalItems / itemsPerPage);

      return { currentPage, totalPages, totalItems, itemsPerPage };
    }

    return { currentPage: 1, totalPages: 1, totalItems: await this.getRowCount(), itemsPerPage: await this.getRowCount() };
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if table has data
   * @returns Promise resolving to true if table has rows
   */
  async hasData(): Promise<boolean> {
    const rowCount = await this.getRowCount();
    return rowCount > 0;
  }

  /**
   * Check if table is empty
   * @returns Promise resolving to true if table is empty
   */
  async isEmpty(): Promise<boolean> {
    return await this.emptyStateMessage.isVisible() || await this.noDataMessage.isVisible();
  }

  /**
   * Check if a patient exists in the list
   * @param patientName - Name of patient to find
   * @returns Promise resolving to true if patient exists
   */
  async hasPatient(patientName: string): Promise<boolean> {
    const row = this.dataRows.filter({ hasText: patientName });
    return await row.count() > 0;
  }

  /**
   * Check if table is loading
   * @returns Promise resolving to true if loading
   */
  async isLoading(): Promise<boolean> {
    return await this.loadingOverlay.isVisible() || await this.loadingProgress.isVisible();
  }

  /**
   * Check if column is sorted
   * @param columnName - Column name to check
   * @returns Promise resolving to sort direction
   */
  async getColumnSortDirection(columnName: string): Promise<SortDirection> {
    const header = this.headerCells.filter({ hasText: columnName });
    const sortAttr = await header.getAttribute('aria-sort');

    if (sortAttr === 'ascending') return SortDirection.Ascending;
    if (sortAttr === 'descending') return SortDirection.Descending;
    return SortDirection.None;
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert table is visible and loaded
   */
  async expectTableLoaded(): Promise<void> {
    await expect(this.dataTable).toBeVisible();
    await this.waitForTableLoaded();
  }

  /**
   * Assert table has specific row count
   * @param expectedCount - Expected number of rows
   */
  async expectRowCount(expectedCount: number): Promise<void> {
    const count = await this.getRowCount();
    expect(count).toBe(expectedCount);
  }

  /**
   * Assert table contains patient
   * @param patientName - Expected patient name
   */
  async expectPatientInList(patientName: string): Promise<void> {
    const row = this.dataRows.filter({ hasText: patientName });
    await expect(row).toBeVisible();
  }

  /**
   * Assert table is empty
   */
  async expectEmpty(): Promise<void> {
    await expect(this.emptyStateMessage.or(this.noDataMessage)).toBeVisible();
  }

  /**
   * Assert column is sorted in specific direction
   * @param columnName - Column name
   * @param direction - Expected sort direction
   */
  async expectColumnSorted(columnName: string, direction: SortDirection): Promise<void> {
    const actualDirection = await this.getColumnSortDirection(columnName);
    expect(actualDirection).toBe(direction);
  }

  /**
   * Assert current page
   * @param expectedPage - Expected page number (1-based)
   */
  async expectOnPage(expectedPage: number): Promise<void> {
    const info = await this.getPaginationInfo();
    expect(info.currentPage).toBe(expectedPage);
  }
}
