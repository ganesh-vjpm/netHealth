import { Page, Locator, expect } from '@playwright/test';

export class MedicalHistory {

    constructor(private page: Page) { }

    medicalHistoryNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
