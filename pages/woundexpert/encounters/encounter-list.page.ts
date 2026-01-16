/**
 * @file encounter-list.page.ts
 * @description Page Object for Encounter List view in WoundExpert
 * @module pages/woundexpert/encounters
 *
 * This page handles the display and management of patient encounters/visits.
 * It provides functionality for viewing, filtering, and navigating to encounter details.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/CalendarMenuViewModel.ts
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/SchedulerAdmin/VisitInfoAdmin/
 *
 * @example
 * ```typescript
 * const encounterList = new EncounterListPage(page);
 * await encounterList.navigate();
 * await encounterList.filterByDate('01/15/2025');
 * const count = await encounterList.getEncounterCount();
 * ```
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Represents the status of an encounter
 */
export type EncounterStatus = 'Scheduled' | 'In Progress' | 'Completed' | 'Cancelled' | 'No Show';

/**
 * Filter options for encounter list
 */
export interface EncounterFilterOptions {
  dateFrom?: string;
  dateTo?: string;
  status?: EncounterStatus;
  provider?: string;
  facility?: string;
  patientName?: string;
}

/**
 * Page Object for the Encounter List page in WoundExpert
 *
 * This page displays a list of patient encounters/visits and provides
 * functionality for filtering, sorting, and navigating to encounter details.
 */
