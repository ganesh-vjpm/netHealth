import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Reports Dashboard Page Object
 *
 * Represents the main Reports Dashboard in WoundExpert providing access to
 * various reports categories including:
 * - My Reports (customizable report groups)
 * - Billing Reports (claims, payments, AR aging)
 * - Clinical Reports (patient outcomes, documentation)
 * - Administrative Reports (user audit, facility)
 * - BI Dashboard integration
 *
 * @extends BasePage
 */
export class ReportsDashboardPage extends BasePage {
  /** Partial URL path for navigation */
  public static readonly PATH = '/reports';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   * @returns RegExp matching the reports dashboard URL
   */
  get urlPattern(): RegExp {
    return /\/reports/;
  }

  // ============================================================================
  // Page Header and Navigation Locators
  // ============================================================================

  /**
   * My Reports tab (active state)
   */
  get myReportsTab(): Locator {
    return this.page.locator("a[class*='active']").filter({ hasText: 'My Reports' });
  }

  /**
   * My Reports tab (any state)
   */
  get myReportsTabAny(): Locator {
    return this.page.locator('a').filter({ hasText: 'My Reports' });
  }

  /**
   * All Reports tab
   */
  get allReportsTab(): Locator {
    return this.page.locator('a').filter({ hasText: 'All Reports' });
  }

  /**
   * Billing Reports tab
   */
  get billingReportsTab(): Locator {
    return this.page.locator('a').filter({ hasText: 'Billing Reports' });
  }

  /**
   * Clinical Reports tab
   */
  get clinicalReportsTab(): Locator {
    return this.page.locator('a').filter({ hasText: 'Clinical Reports' });
  }

  /**
   * My Reports Configuration toggle
   */
  get myReportConfigurationToggle(): Locator {
    return this.page.locator('#imgEdit');
  }

  /**
   * Edit My Reports Configuration link
   */
  get editMyReportsConfigLink(): Locator {
    return this.page.locator("#imgEdit span").filter({ hasText: 'Edit My Reports Configuration' });
  }

  /**
   * Exit My Reports Configuration link
   */
  get exitMyReportsConfigLink(): Locator {
    return this.page.locator("#imgEdit span").filter({ hasText: 'Exit My Reports Configuration' });
  }

  // ============================================================================
  // Report Search Locators
  // ============================================================================

  /**
   * Search Available Reports textbox
   */
  get searchReportsTextbox(): Locator {
    return this.page.locator('#tbReportFilter');
  }

