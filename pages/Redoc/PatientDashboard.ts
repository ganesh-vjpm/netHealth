import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model for Patient Dashboard Page
 * Covers only: Patient Dashboard Label, Start Visit Button, and Quick Actions Dropdown
 */
export class PatientDashboard {

    constructor(private page: Page) {}

    // Locators as getters
    get patientDashboardLabel(): Locator {
        return this.page.locator('//h3[text()="Patient Dashboard"]');
    }

    get startVisitButton(): Locator {
        return this.page.locator('button:has-text("Start Visit"), #btnStartVisit, input[value="Start Visit"]');
    }

    get quickActionsDropdown(): Locator {
        return this.page.locator('#ddlQuickActions, select[name*="QuickActions"]');
    }

    // Quick Actions Dropdown Options
    get generateVisitReminderOption(): Locator {
        return this.page.locator('option:has-text("Generate Visit Reminder")');
    }

    get modifyPatientInformationOption(): Locator {
        return this.page.locator('option:has-text("Modify Patient Information")');
    }

    get patientDemographicsReportOption(): Locator {
        return this.page.locator('option:has-text("Patient Demographics Report")');
    }

    get fullPatientDetailsOption(): Locator {
        return this.page.locator('option:has-text("Full Patient Details")');
    }

    get patientVisitReportOption(): Locator {
        return this.page.locator('option:has-text("Patient Visit Report")');
    }

    get patientPortalEnrollmentOption(): Locator {
        return this.page.locator('option:has-text("Patient Portal Enrollment")');
    }

    get deletePatientOption(): Locator {
        return this.page.locator('option:has-text("Delete Patient")');
    }

    /**
     * Perform Patient Dashboard actions
     */
    async navStartVisit() {
        await expect(this.patientDashboardLabel).toBeVisible();
        await this.startVisitButton.click();
    }
}
