import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

export class AddPatient extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  // ============================================
  // ABSTRACT METHOD IMPLEMENTATIONS
  // ============================================

  get urlPattern(): RegExp {
    return /\/AddPatient|\/Patient\/Add/;
  }

  async isLoaded(): Promise<boolean> {
    return await this.addPatientHeader.isVisible().catch(() => false);
  }

  get addPatientHeader() {
    return this.page.getByRole('heading', { name: 'Add Patient' });
  }
  get firstname() {
    return this.page.locator('#firstName');
  }
  get lastname() {
    return this.page.locator('#lastName');
  }
  get dob() {
    return this.page.locator('#dateOfBirth');
  }
  get admissionInfoTab() {
    return this.page.getByRole('tab', { name: 'Admission Information' });
  }
  get coc() {
    return this.page.locator('#ddlCoc');
  }
  get admissionDate() {
    return this.page.locator('#admissionDate');
  }
  get reasonForTreatment() {
    return this.page.locator('#tcReasonForTreatment');
  }
  get startDate() {
    return this.page.locator('#tcStartDate');
  }
  get saveBtn() {
    return this.page.getByRole('button', { name: 'SAVE' }).last();
  }


  async patientCreation(patientFName: string, patientLName: string) {
    await expect(this.addPatientHeader).toBeVisible();
    await this.firstname.fill(patientFName);
    console.log('Patient First Name:', patientFName);
    await this.lastname.fill(patientLName);
    console.log('Patient Last Name:', patientLName);
    console.log('Patient Full Name:', patientLName + ', ' + patientFName);
    await this.enterDateField(this.dob, '01/01/1990');
    await this.admissionInfoTab.click();
    await this.coc.selectOption({ label: 'Dave Test' });
    await this. enterDateField(this.admissionDate, '01/10/2025');
    await this.reasonForTreatment.fill('Test');
    await this.enterDateField(this.startDate, '01/10/2025');
    await this.saveBtn.click();

  }
}