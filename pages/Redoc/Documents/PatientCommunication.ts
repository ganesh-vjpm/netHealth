import { Page, Locator, expect } from '@playwright/test';

export class PatientCommunication {

    constructor(private page: Page) { }

    patientCommunicationNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
