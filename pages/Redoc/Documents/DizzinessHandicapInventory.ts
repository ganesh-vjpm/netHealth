import { Page, Locator, expect } from '@playwright/test';

export class DizzinessHandicapInventory {

    constructor(private page: Page) { }

    dizzinessHandicapInventoryNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
