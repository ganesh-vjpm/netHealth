import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Report Viewer Page Object
 *
 * Represents the Report Viewer page in WoundExpert used for displaying
 * and interacting with billing and clinical reports. Supports:
 * - Report filter panels with date ranges, provider, facility, payer filters
 * - Report content display in iframe
 * - Print and Export functionality
 * - SSRS and legacy report formats
 * - PowerBI report integration
 *
 * @extends BasePage
 */
export class ReportViewerPage extends BasePage {
  /** Partial URL path for navigation */
  public static readonly PATH = '/reports/viewer';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   * @returns RegExp matching the report viewer URL
   */
  get urlPattern(): RegExp {
    return /\/report|\/reports\/viewer/;
  }

  // ============================================================================
  // Page Header and Title Locators
  // ============================================================================

  /**
   * Report title/header section
   */
  get reportTitleSection(): Locator {
    return this.page.locator('.row.pg-header');
  }

  /**
   * Report title text (H1)
   */
  get reportTitle(): Locator {
    return this.page.locator('.row.pg-header h1');
  }

  // ============================================================================
  // Action Buttons Locators
  // ============================================================================

  /**
   * Print button
   */
  get printButton(): Locator {
    return this.page.locator("input[value='Print']");
  }

  /**
   * Export button
   */
  get exportButton(): Locator {
    return this.page.locator("input[value='Export']");
  }

  /**
   * Apply Filter button
   */
  get applyFilterButton(): Locator {
    return this.page.locator("input[value='Apply Filter']");
  }

  /**
   * Reset button (SSRS reports)
   */
  get resetButton(): Locator {
    return this.page.locator("input[value='Reset']");
  }

  /**
   * Close button (for modal reports)
   */
  get closeButton(): Locator {
    return this.page.locator("input[value='Close']");
  }

  // ============================================================================
  // Common Filter Locators
  // ============================================================================

  /**
   * Period Beginning date picker
   */
  get periodBeginningDate(): Locator {
    return this.page.locator('#dateStart');
  }

  /**
   * Period Ending date picker
   */
  get periodEndingDate(): Locator {
    return this.page.locator('#dateEnd');
  }

  /**
   * Posted Before date picker
   */
  get postedBeforeDate(): Locator {
    return this.page.locator('#postedDate');
  }

  /**
   * As Of Date picker
   */
  get asOfDate(): Locator {
    return this.page.locator('#dateEnd');
  }

  /**
   * Today Only checkbox
   */
  get todayOnlyCheckbox(): Locator {
    return this.page.locator("input[data-bind*='todayOnly']");
  }

  /**
   * Date Type - Accounting Period radio
   */
  get accountingPeriodRadio(): Locator {
    return this.page.locator("input[value='1'][name*='runBy']");
  }

  /**
   * Date Type - Date of Service radio
   */
  get dateOfServiceRadio(): Locator {
    return this.page.locator("input[value='0'][name*='runBy']");
  }

  /**
   * Run By Date of Service radio
   */
  get runByDateOfServiceRadio(): Locator {
    return this.page.locator('#runByDateOfService');
  }

  /**
   * Run By Release Date radio
   */
  get runByReleaseDateRadio(): Locator {
    return this.page.locator('#runByDateReleased');
  }

  // ============================================================================
  // Provider/Facility Filter Locators
  // ============================================================================

  /**
   * Provider dropdown
   */
  get providerDropdown(): Locator {
    return this.page.locator("select[data-bind*='providerId'], select[data-bind*='provId']");
  }

  /**
   * Facility dropdown
   */
  get facilityDropdown(): Locator {
    return this.page.locator("select[data-bind*='facilityId'], select[data-bind*='facilityGroupId']");
  }

  /**
   * Referring Provider dropdown
   */
  get referringProviderDropdown(): Locator {
    return this.page.locator("select[data-bind*='refProvId'], select[data-bind*='referringProvider']");
  }

  /**
   * User dropdown
   */
  get userDropdown(): Locator {
    return this.page.locator("select[data-bind*='userId']");
  }

  // ============================================================================
  // Payer Filter Locators
  // ============================================================================

  /**
   * Payer Type dropdown
   */
  get payerTypeDropdown(): Locator {
    return this.page.locator('#report-select-payer-type, select[data-bind*="PayerType"]');
  }

  /**
   * Payer/Insurance Plan dropdown
   */
  get payerDropdown(): Locator {
    return this.page.locator("select[data-bind*='selectedPayer'], select[data-bind*='payerId']");
  }

  // ============================================================================
  // Additional Filter Locators
  // ============================================================================

  /**
   * CPT/Procedure Code textbox
   */
  get cptTextbox(): Locator {
    return this.page.locator("input[data-bind*='cpt']");
  }

