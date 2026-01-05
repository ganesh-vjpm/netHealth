import { Page, Locator } from '@playwright/test';
import { DocumentBasePage } from '../DocumentBasePage';

/**
 * Generic Page Object for Simple OldUI Documents
 * Use this as a base for OldUI documents that only have basic fields
 */
export class GenericOldUIDocumentPage extends DocumentBasePage {
  constructor(page: Page, documentName: string) {
    super(page, documentName, {
      documentHeaderText: documentName
    });
  }

  /**
   * Common locators for OldUI documents
   */
  protected get notesTextarea(): Locator {
    return this.page.locator('#txtNotes');
  }

  /**
   * Fill notes field (common to most OldUI documents)
   */
  async fillNotes(notes: string): Promise<void> {
    await this.fillInput(this.notesTextarea, notes);
    console.log(`✓ Filled ${this.documentName} notes: ${notes}`);
  }

  /**
   * Get custom field locator by ID
   */
  protected getFieldLocatorById(fieldId: string): Locator {
    return this.page.locator(`#${fieldId}`);
  }

  /**
   * Get custom field locator by label text (OldUI specific)
   */
  protected getFieldLocatorByLabel(fieldLabel: string): Locator {
    return this.page.locator(`//label[contains(text(),'${fieldLabel}')]/following-sibling::input | //label[contains(text(),'${fieldLabel}')]/following-sibling::textarea`);
  }

  /**
   * Fill custom field by ID
   */
  async fillFieldById(fieldId: string, value: string): Promise<void> {
    await this.fillInput(this.getFieldLocatorById(fieldId), value);
    console.log(`✓ Filled field #${fieldId}: ${value}`);
  }

  /**
   * Fill custom field by label
   */
  async fillFieldByLabel(fieldLabel: string, value: string): Promise<void> {
    await this.fillInput(this.getFieldLocatorByLabel(fieldLabel), value);
    console.log(`✓ Filled ${fieldLabel}: ${value}`);
  }

  /**
   * Override document header for Old UI
   */
  protected get documentHeader(): Locator {
    return this.page.locator(`//div[@class='pg-header']/h1[text()='${this.documentHeaderText}']`).or(
      this.page.frameLocator('iframe').first().locator(`//div[@class='editor-inline']//h3[text()='${this.documentHeaderText}']`)
    );
  }

  /**
   * Override save checkmark for Old UI
   */
  protected get saveCheckmark(): Locator {
    return this.page.locator(`xpath=//a[text()='${this.documentName}']/../..//i[@class="vertdoc-menu-icon fa fa-check"]`);
  }

  /**
   * Override document viewer icon for Old UI
   */
  protected get documentViewerIcon(): Locator {
    return this.page.locator(`xpath=//a[text()='${this.documentName}']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`);
  }
}
