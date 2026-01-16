/**
 * @file encounter-details.page.ts
 * @description Page Object for Encounter Details view in WoundExpert
 * @module pages/woundexpert/encounters
 *
 * This page handles the detailed view of a patient encounter/visit.
 * It provides access to encounter information, associated documents,
 * visit status, and encounter workflow actions.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/DocumentEditor/DocumentEditorViewModel.ts
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/SchedulerAdmin/VisitInfoAdmin/
 *
 * @example
 * ```typescript
 * const encounterDetails = new EncounterDetailsPage(page);
 * await encounterDetails.navigateToEncounter('12345');
 * await encounterDetails.expectPatientName('John Doe');
 * await encounterDetails.openDocument('Chief Complaint');
 * ```
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Encounter status values
 */
export type EncounterStatus = 'Scheduled' | 'Checked In' | 'In Progress' | 'Ready for Review' | 'Completed' | 'Cancelled' | 'No Show';

/**
 * Document workflow status
 */
export type DocumentStatus = 'Not Started' | 'In Progress' | 'Completed' | 'Signed';

/**
 * Encounter information structure
 */
export interface EncounterInfo {
  patientName: string;
  encounterDate: string;
  provider: string;
  facility: string;
  visitType: string;
  status: EncounterStatus;
}

/**
 * Page Object for the Encounter Details page in WoundExpert
 *
 * This page displays detailed information about a specific encounter,
 * including patient information, visit details, and associated documents.
 */
