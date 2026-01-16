import { Page } from '@playwright/test';
import { BasePage } from './base.page';

export class LoginPage extends BasePage {
  // Locators
  private get usernameInput() {
    return this.page.getByLabel('Username');
  }

  private get passwordInput() {
    return this.page.getByLabel('Password');
  }

  private get loginButton() {
    return this.page.getByRole('button', { name: 'Login' });
  }

  private get loginErrorMessage() {
    return this.page.getByRole('alert');
  }

  constructor(page: Page) {
    super(page);
  }

  // ============================================
  // ABSTRACT METHOD IMPLEMENTATIONS
  // ============================================

  get urlPattern(): RegExp {
    return /\/login/;
  }

  async isLoaded(): Promise<boolean> {
    return await this.loginButton.isVisible().catch(() => false);
  }

  /**
   * Navigate to login page
   */
  async navigateToLogin() {
    await this.goto('/login');
  }

  /**
   * Perform login
   */
  async login(username: string, password: string) {
    await this.navigateToLogin();
    await this.fillInput(this.usernameInput, username);
    await this.fillInput(this.passwordInput, password);
    await this.clickElement(this.loginButton);
    await this.waitForNavigation('**/dashboard');
  }

  /**
   * Verify login error message
   */
  async verifyErrorMessage(expectedMessage: string) {
    const actualMessage = await this.getTextContent(this.loginErrorMessage);
    return actualMessage.includes(expectedMessage);
  }

  /**
   * Check if login button is enabled
   */
  async isLoginButtonEnabled() {
    return await this.loginButton.isEnabled();
  }
}