  /**
   * Patient dropdown
   */
  get patientDropdown(): Locator {
    return this.page.locator("select[data-bind*='patientId']");
  }

  /**
   * Batch ID textbox
   */
  get batchIdTextbox(): Locator {
    return this.page.locator("input[data-bind*='batchId']");
  }

  /**
   * Deposit ID textbox
   */
  get depositIdTextbox(): Locator {
    return this.page.locator("input[data-bind*='depositID']");
  }

  /**
   * Days Outstanding From textbox
   */
  get daysOutstandingFromTextbox(): Locator {
    return this.page.locator("input[data-bind*='daysOutstandingFrom']");
  }

  /**
   * Days Outstanding To textbox
   */
  get daysOutstandingToTextbox(): Locator {
    return this.page.locator("input[data-bind*='daysOutstandingTo']");
  }

  /**
   * Balance Type dropdown
   */
  get balanceTypeDropdown(): Locator {
    return this.page.locator("select[data-bind*='balTypeId']");
  }

  /**
   * Amount textbox
   */
  get amountTextbox(): Locator {
    return this.page.locator("input[data-bind*='amount']");
  }

  /**
   * Deposit Date Beginning picker
   */
  get depositDateBeginning(): Locator {
    return this.page.locator('#DepositDateStart');
  }

  /**
   * Deposit Date Ending picker
   */
  get depositDateEnding(): Locator {
    return this.page.locator('#DepositDateEnd');
  }

  /**
   * Exclude Empty Deposit IDs checkbox
   */
  get excludeEmptyDepositIdsCheckbox(): Locator {
    return this.page.locator("input[data-bind*='excludeEmptyDepositID']");
  }

  /**
   * Include Last Year End and Current AR Columns checkbox
   */
  get includeLastYearCheckbox(): Locator {
    return this.page.locator("input[data-bind*='includeLastYear']");
  }

  /**
   * Paid Claims Only checkbox
   */
  get paidClaimsOnlyCheckbox(): Locator {
    return this.page.locator("input[data-bind*='paidClaimsOnly']");
  }

  /**
   * Exclude User Name Column checkbox
   */
  get excludeUserNameCheckbox(): Locator {
    return this.page.locator("input[data-bind*='excludeUser']");
  }

  // ============================================================================
  // SSRS Report Specific Locators
  // ============================================================================

  /**
   * SSRS Report container
   */
  get ssrsReportContainer(): Locator {
    return this.page.locator('.ssrs-report-container, #ssrsReport');
  }

  /**
   * SSRS Facility filter (multi-select component)
   */
  get ssrsFacilityFilter(): Locator {
    return this.page.locator("span[data-bind*='facilityFilter']");
  }

  /**
   * SSRS Provider filter (multi-select component)
   */
  get ssrsProviderFilter(): Locator {
    return this.page.locator("span[data-bind*='providerFilter']");
  }

  /**
   * Run By dropdown (SSRS)
   */
  get ssrsRunByDropdown(): Locator {
    return this.page.locator("select[data-bind*='dateType']");
  }

  // ============================================================================
  // Report Content Locators
  // ============================================================================

  /**
   * Report iframe container
   */
  get reportIframe(): Locator {
    return this.page.locator('iframe.iframeEditor');
  }

  /**
   * Report content container
   */
  get reportContent(): Locator {
    return this.page.locator('.report-content, #reportContent');
  }

  /**
   * Report table(s) within content
   */
  get reportTables(): Locator {
    return this.page.frameLocator('iframe.iframeEditor').locator('table');
  }

  /**
   * No data message in report
   */
  get noDataMessage(): Locator {
    return this.page.locator('td, div').filter({ hasText: /No data|No records found/i });
  }

  /**
   * Loading indicator
   */
  get loadingIndicator(): Locator {
    return this.page.locator('.loading, .overlay-loader, .showLoader');
  }

  // ============================================================================
  // PowerBI Report Locators
  // ============================================================================

  /**
   * PowerBI report container
   */
  get powerBIContainer(): Locator {
    return this.page.locator('.powerbi-container, #powerBIReport');
  }

  /**
   * PowerBI report iframe
   */
  get powerBIIframe(): Locator {
    return this.page.locator('iframe[src*="powerbi"]');
  }

  // ============================================================================
  // Report Pagination Locators
  // ============================================================================

  /**
   * First page button
   */
  get firstPageButton(): Locator {
    return this.page.locator('a, button').filter({ hasText: /First|<</ });
  }

  /**
   * Previous page button
   */
  get previousPageButton(): Locator {
    return this.page.locator('a, button').filter({ hasText: /Previous|Prev|</ });
  }

