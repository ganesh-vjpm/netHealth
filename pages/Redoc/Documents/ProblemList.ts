import { Page, Locator, expect } from '@playwright/test';

export class ProblemList {

    constructor(private page: Page) { }

    problemListNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
