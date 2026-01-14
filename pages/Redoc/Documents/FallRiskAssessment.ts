import { Page, Locator, expect } from '@playwright/test';

export class FallRiskAssessment {
    constructor(private page: Page) {
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Fall Risk Assessment' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    fallRiskAssessmentNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}