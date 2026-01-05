import { expect, Page } from '@playwright/test';
import devConfig from '../config/dev.config';

export class Redoc {
  private page: Page;

  constructor(page: Page) {
    this.page = page;
  }

  async login(username: string, password: string) {
    await this.page.goto(devConfig.redoc.baseURL);
    await this.page.getByRole('textbox', { name: 'Username:' }).fill(username);
    await this.page.getByRole('textbox', { name: 'Password:' }).fill(password);
    await this.page.getByRole('button', { name: 'Login' }).click();
    const facilityDropdown = this.page.getByRole('combobox', { name: 'Facility:' });
    await facilityDropdown.selectOption('SQA');
    await this.page.getByRole('button', { name: 'Login' }).click();
  }
  
  async patientCreation(patientFName: string, patientLName: string) {
    await this.page.locator('a').filter({ hasText: /^Add$/ }).click();
    await this.page.locator('a').filter({ hasText: 'Add Patient' }).click();
    await this.page.waitForTimeout(3000);
    await this.page.locator('#firstName').fill(patientFName);
    console.log('Patient First Name:', patientFName);
    await this.page.locator('#lastName').fill(patientLName);
    console.log('Patient Last Name:', patientLName);
    console.log('Patient Full Name:', patientLName + ', ' + patientFName);
    await this.page.locator('#dateOfBirth').fill('01/01/1990');
    await this.page.getByRole('tab', { name: 'Admission Information' }).click();
    await this.page.locator('#ddlCoc').selectOption({ label: 'Dave Test' });
    await this.page.locator('#admissionDate').fill("01/10/2025");
    await this.page.locator('#tcReasonForTreatment').fill('Test');
    await this.page.locator('#tcStartDate').fill('01/10/2025');
    await this.page.getByRole('button', { name: 'SAVE', exact: true }).click();
    
    // Wait for the status message to appear and verify the save was successful
    const statusLocator = this.page.getByRole('status').filter({ hasText: 'Save was successful!' });
    await statusLocator.waitFor({ state: 'visible', timeout: 15000 });
    await expect(statusLocator).toBeVisible();
  }

  async navPatientDashboard(patientFName: string, patientLName: string) {
    const patientFullName = `${patientLName}, ${patientFName}`;
    
    // Wait for save dialog/notification to disappear and page to be ready
    await this.page.waitForTimeout(2000);
    
    // Wait for calendar menu to be visible before clicking
    const calendarMenu = this.page.locator("//li[@id='left-nav-menu-calendar']");
    await calendarMenu.waitFor({ state: 'visible', timeout: 15000 });
    await calendarMenu.click();
    
    await this.page.waitForTimeout(3000);
    await this.page.locator("//li[@id='left-nav-menu-search']").click();
    await this.page.locator("//input[@id='search-input']").fill(patientLName);
    await this.page.getByRole('button', { name: 'Search' }).click();
    await this.page.waitForTimeout(2000);
    await this.page.click(`//div[@class='searchItemData']//div[normalize-space(.)='${patientFullName}']/../..//a[@title='View Patient']`);
    await this.page.waitForTimeout(3000);
    await expect(this.page.locator('//h3[text()="Patient Dashboard"]')).toBeVisible();
  }

  async startVisit(primaryTherapist: string) {
    await this.page.getByRole('button', { name: 'Start Visit' }).click();
    await this.page.getByRole('button', { name: 'Primary Therapist' }).click();
    await this.page.getByText(primaryTherapist).click();
    await this.page.getByRole('button', { name: 'Start', exact: true }).click();
    await this.page.waitForTimeout(8000);
    try {
      const conflictButton = this.page.getByRole('button', { name: 'Accept Conflicts' });
      await conflictButton.waitFor({ state: 'visible', timeout: 5000 });
      await conflictButton.click();
      await this.page.waitForTimeout(3000);
    } catch (error) {
      console.log('Conflict button didn\'t appear, continue');
    }
  }

  async deletePatient(patientFName: string, patientLName: string) {
    const patientFullName = patientLName + ', ' + patientFName;
    await this.page.locator('#left-nav-menu-search').getByTitle('Search').click();
    await this.page.locator('select[data-bind*="searchBy"]').selectOption('Last Name');
    await this.page.locator('#search-input').fill(patientLName);
    await this.page.getByRole('button', { name: 'Search' }).click();
    
    // Wait for search results and click on the View Patient link
    await this.page.waitForTimeout(2000);
    await this.page.click(`//div[@class='searchItemData']//div[normalize-space(.)='${patientFullName}']/../..//a[@title='View Patient']`);
    
    await expect(this.page.locator('//h3[text()="Patient Dashboard"]')).toBeVisible();
    
    // Try to select Delete Patient option - use label instead of value
    await this.page.selectOption('#ddlQuickActions', { label: 'Delete Patient' });
    await this.page.waitForTimeout(1000);
    await this.page.getByRole('button', { name: 'Yes', exact: true }).click();
    await this.page.waitForTimeout(8000);
    console.log('✓ Patient deletion completed');
  }

  async redocLogout() {  
    await this.page.getByText('log out', { exact: true }).click();
    await this.page.locator('#confirmLogoutModal').getByText('Yes').click();
  }

  /**
   * Navigate to clinical workflow/visit area
   */
  async navigateToWorkflow(): Promise<void> {
    await this.page.waitForTimeout(3000);
  }

  /**
   * Collapse the side navigation panel
   */
  async collapseNavigation(): Promise<void> {
    try {
      await this.page.click("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']", { timeout: 2000 });
      console.log('✓ Navigation collapsed');
    } catch (e) {
      console.log('Navigation already collapsed or not found');
    }
  }

  /**
   * Navigate to a specific document by name
   * @param documentName - Name of the document to open
   */
  async openDocument(documentName: string): Promise<void> {
    await this.collapseNavigation();
    await this.page.waitForTimeout(1000);
    await this.page.click(`//a[text()='${documentName}']`);
    await this.page.waitForTimeout(2000);
    console.log(`✓ Opened document: ${documentName}`);
  }

  /**
   * Navigate to a document using JavaScript (for complex selectors)
   * @param documentName - Name of the document to open
   */
  async openDocumentWithJS(documentName: string): Promise<void> {
    await this.collapseNavigation();
    await this.page.waitForTimeout(1000);
    
    const found = await this.page.evaluate((docName) => {
      const docLink = Array.from(document.querySelectorAll('a')).find(
        el => el.textContent?.trim() === docName
      );
      if (docLink) {
        (docLink as HTMLElement).click();
        return true;
      }
      return false;
    }, documentName);

    if (!found) {
      throw new Error(`Document "${documentName}" not found`);
    }

    await this.page.waitForTimeout(2000);
    console.log(`✓ Opened document: ${documentName} (via JS)`);
  }

  /**
   * Navigate back to patient dashboard
   */
  async navigateToPatientDashboard(): Promise<void> {
    await expect(this.page.locator('//h3[text()="Patient Dashboard"]')).toBeVisible();
  }

}