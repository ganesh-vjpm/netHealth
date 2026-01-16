import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Claims Management Page Object
 *
 * Represents the Claim Details page in WoundExpert for viewing and managing
 * individual claims. This page provides functionality for:
 * - Viewing/editing claim header information (patient, status, dates)
 * - Managing claim lines (CPT codes, modifiers, charges)
 * - Managing claim diagnoses (ICD codes)
 * - Payer information management
 * - Claim actions (release, hold, print, notes)
 * - Claim history and transaction details
 *
 * @extends BasePage
 */
export class ClaimsPage extends BasePage {
  /** Partial URL path for navigation */
  public static readonly PATH = '/billing/claim-details';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   * @returns RegExp matching the claims page URL
   */
  get urlPattern(): RegExp {
    return /\/billing-claim-details|\/billing\/claim-details/;
  }

  // ============================================================================
  // Claim Header Locators
  // ============================================================================

  /**
   * Patient name label in claim header
   */
  get patientNameLabel(): Locator {
    return this.page.locator("label[data-bind='text: formattedName']");
  }

  /**
   * Patient dashboard link in claim header
   */
  get patientDashboardLink(): Locator {
    return this.page.locator("a[data-bind*='patientDashboardLink']");
  }

  /**
   * Claim ID label in claim header
   */
  get claimIdLabel(): Locator {
    return this.page.locator("label[data-bind='text: claimId']");
  }

  /**
   * Claim status label in claim header
   */
  get claimStatusLabel(): Locator {
    return this.page.locator("label[data-bind='text: status']");
  }

  /**
   * Created Date label in claim header
   */
  get createdDateLabel(): Locator {
    return this.page.locator("label[data-bind='shortDate: createdDate']");
  }

  /**
   * Outstanding Balance label in claim header
   */
  get outstandingBalanceLabel(): Locator {
    return this.page.locator("label[data-bind='money: outstandingBalance']");
  }

  /**
   * Saved By user label in claim header
   */
  get savedByLabel(): Locator {
    return this.page.locator("label[data-bind='text: savedBy']");
  }

  /**
   * Saved On date label in claim header
   */
  get savedOnLabel(): Locator {
    return this.page.locator("label[data-bind='shortDate: savedDate']");
  }

  /**
   * Visit link in claim header
   */
  get visitLink(): Locator {
    return this.page.locator("a[data-bind*='visitLinkUrl']");
  }

  /**
   * Multiple visits dropdown (when claim has multiple visits)
   */
  get multipleVisitsDropdown(): Locator {
    return this.page.locator('.mutiple-visit-claim-nav-select');
  }

  /**
   * Previous claim navigation link
   */
  get previousClaimLink(): Locator {
    return this.page.locator("a[data-bind*='moveToPreviousClaim']");
  }

  /**
   * Next claim navigation link
   */
  get nextClaimLink(): Locator {
    return this.page.locator("a[data-bind*='moveToNextClaim']");
  }

  /**
   * Release and Next button
   */
  get releaseAndNextButton(): Locator {
    return this.page.locator('#claim-details-release-next-claim-button-1');
  }

  // ============================================================================
  // Timely Filing Warning Locators
  // ============================================================================

  /**
   * Approaching Timely Filing warning message
   */
  get approachingTimelyFilingWarning(): Locator {
    return this.page.locator('.warning-msg.approach-warning-msg label');
  }

  /**
   * Approaching Timely Filing warning icon
   */
  get approachingTimelyFilingIcon(): Locator {
    return this.page.locator(".approach-warning-msg i[title='Approaching Timely Filing']");
  }

  /**
   * Past Timely Filing warning message
   */
  get pastTimelyFilingWarning(): Locator {
    return this.page.locator('.warning-msg.past-warning-msg label');
  }

  /**
   * Past Timely Filing warning icon
   */
  get pastTimelyFilingIcon(): Locator {
    return this.page.locator(".past-warning-msg i[title='Past Timely Filing Date']");
  }

  // ============================================================================
  // Claim Information Dropdowns and Actions
  // ============================================================================

  /**
   * Claim Information quick actions dropdown
   */
  get claimInformationDropdown(): Locator {
    return this.page.locator("*[params*='claimInfoQuickActions'] select");
  }

  /**
   * Claim Actions quick actions dropdown
   */
  get claimActionsDropdown(): Locator {
    return this.page.locator("*[params*='claimActionsQuickActions'] select");
  }

