import { Page, Locator, expect } from '@playwright/test';

export class CustomForm2 {
    constructor(private page: Page) {
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Custom Form 2' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    customForm2Notes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//*[text()='Notes']/..//textarea");
    }
}
