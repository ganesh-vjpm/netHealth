import { Page, Locator, expect } from '@playwright/test';

export class PainAssessment {

    constructor(private page: Page) { }

    painAssessmentNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
