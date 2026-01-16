/**
 * @file encounter-creation.page.ts
 * @description Page Object for Encounter Creation form in WoundExpert
 * @module pages/woundexpert/encounters
 *
 * This page handles the creation of new patient encounters/visits.
 * It provides functionality for filling in encounter details, selecting
 * visit types, assigning providers, and scheduling appointments.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/AddTask/AddTaskViewModel.ts
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/SchedulerAdmin/VisitInfoAdmin/
 *
 * @example
 * ```typescript
 * const encounterCreation = new EncounterCreationPage(page);
 * await encounterCreation.navigate();
 * await encounterCreation.fillEncounterForm({
 *   patientId: '12345',
 *   visitType: 'Follow Up',
 *   provider: 'Dr. Smith',
 *   date: '01/20/2025',
 *   time: '10:00 AM'
 * });
 * await encounterCreation.submitEncounter();
 * ```
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Visit type options
 */
export type VisitType = 'Initial Evaluation' | 'Follow Up' | 'Re-evaluation' | 'Discharge' | 'Consultation';

/**
 * Encounter creation form data
 */
export interface EncounterFormData {
  patientId?: string;
  patientName?: string;
  visitType: VisitType | string;
  provider: string;
  date: string;
  time?: string;
  facility?: string;
  componentOfCare?: string;
  treatmentCycle?: string;
  duration?: number;
  notes?: string;
}

/**
 * Time slot information
 */
export interface TimeSlot {
  time: string;
  available: boolean;
}

/**
 * Page Object for the Encounter Creation page in WoundExpert
 *
 * This page allows users to create new encounters by filling in
 * patient and visit details, selecting time slots, and assigning providers.
 */
