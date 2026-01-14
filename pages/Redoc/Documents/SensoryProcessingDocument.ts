import { Page, Locator, expect } from '@playwright/test';
export class SensoryProcessingDocument {

  constructor(private page: Page) { }

  get sensoryProcessingHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Sensory Processing' });
  }
  patientName(patientFullName: string): Locator {
    return this.page.locator(
      `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
  }
  primaryTherapist(primaryTherapist: string): Locator {
    return this.page.locator(
      `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`);
  }
  get notesTextarea(): Locator {
    return this.page.locator(`//*[text()='Notes']/..//textarea`);
  }
}
