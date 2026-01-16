/**
 * @file patient-encounters.page.ts
 * @description Patient Encounters Page Object for WoundExpert application.
 * Handles patient encounters/visits list including filtering, sorting,
 * visit details, and visit-related actions.
 *
 * @source Vue Components:
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Components\Patient\PatientVisitList.vue
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Components\Visit\VisitSelect.vue
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Components\Visit\VisitWorklist.vue
 *
 * @module pages/woundexpert/patient
 */

import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Interface representing a patient encounter/visit row
 */
export interface EncounterRow {
  visitId?: string;
  visitDate?: string;
  visitType?: string;
  clinician?: string;
  status?: string;
  discipline?: string;
  treatmentCycle?: string;
  documentCount?: number;
}

/**
 * Interface for encounter filter options
 */
export interface EncounterFilters {
  startDate?: string;
  endDate?: string;
  visitType?: string;
  clinician?: string;
  discipline?: string;
  status?: 'All' | 'Completed' | 'In Progress' | 'Scheduled';
}

/**
 * Interface for pagination options
 */
export interface PaginationOptions {
  page?: number;
  itemsPerPage?: 20 | 50 | 100;
  sortBy?: string;
  sortDesc?: boolean;
}

/**
 * Patient Encounters Page Object
 *
 * Provides methods for interacting with the patient encounters/visits list,
 * including viewing, filtering, sorting, and navigating to visit details.
 *
 * @extends BasePage
 *
 * @example
 * ```typescript
 * const encountersPage = new PatientEncountersPage(page);
 * await encountersPage.navigateToPatientEncounters('patient-123');
 * await encountersPage.filterByDateRange('01/01/2024', '12/31/2024');
 * const encounters = await encountersPage.getEncounterRows();
 * await encountersPage.openEncounter(encounters[0].visitId);
 * ```
 */
export class PatientEncountersPage extends BasePage {
  /** URL pattern for patient encounters page */
  public static readonly URL_PATTERN = /\/patientDashboard\/[^/]+\/encounters|\/patient\/[^/]+\/visits|\/workflow\/query/;

