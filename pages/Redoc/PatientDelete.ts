import { Page, Locator, expect } from '@playwright/test';

export class PatientDelete {
    constructor(private page: Page) { } // public page so we can use it in getters

    get quickActionsDropdown(): Locator {
        return this.page.locator('#ddlQuickActions, select[name*="QuickActions"]');
    }
    get deletePatientOption(): Locator {
        return this.page.locator('option:has-text("Delete Patient")');
    }
    get confirmDeleteBtn(): Locator {
        return this.page.getByRole('button', { name: 'Yes', exact: true });
    }
    async deletePatient() {
        await this.quickActionsDropdown.selectOption({ label: 'Delete Patient' });
        await this.page.waitForTimeout(1000);
        await this.confirmDeleteBtn.click();
        await this.page.waitForTimeout(8000);
        console.log('✓ Patient deletion completed');
    }

}