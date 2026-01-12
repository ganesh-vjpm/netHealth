import { Page, Locator, expect } from '@playwright/test';

export class CustomForm5 {

    constructor(private page: Page) { }

    customForm5Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
