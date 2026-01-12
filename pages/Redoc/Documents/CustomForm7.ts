import { Page, Locator, expect } from '@playwright/test';

export class CustomForm7 {

    constructor(private page: Page) { }

    customForm7Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
