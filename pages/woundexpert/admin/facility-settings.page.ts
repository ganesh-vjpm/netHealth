import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Facility Settings Page Object
 *
 * Represents the facility configuration and preferences page for managing
 * facility-level settings, general information, feature toggles, and
 * various module configurations.
 *
 * @extends BasePage
 */
export class FacilitySettingsPage extends BasePage {
  /** URL pattern for facility settings page */
  public static readonly URL_PATTERN = '**/FacilityPreferences**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/admin/facility-settings';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/FacilityPreferences|\/admin\/facility-settings/;
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * Facility Information page header label
   */
  get facilityInformationLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Facility Information' });
  }

  /**
   * Facility Setup section header
   */
  get facilitySetupLabel(): Locator {
    return this.page.locator('span').filter({ hasText: 'Facility Setup' });
  }

  // ============================================================================
  // General Information Locators
  // ============================================================================

  /**
   * Facility name text input
   */
  get facilityNameTextbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtAgencyName');
  }

  /**
   * NPI (National Provider Identifier) text input
   */
  get npiTextbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtNPI');
  }

  /**
   * Tax ID text input
   */
  get taxIdTextbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtTaxID');
  }

  /**
   * Address line 1 text input
   */
  get addressLine1Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtAddress1');
  }

  /**
   * Address line 2 text input
   */
  get addressLine2Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtAddress2');
  }

  /**
   * City text input
   */
  get cityTextbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtCity');
  }

  /**
   * State dropdown selector
   */
  get stateDropdown(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_ddlState');
  }

  /**
   * Zip code text input
   */
  get zipCodeTextbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtZipCode');
  }

  /**
   * Phone number part 1 (area code) text input
   */
  get phoneNumber1Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtPhone1');
  }

  /**
   * Phone number part 2 (prefix) text input
   */
  get phoneNumber2Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtPhone2');
  }

  /**
   * Phone number part 3 (line) text input
   */
  get phoneNumber3Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtPhone3');
  }

  /**
   * Fax number part 1 (area code) text input
   */
  get faxNumber1Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtFax1');
  }

  /**
   * Fax number part 2 (prefix) text input
   */
  get faxNumber2Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtFax2');
  }

  /**
   * Fax number part 3 (line) text input
   */
  get faxNumber3Textbox(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilityGeneralInformation_txtFax3');
  }

  // ============================================================================
  // Feature Toggle Locators - LOINC and Core Features
  // ============================================================================

  /**
   * Enable LOINC radio buttons container
   */
  get enableLoincRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_cgFacilitySetup_rbLoinc');
  }

  /**
   * Enable Direct Email radio buttons container
   */
  get enableDirectEmailRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl14_tdAnswerCell');
  }

  /**
   * Enable Patient Portal radio buttons container
   */
  get enablePatientPortalRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsLeft_ctrl0_tdAnswerCell');
  }

  /**
   * Clinical Reconciliation radio buttons container
   */
  get clinicalReconciliationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl12_tdAnswerCell');
  }

  /**
   * Clinical Summary radio buttons container
   */
  get clinicalSummaryRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl4_tdAnswerCell');
  }

  /**
   * Encryption Utility radio buttons container
   */
  get encryptionUtilityRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl9_tdAnswerCell');
  }

  /**
   * Facility ISO Number text box container
   */
  get facilityIsoNumberTextbox(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl6_tdAnswerCell input');
  }

  /**
   * Inbox Secure Messaging radio buttons container
   */
  get inboxSecureMessagingRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl17_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Patient Settings
  // ============================================================================

  /**
   * Patient Communication radio buttons container
   */
  get patientCommunicationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl1_cgFacilitySettings_lstFacilitySettingsRight_ctrl0_tdAnswerCell');
  }

  /**
   * Patient Ethnicity radio buttons container
   */
  get patientEthnicityRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl1_cgFacilitySettings_lstFacilitySettingsLeft_ctrl2_tdAnswerCell');
  }

  /**
   * Pharmacy Information radio buttons container
   */
  get pharmacyInformationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl1_cgFacilitySettings_lstFacilitySettingsLeft_ctrl13_tdAnswerCell');
  }

  /**
   * Referring Physician radio buttons container
   */
  get referringPhysicianRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl1_cgFacilitySettings_lstFacilitySettingsRight_ctrl10_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Electronic Signatures
  // ============================================================================

  /**
   * Electronic Signature radio buttons container
   */
  get electronicSignatureRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl5_cgFacilitySettings_lstFacilitySettingsLeft_ctrl0_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Alerts
  // ============================================================================

  /**
   * Alerts radio buttons container
   */
  get alertsRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl6_cgFacilitySettings_lstFacilitySettingsLeft_ctrl4_tdAnswerCell');
  }

  /**
   * Allergy Sulfanilamide Alert radio buttons container
   */
  get allergySulfanilamideAlertRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl6_cgFacilitySettings_lstFacilitySettingsLeft_ctrl0_tdAnswerCell');
  }

  /**
   * Diabetes A1C Combination Alert radio buttons container
   */
  get diabetesA1cAlertRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl6_cgFacilitySettings_lstFacilitySettingsLeft_ctrl1_tdAnswerCell');
  }

  /**
   * Lab Test Results Hemoglobin A1C Alert radio buttons container
   */
  get labTestA1cAlertRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl6_cgFacilitySettings_lstFacilitySettingsLeft_ctrl2_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Clinical Documents
  // ============================================================================

  /**
   * Physical Exam radio buttons container
   */
  get physicalExamRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsLeft_ctrl12_tdAnswerCell');
  }

  /**
   * Physician Orders radio buttons container
   */
  get physicianOrdersRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsLeft_ctrl13_tdAnswerCell');
  }

  /**
   * Problem List radio buttons container
   */
  get problemListRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsLeft_ctrl16_tdAnswerCell');
  }

  /**
   * Stand Alone Allergy List radio buttons container
   */
  get standAloneAllergyListRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsLeft_ctrl8_tdAnswerCell');
  }

  /**
   * Superbill radio buttons container
   */
  get superbillRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsLeft_ctrl22_tdAnswerCell');
  }

  /**
   * Immunizations radio buttons container
   */
  get immunizationsRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsRight_ctrl11_tdAnswerCell');
  }

  /**
   * Family History Document radio buttons container
   */
  get familyHistoryDocumentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsRight_ctrl17_tdAnswerCell');
  }

  /**
   * Family History Codification radio buttons container
   */
  get familyHistoryCodificationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsRight_ctrl18_tdAnswerCell');
  }

  /**
   * Social History Document radio buttons container
   */
  get socialHistoryDocumentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsRight_ctrl19_tdAnswerCell');
  }

  /**
   * Surgical History Document radio buttons container
   */
  get surgicalHistoryDocumentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl8_cgFacilitySettings_lstFacilitySettingsRight_ctrl21_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Medications
  // ============================================================================

  /**
   * Medications radio buttons container
   */
  get medicationsRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl9_cgFacilitySettings_lstFacilitySettingsLeft_ctrl0_tdAnswerCell');
  }

  /**
   * Drug Drug Interaction Module radio buttons container
   */
  get drugDrugInteractionRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl9_cgFacilitySettings_lstFacilitySettingsLeft_ctrl1_tdAnswerCell');
  }

  /**
   * Drug Allergy Interaction Module radio buttons container
   */
  get drugAllergyInteractionRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl9_cgFacilitySettings_lstFacilitySettingsLeft_ctrl2_tdAnswerCell');
  }

  /**
   * Drug Formulary Module radio buttons container
   */
  get drugFormularyRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl9_cgFacilitySettings_lstFacilitySettingsLeft_ctrl3_tdAnswerCell');
  }

  /**
   * E-Prescriptions radio buttons container
   */
  get ePrescriptionsRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl9_cgFacilitySettings_lstFacilitySettingsRight_ctrl2_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Assessments
  // ============================================================================

  /**
   * Fall Assessment radio buttons container
   */
  get fallAssessmentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl10_cgFacilitySettings_lstFacilitySettingsLeft_ctrl3_tdAnswerCell');
  }

  /**
   * Neuropathy Assessment radio buttons container
   */
  get neuropathyAssessmentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl10_cgFacilitySettings_lstFacilitySettingsRight_ctrl1_tdAnswerCell');
  }

  /**
   * Lower Extremity Assessment radio buttons container
   */
  get lowerExtremityAssessmentRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl11_cgFacilitySettings_lstFacilitySettingsLeft_ctrl2_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Education and Resources
  // ============================================================================

  /**
   * Education radio buttons container
   */
  get educationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl12_cgFacilitySettings_lstFacilitySettingsLeft_ctrl0_tdAnswerCell');
  }

  /**
   * Patient Specific Education Resources radio buttons container
   */
  get patientEducationResourcesRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl12_cgFacilitySettings_lstFacilitySettingsRight_ctrl0_tdAnswerCell');
  }

  /**
   * External Resource MedlinePlus radio buttons container
   */
  get medlinePlusRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl12_cgFacilitySettings_lstFacilitySettingsRight_ctrl1_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Discharge and Plan of Care
  // ============================================================================

  /**
   * Discharge Information radio buttons container
   */
  get dischargeInformationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl13_cgFacilitySettings_lstFacilitySettingsLeft_ctrl2_tdAnswerCell');
  }

  /**
   * Vital Signs radio buttons container
   */
  get vitalSignsRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl13_cgFacilitySettings_lstFacilitySettingsLeft_ctrl3_tdAnswerCell');
  }

  /**
   * Vital Signs Inhaled Oxygen Concentration radio buttons container
   */
  get vitalSignsOxygenRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl13_cgFacilitySettings_lstFacilitySettingsRight_ctrl9_tdAnswerCell');
  }

  /**
   * Plan of Care Codification radio buttons container
   */
  get planOfCareCodificationRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl13_cgFacilitySettings_lstFacilitySettingsRight_ctrl2_tdAnswerCell');
  }

  // ============================================================================
  // Feature Toggle Locators - Reporting and Compliance
  // ============================================================================

  /**
   * Patient Access Log radio buttons container
   */
  get patientAccessLogRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl27_cgFacilitySettings_lstFacilitySettingsRight_ctrl5_tdAnswerCell');
  }

  /**
   * Meaningful Use Interfaces radio buttons container
   */
  get meaningfulUseInterfacesRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl34_cgFacilitySettings_lstFacilitySettingsLeft_ctrl7_tdAnswerCell');
  }

  /**
   * Physician TIN radio buttons container
   */
  get physicianTinRadioButtons(): Locator {
    return this.page.locator('#ctl00_Content_lstFacilitySettings_ctrl0_cgFacilitySettings_lstFacilitySettingsRight_ctrl15_tdAnswerCell');
  }

  // ============================================================================
  // Billing Settings Locators
  // ============================================================================

  /**
   * Statement Batches Destination dropdown
   */
  get statementBatchesDestinationDropdown(): Locator {
    return this.page.locator("//span[contains(text(),'Statement Batches Destination:')]/../../td/select");
  }

  /**
   * Component of Care Label textbox
   */
  get componentOfCareTextbox(): Locator {
    return this.page.locator('input[name="Setting|271|ComponentOfCareLabel|Text"]');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Submit/Save button
   */
  get submitButton(): Locator {
    return this.page.locator('#ctl00_Content_btnSubmit');
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('#btnCancel');
  }

  /**
   * Generic Yes radio button for settings
   */
  get yesRadioButton(): Locator {
    return this.page.locator("input[type='radio'][value*='Yes']").first();
  }

  /**
   * Generic No radio button for settings
   */
  get noRadioButton(): Locator {
    return this.page.locator("input[type='radio'][value*='No']").first();
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the facility settings page
   */
  async navigateToFacilitySettings(): Promise<void> {
    await this.goto(FacilitySettingsPage.PATH);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the facility settings page is loaded
   * @returns True if the page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const facilityInfoVisible = await this.isVisible(this.facilityInformationLabel);
      const loincVisible = await this.isVisible(this.enableLoincRadioButtons);
      const directEmailVisible = await this.isVisible(this.enableDirectEmailRadioButtons);
      return facilityInfoVisible && loincVisible && directEmailVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for facility settings page to load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.facilityInformationLabel);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // General Information Methods
  // ============================================================================

  /**
   * Fill in the facility general information
   * @param facilityInfo - Object containing facility information
   */
  async fillFacilityGeneralInfo(facilityInfo: {
    name?: string;
    npi?: string;
    taxId?: string;
    addressLine1?: string;
    addressLine2?: string;
    city?: string;
    state?: string;
    zipCode?: string;
  }): Promise<void> {
    if (facilityInfo.name) {
      await this.fillInput(this.facilityNameTextbox, facilityInfo.name);
    }
    if (facilityInfo.npi) {
      await this.fillInput(this.npiTextbox, facilityInfo.npi);
    }
    if (facilityInfo.taxId) {
      await this.fillInput(this.taxIdTextbox, facilityInfo.taxId);
    }
    if (facilityInfo.addressLine1) {
      await this.fillInput(this.addressLine1Textbox, facilityInfo.addressLine1);
    }
    if (facilityInfo.addressLine2) {
      await this.fillInput(this.addressLine2Textbox, facilityInfo.addressLine2);
    }
    if (facilityInfo.city) {
      await this.fillInput(this.cityTextbox, facilityInfo.city);
    }
    if (facilityInfo.state) {
      await this.stateDropdown.selectOption({ label: facilityInfo.state });
    }
    if (facilityInfo.zipCode) {
      await this.fillInput(this.zipCodeTextbox, facilityInfo.zipCode);
    }
  }

  /**
   * Fill in the facility phone number
   * @param areaCode - The area code
   * @param prefix - The prefix
   * @param line - The line number
   */
  async fillPhoneNumber(areaCode: string, prefix: string, line: string): Promise<void> {
    await this.fillInput(this.phoneNumber1Textbox, areaCode);
    await this.fillInput(this.phoneNumber2Textbox, prefix);
    await this.fillInput(this.phoneNumber3Textbox, line);
  }

  /**
   * Fill in the facility fax number
   * @param areaCode - The area code
   * @param prefix - The prefix
   * @param line - The line number
   */
  async fillFaxNumber(areaCode: string, prefix: string, line: string): Promise<void> {
    await this.fillInput(this.faxNumber1Textbox, areaCode);
    await this.fillInput(this.faxNumber2Textbox, prefix);
    await this.fillInput(this.faxNumber3Textbox, line);
  }

  /**
   * Get the current facility name
   * @returns The facility name
   */
  async getFacilityName(): Promise<string> {
    return await this.facilityNameTextbox.inputValue();
  }

  // ============================================================================
  // Feature Toggle Methods
  // ============================================================================

  /**
   * Set a feature toggle by selecting Yes or No radio button within a container
   * @param settingContainer - The locator for the setting container
   * @param enabled - True to enable (Yes), false to disable (No)
   */
  async setFeatureToggle(settingContainer: Locator, enabled: boolean): Promise<void> {
    const radioValue = enabled ? 'Yes' : 'No';
    const radioButton = settingContainer.locator(`input[type="radio"][value*="${radioValue}"]`);
    await this.clickElement(radioButton);
  }

  /**
   * Get the current state of a feature toggle
   * @param settingContainer - The locator for the setting container
   * @returns True if enabled (Yes selected), false otherwise
   */
  async getFeatureToggleState(settingContainer: Locator): Promise<boolean> {
    const yesRadio = settingContainer.locator('input[type="radio"][value*="Yes"]');
    return await yesRadio.isChecked();
  }

  /**
   * Enable LOINC feature
   */
  async enableLoinc(): Promise<void> {
    await this.setFeatureToggle(this.enableLoincRadioButtons, true);
  }

  /**
   * Disable LOINC feature
   */
  async disableLoinc(): Promise<void> {
    await this.setFeatureToggle(this.enableLoincRadioButtons, false);
  }

  /**
   * Enable Direct Email feature
   */
  async enableDirectEmail(): Promise<void> {
    await this.setFeatureToggle(this.enableDirectEmailRadioButtons, true);
  }

  /**
   * Enable Patient Portal feature
   */
  async enablePatientPortal(): Promise<void> {
    await this.setFeatureToggle(this.enablePatientPortalRadioButtons, true);
  }

  /**
   * Enable Medications feature
   */
  async enableMedications(): Promise<void> {
    await this.setFeatureToggle(this.medicationsRadioButtons, true);
  }

  /**
   * Enable E-Prescriptions feature
   */
  async enableEPrescriptions(): Promise<void> {
    await this.setFeatureToggle(this.ePrescriptionsRadioButtons, true);
  }

  /**
   * Enable Electronic Signature feature
   */
  async enableElectronicSignature(): Promise<void> {
    await this.setFeatureToggle(this.electronicSignatureRadioButtons, true);
  }

  // ============================================================================
  // Billing Settings Methods
  // ============================================================================

  /**
   * Select statement batches destination
   * @param destination - The destination option to select
   */
  async selectStatementBatchesDestination(destination: string): Promise<void> {
    await this.statementBatchesDestinationDropdown.selectOption({ label: destination });
  }

  /**
   * Set the component of care label
   * @param label - The label text
   */
  async setComponentOfCareLabel(label: string): Promise<void> {
    await this.fillInput(this.componentOfCareTextbox, label);
  }

  // ============================================================================
  // Form Action Methods
  // ============================================================================

  /**
   * Submit the facility settings form
   */
  async submitForm(): Promise<void> {
    await this.clickElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel and discard changes
   */
  async cancelForm(): Promise<void> {
    await this.clickElement(this.cancelButton);
    await this.waitForNavigation();
  }

  /**
   * Save all facility settings
   */
  async saveSettings(): Promise<void> {
    await this.submitForm();
  }
}
