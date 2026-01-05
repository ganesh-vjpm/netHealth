import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object for the Document Viewer popup window
 * Handles both New UI and Old UI document viewers
 */
export class DocumentViewerPage {
  private page: Page;
  private documentName: string;
  private isOldUI: boolean;

  constructor(page: Page, documentName: string, isOldUI: boolean = false) {
    this.page = page;
    this.documentName = documentName;
    this.isOldUI = isOldUI;
  }

  /**
   * Locators for New UI document viewer
   */
  private get newUIDocumentTitle(): Locator {
    return this.page.locator(`//h4[contains(normalize-space(.), '${this.documentName}') and contains(normalize-space(.), 'Details')]`);
  }

  private get newUICurrentVersionTab(): Locator {
    return this.page.locator(`//h3[text()='Current Version']/..//div[@class='apply-background active']`);
  }

  private get newUIOlderVersionsHeader(): Locator {
    return this.page.locator(`//h3[text()='Older Versions']`);
  }

  private get newUIOlderVersionLink(): Locator {
    return this.page.locator("//h3[text()='Older Versions']/..//div/a");
  }

  /**
   * Locators for Old UI document viewer
   */
  private get oldUIDocumentTitle(): Locator {
    return this.page.locator(`//h2[@id='ctl02_headerDocumentName' and text()='${this.documentName}']`);
  }

  private get oldUICurrentTab(): Locator {
    return this.page.locator(`//a[@class='active' and text()='Current']`);
  }

  private get oldUIPreviousVersionsTab(): Locator {
    return this.page.locator(`//a[@id='OldVersionTab' and text()='Previous Versions']`);
  }

  private get oldUIVersionDropdown(): Locator {
    return this.page.locator('#ddlChangeTrail');
  }

  /**
   * Common locators
   */
  private patientNameLocator(patientName: string): Locator {
    if (this.isOldUI) {
      return this.page.locator(`//span[text()='Patient Name:']/../..//span[text()='${patientName}']`);
    }
    return this.page.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientName}')]`);
  }

  private primaryTherapistLocator(therapistName: string): Locator {
    if (this.isOldUI) {
      return this.page.locator(`//span[text()='Primary Therapist:']/../..//span[text()='${therapistName}']`);
    }
    return this.page.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${therapistName}')]`);
  }

  /**
   * Wait for document viewer to load
   */
  async waitForViewerToLoad(): Promise<void> {
    const titleLocator = this.isOldUI ? this.oldUIDocumentTitle : this.newUIDocumentTitle;
    await expect(titleLocator).toBeVisible({ timeout: 10000 });
    console.log(`✓ Document viewer loaded for ${this.documentName}`);
  }

  /**
   * Verify patient information in viewer
   */
  async verifyPatientInfo(patientName: string, therapistName: string): Promise<void> {
    await expect(this.patientNameLocator(patientName).last()).toBeVisible();
    await expect(this.primaryTherapistLocator(therapistName).last()).toBeVisible();
    console.log(`✓ Patient info verified: ${patientName}, Therapist: ${therapistName}`);
  }

  /**
   * Verify a field value is visible in the viewer
   */
  async verifyFieldVisible(fieldLabel: string, expectedValue: string): Promise<void> {
    let locator: Locator;
    
    if (this.isOldUI) {
      // Old UI uses span with id containing field info
      locator = this.page.locator(`//span[contains(@id,'${fieldLabel}') and text()='${expectedValue}']`);
    } else {
      // New UI uses span/div pattern
      locator = this.page.locator(`//h4[text()='${fieldLabel}']/../../following-sibling::div//div[text()='${expectedValue}']`);
      console.log("xpath: " + locator.toString());
    }
    await expect(locator).toBeVisible();
    console.log(`✓ Field verified: ${fieldLabel} = ${expectedValue}`);
  }

  /**
   * Verify a field value is NOT visible in the viewer
   */
  async verifyFieldNotVisible(fieldLabel: string, value: string): Promise<void> {
    let locator: Locator;
    
    if (this.isOldUI) {
      locator = this.page.locator(`//span[contains(@id,'${fieldLabel}') and text()='${value}']`);
    } else {
      locator = this.page.locator(`//h4[text()='${fieldLabel}:']/../../following-sibling::div//div[text()='${value}']`);
    }
    
    await expect(locator).not.toBeVisible();
    console.log(`✓ Field verified NOT visible: ${fieldLabel} = ${value}`);
  }

  /**
   * Verify version tabs are present (New UI)
   */
  async verifyVersionTabs(): Promise<void> {
    if (this.isOldUI) {
      await expect(this.oldUICurrentTab).toBeVisible();
      await expect(this.oldUIPreviousVersionsTab).toBeVisible();
    } else {
      await expect(this.newUICurrentVersionTab).toBeVisible();
      await expect(this.newUIOlderVersionsHeader).toBeVisible();
    }
    console.log('✓ Version tabs verified');
  }

  /**
   * Open an older version of the document (New UI)
   */
  async openOlderVersion(): Promise<void> {
    if (this.isOldUI) {
      await this.oldUIPreviousVersionsTab.click();
      await this.page.waitForTimeout(2000);
      await this.oldUIVersionDropdown.selectOption({ index: 1 });
      await this.page.waitForTimeout(2000);
    } else {
      await this.newUIOlderVersionLink.click();
      await this.page.waitForTimeout(2000);
    }
    console.log('✓ Opened older version');
  }

  /**
   * Verify document title in viewer
   */
  async verifyDocumentTitle(): Promise<void> {
    const titleLocator = this.isOldUI ? this.oldUIDocumentTitle : this.newUIDocumentTitle;
    await expect(titleLocator).toBeVisible();
  }

  /**
   * Get a custom locator for specific field verification
   */
  getFieldLocator(xpath: string): Locator {
    return this.page.locator(xpath);
  }

  /**
   * Close the document viewer popup
   */
  async close(): Promise<void> {
    await this.page.close();
    console.log('✓ Document viewer closed');
  }
}
