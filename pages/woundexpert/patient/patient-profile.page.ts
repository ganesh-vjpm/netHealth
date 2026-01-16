/**
 * @file patient-profile.page.ts
 * @description Patient Profile Page Object for WoundExpert application.
 * Handles patient profile view including summary information, treatment cycles,
 * clinical preferences, and patient panel display.
 *
 * @source Vue Components:
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Pages\PatientDashboard\PatientDashboard.vue
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Modules\PatientDashboard\PatientPanel\PatientPanelViewModel.ts
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Components\Panels\PatientPanel\PatientPanel.vue
 *
 * @source Selenium Legacy:
 *   - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\PatientProfilePageObjects.cs
 *
 * @module pages/woundexpert/patient
 */

import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Interface representing patient profile summary data
 */
export interface PatientProfileSummary {
  patientName?: string;
  dateOfBirth?: string;
  age?: number;
  gender?: string;
  accountNumber?: string;
  medicalRecordNumber?: string;
  primaryTherapist?: string;
  admissionDate?: string;
  componentOfCare?: string;
}

/**
 * Interface for self care and functional mobility options
 */
export type MobilityStatus = 'Independent' | 'With Assistance' | 'Dependent' | 'Unable';

/**
 * Interface for hand dominance
 */
export type HandDominance = 'Right' | 'Left' | 'Ambidextrous';

/**
 * Patient Profile Page Object
 *
 * Provides methods for viewing and interacting with patient profile information,
 * including patient panel, clinical preferences, reason for referral,
 * and communication preferences.
 *
 * @extends BasePage
 *
 * @example
 * ```typescript
 * const profilePage = new PatientProfilePage(page);
 * await profilePage.navigateToPatientProfile('patient-123');
 * const summary = await profilePage.getProfileSummary();
 * console.log(`Patient: ${summary.patientName}, Age: ${summary.age}`);
 * ```
 */
export class PatientProfilePage extends BasePage {
  /** URL pattern for patient profile page */
  public static readonly URL_PATTERN = /\/patientDashboard\/[^/]+(?:\/profile)?$|\/patient\/[^/]+\/profile/;