  /**
   * Release dropdown (status transition)
   */
  get releaseDropdown(): Locator {
    return this.page.locator('#claim-details-claim-transition-status-upper');
  }

  /**
   * Release/Save button
   */
  get releaseButton(): Locator {
    return this.page.locator('#claim-details-save-claim-button-upper');
  }

  /**
   * Save Claim button (bottom)
   */
  get saveClaimButton(): Locator {
    return this.page.locator('#claim-details-save-claim-button');
  }

  /**
   * Claim Hold checkbox
   */
  get claimHoldCheckbox(): Locator {
    return this.page.locator('#chkOnHold');
  }

  /**
   * Claim Hold toggle label
   */
  get claimHoldToggle(): Locator {
    return this.page.locator("label[for='chkOnHold']");
  }

  // ============================================================================
  // Patient/Provider Information Section Locators
  // ============================================================================

  /**
   * Account Number textbox
   */
  get accountNumberTextbox(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-account-number');
  }

  /**
   * Advanced Search link for account lookup
   */
  get advancedSearchLink(): Locator {
    return this.page.locator('#addTransactionAccountSearch');
  }

  /**
   * Admit Date picker
   */
  get admitDatePicker(): Locator {
    return this.page.locator('#dcAdmitDate');
  }

  /**
   * Patient Name textbox
   */
  get patientNameTextbox(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-patient-name');
  }

  /**
   * Facility/Location dropdown
   */
  get facilityDropdown(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-facilities');
  }

  /**
   * Facility Bill checkbox
   */
  get facilityBillCheckbox(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-facility-bill');
  }

  /**
   * Facility Bill Type textbox
   */
  get facilityBillTypeTextbox(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-bill-type');
  }

  /**
   * Provider dropdown
   */
  get providerDropdown(): Locator {
    return this.page.locator('#selClaimDetailsPatientProviderInformationProviders');
  }

  /**
   * Referring Provider dropdown
   */
  get referringProviderDropdown(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-referring-provider');
  }

  /**
   * Ordering Provider dropdown
   */
  get orderingProviderDropdown(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-ordering-provider');
  }

  /**
   * Supervising Provider dropdown
   */
  get supervisingProviderDropdown(): Locator {
    return this.page.locator('#claim-details-patient-provider-information-supervising-provider');
  }

  // ============================================================================
  // Payer Information Section Locators
  // ============================================================================

  /**
   * Payer Type dropdown
   */
  get payerTypeDropdown(): Locator {
    return this.page.locator('#claim-details-claim-payer-information-payer-type');
  }

  /**
   * Plan Name dropdown
   */
  get planNameDropdown(): Locator {
    return this.page.locator('#claim-details-claim-payer-information-plan-name');
  }

  /**
   * Check Eligibility link
   */
  get checkEligibilityLink(): Locator {
    return this.page.locator("#lnkCheckPatientEligibility");
  }

  // ============================================================================
  // Diagnoses Section Locators
  // ============================================================================

  /**
   * Add Code link for diagnoses
   */
  get addDiagnosisCodeLink(): Locator {
    return this.page.locator("button[data-bind*='addCode']").nth(1);
  }

  /**
   * Diagnoses table
   */
  get diagnosesTable(): Locator {
    return this.page.locator("tbody[data-bind*='icdCodes']").nth(1);
  }

  /**
   * Diagnosis A code textbox
   */
  get diagnosisATextbox(): Locator {
    return this.page.locator('#claim-details-claim-diagnoses-code-A');
  }

  /**
   * Diagnosis B code textbox
   */
  get diagnosisBTextbox(): Locator {
    return this.page.locator('#claim-details-claim-diagnoses-code-B');
  }

  /**
   * Diagnosis C code textbox
   */
  get diagnosisCTextbox(): Locator {
    return this.page.locator('#claim-details-claim-diagnoses-code-C');
  }

  /**
   * Diagnosis D code textbox
   */
  get diagnosisDTextbox(): Locator {
    return this.page.locator('#claim-details-claim-diagnoses-code-D');
  }

  /**
   * Get diagnosis code by row
   * @param index - Zero-based index of the diagnosis row
   */
  getDiagnosisCode(index: number): Locator {
    return this.page.locator(`//tbody[contains(@data-bind,'icdCodes')][2]/tr[${index + 1}]/td[2]/span`);
  }