  /**
   * Search button (if present)
   */
  get searchButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: 'Search' });
  }

  /**
   * Clear search button
   */
  get clearSearchButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: 'Clear' });
  }

  // ============================================================================
  // Report Groups and Configuration Locators
  // ============================================================================

  /**
   * First report group container
   */
  get firstReportGroup(): Locator {
    return this.page.locator("div[groupid][sortorder='1'] ul, div[groupid]:has(div:text('New Group')) ul").first();
  }

  /**
   * New Group container (for adding new report groups)
   */
  get newGroupContainer(): Locator {
    return this.page.locator('#divNewGroup div div');
  }

  /**
   * Group Name textbox (when editing)
   */
  get groupNameTextbox(): Locator {
    return this.page.locator("span:visible input.tbEditGroupName");
  }

  /**
   * Group Name Done icon (confirm rename)
   */
  get groupNameDoneIcon(): Locator {
    return this.page.locator("span:visible img[title='Done']");
  }

  /**
   * Delete Group confirmation - Yes button
   */
  get deleteGroupYesButton(): Locator {
    return this.page.locator(".PopUpFooter img[src*='btn_yes']");
  }

  /**
   * Delete Group confirmation - No button
   */
  get deleteGroupNoButton(): Locator {
    return this.page.locator(".PopUpFooter img[src*='btn_no']");
  }

  /**
   * Get a report group by name
   * @param groupName - Name of the report group
   */
  getReportGroup(groupName: string): Locator {
    return this.page.locator(`div[groupid]:has(div:text('${groupName}'))`);
  }

  /**
   * Get report group's edit icon
   * @param groupName - Name of the report group
   */
  getReportGroupEditIcon(groupName: string): Locator {
    return this.getReportGroup(groupName).locator("img[title*='Edit'], i.fa-edit");
  }

  /**
   * Get report group's delete icon
   * @param groupName - Name of the report group
   */
  getReportGroupDeleteIcon(groupName: string): Locator {
    return this.getReportGroup(groupName).locator("img[title*='Delete'], i.fa-trash");
  }

  // ============================================================================
  // Common Report Links Locators
  // ============================================================================

  /**
   * Patient Eligibility Verification Report link
   */
  get patientEligibilityVerificationReportLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Patient Eligibility Verification Report' });
  }

  /**
   * Active Patient Eligibility Status Report link
   */
  get activePatientEligibilityStatusReportLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Active Patient Eligibility Status Report' });
  }

  /**
   * Get any report link by name
   * @param reportName - Name of the report
   */
  getReportLink(reportName: string): Locator {
    return this.page.locator('a').filter({ hasText: reportName });
  }

  // ============================================================================
  // Billing Reports Section Locators
  // ============================================================================

  /**
   * Claim List By DOS Report link
   */
  get claimListByDOSReportLink(): Locator {
    return this.getReportLink('Claim List By DOS Report');
  }

  /**
   * Aging By Insurance Summary Report link
   */
  get agingByInsuranceSummaryReportLink(): Locator {
    return this.getReportLink('Aging By Insurance Summary');
  }

  /**
   * Aging By Patient Summary Report link
   */
  get agingByPatientSummaryReportLink(): Locator {
    return this.getReportLink('Aging By Patient Summary');
  }

  /**
   * ATB By Payor Detail Report link
   */
  get atbByPayorDetailReportLink(): Locator {
    return this.getReportLink('ATB By Payor Detail');
  }

  /**
   * Daily Activity Report By Location link
   */
  get dailyActivityByLocationReportLink(): Locator {
    return this.getReportLink('Daily Activity Report By Location');
  }

  /**
   * Daily Activity Report By Provider link
   */
  get dailyActivityByProviderReportLink(): Locator {
    return this.getReportLink('Daily Activity Report By Provider');
  }

  /**
   * Deposits By Date Posted Report link
   */
  get depositsByDatePostedReportLink(): Locator {
    return this.getReportLink('Deposits By Date Posted');
  }

  /**
   * Patient Statements Report link
   */
  get patientStatementsReportLink(): Locator {
    return this.getReportLink('Patient Statements');
  }

  /**
   * Claim Denials Report link
   */
  get claimDenialsReportLink(): Locator {
    return this.getReportLink('Claim Denials');
  }

  // ============================================================================
  // BI Dashboard Locators
  // ============================================================================

  /**
   * BI Dashboard link
   */
  get biDashboardLink(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_rptGroups_ctl01_rptItems_ctl00_lnkReport');
  }

  /**
   * BI Dashboard header (when on BI Dashboard page)
   */
  get biDashboardHeader(): Locator {
    return this.page.locator('.dashboard-title');
  }

  /**
   * Notes In Progress widget header
   */
  get notesInProgressHeader(): Locator {
    return this.page.locator('#editor-12');
  }

  /**
   * Total Notes In Progress widget text
   */
  get totalNotesInProgressWidgetText(): Locator {
    return this.page.locator("widget[widgetid='5ed940b1cdc01c281c988065'] .indicator-container");
  }

  /**
   * Treatment Inactivity header
   */
  get treatmentInactivityHeader(): Locator {
    return this.page.locator('#editor-20');
  }

  /**
   * Treatment Inactivity widget text
   */
  get treatmentInactivityWidgetText(): Locator {
    return this.page.locator("widget[widgetid='5ed940b1cdc01c281c988067'] .indicator-container");
  }

  /**
   * Patient Visits header
   */
  get patientVisitsHeader(): Locator {
    return this.page.locator('#editor-28');
  }

  /**
   * Today widget text (patient visits)
   */
  get todayWidgetText(): Locator {
    return this.page.locator("widget[widgetid='5ed940b1cdc01c281c988068'] .indicator-container");
  }

  // ============================================================================
  // Patient Eligibility Report Modal Locators
  // ============================================================================

  /**
   * Patient Eligibility Verification modal
   */
  get eligibilityModal(): Locator {
    return this.page.locator('#patientEligibilityVerification-modal');
  }

  /**
   * Eligibility modal - Verified From Date
   */
  get eligibilityVerifiedFromDate(): Locator {
    return this.page.locator('#pastEligibility-verifiedFromDate');
  }

  /**
   * Eligibility modal - Verified To Date
   */
  get eligibilityVerifiedToDate(): Locator {
    return this.page.locator('#pastEligibility-verifiedToDate');
  }

  /**
   * Eligibility modal - Locations dropdown
   */
  get eligibilityLocationsDropdown(): Locator {
    return this.page.locator("//label[text()='Locations']/../../../div[@role='button']");
  }

  /**
   * Eligibility modal - Verified By dropdown
   */
  get eligibilityVerifiedByDropdown(): Locator {
    return this.page.locator("//label[text()='Verified By']/../../../div[@role='button']");
  }

  /**
   * Eligibility modal - Search button
   */
  get eligibilitySearchButton(): Locator {
    return this.page.locator("#patientEligibilityVerificationReportByLocation button").filter({ hasText: 'Search' });
  }

  /**
   * Eligibility modal - Clear button
   */
  get eligibilityClearButton(): Locator {
    return this.page.locator("#patientEligibilityVerificationReportByLocation button").filter({ hasText: 'Clear' });
  }

  /**
   * Total Eligibility Requests count link
   */
  get totalEligibilityRequestsLink(): Locator {
    return this.page.locator("div:text('Total Eligibility Requests:') a");
  }

  /**
   * Eligibility modal - Close button
   */
  get eligibilityCloseButton(): Locator {
    return this.page.locator("#patientEligibilityVerification-modal input[value='Close']");
  }

  // ============================================================================
  // Active Patient Eligibility Report Locators
  // ============================================================================

  /**
   * Active Patient Eligibility Status Report heading
   */
  get activeEligibilityReportHeading(): Locator {
    return this.page.locator("h2").filter({ hasText: 'Active Patient Eligibility Status Report' });
  }

  /**
   * Active Eligibility - Start Date textbox
   */
  get activeEligibilityStartDate(): Locator {
    return this.page.locator('#ctl01_ReportParameters_txtStartDate');
  }

  /**
   * Active Eligibility - End Date textbox
   */
  get activeEligibilityEndDate(): Locator {
    return this.page.locator('#ctl01_ReportParameters_txtEndDate');
  }

  /**
   * Active Eligibility - Apply Filter button
   */
  get activeEligibilityApplyFilterButton(): Locator {
    return this.page.locator('#ctl01_ReportParameters_btnRunReport');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the reports dashboard
   */
  async navigateToReportsDashboard(): Promise<void> {
    await this.goto(ReportsDashboardPage.PATH);
    await this.waitForReportsDashboardLoad();
  }

  /**
   * Wait for reports dashboard to load
   */
  async waitForReportsDashboardLoad(): Promise<void> {
    await this.waitForElement(this.myReportConfigurationToggle);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the reports dashboard is fully loaded
   * @returns True if page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const configVisible = await this.isVisible(this.myReportConfigurationToggle);
      const tabVisible = await this.isVisible(this.myReportsTab);
      return configVisible && tabVisible;
    } catch {
      return false;
    }
  }

  /**
   * Check if Active Patient Eligibility Status Report is loaded
   * @returns True if report page is loaded
   */
  async isActiveEligibilityReportLoaded(): Promise<boolean> {
    try {
      const headingVisible = await this.isVisible(this.activeEligibilityReportHeading);
      const startDateVisible = await this.isVisible(this.activeEligibilityStartDate);
      const endDateVisible = await this.isVisible(this.activeEligibilityEndDate);
      const buttonVisible = await this.isVisible(this.activeEligibilityApplyFilterButton);
      return headingVisible && startDateVisible && endDateVisible && buttonVisible;
    } catch {
      return false;
    }
  }

  // ============================================================================
  // Tab Navigation Methods
  // ============================================================================

  /**
   * Click the My Reports tab
   */
  async clickMyReportsTab(): Promise<void> {
    await this.clickElement(this.myReportsTabAny);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the All Reports tab
   */
  async clickAllReportsTab(): Promise<void> {
    await this.clickElement(this.allReportsTab);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the Billing Reports tab
   */
  async clickBillingReportsTab(): Promise<void> {
    await this.clickElement(this.billingReportsTab);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the Clinical Reports tab
   */
  async clickClinicalReportsTab(): Promise<void> {
    await this.clickElement(this.clinicalReportsTab);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Report Search Methods
  // ============================================================================

  /**
   * Search for a report by name
   * @param reportName - The report name to search for
   */
  async searchForReport(reportName: string): Promise<void> {
    await this.fillInput(this.searchReportsTextbox, reportName);
    await this.waitForNetworkIdle();
  }

  /**
   * Clear the report search
   */
  async clearSearch(): Promise<void> {
    await this.fillInput(this.searchReportsTextbox, '');
    if (await this.isVisible(this.clearSearchButton)) {
      await this.clickElement(this.clearSearchButton);
    }
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Report Group Configuration Methods
  // ============================================================================

  /**
   * Enter edit mode for My Reports configuration
   */
  async enterEditMode(): Promise<void> {
    await this.clickElement(this.myReportConfigurationToggle);
    await this.waitForElement(this.exitMyReportsConfigLink);
  }

  /**
   * Exit edit mode for My Reports configuration
   */
  async exitEditMode(): Promise<void> {
    await this.clickElement(this.myReportConfigurationToggle);
    await this.waitForElement(this.editMyReportsConfigLink);
  }

  /**
   * Create a new report group with the specified name
   * @param groupName - Name for the new group
   */
  async createReportGroup(groupName: string): Promise<void> {
    await this.enterEditMode();
    await this.clickElement(this.newGroupContainer);
    await this.fillInput(this.groupNameTextbox, groupName);
    await this.clickElement(this.groupNameDoneIcon);
    await this.waitForNetworkIdle();
    await this.exitEditMode();
  }

  /**
   * Delete a report group by name
   * @param groupName - Name of the group to delete
   */
  async deleteReportGroup(groupName: string): Promise<void> {
    await this.enterEditMode();
    await this.clickElement(this.getReportGroupDeleteIcon(groupName));
    await this.clickElement(this.deleteGroupYesButton);
    await this.waitForNetworkIdle();
    await this.exitEditMode();
  }

  /**
   * Rename a report group
   * @param currentName - Current name of the group
   * @param newName - New name for the group
   */
  async renameReportGroup(currentName: string, newName: string): Promise<void> {
    await this.enterEditMode();
    await this.clickElement(this.getReportGroupEditIcon(currentName));
    await this.fillInput(this.groupNameTextbox, newName);
    await this.clickElement(this.groupNameDoneIcon);
    await this.waitForNetworkIdle();
    await this.exitEditMode();
  }

  // ============================================================================
  // Report Navigation Methods
  // ============================================================================

  /**
   * Open a report by name
   * @param reportName - Name of the report to open
   */
  async openReport(reportName: string): Promise<void> {
    await this.clickElement(this.getReportLink(reportName));
    await this.waitForNavigation();
  }

  /**
   * Open Patient Eligibility Verification Report
   */
  async openPatientEligibilityVerificationReport(): Promise<void> {
    await this.clickElement(this.patientEligibilityVerificationReportLink);
    await this.waitForElement(this.eligibilityModal);
  }

  /**
   * Open Active Patient Eligibility Status Report
   */
  async openActivePatientEligibilityStatusReport(): Promise<void> {
    await this.clickElement(this.activePatientEligibilityStatusReportLink);
    await this.waitForNavigation();
  }

  /**
   * Open BI Dashboard
   */
  async openBIDashboard(): Promise<void> {
    await this.clickElement(this.biDashboardLink);
    await this.waitForElement(this.biDashboardHeader);
  }

  // ============================================================================
  // Eligibility Report Methods
  // ============================================================================

  /**
   * Run Patient Eligibility Verification Report with filters
   * @param fromDate - Start date in MM/DD/YYYY format
   * @param toDate - End date in MM/DD/YYYY format
   */
  async runEligibilityReport(fromDate: string, toDate: string): Promise<void> {
    await this.enterDateField(this.eligibilityVerifiedFromDate, fromDate);
    await this.enterDateField(this.eligibilityVerifiedToDate, toDate);
    await this.clickElement(this.eligibilitySearchButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Get total eligibility requests count
   * @returns The count text
   */
  async getTotalEligibilityRequestsCount(): Promise<string> {
    return await this.getTextContent(this.totalEligibilityRequestsLink);
  }

  /**
   * Close the eligibility report modal
   */
  async closeEligibilityReportModal(): Promise<void> {
    await this.clickElement(this.eligibilityCloseButton);
  }

  // ============================================================================
  // Active Eligibility Report Methods
  // ============================================================================

  /**
   * Run Active Patient Eligibility Status Report with date range
   * @param startDate - Start date
   * @param endDate - End date
   */
  async runActiveEligibilityReport(startDate: string, endDate: string): Promise<void> {
    await this.fillInput(this.activeEligibilityStartDate, startDate);
    await this.fillInput(this.activeEligibilityEndDate, endDate);
    await this.clickElement(this.activeEligibilityApplyFilterButton);
    await this.waitForNetworkIdle();
  }
}
