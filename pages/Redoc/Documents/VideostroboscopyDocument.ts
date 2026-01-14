import { Page, Locator, expect } from '@playwright/test';
export class VideostroboscopyDocument {

    constructor(private page: Page) { }

    get videostroboscopyHeading(): Locator {
        return this.page.getByRole('heading', { name: 'Videostroboscopy Document' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(primaryTherapist: string): Locator {
        return this.page.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`);
    }
    get notesTextarea(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
    get noRadioButton(): Locator {
        return this.page.getByRole('radio', { name: 'No' });
    }
    get timeOutComments(): Locator {
        return this.page.locator('#timeOutComments');
    }
}