  /** Partial URL path template for navigation */
  public static readonly PATH_TEMPLATE = '/patientDashboard/{patientId}/encounters';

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
    return PatientEncountersPage.URL_PATTERN;
  }

  /**
   * Verifies that the page is fully loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      const tableVisible = await this.isVisible(this.encountersTable);
      return tableVisible;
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
    return this.page.locator('h2, h3').filter({ hasText: /Encounters|Visits|Patient Visit/i });
  }

  /**
   * Back to dashboard link
   */
  get backToDashboardLink(): Locator {
    return this.page.locator('a.text-link-sm').filter({ hasText: /Back to Dashboard/i });
  }

  // ============================================================================
  // Encounters Table Locators
  // ============================================================================

  /**
   * Encounters data table container
   */
  get encountersTable(): Locator {
    return this.page.locator('.v-data-table, .worklist-table, table[id*="visit"], table[id*="encounter"]');
  }

  /**
   * Table header row
   */
  get tableHeaderRow(): Locator {
    return this.encountersTable.locator('thead tr');
  }

  /**
   * All table body rows
   */
  get tableBodyRows(): Locator {
    return this.encountersTable.locator('tbody tr');
  }

  /**
   * No data message when table is empty
   */
  get noDataMessage(): Locator {
    return this.page.locator('.v-data-table__empty-wrapper, td').filter({ hasText: /No.*Found|No.*Data/i });
  }

  /**
   * Patient name column header
   */
  get patientColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th.worklist-name, th').filter({ hasText: 'Patient' });
  }

  /**
   * Visit date column header
   */
  get visitDateColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: /Visit.*Date|Date/i });
  }

  /**
   * Clinician column header
   */
  get clinicianColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: /Clinician|Therapist|Physician/i });
  }

  /**
   * Status column header
   */
  get statusColumnHeader(): Locator {
    return this.tableHeaderRow.locator('th').filter({ hasText: 'Status' });
  }

  // ============================================================================
  // Row Element Locators
  // ============================================================================

  /**
   * Get encounter row by index
   * @param index - Zero-based row index
   */
  getEncounterRowByIndex(index: number): Locator {
    return this.tableBodyRows.nth(index);
  }

  /**
   * Get encounter row by visit ID
   * @param visitId - The visit ID
   */
  getEncounterRowByVisitId(visitId: string): Locator {
    return this.page.locator(`tr[data-visit-id="${visitId}"], tr:has([data-visit-id="${visitId}"])`);
  }

  /**
   * Get encounter row by patient name
   * @param patientName - The patient name to search for
   */
  getEncounterRowByPatientName(patientName: string): Locator {
    return this.tableBodyRows.filter({ hasText: patientName });
  }

  /**
   * Get visit date cell in a row
   * @param row - The row locator
   */
  getVisitDateCell(row: Locator): Locator {
    return row.locator('td.worklist-visits, td').nth(0);
  }

  /**
   * Get clinician cell in a row
   * @param row - The row locator
   */
  getClinicianCell(row: Locator): Locator {
    return row.locator('td.worklist-assigned-clinician, td').filter({ hasText: /[A-Za-z]+,\s*[A-Za-z]+/ });
  }

  /**
   * Get status cell in a row
   * @param row - The row locator
   */
  getStatusCell(row: Locator): Locator {
    return row.locator('td.worklist-status, td').filter({ hasText: /Completed|In Progress|Scheduled/i });
  }

  /**
   * Get patient dashboard link in row
   * @param row - The row locator
   */
  getPatientDashboardLink(row: Locator): Locator {
    return row.locator('a.worklist-dashboard-link, a i.fa-user');
  }

  /**
   * Get notes icon/link in row
   * @param row - The row locator
   */
  getNotesLink(row: Locator): Locator {
    return row.locator('a.worklist-notes-details, a i.fa-comment, a i.fa-comment-o');
  }

  /**
   * Get stalled wound warning icon
   * @param row - The row locator
   */
  getStalledWoundIcon(row: Locator): Locator {
    return row.locator('span.fa-exclamation-triangle, i.fa-exclamation-triangle');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Start visit link in a row
   * @param row - The row locator
   */
  getStartVisitLink(row: Locator): Locator {
    return row.locator('a.text-link').filter({ hasText: /Start|Create/i });
  }

  /**
   * Hold link in a row (for inpatient)
   * @param row - The row locator
   */
  getHoldLink(row: Locator): Locator {
    return row.locator('a.text-link').filter({ hasText: /Hold|Remove Hold/i });
  }

  /**
   * Assign clinician dropdown in a row
   * @param row - The row locator
   */
  getAssignClinicianSelect(row: Locator): Locator {
    return row.locator('.clinician-select, select[id*="clinician"]');
  }

  /**
   * View clinical report link
   * @param row - The row locator
   */
  getViewReportLink(row: Locator): Locator {
    return row.locator('a').filter({ hasText: /Report|View/i });
  }

  // ============================================================================
  // Filter Locators
  // ============================================================================

  /**
   * Filter panel container
   */
  get filterPanel(): Locator {
    return this.page.locator('.filter-panel, .worklist-filters, .v-expansion-panel');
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
   * Visit type filter dropdown
   */
  get visitTypeFilter(): Locator {
    return this.page.locator('#visitType, select[id*="visitType"], .visit-type-filter');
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
   * Page number indicator
   */
  get pageNumberIndicator(): Locator {
    return this.page.locator('.v-data-footer__pagination, .pagination-info');
  }

  /**
   * Total items count display
   */
  get totalItemsCount(): Locator {
    return this.page.locator('.v-data-footer__pagination, .total-items');
  }

  // ============================================================================
  // Selection Locators (for ReDoc batch operations)
  // ============================================================================

  /**
   * Select all checkbox in header
   */
  get selectAllCheckbox(): Locator {
    return this.tableHeaderRow.locator('.v-data-table__checkbox, input[type="checkbox"]');
  }

  /**
   * Get row selection checkbox
   * @param row - The row locator
   */
  getRowCheckbox(row: Locator): Locator {
    return row.locator('.v-simple-checkbox, input[type="checkbox"]');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to patient encounters page
   * @param patientId - The patient ID
   */
  async navigateToPatientEncounters(patientId: string): Promise<void> {
    const path = PatientEncountersPage.PATH_TEMPLATE.replace('{patientId}', patientId);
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
   * Open encounter details by clicking on the row
   * @param visitId - The visit ID to open
   */
  async openEncounter(visitId: string): Promise<void> {
    const row = this.getEncounterRowByVisitId(visitId);
    await this.clickElement(row.locator('a').first());
    await this.waitForNavigation();
  }

  /**
   * Open encounter by row index
   * @param index - Zero-based row index
   */
  async openEncounterByIndex(index: number): Promise<void> {
    const row = this.getEncounterRowByIndex(index);
    await this.clickElement(row.locator('a').first());
    await this.waitForNavigation();
  }

  // ============================================================================
  // Filter Methods
  // ============================================================================

  /**
   * Apply filters to the encounters list
   * @param filters - Filter options to apply
   */
  async applyFilters(filters: EncounterFilters): Promise<void> {
    if (filters.startDate) {
      await this.enterDateField(this.startDateFilter, filters.startDate);
    }

    if (filters.endDate) {
      await this.enterDateField(this.endDateFilter, filters.endDate);
    }

    if (filters.visitType) {
      await this.visitTypeFilter.selectOption({ label: filters.visitType });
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

    await this.clickElement(this.applyFiltersButton);
    await this.waitForNetworkIdle();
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
   * Sort by visit date
   */
  async sortByVisitDate(): Promise<void> {
    await this.sortByColumn(this.visitDateColumnHeader);
  }

  /**
   * Sort by patient name
   */
  async sortByPatientName(): Promise<void> {
    await this.sortByColumn(this.patientColumnHeader);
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
   * Get all encounter rows as data objects
   * @returns Array of encounter row data
   */
  async getEncounterRows(): Promise<EncounterRow[]> {
    const rows = await this.tableBodyRows.all();
    const encounters: EncounterRow[] = [];

    for (const row of rows) {
      const cells = await row.locator('td').all();
      if (cells.length > 0) {
        const encounter: EncounterRow = {};

        // Extract visit ID from row attribute or link
        const visitLink = row.locator('a[href*="visit"]').first();
        if (await visitLink.isVisible().catch(() => false)) {
          const href = await visitLink.getAttribute('href');
          const visitIdMatch = href?.match(/visitId=([^&]+)/);
          if (visitIdMatch) {
            encounter.visitId = visitIdMatch[1];
          }
        }

        // Extract other data from cells
        const rowText = await row.textContent();
        encounter.visitDate = rowText?.match(/\d{1,2}\/\d{1,2}\/\d{4}/)?.[0];

        encounters.push(encounter);
      }
    }

    return encounters;
  }

  /**
   * Get the total number of encounters displayed
   * @returns Number of encounter rows
   */
  async getEncounterCount(): Promise<number> {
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
   * @returns True if table has encounter rows
   */
  async hasEncounters(): Promise<boolean> {
    const count = await this.getEncounterCount();
    return count > 0;
  }

  // ============================================================================
  // Row Action Methods
  // ============================================================================

  /**
   * Start a new visit for a patient from the list
   * @param rowIndex - The row index
   */
  async startVisitFromRow(rowIndex: number): Promise<void> {
    const row = this.getEncounterRowByIndex(rowIndex);
    const startLink = this.getStartVisitLink(row);
    await this.clickElement(startLink);
    await this.waitForNetworkIdle();
  }

  /**
   * Open notes modal for a row
   * @param rowIndex - The row index
   */
  async openNotesForRow(rowIndex: number): Promise<void> {
    const row = this.getEncounterRowByIndex(rowIndex);
    const notesLink = this.getNotesLink(row);
    await this.clickElement(notesLink);
    await this.waitForElement(this.page.locator('.v-dialog, .modal').filter({ hasText: /Notes/i }));
  }

  /**
   * Go to patient dashboard from row
   * @param rowIndex - The row index
   */
  async goToPatientDashboardFromRow(rowIndex: number): Promise<void> {
    const row = this.getEncounterRowByIndex(rowIndex);
    const dashboardLink = this.getPatientDashboardLink(row);
    await this.clickElement(dashboardLink);
    await this.waitForNavigation();
  }

  /**
   * Select/deselect a row (for batch operations)
   * @param rowIndex - The row index
   * @param select - Whether to select (true) or deselect (false)
   */
  async selectRow(rowIndex: number, select: boolean = true): Promise<void> {
    const row = this.getEncounterRowByIndex(rowIndex);
    const checkbox = this.getRowCheckbox(row);
    const isChecked = await checkbox.isChecked();

    if (isChecked !== select) {
      await checkbox.click();
    }
  }

  /**
   * Select all rows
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

  // ============================================================================
  // Assertion Methods
  // ============================================================================

  /**
   * Assert encounters table is visible
   */
  async expectTableVisible(): Promise<void> {
    await expect(this.encountersTable).toBeVisible();
  }

  /**
   * Assert no encounters message is displayed
   */
  async expectNoEncountersMessage(): Promise<void> {
    await expect(this.noDataMessage).toBeVisible();
  }

  /**
   * Assert encounter count equals expected
   * @param expectedCount - Expected number of encounters
   */
  async expectEncounterCount(expectedCount: number): Promise<void> {
    const actualCount = await this.getEncounterCount();
    expect(actualCount).toBe(expectedCount);
  }

  /**
   * Assert encounter exists for patient
   * @param patientName - Patient name to search for
   */
  async expectEncounterForPatient(patientName: string): Promise<void> {
    const row = this.getEncounterRowByPatientName(patientName);
    await expect(row).toBeVisible();
  }
}
