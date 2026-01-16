import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

export class DocumentBase extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  // ============================================
  // ABSTRACT METHOD IMPLEMENTATIONS
  // ============================================

  get urlPattern(): RegExp {
    return /\/Document|\/Visit/;
  }

  async isLoaded(): Promise<boolean> {
    return await this.documentWorkflowHeader.isVisible().catch(() => false);
  }

  get documentWorkflowHeader() {
    return this.page.locator('h4').filter({ hasText: 'Document Workflow' });
  }
  getDocumentByName(documentName: string) {
    return this.page.locator(`//div[@class='vwf-center-doc-name']/a[text()='${documentName}']`);
  }
  getSearchIcon(documentName: string) {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-search']`);
  }
  getTicMark(documentName: string) {
    return this.page.locator(`//a[text()='${documentName}']/../..//i[@class='vertdoc-menu-icon fa fa-check']`);
  }
  get saveButton() {
    return this.page.getByRole('button', { name: 'Save', exact: true });
  }
  get collapseArrow() {
    return this.page.locator("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']");
  }
  get documentVisitLink() {
    return this.page.locator('a[data-bind*="workflowDisplayTitle"]')
  }
  async navDocumentWorkflowPage(documentName: string) {
    if (await this.collapseArrow.isVisible({ timeout: 3000 }).catch(() => false)) {
      await this.collapseArrow.click();
    }
    await expect(this.documentWorkflowHeader).toBeVisible();
    await this.getDocumentByName(documentName).click();  
  }
  async saveDocument(documentName: string) {
    await this.saveButton.click();
    await this.getTicMark(documentName).click();
  }
  async navDocViewerPage(documentName: string) {
    await this.getSearchIcon(documentName).click();
    await this.documentVisitLink.click();
}
}