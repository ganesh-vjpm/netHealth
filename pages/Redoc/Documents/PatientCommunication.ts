import { Page, Locator, expect } from '@playwright/test';

export class PatientCommunication {

    constructor(private page: Page) {
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Patient Communication' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    get communicationType(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator("//select[@id='ctl09_ctl00_cgMain_ddlCallType']");
    }
    patientCommunicationNotes(): Locator {
        const iframe = this.page.frameLocator('iframe').first();
        return iframe.locator(`//*[text()='Log']/..//textarea`);
    }
}