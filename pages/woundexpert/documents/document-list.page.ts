/**
 * @file document-list.page.ts
 * @description Page Object for Document List view in WoundExpert
 * @module pages/woundexpert/documents
 *
 * This page handles the display and management of patient documents.
 * It provides functionality for viewing, filtering, and navigating to document details.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/DocumentEditor/DocumentEditorViewModel.ts
 * - xfit/WebApplication/DocumentEditors/ (various document editors)
 *
 * Reference patterns from:
 * - pages/Redoc/DocumentBase.ts
 * - pages/Redoc/Documents/
 *
 * @example
 * ```typescript
 * const documentList = new DocumentListPage(page);
 * await documentList.navigate();
 * await documentList.filterByDocumentType('Chief Complaint');
 * const count = await documentList.getDocumentCount();
 * ```
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Document status values
 */
export type DocumentStatusType = 'Draft' | 'In Progress' | 'Completed' | 'Signed' | 'Amended';

/**
 * Document type categories
 */
export type DocumentCategory = 'Clinical' | 'Assessment' | 'Evaluation' | 'Treatment' | 'Administrative' | 'Custom';

/**
 * Filter options for document list
 */
export interface DocumentFilterOptions {
  dateFrom?: string;
  dateTo?: string;
  status?: DocumentStatusType;
  documentType?: string;
  provider?: string;
  patientName?: string;
  category?: DocumentCategory;
}

/**
 * Document summary information
 */
export interface DocumentSummary {
  documentId: string;
  documentType: string;
  patientName: string;
  createdDate: string;
  status: DocumentStatusType;
  provider: string;
}

/**
 * Page Object for the Document List page in WoundExpert
 *
 * This page displays a list of patient documents and provides
 * functionality for filtering, sorting, and navigating to document details.
 */