  /**
   * Next page button
   */
  get nextPageButton(): Locator {
    return this.page.locator('a, button').filter({ hasText: /Next|>/ });
  }

  /**
   * Last page button
   */
  get lastPageButton(): Locator {
    return this.page.locator('a, button').filter({ hasText: /Last|>>/ });
  }

  /**
   * Page number input
   */
  get pageNumberInput(): Locator {
    return this.page.locator('input[type="text"][name*="page"], input.page-input');
  }

  /**
   * Total pages display
   */
  get totalPagesDisplay(): Locator {
    return this.page.locator('.total-pages, span:has-text("of")');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to report viewer with specific report
   * @param reportId - The report ID or path
   */
  async navigateToReport(reportId: string): Promise<void> {
    await this.goto(`${ReportViewerPage.PATH}?reportId=${reportId}`);
    await this.waitForReportLoad();
  }

  /**
   * Navigate to report viewer with query parameters
   * @param params - Query string parameters
   */
  async navigateToReportWithParams(params: string): Promise<void> {
    await this.goto(`${ReportViewerPage.PATH}?${params}`);
    await this.waitForReportLoad();
  }

  /**
   * Wait for report to load
   */
  async waitForReportLoad(): Promise<void> {
    // Wait for loading indicator to disappear
    try {
      await this.loadingIndicator.waitFor({ state: 'hidden', timeout: 30000 });
    } catch {
      // Loading indicator may not be present for all reports
    }
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the report viewer page is loaded
   * @returns True if page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const applyFilterVisible = await this.isVisible(this.applyFilterButton);
      const titleVisible = await this.isVisible(this.reportTitleSection);
      return applyFilterVisible && titleVisible;
    } catch {
      return false;
    }
  }

  /**
   * Check if report content has loaded (has data)
   * @returns True if report has content
   */
  async hasReportContent(): Promise<boolean> {
    const noDataVisible = await this.isVisible(this.noDataMessage);
    return !noDataVisible;
  }

  /**
   * Check if report is still loading
   * @returns True if loading
   */
  async isLoading(): Promise<boolean> {
    return await this.isVisible(this.loadingIndicator);
  }

  /**
   * Get the report title text
   * @returns Report title
   */
  async getReportTitle(): Promise<string> {
    return await this.getTextContent(this.reportTitle);
  }

  // ============================================================================
  // Filter Methods
  // ============================================================================

  /**
   * Set period date range filter
   * @param startDate - Start date in MM/DD/YYYY format
   * @param endDate - End date in MM/DD/YYYY format
   */
  async setPeriodDateRange(startDate: string, endDate: string): Promise<void> {
    await this.enterDateField(this.periodBeginningDate, startDate);
    await this.enterDateField(this.periodEndingDate, endDate);
  }

  /**
   * Select provider filter
   * @param provider - Provider name or value
   */
  async selectProvider(provider: string): Promise<void> {
    await this.providerDropdown.selectOption({ label: provider });
  }

  /**
   * Select facility filter
   * @param facility - Facility name or value
   */
  async selectFacility(facility: string): Promise<void> {
    await this.facilityDropdown.selectOption({ label: facility });
  }

  /**
   * Select payer type filter
   * @param payerType - Payer type name or value
   */
  async selectPayerType(payerType: string): Promise<void> {
    await this.payerTypeDropdown.selectOption({ label: payerType });
  }

  /**
   * Select payer/insurance filter
   * @param payer - Payer name or value
   */
  async selectPayer(payer: string): Promise<void> {
    await this.payerDropdown.selectOption({ label: payer });
  }

  /**
   * Enter CPT code filter
   * @param cptCode - CPT code
   */
  async enterCptCode(cptCode: string): Promise<void> {
    await this.fillInput(this.cptTextbox, cptCode);
  }

  /**
   * Toggle Today Only filter
   */
  async toggleTodayOnly(): Promise<void> {
    await this.clickElement(this.todayOnlyCheckbox);
  }

  /**
   * Select date of service run type
   */
  async selectRunByDateOfService(): Promise<void> {
    await this.clickElement(this.runByDateOfServiceRadio);
  }

  /**
   * Select release date run type
   */
  async selectRunByReleaseDate(): Promise<void> {
    await this.clickElement(this.runByReleaseDateRadio);
  }

  /**
   * Set days outstanding filter range
   * @param from - From days
   * @param to - To days
   */
  async setDaysOutstandingRange(from: string, to: string): Promise<void> {
    await this.fillInput(this.daysOutstandingFromTextbox, from);
    await this.fillInput(this.daysOutstandingToTextbox, to);
  }

