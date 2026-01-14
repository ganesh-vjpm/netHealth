import { Page, Locator, expect } from '@playwright/test';

export class DizzinessHandicapInventory {
    constructor(private page: Page) {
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
    dizzinessHandicapInventoryNotes(): Locator {
        return this.page.locator(`//*[text()='Notes']/..//textarea`);
    }
}