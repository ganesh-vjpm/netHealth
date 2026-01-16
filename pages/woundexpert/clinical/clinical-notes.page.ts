import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Clinical Notes Page Object
 *
 * Represents the clinical notes/documentation section in the WoundExpert workflow.
 * This page handles progress notes, treatment notes, clinical assessments,
 * and general visit documentation.
 *
 * @remarks
 * Source References:
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\TreatmentNotesPageObjects.cs
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\ClinicalAssessmentPageObjects.cs
 * - c:\git\xfit\NetHealth.EHR.Web\App\Modules\Workflow\ProgressNotePanel\ProgressNotePanel.vue
 *
 * @extends BasePage
 */
export class ClinicalNotesPage extends BasePage {
  /** URL pattern for clinical notes page */
  public static readonly URL_PATTERN = '**/clinical-notes**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/workflow/clinical-notes';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/clinical-notes|\/workflow\/clinical-notes/;
  }

  // ============================================================================
  // Page Header and Navigation Locators
  // ============================================================================

  /**
   * Clinical Assessment section heading
   */
  get clinicalAssessmentHeading(): Locator {
    return this.page.locator("//h3[.='Clinical Assessment']");
  }

  /**
   * Treatment Notes section heading
   */
  get treatmentNotesHeading(): Locator {
    return this.page.locator("//h2[text()='Treatment Notes']");
  }

  /**
   * Progress Notes section heading
   */
  get progressNotesHeading(): Locator {
    return this.page.locator('h2, h3').filter({ hasText: 'Progress Notes' });
  }

  /**
   * Clinical Notes main heading
   */
  get clinicalNotesHeading(): Locator {
    return this.page.locator('h2, h3').filter({ hasText: 'Clinical Notes' });
  }

  /**
   * Document Workflow header
   */
  get documentWorkflowHeader(): Locator {
    return this.page.locator('h4').filter({ hasText: 'Document Workflow' });
  }

  // ============================================================================
  // Clinical Assessment Section Locators
  // ============================================================================

  /**
   * Add Additional Injury/Condition link
   */
  get addAdditionalInjuryConditionLink(): Locator {
    return this.page.locator("//a[contains(text(), '+ Add Additional Injury/Condition')]");
  }

  /**
   * Clinical Assessment notes textbox
   */
  get clinicalAssessmentNotesTextbox(): Locator {
    return this.page.locator('#txtNotes');
  }

  // ============================================================================
  // Treatment Notes Section Locators
  // ============================================================================

  /**
   * Add Treatment Note link
   */
  get addTreatmentNoteLink(): Locator {
    return this.page.locator("(//a[@id='lnkAddTxNote'])[1]");
  }

  /**
   * Treatment Notes textarea (content group)
   */
  get treatmentNotesTextarea(): Locator {
    return this.page.locator("//textarea[@id='ctl08_ctl02_cgNotes_txtNotes']");
  }

  // ============================================================================
  // Progress Notes Section Locators
  // ============================================================================

  /**
   * Progress Notes panel container
   */
  get progressNotesPanelContainer(): Locator {
    return this.page.locator('.progress-note-panel, [data-progress-notes]');
  }

  /**
   * Progress Notes text area
   */
  get progressNotesTextarea(): Locator {
    return this.page.locator('textarea[name*="progressNotes"], #progressNotes');
  }

  /**
   * Add Progress Note button
   */
  get addProgressNoteButton(): Locator {
    return this.page.locator('button, a').filter({ hasText: 'Add Progress Note' });
  }

  /**
   * Progress Note date field
   */
  get progressNoteDateField(): Locator {
    return this.page.locator('input[name*="progressNoteDate"]');
  }

  // ============================================================================
  // Notes Section Locators (General)
  // ============================================================================

  /**
   * General Notes textarea
   */
  get notesTextarea(): Locator {
    return this.page.locator("//*[text()='Notes']/..//textarea");
  }

  /**
   * Notes section container
   */
  get notesSectionContainer(): Locator {
    return this.page.locator('.notes-section, [data-notes-section]');
  }

  /**
   * Document notes textarea (by label)
   */
  get documentNotesTextarea(): Locator {
    return this.page.locator('textarea[id*="Notes"], textarea[name*="notes"]');
  }

  // ============================================================================
  // Vuetify Rich Text Editor Locators
  // ============================================================================

  /**
   * Rich text editor container
   */
  get richTextEditorContainer(): Locator {
    return this.page.locator('.v-text-field, .nh-rich-text-editor');
  }

  /**
   * Rich text editor input area
   */
  get richTextEditorInput(): Locator {
    return this.page.locator('.ProseMirror, .ql-editor, [contenteditable="true"]');
  }

  /**
   * Rich text editor toolbar
   */
  get richTextEditorToolbar(): Locator {
    return this.page.locator('.ql-toolbar, .rich-text-toolbar');
  }

  /**
   * Bold button in rich text editor
   */
  get richTextBoldButton(): Locator {
    return this.page.locator('.ql-bold, button[title*="Bold"]');
  }

  /**
   * Italic button in rich text editor
   */
  get richTextItalicButton(): Locator {
    return this.page.locator('.ql-italic, button[title*="Italic"]');
  }

  /**
   * Underline button in rich text editor
   */
  get richTextUnderlineButton(): Locator {
    return this.page.locator('.ql-underline, button[title*="Underline"]');
  }

  /**
   * Bullet list button in rich text editor
   */
  get richTextBulletListButton(): Locator {
    return this.page.locator('.ql-list[value="bullet"], button[title*="Bullet"]');
  }

  // ============================================================================
  // Document Addendums Section Locators
  // ============================================================================

  /**
   * Addendums section container
   */
  get addendumsSectionContainer(): Locator {
    return this.page.locator('.document-addendums, [data-addendums]');
  }

  /**
   * Add Addendum button
   */
  get addAddendumButton(): Locator {
    return this.page.locator('button, a').filter({ hasText: 'Add Addendum' });
  }

  /**
   * Addendum text input
   */
  get addendumTextInput(): Locator {
    return this.page.locator('textarea[name*="addendum"], #addendumText');
  }

  /**
   * Addendum list container
   */
  get addendumListContainer(): Locator {
    return this.page.locator('.addendum-list, [data-addendum-list]');
  }

  // ============================================================================
  // Validation and Alerts Section Locators
  // ============================================================================

  /**
   * Validation summary container
   */
  get validationSummary(): Locator {
    return this.page.locator('#validation-summary, .validation-summary');
  }

  /**
   * Document alerts panel
   */
  get documentAlertsPanel(): Locator {
    return this.page.locator('.document-alerts-panel, [data-alerts-panel]');
  }

  /**
   * Alert message items
   */
  get alertMessageItems(): Locator {
    return this.page.locator('.alert-item, .v-alert');
  }

  /**
   * Required field error messages
   */
  get requiredFieldErrors(): Locator {
    return this.page.locator('.error--text, .field-error');
  }

  // ============================================================================
  // Custom Questions Section Locators
  // ============================================================================

  /**
   * Custom questions container
   */
  get customQuestionsContainer(): Locator {
    return this.page.locator('.custom-questions, [data-custom-questions]');
  }

  /**
   * Get custom question by label text
   * @param labelText - The label text of the question
   */
  getCustomQuestionByLabel(labelText: string): Locator {
    return this.page.locator(`//label[contains(text(),'${labelText}')]/..//input | //label[contains(text(),'${labelText}')]/..//textarea`);
  }

  // ============================================================================
  // Patient and Therapist Info Locators
  // ============================================================================

  /**
   * Patient Name display label
   */
  get patientNameLabel(): Locator {
    return this.page.locator("//strong[text()='Patient Name']/../span");
  }

  /**
   * Primary Therapist display label
   */
  get primaryTherapistLabel(): Locator {
    return this.page.locator("//strong[text()='Primary Therapist']/../..//span");
  }

  /**
   * Get patient name label with specific name
   * @param patientFullName - The full name of the patient
   */
  getPatientNameLabel(patientFullName: string): Locator {
    return this.page.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
  }

  /**
   * Get primary therapist label with specific name
   * @param therapistName - The name of the therapist
   */
  getPrimaryTherapistLabel(therapistName: string): Locator {
    return this.page.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${therapistName}')]`);
  }

  // ============================================================================
  // Version History Locators
  // ============================================================================

  /**
   * Current Version section heading
   */
  get currentVersionHeading(): Locator {
    return this.page.locator('//h3[text()="Current Version"]');
  }

  /**
   * Older Versions section heading
   */
  get olderVersionsHeading(): Locator {
    return this.page.locator('//h3[text()="Older Versions"]');
  }

  /**
   * Open Older Version link
   */
  get openOlderVersionLink(): Locator {
    return this.page.locator('//h3[text()="Older Versions"]/..//div/a');
  }

  /**
   * Version history dropdown
   */
  get versionHistoryDropdown(): Locator {
    return this.page.locator('.version-history-dropdown, [data-version-dropdown]');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.getByRole('button', { name: 'Save', exact: true });
  }

  /**
   * Save and Next button
   */
  get saveAndNextButton(): Locator {
    return this.page.locator('#btnWorkflowSaveNext, [id$="WorkflowSaveAndNextButton"]');
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('#btnWorkflowCancel');
  }

  /**
   * Discard button
   */
  get discardButton(): Locator {
    return this.page.getByRole('button', { name: 'Discard' });
  }

  /**
   * Submit button
   */
  get submitButton(): Locator {
    return this.page.getByRole('button', { name: 'Submit' });
  }

  /**
   * Sign and Submit button
   */
  get signAndSubmitButton(): Locator {
    return this.page.locator('button').filter({ hasText: 'Sign and Submit' });
  }

  /**
   * Collapse arrow for sections
   */
  get collapseArrow(): Locator {
    return this.page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
  }

  // ============================================================================
  // Document Viewer Locators
  // ============================================================================

  /**
   * Document viewer container
   */
  get documentViewerContainer(): Locator {
    return this.page.locator('.document-viewer, [data-document-viewer]');
  }

  /**
   * Notes section in viewer
   */
  get viewerNotesSection(): Locator {
    return this.page.locator("//h4[text()='Notes']/../../..//div[@id='Notes']");
  }

  /**
   * Clinical notes details in viewer
   */
  get viewerClinicalNotesDetails(): Locator {
    return this.page.locator('//h4[text()="Clinical Notes Details"]');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to clinical notes page
   */
  async navigateToClinicalNotes(): Promise<void> {
    await this.goto(ClinicalNotesPage.PATH);
  }

  /**
   * Navigate to clinical notes via workflow
   * @param patientId - The patient ID
   * @param visitId - The visit ID
   */
  async navigateViaWorkflow(patientId: string, visitId: string): Promise<void> {
    await this.goto(`/patient/${patientId}/visit/${visitId}/workflow/clinical-notes`);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the clinical notes page is loaded
   * @returns True if the clinical notes page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const clinicalAssessmentVisible = await this.isVisible(this.clinicalAssessmentHeading);
      const treatmentNotesVisible = await this.isVisible(this.treatmentNotesHeading);
      const notesTextareaVisible = await this.isVisible(this.clinicalAssessmentNotesTextbox);
      return clinicalAssessmentVisible || treatmentNotesVisible || notesTextareaVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for clinical notes page to fully load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.clinicalAssessmentNotesTextbox);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Clinical Assessment Methods
  // ============================================================================

  /**
   * Add additional injury or condition
   */
  async addAdditionalInjuryCondition(): Promise<void> {
    await this.clickElement(this.addAdditionalInjuryConditionLink);
    await this.waitForNetworkIdle();
  }

  /**
   * Set clinical assessment notes
   * @param notes - The notes text
   */
  async setClinicalAssessmentNotes(notes: string): Promise<void> {
    await this.fillInput(this.clinicalAssessmentNotesTextbox, notes);
  }

  /**
   * Get clinical assessment notes
   * @returns The notes text
   */
  async getClinicalAssessmentNotes(): Promise<string> {
    return await this.clinicalAssessmentNotesTextbox.inputValue();
  }

  // ============================================================================
  // Treatment Notes Methods
  // ============================================================================

  /**
   * Add treatment note
   */
  async addTreatmentNote(): Promise<void> {
    await this.clickElement(this.addTreatmentNoteLink);
    await this.waitForNetworkIdle();
  }

  /**
   * Set treatment notes
   * @param notes - The notes text
   */
  async setTreatmentNotes(notes: string): Promise<void> {
    await this.fillInput(this.treatmentNotesTextarea, notes);
  }

  /**
   * Get treatment notes
   * @returns The notes text
   */
  async getTreatmentNotes(): Promise<string> {
    return await this.treatmentNotesTextarea.inputValue();
  }

  // ============================================================================
  // Progress Notes Methods
  // ============================================================================

  /**
   * Add progress note
   */
  async addProgressNote(): Promise<void> {
    await this.clickElement(this.addProgressNoteButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set progress notes
   * @param notes - The notes text
   */
  async setProgressNotes(notes: string): Promise<void> {
    await this.fillInput(this.progressNotesTextarea, notes);
  }

  /**
   * Get progress notes
   * @returns The notes text
   */
  async getProgressNotes(): Promise<string> {
    return await this.progressNotesTextarea.inputValue();
  }

  /**
   * Set progress note date
   * @param date - The date string (MM/DD/YYYY)
   */
  async setProgressNoteDate(date: string): Promise<void> {
    await this.enterDateField(this.progressNoteDateField, date);
  }

  // ============================================================================
  // General Notes Methods
  // ============================================================================

  /**
   * Set general notes
   * @param notes - The notes text
   */
  async setNotes(notes: string): Promise<void> {
    await this.fillInput(this.notesTextarea, notes);
  }

  /**
   * Get general notes
   * @returns The notes text
   */
  async getNotes(): Promise<string> {
    return await this.notesTextarea.inputValue();
  }

  /**
   * Set document notes
   * @param notes - The notes text
   */
  async setDocumentNotes(notes: string): Promise<void> {
    await this.fillInput(this.documentNotesTextarea, notes);
  }

  // ============================================================================
  // Rich Text Editor Methods
  // ============================================================================

  /**
   * Set rich text content
   * @param content - The content to set
   */
  async setRichTextContent(content: string): Promise<void> {
    await this.richTextEditorInput.fill(content);
  }

  /**
   * Apply bold formatting in rich text editor
   */
  async applyBoldFormatting(): Promise<void> {
    await this.clickElement(this.richTextBoldButton);
  }

  /**
   * Apply italic formatting in rich text editor
   */
  async applyItalicFormatting(): Promise<void> {
    await this.clickElement(this.richTextItalicButton);
  }

  /**
   * Apply bullet list formatting in rich text editor
   */
  async applyBulletListFormatting(): Promise<void> {
    await this.clickElement(this.richTextBulletListButton);
  }

  // ============================================================================
  // Addendum Methods
  // ============================================================================

  /**
   * Add an addendum
   */
  async addAddendum(): Promise<void> {
    await this.clickElement(this.addAddendumButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set addendum text
   * @param text - The addendum text
   */
  async setAddendumText(text: string): Promise<void> {
    await this.fillInput(this.addendumTextInput, text);
  }

  // ============================================================================
  // Custom Questions Methods
  // ============================================================================

  /**
   * Answer a custom question by label
   * @param labelText - The label text of the question
   * @param answer - The answer text
   */
  async answerCustomQuestion(labelText: string, answer: string): Promise<void> {
    await this.fillInput(this.getCustomQuestionByLabel(labelText), answer);
  }

  // ============================================================================
  // Validation Methods
  // ============================================================================

  /**
   * Check if there are validation errors
   * @returns True if there are validation errors
   */
  async hasValidationErrors(): Promise<boolean> {
    return await this.isVisible(this.validationSummary);
  }

  /**
   * Get validation error messages
   * @returns Array of error message texts
   */
  async getValidationErrors(): Promise<string[]> {
    const errors = await this.validationSummary.locator('li').allTextContents();
    return errors;
  }

  /**
   * Check for required field errors
   * @returns True if there are required field errors
   */
  async hasRequiredFieldErrors(): Promise<boolean> {
    const count = await this.requiredFieldErrors.count();
    return count > 0;
  }

  // ============================================================================
  // Version History Methods
  // ============================================================================

  /**
   * Open older version of the document
   */
  async openOlderVersion(): Promise<void> {
    await this.clickElement(this.openOlderVersionLink);
    await this.waitForNetworkIdle();
  }

  /**
   * Check if current version is active
   * @returns True if current version heading is visible
   */
  async isCurrentVersionActive(): Promise<boolean> {
    return await this.isVisible(this.currentVersionHeading);
  }

  /**
   * Check if older versions exist
   * @returns True if older versions heading is visible
   */
  async hasOlderVersions(): Promise<boolean> {
    return await this.isVisible(this.olderVersionsHeading);
  }

  // ============================================================================
  // Verification Methods
  // ============================================================================

  /**
   * Verify patient name is displayed
   * @param patientFullName - The expected patient full name
   * @returns True if patient name matches
   */
  async verifyPatientName(patientFullName: string): Promise<boolean> {
    return await this.isVisible(this.getPatientNameLabel(patientFullName));
  }

  /**
   * Verify primary therapist is displayed
   * @param therapistName - The expected therapist name
   * @returns True if therapist name matches
   */
  async verifyPrimaryTherapist(therapistName: string): Promise<boolean> {
    return await this.isVisible(this.getPrimaryTherapistLabel(therapistName));
  }

  /**
   * Verify current version display
   * @param patientFullName - The patient full name
   * @param primaryTherapist - The primary therapist name
   */
  async verifyCurrentVersion(patientFullName: string, primaryTherapist: string): Promise<void> {
    await this.waitForElement(this.currentVersionHeading);
    await this.waitForElement(this.olderVersionsHeading);
    await this.waitForElement(this.getPatientNameLabel(patientFullName));
    await this.waitForElement(this.getPrimaryTherapistLabel(primaryTherapist));
  }

  // ============================================================================
  // Save/Submit Methods
  // ============================================================================

  /**
   * Save the clinical notes
   */
  async save(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Save and continue to next step
   */
  async saveAndNext(): Promise<void> {
    await this.clickElement(this.saveAndNextButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel/discard changes
   */
  async cancel(): Promise<void> {
    await this.clickElement(this.cancelButton);
  }

  /**
   * Discard changes
   */
  async discard(): Promise<void> {
    await this.clickElement(this.discardButton);
  }

  /**
   * Submit the document
   */
  async submit(): Promise<void> {
    await this.clickElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Sign and submit the document
   */
  async signAndSubmit(): Promise<void> {
    await this.clickElement(this.signAndSubmitButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Section Toggle Methods
  // ============================================================================

  /**
   * Collapse/expand sections using collapse arrow
   */
  async toggleSectionCollapse(): Promise<void> {
    if (await this.isVisible(this.collapseArrow)) {
      await this.clickElement(this.collapseArrow);
    }
  }
}
