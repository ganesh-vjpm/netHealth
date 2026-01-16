/**
 * @file document-editor.page.ts
 * @description Page Object for Document Editor in WoundExpert
 * @module pages/woundexpert/documents
 *
 * This page handles the editing of patient documents.
 * It provides functionality for filling document fields, saving,
 * submitting, and signing documents.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/DocumentEditor/DocumentEditorViewModel.ts
 * - xfit/WebApplication/DocumentEditors/ (various document editors)
 *
 * Reference patterns from:
 * - pages/Redoc/DocumentBase.ts
 * - pages/Redoc/Documents/
 *
 * @example
 * ```typescript
 * const documentEditor = new DocumentEditorPage(page);
 * await documentEditor.navigateToDocument('12345');
 * await documentEditor.fillNotes('Clinical notes here');
 * await documentEditor.save();
 * await documentEditor.submitDocument();
 * ```
 */
import { Page, Locator, FrameLocator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Document workflow status
 */
export type DocumentWorkflowStatus = 'Draft' | 'In Progress' | 'Ready for Review' | 'Submitted' | 'Signed';

/**
 * Document save result
 */
export interface SaveResult {
  success: boolean;
  documentId?: string;
  errors?: string[];
}

/**
 * Page Object for the Document Editor page in WoundExpert
 *
 * This page provides functionality for editing patient documents,
 * including filling form fields, managing the document workflow,
 * and handling save/submit/sign operations.
 *
 * Extends DocumentBase patterns from the existing Redoc implementation.
 */
export class DocumentEditorPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Document name/title in header */
  readonly headerDocumentName: Locator;

  /** Back button to return to previous page */
  readonly backButton: Locator;

  /** Close button to close editor */
  readonly closeButton: Locator;

  // --- Patient/Visit Information ---
  /** Patient name display */
  readonly patientName: Locator;

  /** Primary therapist display */
  readonly primaryTherapist: Locator;

  /** Visit/encounter date display */
  readonly visitDate: Locator;

  /** Component of care display */
  readonly componentOfCare: Locator;

  // --- Document Workflow Panel ---
  /** Document workflow header */
  readonly documentWorkflowHeader: Locator;

  /** Collapse/expand arrow for document panel */
  readonly collapseArrow: Locator;

  /** Document visit link */
  readonly documentVisitLink: Locator;

  // --- Document Content (iframe-based) ---
  /** Main iframe containing document editor */
  readonly documentIframe: FrameLocator;

  /** Document content container */
  readonly documentContent: Locator;

  // --- Action Buttons ---
  /** Save button */
  readonly saveButton: Locator;

  /** Submit button */
  readonly submitButton: Locator;

  /** Sign button */
  readonly signButton: Locator;

  /** Delete button */
  readonly deleteButton: Locator;

  /** Cancel button */
  readonly cancelButton: Locator;

  /** Lock document button */
  readonly lockButton: Locator;

  /** Unlock document button */
  readonly unlockButton: Locator;

  // --- Validation Section ---
  /** Validation summary container */
  readonly validationSummary: Locator;

  /** Validation error messages */
  readonly validationErrors: Locator;

  /** Success notification */
  readonly successNotification: Locator;

  /** Error notification */
  readonly errorNotification: Locator;

  // --- Notes Section ---
  /** Notes textarea (may be in iframe) */
  readonly notesTextarea: Locator;

  /** Notes section heading */
  readonly notesHeading: Locator;

  // --- Signature Section ---
  /** Electronic signature checkbox */
  readonly signatureCheckbox: Locator;

  /** Signature PIN/password input */
  readonly signaturePinInput: Locator;

  /** Confirm signature button */
  readonly confirmSignatureButton: Locator;

  // --- Confirmation Dialog ---
  /** Confirmation dialog container */
  readonly confirmationDialog: Locator;

  /** Confirm button in dialog */
  readonly confirmButton: Locator;

  /** Cancel button in dialog */
  readonly dialogCancelButton: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.headerDocumentName = page.locator('#ctl02_headerDocumentName, [data-testid="document-name"], .document-header-name');
    this.backButton = page.getByRole('button', { name: /back/i }).first();
    this.closeButton = page.getByRole('button', { name: /close/i }).first();

    // Patient/Visit Information - Following existing patterns
    this.patientName = page.locator("//span[text()='Patient Name:']/../../td/span");
    this.primaryTherapist = page.locator("//span[text()='Primary Therapist:']/../../td/span");
    this.visitDate = page.locator('[data-testid="visit-date"], .visit-date');
    this.componentOfCare = page.locator('[data-testid="component-of-care"], .component-of-care');

    // Document Workflow Panel - Following DocumentBase patterns
    this.documentWorkflowHeader = page.locator('h4').filter({ hasText: 'Document Workflow' });
    this.collapseArrow = page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
    this.documentVisitLink = page.locator('a[data-bind*="workflowDisplayTitle"]');

    // Document Content
    this.documentIframe = page.frameLocator('#iFrameResizer0, iframe').first();
    this.documentContent = page.locator('[data-testid="document-content"], .document-content');

    // Action Buttons - Following DocumentBase patterns
    this.saveButton = page.getByRole('button', { name: 'Save', exact: true });
    this.submitButton = page.getByRole('button', { name: /submit/i });
    this.signButton = page.getByRole('button', { name: /sign/i });
    this.deleteButton = page.getByRole('button', { name: /delete/i });
    this.cancelButton = page.getByRole('button', { name: /cancel/i });
    this.lockButton = page.getByRole('button', { name: /lock/i });
    this.unlockButton = page.getByRole('button', { name: /unlock/i });

    // Validation Section
    this.validationSummary = page.locator('#validation-summary, [data-testid="validation-summary"]');
    this.validationErrors = page.locator('.v-messages__message, .error-message, .validation-error');
    this.successNotification = page.locator('.v-snack--success, .toast-success, [data-testid="success-notification"]');
    this.errorNotification = page.locator('.v-snack--error, .toast-error, [data-testid="error-notification"]');

    // Notes Section
    this.notesTextarea = page.locator("//*[text()='Notes']/..//textarea, [data-testid='notes-textarea']");
    this.notesHeading = page.locator("//*[text()='Notes']");

    // Signature Section
    this.signatureCheckbox = page.getByRole('checkbox', { name: /electronic signature|e-sign/i });
    this.signaturePinInput = page.getByLabel(/pin|password/i);
    this.confirmSignatureButton = page.getByRole('button', { name: /confirm signature|sign document/i });

    // Confirmation Dialog
    this.confirmationDialog = page.locator('.v-dialog--active, [role="dialog"]');
    this.confirmButton = this.confirmationDialog.getByRole('button', { name: /confirm|yes|ok/i });
    this.dialogCancelButton = this.confirmationDialog.getByRole('button', { name: /cancel|no/i });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for document editor page
   */
  get urlPattern(): RegExp {
    return /\/document\/edit\/\d+|\/documenteditor/i;
  }

  /**
   * Navigate to edit a specific document by ID
   * @param documentId - The document ID to edit
   */
  async navigateToDocument(documentId: string): Promise<void> {
    await this.page.goto(`/document/edit/${documentId}`);
    await this.waitForPageLoad();
  }

  /**
   * Navigate to create a new document of a specific type
   * @param documentType - Type of document to create
   * @param patientId - Patient ID for the document
   * @param visitId - Visit/encounter ID for the document
   */
  async navigateToNewDocument(documentType: string, patientId: string, visitId?: string): Promise<void> {
    let url = `/documenteditor?editor=${documentType}&patientId=${patientId}`;
    if (visitId) {
      url += `&visitId=${visitId}`;
    }
    await this.page.goto(url);
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.saveButton.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // DOCUMENT WORKFLOW ACTIONS
  // ============================================

  /**
   * Get a document link by document name in the workflow panel
   * @param documentName - Name of the document
   * @returns Locator for the document link
   */
  getDocumentByName(documentName: string): Locator {
    return this.page.locator(`//div[@class='vwf-center-doc-name']/a[text()='${documentName}']`);
  }

  /**
   * Get the search/view icon for a document
   * @param documentName - Name of the document
   * @returns Locator for the search icon
   */
  getSearchIcon(documentName: string): Locator {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-search']`);
  }

  /**
   * Get the checkmark/completion icon for a document
   * @param documentName - Name of the document
   * @returns Locator for the tick mark
   */
  getTicMark(documentName: string): Locator {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-check']`);
  }

  /**
   * Navigate to a document in the workflow panel
   * @param documentName - Name of the document to navigate to
   */
  async navDocumentWorkflowPage(documentName: string): Promise<void> {
    if (await this.collapseArrow.isVisible({ timeout: 3000 }).catch(() => false)) {
      await this.collapseArrow.click();
    }
    await expect(this.documentWorkflowHeader).toBeVisible();
    await this.getDocumentByName(documentName).click();
  }

  /**
   * Navigate to document viewer page for a specific document
   * @param documentName - Name of the document to view
   */
  async navDocViewerPage(documentName: string): Promise<void> {
    await this.getSearchIcon(documentName).click();
    await this.documentVisitLink.click();
  }

  /**
   * Save document and mark it with checkmark
   * @param documentName - Name of the document
   */
  async saveDocument(documentName: string): Promise<void> {
    await this.saveButton.click();
    await this.waitForNetworkIdle();
    await this.getTicMark(documentName).click();
  }

  // ============================================
  // FORM ACTIONS
  // ============================================

  /**
   * Fill notes textarea
   * @param notes - Notes text to enter
   */
  async fillNotes(notes: string): Promise<void> {
    // Check if notes is in an iframe
    const iframe = this.page.frameLocator('iframe').first();
    const iframeNotes = iframe.locator("//*[text()='Notes']/..//textarea");

    if (await iframeNotes.isVisible({ timeout: 2000 }).catch(() => false)) {
      await iframeNotes.fill(notes);
    } else {
      await this.notesTextarea.fill(notes);
    }
  }

  /**
   * Get a form field locator by label
   * @param fieldLabel - Label of the field
   * @returns Locator for the input field
   */
  getFieldByLabel(fieldLabel: string): Locator {
    return this.page.getByLabel(fieldLabel);
  }

  /**
   * Get a form field locator in the iframe by label
   * @param fieldLabel - Label of the field
   * @returns Locator for the input field in iframe
   */
  getIframeFieldByLabel(fieldLabel: string): Locator {
    const iframe = this.page.frameLocator('iframe').first();
    return iframe.getByLabel(fieldLabel);
  }

  /**
   * Fill a text field by label
   * @param fieldLabel - Label of the field
   * @param value - Value to enter
   */
  async fillField(fieldLabel: string, value: string): Promise<void> {
    const field = this.getFieldByLabel(fieldLabel);
    await field.fill(value);
  }

  /**
   * Fill a text field in the iframe by label
   * @param fieldLabel - Label of the field
   * @param value - Value to enter
   */
  async fillIframeField(fieldLabel: string, value: string): Promise<void> {
    const field = this.getIframeFieldByLabel(fieldLabel);
    await field.fill(value);
  }

  /**
   * Select a dropdown option
   * @param dropdownLabel - Label of the dropdown
   * @param value - Value to select
   */
  async selectDropdown(dropdownLabel: string, value: string): Promise<void> {
    const dropdown = this.page.locator('.v-select, select').filter({ hasText: dropdownLabel }).first();
    await dropdown.click();
    await this.findAndSelectDropdownValue(value);
  }

  /**
   * Check a checkbox by label
   * @param checkboxLabel - Label of the checkbox
   */
  async checkCheckbox(checkboxLabel: string): Promise<void> {
    const checkbox = this.page.getByRole('checkbox', { name: checkboxLabel });
    await checkbox.check();
  }

  /**
   * Uncheck a checkbox by label
   * @param checkboxLabel - Label of the checkbox
   */
  async uncheckCheckbox(checkboxLabel: string): Promise<void> {
    const checkbox = this.page.getByRole('checkbox', { name: checkboxLabel });
    await checkbox.uncheck();
  }

  // ============================================
  // SAVE/SUBMIT/SIGN ACTIONS
  // ============================================

  /**
   * Save the document
   * @returns Save result with success status and any errors
   */
  async save(): Promise<SaveResult> {
    await this.saveButton.click();
    await this.waitForNetworkIdle();

    // Check for success notification
    const hasSuccess = await this.successNotification.isVisible({ timeout: 5000 }).catch(() => false);

    if (hasSuccess) {
      return { success: true };
    }

    // Check for errors
    const errors = await this.getValidationErrors();
    return { success: errors.length === 0, errors };
  }

  /**
   * Submit the document
   * @returns True if submission was successful
   */
  async submitDocument(): Promise<boolean> {
    await this.submitButton.click();
    await this.waitForNetworkIdle();

    const hasError = await this.errorNotification.isVisible({ timeout: 3000 }).catch(() => false);
    return !hasError;
  }

  /**
   * Sign the document
   * @param pin - Optional PIN for electronic signature
   */
  async signDocument(pin?: string): Promise<void> {
    await this.signButton.click();

    // Handle signature dialog if present
    if (await this.signatureCheckbox.isVisible({ timeout: 3000 }).catch(() => false)) {
      await this.signatureCheckbox.check();
    }

    if (pin && await this.signaturePinInput.isVisible({ timeout: 2000 }).catch(() => false)) {
      await this.signaturePinInput.fill(pin);
    }

    if (await this.confirmSignatureButton.isVisible({ timeout: 2000 }).catch(() => false)) {
      await this.confirmSignatureButton.click();
    }

    await this.waitForNetworkIdle();
  }

  /**
   * Delete the document
   * @param confirmDelete - Whether to confirm the deletion
   */
  async deleteDocument(confirmDelete: boolean = true): Promise<void> {
    await this.deleteButton.click();

    if (await this.confirmationDialog.isVisible({ timeout: 3000 }).catch(() => false)) {
      if (confirmDelete) {
        await this.confirmButton.click();
      } else {
        await this.dialogCancelButton.click();
      }
    }

    await this.waitForNetworkIdle();
  }

  /**
   * Lock the document
   */
  async lockDocument(): Promise<void> {
    await this.lockButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Unlock the document
   */
  async unlockDocument(): Promise<void> {
    await this.unlockButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel editing and go back
   * @param confirmCancel - Whether to confirm cancellation
   */
  async cancel(confirmCancel: boolean = true): Promise<void> {
    await this.cancelButton.click();

    if (await this.confirmationDialog.isVisible({ timeout: 3000 }).catch(() => false)) {
      if (confirmCancel) {
        await this.confirmButton.click();
      } else {
        await this.dialogCancelButton.click();
      }
    }

    await this.waitForNavigation();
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
   * Check if the document has validation errors
   * @returns True if there are validation errors
   */
  async hasValidationErrors(): Promise<boolean> {
    return await this.validationErrors.first().isVisible().catch(() => false);
  }

  /**
   * Check if the document is valid and can be saved
   * @returns True if the document is valid
   */
  async isDocumentValid(): Promise<boolean> {
    const errors = await this.getValidationErrors();
    return errors.length === 0;
  }

  // ============================================
  // GETTERS
  // ============================================

  /**
   * Get the patient name from the document header
   * @returns Patient name
   */
  async getPatientName(): Promise<string> {
    return await this.patientName.textContent() || '';
  }

  /**
   * Get the primary therapist name
   * @returns Therapist name
   */
  async getPrimaryTherapist(): Promise<string> {
    return await this.primaryTherapist.textContent() || '';
  }

  /**
   * Get the document name from header
   * @returns Document name
   */
  async getDocumentName(): Promise<string> {
    return await this.headerDocumentName.textContent() || '';
  }

  /**
   * Check if a document is completed (has checkmark)
   * @param documentName - Name of the document
   * @returns True if document is completed
   */
  async isDocumentCompleted(documentName: string): Promise<boolean> {
    const tickMark = this.getTicMark(documentName);
    return await tickMark.isVisible();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.saveButton).toBeVisible();
  }

  /**
   * Assert that the document has the expected title
   * @param expectedTitle - Expected document title
   */
  async expectDocumentTitle(expectedTitle: string): Promise<void> {
    await expect(this.headerDocumentName).toContainText(expectedTitle);
  }

  /**
   * Assert that the patient name matches expected value
   * @param expectedName - Expected patient name
   */
  async expectPatientName(expectedName: string): Promise<void> {
    await expect(this.patientName).toContainText(expectedName);
  }

  /**
   * Assert that the therapist name matches expected value
   * @param expectedTherapist - Expected therapist name
   */
  async expectPrimaryTherapist(expectedTherapist: string): Promise<void> {
    await expect(this.primaryTherapist).toContainText(expectedTherapist);
  }

  /**
   * Assert that the save button is enabled
   */
  async expectSaveEnabled(): Promise<void> {
    await expect(this.saveButton).toBeEnabled();
  }

  /**
   * Assert that the submit button is enabled
   */
  async expectSubmitEnabled(): Promise<void> {
    await expect(this.submitButton).toBeEnabled();
  }

  /**
   * Assert that the sign button is enabled
   */
  async expectSignEnabled(): Promise<void> {
    await expect(this.signButton).toBeEnabled();
  }

  /**
   * Assert that there are no validation errors
   */
  async expectNoValidationErrors(): Promise<void> {
    const errors = await this.getValidationErrors();
    expect(errors.length).toBe(0);
  }

  /**
   * Assert that there are validation errors
   */
  async expectValidationErrors(): Promise<void> {
    await expect(this.validationErrors.first()).toBeVisible();
  }

  /**
   * Assert that the document save was successful
   */
  async expectSaveSuccess(): Promise<void> {
    await expect(this.successNotification).toBeVisible();
  }

  /**
   * Assert that a specific document in workflow is completed
   * @param documentName - Name of the document
   */
  async expectDocumentCompleted(documentName: string): Promise<void> {
    const tickMark = this.getTicMark(documentName);
    await expect(tickMark).toBeVisible();
  }

  /**
   * Assert that the document workflow panel is visible
   */
  async expectDocumentWorkflowVisible(): Promise<void> {
    await expect(this.documentWorkflowHeader).toBeVisible();
  }
}
