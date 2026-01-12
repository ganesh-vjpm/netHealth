import { Page, Locator, expect } from '@playwright/test';

export class FallRiskAssessment {

    constructor(private page: Page) { }

    fallRiskAssessmentNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
