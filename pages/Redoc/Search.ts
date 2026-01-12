import { Page, Locator, expect } from '@playwright/test';

export class Search {
    constructor(private page: Page) {} // public page so we can use it in getters

    

    get searchHeader(): Locator {
        return this.page.getByRole('heading', { name: 'SEARCH' });
    }


    get searchInput(): Locator {
        return this.page.locator('//input[@id="search-input"]');
    }

    get searchButton(): Locator {
        return this.page.getByRole('button', { name: 'Search' });
    }

    ViewPatient(patientLName: string, patientFName: string) : Locator {
        const patientFullName = `${patientLName}, ${patientFName}`;
        return this.page.locator('div.search-match-box', { hasText: patientFullName}).locator('a[title="View Patient"]');}

    /**
     * navigating to patient dashboard from calendar
     * @param patientLName - patient's last name to search
     * @param patientFullName - patient's full name to identify the correct patient link
     */
    async patientdashboardnavigation(patientLName: string, patientFName: string) {
        await this.searchInput.fill(patientLName);
        await this.searchButton.click();
        await this.ViewPatient(patientLName, patientFName).click();

    }
}