import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Billing Dashboard Page Object
 *
 * Represents the main Billing Dashboard in WoundExpert containing claims overview,
 * status summaries, AR summary, quick actions for claim management, and navigation
 * to various billing functions such as payments, statements, and claim details.
 *
 * This page displays:
 * - Claims Overview with status summaries (Pre-Released, Awaiting EDI Submission, etc.)
 * - Claims in Status list showing individual claims
 * - AR Summary by Accounting Period
 * - Filter panel for advanced claim management
 *
 * @extends BasePage
 */
export class BillingDashboardPage extends BasePage {
  /** Partial URL path for navigation */
  public static readonly PATH = '/billing';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   * @returns RegExp matching the billing dashboard URL
   */
  get urlPattern(): RegExp {
    return /\/billing/;
  }

  // ============================================================================
  // Header and Navigation Locators
  // ============================================================================

  /**
   * Billing Dashboard page header/title
   */
  get dashboardHeader(): Locator {
    return this.page.locator('h1').filter({ hasText: 'Claims Dashboard' });
  }

  /**
   * Claims Overview section header
   */
  get claimsOverviewHeader(): Locator {
    return this.page.locator('h4.tableLabel').filter({ hasText: 'Claims Overview' });
  }

  /**
   * "As of" timestamp showing when data was last refreshed
   */
  get asOfTimestamp(): Locator {
    return this.page.locator('h6.billingTableCaption');
  }

  /**
   * Refresh button to reload claims summary data
   */
  get refreshButton(): Locator {
    return this.page.locator('#TodaysSummaryRow_Refresh');
  }

  // ============================================================================
  // Action Buttons
  // ============================================================================

  /**
   * Create New Claim button
   */
  get createNewClaimButton(): Locator {
    return this.page.locator('#btnCreateNewClaim');
  }

  /**
   * Create Statement Batches button
   */
  get createStatementBatchesButton(): Locator {
    return this.page.locator('#btnPatientStatement');
  }

  /**
   * Create Paper Claims button
   */
  get createPaperClaimsButton(): Locator {
    return this.page.locator('#btnPrintClaims');
  }

  /**
   * Bulk Release Claims button
   */
  get bulkReleaseClaimsButton(): Locator {
    return this.page.locator('#claimsOverview-btnBulkReleaseOpen');
  }

  /**
   * Advanced Search link for patient account lookup
   */
  get advancedSearchLink(): Locator {
    return this.page.locator('button').filter({ hasText: 'Advanced Search' });
  }

  // ============================================================================
  // Claims Overview Table Locators
  // ============================================================================

  /**
   * Claims Categories/Summary table showing status counts
   */
  get claimCategoriesTable(): Locator {
    return this.page.locator('#todays-summary');
  }

  /**
   * Claims in Status list table showing individual claims
   */
  get claimListTable(): Locator {
    return this.page.locator('#claims-in-status');
  }

  /**
   * No Claim Statuses Found message
   */
  get noClaimStatusesMessage(): Locator {
    return this.page.locator('#todays-summary td').filter({ hasText: 'No Claim Statuses Found' });
  }

  /**
   * No Claims Found message in claims list
   */
  get noClaimsFoundMessage(): Locator {
    return this.page.locator('#claims-in-status td').filter({ hasText: 'No Claims Found' });
  }

  /**
   * Get a specific claim status row by status name
   * @param statusName - The name of the status (e.g., 'Pre-Released', 'Awaiting EDI Submission')
   */
  getClaimStatusRow(statusName: string): Locator {
    return this.page.locator(`#todays-summary tbody tr`).filter({ hasText: statusName });
  }

  /**
   * Get the claim count cell for a specific status
   * @param statusName - The name of the status
   */
  getClaimCountForStatus(statusName: string): Locator {
    return this.page.locator(`//table[@id='todays-summary']//tr[td[text()='${statusName}']]/td[2]`);
  }

