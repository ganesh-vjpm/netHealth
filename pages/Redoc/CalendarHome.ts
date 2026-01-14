import { Page, Locator } from '@playwright/test';

/**
 * Page Object Model for Calendar Page
 * Covers only: Calendar Icon, Search Icon, Add Menu, and Add Patient Button
 */
export class CalendarHome {

    constructor(private page: Page) {}

    // Locators as getters
    get calendarIcon(): Locator {
        return this.page.locator('#left-nav-menu-calendar#left-nav-menu-calendar').first();
    }

    get searchIcon(): Locator {
        return this.page.locator('#left-nav-menu-search');
    }

    get addMenu(): Locator {
    return this.page.locator("//span[text()='Add']/..");
    }

    get addPatientBtn(): Locator {
    return this.page.locator("//span[text()='Add Patient']/..");
    }

    /**
     * navigate to Add Patient Page
     */
    async navAddPatient() {
        await this.calendarIcon.click();
        await this.addMenu.click();
        await this.addPatientBtn.click();
    }
    /**
     * navigate to Search Page
     */
    async navSearch() {
        await this.calendarIcon.click();
        await this.searchIcon.click();
    }
    
}
