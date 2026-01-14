import { Page, Locator, expect } from '@playwright/test';

export class AdvancedDirectives {
    constructor(private page: Page) {
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Advanced Directives' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    get advancedDirectivesIcon(): Locator {
        const iframe = this.page.frameLocator('#iFrameResizer0');
        return iframe.getByRole('cell', { name: 'Advanced Directives', exact: true }).getByRole('img');
    }
    get advancedDirectivesTextarea(): Locator {
        const iframe = this.page.frameLocator('#iFrameResizer0');
        return iframe.locator('#ctl09_ctl01_cgAdvancedDirectives_TxtchkPFSH2201');
    }
}
