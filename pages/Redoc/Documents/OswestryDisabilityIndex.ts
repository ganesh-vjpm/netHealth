import { Page, Locator, expect } from '@playwright/test';

export class OswestryDisabilityIndex {

    constructor(private page: Page) { }

    oswestryDisabilityIndexNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
