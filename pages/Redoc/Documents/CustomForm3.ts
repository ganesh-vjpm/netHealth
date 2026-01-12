import { Page, Locator, expect } from '@playwright/test';

export class CustomForm3 {

    constructor(private page: Page) { }

    customForm3Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
