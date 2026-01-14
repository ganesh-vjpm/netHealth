import { Page, Locator, expect } from '@playwright/test';

export class PatientCommunicationDocViewer {
    protected page: Page;

    constructor(page: Page) {
        this.page = page;
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Patient Communication Log Details' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    get log(): Locator {
        return this.page.locator(`//*[text()='Log:']/..//span[text()='PatientCommunicationNotes']`);
    }
    get communicationType(): Locator {
        return this.page.locator(`(//b[text()='Communication Type:']/../..//td/span[text()='Incoming Call'])[(1)]`);
    }
    get versionDropdown(): Locator {
        return this.page.locator('#ddlChangeTrail');
    }
    get notCurrentRecord(): Locator {
        return this.page.locator('#divOldVersionWarning span', { hasText: 'Not a Current Record' });
    }

    async patientCommunicationVersion1Detail(patientFullName: string, therapistName: string) {
        await expect(this.pageTitle.last()).toBeVisible();
        await expect(this.patientName(patientFullName).last()).toBeVisible();
        await expect(this.log).not.toBeVisible();
    }
    async patientCommunicationVersion2Detail(patientFullName: string, therapistName: string) {
        await expect(this.pageTitle).toBeVisible();
        await expect(this.patientName(patientFullName)).toBeVisible();
        await expect(this.communicationType).toBeVisible();
        await expect(this.log).toBeVisible();
    }
    async navigateToVersion1() {
        await this.versionDropdown.selectOption({ index: 1 });
        await expect(this.notCurrentRecord).toBeVisible();
    }
}