export class EncounterDetailsPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Main page title heading */
  readonly pageTitle: Locator;

  /** Back to list button */
  readonly backButton: Locator;

  /** Encounter ID display */
  readonly encounterId: Locator;

  // --- Patient Information Section ---
  /** Patient information panel */
  readonly patientInfoPanel: Locator;

  /** Patient name display */
  readonly patientName: Locator;

  /** Patient date of birth */
  readonly patientDob: Locator;

  /** Patient MRN/ID */
  readonly patientMrn: Locator;

  /** Link to patient profile */
  readonly patientProfileLink: Locator;

  // --- Encounter Information Section ---
  /** Encounter information panel */
  readonly encounterInfoPanel: Locator;

  /** Encounter date display */
  readonly encounterDate: Locator;

  /** Provider/clinician name */
  readonly providerName: Locator;

  /** Facility name */
  readonly facilityName: Locator;

  /** Visit type display */
  readonly visitType: Locator;

  /** Encounter status badge */
  readonly statusBadge: Locator;

  /** Chief complaint text */
  readonly chiefComplaint: Locator;

  // --- Document Workflow Section ---
  /** Document workflow header */
  readonly documentWorkflowHeader: Locator;

  /** Document workflow panel container */
  readonly documentWorkflowPanel: Locator;

  /** Collapse/expand arrow for document panel */
  readonly collapseArrow: Locator;

  /** List of all documents in workflow */
  readonly documentList: Locator;

  /** Document visit link */
  readonly documentVisitLink: Locator;

  // --- Action Buttons ---
  /** Save encounter button */
  readonly saveButton: Locator;

  /** Submit encounter button */
  readonly submitButton: Locator;

  /** Sign encounter button */
  readonly signButton: Locator;

  /** Cancel encounter button */
  readonly cancelButton: Locator;

  /** Check in patient button */
  readonly checkInButton: Locator;

  /** Check out patient button */
  readonly checkOutButton: Locator;

  /** Edit encounter button */
  readonly editButton: Locator;

  /** Print encounter button */
  readonly printButton: Locator;

  // --- Notes Section ---
  /** Encounter notes section */
  readonly notesSection: Locator;

  /** Notes textarea */
  readonly notesTextarea: Locator;

  /** Add note button */
  readonly addNoteButton: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.getByRole('heading', { name: /encounter|visit/i }).first();
    this.backButton = page.getByRole('button', { name: /back|return|close/i }).first();
    this.encounterId = page.locator('[data-testid="encounter-id"], .encounter-id');

    // Patient Information Section
    this.patientInfoPanel = page.locator('[data-testid="patient-info"], .patient-info-panel');
    this.patientName = page.locator("//span[text()='Patient Name:']/../../td/span, //strong[text()='Patient Name']/../span");
    this.patientDob = page.locator('[data-testid="patient-dob"], .patient-dob');
    this.patientMrn = page.locator('[data-testid="patient-mrn"], .patient-mrn');
    this.patientProfileLink = page.getByRole('link', { name: /view patient|patient profile/i });

    // Encounter Information Section
    this.encounterInfoPanel = page.locator('[data-testid="encounter-info"], .encounter-info-panel');
    this.encounterDate = page.locator('[data-testid="encounter-date"], .encounter-date');
    this.providerName = page.locator("//span[text()='Primary Therapist:']/../../td/span, //strong[text()='Primary Therapist']/../span");
    this.facilityName = page.locator('[data-testid="facility-name"], .facility-name');
    this.visitType = page.locator('[data-testid="visit-type"], .visit-type');
    this.statusBadge = page.locator('[data-testid="status-badge"], .status-badge, .v-chip');
    this.chiefComplaint = page.locator('[data-testid="chief-complaint"], .chief-complaint');

    // Document Workflow Section
    this.documentWorkflowHeader = page.locator('h4').filter({ hasText: 'Document Workflow' });
    this.documentWorkflowPanel = page.locator('.document-workflow-panel, [data-testid="document-workflow"]');
    this.collapseArrow = page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
    this.documentList = page.locator('.vwf-center-doc-name');
    this.documentVisitLink = page.locator('a[data-bind*="workflowDisplayTitle"]');

    // Action Buttons
    this.saveButton = page.getByRole('button', { name: 'Save', exact: true });
    this.submitButton = page.getByRole('button', { name: /submit/i });
    this.signButton = page.getByRole('button', { name: /sign/i });
    this.cancelButton = page.getByRole('button', { name: /cancel/i });
    this.checkInButton = page.getByRole('button', { name: /check in/i });
    this.checkOutButton = page.getByRole('button', { name: /check out/i });
    this.editButton = page.getByRole('button', { name: /edit/i });
    this.printButton = page.getByRole('button', { name: /print/i });

    // Notes Section
    this.notesSection = page.locator('[data-testid="notes-section"], .notes-section');
    this.notesTextarea = page.locator('[data-testid="notes-textarea"], .notes-textarea, textarea[name*="notes"]');
    this.addNoteButton = page.getByRole('button', { name: /add note/i });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for encounter details page
   */
  get urlPattern(): RegExp {
    return /\/encounter\/\d+|\/visit\/\d+/i;
  }

  /**
   * Navigate to a specific encounter by ID
   * @param encounterId - The encounter/visit ID
   */
  async navigateToEncounter(encounterId: string): Promise<void> {
    await this.page.goto(`/encounter/${encounterId}`);
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      // Wait for document workflow to be visible as indicator of page load
      await this.documentWorkflowHeader.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // DOCUMENT WORKFLOW ACTIONS
  // ============================================

  /**
   * Get a document link by document name
   * @param documentName - Name of the document to locate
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
   * Navigate to a document workflow page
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
   * Open a document in the encounter for editing
   * @param documentName - Name of the document to open
   */
  async openDocument(documentName: string): Promise<void> {
    await this.navDocumentWorkflowPage(documentName);
    await this.waitForNavigation();
  }

  /**
   * Navigate to document viewer page
   * @param documentName - Name of the document to view
   */
  async navDocViewerPage(documentName: string): Promise<void> {
    await this.getSearchIcon(documentName).click();
    await this.documentVisitLink.click();
  }

  /**
   * Save document and mark as complete
   * @param documentName - Name of the document
   */
  async saveDocument(documentName: string): Promise<void> {
    await this.saveButton.click();
    await this.getTicMark(documentName).click();
  }

  /**
   * Check if a document is completed
   * @param documentName - Name of the document
   * @returns True if the document is completed
   */
  async isDocumentCompleted(documentName: string): Promise<boolean> {
    const tickMark = this.getTicMark(documentName);
    return await tickMark.isVisible();
  }

  /**
   * Get all document names in the workflow
   * @returns Array of document names
   */
  async getDocumentNames(): Promise<string[]> {
    const documents = this.documentList.locator('a');
    const count = await documents.count();
    const names: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await documents.nth(i).textContent();
      if (text) {
        names.push(text.trim());
      }
    }

    return names;
  }

  // ============================================
  // ENCOUNTER ACTIONS
  // ============================================

  /**
   * Check in the patient for this encounter
   */
  async checkInPatient(): Promise<void> {
    await this.checkInButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Check out the patient from this encounter
   */
  async checkOutPatient(): Promise<void> {
    await this.checkOutButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Save the encounter
   */
  async save(): Promise<void> {
    await this.saveButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Submit the encounter for review
   */
  async submit(): Promise<void> {
    await this.submitButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Sign the encounter
   */
  async sign(): Promise<void> {
    await this.signButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel the encounter
   */
  async cancelEncounter(): Promise<void> {
    await this.cancelButton.click();
    // Handle confirmation dialog if present
    const confirmButton = this.page.getByRole('button', { name: /confirm|yes/i });
    if (await confirmButton.isVisible({ timeout: 3000 }).catch(() => false)) {
      await confirmButton.click();
    }
    await this.waitForNetworkIdle();
  }

  /**
   * Edit the encounter details
   */
  async edit(): Promise<void> {
    await this.editButton.click();
    await this.waitForNavigation();
  }

  /**
   * Print the encounter
   */
  async print(): Promise<void> {
    await this.printButton.click();
  }

  /**
   * Navigate back to the encounter list
   */
  async goBack(): Promise<void> {
    await this.backButton.click();
    await this.waitForNavigation();
  }

  // ============================================
  // GETTERS
  // ============================================

  /**
   * Get the current encounter status
   * @returns The encounter status text
   */
  async getStatus(): Promise<string> {
    return await this.statusBadge.textContent() || '';
  }

  /**
   * Get patient name from the page
   * @returns Patient full name
   */
  async getPatientName(): Promise<string> {
    return await this.patientName.textContent() || '';
  }

  /**
   * Get provider/therapist name
   * @returns Provider name
   */
  async getProviderName(): Promise<string> {
    return await this.providerName.textContent() || '';
  }

  /**
   * Get the encounter information
   * @returns Encounter information object
   */
  async getEncounterInfo(): Promise<Partial<EncounterInfo>> {
    return {
      patientName: await this.getPatientName(),
      provider: await this.getProviderName(),
      status: await this.getStatus() as EncounterStatus,
    };
  }

  // ============================================
  // NOTES ACTIONS
  // ============================================

  /**
   * Add a note to the encounter
   * @param noteText - Text of the note to add
   */
  async addNote(noteText: string): Promise<void> {
    await this.notesTextarea.fill(noteText);
    await this.addNoteButton.click();
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.documentWorkflowHeader).toBeVisible();
  }

  /**
   * Assert that the patient name matches expected value
   * @param expectedName - Expected patient name
   */
  async expectPatientName(expectedName: string): Promise<void> {
    const patientNameLocator = this.page.locator(`//span[contains(text(),'${expectedName}')]`).first();
    await expect(patientNameLocator).toBeVisible();
  }

  /**
   * Assert that the provider name matches expected value
   * @param expectedProvider - Expected provider name
   */
  async expectProviderName(expectedProvider: string): Promise<void> {
    const providerLocator = this.page.locator(`//span[contains(text(),'${expectedProvider}')]`);
    await expect(providerLocator).toBeVisible();
  }

  /**
   * Assert that the encounter has a specific status
   * @param expectedStatus - Expected encounter status
   */
  async expectStatus(expectedStatus: EncounterStatus): Promise<void> {
    await expect(this.statusBadge).toContainText(expectedStatus);
  }

  /**
   * Assert that a document exists in the workflow
   * @param documentName - Name of the document to check
   */
  async expectDocumentExists(documentName: string): Promise<void> {
    const document = this.getDocumentByName(documentName);
    await expect(document).toBeVisible();
  }

  /**
   * Assert that a document is completed
   * @param documentName - Name of the document to check
   */
  async expectDocumentCompleted(documentName: string): Promise<void> {
    const tickMark = this.getTicMark(documentName);
    await expect(tickMark).toBeVisible();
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
}
