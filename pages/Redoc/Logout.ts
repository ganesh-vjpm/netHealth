import { Page, Locator, expect } from '@playwright/test';

export class Logout {
    constructor(private page: Page) { }

    get logoutButton(): Locator {
        return this.page.getByText('log out', { exact: true });
    }
    get logoutHeading(): Locator {
        return this.page.getByRole('heading', { name: 'Logout' });
    }
    get confirmLogoutButton(): Locator {
        return this.page.locator('#confirmLogoutModal').getByText('Yes');
    }
    async logout() {
        await this.logoutButton.click();
        await expect(this.logoutHeading).toBeVisible();
        await this.confirmLogoutButton.click();
    }
}