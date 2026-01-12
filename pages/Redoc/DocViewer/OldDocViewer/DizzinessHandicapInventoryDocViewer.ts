import { Page, Locator, expect } from '@playwright/test';

export class DizzinessHandicapInventoryDocViewer {
    protected page: Page;

    constructor(page: Page) {
        this.page = page;
    }
    get pageTitle(): Locator {
        return this.page.locator('#ctl02_headerDocumentName').filter({ hasText: 'Dizziness Handicap Inventory' });
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(`//span[text()='Patient Name:']/../../td/span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(therapistName: string): Locator {
        return this.page.locator(`//span[text()='Primary Therapist:']/../../td/span[contains(text(),'${therapistName}')]`);
    }
    get notes(): Locator {
        return this.page.locator(`//h2[text()='Notes']/..//div/span[text()='DizzinessHandicapInventoryNotes']`);
    }
    get versionDropdown(): Locator {
        return this.page.locator('#ddlChangeTrail');
    }
    get notCurrentRecord(): Locator {
        return this.page.locator('#divOldVersionWarning span', { hasText: 'Not a Current Record' });
    }

    async dizzinessHandicapInventoryVersion1Detail(patientFullName: string, therapistName: string) {
        await expect(this.pageTitle.last()).toBeVisible();
        await expect(this.patientName(patientFullName).last()).toBeVisible();
        await expect(this.primaryTherapist(therapistName).last()).toBeVisible();
        await expect(this.notes).not.toBeVisible();
    }
    async dizzinessHandicapInventoryVersion2Detail(patientFullName: string, therapistName: string) {
        await expect(this.pageTitle).toBeVisible();
        await expect(this.patientName(patientFullName)).toBeVisible();
        await expect(this.primaryTherapist(therapistName)).toBeVisible();
        await expect(this.notes).toBeVisible();
    }
    async navigateToVersion1() {
        await this.versionDropdown.selectOption({ index: 1 });
        await expect(this.notCurrentRecord).toBeVisible();
    }
}