export class EncounterListPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Main page title heading */
  readonly pageTitle: Locator;

  /** Refresh button to reload encounter list */
  readonly refreshButton: Locator;

  /** Print button for printing encounter list */
  readonly printButton: Locator;

  // --- Filter Section ---
  /** Filter panel container */
  readonly filterPanel: Locator;

  /** Date range start input */
  readonly dateFromInput: Locator;

  /** Date range end input */
  readonly dateToInput: Locator;

  /** Status filter dropdown */
  readonly statusFilter: Locator;

  /** Provider filter dropdown */
  readonly providerFilter: Locator;

  /** Facility filter dropdown */
  readonly facilityFilter: Locator;

  /** Patient name search input */
  readonly patientSearchInput: Locator;

  /** Apply filters button */
  readonly applyFiltersButton: Locator;

  /** Clear filters button */
  readonly clearFiltersButton: Locator;

  // --- Encounter Grid/Table ---
  /** Main data table containing encounters */
  readonly encounterTable: Locator;

  /** Table header row */
  readonly tableHeader: Locator;

  /** All encounter rows in the table */
  readonly encounterRows: Locator;

  /** Loading indicator for table */
  readonly tableLoadingIndicator: Locator;

  /** Empty state message when no encounters */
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

  // --- Action Buttons ---
  /** Create new encounter button */
  readonly createEncounterButton: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.getByRole('heading', { name: /encounters|visits/i });
    this.refreshButton = page.getByRole('button', { name: /refresh/i });
    this.printButton = page.getByRole('button', { name: /print/i });

    // Filter Section
    this.filterPanel = page.locator('[data-testid="filter-panel"], .filter-panel, .v-expansion-panel');
    this.dateFromInput = page.getByLabel(/from date|start date/i);
    this.dateToInput = page.getByLabel(/to date|end date/i);
    this.statusFilter = page.locator('[data-testid="status-filter"], .status-filter').first();
    this.providerFilter = page.locator('[data-testid="provider-filter"], .provider-filter').first();
    this.facilityFilter = page.locator('[data-testid="facility-filter"], .facility-filter').first();
    this.patientSearchInput = page.getByPlaceholder(/search patient|patient name/i);
    this.applyFiltersButton = page.getByRole('button', { name: /apply|search|filter/i });
    this.clearFiltersButton = page.getByRole('button', { name: /clear|reset/i });

    // Encounter Grid/Table
    this.encounterTable = page.locator('.v-data-table, [data-testid="encounter-table"], table.encounter-list');
    this.tableHeader = this.encounterTable.locator('thead tr').first();
    this.encounterRows = this.encounterTable.locator('tbody tr');
    this.tableLoadingIndicator = page.locator('.v-data-table__progress, .loading-overlay');
    this.emptyStateMessage = page.locator('.v-data-table__empty-wrapper, [data-testid="empty-state"]');

    // Pagination
    this.pagination = page.locator('.v-data-footer, .pagination-container');
    this.previousPageButton = page.getByRole('button', { name: /previous/i });
    this.nextPageButton = page.getByRole('button', { name: /next/i });
    this.itemsPerPageSelector = page.locator('.v-data-footer__select .v-select, [data-testid="items-per-page"]');
    this.currentPageIndicator = page.locator('.v-data-footer__pagination');

    // Action Buttons
    this.createEncounterButton = page.getByRole('button', { name: /new encounter|add encounter|create/i });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for encounter list page
   */
  get urlPattern(): RegExp {
    return /\/encounters|\/visits|\/calendar.*visits/i;
  }

  /**
   * Navigate to the encounter list page
   */
  async navigate(): Promise<void> {
    await this.page.goto('/encounters');
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.encounterTable.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // FILTER ACTIONS
  // ============================================

  /**
   * Apply filters to the encounter list
   * @param options - Filter options to apply
   */
  async applyFilters(options: EncounterFilterOptions): Promise<void> {
    if (options.dateFrom) {
      await this.enterDateField(this.dateFromInput, options.dateFrom);
    }

    if (options.dateTo) {
      await this.enterDateField(this.dateToInput, options.dateTo);
    }

    if (options.status) {
      await this.selectStatus(options.status);
    }

    if (options.provider) {
      await this.selectProvider(options.provider);
    }

    if (options.facility) {
      await this.selectFacility(options.facility);
    }

    if (options.patientName) {
      await this.patientSearchInput.fill(options.patientName);
    }

    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Filter encounters by date range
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
   * Filter encounters by status
   * @param status - Encounter status to filter by
   */
  async filterByStatus(status: EncounterStatus): Promise<void> {
    await this.selectStatus(status);
    await this.applyFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Select a status from the status dropdown
   * @param status - Status value to select
   */
  private async selectStatus(status: EncounterStatus): Promise<void> {
    await this.statusFilter.click();
    await this.findAndSelectDropdownValue(status);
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
   * Select a facility from the facility dropdown
   * @param facilityName - Facility name to select
   */
  private async selectFacility(facilityName: string): Promise<void> {
    await this.facilityFilter.click();
    await this.findAndSelectDropdownValue(facilityName);
  }

  /**
   * Clear all applied filters
   */
  async clearFilters(): Promise<void> {
    await this.clearFiltersButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Search for encounters by patient name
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
   * Wait for the encounter table to finish loading
   */
  async waitForTableToLoad(): Promise<void> {
    await this.tableLoadingIndicator.waitFor({ state: 'hidden', timeout: 30000 }).catch(() => {});
    await this.waitForNetworkIdle();
  }

  /**
   * Get the number of encounters currently displayed
   * @returns Number of encounter rows in the table
   */
  async getEncounterCount(): Promise<number> {
    await this.waitForTableToLoad();
    return await this.encounterRows.count();
  }

  /**
   * Get encounter row by index
   * @param index - Zero-based index of the encounter row
   * @returns Locator for the encounter row
   */
  getEncounterRow(index: number): Locator {
    return this.encounterRows.nth(index);
  }

  /**
   * Get encounter row by patient name
   * @param patientName - Patient name to find
   * @returns Locator for the matching encounter row
   */
  getEncounterByPatientName(patientName: string): Locator {
    return this.encounterRows.filter({ hasText: patientName }).first();
  }

  /**
   * Click on an encounter row to view details
   * @param index - Zero-based index of the encounter row
   */
  async openEncounter(index: number): Promise<void> {
    const row = this.getEncounterRow(index);
    await row.click();
    await this.waitForNavigation();
  }

  /**
   * Open encounter by patient name
   * @param patientName - Patient name to find and open
   */
  async openEncounterByPatient(patientName: string): Promise<void> {
    const row = this.getEncounterByPatientName(patientName);
    await row.click();
    await this.waitForNavigation();
  }

  /**
   * Get all patient names from the visible encounter rows
   * @returns Array of patient names
   */
  async getVisiblePatientNames(): Promise<string[]> {
    const names: string[] = [];
    const count = await this.encounterRows.count();

    for (let i = 0; i < count; i++) {
      const row = this.encounterRows.nth(i);
      const patientCell = row.locator('td').first();
      const name = await patientCell.textContent();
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

  // ============================================
  // PAGINATION ACTIONS
  // ============================================

  /**
   * Navigate to the next page of encounters
   */
  async goToNextPage(): Promise<void> {
    await this.nextPageButton.click();
    await this.waitForTableToLoad();
  }

  /**
   * Navigate to the previous page of encounters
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

  // ============================================
  // CREATION ACTIONS
  // ============================================

  /**
   * Click the create new encounter button
   */
  async clickCreateEncounter(): Promise<void> {
    await this.createEncounterButton.click();
    await this.waitForNavigation();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.encounterTable).toBeVisible();
  }

  /**
   * Assert that the encounter table has the expected number of rows
   * @param count - Expected number of encounter rows
   */
  async expectEncounterCount(count: number): Promise<void> {
    await expect(this.encounterRows).toHaveCount(count);
  }

  /**
   * Assert that an encounter with the given patient name exists
   * @param patientName - Patient name to find
   */
  async expectEncounterExists(patientName: string): Promise<void> {
    const row = this.getEncounterByPatientName(patientName);
    await expect(row).toBeVisible();
  }

  /**
   * Assert that the empty state message is displayed
   */
  async expectEmptyState(): Promise<void> {
    await expect(this.emptyStateMessage).toBeVisible();
  }

  /**
   * Assert that filters have been applied (results filtered)
   */
  async expectFiltersApplied(): Promise<void> {
    await expect(this.clearFiltersButton).toBeEnabled();
  }
}
