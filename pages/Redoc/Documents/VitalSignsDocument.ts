import { Page, Locator, expect } from '@playwright/test';
export class VitalSignsDocument {

  constructor(private page: Page) { }

  get vitalSignsHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Vital Signs' });
  }
  patientName(patientFullName: string): Locator {
    return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
  }    
  primaryTherapist(therapistName: string): Locator {
    return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
  } 
  get notesTextarea(): Locator {
    const iframe = this.page.frameLocator('iframe').first();
    return iframe.locator(`//*[text()='Notes']/..//textarea`);
  }
}