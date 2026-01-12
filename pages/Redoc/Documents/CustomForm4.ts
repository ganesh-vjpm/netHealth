import { Page, Locator, expect } from '@playwright/test';

export class CustomForm4 {

    constructor(private page: Page) { }

    customForm4Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
