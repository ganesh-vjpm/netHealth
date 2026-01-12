import { Page, Locator, expect } from '@playwright/test';

export class CustomForm5 {

    constructor(private page: Page) { }

    customForm5Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