  /**
   * Get the total balance cell for a specific status
   * @param statusName - The name of the status
   */
  getTotalBalanceForStatus(statusName: string): Locator {
    return this.page.locator(`//table[@id='todays-summary']//tr[td[text()='${statusName}']]/td[3]`);
  }

  /**
   * Get the View Claims link for a specific status
   * @param statusName - The name of the status
   */
  getViewClaimsLink(statusName: string): Locator {
    return this.page.locator(`//table[@id='todays-summary']//tr[td[text()='${statusName}']]/td[last()]/a`);
  }

  /**
   * View Claims link for Pre-Released status
   */
  get preReleasedViewClaimsLink(): Locator {
    return this.getViewClaimsLink('Pre-Released');
  }

  /**
   * View Claims link for Awaiting EDI Submission status
   */
  get awaitingEDISubmissionViewClaimsLink(): Locator {
    return this.getViewClaimsLink('Awaiting EDI Submission');
  }

  /**
   * View Claims link for Awaiting Printing status
   */
  get awaitingPrintingViewClaimsLink(): Locator {
    return this.getViewClaimsLink('Awaiting Printing');
  }

  /**
   * View Claims link for On Hold status
   */
  get onHoldViewClaimsLink(): Locator {
    return this.getViewClaimsLink('On Hold');
  }

  /**
   * On Hold claim count
   */
  get onHoldClaimCount(): Locator {
    return this.page.locator(`//table[@id='todays-summary']/tbody/tr[td[text()='On Hold']]/td[count(//thead/tr/th[text()='Number Of Claims']/preceding-sibling::th)+1]`);
  }

  // ============================================================================
  // Claims In Status List Locators
  // ============================================================================

  /**
   * Current status name header in claims list section
   */
  get currentStatusNameHeader(): Locator {
    return this.page.locator('#claimInStatusDiv h4');
  }

