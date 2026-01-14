import { Page, Locator, expect } from '@playwright/test';

export class CustomForm10 {

    constructor(private page: Page) { }

    customForm10Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