  // ============================================================================
  // Claim Lines Section Locators
  // ============================================================================

  /**
   * Claim Lines table
   */
  get claimLinesTable(): Locator {
    return this.page.locator("tbody[data-bind*='data: claimLines']");
  }

  /**
   * Add Line Item link
   */
  get addLineItemLink(): Locator {
    return this.page.locator('#claim-details-claim-lines-add-line-button');
  }

  /**
   * Claim Line modal dialog
   */
  get claimLineModal(): Locator {
    return this.page.locator('#addClaimLinesModalId');
  }

  /**
   * No Claim Lines Found message
   */
  get noClaimLinesMessage(): Locator {
    return this.page.locator('#claim-lines td').filter({ hasText: 'No Claim Lines Found' });
  }

  /**
   * Line item validation error message
   */
  get lineItemValidationError(): Locator {
    return this.page.locator("span.error[data-bind*='anyLineItemsFailingValidation']");
  }

  /**
   * Get claim line row by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineRow(index: number): Locator {
    return this.page.locator(`#claim-details-index-${index}`).locator('..');
  }

  /**
   * Get claim line active checkbox by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineActiveCheckbox(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-active-${index}`);
  }

  /**
   * Get claim line CPT code input by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineCptCode(index: number): Locator {
    return this.page.locator(`#claim-cpt-search-${index}`);
  }

  /**
   * Get claim line modifier input by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineModifier(index: number): Locator {
    return this.page.locator(`#modifier-type-ahead-${index}`);
  }

  /**
   * Get claim line diagnosis pointer by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineDiagnosisPointer(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-diagnosis-pointer-${index}`);
  }

  /**
   * Get claim line Point of Service by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLinePointOfService(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-point-of-service-${index}`);
  }

  /**
   * Get claim line units by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineUnits(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-units-${index}`);
  }

  /**
   * Get claim line charge by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineCharge(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-charge-${index}`);
  }

  /**
   * Get claim line revenue code by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineRevenueCode(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-revenue-code-${index}`);
  }

  /**
   * Get claim line "More" link by index
   * @param index - Zero-based index of the claim line
   */
  getClaimLineMoreLink(index: number): Locator {
    return this.page.locator(`#claim-details-claim-lines-modify-${index}`);
  }

  /**
   * First claim line units textbox
   */
  get firstClaimLineUnits(): Locator {
    return this.getClaimLineUnits(0);
  }

  /**
   * First claim line "More" link
   */
  get firstClaimLineMoreLink(): Locator {
    return this.getClaimLineMoreLink(0);
  }

  /**
   * Ignore button for charge validation warning
   */
  get ignoreChargeWarningButton(): Locator {
    return this.page.locator('#claim-details-claim-lines-ignore-button');
  }

  // ============================================================================
  // Claim Line Modal Locators
  // ============================================================================

  /**
   * Claim Line Modal - Service From date
   */
  get modalServiceFromDate(): Locator {
    return this.page.locator('#dcDateOfServiceFrom');
  }

  /**
   * Claim Line Modal - Service To date
   */
  get modalServiceToDate(): Locator {
    return this.page.locator('#dcDateOfServiceTo');
  }

  /**
   * Claim Line Modal - CPT search field
   */
  get modalCptSearch(): Locator {
    return this.page.locator('#claim-cpt-search');
  }

  /**
   * Claim Line Modal - Point of Service field
   */
  get modalPointOfService(): Locator {
    return this.page.locator('#pointOfServiceTypeahead');
  }

  /**
   * Claim Line Modal - Condition Codes field
   */
  get modalConditionCodes(): Locator {
    return this.page.locator('#ConditionCodeTypeAhead');
  }

  /**
   * Claim Line Modal - Emergency checkbox
   */
  get modalEmergencyCheckbox(): Locator {
    return this.page.locator('#claim-details-claim-lines-emergency');
  }

  /**
   * Claim Line Modal - Modifier field
   */
  get modalModifier(): Locator {
    return this.page.locator('#modifierTypeAhead');
  }

  /**
   * Claim Line Modal - Diagnosis Pointers field
   */
  get modalDiagnosisPointers(): Locator {
    return this.page.locator('#claim-details-claim-lines-diagnosis-pointer');
  }

