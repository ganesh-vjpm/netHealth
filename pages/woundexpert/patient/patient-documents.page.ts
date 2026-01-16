/**
 * @file patient-documents.page.ts
 * @description Patient Documents Page Object for WoundExpert application.
 * Handles patient documents list including clinical documents, reports,
 * document workflow, and document viewer navigation.
 *
 * @source Vue Components:
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Pages\PatientDashboard\PatientDashboard.vue
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Components\Visit\VisitSelect.vue
 *
 * @source Existing Page Objects:
 *   - c:\git\NetHealth.xfit.Tests.Automation\pages\Redoc\DocumentBase.ts
 *   - c:\git\NetHealth.xfit.Tests.Automation\pages\Redoc\Documents\*.ts
 *
 * @module pages/woundexpert/patient
 */

import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Interface representing a document row in the list
 */
export interface DocumentRow {
  documentId?: string;
  documentName?: string;
  documentType?: string;
  visitDate?: string;
  clinician?: string;
  status?: 'Draft' | 'Completed' | 'Signed' | 'Pending';
  discipline?: string;
  lastModified?: string;
}

/**
 * Interface for document filter options
 */
export interface DocumentFilters {
  startDate?: string;
  endDate?: string;
  documentType?: string;
  clinician?: string;
  discipline?: string;
  status?: string;
  searchText?: string;
}

/**
 * Document status types
 */
export type DocumentStatus = 'Draft' | 'Completed' | 'Signed' | 'Pending' | 'All';

/**
 * Patient Documents Page Object
 *
 * Provides methods for interacting with the patient documents list,
 * including viewing, filtering, sorting, and opening documents.
 * Integrates with DocumentBase for document workflow operations.
 *
 * @extends BasePage
 *
 * @example
 * ```typescript
 * const documentsPage = new PatientDocumentsPage(page);
 * await documentsPage.navigateToPatientDocuments('patient-123');
 * await documentsPage.filterByDocumentType('Progress Note');
 * const documents = await documentsPage.getDocumentRows();
 * await documentsPage.openDocument(documents[0].documentId);
 * ```
 */
export class PatientDocumentsPage extends BasePage {
  /** URL pattern for patient documents page */
  public static readonly URL_PATTERN = /\/patientDashboard\/[^/]+\/documents|\/patient\/[^/]+\/documents|\/workflow/;

  /** Partial URL path template for navigation */
  public static readonly PATH_TEMPLATE = '/patientDashboard/{patientId}/documents';

  constructor(page: Page) {
    super(page);
  }

