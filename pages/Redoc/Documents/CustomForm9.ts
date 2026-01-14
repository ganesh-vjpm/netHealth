import { Page, Locator, expect } from '@playwright/test';

export class CustomForm9 {

    constructor(private page: Page) { }

    customForm9Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