  /**
   * Claim Line Modal - Charge field
   */
  get modalCharge(): Locator {
    return this.page.locator('#claim-details-claim-lines-charge');
  }

  /**
   * Claim Line Modal - Units field
   */
  get modalUnits(): Locator {
    return this.page.locator('#claim-details-claim-lines-units');
  }

  /**
   * Claim Line Modal - Revenue Code field
   */
  get modalRevenueCode(): Locator {
    return this.page.locator('#claim-details-claim-lines-revenue-code');
  }

  /**
   * Claim Line Modal - Active checkbox
   */
  get modalActiveCheckbox(): Locator {
    return this.page.locator('#claim-details-claim-lines-active');
  }

  /**
   * Claim Line Modal - Remarks field
   */
  get modalRemarks(): Locator {
    return this.page.locator('#claim-details-claim-lines-remarks');
  }

  /**
   * Claim Line Modal - Cancel button
   */
  get modalCancelButton(): Locator {
    return this.page.locator('#claim-details-claim-lines-cancel-button');
  }

  /**
   * Claim Line Modal - Remove button
   */
  get modalRemoveButton(): Locator {
    return this.page.locator('#claim-details-claim-lines-remove-button');
  }

  /**
   * Claim Line Modal - Save button
   */
  get modalSaveButton(): Locator {
    return this.page.locator('#claim-details-claim-lines-save-button');
  }

  // ============================================================================
  // Filter Panel Locators
  // ============================================================================

  /**
   * Filter panel expand/collapse button
   */
  get filterPanelExpandButton(): Locator {
    return this.page.locator("a.collapse-arrow i.fa-angle-double-right");
  }

  /**
   * Filter panel container
   */
  get filterPanel(): Locator {
    return this.page.locator('#filterDiv');
  }

  /**
   * Go to Claim ID textbox
   */
  get goToClaimIdTextbox(): Locator {
    return this.page.locator('#filter-panel-text-claimId');
  }

  /**
   * Go button for claim ID navigation
   */
  get goButton(): Locator {
    return this.page.locator('#filter-panel-button-go');
  }

  /**
   * Apply Filters button
   */
  get applyFiltersButton(): Locator {
    return this.page.locator('#filter-panel-applyFilters');
  }

  /**
   * Clear Filters button
   */
  get clearFiltersButton(): Locator {
    return this.page.locator('#filter-panel-button-clearFilters');
  }

  // ============================================================================
  // Print Claim Modal Locators
  // ============================================================================

  /**
   * Print modal - Account Number field
   */
  get printModalAccountNumber(): Locator {
    return this.page.locator('#btnClaimPrintModalMainAccountNumber');
  }

  /**
   * Print modal - Account Search link
   */
  get printModalAccountSearch(): Locator {
    return this.page.locator('#claimPrintAccountSearch');
  }

  /**
   * Print modal - Advanced Search link
   */
  get printModalAdvancedSearch(): Locator {
    return this.page.locator("#claimPrintByAccountSearch a").filter({ hasText: 'Advanced Search' });
  }

  /**
   * Print modal - Payer dropdown
   */
  get printModalPayerDropdown(): Locator {
    return this.page.locator('#selClaimPrintModalMainPayer');
  }

  /**
   * Print modal - Print Status dropdown
   */
  get printModalPrintStatusDropdown(): Locator {
    return this.page.locator('#selClaimPrintModalMainPrintStatus');
  }

  /**
   * Print modal - Search button
   */
  get printModalSearchButton(): Locator {
    return this.page.locator('#btnSearch');
  }

  /**
   * Print modal - CMS 1500 radio
   */
  get printModalCms1500Radio(): Locator {
    return this.page.locator('#chkClaimPrintModalMainCms1500');
  }

  /**
   * Print modal - UB-04 radio
   */
  get printModalUb04Radio(): Locator {
    return this.page.locator('#chkClaimPrintModalMainUb04');
  }

  /**
   * Print modal - Close button
   */
  get printModalCloseButton(): Locator {
    return this.page.locator('#btnClose');
  }

  /**
   * Print modal - Preview button
   */
  get printModalPreviewButton(): Locator {
    return this.page.locator('#btnPreview');
  }

  /**
   * Print modal - Print button
   */
  get printModalPrintButton(): Locator {
    return this.page.locator('#btnPrint');
  }