  // ============================================================================
  // Abstract Method Implementations
  // ============================================================================

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return PatientDocumentsPage.URL_PATTERN;
  }

  /**
   * Verifies that the page is fully loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      const headerVisible = await this.isVisible(this.pageHeader);
      const tableVisible = await this.isVisible(this.documentsTable);
      return headerVisible || tableVisible;
    } catch {
      return false;
    }
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * Page header/title element
   */
  get pageHeader(): Locator {
    return this.page.locator('h2, h3, h4').filter({ hasText: /Documents|Document Library|Patient Visit Documentation/i });
  }

  /**
   * Document workflow header
   */
  get documentWorkflowHeader(): Locator {
    return this.page.locator('h4').filter({ hasText: 'Document Workflow' });
  }

  /**
   * Back to dashboard link
   */
  get backToDashboardLink(): Locator {
    return this.page.locator('a.text-link-sm').filter({ hasText: /Back to Dashboard/i });
  }

  // ============================================================================
  // Documents Table Locators
  // ============================================================================

  /**
   * Documents data table container
   */
  get documentsTable(): Locator {
    return this.page.locator('.v-data-table, .document-list, table[id*="document"]');
  }

  /**
   * Table header row
   */
  get tableHeaderRow(): Locator {
    return this.documentsTable.locator('thead tr');
  }

  /**
   * All table body rows
   */
  get tableBodyRows(): Locator {
    return this.documentsTable.locator('tbody tr');
  }

  /**
   * No data message when table is empty
   */
  get noDataMessage(): Locator {
    return this.page.locator('.v-data-table__empty-wrapper, td').filter({ hasText: /No.*Documents|No.*Data/i });
  }

  /**
   * Document name column header
   */
  get documentNameColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: /Document.*Name|Name/i });
  }

  /**
   * Visit date column header
   */
  get visitDateColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: /Visit.*Date|Date/i });
  }

  /**
   * Status column header
   */
  get statusColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: 'Status' });
  }

  /**
   * Clinician column header
   */
  get clinicianColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: /Clinician|Author/i });
  }

  // ============================================================================
  // Document Workflow Panel Locators
  // ============================================================================

  /**
   * Document workflow panel/sidebar
   */
  get documentWorkflowPanel(): Locator {
    return this.page.locator('.document-workflow, .workflow-panel, .vwf-document-workflow');
  }

  /**
   * Collapse arrow for workflow panel
   */
  get collapseArrow(): Locator {
    return this.page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right'], .collapse-arrow");
  }

  /**
   * Get document link by name in workflow panel
   * @param documentName - The document name
   */
  getDocumentByName(documentName: string): Locator {
    return this.page.locator(`//div[@class='vwf-center-doc-name']/a[text()='${documentName}'], a`).filter({ hasText: documentName });
  }

  /**
   * Get search icon for document
   * @param documentName - The document name
   */
  getSearchIcon(documentName: string): Locator {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-search']`);
  }

  /**
   * Get checkmark (completion) icon for document
   * @param documentName - The document name
   */
  getTicMark(documentName: string): Locator {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-check']`);
  }

  /**
   * Document visit link
   */
  get documentVisitLink(): Locator {
    return this.page.locator('a[data-bind*="workflowDisplayTitle"], a.visit-link');
  }

  // ============================================================================
  // Row Element Locators
  // ============================================================================

  /**
   * Get document row by index
   * @param index - Zero-based row index
   */
  getDocumentRowByIndex(index: number): Locator {
    return this.tableBodyRows.nth(index);
  }

  /**
   * Get document row by document ID
   * @param documentId - The document ID
   */
  getDocumentRowByDocumentId(documentId: string): Locator {
    return this.page.locator(`tr[data-document-id="${documentId}"], tr:has([data-document-id="${documentId}"])`);
  }

  /**
   * Get document row by document name
   * @param documentName - The document name
   */
  getDocumentRowByName(documentName: string): Locator {
    return this.tableBodyRows.filter({ hasText: documentName });
  }

  /**
   * Get document name link in a row
   * @param row - The row locator
   */
  getDocumentNameLink(row: Locator): Locator {
    return row.locator('a').filter({ hasText: /[A-Za-z]/ }).first();
  }

  /**
   * Get document type cell in a row
   * @param row - The row locator
   */
  getDocumentTypeCell(row: Locator): Locator {
    return row.locator('td.document-type, td').nth(1);
  }

  /**
   * Get status cell in a row
   * @param row - The row locator
   */
  getStatusCell(row: Locator): Locator {
    return row.locator('td.status, td').filter({ hasText: /Draft|Completed|Signed|Pending/i });
  }

  /**
   * Get visit date cell in a row
   * @param row - The row locator
   */
  getVisitDateCell(row: Locator): Locator {
    return row.locator('td.visit-date, td').filter({ hasText: /\d{1,2}\/\d{1,2}\/\d{4}/ });
  }

  /**
   * Get clinician cell in a row
   * @param row - The row locator
   */
  getClinicianCell(row: Locator): Locator {
    return row.locator('td.clinician, td.author');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.getByRole('button', { name: 'Save', exact: true });
  }

  /**
   * Print button
   */
  get printButton(): Locator {
    return this.page.getByRole('button', { name: /Print/i });
  }

  /**
   * Export button
   */
  get exportButton(): Locator {
    return this.page.getByRole('button', { name: /Export/i });
  }

  /**
   * Add document button
   */
  get addDocumentButton(): Locator {
    return this.page.getByRole('button', { name: /Add.*Document|New.*Document/i });
  }

  /**
   * View report button/link
   * @param row - The row locator
   */
  getViewReportLink(row: Locator): Locator {
    return row.locator('a, button').filter({ hasText: /View|Report/i });
  }

  /**
   * Edit document button/link
   * @param row - The row locator
   */
  getEditDocumentLink(row: Locator): Locator {
    return row.locator('a, button').filter({ hasText: /Edit/i });
  }

  /**
   * Delete document button/link
   * @param row - The row locator
   */
  getDeleteDocumentLink(row: Locator): Locator {
    return row.locator('a, button, i.fa-trash').filter({ hasText: /Delete/i });
  }

  // ============================================================================
  // Filter Locators
  // ============================================================================

  /**
   * Filter panel container
   */
  get filterPanel(): Locator {
    return this.page.locator('.filter-panel, .document-filters, .v-expansion-panel');
  }

  /**
   * Search text input
   */
  get searchInput(): Locator {
    return this.page.locator('#search, input[type="search"], input[placeholder*="Search"]');
  }

  /**
   * Start date filter input
   */
  get startDateFilter(): Locator {
    return this.page.locator('#startDate, input[id*="startDate"], input[name*="startDate"]');
  }

  /**
   * End date filter input
   */
  get endDateFilter(): Locator {
    return this.page.locator('#endDate, input[id*="endDate"], input[name*="endDate"]');
  }

  /**
   * Document type filter dropdown
   */
  get documentTypeFilter(): Locator {
    return this.page.locator('#documentType, select[id*="documentType"], .document-type-filter');
  }

  /**
   * Clinician filter dropdown
   */
  get clinicianFilter(): Locator {
    return this.page.locator('#clinician, select[id*="clinician"], .clinician-filter');
  }

  /**
   * Discipline filter dropdown
   */
  get disciplineFilter(): Locator {
    return this.page.locator('#discipline, select[id*="discipline"], .discipline-filter');
  }

  /**
   * Status filter dropdown
   */
  get statusFilter(): Locator {
    return this.page.locator('#status, select[id*="status"], .status-filter');
  }

  /**
   * Apply filters button
   */
  get applyFiltersButton(): Locator {
    return this.page.getByRole('button', { name: /Apply|Filter|Search/i });
  }

  /**
   * Clear filters button
   */
  get clearFiltersButton(): Locator {
    return this.page.getByRole('button', { name: /Clear|Reset/i });
  }

  // ============================================================================
  // Pagination Locators
  // ============================================================================

  /**
   * Pagination container
   */
  get paginationContainer(): Locator {
    return this.page.locator('.v-data-footer, .pagination, .v-pagination');
  }

  /**
   * Items per page dropdown
   */
  get itemsPerPageSelect(): Locator {
    return this.page.locator('.v-data-footer__select select, select[id*="itemsPerPage"]');
  }

  /**
   * Previous page button
   */
  get previousPageButton(): Locator {
    return this.page.locator('.v-data-footer__icons-before button, button[aria-label="Previous page"]');
  }

  /**
   * Next page button
   */
  get nextPageButton(): Locator {
    return this.page.locator('.v-data-footer__icons-after button, button[aria-label="Next page"]');
  }

  /**
   * Total items count display
   */
  get totalItemsCount(): Locator {
    return this.page.locator('.v-data-footer__pagination, .total-items');
  }

  // ============================================================================
  // Document Viewer Locators
  // ============================================================================

  /**
   * Current version heading in document viewer
   */
  get currentVersionHeading(): Locator {
    return this.page.locator('//h3[text()="Current Version"], h3').filter({ hasText: 'Current Version' });
  }

  /**
   * Older versions heading in document viewer
   */
  get olderVersionsHeading(): Locator {
    return this.page.locator('//h3[text()="Older Versions"], h3').filter({ hasText: 'Older Versions' });
  }

  /**
   * Open older version link
   */
  get openOlderVersionLink(): Locator {
    return this.page.locator('//h3[text()="Older Versions"]/..//div/a, a').filter({ hasText: /View.*Older|Previous.*Version/i });
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to patient documents page
   * @param patientId - The patient ID
   */
  async navigateToPatientDocuments(patientId: string): Promise<void> {
    const path = PatientDocumentsPage.PATH_TEMPLATE.replace('{patientId}', patientId);
    await this.goto(path);
    await this.waitForPageLoad();
  }

  /**
   * Navigate back to patient dashboard
   */
  async navigateBackToDashboard(): Promise<void> {
    await this.clickElement(this.backToDashboardLink);
    await this.waitForNavigation();
  }

  /**
   * Navigate to document workflow page
   * @param documentName - The document name to navigate to
   */
  async navigateToDocumentWorkflow(documentName: string): Promise<void> {
    // Expand workflow panel if collapsed
    if (await this.collapseArrow.isVisible({ timeout: 3000 }).catch(() => false)) {
      await this.clickElement(this.collapseArrow);
    }

    await this.waitForElement(this.documentWorkflowHeader);
    await this.clickElement(this.getDocumentByName(documentName));
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to document viewer page
   * @param documentName - The document name
   */
  async navigateToDocumentViewer(documentName: string): Promise<void> {
    const searchIcon = this.getSearchIcon(documentName);
    await this.clickElement(searchIcon);
    await this.clickElement(this.documentVisitLink);
    await this.waitForNavigation();
  }

  /**
   * Open document by document ID
   * @param documentId - The document ID
   */
  async openDocument(documentId: string): Promise<void> {
    const row = this.getDocumentRowByDocumentId(documentId);
    const documentLink = this.getDocumentNameLink(row);
    await this.clickElement(documentLink);
    await this.waitForNavigation();
  }

  /**
   * Open document by name
   * @param documentName - The document name
   */
  async openDocumentByName(documentName: string): Promise<void> {
    const row = this.getDocumentRowByName(documentName);
    const documentLink = this.getDocumentNameLink(row);
    await this.clickElement(documentLink);
    await this.waitForNavigation();
  }

  /**
   * Open document by row index
   * @param index - Zero-based row index
   */
  async openDocumentByIndex(index: number): Promise<void> {
    const row = this.getDocumentRowByIndex(index);
    const documentLink = this.getDocumentNameLink(row);
    await this.clickElement(documentLink);
    await this.waitForNavigation();
  }

  // ============================================================================
  // Filter Methods
  // ============================================================================

  /**
   * Apply filters to the documents list
   * @param filters - Filter options to apply
   */
  async applyFilters(filters: DocumentFilters): Promise<void> {
    if (filters.searchText) {
      await this.fillInput(this.searchInput, filters.searchText);
    }

    if (filters.startDate) {
      await this.enterDateField(this.startDateFilter, filters.startDate);
    }

    if (filters.endDate) {
      await this.enterDateField(this.endDateFilter, filters.endDate);
    }

    if (filters.documentType) {
      await this.documentTypeFilter.selectOption({ label: filters.documentType });
    }

    if (filters.clinician) {
      await this.clinicianFilter.selectOption({ label: filters.clinician });
    }

    if (filters.discipline) {
      await this.disciplineFilter.selectOption({ label: filters.discipline });
    }

    if (filters.status) {
      await this.statusFilter.selectOption({ label: filters.status });
    }

    if (await this.applyFiltersButton.isVisible().catch(() => false)) {
      await this.clickElement(this.applyFiltersButton);
    }

    await this.waitForNetworkIdle();
  }

  /**
   * Filter by document type
   * @param documentType - The document type to filter by
   */
  async filterByDocumentType(documentType: string): Promise<void> {
    await this.applyFilters({ documentType });
  }

  /**
   * Filter by date range
   * @param startDate - Start date (MM/DD/YYYY format)
   * @param endDate - End date (MM/DD/YYYY format)
   */
  async filterByDateRange(startDate: string, endDate: string): Promise<void> {
    await this.applyFilters({ startDate, endDate });
  }

  /**
   * Filter by status
   * @param status - The status to filter by
   */
  async filterByStatus(status: DocumentStatus): Promise<void> {
    await this.applyFilters({ status });
  }

  /**
   * Search documents by text
   * @param searchText - Text to search for
   */
  async searchDocuments(searchText: string): Promise<void> {
    await this.fillInput(this.searchInput, searchText);
    await this.waitForNetworkIdle();
  }

  /**
   * Clear all filters
   */
  async clearFilters(): Promise<void> {
    await this.clickElement(this.clearFiltersButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Sorting Methods
  // ============================================================================

  /**
   * Sort table by column
   * @param columnHeader - The column header locator to click
   */
  async sortByColumn(columnHeader: Locator): Promise<void> {
    await this.clickElement(columnHeader);
    await this.waitForNetworkIdle();
  }

  /**
   * Sort by document name
   */
  async sortByDocumentName(): Promise<void> {
    await this.sortByColumn(this.documentNameColumnHeader);
  }

  /**
   * Sort by visit date
   */
  async sortByVisitDate(): Promise<void> {
    await this.sortByColumn(this.visitDateColumnHeader);
  }

  /**
   * Sort by status
   */
  async sortByStatus(): Promise<void> {
    await this.sortByColumn(this.statusColumnHeader);
  }

  // ============================================================================
  // Pagination Methods
  // ============================================================================

  /**
   * Set items per page
   * @param count - Number of items per page
   */
  async setItemsPerPage(count: 20 | 50 | 100): Promise<void> {
    await this.itemsPerPageSelect.selectOption({ value: count.toString() });
    await this.waitForNetworkIdle();
  }

  /**
   * Go to next page
   */
  async goToNextPage(): Promise<void> {
    await this.clickElement(this.nextPageButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Go to previous page
   */
  async goToPreviousPage(): Promise<void> {
    await this.clickElement(this.previousPageButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Data Extraction Methods
  // ============================================================================

  /**
   * Get all document rows as data objects
   * @returns Array of document row data
   */
  async getDocumentRows(): Promise<DocumentRow[]> {
    const rows = await this.tableBodyRows.all();
    const documents: DocumentRow[] = [];

    for (const row of rows) {
      const document: DocumentRow = {};

      // Extract document name
      const nameLink = this.getDocumentNameLink(row);
      if (await nameLink.isVisible().catch(() => false)) {
        document.documentName = await nameLink.textContent() || undefined;
      }

      // Extract status
      const statusCell = this.getStatusCell(row);
      if (await statusCell.isVisible().catch(() => false)) {
        const statusText = await statusCell.textContent();
        if (statusText?.includes('Draft')) document.status = 'Draft';
        else if (statusText?.includes('Completed')) document.status = 'Completed';
        else if (statusText?.includes('Signed')) document.status = 'Signed';
        else if (statusText?.includes('Pending')) document.status = 'Pending';
      }

      // Extract visit date
      const dateCell = this.getVisitDateCell(row);
      if (await dateCell.isVisible().catch(() => false)) {
        const dateText = await dateCell.textContent();
        const dateMatch = dateText?.match(/\d{1,2}\/\d{1,2}\/\d{4}/);
        if (dateMatch) {
          document.visitDate = dateMatch[0];
        }
      }

      documents.push(document);
    }

    return documents;
  }

  /**
   * Get the total number of documents displayed
   * @returns Number of document rows
   */
  async getDocumentCount(): Promise<number> {
    return await this.tableBodyRows.count();
  }

  /**
   * Get total items count from pagination
   * @returns Total number of items
   */
  async getTotalItemsCount(): Promise<number> {
    const text = await this.getTextContent(this.totalItemsCount);
    const match = text.match(/of\s+(\d+)/);
    return match ? parseInt(match[1], 10) : 0;
  }

  /**
   * Check if table has data
   * @returns True if table has document rows
   */
  async hasDocuments(): Promise<boolean> {
    const count = await this.getDocumentCount();
    return count > 0;
  }

  /**
   * Check if document exists by name
   * @param documentName - The document name to search for
   * @returns True if document exists
   */
  async documentExists(documentName: string): Promise<boolean> {
    const row = this.getDocumentRowByName(documentName);
    return await row.isVisible().catch(() => false);
  }

  // ============================================================================
  // Document Action Methods
  // ============================================================================

  /**
   * Save current document
   * @param documentName - The document name (for verification)
   */
  async saveDocument(documentName: string): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();

    // Click checkmark if visible
    const ticMark = this.getTicMark(documentName);
    if (await ticMark.isVisible().catch(() => false)) {
      await this.clickElement(ticMark);
    }
  }

  /**
   * Print document
   */
  async printDocument(): Promise<void> {
    await this.clickElement(this.printButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Export document
   */
  async exportDocument(): Promise<void> {
    await this.clickElement(this.exportButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Edit document from row
   * @param rowIndex - The row index
   */
  async editDocumentFromRow(rowIndex: number): Promise<void> {
    const row = this.getDocumentRowByIndex(rowIndex);
    const editLink = this.getEditDocumentLink(row);
    await this.clickElement(editLink);
    await this.waitForNavigation();
  }

  /**
   * View report from row
   * @param rowIndex - The row index
   */
  async viewReportFromRow(rowIndex: number): Promise<void> {
    const row = this.getDocumentRowByIndex(rowIndex);
    const viewLink = this.getViewReportLink(row);
    await this.clickElement(viewLink);
    await this.waitForNavigation();
  }

  /**
   * Delete document from row
   * @param rowIndex - The row index
   */
  async deleteDocumentFromRow(rowIndex: number): Promise<void> {
    const row = this.getDocumentRowByIndex(rowIndex);
    const deleteLink = this.getDeleteDocumentLink(row);
    await this.clickElement(deleteLink);

    // Confirm deletion if modal appears
    const confirmButton = this.page.getByRole('button', { name: /Yes|Confirm|Delete/i });
    if (await confirmButton.isVisible().catch(() => false)) {
      await confirmButton.click();
    }

    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Document Viewer Methods
  // ============================================================================

  /**
   * Verify current version is displayed in document viewer
   * @param patientFullName - The patient's full name
   * @param primaryTherapist - The primary therapist name
   */
  async verifyCurrentVersion(patientFullName: string, primaryTherapist: string): Promise<void> {
    await expect(this.currentVersionHeading).toBeVisible();
    await expect(this.olderVersionsHeading).toBeVisible();

    const patientNameLocator = this.page.locator(
      `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`
    );
    await expect(patientNameLocator).toBeVisible();

    const therapistLocator = this.page.locator(
      `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`
    );
    await expect(therapistLocator).toBeVisible();
  }

  /**
   * Open older version of document
   */
  async openOlderVersion(): Promise<void> {
    await this.clickElement(this.openOlderVersionLink);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Assertion Methods
  // ============================================================================

  /**
   * Assert documents table is visible
   */
  async expectTableVisible(): Promise<void> {
    await expect(this.documentsTable).toBeVisible();
  }

  /**
   * Assert no documents message is displayed
   */
  async expectNoDocumentsMessage(): Promise<void> {
    await expect(this.noDataMessage).toBeVisible();
  }

  /**
   * Assert document count equals expected
   * @param expectedCount - Expected number of documents
   */
  async expectDocumentCount(expectedCount: number): Promise<void> {
    const actualCount = await this.getDocumentCount();
    expect(actualCount).toBe(expectedCount);
  }

  /**
   * Assert document exists in the list
   * @param documentName - Document name to search for
   */
  async expectDocumentExists(documentName: string): Promise<void> {
    const row = this.getDocumentRowByName(documentName);
    await expect(row).toBeVisible();
  }

  /**
   * Assert document has specific status
   * @param documentName - Document name
   * @param expectedStatus - Expected status
   */
  async expectDocumentStatus(documentName: string, expectedStatus: DocumentStatus): Promise<void> {
    const row = this.getDocumentRowByName(documentName);
    const statusCell = this.getStatusCell(row);
    await expect(statusCell).toContainText(expectedStatus);
  }

  /**
   * Assert document workflow header is visible
   */
  async expectDocumentWorkflowVisible(): Promise<void> {
    await expect(this.documentWorkflowHeader).toBeVisible();
  }
}