  /**
   * Get a claim row by index in the claims list
   * @param index - Zero-based index of the claim row
   */
  getClaimRowByIndex(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_${index}`);
  }

  /**
   * Get patient name cell for a claim row
   * @param index - Zero-based index of the claim row
   */
  getClaimPatientName(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_PatientName_${index}`);
  }

  /**
   * Get date of service cell for a claim row
   * @param index - Zero-based index of the claim row
   */
  getClaimDateOfService(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_DateOfService_${index}`);
  }

  /**
   * Get claim ID cell for a claim row
   * @param index - Zero-based index of the claim row
   */
  getClaimIdCell(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_ClaimId_${index}`);
  }

  /**
   * Get status cell for a claim row
   * @param index - Zero-based index of the claim row
   */
  getClaimStatus(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_Status_${index}`);
  }

  /**
   * Get "Go to Claim" link for a claim row
   * @param index - Zero-based index of the claim row
   */
  getGoToClaimLink(index: number): Locator {
    return this.page.locator(`#ClaimInsStatus_View_${index}`);
  }

  /**
   * First claim's Go to Claim link (topmost claim in list)
   */
  get firstClaimGoToLink(): Locator {
    return this.getGoToClaimLink(0);
  }

  /**
   * All claim rows in the claims list
   */
  get allClaimRows(): Locator {
    return this.page.locator("//tr[starts-with(@id,'ClaimInsStatus_')]");
  }

  // ============================================================================
  // Navigation Menu Locators
  // ============================================================================

  /**
   * Claims menu link
   */
  get claimsMenuLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Claims' }).first();
  }

  /**
   * Add New Claim menu link
   */
  get addNewClaimMenuLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Add New Claim' });
  }

  /**
   * Payments menu link
   */
  get paymentsMenuLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Payments' });
  }

  /**
   * Statement Batches menu link
   */
  get statementBatchesMenuLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Statement Batches' });
  }

  // ============================================================================
  // Bulk Release Claims Modal Locators
  // ============================================================================

  /**
   * Bulk Release Claims modal container
   */
  get bulkReleaseModal(): Locator {
    return this.page.locator("div[id*='modal-']").filter({ hasText: 'Bulk Release' });
  }

  /**
   * Bulk Release From Date field
   */
  get bulkReleaseFromDate(): Locator {
    return this.page.locator('#bulkRelease-dateRange-from');
  }

  /**
   * Bulk Release To Date field
   */
  get bulkReleaseToDate(): Locator {
    return this.page.locator('#bulkRelease-dateRange-to');
  }

  /**
   * Get Claims button in Bulk Release modal
   */
  get bulkReleaseGetClaimsButton(): Locator {
    return this.page.locator('#bulk-release-claims-filter-update-button');
  }

  /**
   * Release Selected button in Bulk Release modal
   */
  get releaseSelectedButton(): Locator {
    return this.page.locator('#bulk-release-claims-release-button:not([disabled])');
  }

  /**
   * View status of last batch link
   */
  get viewBatchStatusLink(): Locator {
    return this.page.locator("a:visible").filter({ hasText: 'View status of last batch' });
  }

  /**
   * Claim Released Successfully toast message
   */
  get claimReleasedSuccessToast(): Locator {
    return this.page.locator(".v-snack__content span").filter({ hasText: 'Claim Released Successfully!' });
  }

  // ============================================================================
  // Patient Lookup Modal Locators
  // ============================================================================

  /**
   * Patient Lookup modal container
   */
  get patientLookupModal(): Locator {
    return this.page.locator('#patientLookupModal');
  }

  /**
   * Patient Lookup First Name field
   */
  get patientLookupFirstName(): Locator {
    return this.page.locator('#modal-patient-lookup-text-fName');
  }

  /**
   * Patient Lookup Last Name field
   */
  get patientLookupLastName(): Locator {
    return this.page.locator('#modal-patient-lookup-text-lName');
  }

  // ============================================================================
  // Statement Batches Locators
  // ============================================================================

  /**
   * Name Range Start field for statement batches
   */
  get statementNameRangeStart(): Locator {
    return this.page.locator('#patient-statement-batch-nameRange-start');
  }

  /**
   * Last Statement Date Range search field
   */
  get statementDateRangeSearch(): Locator {
    return this.page.locator("//label[text()='Last Statement Date Range']/../input");
  }

  /**
   * Select All checkbox for statements
   */
  get statementSelectAllCheckbox(): Locator {
    return this.page.locator("//thead/tr/th[span[text()='Account']]/preceding-sibling::th/div/div/i");
  }

  /**
   * Submit Statements button
   */
  get submitStatementsButton(): Locator {
    return this.page.locator("input[value='Submit Statements']");
  }

  /**
   * Unapplied Payments popup Yes button
   */
  get unappliedPaymentsYesButton(): Locator {
    return this.page.locator("//h2[text()='Unapplied Payments']/..//button[text()='Yes']");
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the billing dashboard page
   */
  async navigateToBillingDashboard(): Promise<void> {
    await this.goto(BillingDashboardPage.PATH);
    await this.waitForBillingDashboardLoad();
  }

  /**
   * Wait for billing dashboard to fully load
   */
  async waitForBillingDashboardLoad(): Promise<void> {
    await this.waitForElement(this.createNewClaimButton);
    await this.waitForElement(this.claimCategoriesTable);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the billing dashboard page is fully loaded
   * @returns True if all main elements are visible
   */
  async isLoaded(): Promise<boolean> {
    try {
      const createClaimVisible = await this.isVisible(this.createNewClaimButton);
      const dashboardHeaderVisible = await this.isVisible(this.dashboardHeader);
      const categoriesTableVisible = await this.isVisible(this.claimCategoriesTable);
      const claimListVisible = await this.isVisible(this.claimListTable);
      return createClaimVisible && dashboardHeaderVisible && categoriesTableVisible && claimListVisible;
    } catch {
      return false;
    }
  }

  /**
   * Check if claims exist in the overview
   * @returns True if claims are displayed
   */
  async hasClaimsInOverview(): Promise<boolean> {
    const noClaimsVisible = await this.isVisible(this.noClaimStatusesMessage);
    return !noClaimsVisible;
  }

  /**
   * Check if claims exist in the status list
   * @returns True if claims are displayed in the list
   */
  async hasClaimsInList(): Promise<boolean> {
    const noClaimsVisible = await this.isVisible(this.noClaimsFoundMessage);
    return !noClaimsVisible;
  }

  // ============================================================================
  // Claims Overview Methods
  // ============================================================================

  /**
   * Refresh the claims summary data
   */
  async refreshClaimsSummary(): Promise<void> {
    await this.clickElement(this.refreshButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Get the claim count for a specific status
   * @param statusName - The name of the status
   * @returns The number of claims in that status
   */
  async getClaimCountByStatus(statusName: string): Promise<number> {
    const countText = await this.getTextContent(this.getClaimCountForStatus(statusName));
    return parseInt(countText.trim(), 10) || 0;
  }

  /**
   * Get the total balance for a specific status
   * @param statusName - The name of the status
   * @returns The total balance text
   */
  async getTotalBalanceByStatus(statusName: string): Promise<string> {
    return await this.getTextContent(this.getTotalBalanceForStatus(statusName));
  }

  /**
   * View claims for a specific status
   * @param statusName - The name of the status
   */
  async viewClaimsByStatus(statusName: string): Promise<void> {
    await this.clickElement(this.getViewClaimsLink(statusName));
    await this.waitForNetworkIdle();
  }

  /**
   * Get the number of claim rows in the claims list
   * @returns The count of visible claim rows
   */
  async getClaimRowCount(): Promise<number> {
    return await this.allClaimRows.count();
  }

  // ============================================================================
  // Claim Actions Methods
  // ============================================================================

  /**
   * Click Create New Claim button
   */
  async clickCreateNewClaim(): Promise<void> {
    await this.clickElement(this.createNewClaimButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Click Create Statement Batches button
   */
  async clickCreateStatementBatches(): Promise<void> {
    await this.clickElement(this.createStatementBatchesButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Click Create Paper Claims button
   */
  async clickCreatePaperClaims(): Promise<void> {
    await this.clickElement(this.createPaperClaimsButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to a specific claim from the list
   * @param index - Zero-based index of the claim
   */
  async goToClaimByIndex(index: number): Promise<void> {
    await this.clickElement(this.getGoToClaimLink(index));
    await this.waitForNavigation();
  }

  /**
   * Navigate to the first claim in the list
   */
  async goToFirstClaim(): Promise<void> {
    await this.goToClaimByIndex(0);
  }

  // ============================================================================
  // Bulk Release Methods
  // ============================================================================

  /**
   * Open the Bulk Release Claims modal
   */
  async openBulkReleaseModal(): Promise<void> {
    await this.clickElement(this.bulkReleaseClaimsButton);
    await this.waitForElement(this.bulkReleaseModal);
  }

  /**
   * Set the date range for bulk release and get claims
   * @param fromDate - Start date in MM/DD/YYYY format
   * @param toDate - End date in MM/DD/YYYY format
   */
  async setBulkReleaseDateRange(fromDate: string, toDate: string): Promise<void> {
    await this.enterDateField(this.bulkReleaseFromDate, fromDate);
    await this.enterDateField(this.bulkReleaseToDate, toDate);
    await this.clickElement(this.bulkReleaseGetClaimsButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Release the selected claims in bulk release modal
   */
  async releaseSelectedClaims(): Promise<void> {
    await this.clickElement(this.releaseSelectedButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Navigation Menu Methods
  // ============================================================================

  /**
   * Navigate to Payments page via menu
   */
  async navigateToPayments(): Promise<void> {
    await this.clickElement(this.paymentsMenuLink);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Statement Batches page via menu
   */
  async navigateToStatementBatches(): Promise<void> {
    await this.clickElement(this.statementBatchesMenuLink);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Add New Claim page via menu
   */
  async navigateToAddNewClaim(): Promise<void> {
    await this.clickElement(this.addNewClaimMenuLink);
    await this.waitForNavigation();
  }
}
