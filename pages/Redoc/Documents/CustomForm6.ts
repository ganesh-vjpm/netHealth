import { Page, Locator, expect } from '@playwright/test';

export class CustomForm6 {

    constructor(private page: Page) { }

    customForm6Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
