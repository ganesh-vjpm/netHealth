import { Page, Locator, expect } from '@playwright/test';
export class LowerExtremityFunctionalScale {

  constructor(private page: Page) { }

  get lowerExtremityScaleHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Lower Extremity Functional Scale' });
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