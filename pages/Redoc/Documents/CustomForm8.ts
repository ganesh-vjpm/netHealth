import { Page, Locator, expect } from '@playwright/test';

export class CustomForm8 {

    constructor(private page: Page) { }

    customForm8Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
