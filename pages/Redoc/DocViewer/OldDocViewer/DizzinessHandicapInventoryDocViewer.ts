import { Page, Locator, expect } from '@playwright/test';

export class DizzinessHandicapInventoryDocViewer {

    constructor(private page: Page) { }

    get currentVersionActive(): Locator {
        return this.page.locator('//h3[text()="Current Version"]');
    }
    get olderVersionsHeading(): Locator {
        return this.page.locator('//h3[text()="Older Versions"]');
    }
    get versionLink(): Locator {
        return this.page.locator('//h3[text()="Older Versions"]/..//div/a');
    }
    patientName(patientFullName: string): Locator {
        return this.page.locator(
            `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
    }
    primaryTherapist(primaryTherapist: string): Locator {
        return this.page.locator(
            `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`);
    }
    get notes(): Locator {
        return this.page.locator(`//h4[text()='Notes']/../../..//div[@id='Notes']//div[text()='DizzinessHandicapInventoryNotes']`);
    }

    async dizzinessHandicapInventoryVersion1Detail(patientFullName: string, primaryTherapist: string) {
        await expect(this.patientName(patientFullName)).toBeVisible();
        await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
        await expect(this.notes).not.toBeVisible();
    }

    async dizzinessHandicapInventoryVersion2Detail(patientFullName: string, primaryTherapist: string) {
        await expect(this.currentVersionActive).toBeVisible();
        await expect(this.olderVersionsHeading).toBeVisible();
        await expect(this.patientName(patientFullName)).toBeVisible();
        await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
        await expect(this.notes).toBeVisible();
    }

    async navigateToVersion1() {
        await this.versionLink.click();
    }
}
