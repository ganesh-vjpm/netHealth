import { Page, Locator } from '@playwright/test';
import { DocumentBasePage } from '../DocumentBasePage';

/**
 * Generic Page Object for Simple NewUI Documents
 * Use this as a base for documents that only have a Notes field
 */
export class GenericNewUIDocumentPage extends DocumentBasePage {
  constructor(page: Page, documentName: string, documentClass?: string) {
    super(page, documentName, {
      documentClass: documentClass || `document_${documentName.replace(/\//g, '').replace(/\s/g, '')}`,
      documentHeaderText: documentName
    });
  }

  /**
   * Common locators for simple documents
   */
  protected get notesTextarea(): Locator {
    return this.page.locator("//span[text()='Notes']/../..//textarea");
  }

  /**
   * Fill notes field (common to most documents)
   */
  async fillNotes(notes: string): Promise<void> {
    await this.page.locator("(//*[text()='Notes']/../../..//textarea)[last()]").fill(notes);
    console.log(`✓ Filled ${this.documentName} notes: ${notes}`);
  }

  /**
   * Get custom field locator
   */
  protected getFieldLocator(fieldLabel: string): Locator {
    return this.page.locator(`//span[text()='${fieldLabel}']/../..//textarea, //span[text()='${fieldLabel}']/../..//input`);
  }

  /**
   * Fill custom field
   */
  async fillField(fieldLabel: string, value: string): Promise<void> {
    await this.fillInput(this.getFieldLocator(fieldLabel), value);
    console.log(`✓ Filled ${fieldLabel}: ${value}`);
  }
}
