/**
 * @file header.page.ts
 * @description Page Object for the application header with user menu, notifications, and global actions.
 * Handles top bar interactions including user profile, logout, facility info, and notifications.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/App/NotificationContainer.vue
 * - xfit/NetHealth.EHR.Web/App/Components/App/NotificationSnackbar.vue
 * - xfit/NetHealth.EHR.Web/Views/Shared/_Layout.cshtml (login-bar structure)
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/PatientPortal/PPHeaderPageObjects.cs
 * - Test.Automation/Test.Automation.Core/PageObjects/CalendarPageObjects.cs (LogoutLink)
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Interface for user profile information
 */
export interface UserProfile {
  username: string;
  displayName?: string;
  facility?: string;
  role?: string;
}

/**
 * Page Object for application header functionality.
 * Handles user menu, notifications, facility display, and global header actions.
 *
 * @example
 * ```typescript
 * const header = new HeaderPage(page);
 * await header.openUserMenu();
 * await header.logout();
 * ```
 */
export class HeaderPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern - header is present on all authenticated pages */
  readonly urlPattern = /.*/;

  // ============================================
  // LOCATORS - Top Bar / Login Bar
  // ============================================

  /** Top bar container */
  readonly topBar: Locator;

  /** Login bar container */
  readonly loginBar: Locator;

  /** Current username display */
  readonly usernameDisplay: Locator;

  /** Current facility display */
  readonly facilityDisplay: Locator;

  /** Current date/time display */
  readonly dateTimeDisplay: Locator;

  // ============================================
  // LOCATORS - User Menu
  // ============================================

  /** User menu dropdown trigger */
  readonly userMenuTrigger: Locator;

  /** User menu dropdown container */
  readonly userMenuDropdown: Locator;

  /** My Profile menu option */
  readonly myProfileOption: Locator;

  /** Change Password menu option */
  readonly changePasswordOption: Locator;

  /** User Settings menu option */
  readonly userSettingsOption: Locator;

  /** Activity Log menu option */
  readonly activityLogOption: Locator;

  /** Logout link - Migrated from Selenium: By.XPath("//span[@class='login-bar-link' and text()='log out']") */
  readonly logoutLink: Locator;

  /** Logout confirmation dialog */
  readonly logoutConfirmDialog: Locator;

  /** Logout confirm button */
  readonly logoutConfirmButton: Locator;

  /** Logout cancel button */
  readonly logoutCancelButton: Locator;

  // ============================================
  // LOCATORS - Notifications
  // ============================================

  /** Notification bell icon */
  readonly notificationBell: Locator;

  /** Notification badge count */
  readonly notificationBadge: Locator;

  /** Notification dropdown/panel */
  readonly notificationPanel: Locator;

  /** Individual notification items */
  readonly notificationItems: Locator;

  /** Clear all notifications button */
  readonly clearNotificationsButton: Locator;

  /** Snackbar notification (toast) */
  readonly snackbar: Locator;

  /** Snackbar message text */
  readonly snackbarMessage: Locator;

  /** Snackbar dismiss button */
  readonly snackbarDismiss: Locator;

  // ============================================
  // LOCATORS - Help & Support
  // ============================================

  /** Help icon/button */
  readonly helpButton: Locator;

  /** Help dropdown menu */
  readonly helpMenu: Locator;

  /** Documentation link */
  readonly documentationLink: Locator;

  /** Support link */
  readonly supportLink: Locator;

  /** About link */
  readonly aboutLink: Locator;

  // ============================================
  // LOCATORS - Global Search
  // ============================================

  /** Global search input */
  readonly globalSearchInput: Locator;

  /** Global search button */
  readonly globalSearchButton: Locator;

  /** Global search results */
  readonly globalSearchResults: Locator;

  // ============================================
  // LOCATORS - Print
  // ============================================

  /** Print button */
  readonly printButton: Locator;

  constructor(page: Page) {
    super(page);

    // Top Bar / Login Bar
    this.topBar = page.locator('.top-bar, .header-bar, header');
    this.loginBar = page.locator('.login-bar, .user-bar');
    this.usernameDisplay = page.locator('.login-bar-link, .username-display, [data-testid="username"]');
    this.facilityDisplay = page.locator('.facility-name, .facility-display, [data-testid="facility"]');
    this.dateTimeDisplay = page.locator('.current-date, .datetime-display');

    // User Menu
    this.userMenuTrigger = page.locator('.user-menu-trigger, .login-bar-link, .dropdown-toggle.portal-navbar-username');
    this.userMenuDropdown = page.locator('.user-menu-dropdown, .dropdown-menu, [role="menu"]');
    this.myProfileOption = page.getByRole('menuitem', { name: /my profile/i }).or(page.locator('a').filter({ hasText: /my profile/i }));
    this.changePasswordOption = page.getByRole('menuitem', { name: /change password/i }).or(page.locator('a').filter({ hasText: /change password/i }));
    this.userSettingsOption = page.getByRole('menuitem', { name: /settings|preferences/i }).or(page.locator('a').filter({ hasText: /settings/i }));
    this.activityLogOption = page.getByRole('menuitem', { name: /activity log/i }).or(page.locator('a').filter({ hasText: /activity log/i }));
    this.logoutLink = page.locator('.login-bar-link').filter({ hasText: /log out/i }).or(page.getByRole('link', { name: /log out/i }));
    this.logoutConfirmDialog = page.locator('.logout-confirm, .v-dialog--active').filter({ has: page.locator('text=/log out|confirm/i') });
    this.logoutConfirmButton = page.locator('a.button, button').filter({ hasText: 'Yes' }).or(page.getByRole('button', { name: 'Yes' }));
    this.logoutCancelButton = page.locator('a.button, button').filter({ hasText: 'No' }).or(page.getByRole('button', { name: 'No' }));

    // Notifications
    this.notificationBell = page.locator('.notification-bell, .fa-bell, [data-testid="notifications"]');
    this.notificationBadge = page.locator('.notification-badge, .v-badge__badge, .badge');
    this.notificationPanel = page.locator('.notification-panel, .notifications-dropdown');
    this.notificationItems = this.notificationPanel.locator('.notification-item, .v-list-item');
    this.clearNotificationsButton = page.getByRole('button', { name: /clear all|dismiss all/i });
    this.snackbar = page.locator('.v-snack, [role="status"], .toast-notification, .notification-snackbar');
    this.snackbarMessage = this.snackbar.locator('.v-snack__content, .notify-body, .snackbar-message');
    this.snackbarDismiss = this.snackbar.locator('.v-snack__action button, .dismiss-button');

    // Help & Support
    this.helpButton = page.locator('.help-button, .fa-question-circle, [data-nav="help"]');
    this.helpMenu = page.locator('.help-menu, .help-dropdown');
    this.documentationLink = page.getByRole('link', { name: /documentation|docs/i });
    this.supportLink = page.getByRole('link', { name: /support|contact/i });
    this.aboutLink = page.getByRole('link', { name: /about/i });

    // Global Search
    this.globalSearchInput = page.locator('.global-search input, #global-search, [data-testid="global-search"]');
    this.globalSearchButton = page.locator('.global-search button, .search-submit');
    this.globalSearchResults = page.locator('.global-search-results, .search-results');

    // Print
    this.printButton = page.locator('.print-button, [aria-label="Print"], .fa-print');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Check if the header is loaded
   * @returns Promise resolving to true if header is visible
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.topBar.or(this.loginBar).waitFor({ state: 'visible', timeout: 5000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // ACTIONS - User Menu
  // ============================================

  /**
   * Open the user menu dropdown
   */
  async openUserMenu(): Promise<void> {
    const isOpen = await this.userMenuDropdown.isVisible().catch(() => false);
    if (!isOpen) {
      await this.userMenuTrigger.click();
      await this.userMenuDropdown.waitFor({ state: 'visible', timeout: 5000 }).catch(() => {});
    }
  }

  /**
   * Close the user menu dropdown
   */
  async closeUserMenu(): Promise<void> {
    if (await this.userMenuDropdown.isVisible()) {
      await this.page.keyboard.press('Escape');
      await this.userMenuDropdown.waitFor({ state: 'hidden', timeout: 3000 }).catch(() => {});
    }
  }

  /**
   * Navigate to My Profile page
   */
  async goToMyProfile(): Promise<void> {
    await this.openUserMenu();
    await this.clickElement(this.myProfileOption);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Change Password page
   */
  async goToChangePassword(): Promise<void> {
    await this.openUserMenu();
    await this.clickElement(this.changePasswordOption);
    await this.waitForNavigation();
  }

  /**
   * Navigate to User Settings
   */
  async goToUserSettings(): Promise<void> {
    await this.openUserMenu();
    await this.clickElement(this.userSettingsOption);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Activity Log
   */
  async goToActivityLog(): Promise<void> {
    await this.openUserMenu();
    await this.clickElement(this.activityLogOption);
    await this.waitForNavigation();
  }

  /**
   * Perform logout from the application
   * @param confirmLogout - Whether to confirm logout dialog (default: true)
   */
  async logout(confirmLogout: boolean = true): Promise<void> {
    await this.clickElement(this.logoutLink);

    // Handle confirmation dialog if present
    try {
      await this.logoutConfirmDialog.waitFor({ state: 'visible', timeout: 3000 });
      if (confirmLogout) {
        await this.logoutConfirmButton.click();
      } else {
        await this.logoutCancelButton.click();
        return;
      }
    } catch {
      // No confirmation dialog, continue
    }

    await this.waitForNavigation();
  }

  // ============================================
  // ACTIONS - Notifications
  // ============================================

  /**
   * Open the notifications panel
   */
  async openNotifications(): Promise<void> {
    if (!await this.notificationPanel.isVisible()) {
      await this.notificationBell.click();
      await this.notificationPanel.waitFor({ state: 'visible', timeout: 5000 }).catch(() => {});
    }
  }

  /**
   * Close the notifications panel
   */
  async closeNotifications(): Promise<void> {
    if (await this.notificationPanel.isVisible()) {
      await this.page.keyboard.press('Escape');
      await this.notificationPanel.waitFor({ state: 'hidden', timeout: 3000 }).catch(() => {});
    }
  }

  /**
   * Clear all notifications
   */
  async clearAllNotifications(): Promise<void> {
    await this.openNotifications();
    if (await this.clearNotificationsButton.isVisible()) {
      await this.clearNotificationsButton.click();
    }
  }

  /**
   * Click on a specific notification by index
   * @param index - Zero-based index of the notification
   */
  async clickNotification(index: number): Promise<void> {
    await this.openNotifications();
    const notification = this.notificationItems.nth(index);
    await this.clickElement(notification);
  }

  /**
   * Dismiss the current snackbar notification
   */
  async dismissSnackbar(): Promise<void> {
    if (await this.snackbar.isVisible()) {
      if (await this.snackbarDismiss.isVisible()) {
        await this.snackbarDismiss.click();
      }
      await this.snackbar.waitFor({ state: 'hidden', timeout: 5000 }).catch(() => {});
    }
  }

  /**
   * Wait for snackbar to appear and get its message
   * @param timeout - Maximum time to wait in milliseconds
   * @returns Promise resolving to snackbar message text
   */
  async waitForSnackbarAndGetMessage(timeout: number = 10000): Promise<string> {
    await this.snackbar.waitFor({ state: 'visible', timeout });
    return await this.snackbarMessage.textContent() || '';
  }

  // ============================================
  // ACTIONS - Help
  // ============================================

  /**
   * Open the help menu
   */
  async openHelpMenu(): Promise<void> {
    await this.helpButton.click();
    await this.helpMenu.waitFor({ state: 'visible', timeout: 5000 }).catch(() => {});
  }

  /**
   * Navigate to documentation
   */
  async goToDocumentation(): Promise<void> {
    await this.openHelpMenu();
    await this.documentationLink.click();
  }

  /**
   * Navigate to support page
   */
  async goToSupport(): Promise<void> {
    await this.openHelpMenu();
    await this.supportLink.click();
  }

  // ============================================
  // ACTIONS - Global Search
  // ============================================

  /**
   * Perform a global search
   * @param searchTerm - Text to search for
   */
  async globalSearch(searchTerm: string): Promise<void> {
    await this.globalSearchInput.fill(searchTerm);
    await this.globalSearchButton.click();
    await this.globalSearchResults.waitFor({ state: 'visible', timeout: 10000 }).catch(() => {});
  }

  // ============================================
  // ACTIONS - Print
  // ============================================

  /**
   * Click the print button
   */
  async clickPrint(): Promise<void> {
    await this.printButton.click();
  }

  // ============================================
  // GETTERS - User Information
  // ============================================

  /**
   * Get the currently logged in username
   * @returns Promise resolving to username string
   */
  async getUsername(): Promise<string> {
    return await this.usernameDisplay.textContent() || '';
  }

  /**
   * Get the current facility name
   * @returns Promise resolving to facility name string
   */
  async getFacilityName(): Promise<string> {
    if (await this.facilityDisplay.isVisible()) {
      return await this.facilityDisplay.textContent() || '';
    }
    return '';
  }

  /**
   * Get current user profile information
   * @returns Promise resolving to UserProfile object
   */
  async getUserProfile(): Promise<UserProfile> {
    return {
      username: await this.getUsername(),
      facility: await this.getFacilityName()
    };
  }

  // ============================================
  // GETTERS - Notifications
  // ============================================

  /**
   * Get the notification count from badge
   * @returns Promise resolving to notification count
   */
  async getNotificationCount(): Promise<number> {
    if (await this.notificationBadge.isVisible()) {
      const text = await this.notificationBadge.textContent();
      return parseInt(text || '0', 10);
    }
    return 0;
  }

  /**
   * Get all notification messages
   * @returns Promise resolving to array of notification messages
   */
  async getNotificationMessages(): Promise<string[]> {
    await this.openNotifications();
    const count = await this.notificationItems.count();
    const messages: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await this.notificationItems.nth(i).textContent();
      if (text) {
        messages.push(text.trim());
      }
    }

    await this.closeNotifications();
    return messages;
  }

  /**
   * Get current snackbar message
   * @returns Promise resolving to snackbar message or empty string
   */
  async getSnackbarMessage(): Promise<string> {
    if (await this.snackbar.isVisible()) {
      return await this.snackbarMessage.textContent() || '';
    }
    return '';
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if user is logged in (header shows user info)
   * @returns Promise resolving to true if logged in
   */
  async isLoggedIn(): Promise<boolean> {
    return await this.usernameDisplay.isVisible() || await this.logoutLink.isVisible();
  }

  /**
   * Check if notifications badge is visible
   * @returns Promise resolving to true if badge is visible
   */
  async hasNotifications(): Promise<boolean> {
    return await this.notificationBadge.isVisible();
  }

  /**
   * Check if snackbar is currently visible
   * @returns Promise resolving to true if snackbar is visible
   */
  async isSnackbarVisible(): Promise<boolean> {
    return await this.snackbar.isVisible();
  }

  /**
   * Check if user menu is open
   * @returns Promise resolving to true if menu is open
   */
  async isUserMenuOpen(): Promise<boolean> {
    return await this.userMenuDropdown.isVisible();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert header is visible
   */
  async expectHeaderVisible(): Promise<void> {
    await expect(this.topBar.or(this.loginBar)).toBeVisible();
  }

  /**
   * Assert user is logged in as specific user
   * @param expectedUsername - Expected username
   */
  async expectLoggedInAs(expectedUsername: string): Promise<void> {
    await expect(this.usernameDisplay).toContainText(expectedUsername);
  }

  /**
   * Assert snackbar shows specific message
   * @param expectedMessage - Expected message text
   */
  async expectSnackbarMessage(expectedMessage: string): Promise<void> {
    await expect(this.snackbar).toBeVisible();
    await expect(this.snackbarMessage).toContainText(expectedMessage);
  }

  /**
   * Assert notification count matches expected
   * @param expectedCount - Expected notification count
   */
  async expectNotificationCount(expectedCount: number): Promise<void> {
    const count = await this.getNotificationCount();
    expect(count).toBe(expectedCount);
  }

  /**
   * Assert no notifications
   */
  async expectNoNotifications(): Promise<void> {
    await expect(this.notificationBadge).not.toBeVisible();
  }
}
