/**
 * @file patient-demographics.page.ts
 * @description Patient Demographics Page Object for WoundExpert application.
 * Handles patient demographic information forms including personal details,
 * contact information, address, emergency contacts, and demographic identifiers.
 *
 * @source Vue Components:
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Modules\PatientDashboard\ReviewDemographicsChanges\ReviewDemographicsChanges.vue
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Services\PatientDemographicsService.ts
 *   - c:\git\xfit\NetHealth.EHR.Web\App\Modules\PatientDashboard\PatientPanel\PatientPanelViewModel.ts
 *
 * @source Selenium Legacy:
 *   - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\PatientProfilePageObjects.cs
 *
 * @module pages/woundexpert/patient
 */

import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Interface representing patient demographic data
 */
export interface PatientDemographicData {
  firstName?: string;
  lastName?: string;
  middleName?: string;
  suffix?: string;
  dateOfBirth?: string;
  gender?: 'M' | 'F' | 'U';
  socialSecurityNumber?: string;
  medicalRecordNumber?: string;
  emailAddress?: string;
  primaryPhone?: string;
  secondaryPhone?: string;
  address?: {
    line1?: string;
    line2?: string;
    city?: string;
    state?: string;
    zipCode?: string;
    county?: string;
  };
  emergencyContact?: {
    firstName?: string;
    lastName?: string;
    relationship?: string;
    phone?: string;
    isGuardian?: boolean;
    isGuardianAdLitem?: boolean;
  };
  ethnicity?: string;
  race?: string;
  genderIdentification?: string;
  sexualOrientation?: string;
  preferredLanguage?: string;
}

/**
 * Patient Demographics Page Object
 *
 * Provides methods for interacting with patient demographic forms,
 * including personal information, contact details, address management,
 * and emergency contact information.
 *
 * @extends BasePage
 *
 * @example
 * ```typescript
 * const demographicsPage = new PatientDemographicsPage(page);
 * await demographicsPage.navigateToPatientDemographics('patient-123');
 * await demographicsPage.fillPersonalInformation({
 *   firstName: 'John',
 *   lastName: 'Doe',
 *   dateOfBirth: '01/15/1980'
 * });
 * await demographicsPage.saveChanges();
 * ```
 */
export class PatientDemographicsPage extends BasePage {
  /** URL pattern for patient demographics page */
  public static readonly URL_PATTERN = /\/patientDashboard\/[^/]+\/demographics|\/patient\/[^/]+\/demographics/;

