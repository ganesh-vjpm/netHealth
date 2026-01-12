import { Page, Locator, expect } from '@playwright/test';

export class PhysicianCommunication {

    constructor(private page: Page) { }

    physicianCommunicationNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
