import { Page, Locator, expect } from '@playwright/test';

export class CustomForm9 {

    constructor(private page: Page) { }

    customForm9Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
