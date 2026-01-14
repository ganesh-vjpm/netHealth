import { Page, Locator, expect } from '@playwright/test';

export class CustomForm7 {

    constructor(private page: Page) { }

    customForm7Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
