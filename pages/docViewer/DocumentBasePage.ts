import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Base class for all clinical document pages
 * Provides common functionality for document navigation, saving, and viewing
 */
export class DocumentBasePage extends BasePage {
  protected documentName: string;
  protected documentClass?: string; // For new UI documents
  protected documentHeaderText?: string; // For old UI documents

  constructor(
    page: Page,
    documentName: string,
    options?: {
      documentClass?: string;
      documentHeaderText?: string;
    }
  ) {
    super(page);
    this.documentName = documentName;
    this.documentClass = options?.documentClass;
    this.documentHeaderText = options?.documentHeaderText;
  }

  /**
   * Locators for common document elements
   */
  protected get collapseArrow(): Locator {
    return this.page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
  }

  protected get documentLink(): Locator {
    return this.page.locator(`//a[text()='${this.documentName}']`);
  }

  protected get saveButton(): Locator {
    return this.page.getByRole('button', { name: 'Save', exact: true });
  }

  protected get saveCheckmark(): Locator {
    return this.page.locator(`//a[text()='${this.documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-check']`);
  }

  protected get documentViewerIcon(): Locator {
    return this.page.locator(`//a[text()='${this.documentName}']/../..//span/i[@class='vertdoc-menu-icon fa fa-search']`);
  }

  protected get openPreviousDocumentButton(): Locator {
    return this.page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]');
  }

  // New UI specific locator
  protected get documentHeader(): Locator {
    if (this.documentClass) {
      return this.page.locator(`//div[@class='${this.documentClass} editor-inline']/h3[text()='${this.documentHeaderText || this.documentName}']`);
    }
    // Old UI fallback
    return this.page.locator(`//div[@class='pg-header']/h1[text()='${this.documentHeaderText || this.documentName}']`);
  }

  /**
   * Collapse the side navigation if needed
   */
  async collapseNavigation(): Promise<void> {
    try {
      await this.collapseArrow.click({ timeout: 2000 });
      console.log('✓ Navigation collapsed');
    } catch (e) {
      console.log('Navigation already collapsed or not found');
    }
  }

  /**
   * Navigate to the document from the document list
   */
  async openDocument(documentName: string): Promise<void> {
    await this.collapseNavigation();
    await this.page.waitForTimeout(1000);
    console.log('Doc Name to open:', documentName);
    await this.page.click(`//div[@class='vwf-center-doc-name']/a[(text()='${documentName}')]`);
    await this.page.waitForTimeout(10000); // 10 seconds

    if(documentName == 'Gait Ambulation'){
      documentName = 'Gait/Ambulation'; 
    }
    if(documentName == 'Mini BESTest'){
      documentName = 'Mini-BESTest'; 
    }
    if(documentName == 'Perceptual Analysis of Voice'){
      documentName = 'Perceptual Analysis Of Voice'; 
    }
    if(documentName == 'Activities-specific Balance Confidence Scale'){
      documentName = 'Activities-specific Balance Confidence (ABC) Scale'; 
    }
    if(documentName == 'Arrival Information'){
      documentName = 'Arrival Info'; 
    }
    if(documentName == 'Voice Diagnostic Therapy Probes'){
      documentName = 'Diagnostic Therapy Probes - Voice'; 
    }
    
    // Document header is in iframe
    const xpath = `//*[self::h1 or self::h2 or self::h3][contains(normalize-space(.), '${documentName}')]`;
    let headerLocator = this.page.locator(xpath).first();

    if (await headerLocator.count() === 0) {
      headerLocator = this.page.frameLocator('iframe').first().locator(xpath).first();
      await expect(headerLocator).toBeVisible({ timeout: 10000 });
    } else {
      await expect(headerLocator).toBeVisible({ timeout: 10000 });
    }
    if (await headerLocator.count() === 0) {
      throw new Error(`Document header for ${documentName} not found`);
    }
    console.log(`✓ Opened ${documentName} document`);


  }



  /**
   * Wait for document to finish loading
   */
  async waitForDocumentToLoad(): Promise<void> {
    await this.page.waitForTimeout(2000);
    await expect(this.documentHeader).toBeVisible({ timeout: 10000 });
  }

  /**
   * Save the current document
   */
  async saveDocument(): Promise<void> {
    await this.saveButton.click();
    await this.page.waitForTimeout(5000);
    console.log(`Saving document: ${this.documentName}`);
    await expect(this.page.locator(`//a[text()='${this.documentName}']/../..//i[contains(@class,'fa-check')]`)).toBeVisible();
    console.log(`✓ Document ${this.documentName} saved`);
  }

  /**
   * Open the document viewer popup
   * @returns The popup page object
   */
  async openDocumentViewer(): Promise<Page> {
    await this.documentViewerIcon.click();
    await this.openPreviousDocumentButton.click();

    const popupPromise = this.page.waitForEvent('popup');
    const popup = await popupPromise;
    await popup.waitForLoadState('load');
    await popup.waitForTimeout(3000);
    
    console.log(`✓ Document viewer opened for ${this.documentName}`);
    return popup;
  }

  /**
   * Verify document is saved (check mark visible)
   */
  async verifySaved(): Promise<void> {
    await expect(this.saveCheckmark).toBeVisible({ timeout: 10000 });
  }

  /**
   * Check if document is currently open
   */
  async isDocumentOpen(): Promise<boolean> {
    return await this.isVisible(this.documentHeader);
  }
}
