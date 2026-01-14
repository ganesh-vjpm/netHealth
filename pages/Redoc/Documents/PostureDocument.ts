import { Page, Locator, expect } from '@playwright/test';
export class Posture {

  constructor(private page: Page) { }

  get postureHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Posture' });
  }
  patientName(patientFullName: string): Locator {
    return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
  }    
  primaryTherapist(therapistName: string): Locator {
    return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
  } 
  get notesTextarea(): Locator {
    return this.page.locator(`//*[text()='Notes']/..//textarea`);
  }
}