  /** Partial URL path template for navigation */
  public static readonly PATH_TEMPLATE = '/patientDashboard/{patientId}';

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
    return PatientProfilePage.URL_PATTERN;
  }

  /**
   * Verifies that the page is fully loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      const panelVisible = await this.isVisible(this.patientPanel);
      return panelVisible;
    } catch {
      return false;
    }
  }

  // ============================================================================
  // Patient Panel Locators
  // ============================================================================

  /**
   * Patient panel container
   */
  get patientPanel(): Locator {
    return this.page.locator('.patient-panel, .left-panel, [data-bind*="patientPanel"]');
  }

  /**
   * Patient panel collapse/expand arrow
   */
  get panelCollapseArrow(): Locator {
    return this.page.locator('.collapse-arrow i, a.collapse-arrow');
  }

  /**
   * Patient name display in panel
   */
  get patientNameDisplay(): Locator {
    return this.page.locator('.patient-name, [data-bind*="patientName"]');
  }

  /**
   * Patient age display
   */
  get patientAgeDisplay(): Locator {
    return this.page.locator('.patient-age, [data-bind*="age"]');
  }

  /**
   * Patient date of birth display
   */
  get patientDobDisplay(): Locator {
    return this.page.locator('.patient-dob, [data-bind*="dob"], [data-bind*="dateOfBirth"]');
  }

  /**
   * Patient gender display
   */
  get patientGenderDisplay(): Locator {
    return this.page.locator('.patient-gender, [data-bind*="gender"]');
  }

  /**
   * Account number display
   */
  get accountNumberDisplay(): Locator {
    return this.page.locator("//label[text()='A/C #:']/../following-sibling::div/label, .account-number");
  }

  /**
   * Medical record number display
   */
  get medicalRecordNumberDisplay(): Locator {
    return this.page.locator('.mrn, [data-bind*="mrn"], [data-bind*="medicalRecordNumber"]');
  }

  // ============================================================================
  // Alert Indicators
  // ============================================================================

  /**
   * DNR (Do Not Resuscitate) alert indicator
   */
  get dnrAlert(): Locator {
    return this.page.locator('.dnrAlert');
  }

  /**
   * No Known Allergies (NKA) indicator
   */
  get nkaIndicator(): Locator {
    return this.page.locator('.nka, .noKnownAllergies').filter({ hasText: 'NKA' });
  }

  /**
   * Allergy alert icon
   */
  get allergyAlert(): Locator {
    return this.page.locator('.allergyAlert, img[src*="allergy"]');
  }

  /**
   * Procedure tracking alert
   */
  get procedureTrackingAlert(): Locator {
    return this.page.locator('.procedureTrackingAlert, i.fa-bell');
  }

  /**
   * Payment overdue alert
   */
  get paymentOverdueAlert(): Locator {
    return this.page.locator("span:has(i.fa-warning)").filter({ hasText: 'Overdue Balance' });
  }

  // ============================================================================
  // Patient Profile Document Locators
  // ============================================================================

  /**
   * Patient Profile heading
   */
  get patientProfileHeading(): Locator {
    return this.page.locator('h3').filter({ hasText: 'Patient Profile' });
  }

  /**
   * Reason for referral section
   */
  get reasonForReferralSection(): Locator {
    return this.page.locator('.reason-for-referral, [data-bind*="reasonForReferral"]');
  }

  /**
   * Reason for referral add link
   */
  get reasonForReferralAddLink(): Locator {
    return this.page.locator('#reasonForReferralLink, a').filter({ hasText: /Add.*Reason/i });
  }

  /**
   * Reason for referral text display
   */
  get reasonForReferralText(): Locator {
    return this.page.locator('#reasonForReferralText_0, .reason-for-referral-text');
  }

  /**
   * Reason for referral modal
   */
  get reasonForReferralModal(): Locator {
    return this.page.locator('#reasonForReferralModal, .modal').filter({ hasText: /Reason.*Referral/i });
  }

  /**
   * Reason for referral modal heading
   */
  get reasonForReferralModalHeading(): Locator {
    return this.page.locator('h2').filter({ hasText: /SELECT REASON FOR REFERRAL/i });
  }

  /**
   * Reason for referral modal save button
   */
  get reasonForReferralModalSaveButton(): Locator {
    return this.page.locator('#reasonForReferralModal button, .modal button').filter({ hasText: 'Save' });
  }

  // ============================================================================
  // Language Preferences Locators
  // ============================================================================

  /**
   * Preferred spoken language select
   */
  get preferredSpokenLanguageSelect(): Locator {
    return this.page.locator('#preferredLanguage1');
  }

  /**
   * Preferred spoken language display (viewer)
   */
  get preferredSpokenLanguageViewer(): Locator {
    return this.page.locator('#ctl03_lblPrefSpokenLang, .preferred-spoken-language');
  }

  /**
   * Preferred written language select
   */
  get preferredWrittenLanguageSelect(): Locator {
    return this.page.locator('#preferredLanguage2');
  }

  /**
   * Preferred written language display (viewer)
   */
  get preferredWrittenLanguageViewer(): Locator {
    return this.page.locator('#ctl03_lblPrefWrittenLang, .preferred-written-language');
  }

  /**
   * Preferred health care discussions language select
   */
  get preferredDiscussionsLanguageSelect(): Locator {
    return this.page.locator('#preferredLanguage3');
  }

  /**
   * Preferred discussions language display (viewer)
   */
  get preferredDiscussionsLanguageViewer(): Locator {
    return this.page.locator('#ctl03_lblPrefHealthCareLang, .preferred-discussions-language');
  }

  // ============================================================================
  // Self Care and Mobility Locators
  // ============================================================================

  /**
   * Self care - Independent radio button
   */
  get selfCareIndependentRadio(): Locator {
    return this.page.locator('#selfCare1');
  }

  /**
   * Self care - With Assistance radio button
   */
  get selfCareWithAssistanceRadio(): Locator {
    return this.page.locator('#selfCare2');
  }

  /**
   * Self care display (viewer)
   */
  get selfCareViewer(): Locator {
    return this.page.locator('#ctl03_lblSelfCare, .self-care-status');
  }

  /**
   * Functional mobility - Independent radio button
   */
  get functionalMobilityIndependentRadio(): Locator {
    return this.page.locator('#functionalMobility1');
  }

  /**
   * Functional mobility - With Assistance radio button
   */
  get functionalMobilityWithAssistanceRadio(): Locator {
    return this.page.locator('#functionalMobility2');
  }

  /**
   * Functional mobility display (viewer)
   */
  get functionalMobilityViewer(): Locator {
    return this.page.locator('#ctl03_lblFunctionalMobility, .functional-mobility-status');
  }

  /**
   * Hand dominance radio button (right)
   */
  get handDominanceRightRadio(): Locator {
    return this.page.locator('#handDominance1');
  }

  /**
   * Hand dominance display (viewer)
   */
  get handDominanceViewer(): Locator {
    return this.page.locator('#ctl03_lblHandDominance, .hand-dominance');
  }

  /**
   * Barriers to learning text area
   */
  get barriersToLearningTextArea(): Locator {
    return this.page.locator('#barriersToLearning');
  }

  /**
   * Barriers to learning display (viewer)
   */
  get barriersToLearningViewer(): Locator {
    return this.page.locator('#ctl03_lblBarriersComments, .barriers-to-learning');
  }

  // ============================================================================
  // Action Buttons
  // ============================================================================

  /**
   * Start visit button
   */
  get startVisitButton(): Locator {
    return this.page.locator('input[value*="Start Visit"], button').filter({ hasText: /Start Visit|Start Encounter/i });
  }

  /**
   * Create visit button
   */
  get createVisitButton(): Locator {
    return this.page.locator('input[value*="Create Visit"], button').filter({ hasText: 'Create Visit' });
  }

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.getByRole('button', { name: 'Save' });
  }

  /**
   * Edit button
   */
  get editButton(): Locator {
    return this.page.getByRole('button', { name: 'Edit' });
  }

  // ============================================================================
  // Treatment Cycle Locators
  // ============================================================================

  /**
   * Treatment cycles widget
   */
  get treatmentCyclesWidget(): Locator {
    return this.page.locator('.widget, .treatment-cycles').filter({ hasText: 'Treatment Cycles' });
  }

  /**
   * Treatment cycles "more" link
   */
  get treatmentCyclesMoreLink(): Locator {
    return this.page.locator("//span[.='Treatment Cycles']/../a, .treatment-cycles a").filter({ hasText: 'more' });
  }

  /**
   * Component of care label text
   */
  get componentOfCareText(): Locator {
    return this.page.locator("//div[text()='component of care label:']/following-sibling::div, .component-of-care");
  }

  // ============================================================================
  // Digital Intake / Portal Locators
  // ============================================================================

  /**
   * Digital intake link
   */
  get digitalIntakeLink(): Locator {
    return this.page.locator('.patient-digital-intake-link, a').filter({ hasText: /Digital Intake/i });
  }

  /**
   * Patient portal enrollment status
   */
  get patientPortalStatus(): Locator {
    return this.page.locator('.patient-portal-status, [data-bind*="portalStatus"]');
  }

  /**
   * Request messaging invite button
   */
  get requestMessagingInviteButton(): Locator {
    return this.page.getByRole('button', { name: /Request.*Messaging|Send.*Invite/i });
  }

  /**
   * Request digital intake button
   */
  get requestDigitalIntakeButton(): Locator {
    return this.page.getByRole('button', { name: /Request.*Digital.*Intake/i });
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to patient profile page
   * @param patientId - The patient ID
   */
  async navigateToPatientProfile(patientId: string): Promise<void> {
    const path = PatientProfilePage.PATH_TEMPLATE.replace('{patientId}', patientId);
    await this.goto(path);
    await this.waitForPageLoad();
  }

  /**
   * Toggle patient panel collapse state
   */
  async togglePatientPanel(): Promise<void> {
    await this.clickElement(this.panelCollapseArrow);
    await this.waitForDOMStable();
  }

  // ============================================================================
  // Getter Methods
  // ============================================================================

  /**
   * Get patient profile summary information
   * @returns Patient profile summary data
   */
  async getProfileSummary(): Promise<PatientProfileSummary> {
    const summary: PatientProfileSummary = {};

    if (await this.isVisible(this.patientNameDisplay)) {
      summary.patientName = await this.getTextContent(this.patientNameDisplay);
    }

    if (await this.isVisible(this.patientDobDisplay)) {
      summary.dateOfBirth = await this.getTextContent(this.patientDobDisplay);
    }

    if (await this.isVisible(this.patientAgeDisplay)) {
      const ageText = await this.getTextContent(this.patientAgeDisplay);
      const ageMatch = ageText.match(/\d+/);
      if (ageMatch) {
        summary.age = parseInt(ageMatch[0], 10);
      }
    }

    if (await this.isVisible(this.accountNumberDisplay)) {
      summary.accountNumber = await this.getTextContent(this.accountNumberDisplay);
    }

    return summary;
  }

  /**
   * Get self care status from viewer
   * @returns Self care status text
   */
  async getSelfCareStatus(): Promise<string> {
    return await this.getTextContent(this.selfCareViewer);
  }

  /**
   * Get functional mobility status from viewer
   * @returns Functional mobility status text
   */
  async getFunctionalMobilityStatus(): Promise<string> {
    return await this.getTextContent(this.functionalMobilityViewer);
  }

  /**
   * Get hand dominance from viewer
   * @returns Hand dominance text
   */
  async getHandDominance(): Promise<string> {
    return await this.getTextContent(this.handDominanceViewer);
  }

  /**
   * Get reason for referral text
   * @returns Reason for referral
   */
  async getReasonForReferral(): Promise<string> {
    return await this.getTextContent(this.reasonForReferralText);
  }

  /**
   * Get barriers to learning text
   * @returns Barriers to learning comments
   */
  async getBarriersToLearning(): Promise<string> {
    return await this.getTextContent(this.barriersToLearningViewer);
  }

  // ============================================================================
  // Action Methods
  // ============================================================================

  /**
   * Click start visit button
   */
  async clickStartVisit(): Promise<void> {
    await this.clickElement(this.startVisitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Click create visit button
   */
  async clickCreateVisit(): Promise<void> {
    await this.clickElement(this.createVisitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Add reason for referral
   * @param reason - The reason for referral to add
   */
  async addReasonForReferral(reason: string): Promise<void> {
    await this.clickElement(this.reasonForReferralAddLink);
    await this.waitForElement(this.reasonForReferralModalHeading);

    // Select the reason in the modal
    const reasonCheckbox = this.page.locator(`input[type="checkbox"]`).filter({ hasText: reason });
    if (await reasonCheckbox.isVisible()) {
      await reasonCheckbox.check();
    }

    await this.clickElement(this.reasonForReferralModalSaveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set self care status
   * @param status - The self care status to set
   */
  async setSelfCareStatus(status: 'Independent' | 'With Assistance'): Promise<void> {
    if (status === 'Independent') {
      await this.selfCareIndependentRadio.check();
    } else {
      await this.selfCareWithAssistanceRadio.check();
    }
  }

  /**
   * Set functional mobility status
   * @param status - The functional mobility status to set
   */
  async setFunctionalMobilityStatus(status: 'Independent' | 'With Assistance'): Promise<void> {
    if (status === 'Independent') {
      await this.functionalMobilityIndependentRadio.check();
    } else {
      await this.functionalMobilityWithAssistanceRadio.check();
    }
  }

  /**
   * Set hand dominance
   */
  async setHandDominanceRight(): Promise<void> {
    await this.handDominanceRightRadio.check();
  }

  /**
   * Set barriers to learning text
   * @param text - The barriers to learning text
   */
  async setBarriersToLearning(text: string): Promise<void> {
    await this.fillInput(this.barriersToLearningTextArea, text);
  }

  /**
   * Save profile changes
   */
  async saveProfile(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Request digital intake for patient
   */
  async requestDigitalIntake(): Promise<void> {
    await this.clickElement(this.requestDigitalIntakeButton);
    // Wait for confirmation modal
    const confirmButton = this.page.getByRole('button', { name: 'Yes' });
    if (await this.isVisible(confirmButton)) {
      await confirmButton.click();
    }
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Alert Check Methods
  // ============================================================================

  /**
   * Check if DNR alert is displayed
   * @returns True if DNR alert is visible
   */
  async hasDnrAlert(): Promise<boolean> {
    return await this.isVisible(this.dnrAlert);
  }

  /**
   * Check if allergy alert is displayed
   * @returns True if allergy alert is visible
   */
  async hasAllergyAlert(): Promise<boolean> {
    return await this.isVisible(this.allergyAlert);
  }

  /**
   * Check if NKA (No Known Allergies) is displayed
   * @returns True if NKA indicator is visible
   */
  async hasNoKnownAllergies(): Promise<boolean> {
    return await this.isVisible(this.nkaIndicator);
  }

  /**
   * Check if payment overdue alert is displayed
   * @returns True if payment alert is visible
   */
  async hasPaymentOverdueAlert(): Promise<boolean> {
    return await this.isVisible(this.paymentOverdueAlert);
  }

  /**
   * Check if panel is collapsed
   * @returns True if patient panel is collapsed
   */
  async isPanelCollapsed(): Promise<boolean> {
    const panelClass = await this.patientPanel.getAttribute('class');
    return panelClass?.includes('collapsed') ?? false;
  }

  // ============================================================================
  // Assertion Methods
  // ============================================================================

  /**
   * Assert patient profile is loaded correctly
   */
  async expectProfileLoaded(): Promise<void> {
    await expect(this.patientPanel).toBeVisible();
  }

  /**
   * Assert patient name matches expected
   * @param expectedName - Expected patient name
   */
  async expectPatientName(expectedName: string): Promise<void> {
    await expect(this.patientNameDisplay).toContainText(expectedName);
  }

  /**
   * Assert reason for referral matches expected
   * @param expectedReason - Expected reason for referral
   */
  async expectReasonForReferral(expectedReason: string): Promise<void> {
    await expect(this.reasonForReferralText).toContainText(expectedReason);
  }
}