export class DocumentListPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Main page title heading */
  readonly pageTitle: Locator;

  /** Refresh button to reload document list */
  readonly refreshButton: Locator;

  /** Print button for printing document list */
  readonly printButton: Locator;

  /** Export button for exporting documents */
  readonly exportButton: Locator;

  // --- Filter Section ---
  /** Filter panel container */
  readonly filterPanel: Locator;

  /** Date range start input */
  readonly dateFromInput: Locator;

  /** Date range end input */
  readonly dateToInput: Locator;

  /** Document status filter dropdown */
  readonly statusFilter: Locator;

  /** Document type filter dropdown */
  readonly documentTypeFilter: Locator;

  /** Category filter dropdown */
  readonly categoryFilter: Locator;

  /** Provider filter dropdown */
  readonly providerFilter: Locator;

  /** Patient name search input */
  readonly patientSearchInput: Locator;

  /** Apply filters button */
  readonly applyFiltersButton: Locator;

  /** Clear filters button */
  readonly clearFiltersButton: Locator;

  // --- Document Grid/Table ---
  /** Main data table containing documents */
  readonly documentTable: Locator;

  /** Table header row */
  readonly tableHeader: Locator;

  /** All document rows in the table */
  readonly documentRows: Locator;

  /** Loading indicator for table */
  readonly tableLoadingIndicator: Locator;

  /** Empty state message when no documents */
  readonly emptyStateMessage: Locator;

  // --- Pagination ---
  /** Pagination container */
  readonly pagination: Locator;

  /** Previous page button */
  readonly previousPageButton: Locator;

  /** Next page button */
  readonly nextPageButton: Locator;

  /** Items per page selector */
  readonly itemsPerPageSelector: Locator;

  /** Current page indicator */
  readonly currentPageIndicator: Locator;

  /** Total items indicator */
  readonly totalItemsIndicator: Locator;

  // --- Action Buttons ---
  /** Create new document button */
  readonly createDocumentButton: Locator;

  /** Bulk action menu button */
  readonly bulkActionsButton: Locator;

  // --- Document Workflow Panel (if visible) ---
  /** Document workflow header */
  readonly documentWorkflowHeader: Locator;

  /** Collapse arrow for workflow panel */
  readonly collapseArrow: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.getByRole('heading', { name: /documents|document list/i });
    this.refreshButton = page.getByRole('button', { name: /refresh/i });
    this.printButton = page.getByRole('button', { name: /print/i });
    this.exportButton = page.getByRole('button', { name: /export/i });

    // Filter Section
    this.filterPanel = page.locator('[data-testid="filter-panel"], .filter-panel, .v-expansion-panel');
    this.dateFromInput = page.getByLabel(/from date|start date/i);
    this.dateToInput = page.getByLabel(/to date|end date/i);
    this.statusFilter = page.locator('[data-testid="status-filter"], .status-filter').first();
    this.documentTypeFilter = page.locator('[data-testid="document-type-filter"], .document-type-filter').first();
    this.categoryFilter = page.locator('[data-testid="category-filter"], .category-filter').first();
    this.providerFilter = page.locator('[data-testid="provider-filter"], .provider-filter').first();
    this.patientSearchInput = page.getByPlaceholder(/search patient|patient name/i);
    this.applyFiltersButton = page.getByRole('button', { name: /apply|search|filter/i });
    this.clearFiltersButton = page.getByRole('button', { name: /clear|reset/i });

    // Document Grid/Table
    this.documentTable = page.locator('.v-data-table, [data-testid="document-table"], table.document-list');
    this.tableHeader = this.documentTable.locator('thead tr').first();
    this.documentRows = this.documentTable.locator('tbody tr');
    this.tableLoadingIndicator = page.locator('.v-data-table__progress, .loading-overlay');
    this.emptyStateMessage = page.locator('.v-data-table__empty-wrapper, [data-testid="empty-state"]');

    // Pagination
    this.pagination = page.locator('.v-data-footer, .pagination-container');
    this.previousPageButton = page.getByRole('button', { name: /previous/i });
    this.nextPageButton = page.getByRole('button', { name: /next/i });
    this.itemsPerPageSelector = page.locator('.v-data-footer__select .v-select, [data-testid="items-per-page"]');
    this.currentPageIndicator = page.locator('.v-data-footer__pagination');
    this.totalItemsIndicator = page.locator('[data-testid="total-items"], .total-items');

    // Action Buttons
    this.createDocumentButton = page.getByRole('button', { name: /new document|add document|create/i });
    this.bulkActionsButton = page.getByRole('button', { name: /bulk actions|actions/i });

    // Document Workflow Panel
    this.documentWorkflowHeader = page.locator('h4').filter({ hasText: 'Document Workflow' });
    this.collapseArrow = page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for document list page
   */
  get urlPattern(): RegExp {
    return /\/documents|\/document-list/i;
  }

  /**
   * Navigate to the document list page
   */
  async navigate(): Promise<void> {
    await this.page.goto('/documents');
    await this.waitForPageLoad();
  }

  /**
   * Navigate to document list for a specific patient
   * @param patientId - Patient ID to filter documents for
   */
  async navigateForPatient(patientId: string): Promise<void> {
    await this.page.goto(`/documents?patientId=${patientId}`);
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.documentTable.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // FILTER ACTIONS
  // ============================================

  /**
   * Apply filters to the document list
   * @param options - Filter options to apply
   */
  async applyFilters(options: DocumentFilterOptions): Promise<void> {
    if (options.dateFrom) {
      await this.enterDateField(this.dateFromInput, options.dateFrom);
    }

    if (options.dateTo) {
      await this.enterDateField(this.dateToInput, options.dateTo);
    }

    if (options.status) {
      await this.selectStatus(options.status);
    }

    if (options.documentType) {
      await this.selectDocumentType(options.documentType);
    }

    if (options.category) {
      await this.selectCategory(options.category);
    }

    if (options.provider) {
      await this.selectProvider(options.provider);
    }

    if (options.patientName) {
      await this.patientSearchInput.fill(options.patientName);
    }

    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Filter documents by date range
   * @param fromDate - Start date in MM/DD/YYYY format
   * @param toDate - End date in MM/DD/YYYY format (optional)
   */
  async filterByDateRange(fromDate: string, toDate?: string): Promise<void> {
    await this.enterDateField(this.dateFromInput, fromDate);
    if (toDate) {
      await this.enterDateField(this.dateToInput, toDate);
    }
    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Filter documents by status
   * @param status - Document status to filter by
   */
  async filterByStatus(status: DocumentStatusType): Promise<void> {
    await this.selectStatus(status);
    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Filter documents by document type
   * @param documentType - Document type to filter by
   */
  async filterByDocumentType(documentType: string): Promise<void> {
    await this.selectDocumentType(documentType);
    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Select a status from the status dropdown
   * @param status - Status value to select
   */
  private async selectStatus(status: DocumentStatusType): Promise<void> {
    await this.statusFilter.click();
    await this.findAndSelectDropdownValue(status);
  }

  /**
   * Select a document type from the dropdown
   * @param documentType - Document type to select
   */
  private async selectDocumentType(documentType: string): Promise<void> {
    await this.documentTypeFilter.click();
    await this.findAndSelectDropdownValue(documentType);
  }

  /**
   * Select a category from the dropdown
   * @param category - Category to select
   */
  private async selectCategory(category: DocumentCategory): Promise<void> {
    await this.categoryFilter.click();
    await this.findAndSelectDropdownValue(category);
  }

  /**
   * Select a provider from the provider dropdown
   * @param providerName - Provider name to select
   */
  private async selectProvider(providerName: string): Promise<void> {
    await this.providerFilter.click();
    await this.findAndSelectDropdownValue(providerName);
  }

  /**
   * Clear all applied filters
   */
  async clearFilters(): Promise<void> {
    await this.clearFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Search for documents by patient name
   * @param patientName - Patient name to search for
   */
  async searchByPatient(patientName: string): Promise<void> {
    await this.patientSearchInput.fill(patientName);
    await this.page.keyboard.press('Enter');
    await this.waitForTableToLoad();
  }

  // ============================================
  // TABLE ACTIONS
  // ============================================

  /**
   * Wait for the document table to finish loading
   */
  async waitForTableToLoad(): Promise<void> {
    await this.tableLoadingIndicator.waitFor({ state: 'hidden', timeout: 30000 }).catch(() => {});
    await this.waitForNetworkIdle();
  }

  /**
   * Get the number of documents currently displayed
   * @returns Number of document rows in the table
   */
  async getDocumentCount(): Promise<number> {
    await this.waitForTableToLoad();
    return await this.documentRows.count();
  }

  /**
   * Get document row by index
   * @param index - Zero-based index of the document row
   * @returns Locator for the document row
   */
  getDocumentRow(index: number): Locator {
    return this.documentRows.nth(index);
  }

  /**
   * Get document row by document name/type
   * @param documentName - Document name/type to find
   * @returns Locator for the matching document row
   */
  getDocumentByName(documentName: string): Locator {
    return this.documentRows.filter({ hasText: documentName }).first();
  }

  /**
   * Get document row by patient name
   * @param patientName - Patient name to find
   * @returns Locator for the matching document row
   */
  getDocumentsByPatientName(patientName: string): Locator {
    return this.documentRows.filter({ hasText: patientName });
  }

  /**
   * Click on a document row to view details
   * @param index - Zero-based index of the document row
   */
  async openDocument(index: number): Promise<void> {
    const row = this.getDocumentRow(index);
    await row.click();
    await this.waitForNavigation();
  }

  /**
   * Open document by document name/type
   * @param documentName - Document name/type to find and open
   */
  async openDocumentByName(documentName: string): Promise<void> {
    const row = this.getDocumentByName(documentName);
    await row.click();
    await this.waitForNavigation();
  }

  /**
   * Get all document names from the visible rows
   * @returns Array of document names/types
   */
  async getVisibleDocumentNames(): Promise<string[]> {
    const names: string[] = [];
    const count = await this.documentRows.count();

    for (let i = 0; i < count; i++) {
      const row = this.documentRows.nth(i);
      const documentTypeCell = row.locator('td').nth(1); // Assuming document type is second column
      const name = await documentTypeCell.textContent();
      if (name) {
        names.push(name.trim());
      }
    }

    return names;
  }

  /**
   * Sort table by column header
   * @param columnName - Name of the column to sort by
   */
  async sortByColumn(columnName: string): Promise<void> {
    const headerCell = this.tableHeader.locator('th', { hasText: columnName });
    await headerCell.click();
    await this.waitForTableToLoad();
  }

  /**
   * Get document action menu for a specific row
   * @param index - Row index
   * @returns Locator for the action menu button
   */
  getDocumentActionMenu(index: number): Locator {
    return this.documentRows.nth(index).locator('.v-btn, [data-testid="action-menu"]').first();
  }

  /**
   * Open action menu for a document
   * @param index - Row index
   */
  async openDocumentActionMenu(index: number): Promise<void> {
    const actionMenu = this.getDocumentActionMenu(index);
    await actionMenu.click();
  }

  // ============================================
  // PAGINATION ACTIONS
  // ============================================

  /**
   * Navigate to the next page of documents
   */
  async goToNextPage(): Promise<void> {
    await this.nextPageButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Navigate to the previous page of documents
   */
  async goToPreviousPage(): Promise<void> {
    await this.previousPageButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Set the number of items per page
   * @param itemsPerPage - Number of items to display per page
   */
  async setItemsPerPage(itemsPerPage: number): Promise<void> {
    await this.itemsPerPageSelector.click();
    await this.findAndSelectDropdownValue(itemsPerPage.toString());
    await this.waitForTableToLoad();
  }

  /**
   * Get the total number of documents (from pagination)
   * @returns Total document count
   */
  async getTotalDocumentCount(): Promise<number> {
    const text = await this.totalItemsIndicator.textContent();
    const match = text?.match(/\d+/);
    return match ? parseInt(match[0], 10) : 0;
  }

  // ============================================
  // CREATION ACTIONS
  // ============================================

  /**
   * Click the create new document button
   */
  async clickCreateDocument(): Promise<void> {
    await this.createDocumentButton.click();
    await this.waitForNavigation();
  }

  // ============================================
  // DOCUMENT WORKFLOW ACTIONS
  // ============================================

  /**
   * Expand the document workflow panel if collapsed
   */
  async expandDocumentWorkflow(): Promise<void> {
    if (await this.collapseArrow.isVisible({ timeout: 3000 }).catch(() => false)) {
      await this.collapseArrow.click();
    }
  }

  /**
   * Navigate to a specific document in the workflow
   * @param documentName - Name of the document in the workflow
   */
  async navigateToWorkflowDocument(documentName: string): Promise<void> {
    await this.expandDocumentWorkflow();
    const documentLink = this.page.locator(`//div[@class='vwf-center-doc-name']/a[text()='${documentName}']`);
    await documentLink.click();
    await this.waitForNavigation();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.documentTable).toBeVisible();
  }

  /**
   * Assert that the document table has the expected number of rows
   * @param count - Expected number of document rows
   */
  async expectDocumentCount(count: number): Promise<void> {
    await expect(this.documentRows).toHaveCount(count);
  }

  /**
   * Assert that a document with the given name exists
   * @param documentName - Document name to find
   */
  async expectDocumentExists(documentName: string): Promise<void> {
    const row = this.getDocumentByName(documentName);
    await expect(row).toBeVisible();
  }

  /**
   * Assert that the empty state message is displayed
   */
  async expectEmptyState(): Promise<void> {
    await expect(this.emptyStateMessage).toBeVisible();
  }

  /**
   * Assert that filters have been applied
   */
  async expectFiltersApplied(): Promise<void> {
    await expect(this.clearFiltersButton).toBeEnabled();
  }

  /**
   * Assert that a document has a specific status
   * @param documentName - Document name to check
   * @param status - Expected status
   */
  async expectDocumentStatus(documentName: string, status: DocumentStatusType): Promise<void> {
    const row = this.getDocumentByName(documentName);
    await expect(row).toContainText(status);
  }
}
