import { Page, Locator, expect } from '@playwright/test';
export class AbuseScreening {

  constructor(private page: Page) {}

  get abuseScreeningHeading(): Locator {
    return this.page.getByRole('heading', { name: 'Abuse Screening Assessment' });
  }

  patientName(patientFullName: string): Locator {
    return this.page.locator(
      `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`
    );
  }

  primaryTherapist(primaryTherapist: string): Locator {
    return this.page.locator(
      `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`
    );
  }

  get notesTextarea(): Locator {
    const iframe = this.page.frameLocator('iframe').first();
    return iframe.locator('#ctl09_ctl03_cgNotes_txtNotes');
  }
}
