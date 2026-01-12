import { Page, Locator, expect } from '@playwright/test';

export class CustomForm6 {

    constructor(private page: Page) { }

    customForm6Notes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
