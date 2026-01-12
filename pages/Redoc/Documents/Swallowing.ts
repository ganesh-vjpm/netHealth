import { Page, Locator, expect } from '@playwright/test';

export class Swallowing {

    constructor(private page: Page) { }

    swallowingNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
