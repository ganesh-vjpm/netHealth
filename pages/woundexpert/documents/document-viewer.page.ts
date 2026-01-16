/**
 * @file document-viewer.page.ts
 * @description Page Object for Document Viewer in WoundExpert
 * @module pages/woundexpert/documents
 *
 * This page handles the read-only view of patient documents.
 * It provides functionality for viewing document content, versions,
 * and navigating between document sections.
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/DocumentEditor/DocumentEditorViewModel.ts
 *
 * Reference patterns from:
 * - pages/Redoc/DocViewer/NewDocViewer/
 * - pages/Redoc/DocViewer/OldDocViewer/
 *
 * @example
 * ```typescript
 * const documentViewer = new DocumentViewerPage(page);
 * await documentViewer.navigateToDocument('12345');
 * await documentViewer.verifyCurrentVersion('John Doe', 'Dr. Smith');
 * await documentViewer.openOlderVersion();
 * ```
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Document version information
 */
export interface DocumentVersion {
  versionNumber: number;
  createdDate: string;
  createdBy: string;
  status: string;
}

/**
 * Document metadata
 */
export interface DocumentMetadata {
  documentId: string;
  documentType: string;
  patientName: string;
  primaryTherapist: string;
  createdDate: string;
  lastModified: string;
  status: string;
}

/**
 * Page Object for the Document Viewer page in WoundExpert
 *
 * This page displays a read-only view of patient documents,
 * including current version, older versions, and document details.
 */