  /**
   * Set deposit date range filter
   * @param startDate - Start date
   * @param endDate - End date
   */
  async setDepositDateRange(startDate: string, endDate: string): Promise<void> {
    await this.enterDateField(this.depositDateBeginning, startDate);
    await this.enterDateField(this.depositDateEnding, endDate);
  }

  /**
   * Toggle paid claims only filter
   */
  async togglePaidClaimsOnly(): Promise<void> {
    await this.clickElement(this.paidClaimsOnlyCheckbox);
  }

  /**
   * Toggle exclude user name column
   */
  async toggleExcludeUserName(): Promise<void> {
    await this.clickElement(this.excludeUserNameCheckbox);
  }

  // ============================================================================
  // Action Methods
  // ============================================================================

  /**
   * Apply filters and run the report
   */
  async applyFilters(): Promise<void> {
    await this.clickElement(this.applyFilterButton);
    await this.waitForReportLoad();
  }

  /**
   * Reset/Clear all filters
   */
  async resetFilters(): Promise<void> {
    await this.clickElement(this.resetButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Print the report
   */
  async printReport(): Promise<void> {
    await this.clickElement(this.printButton);
    // Print opens a new window, so we don't wait for navigation
  }

  /**
   * Export the report to Excel
   */
  async exportReport(): Promise<void> {
    await this.clickElement(this.exportButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Close the report (if in modal)
   */
  async closeReport(): Promise<void> {
    await this.clickElement(this.closeButton);
  }

  // ============================================================================
  // Pagination Methods
  // ============================================================================

  /**
   * Go to first page
   */
  async goToFirstPage(): Promise<void> {
    await this.clickElement(this.firstPageButton);
    await this.waitForReportLoad();
  }

  /**
   * Go to previous page
   */
  async goToPreviousPage(): Promise<void> {
    await this.clickElement(this.previousPageButton);
    await this.waitForReportLoad();
  }

  /**
   * Go to next page
   */
  async goToNextPage(): Promise<void> {
    await this.clickElement(this.nextPageButton);
    await this.waitForReportLoad();
  }

  /**
   * Go to last page
   */
  async goToLastPage(): Promise<void> {
    await this.clickElement(this.lastPageButton);
    await this.waitForReportLoad();
  }

  /**
   * Go to specific page number
   * @param pageNumber - Page number to navigate to
   */
  async goToPage(pageNumber: number): Promise<void> {
    await this.fillInput(this.pageNumberInput, pageNumber.toString());
    await this.page.keyboard.press('Enter');
    await this.waitForReportLoad();
  }

  // ============================================================================
  // Report Interaction Methods
  // ============================================================================

  /**
   * Get all table data from report iframe
   * @returns Promise resolving to table HTML content
   */
  async getReportTableContent(): Promise<string> {
    const frame = this.page.frameLocator('iframe.iframeEditor');
    const tables = frame.locator('table');
    const count = await tables.count();

    let content = '';
    for (let i = 0; i < count; i++) {
      content += await tables.nth(i).innerHTML();
    }
    return content;
  }

  /**
   * Check if report has tables with data
   * @returns True if tables exist with content
   */
  async hasTableData(): Promise<boolean> {
    try {
      const frame = this.page.frameLocator('iframe.iframeEditor');
      const tables = frame.locator('table');
      const count = await tables.count();
      return count > 0;
    } catch {
      return false;
    }
  }

  /**
   * Wait for SSRS report to fully load
   */
  async waitForSSRSReportLoad(): Promise<void> {
    await this.waitForElement(this.ssrsReportContainer);
    await this.waitForNetworkIdle();
  }

  /**
   * Wait for PowerBI report to load
   */
  async waitForPowerBIReportLoad(): Promise<void> {
    await this.waitForElement(this.powerBIContainer);
    await this.waitForNetworkIdle();
  }

  /**
   * Run a billing report with common filters
   * @param filters - Object containing filter values
   */
  async runBillingReport(filters: {
    startDate?: string;
    endDate?: string;
    provider?: string;
    facility?: string;
    payerType?: string;
    payer?: string;
    todayOnly?: boolean;
  }): Promise<void> {
    if (filters.startDate && filters.endDate) {
      await this.setPeriodDateRange(filters.startDate, filters.endDate);
    }

    if (filters.provider) {
      await this.selectProvider(filters.provider);
    }

    if (filters.facility) {
      await this.selectFacility(filters.facility);
    }

    if (filters.payerType) {
      await this.selectPayerType(filters.payerType);
    }

    if (filters.payer) {
      await this.selectPayer(filters.payer);
    }

    if (filters.todayOnly) {
      await this.toggleTodayOnly();
    }

    await this.applyFilters();
  }
}