  // ============================================================================
  // Claim Notes Modal Locators
  // ============================================================================

  /**
   * Claim Notes table
   */
  get claimNotesTable(): Locator {
    return this.page.locator('#claimNotesTable');
  }

  /**
   * Claim Notes - Show From date field
   */
  get claimNotesFromDate(): Locator {
    return this.page.locator('#dcFromDate');
  }

  /**
   * Claim Notes - Show To date field
   */
  get claimNotesToDate(): Locator {
    return this.page.locator('#dcToDate');
  }

  /**
   * Claim Notes - Search button
   */
  get claimNotesSearchButton(): Locator {
    return this.page.locator("input[value='Search']");
  }

  /**
   * Claim Notes - Note text field
   */
  get claimNotesTextField(): Locator {
    return this.page.locator('#claimNotesAddText');
  }

  /**
   * Claim Notes - Save button
   */
  get claimNotesSaveButton(): Locator {
    return this.page.locator("input[data-bind*='saveNote']");
  }

  /**
   * Claim Notes - Close button
   */
  get claimNotesCloseButton(): Locator {
    return this.page.locator('i.fa-times');
  }

  // ============================================================================
  // Transaction History Locators
  // ============================================================================

  /**
   * Claim Transaction History dropdown option
   */
  get transactionHistoryDropdownOption(): Locator {
    return this.page.locator("#dropDown option").filter({ hasText: 'Claim Transaction History' });
  }

  /**
   * Transaction History - Units column (first row)
   */
  get transactionHistoryUnitsColumn(): Locator {
    return this.page.locator('#ClaimTransactionHistoryDetailsRow_Units_0');
  }

  /**
   * Transaction History modal - Close button
   */
  get transactionHistoryCloseButton(): Locator {
    return this.page.locator("a[data-bind='click: close']").last();
  }

  /**
   * Vue Transaction History modal
   */
  get vueTransactionHistoryModal(): Locator {
    return this.page.locator('.reveal-modal.scale-in.active.large');
  }

  /**
   * Vue Transaction History - Expand All button
   */
  get vueTransactionHistoryExpandAllButton(): Locator {
    return this.page.locator('*').filter({ hasText: 'Expand all' });
  }

  /**
   * Vue Transaction History - Collapse All button
   */
  get vueTransactionHistoryCollapseAllButton(): Locator {
    return this.page.locator('*').filter({ hasText: 'Collapse' });
  }

  /**
   * Vue Transaction History - Close button
   */
  get vueTransactionHistoryCloseButton(): Locator {
    return this.page.locator('#app .fa-close');
  }

  // ============================================================================
  // Statement Record Popup Locators
  // ============================================================================

  /**
   * Statement Record confirmation modal
   */
  get statementRecordModal(): Locator {
    return this.page.locator('#confirmYesNoModal');
  }

  /**
   * Statement Record modal - No button
   */
  get statementRecordNoButton(): Locator {
    return this.page.locator("button").filter({ hasText: 'No' });
  }

