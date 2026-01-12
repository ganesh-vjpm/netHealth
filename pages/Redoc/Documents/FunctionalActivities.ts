import { Page, Locator, expect } from '@playwright/test';
export class FunctionalActivities {

    constructor(private page: Page) { }

    get functionalActivitiesHeading(): Locator {
        return this.page.getByRole('heading', { name: 'Functional Activities Assessment' });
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
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator(`//*[text()='Notes']/..//textarea`);
    }
}
