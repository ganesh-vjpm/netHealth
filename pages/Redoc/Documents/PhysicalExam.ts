import { Page, Locator, expect } from '@playwright/test';

export class PhysicalExam {

    constructor(private page: Page) { }

    physicalExamNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}
