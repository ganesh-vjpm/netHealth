import { Page, Locator, expect } from '@playwright/test';

export class CustomForm8 {

    constructor(private page: Page) { }

    customForm8Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