export class DocumentViewerPage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================

  // --- Page Header ---
  /** Main page title/document name heading */
  readonly pageTitle: Locator;

  /** Back button to return to previous page */
  readonly backButton: Locator;

  /** Edit document button */
  readonly editButton: Locator;

  /** Print document button */
  readonly printButton: Locator;

  /** Download/Export button */
  readonly downloadButton: Locator;

  // --- Version Section ---
  /** Current version heading */
  readonly currentVersionHeading: Locator;

  /** Older versions heading */
  readonly olderVersionsHeading: Locator;

  /** Link to open older version */
  readonly openOlderVersionLink: Locator;

  /** Version history list */
  readonly versionHistoryList: Locator;

  /** Version dropdown selector */
  readonly versionSelector: Locator;

  // --- Document Header Information ---
  /** Document details title/header */
  readonly documentDetailsTitle: Locator;

  /** Patient name display */
  readonly patientName: Locator;

  /** Primary therapist display */
  readonly primaryTherapist: Locator;

  /** Document date display */
  readonly documentDate: Locator;

  /** Document status badge */
  readonly documentStatus: Locator;

  // --- Document Content Section ---
  /** Main document content container */
  readonly documentContent: Locator;

  /** Notes section */
  readonly notesSection: Locator;

  /** Notes heading */
  readonly notesHeading: Locator;

  /** Notes content */
  readonly notesContent: Locator;

  // --- Signature Section ---
  /** Signature section container */
  readonly signatureSection: Locator;

  /** Electronic signature display */
  readonly electronicSignature: Locator;

  /** Signature date display */
  readonly signatureDate: Locator;

  /** Co-signature section */
  readonly coSignatureSection: Locator;

  // --- Loading & Error States ---
  /** Loading indicator */
  readonly loadingIndicator: Locator;

  /** Error message display */
  readonly errorMessage: Locator;

  /** Document not found message */
  readonly notFoundMessage: Locator;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.locator('[data-testid="document-title"], .document-title, h1').first();
    this.backButton = page.getByRole('button', { name: /back|close|return/i }).first();
    this.editButton = page.getByRole('button', { name: /edit/i });
    this.printButton = page.getByRole('button', { name: /print/i });
    this.downloadButton = page.getByRole('button', { name: /download|export/i });

    // Version Section - Following patterns from DocViewer files
    this.currentVersionHeading = page.locator('//h3[text()="Current Version"]');
    this.olderVersionsHeading = page.locator('//h3[text()="Older Versions"]');
    this.openOlderVersionLink = page.locator('//h3[text()="Older Versions"]/..//div/a');
    this.versionHistoryList = page.locator('[data-testid="version-history"], .version-history');
    this.versionSelector = page.locator('[data-testid="version-selector"], .version-selector');

    // Document Header Information - Following patterns from DocViewer files
    this.documentDetailsTitle = page.locator('[data-testid="document-details-title"], h4');
    this.patientName = page.locator("//strong[text()='Patient Name']/../span");
    this.primaryTherapist = page.locator("//strong[text()='Primary Therapist']/../..//span");
    this.documentDate = page.locator('[data-testid="document-date"], .document-date');
    this.documentStatus = page.locator('[data-testid="document-status"], .document-status, .v-chip');

    // Document Content Section
    this.documentContent = page.locator('[data-testid="document-content"], .document-content, .viewer-content');
    this.notesSection = page.locator('[data-testid="notes-section"], .notes-section');
    this.notesHeading = page.getByRole('heading', { name: 'Notes' });
    this.notesContent = page.locator('[data-testid="notes-content"], .notes-content, #Notes');

    // Signature Section
    this.signatureSection = page.locator('[data-testid="signature-section"], .signature-section');
    this.electronicSignature = page.locator('[data-testid="electronic-signature"], .electronic-signature');
    this.signatureDate = page.locator('[data-testid="signature-date"], .signature-date');
    this.coSignatureSection = page.locator('[data-testid="co-signature"], .co-signature-section');

    // Loading & Error States
    this.loadingIndicator = page.locator('.v-progress-circular, .loading-spinner, [data-testid="loading"]');
    this.errorMessage = page.locator('.v-alert--error, .error-message, [data-testid="error"]');
    this.notFoundMessage = page.locator('[data-testid="not-found"], .not-found-message');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * URL pattern for document viewer page
   */
  get urlPattern(): RegExp {
    return /\/document\/view\/\d+|\/document-viewer\/\d+/i;
  }

  /**
   * Navigate to a specific document by ID
   * @param documentId - The document ID to view
   */
  async navigateToDocument(documentId: string): Promise<void> {
    await this.page.goto(`/document/view/${documentId}`);
    await this.waitForPageLoad();
  }

  /**
   * Check if the page is fully loaded
   * @returns True if the page is loaded and ready for interaction
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.documentContent.waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // VERSION ACTIONS
  // ============================================

  /**
   * Verify the current version is displayed with expected information
   * @param patientFullName - Expected patient full name
   * @param therapistName - Expected therapist name
   */
  async verifyCurrentVersion(patientFullName: string, therapistName: string): Promise<void> {
    await expect(this.currentVersionHeading).toBeVisible();
    await expect(this.olderVersionsHeading).toBeVisible();
    await expect(this.getPatientNameLocator(patientFullName)).toBeVisible();
    await expect(this.getTherapistLocator(therapistName)).toBeVisible();
  }

  /**
   * Open an older version of the document
   */
  async openOlderVersion(): Promise<void> {
    await this.openOlderVersionLink.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Verify an older version is displayed
   * @param patientFullName - Expected patient full name
   * @param therapistName - Expected therapist name
   */
  async verifyOlderVersion(patientFullName: string, therapistName: string): Promise<void> {
    await expect(this.getPatientNameLocator(patientFullName)).toBeVisible();
    await expect(this.getTherapistLocator(therapistName)).toBeVisible();
  }

  /**
   * Select a specific version from the version selector
   * @param versionNumber - Version number to select
   */
  async selectVersion(versionNumber: number): Promise<void> {
    await this.versionSelector.click();
    await this.findAndSelectDropdownValue(`Version ${versionNumber}`);
    await this.waitForNetworkIdle();
  }

  /**
   * Get all available version numbers
   * @returns Array of version numbers
   */
  async getAvailableVersions(): Promise<number[]> {
    const versions: number[] = [];
    const versionLinks = this.versionHistoryList.locator('a, .version-item');
    const count = await versionLinks.count();

    for (let i = 0; i < count; i++) {
      const text = await versionLinks.nth(i).textContent();
      const match = text?.match(/\d+/);
      if (match) {
        versions.push(parseInt(match[0], 10));
      }
    }

    return versions;
  }

  // ============================================
  // LOCATOR HELPERS
  // ============================================

  /**
   * Get patient name locator with specific name
   * @param patientFullName - Patient full name to find
   * @returns Locator for patient name element
   */
  getPatientNameLocator(patientFullName: string): Locator {
    return this.page.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
  }

  /**
   * Get therapist/provider locator with specific name
   * @param therapistName - Therapist name to find
   * @returns Locator for therapist name element
   */
  getTherapistLocator(therapistName: string): Locator {
    return this.page.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${therapistName}')]`);
  }

  /**
   * Get a section by its heading text
   * @param sectionHeading - Heading text of the section
   * @returns Locator for the section
   */
  getSectionByHeading(sectionHeading: string): Locator {
    return this.page.locator(`//h4[text()='${sectionHeading}']/..`);
  }

  /**
   * Get a field value by label
   * @param fieldLabel - Label of the field
   * @returns Locator for the field value
   */
  getFieldValue(fieldLabel: string): Locator {
    return this.page.locator(`//strong[text()='${fieldLabel}']/../span, //label[text()='${fieldLabel}']/following-sibling::*`).first();
  }

  // ============================================
  // DOCUMENT CONTENT ACTIONS
  // ============================================

  /**
   * Get the patient name from the document
   * @returns Patient name
   */
  async getPatientName(): Promise<string> {
    return await this.patientName.textContent() || '';
  }

  /**
   * Get the primary therapist name from the document
   * @returns Therapist name
   */
  async getPrimaryTherapist(): Promise<string> {
    return await this.primaryTherapist.textContent() || '';
  }

  /**
   * Get the document status
   * @returns Document status text
   */
  async getStatus(): Promise<string> {
    return await this.documentStatus.textContent() || '';
  }

  /**
   * Get notes content if present
   * @returns Notes text or empty string
   */
  async getNotesContent(): Promise<string> {
    const isVisible = await this.notesContent.isVisible().catch(() => false);
    if (!isVisible) return '';
    return await this.notesContent.textContent() || '';
  }

  /**
   * Check if the document has notes
   * @returns True if notes section is visible
   */
  async hasNotes(): Promise<boolean> {
    return await this.notesSection.isVisible().catch(() => false);
  }

  /**
   * Get document metadata
   * @returns Document metadata object
   */
  async getDocumentMetadata(): Promise<Partial<DocumentMetadata>> {
    return {
      patientName: await this.getPatientName(),
      primaryTherapist: await this.getPrimaryTherapist(),
      status: await this.getStatus(),
    };
  }

  // ============================================
  // NAVIGATION ACTIONS
  // ============================================

  /**
   * Navigate back to the previous page
   */
  async goBack(): Promise<void> {
    await this.backButton.click();
    await this.waitForNavigation();
  }

  /**
   * Navigate to edit this document
   */
  async editDocument(): Promise<void> {
    await this.editButton.click();
    await this.waitForNavigation();
  }

  /**
   * Print the document
   */
  async print(): Promise<void> {
    await this.printButton.click();
  }

  /**
   * Download/export the document
   */
  async download(): Promise<void> {
    await this.downloadButton.click();
    await this.waitForNetworkIdle();
  }

  // ============================================
  // SIGNATURE ACTIONS
  // ============================================

  /**
   * Check if the document is signed
   * @returns True if signature is present
   */
  async isSigned(): Promise<boolean> {
    return await this.electronicSignature.isVisible().catch(() => false);
  }

  /**
   * Get the signature information
   * @returns Signature text or empty string
   */
  async getSignature(): Promise<string> {
    if (!await this.isSigned()) return '';
    return await this.electronicSignature.textContent() || '';
  }

  /**
   * Get the signature date
   * @returns Signature date or empty string
   */
  async getSignatureDate(): Promise<string> {
    if (!await this.isSigned()) return '';
    return await this.signatureDate.textContent() || '';
  }

  /**
   * Check if the document has a co-signature
   * @returns True if co-signature is present
   */
  async hasCoSignature(): Promise<boolean> {
    return await this.coSignatureSection.isVisible().catch(() => false);
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert that the page is loaded and visible
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.documentContent).toBeVisible();
  }

  /**
   * Assert that the document has the expected patient name
   * @param expectedName - Expected patient name
   */
  async expectPatientName(expectedName: string): Promise<void> {
    await expect(this.getPatientNameLocator(expectedName)).toBeVisible();
  }

  /**
   * Assert that the document has the expected therapist
   * @param expectedTherapist - Expected therapist name
   */
  async expectPrimaryTherapist(expectedTherapist: string): Promise<void> {
    await expect(this.getTherapistLocator(expectedTherapist)).toBeVisible();
  }

  /**
   * Assert that the document has a specific status
   * @param expectedStatus - Expected document status
   */
  async expectStatus(expectedStatus: string): Promise<void> {
    await expect(this.documentStatus).toContainText(expectedStatus);
  }

  /**
   * Assert that notes are visible
   */
  async expectNotesVisible(): Promise<void> {
    await expect(this.notesSection).toBeVisible();
  }

  /**
   * Assert that notes are not visible
   */
  async expectNotesNotVisible(): Promise<void> {
    await expect(this.notesSection).not.toBeVisible();
  }

  /**
   * Assert that the document is signed
   */
  async expectSigned(): Promise<void> {
    await expect(this.electronicSignature).toBeVisible();
  }

  /**
   * Assert that the document is not signed
   */
  async expectNotSigned(): Promise<void> {
    await expect(this.electronicSignature).not.toBeVisible();
  }

  /**
   * Assert that older versions exist
   */
  async expectOlderVersionsExist(): Promise<void> {
    await expect(this.olderVersionsHeading).toBeVisible();
    await expect(this.openOlderVersionLink).toBeVisible();
  }

  /**
   * Assert that a specific section is visible
   * @param sectionHeading - Heading of the section to check
   */
  async expectSectionVisible(sectionHeading: string): Promise<void> {
    const section = this.getSectionByHeading(sectionHeading);
    await expect(section).toBeVisible();
  }

  /**
   * Assert that the document failed to load (error state)
   */
  async expectError(): Promise<void> {
    await expect(this.errorMessage).toBeVisible();
  }

  /**
   * Assert that the document was not found
   */
  async expectNotFound(): Promise<void> {
    await expect(this.notFoundMessage).toBeVisible();
  }
}