export class EncounterCreationPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Main page title heading */
  readonly pageTitle: Locator;

  /** Cancel button to abort encounter creation */
  readonly cancelButton: Locator;

  // --- Patient Selection Section ---
  /** Patient selection panel */
  readonly patientSelectionPanel: Locator;

  /** Patient search input */
  readonly patientSearchInput: Locator;

  /** Patient search results dropdown */
  readonly patientSearchResults: Locator;

  /** Selected patient display */
  readonly selectedPatient: Locator;

  /** Clear patient selection button */
  readonly clearPatientButton: Locator;

  // --- Visit Details Section ---
  /** Visit details panel */
  readonly visitDetailsPanel: Locator;

  /** Visit type dropdown */
  readonly visitTypeDropdown: Locator;

  /** Provider/clinician dropdown */
  readonly providerDropdown: Locator;

  /** Facility dropdown */
  readonly facilityDropdown: Locator;

  /** Component of care dropdown */
  readonly componentOfCareDropdown: Locator;

  /** Treatment cycle dropdown */
  readonly treatmentCycleDropdown: Locator;

  // --- Scheduling Section ---
  /** Scheduling panel */
  readonly schedulingPanel: Locator;

  /** Encounter date picker input */
  readonly dateInput: Locator;

  /** Date picker calendar popup */
  readonly datePickerCalendar: Locator;

  /** Time slot selection dropdown */
  readonly timeSlotDropdown: Locator;

  /** Duration input (in minutes) */
  readonly durationInput: Locator;

  /** Available time slots list */
  readonly availableTimeSlots: Locator;

  // --- Notes Section ---
  /** Notes panel */
  readonly notesPanel: Locator;

  /** Encounter notes textarea */
  readonly notesTextarea: Locator;

  // --- Form Actions ---
  /** Create/Submit encounter button */
  readonly submitButton: Locator;

  /** Save as draft button */
  readonly saveAsDraftButton: Locator;

  /** Form validation errors container */
  readonly validationErrors: Locator;

  /** Loading indicator */
  readonly loadingIndicator: Locator;

  // --- Confirmation Dialog ---
  /** Confirmation dialog container */
  readonly confirmationDialog: Locator;

  /** Confirm button in dialog */
  readonly confirmButton: Locator;

  /** Dialog close/cancel button */
  readonly dialogCancelButton: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.getByRole('heading', { name: /new encounter|create encounter|schedule visit|add visit/i });
    this.cancelButton = page.getByRole('button', { name: /cancel|close/i }).first();

    // Patient Selection Section
    this.patientSelectionPanel = page.locator('[data-testid="patient-selection"], .patient-selection-panel');
    this.patientSearchInput = page.getByPlaceholder(/search patient|find patient|patient name/i);
    this.patientSearchResults = page.locator('.v-autocomplete__content, .patient-search-results');
    this.selectedPatient = page.locator('[data-testid="selected-patient"], .selected-patient');
    this.clearPatientButton = page.getByRole('button', { name: /clear|remove/i }).first();

    // Visit Details Section
    this.visitDetailsPanel = page.locator('[data-testid="visit-details"], .visit-details-panel');
    this.visitTypeDropdown = page.locator('[data-testid="visit-type"], .visit-type-dropdown, .v-select').filter({ hasText: /visit type/i }).first();
    this.providerDropdown = page.locator('[data-testid="provider"], .provider-dropdown, .v-select').filter({ hasText: /provider|therapist|clinician/i }).first();
    this.facilityDropdown = page.locator('[data-testid="facility"], .facility-dropdown, .v-select').filter({ hasText: /facility|location/i }).first();
    this.componentOfCareDropdown = page.locator('[data-testid="component-of-care"], .coc-dropdown, .v-select').filter({ hasText: /component of care/i }).first();
    this.treatmentCycleDropdown = page.locator('[data-testid="treatment-cycle"], .treatment-cycle-dropdown, .v-select').filter({ hasText: /treatment cycle/i }).first();

    // Scheduling Section
    this.schedulingPanel = page.locator('[data-testid="scheduling"], .scheduling-panel');
    this.dateInput = page.getByLabel(/date|appointment date|encounter date/i);
    this.datePickerCalendar = page.locator('.v-date-picker, .datepicker-popup');
    this.timeSlotDropdown = page.locator('[data-testid="time-slot"], .time-slot-dropdown');
    this.durationInput = page.getByLabel(/duration/i);
    this.availableTimeSlots = page.locator('[data-testid="available-slots"], .available-time-slots');

    // Notes Section
    this.notesPanel = page.locator('[data-testid="notes-panel"], .notes-panel');
    this.notesTextarea = page.locator('[data-testid="encounter-notes"], textarea[name*="notes"], .notes-textarea');

    // Form Actions
    this.submitButton = page.getByRole('button', { name: /create|submit|schedule|save/i }).first();
    this.saveAsDraftButton = page.getByRole('button', { name: /save as draft|draft/i });
    this.validationErrors = page.locator('.v-messages__message, .error-message, [data-testid="validation-errors"]');
    this.loadingIndicator = page.locator('.v-progress-circular, .loading-spinner, [data-testid="loading"]');

    // Confirmation Dialog
    this.confirmationDialog = page.locator('.v-dialog--active, [role="dialog"]');
    this.confirmButton = page.getByRole('button', { name: /confirm|yes|ok/i });
    this.dialogCancelButton = this.confirmationDialog.getByRole('button', { name: /cancel|no/i });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for encounter creation page
   */
  get urlPattern(): RegExp {
    return /\/encounter\/new|\/visit\/create|\/calendar.*add/i;
  }

  /**
   * Navigate to the encounter creation page
   */
  async navigate(): Promise<void> {
    await this.page.goto('/encounter/new');
    await this.waitForPageLoad();
  }

  /**
   * Navigate to create encounter for a specific patient
   * @param patientId - The patient ID to pre-select
   */
  async navigateForPatient(patientId: string): Promise<void> {
    await this.page.goto(`/encounter/new?patientId=${patientId}`);
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.submitButton.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // PATIENT SELECTION ACTIONS
  // ============================================

  /**
   * Search for and select a patient
   * @param patientName - Patient name to search for
   */
  async searchAndSelectPatient(patientName: string): Promise<void> {
    await this.patientSearchInput.fill(patientName);
    await this.page.waitForTimeout(500); // Wait for debounced search
    await this.patientSearchResults.waitFor({ state: 'visible' });

    const patientOption = this.patientSearchResults.locator('.v-list-item, li').filter({ hasText: patientName }).first();
    await patientOption.click();

    await this.waitForNetworkIdle();
  }

  /**
   * Clear the selected patient
   */
  async clearPatientSelection(): Promise<void> {
    await this.clearPatientButton.click();
  }

  /**
   * Get the currently selected patient name
   * @returns Selected patient name or empty string
   */
  async getSelectedPatientName(): Promise<string> {
    const isVisible = await this.selectedPatient.isVisible();
    if (!isVisible) return '';
    return await this.selectedPatient.textContent() || '';
  }

  // ============================================
  // VISIT DETAILS ACTIONS
  // ============================================

  /**
   * Select visit type
   * @param visitType - Visit type to select
   */
  async selectVisitType(visitType: VisitType | string): Promise<void> {
    await this.visitTypeDropdown.click();
    await this.findAndSelectDropdownValue(visitType);
  }

  /**
   * Select provider/clinician
   * @param providerName - Provider name to select
   */
  async selectProvider(providerName: string): Promise<void> {
    await this.providerDropdown.click();
    await this.findAndSelectDropdownValue(providerName);
  }

  /**
   * Select facility
   * @param facilityName - Facility name to select
   */
  async selectFacility(facilityName: string): Promise<void> {
    await this.facilityDropdown.click();
    await this.findAndSelectDropdownValue(facilityName);
  }

  /**
   * Select component of care
   * @param componentOfCare - Component of care to select
   */
  async selectComponentOfCare(componentOfCare: string): Promise<void> {
    await this.componentOfCareDropdown.click();
    await this.findAndSelectDropdownValue(componentOfCare);
  }

  /**
   * Select treatment cycle
   * @param treatmentCycle - Treatment cycle to select
   */
  async selectTreatmentCycle(treatmentCycle: string): Promise<void> {
    await this.treatmentCycleDropdown.click();
    await this.findAndSelectDropdownValue(treatmentCycle);
  }

  // ============================================
  // SCHEDULING ACTIONS
  // ============================================

  /**
   * Set the encounter date
   * @param date - Date in MM/DD/YYYY format
   */
  async setDate(date: string): Promise<void> {
    await this.enterDateField(this.dateInput, date);
  }

  /**
   * Select a time slot
   * @param time - Time to select (e.g., "10:00 AM")
   */
  async selectTimeSlot(time: string): Promise<void> {
    await this.timeSlotDropdown.click();
    await this.findAndSelectDropdownValue(time);
  }

  /**
   * Set the encounter duration
   * @param durationMinutes - Duration in minutes
   */
  async setDuration(durationMinutes: number): Promise<void> {
    await this.durationInput.fill(durationMinutes.toString());
  }

  /**
   * Get available time slots for the selected date
   * @returns Array of available time slot strings
   */
  async getAvailableTimeSlots(): Promise<string[]> {
    const slots: string[] = [];
    await this.timeSlotDropdown.click();

    const options = this.page.locator('.v-list-item, .time-slot-option');
    const count = await options.count();

    for (let i = 0; i < count; i++) {
      const text = await options.nth(i).textContent();
      if (text) {
        slots.push(text.trim());
      }
    }

    // Close the dropdown
    await this.page.keyboard.press('Escape');
    return slots;
  }

  // ============================================
  // NOTES ACTIONS
  // ============================================

  /**
   * Enter encounter notes
   * @param notes - Notes text to enter
   */
  async enterNotes(notes: string): Promise<void> {
    await this.notesTextarea.fill(notes);
  }

  // ============================================
  // FORM ACTIONS
  // ============================================

  /**
   * Fill the complete encounter form
   * @param formData - Encounter form data
   */
  async fillEncounterForm(formData: EncounterFormData): Promise<void> {
    // Select patient if provided
    if (formData.patientName) {
      await this.searchAndSelectPatient(formData.patientName);
    }

    // Fill visit details
    await this.selectVisitType(formData.visitType);
    await this.selectProvider(formData.provider);

    if (formData.facility) {
      await this.selectFacility(formData.facility);
    }

    if (formData.componentOfCare) {
      await this.selectComponentOfCare(formData.componentOfCare);
    }

    if (formData.treatmentCycle) {
      await this.selectTreatmentCycle(formData.treatmentCycle);
    }

    // Set scheduling
    await this.setDate(formData.date);

    if (formData.time) {
      await this.selectTimeSlot(formData.time);
    }

    if (formData.duration) {
      await this.setDuration(formData.duration);
    }

    // Add notes if provided
    if (formData.notes) {
      await this.enterNotes(formData.notes);
    }
  }

  /**
   * Submit the encounter form
   * @returns True if submission was successful
   */
  async submitEncounter(): Promise<boolean> {
    await this.submitButton.click();
    await this.waitForNetworkIdle();

    // Check for validation errors
    const hasErrors = await this.validationErrors.isVisible().catch(() => false);
    return !hasErrors;
  }

  /**
   * Save encounter as draft
   */
  async saveAsDraft(): Promise<void> {
    await this.saveAsDraftButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel encounter creation
   */
  async cancel(): Promise<void> {
    await this.cancelButton.click();

    // Handle confirmation dialog if present
    if (await this.confirmationDialog.isVisible({ timeout: 2000 }).catch(() => false)) {
      await this.confirmButton.click();
    }

    await this.waitForNavigation();
  }

  /**
   * Handle confirmation dialog
   * @param confirm - True to confirm, false to cancel
   */
  async handleConfirmationDialog(confirm: boolean): Promise<void> {
    if (confirm) {
      await this.confirmButton.click();
    } else {
      await this.dialogCancelButton.click();
    }
  }

  // ============================================
  // VALIDATION
  // ============================================

  /**
   * Get all validation error messages
   * @returns Array of validation error messages
   */
  async getValidationErrors(): Promise<string[]> {
    const errors: string[] = [];
    const errorElements = this.validationErrors;
    const count = await errorElements.count();

    for (let i = 0; i < count; i++) {
      const text = await errorElements.nth(i).textContent();
      if (text) {
        errors.push(text.trim());
      }
    }

    return errors;
  }

  /**
   * Check if the form has validation errors
   * @returns True if there are validation errors
   */
  async hasValidationErrors(): Promise<boolean> {
    return await this.validationErrors.first().isVisible().catch(() => false);
  }

  /**
   * Check if a specific field has an error
   * @param fieldLabel - Label of the field to check
   * @returns True if the field has an error
   */
  async fieldHasError(fieldLabel: string): Promise<boolean> {
    const fieldContainer = this.page.locator('.v-input').filter({ hasText: fieldLabel });
    const errorClass = await fieldContainer.getAttribute('class');
    return errorClass?.includes('error') || false;
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.submitButton).toBeVisible();
  }

  /**
   * Assert that the form can be submitted (no validation errors)
   */
  async expectFormValid(): Promise<void> {
    await expect(this.submitButton).toBeEnabled();
    const errors = await this.getValidationErrors();
    expect(errors.length).toBe(0);
  }

  /**
   * Assert that a patient is selected
   * @param patientName - Expected patient name
   */
  async expectPatientSelected(patientName: string): Promise<void> {
    await expect(this.selectedPatient).toContainText(patientName);
  }

  /**
   * Assert that the submit button is enabled
   */
  async expectSubmitEnabled(): Promise<void> {
    await expect(this.submitButton).toBeEnabled();
  }

  /**
   * Assert that the submit button is disabled
   */
  async expectSubmitDisabled(): Promise<void> {
    await expect(this.submitButton).toBeDisabled();
  }

  /**
   * Assert that there are validation errors
   */
  async expectValidationErrors(): Promise<void> {
    await expect(this.validationErrors.first()).toBeVisible();
  }

  /**
   * Assert that a specific validation error is displayed
   * @param errorMessage - Expected error message
   */
  async expectValidationError(errorMessage: string): Promise<void> {
    await expect(this.validationErrors.filter({ hasText: errorMessage })).toBeVisible();
  }

  /**
   * Assert that the confirmation dialog is visible
   */
  async expectConfirmationDialog(): Promise<void> {
    await expect(this.confirmationDialog).toBeVisible();
  }
}
