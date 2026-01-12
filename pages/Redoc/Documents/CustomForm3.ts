import { Page, Locator, expect } from '@playwright/test';

export class CustomForm3 {

    constructor(private page: Page) { }

    customForm3Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
