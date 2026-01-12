import { Page, Locator, expect } from '@playwright/test';

export class CustomForm10 {

    constructor(private page: Page) { }

    customForm10Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
