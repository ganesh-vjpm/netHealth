import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Charge Capture Page Object
 *
 * Represents the Charge Capture functionality in WoundExpert for managing
 * charges associated with patient visits and claims. This page provides:
 * - Charge entry for CPT/HCPCS codes
 * - Modifier management
 * - Diagnosis pointer assignment
 * - Unit and charge amount management
 * - Batch charge operations
 * - Integration with claims workflow
 *
 * @extends BasePage
 */
export class ChargeCapturePage extends BasePage {
  /** Partial URL path for navigation */
  public static readonly PATH = '/billing/charge-capture';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   * @returns RegExp matching the charge capture page URL
   */
  get urlPattern(): RegExp {
    return /\/charge-capture|\/billing\/charge-capture/;
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * Charge Capture page header/title
   */
  get pageHeader(): Locator {
    return this.page.locator('h1, h2, h3').filter({ hasText: 'Charge Capture' });
  }

  /**
   * Patient name display in header
   */
  get patientNameHeader(): Locator {
    return this.page.locator('.patient-name, [data-bind*="patientName"]');
  }

  /**
   * Visit date display in header
   */
  get visitDateHeader(): Locator {
    return this.page.locator('.visit-date, [data-bind*="visitDate"]');
  }

  // ============================================================================
  // Search and Filter Locators
  // ============================================================================

  /**
   * Patient search textbox
   */
  get patientSearchTextbox(): Locator {
    return this.page.locator('#patient-search, input[placeholder*="Patient"]');
  }

  /**
   * Date of Service from date picker
   */
  get dateOfServiceFrom(): Locator {
    return this.page.locator('#dcDateOfServiceFrom, #charge-dos-from');
  }

  /**
   * Date of Service to date picker
   */
  get dateOfServiceTo(): Locator {
    return this.page.locator('#dcDateOfServiceTo, #charge-dos-to');
  }

  /**
   * Provider dropdown for filtering
   */
  get providerFilterDropdown(): Locator {
    return this.page.locator('#charge-provider-filter, select[data-bind*="provider"]');
  }

  /**
   * Facility/Location dropdown for filtering
   */
  get facilityFilterDropdown(): Locator {
    return this.page.locator('#charge-facility-filter, select[data-bind*="facility"]');
  }

  /**
   * Search/Apply button for filters
   */
  get searchButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /Search|Apply/i });
  }

  /**
   * Clear filters button
   */
  get clearFiltersButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /Clear|Reset/i });
  }

  // ============================================================================
  // Charge Entry Locators
  // ============================================================================

  /**
   * CPT/HCPCS code search input
   */
  get cptCodeInput(): Locator {
    return this.page.locator('#charge-cpt-code, input[data-bind*="cptCode"], .cpt-input');
  }

  /**
   * CPT code typeahead dropdown
   */
  get cptCodeTypeahead(): Locator {
    return this.page.locator('.cpt-typeahead, [data-template*="cptCodeDescription"]');
  }

  /**
   * Modifier input field
   */
  get modifierInput(): Locator {
    return this.page.locator('#charge-modifier, input[data-bind*="modifier"], .modifier-input');
  }

  /**
   * Modifier typeahead dropdown
   */
  get modifierTypeahead(): Locator {
    return this.page.locator('.modifier-typeahead, [data-template*="modifierCodeDescription"]');
  }

  /**
   * Diagnosis pointer input
   */
  get diagnosisPointerInput(): Locator {
    return this.page.locator('#charge-diagnosis-pointer, input[data-bind*="diagnosisPointer"]');
  }

  /**
   * Units input field
   */
  get unitsInput(): Locator {
    return this.page.locator('#charge-units, input[data-bind*="units"]');
  }

  /**
   * Charge/Amount input field
   */
  get chargeAmountInput(): Locator {
    return this.page.locator('#charge-amount, input[data-bind*="charge"]');
  }

  /**
   * Point of Service input
   */
  get pointOfServiceInput(): Locator {
    return this.page.locator('#charge-pos, input[data-bind*="pointOfService"], .pos-input');
  }

  /**
   * Point of Service typeahead dropdown
   */
  get pointOfServiceTypeahead(): Locator {
    return this.page.locator('.pos-typeahead, [data-template*="posCodeDescription"]');
  }

  /**
   * Revenue Code input (for facility billing)
   */
  get revenueCodeInput(): Locator {
    return this.page.locator('#charge-revenue-code, input[data-bind*="revenueCode"]');
  }

  /**
   * Remarks/Notes input
   */
  get remarksInput(): Locator {
    return this.page.locator('#charge-remarks, input[data-bind*="remarks"], textarea[data-bind*="remarks"]');
  }

  // ============================================================================
  // Charge Grid Locators
  // ============================================================================

  /**
   * Charges data grid/table
   */
  get chargesGrid(): Locator {
    return this.page.locator('#charges-grid, .charges-table, table.charge-capture-grid');
  }

  /**
   * Charges grid header row
   */
  get chargesGridHeader(): Locator {
    return this.page.locator('#charges-grid thead tr, .charges-table thead tr');
  }

  /**
   * Charges grid body
   */
  get chargesGridBody(): Locator {
    return this.page.locator('#charges-grid tbody, .charges-table tbody');
  }

  /**
   * All charge rows in the grid
   */
  get allChargeRows(): Locator {
    return this.page.locator('#charges-grid tbody tr, .charges-table tbody tr');
  }

  /**
   * No charges found message
   */
  get noChargesMessage(): Locator {
    return this.page.locator('td, div').filter({ hasText: /No charges found|No data/i });
  }

  /**
   * Get a specific charge row by index
   * @param index - Zero-based index of the charge row
   */
  getChargeRow(index: number): Locator {
    return this.allChargeRows.nth(index);
  }

  /**
   * Get charge row checkbox by index
   * @param index - Zero-based index of the charge row
   */
  getChargeRowCheckbox(index: number): Locator {
    return this.getChargeRow(index).locator('input[type="checkbox"]');
  }

  /**
   * Get CPT code cell for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeCptCode(index: number): Locator {
    return this.getChargeRow(index).locator('[data-bind*="cptCode"], .cpt-cell');
  }

  /**
   * Get modifier cell for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeModifier(index: number): Locator {
    return this.getChargeRow(index).locator('[data-bind*="modifier"], .modifier-cell');
  }

  /**
   * Get units cell for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeUnits(index: number): Locator {
    return this.getChargeRow(index).locator('[data-bind*="units"], .units-cell');
  }

  /**
   * Get charge amount cell for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeAmount(index: number): Locator {
    return this.getChargeRow(index).locator('[data-bind*="charge"], [data-bind*="amount"], .charge-cell');
  }

  /**
   * Get status cell for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeStatus(index: number): Locator {
    return this.getChargeRow(index).locator('[data-bind*="status"], .status-cell');
  }

  /**
   * Get edit link/button for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeEditLink(index: number): Locator {
    return this.getChargeRow(index).locator('a, button').filter({ hasText: /Edit|Modify/i });
  }

  /**
   * Get delete link/button for a charge row
   * @param index - Zero-based index of the charge row
   */
  getChargeDeleteLink(index: number): Locator {
    return this.getChargeRow(index).locator('a, button').filter({ hasText: /Delete|Remove/i });
  }

  // ============================================================================
  // Action Buttons Locators
  // ============================================================================

  /**
   * Add Charge button
   */
  get addChargeButton(): Locator {
    return this.page.locator('button, input[type="button"], a.button').filter({ hasText: /Add Charge|Add Line|\+ Add/i });
  }

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /^Save$/i });
  }

  /**
   * Save and Continue button
   */
  get saveAndContinueButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /Save.*Continue/i });
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /^Cancel$/i });
  }

  /**
   * Submit/Release button
   */
  get submitButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /Submit|Release/i });
  }

  /**
   * Select All checkbox for batch operations
   */
  get selectAllCheckbox(): Locator {
    return this.page.locator('#select-all-charges, thead input[type="checkbox"]');
  }

  /**
   * Batch actions dropdown
   */
  get batchActionsDropdown(): Locator {
    return this.page.locator('#batch-actions, select[data-bind*="batchAction"]');
  }

  /**
   * Apply batch action button
   */
  get applyBatchActionButton(): Locator {
    return this.page.locator('button, input[type="button"]').filter({ hasText: /Apply|Execute/i });
  }

  // ============================================================================
  // Totals Section Locators
  // ============================================================================

  /**
   * Total Charges amount display
   */
  get totalChargesAmount(): Locator {
    return this.page.locator('[data-bind*="totalCharges"], .total-charges');
  }

  /**
   * Total Units display
   */
  get totalUnits(): Locator {
    return this.page.locator('[data-bind*="totalUnits"], .total-units');
  }

  /**
   * Number of charge lines display
   */
  get chargeLineCount(): Locator {
    return this.page.locator('[data-bind*="chargeCount"], .charge-count');
  }

  // ============================================================================
  // Validation and Error Locators
  // ============================================================================

  /**
   * Validation error message container
   */
  get validationErrors(): Locator {
    return this.page.locator('.error, .validation-error, span.error');
  }

  /**
   * CPT code validation error
   */
  get cptCodeError(): Locator {
    return this.page.locator('[data-bind*="validationMessage: cpt"], .cpt-error');
  }

  /**
   * Units validation error
   */
  get unitsError(): Locator {
    return this.page.locator('[data-bind*="validationMessage: units"], .units-error');
  }

  /**
   * Charge amount validation error
   */
  get chargeAmountError(): Locator {
    return this.page.locator('[data-bind*="validationMessage: charge"], .charge-error');
  }

  /**
   * Success toast/message
   */
  get successMessage(): Locator {
    return this.page.locator('.success-message, .toast-success, .v-snack__content').filter({ hasText: /success/i });
  }

  // ============================================================================
  // Modal Locators
  // ============================================================================

  /**
   * Charge entry modal/dialog
   */
  get chargeEntryModal(): Locator {
    return this.page.locator('.charge-modal, .reveal-modal, [role="dialog"]').filter({ hasText: /Charge|CPT/i });
  }

  /**
   * Modal Save button
   */
  get modalSaveButton(): Locator {
    return this.chargeEntryModal.locator('button, input[type="button"]').filter({ hasText: /^Save$/i });
  }

  /**
   * Modal Cancel button
   */
  get modalCancelButton(): Locator {
    return this.chargeEntryModal.locator('button, input[type="button"]').filter({ hasText: /^Cancel$/i });
  }

  /**
   * Modal Close button (X)
   */
  get modalCloseButton(): Locator {
    return this.chargeEntryModal.locator('.close, .fa-times, [aria-label="Close"]');
  }

  /**
   * Confirmation dialog
   */
  get confirmationDialog(): Locator {
    return this.page.locator('.confirm-modal, .confirmation-dialog, [role="alertdialog"]');
  }

  /**
   * Confirmation Yes button
   */
  get confirmationYesButton(): Locator {
    return this.confirmationDialog.locator('button').filter({ hasText: /Yes|OK|Confirm/i });
  }

  /**
   * Confirmation No button
   */
  get confirmationNoButton(): Locator {
    return this.confirmationDialog.locator('button').filter({ hasText: /No|Cancel/i });
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the charge capture page
   */
  async navigateToChargeCapture(): Promise<void> {
    await this.goto(ChargeCapturePage.PATH);
    await this.waitForChargeCaptureLoad();
  }

  /**
   * Navigate to charge capture for a specific patient visit
   * @param patientId - The patient ID
   * @param visitId - The visit ID
   */
  async navigateToPatientVisitCharges(patientId: string, visitId: string): Promise<void> {
    await this.goto(`${ChargeCapturePage.PATH}?patientId=${patientId}&visitId=${visitId}`);
    await this.waitForChargeCaptureLoad();
  }

  /**
   * Wait for charge capture page to load
   */
  async waitForChargeCaptureLoad(): Promise<void> {
    await this.waitForElement(this.chargesGrid);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the charge capture page is fully loaded
   * @returns True if page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const gridVisible = await this.isVisible(this.chargesGrid);
      return gridVisible;
    } catch {
      return false;
    }
  }

  /**
   * Check if charges exist in the grid
   * @returns True if charges are displayed
   */
  async hasCharges(): Promise<boolean> {
    const noChargesVisible = await this.isVisible(this.noChargesMessage);
    return !noChargesVisible;
  }

  /**
   * Get the count of charge rows
   * @returns Number of charge rows
   */
  async getChargeRowCount(): Promise<number> {
    return await this.allChargeRows.count();
  }

  // ============================================================================
  // Charge Entry Methods
  // ============================================================================

  /**
   * Add a new charge line
   */
  async addNewCharge(): Promise<void> {
    await this.clickElement(this.addChargeButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Enter CPT code with typeahead selection
   * @param cptCode - The CPT code to enter
   */
  async enterCptCode(cptCode: string): Promise<void> {
    await this.fillInput(this.cptCodeInput, cptCode);
    await this.page.waitForTimeout(300); // Wait for typeahead
    await this.page.keyboard.press('Enter');
  }

  /**
   * Enter modifier with typeahead selection
   * @param modifier - The modifier to enter
   */
  async enterModifier(modifier: string): Promise<void> {
    await this.fillInput(this.modifierInput, modifier);
    await this.page.waitForTimeout(300); // Wait for typeahead
    await this.page.keyboard.press('Enter');
  }

  /**
   * Enter diagnosis pointer
   * @param pointer - The diagnosis pointer (e.g., 'A', 'AB', 'ABC')
   */
  async enterDiagnosisPointer(pointer: string): Promise<void> {
    await this.fillInput(this.diagnosisPointerInput, pointer);
  }

  /**
   * Enter units value
   * @param units - The number of units
   */
  async enterUnits(units: string): Promise<void> {
    await this.fillInput(this.unitsInput, units);
  }

  /**
   * Enter charge amount
   * @param amount - The charge amount
   */
  async enterChargeAmount(amount: string): Promise<void> {
    await this.fillInput(this.chargeAmountInput, amount);
  }

  /**
   * Enter point of service
   * @param pos - The point of service code
   */
  async enterPointOfService(pos: string): Promise<void> {
    await this.fillInput(this.pointOfServiceInput, pos);
    await this.page.waitForTimeout(300); // Wait for typeahead
    await this.page.keyboard.press('Enter');
  }

  /**
   * Enter a complete charge line
   * @param chargeData - Object containing charge line data
   */
  async enterChargeLineData(chargeData: {
    cptCode: string;
    modifier?: string;
    diagnosisPointer?: string;
    units: string;
    charge?: string;
    pos?: string;
  }): Promise<void> {
    await this.enterCptCode(chargeData.cptCode);

    if (chargeData.modifier) {
      await this.enterModifier(chargeData.modifier);
    }

    if (chargeData.diagnosisPointer) {
      await this.enterDiagnosisPointer(chargeData.diagnosisPointer);
    }

    await this.enterUnits(chargeData.units);

    if (chargeData.charge) {
      await this.enterChargeAmount(chargeData.charge);
    }

    if (chargeData.pos) {
      await this.enterPointOfService(chargeData.pos);
    }
  }

  // ============================================================================
  // Charge Grid Methods
  // ============================================================================

  /**
   * Select a charge row by index
   * @param index - Zero-based index of the charge row
   */
  async selectChargeRow(index: number): Promise<void> {
    await this.clickElement(this.getChargeRowCheckbox(index));
  }

  /**
   * Select all charge rows
   */
  async selectAllCharges(): Promise<void> {
    await this.clickElement(this.selectAllCheckbox);
  }

  /**
   * Edit a charge row by index
   * @param index - Zero-based index of the charge row
   */
  async editChargeRow(index: number): Promise<void> {
    await this.clickElement(this.getChargeEditLink(index));
    await this.waitForNetworkIdle();
  }

  /**
   * Delete a charge row by index
   * @param index - Zero-based index of the charge row
   */
  async deleteChargeRow(index: number): Promise<void> {
    await this.clickElement(this.getChargeDeleteLink(index));
    // Handle confirmation if present
    if (await this.isVisible(this.confirmationDialog)) {
      await this.clickElement(this.confirmationYesButton);
    }
    await this.waitForNetworkIdle();
  }

  /**
   * Get charge data from a row
   * @param index - Zero-based index of the charge row
   * @returns Object containing charge data
   */
  async getChargeRowData(index: number): Promise<{
    cptCode: string;
    modifier: string;
    units: string;
    amount: string;
    status: string;
  }> {
    return {
      cptCode: await this.getTextContent(this.getChargeCptCode(index)),
      modifier: await this.getTextContent(this.getChargeModifier(index)),
      units: await this.getTextContent(this.getChargeUnits(index)),
      amount: await this.getTextContent(this.getChargeAmount(index)),
      status: await this.getTextContent(this.getChargeStatus(index))
    };
  }

  // ============================================================================
  // Action Methods
  // ============================================================================

  /**
   * Save charges
   */
  async saveCharges(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Save charges and continue
   */
  async saveAndContinue(): Promise<void> {
    await this.clickElement(this.saveAndContinueButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Submit/Release charges
   */
  async submitCharges(): Promise<void> {
    await this.clickElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel charge entry
   */
  async cancelChargeEntry(): Promise<void> {
    await this.clickElement(this.cancelButton);
    // Handle confirmation if present
    if (await this.isVisible(this.confirmationDialog)) {
      await this.clickElement(this.confirmationYesButton);
    }
  }

  /**
   * Apply batch action to selected charges
   * @param action - The batch action to apply
   */
  async applyBatchAction(action: string): Promise<void> {
    await this.batchActionsDropdown.selectOption({ label: action });
    await this.clickElement(this.applyBatchActionButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Filter Methods
  // ============================================================================

  /**
   * Set date range filter
   * @param fromDate - Start date in MM/DD/YYYY format
   * @param toDate - End date in MM/DD/YYYY format
   */
  async setDateRangeFilter(fromDate: string, toDate: string): Promise<void> {
    await this.enterDateField(this.dateOfServiceFrom, fromDate);
    await this.enterDateField(this.dateOfServiceTo, toDate);
  }

  /**
   * Select provider filter
   * @param provider - Provider name or value to select
   */
  async selectProviderFilter(provider: string): Promise<void> {
    await this.providerFilterDropdown.selectOption({ label: provider });
  }

  /**
   * Select facility filter
   * @param facility - Facility name or value to select
   */
  async selectFacilityFilter(facility: string): Promise<void> {
    await this.facilityFilterDropdown.selectOption({ label: facility });
  }

  /**
   * Apply search filters
   */
  async applySearchFilters(): Promise<void> {
    await this.clickElement(this.searchButton);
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
  // Modal Methods
  // ============================================================================

  /**
   * Save charge from modal
   */
  async saveModalCharge(): Promise<void> {
    await this.clickElement(this.modalSaveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel charge modal
   */
  async cancelModal(): Promise<void> {
    await this.clickElement(this.modalCancelButton);
  }

  /**
   * Close charge modal
   */
  async closeModal(): Promise<void> {
    await this.clickElement(this.modalCloseButton);
  }

  // ============================================================================
  // Validation Methods
  // ============================================================================

  /**
   * Check if there are validation errors
   * @returns True if validation errors are present
   */
  async hasValidationErrors(): Promise<boolean> {
    return await this.isVisible(this.validationErrors);
  }

  /**
   * Get all validation error messages
   * @returns Array of error message texts
   */
  async getValidationErrorMessages(): Promise<string[]> {
    const errors = await this.validationErrors.allTextContents();
    return errors.filter(e => e.trim().length > 0);
  }

  /**
   * Check if success message is displayed
   * @returns True if success message is visible
   */
  async isSuccessMessageDisplayed(): Promise<boolean> {
    return await this.isVisible(this.successMessage);
  }

  /**
   * Get total charges amount
   * @returns Total charges text
   */
  async getTotalChargesAmount(): Promise<string> {
    return await this.getTextContent(this.totalChargesAmount);
  }
}