  /**
   * Statement Record modal - Yes button
   */
  get statementRecordYesButton(): Locator {
    return this.page.locator("button").filter({ hasText: 'Yes' });
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to a specific claim by ID
   * @param claimId - The claim ID to navigate to
   */
  async navigateToClaimById(claimId: string): Promise<void> {
    await this.goto(`${ClaimsPage.PATH}?claimId=${claimId}`);
    await this.waitForClaimLoad();
  }

  /**
   * Wait for claim details page to load
   */
  async waitForClaimLoad(): Promise<void> {
    await this.waitForElement(this.claimActionsDropdown);
    await this.waitForElement(this.accountNumberTextbox);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the claims page is fully loaded
   * @returns True if claim details are visible
   */
  async isLoaded(): Promise<boolean> {
    try {
      const actionsVisible = await this.isVisible(this.claimActionsDropdown);
      const accountVisible = await this.isVisible(this.accountNumberTextbox);
      return actionsVisible && accountVisible;
    } catch {
      return false;
    }
  }

  /**
   * Get the current claim ID
   * @returns The claim ID text
   */
  async getClaimId(): Promise<string> {
    return await this.getTextContent(this.claimIdLabel);
  }

  /**
   * Get the current claim status
   * @returns The claim status text
   */
  async getClaimStatus(): Promise<string> {
    return await this.getTextContent(this.claimStatusLabel);
  }

  /**
   * Get the outstanding balance
   * @returns The outstanding balance text
   */
  async getOutstandingBalance(): Promise<string> {
    return await this.getTextContent(this.outstandingBalanceLabel);
  }

  /**
   * Check if timely filing warning is displayed
   * @returns True if any timely filing warning is visible
   */
  async hasTimelyFilingWarning(): Promise<boolean> {
    const approachingVisible = await this.isVisible(this.approachingTimelyFilingWarning);
    const pastVisible = await this.isVisible(this.pastTimelyFilingWarning);
    return approachingVisible || pastVisible;
  }

  // ============================================================================
  // Claim Actions Methods
  // ============================================================================

  /**
   * Save the claim
   */
  async saveClaim(): Promise<void> {
    await this.clickElement(this.saveClaimButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Release the claim with specified status
   * @param status - The release status to select
   */
  async releaseClaim(status: string): Promise<void> {
    await this.releaseDropdown.selectOption({ label: status });
    await this.clickElement(this.releaseButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Toggle claim hold status
   */
  async toggleClaimHold(): Promise<void> {
    await this.clickElement(this.claimHoldToggle);
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to the next claim
   */
  async goToNextClaim(): Promise<void> {
    await this.clickElement(this.nextClaimLink);
    await this.waitForClaimLoad();
  }

  /**
   * Navigate to the previous claim
   */
  async goToPreviousClaim(): Promise<void> {
    await this.clickElement(this.previousClaimLink);
    await this.waitForClaimLoad();
  }

  /**
   * Release and go to next claim
   */
  async releaseAndNext(): Promise<void> {
    await this.clickElement(this.releaseAndNextButton);
    await this.waitForClaimLoad();
  }

  // ============================================================================
  // Claim Line Methods
  // ============================================================================

  /**
   * Add a new claim line
   */
  async addClaimLine(): Promise<void> {
    await this.clickElement(this.addLineItemLink);
    await this.waitForElement(this.claimLineModal);
  }

  /**
   * Edit an existing claim line by index
   * @param index - Zero-based index of the claim line
   */
  async editClaimLine(index: number): Promise<void> {
    await this.clickElement(this.getClaimLineMoreLink(index));
    await this.waitForElement(this.claimLineModal);
  }

  /**
   * Save claim line from modal
   */
  async saveClaimLineModal(): Promise<void> {
    await this.clickElement(this.modalSaveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel claim line modal
   */
  async cancelClaimLineModal(): Promise<void> {
    await this.clickElement(this.modalCancelButton);
  }

  /**
   * Remove claim line from modal
   */
  async removeClaimLine(): Promise<void> {
    await this.clickElement(this.modalRemoveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set claim line units
   * @param index - Zero-based index of the claim line
   * @param units - The units value to set
   */
  async setClaimLineUnits(index: number, units: string): Promise<void> {
    await this.fillInput(this.getClaimLineUnits(index), units);
  }

  /**
   * Set claim line charge
   * @param index - Zero-based index of the claim line
   * @param charge - The charge value to set
   */
  async setClaimLineCharge(index: number, charge: string): Promise<void> {
    await this.fillInput(this.getClaimLineCharge(index), charge);
  }

  // ============================================================================
  // Filter Panel Methods
  // ============================================================================

  /**
   * Expand the filter panel if collapsed
   */
  async expandFilterPanel(): Promise<void> {
    const isCollapsed = await this.isVisible(this.filterPanelExpandButton);
    if (isCollapsed) {
      await this.clickElement(this.filterPanelExpandButton);
      await this.waitForElement(this.filterPanel);
    }
  }

  /**
   * Navigate to a claim by ID using the filter panel
   * @param claimId - The claim ID to navigate to
   */
  async goToClaimById(claimId: string): Promise<void> {
    await this.expandFilterPanel();
    await this.fillInput(this.goToClaimIdTextbox, claimId);
    await this.clickElement(this.goButton);
    await this.waitForClaimLoad();
  }

  /**
   * Apply filters on the filter panel
   */
  async applyFilters(): Promise<void> {
    await this.clickElement(this.applyFiltersButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Clear all filters
   */
  async clearFilters(): Promise<void> {
    await this.clickElement(this.clearFiltersButton);
    await this.waitForNetworkIdle();
  }
}
