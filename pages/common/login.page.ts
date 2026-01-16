/**
 * @file login.page.ts
 * @description Page Object for the WoundExpert/xFit Login page.
 * Handles user authentication including username, password, and facility selection.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/Views/Security/Login.cshtml
 * - xfit/NetHealth.EHR.Web/Views/Security/LoginSAML.cshtml
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/LoginPageObjects.cs
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Interface for login credentials
 */
export interface LoginCredentials {
  /** Username for authentication */
  username: string;
  /** Password for authentication */
  password: string;
  /** Optional facility ID for multi-facility users */
  facilityId?: string;
}

/**
 * Page Object for Login functionality.
 * Supports standard login, facility selection, password reset, and error handling.
 *
 * @example
 * ```typescript
 * const loginPage = new LoginPage(page);
 * await loginPage.navigateToLogin();
 * await loginPage.login({ username: 'clinician', password: 'password123' });
 * ```
 */
export class LoginPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern for login page */
  readonly urlPattern = /\/Security\/Login|\/login/i;

  // ============================================
  // LOCATORS - Header/Branding Section
  // ============================================

  /** Application logo - Migrated from Selenium: By.XPath("//*[@class= 'logo']") */
  readonly logo: Locator;

  /** NetHealth logo link */
  readonly netHealthLogo: Locator;

  // ============================================
  // LOCATORS - Form Section
  // ============================================

  /** Username input field - Migrated from Selenium: By.Id("Username") */
  readonly usernameInput: Locator;

  /** Password input field - Migrated from Selenium: By.Id("Password") */
  readonly passwordInput: Locator;

  /** Facility selection dropdown - Migrated from Selenium: By.Id("FacilityId") */
  readonly facilityDropdown: Locator;

  /** Brand override dropdown (demo purposes) */
  readonly brandDropdown: Locator;

  // ============================================
  // LOCATORS - Buttons Section
  // ============================================

  /** Login submit button - Migrated from Selenium: By.Id("Login") */
  readonly loginButton: Locator;

  /** Reset password button - Migrated from Selenium: By.Id("ResetPassword") */
  readonly resetPasswordButton: Locator;

  // ============================================
  // LOCATORS - Messages Section
  // ============================================

  /** Login error message - Migrated from Selenium: By.XPath("//span[contains(@class, 'field-validation-error alert alert-box warning round')]") */
  readonly errorMessage: Locator;

  /** Session expired message */
  readonly sessionExpiredMessage: Locator;

  /** Account locked message */
  readonly accountLockedMessage: Locator;

  /** IE browser error message */
  readonly ieBrowserError: Locator;

  // ============================================
  // LOCATORS - Logout Section
  // ============================================

  /** Logout link - Migrated from Selenium: By.XPath("//span[@class='login-bar-link' and text()='log out']") */
  readonly logoutLink: Locator;

  /** Logout confirmation button - Migrated from Selenium: By.XPath("//a[@class='button' and text()='Yes' and @data-bind='click: logout']") */
  readonly logoutConfirmButton: Locator;

  constructor(page: Page) {
    super(page);

    // Header/Branding
    this.logo = page.locator('.logo');
    this.netHealthLogo = page.locator('.netHealthLogo');

    // Form fields - using multiple strategies for resilience
    this.usernameInput = page.locator('#Username').or(page.getByLabel('Username'));
    this.passwordInput = page.locator('#Password').or(page.getByLabel('Password'));
    this.facilityDropdown = page.locator('#FacilityId');
    this.brandDropdown = page.locator('#BrandOverride');

    // Buttons
    this.loginButton = page.locator('#Login').or(page.getByRole('button', { name: 'Login' }));
    this.resetPasswordButton = page.locator('#ResetPassword').or(page.getByRole('button', { name: 'Reset Password' }));

    // Messages
    this.errorMessage = page.locator('.field-validation-error, .alert-box.warning, [role="alert"]');
    this.sessionExpiredMessage = page.locator('.alert-box.warning').filter({ hasText: /session has expired/i });
    this.accountLockedMessage = page.locator('.alert-box.warning').filter({ hasText: /account has been locked/i });
    this.ieBrowserError = page.locator('.ie-error-message');

    // Logout
    this.logoutLink = page.locator('.login-bar-link').filter({ hasText: 'log out' });
    this.logoutConfirmButton = page.locator('a.button').filter({ hasText: 'Yes' });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Navigate to the login page
   */
  async navigateToLogin(): Promise<void> {
    await this.goto('/Security/Login');
  }

  /**
   * Check if the login page is fully loaded
   * @returns Promise resolving to true if page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      await Promise.all([
        this.usernameInput.waitFor({ state: 'visible', timeout: 5000 }),
        this.passwordInput.waitFor({ state: 'visible', timeout: 5000 }),
        this.loginButton.waitFor({ state: 'visible', timeout: 5000 })
      ]);
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // ACTIONS - Authentication
  // ============================================

  /**
   * Perform complete login workflow
   * @param credentials - Login credentials including optional facility
   */
  async login(credentials: LoginCredentials): Promise<void> {
    await this.fillInput(this.usernameInput, credentials.username);
    await this.fillInput(this.passwordInput, credentials.password);

    if (credentials.facilityId && await this.facilityDropdown.isVisible()) {
      await this.selectFacility(credentials.facilityId);
    }

    await this.clickElement(this.loginButton);
    await this.waitForNavigation();
  }

  /**
   * Perform login and wait for dashboard
   * @param credentials - Login credentials
   */
  async loginAndWaitForDashboard(credentials: LoginCredentials): Promise<void> {
    await this.login(credentials);
    await this.page.waitForURL(/.*(?:dashboard|calendar|scheduler).*/i, { timeout: 30000 });
    await this.waitForNetworkIdle();
  }

  /**
   * Enter username only
   * @param username - Username to enter
   */
  async enterUsername(username: string): Promise<void> {
    await this.fillInput(this.usernameInput, username);
  }

  /**
   * Enter password only
   * @param password - Password to enter
   */
  async enterPassword(password: string): Promise<void> {
    await this.fillInput(this.passwordInput, password);
  }

  /**
   * Select a facility from the dropdown
   * @param facilityId - Facility ID or visible text
   */
  async selectFacility(facilityId: string): Promise<void> {
    await this.facilityDropdown.selectOption(facilityId);
  }

  /**
   * Click the login button
   */
  async clickLogin(): Promise<void> {
    await this.clickElement(this.loginButton);
  }

  /**
   * Navigate to password reset page
   */
  async clickResetPassword(): Promise<void> {
    await this.clickElement(this.resetPasswordButton);
    await this.waitForNavigation();
  }

  /**
   * Perform logout from the application
   */
  async logout(): Promise<void> {
    if (await this.logoutLink.isVisible()) {
      await this.logoutLink.click();

      // Wait for and click confirmation if present
      try {
        await this.logoutConfirmButton.waitFor({ state: 'visible', timeout: 3000 });
        await this.logoutConfirmButton.click();
      } catch {
        // No confirmation dialog, continue
      }

      await this.waitForNavigation();
    }
  }

  // ============================================
  // GETTERS - Page State
  // ============================================

  /**
   * Get the current error message text
   * @returns Promise resolving to error message or empty string
   */
  async getErrorMessageText(): Promise<string> {
    if (await this.errorMessage.isVisible()) {
      return await this.getTextContent(this.errorMessage);
    }
    return '';
  }

  /**
   * Get available facilities from dropdown
   * @returns Promise resolving to array of facility options
   */
  async getAvailableFacilities(): Promise<string[]> {
    if (!await this.facilityDropdown.isVisible()) {
      return [];
    }

    const options = await this.facilityDropdown.locator('option').allTextContents();
    return options.filter(opt => opt.trim() !== '');
  }

  /**
   * Check if facility dropdown is visible
   * @returns Promise resolving to true if visible
   */
  async hasFacilitySelection(): Promise<boolean> {
    return await this.facilityDropdown.isVisible();
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if an error message is displayed
   * @returns Promise resolving to true if error is visible
   */
  async hasError(): Promise<boolean> {
    return await this.errorMessage.isVisible();
  }

  /**
   * Check if session expired message is shown
   * @returns Promise resolving to true if session expired
   */
  async isSessionExpired(): Promise<boolean> {
    return await this.sessionExpiredMessage.isVisible();
  }

  /**
   * Check if account is locked
   * @returns Promise resolving to true if account is locked
   */
  async isAccountLocked(): Promise<boolean> {
    return await this.accountLockedMessage.isVisible();
  }

  /**
   * Check if login button is enabled
   * @returns Promise resolving to true if enabled
   */
  async isLoginButtonEnabled(): Promise<boolean> {
    return await this.loginButton.isEnabled();
  }

  /**
   * Verify that the error message contains specific text
   * @param expectedMessage - Expected error message text
   * @returns Promise resolving to true if message matches
   */
  async verifyErrorMessage(expectedMessage: string): Promise<boolean> {
    const actualMessage = await this.getErrorMessageText();
    return actualMessage.toLowerCase().includes(expectedMessage.toLowerCase());
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert login page is loaded
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.usernameInput).toBeVisible();
    await expect(this.passwordInput).toBeVisible();
    await expect(this.loginButton).toBeVisible();
  }

  /**
   * Assert error message is displayed
   * @param expectedText - Optional expected error text
   */
  async expectError(expectedText?: string): Promise<void> {
    await expect(this.errorMessage).toBeVisible();
    if (expectedText) {
      await expect(this.errorMessage).toContainText(expectedText);
    }
  }

  /**
   * Assert no error is displayed
   */
  async expectNoError(): Promise<void> {
    await expect(this.errorMessage).not.toBeVisible();
  }

  /**
   * Assert user is logged out (on login page)
   */
  async expectLoggedOut(): Promise<void> {
    await expect(this.page).toHaveURL(this.urlPattern);
  }
}