  /** Partial URL path template for navigation */
  public static readonly PATH_TEMPLATE = '/patientDashboard/{patientId}/demographics';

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
    return PatientDemographicsPage.URL_PATTERN;
  }

  /**
   * Verifies that the page is fully loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      const headerVisible = await this.isVisible(this.pageHeader);
      const formVisible = await this.isVisible(this.demographicsForm);
      return headerVisible || formVisible;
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
    return this.page.locator('h2, h3').filter({ hasText: /Demographics|Patient Information/i });
  }

  /**
   * Demographics form container
   */
  get demographicsForm(): Locator {
    return this.page.locator('form[id*="demographics"], .demographics-form, .patient-demographics');
  }

  /**
   * Save button for demographics form
   */
  get saveButton(): Locator {
    return this.page.getByRole('button', { name: /Save/i });
  }

  /**
   * Cancel button for demographics form
   */
  get cancelButton(): Locator {
    return this.page.getByRole('button', { name: /Cancel/i });
  }

  // ============================================================================
  // Tab Navigation Locators
  // ============================================================================

  /**
   * Identification Information tab
   */
  get identificationTab(): Locator {
    return this.page.getByRole('tab', { name: /Identification|Personal/i });
  }

  /**
   * Contact Information tab
   */
  get contactInformationTab(): Locator {
    return this.page.getByRole('tab', { name: /Contact/i });
  }

  /**
   * Admission Information tab
   */
  get admissionInformationTab(): Locator {
    return this.page.getByRole('tab', { name: /Admission/i });
  }

  /**
   * Care Providers tab
   */
  get careProvidersTab(): Locator {
    return this.page.getByRole('tab', { name: /Care Providers/i });
  }

  // ============================================================================
  // Personal Information Locators
  // ============================================================================

  /**
   * First name input field
   */
  get firstNameInput(): Locator {
    return this.page.locator('#firstName, [name="firstName"], input[id*="firstName"]');
  }

  /**
   * Last name input field
   */
  get lastNameInput(): Locator {
    return this.page.locator('#lastName, [name="lastName"], input[id*="lastName"]');
  }

  /**
   * Middle name input field
   */
  get middleNameInput(): Locator {
    return this.page.locator('#middleName, [name="middleName"], input[id*="middleName"]');
  }

  /**
   * Suffix input field
   */
  get suffixInput(): Locator {
    return this.page.locator('#suffix, [name="suffix"], input[id*="suffix"]');
  }

  /**
   * Date of birth input field
   */
  get dateOfBirthInput(): Locator {
    return this.page.locator('#dateOfBirth, [name="dateOfBirth"], input[id*="dob"]');
  }

  /**
   * Gender/Sex dropdown
   */
  get genderSelect(): Locator {
    return this.page.locator('#gender, #sex, [name="gender"], select[id*="gender"]');
  }

  /**
   * Social Security Number input field
   */
  get ssnInput(): Locator {
    return this.page.locator('#ssn, [name="ssn"], input[id*="ssn"], input[id*="socialSecurity"]');
  }

  /**
   * Medical Record Number (MRN) input field
   */
  get mrnInput(): Locator {
    return this.page.locator('#mrn, [name="mrn"], input[id*="mrn"], input[id*="medicalRecordNumber"]');
  }

  // ============================================================================
  // Contact Information Locators
  // ============================================================================

  /**
   * Primary phone number input field
   */
  get primaryPhoneInput(): Locator {
    return this.page.locator('#primaryPhone, #phone, [name="phone"], input[id*="phone"]:not([id*="secondary"])');
  }

  /**
   * Secondary phone number input field
   */
  get secondaryPhoneInput(): Locator {
    return this.page.locator('#secondaryPhone, [name="secondaryPhone"], input[id*="secondaryPhone"]');
  }

  /**
   * Email address input field
   */
  get emailInput(): Locator {
    return this.page.locator('#email, [name="email"], input[type="email"], input[id*="email"]');
  }

  // ============================================================================
  // Address Locators
  // ============================================================================

  /**
   * Address line 1 input field
   */
  get addressLine1Input(): Locator {
    return this.page.locator('#address1, #addressLine1, [name="addressLine1"], input[id*="address"][id*="1"]');
  }

  /**
   * Address line 2 input field
   */
  get addressLine2Input(): Locator {
    return this.page.locator('#address2, #addressLine2, [name="addressLine2"], input[id*="address"][id*="2"]');
  }

  /**
   * City input field
   */
  get cityInput(): Locator {
    return this.page.locator('#city, [name="city"], input[id*="city"]');
  }

  /**
   * State dropdown
   */
  get stateSelect(): Locator {
    return this.page.locator('#state, [name="state"], select[id*="state"]');
  }

  /**
   * Zip code input field
   */
  get zipCodeInput(): Locator {
    return this.page.locator('#zipCode, #zip, [name="zipCode"], input[id*="zip"]');
  }

  /**
   * County input field
   */
  get countyInput(): Locator {
    return this.page.locator('#county, [name="county"], input[id*="county"]');
  }

  // ============================================================================
  // Emergency Contact Locators
  // ============================================================================

  /**
   * Emergency contact section header
   */
  get emergencyContactSection(): Locator {
    return this.page.locator('h4, h5, .section-header').filter({ hasText: /Emergency Contact/i });
  }

  /**
   * Emergency contact first name input
   */
  get emergencyContactFirstNameInput(): Locator {
    return this.page.locator('#emergencyContactFirstName, input[id*="emergencyContact"][id*="firstName"]');
  }

  /**
   * Emergency contact last name input
   */
  get emergencyContactLastNameInput(): Locator {
    return this.page.locator('#emergencyContactLastName, input[id*="emergencyContact"][id*="lastName"]');
  }

  /**
   * Emergency contact relationship dropdown
   */
  get emergencyContactRelationshipSelect(): Locator {
    return this.page.locator('#emergencyContactRelationship, select[id*="emergencyContact"][id*="relationship"]');
  }

  /**
   * Emergency contact phone input
   */
  get emergencyContactPhoneInput(): Locator {
    return this.page.locator('#emergencyContactPhone, input[id*="emergencyContact"][id*="phone"]');
  }

  /**
   * Emergency contact guardian checkbox
   */
  get emergencyContactGuardianCheckbox(): Locator {
    return this.page.locator('#emergencyContactGuardian, input[id*="guardian"]:not([id*="adLitem"])');
  }

  /**
   * Emergency contact guardian ad litem checkbox
   */
  get emergencyContactGuardianAdLitemCheckbox(): Locator {
    return this.page.locator('#emergencyContactGuardianAdLitem, input[id*="guardianAdLitem"]');
  }

  // ============================================================================
  // Demographic Identifiers Locators
  // ============================================================================

  /**
   * Ethnicity dropdown/select
   */
  get ethnicitySelect(): Locator {
    return this.page.locator('#ethnicity, [name="ethnicity"], .ethnicity-select');
  }

  /**
   * Race dropdown/select
   */
  get raceSelect(): Locator {
    return this.page.locator('#race, [name="race"], .race-select');
  }

  /**
   * Gender identification dropdown
   */
  get genderIdentificationSelect(): Locator {
    return this.page.locator('#genderIdentification, [name="genderIdentification"]');
  }

  /**
   * Sexual orientation dropdown
   */
  get sexualOrientationSelect(): Locator {
    return this.page.locator('#sexualOrientation, [name="sexualOrientation"]');
  }

  /**
   * Preferred spoken language dropdown
   */
  get preferredSpokenLanguageSelect(): Locator {
    return this.page.locator('#preferredLanguage1, [name="preferredSpokenLanguage"]');
  }

  /**
   * Preferred written language dropdown
   */
  get preferredWrittenLanguageSelect(): Locator {
    return this.page.locator('#preferredLanguage2, [name="preferredWrittenLanguage"]');
  }

  // ============================================================================
  // Digital Intake / Change Request Locators
  // ============================================================================

  /**
   * Digital intake change request alert
   */
  get digitalIntakeAlert(): Locator {
    return this.page.locator('.digital-intake-alert, .patient-intake-icon');
  }

  /**
   * Review demographics changes link
   */
  get reviewDemographicsChangesLink(): Locator {
    return this.page.locator('a').filter({ hasText: /Review Demographics|Digital Intake/i });
  }

  /**
   * Accept all changes checkbox
   */
  get acceptAllChangesCheckbox(): Locator {
    return this.page.locator('#acceptAll, input[id*="acceptAll"]');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to patient demographics page
   * @param patientId - The patient ID
   */
  async navigateToPatientDemographics(patientId: string): Promise<void> {
    const path = PatientDemographicsPage.PATH_TEMPLATE.replace('{patientId}', patientId);
    await this.goto(path);
    await this.waitForPageLoad();
  }

  /**
   * Navigate to a specific tab in the demographics form
   * @param tabName - Name of the tab to navigate to
   */
  async navigateToTab(tabName: 'identification' | 'contact' | 'admission' | 'careProviders'): Promise<void> {
    const tabMap = {
      identification: this.identificationTab,
      contact: this.contactInformationTab,
      admission: this.admissionInformationTab,
      careProviders: this.careProvidersTab
    };

    await this.clickElement(tabMap[tabName]);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Form Fill Methods
  // ============================================================================

  /**
   * Fill personal information section
   * @param data - Personal information data
   */
  async fillPersonalInformation(data: Partial<PatientDemographicData>): Promise<void> {
    if (data.firstName) {
      await this.fillInput(this.firstNameInput, data.firstName);
    }
    if (data.lastName) {
      await this.fillInput(this.lastNameInput, data.lastName);
    }
    if (data.middleName) {
      await this.fillInput(this.middleNameInput, data.middleName);
    }
    if (data.suffix) {
      await this.fillInput(this.suffixInput, data.suffix);
    }
    if (data.dateOfBirth) {
      await this.enterDateField(this.dateOfBirthInput, data.dateOfBirth);
    }
    if (data.gender) {
      await this.genderSelect.selectOption({ value: data.gender });
    }
    if (data.socialSecurityNumber) {
      await this.fillInput(this.ssnInput, data.socialSecurityNumber);
    }
  }

  /**
   * Fill contact information section
   * @param data - Contact information data
   */
  async fillContactInformation(data: Partial<PatientDemographicData>): Promise<void> {
    if (data.primaryPhone) {
      await this.fillInput(this.primaryPhoneInput, data.primaryPhone);
    }
    if (data.secondaryPhone) {
      await this.fillInput(this.secondaryPhoneInput, data.secondaryPhone);
    }
    if (data.emailAddress) {
      await this.fillInput(this.emailInput, data.emailAddress);
    }
  }

  /**
   * Fill address section
   * @param address - Address data
   */
  async fillAddress(address: NonNullable<PatientDemographicData['address']>): Promise<void> {
    if (address.line1) {
      await this.fillInput(this.addressLine1Input, address.line1);
    }
    if (address.line2) {
      await this.fillInput(this.addressLine2Input, address.line2);
    }
    if (address.city) {
      await this.fillInput(this.cityInput, address.city);
    }
    if (address.state) {
      await this.stateSelect.selectOption({ value: address.state });
    }
    if (address.zipCode) {
      await this.fillInput(this.zipCodeInput, address.zipCode);
    }
    if (address.county) {
      await this.fillInput(this.countyInput, address.county);
    }
  }

  /**
   * Fill emergency contact section
   * @param emergencyContact - Emergency contact data
   */
  async fillEmergencyContact(emergencyContact: NonNullable<PatientDemographicData['emergencyContact']>): Promise<void> {
    if (emergencyContact.firstName) {
      await this.fillInput(this.emergencyContactFirstNameInput, emergencyContact.firstName);
    }
    if (emergencyContact.lastName) {
      await this.fillInput(this.emergencyContactLastNameInput, emergencyContact.lastName);
    }
    if (emergencyContact.relationship) {
      await this.emergencyContactRelationshipSelect.selectOption({ label: emergencyContact.relationship });
    }
    if (emergencyContact.phone) {
      await this.fillInput(this.emergencyContactPhoneInput, emergencyContact.phone);
    }
    if (emergencyContact.isGuardian !== undefined) {
      const isChecked = await this.emergencyContactGuardianCheckbox.isChecked();
      if (isChecked !== emergencyContact.isGuardian) {
        await this.emergencyContactGuardianCheckbox.click();
      }
    }
    if (emergencyContact.isGuardianAdLitem !== undefined) {
      const isChecked = await this.emergencyContactGuardianAdLitemCheckbox.isChecked();
      if (isChecked !== emergencyContact.isGuardianAdLitem) {
        await this.emergencyContactGuardianAdLitemCheckbox.click();
      }
    }
  }

  /**
   * Fill complete demographics form
   * @param data - Complete demographic data
   */
  async fillDemographicsForm(data: PatientDemographicData): Promise<void> {
    await this.fillPersonalInformation(data);
    await this.fillContactInformation(data);

    if (data.address) {
      await this.fillAddress(data.address);
    }

    if (data.emergencyContact) {
      await this.fillEmergencyContact(data.emergencyContact);
    }
  }

  // ============================================================================
  // Getter Methods
  // ============================================================================

  /**
   * Get patient full name displayed on page
   * @returns The patient's full name
   */
  async getPatientFullName(): Promise<string> {
    const firstName = await this.firstNameInput.inputValue();
    const lastName = await this.lastNameInput.inputValue();
    const middleName = await this.middleNameInput.inputValue();

    return middleName
      ? `${lastName}, ${firstName} ${middleName.charAt(0)}.`
      : `${lastName}, ${firstName}`;
  }

  /**
   * Get date of birth value
   * @returns The date of birth string
   */
  async getDateOfBirth(): Promise<string> {
    return await this.dateOfBirthInput.inputValue();
  }

  /**
   * Get email address value
   * @returns The email address
   */
  async getEmailAddress(): Promise<string> {
    return await this.emailInput.inputValue();
  }

  /**
   * Get primary phone number
   * @returns The primary phone number
   */
  async getPrimaryPhone(): Promise<string> {
    return await this.primaryPhoneInput.inputValue();
  }

  // ============================================================================
  // Action Methods
  // ============================================================================

  /**
   * Save demographics changes
   */
  async saveChanges(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel demographics changes
   */
  async cancelChanges(): Promise<void> {
    await this.clickElement(this.cancelButton);
    await this.waitForNavigation();
  }

  /**
   * Check if digital intake is available
   * @returns True if digital intake alert is visible
   */
  async hasDigitalIntake(): Promise<boolean> {
    return await this.isVisible(this.digitalIntakeAlert);
  }

  /**
   * Navigate to review demographics changes (digital intake)
   */
  async reviewDemographicsChanges(): Promise<void> {
    await this.clickElement(this.reviewDemographicsChangesLink);
    await this.waitForNavigation();
  }

  // ============================================================================
  // Assertion Methods
  // ============================================================================

  /**
   * Assert that demographics saved successfully
   */
  async expectSaveSuccess(): Promise<void> {
    await this.waitForToastWithText('Patient Updated');
  }

  /**
   * Assert that a validation error is displayed for a specific field
   * @param fieldName - Name of the field with error
   */
  async expectValidationError(fieldName: string): Promise<void> {
    const errorMessage = this.page.locator('.v-messages__message, .error--text').filter({ hasText: new RegExp(fieldName, 'i') });
    await expect(errorMessage).toBeVisible();
  }

  /**
   * Assert required fields are marked
   * @param fieldLocator - Locator for the field to check
   */
  async expectFieldRequired(fieldLocator: Locator): Promise<void> {
    const hasRequiredIndicator = await fieldLocator.locator('..').locator('.required, [aria-required="true"]').isVisible();
    expect(hasRequiredIndicator).toBeTruthy();
  }
}
