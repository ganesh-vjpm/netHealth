import { Page, Locator, expect } from '@playwright/test';

export class CustomForm4 {

    constructor(private page: Page) { }

    customForm4Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
