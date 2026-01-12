import { Page, Locator, expect } from '@playwright/test';

export class Plan {

    constructor(private page: Page) { }

    planNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
