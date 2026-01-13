import { Page, Locator, expect } from '@playwright/test';
export class TinettiBalanceAssessmentDocument {

  constructor(private page: Page) { }

  get tinettiBalanceAssessmentHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Tinetti Balance Assessment Tool' });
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
