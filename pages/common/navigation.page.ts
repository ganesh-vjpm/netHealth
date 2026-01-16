/**
 * @file navigation.page.ts
 * @description Page Object for the main navigation/menu handling in WoundExpert/xFit.
 * Handles left navigation bar, inner navigation menus, and menu item interactions.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Navigation/Inner/InnerNavigationMenu.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Navigation/Inner/Item/InnerNavigationItem.vue
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/CalendarPageObjects.cs (CalenderSideBarIcon)
 * - Test.Automation/Test.Automation.Core/PageObjects/Redoc/CalendarHome.ts (left-nav-menu selectors)
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Enum for main navigation menu items
 */
export enum MainNavItem {
  Calendar = 'calendar',
  Search = 'search',
  Add = 'add',
  Reports = 'reports',
  Admin = 'admin',
  Help = 'help'
}

/**
 * Interface for navigation menu item
 */
export interface NavigationMenuItem {
  name: string;
  action?: string;
  children?: NavigationMenuItem[];
}

/**
 * Page Object for main navigation functionality.
 * Handles both the left sidebar navigation and inner page navigation menus.
 *
 * @example
 * ```typescript
 * const navigation = new NavigationPage(page);
 * await navigation.clickCalendarIcon();
 * await navigation.selectInnerMenuItem('Schedule Visit');
 * ```
 */
export class NavigationPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern - navigation is present on all authenticated pages */
  readonly urlPattern = /.*/;

  // ============================================
  // LOCATORS - Left Navigation Bar
  // ============================================

  /** Left navigation sidebar container */
  readonly leftNavBar: Locator;

  /** Calendar icon in left nav - Migrated from Selenium: By.XPath("//div[@class = 'left-nav hide-for-medium-down']//a[@class= 'item action-icon fa fa-calendar']") */
  readonly calendarIcon: Locator;

  /** Search icon in left nav - From CalendarHome.ts: #left-nav-menu-search */
  readonly searchIcon: Locator;

  /** Add menu button in left nav */
  readonly addMenuButton: Locator;

  /** Add Patient button */
  readonly addPatientButton: Locator;

  /** Reports icon in left nav */
  readonly reportsIcon: Locator;

  /** Admin icon in left nav */
  readonly adminIcon: Locator;

  /** Help icon in left nav */
  readonly helpIcon: Locator;

  /** All left nav menu items */
  readonly leftNavItems: Locator;

  // ============================================
  // LOCATORS - Inner Navigation Menu
  // ============================================

  /** Inner navigation menu container - From InnerNavigationMenu.vue */
  readonly innerNavMenu: Locator;

  /** Inner navigation menu items */
  readonly innerNavItems: Locator;

  /** Inner navigation dropdowns */
  readonly innerNavDropdowns: Locator;

  /** Active/selected inner nav item */
  readonly activeInnerNavItem: Locator;

  // ============================================
  // LOCATORS - Add Menu Dropdown
  // ============================================

  /** Add menu dropdown container */
  readonly addMenuDropdown: Locator;

  /** Add Visit option in add menu */
  readonly addVisitOption: Locator;

  /** Add Patient option in add menu */
  readonly addPatientOption: Locator;

  /** Add Encounter option in add menu */
  readonly addEncounterOption: Locator;

  /** Add Reserved Time option in add menu */
  readonly addReservedTimeOption: Locator;

  // ============================================
  // LOCATORS - Mobile Navigation
  // ============================================

  /** Mobile menu toggle button */
  readonly mobileMenuToggle: Locator;

  /** Mobile navigation overlay */
  readonly mobileNavOverlay: Locator;

  constructor(page: Page) {
    super(page);

    // Left Navigation Bar
    this.leftNavBar = page.locator('.left-nav, [class*="left-nav"]');
    this.calendarIcon = page.locator('#left-nav-menu-calendar, .left-nav a.fa-calendar, [data-nav="calendar"]');
    this.searchIcon = page.locator('#left-nav-menu-search, .left-nav a.fa-search, [data-nav="search"]');
    this.addMenuButton = page.locator('//span[text()="Add"]/..').or(page.locator('[data-nav="add"]'));
    this.addPatientButton = page.locator('//span[text()="Add Patient"]/..').or(page.getByRole('menuitem', { name: 'Add Patient' }));
    this.reportsIcon = page.locator('#left-nav-menu-reports, .left-nav a.fa-bar-chart, [data-nav="reports"]');
    this.adminIcon = page.locator('#left-nav-menu-admin, .left-nav a.fa-cog, [data-nav="admin"]');
    this.helpIcon = page.locator('#left-nav-menu-help, .left-nav a.fa-question, [data-nav="help"]');
    this.leftNavItems = page.locator('.left-nav .item, .left-nav a.action-icon');

    // Inner Navigation Menu
    this.innerNavMenu = page.locator('#inner-nav-menu, .inner-nav, .m-inner');
    this.innerNavItems = this.innerNavMenu.locator('li > a, .inner-nav li > a');
    this.innerNavDropdowns = this.innerNavMenu.locator('li.has-dropdown');
    this.activeInnerNavItem = this.innerNavMenu.locator('li.active > a, a.active');

    // Add Menu Dropdown
    this.addMenuDropdown = page.locator('.add-menu-dropdown, [role="menu"]').filter({ has: page.locator('text=Add') });
    this.addVisitOption = page.getByRole('menuitem', { name: /Add Visit|Schedule Visit/i });
    this.addPatientOption = page.getByRole('menuitem', { name: 'Add Patient' });
    this.addEncounterOption = page.getByRole('menuitem', { name: /Add Encounter/i });
    this.addReservedTimeOption = page.getByRole('menuitem', { name: /Add Reserved Time|Reserve Time/i });

    // Mobile Navigation
    this.mobileMenuToggle = page.locator('.menu-toggle, .mobile-menu-button, [aria-label="Toggle menu"]');
    this.mobileNavOverlay = page.locator('.mobile-nav-overlay, .nav-overlay');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Check if the navigation is visible/loaded
   * @returns Promise resolving to true if loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.leftNavBar.waitFor({ state: 'visible', timeout: 5000 });
      return true;
    } catch {
      return false;
    }
  }

  // ============================================
  // ACTIONS - Left Navigation
  // ============================================

  /**
   * Click the Calendar icon in left navigation
   */
  async clickCalendarIcon(): Promise<void> {
    await this.clickElement(this.calendarIcon);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the Search icon in left navigation
   */
  async clickSearchIcon(): Promise<void> {
    await this.clickElement(this.searchIcon);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the Reports icon in left navigation
   */
  async clickReportsIcon(): Promise<void> {
    await this.clickElement(this.reportsIcon);
    await this.waitForNetworkIdle();
  }

  /**
   * Click the Admin icon in left navigation
   */
  async clickAdminIcon(): Promise<void> {
    await this.clickElement(this.adminIcon);
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate using left navigation by item name
   * @param navItem - The navigation item to click
   */
  async navigateToLeftNavItem(navItem: MainNavItem): Promise<void> {
    const itemLocator = this.page.locator(`#left-nav-menu-${navItem}, [data-nav="${navItem}"]`);
    await this.clickElement(itemLocator);
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ACTIONS - Add Menu
  // ============================================

  /**
   * Open the Add menu dropdown
   */
  async openAddMenu(): Promise<void> {
    await this.clickElement(this.addMenuButton);
    await this.addMenuDropdown.waitFor({ state: 'visible', timeout: 5000 }).catch(() => {});
  }

  /**
   * Navigate to Add Patient via Add menu
   */
  async navigateToAddPatient(): Promise<void> {
    await this.openAddMenu();
    await this.clickElement(this.addPatientOption);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Add/Schedule Visit via Add menu
   */
  async navigateToAddVisit(): Promise<void> {
    await this.openAddMenu();
    await this.clickElement(this.addVisitOption);
    await this.waitForNavigation();
  }

  /**
   * Navigate to Add Reserved Time via Add menu
   */
  async navigateToAddReservedTime(): Promise<void> {
    await this.openAddMenu();
    await this.clickElement(this.addReservedTimeOption);
    await this.waitForNavigation();
  }

  // ============================================
  // ACTIONS - Inner Navigation Menu
  // ============================================

  /**
   * Select an item from the inner navigation menu
   * @param itemName - Name of the menu item to select
   */
  async selectInnerMenuItem(itemName: string): Promise<void> {
    await this.innerNavMenu.waitFor({ state: 'visible', timeout: 10000 });
    const menuItem = this.innerNavItems.filter({ hasText: itemName }).first();
    await this.clickElement(menuItem);
    await this.waitForNetworkIdle();
  }

  /**
   * Expand an inner navigation dropdown
   * @param dropdownName - Name of the dropdown to expand
   */
  async expandInnerNavDropdown(dropdownName: string): Promise<void> {
    const dropdown = this.innerNavDropdowns.filter({ hasText: dropdownName });
    const isExpanded = await dropdown.locator('.dropdown').isVisible().catch(() => false);

    if (!isExpanded) {
      await dropdown.locator('> a').click();
      await dropdown.locator('.dropdown').waitFor({ state: 'visible' });
    }
  }

  /**
   * Select a nested item from an inner navigation dropdown
   * @param dropdownName - Name of the parent dropdown
   * @param itemName - Name of the nested item to select
   */
  async selectNestedInnerMenuItem(dropdownName: string, itemName: string): Promise<void> {
    await this.expandInnerNavDropdown(dropdownName);
    const nestedItem = this.innerNavDropdowns
      .filter({ hasText: dropdownName })
      .locator('.dropdown li a')
      .filter({ hasText: itemName });
    await this.clickElement(nestedItem);
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to Scheduler Admin settings
   */
  async navigateToSchedulerAdmin(): Promise<void> {
    await this.selectInnerMenuItem('Scheduler Admin');
  }

  /**
   * Navigate to Batch Utilities
   */
  async navigateToBatchUtilities(): Promise<void> {
    await this.selectInnerMenuItem('Batch Utilities');
  }

  // ============================================
  // ACTIONS - Mobile Navigation
  // ============================================

  /**
   * Toggle mobile menu (for responsive views)
   */
  async toggleMobileMenu(): Promise<void> {
    if (await this.mobileMenuToggle.isVisible()) {
      await this.mobileMenuToggle.click();
    }
  }

  /**
   * Check if mobile view is active
   * @returns Promise resolving to true if in mobile view
   */
  async isMobileView(): Promise<boolean> {
    return await this.mobileMenuToggle.isVisible();
  }

  // ============================================
  // GETTERS - Navigation State
  // ============================================

  /**
   * Get all visible inner navigation menu items
   * @returns Promise resolving to array of menu item names
   */
  async getInnerMenuItems(): Promise<string[]> {
    await this.innerNavMenu.waitFor({ state: 'visible', timeout: 10000 }).catch(() => {});
    const items = await this.innerNavItems.allTextContents();
    return items.map(item => item.trim()).filter(item => item !== '');
  }

  /**
   * Get the currently active/selected inner nav item
   * @returns Promise resolving to the active item name or empty string
   */
  async getActiveInnerNavItem(): Promise<string> {
    if (await this.activeInnerNavItem.isVisible()) {
      return await this.activeInnerNavItem.textContent() || '';
    }
    return '';
  }

  /**
   * Get all left navigation items
   * @returns Promise resolving to array of nav item identifiers
   */
  async getLeftNavItems(): Promise<string[]> {
    const items = await this.leftNavItems.all();
    const names: string[] = [];
    for (const item of items) {
      const id = await item.getAttribute('id');
      const dataNav = await item.getAttribute('data-nav');
      names.push(id || dataNav || await item.textContent() || '');
    }
    return names.filter(name => name !== '');
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if left navigation is visible
   * @returns Promise resolving to true if visible
   */
  async isLeftNavVisible(): Promise<boolean> {
    return await this.leftNavBar.isVisible();
  }

  /**
   * Check if inner navigation menu is visible
   * @returns Promise resolving to true if visible
   */
  async isInnerNavVisible(): Promise<boolean> {
    return await this.innerNavMenu.isVisible();
  }

  /**
   * Check if a specific inner nav item exists
   * @param itemName - Name of the item to check
   * @returns Promise resolving to true if item exists
   */
  async hasInnerMenuItem(itemName: string): Promise<boolean> {
    const item = this.innerNavItems.filter({ hasText: itemName });
    return await item.count() > 0;
  }

  /**
   * Check if Add menu is open
   * @returns Promise resolving to true if open
   */
  async isAddMenuOpen(): Promise<boolean> {
    return await this.addMenuDropdown.isVisible();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert left navigation is visible
   */
  async expectLeftNavVisible(): Promise<void> {
    await expect(this.leftNavBar).toBeVisible();
  }

  /**
   * Assert inner navigation contains specific item
   * @param itemName - Expected menu item name
   */
  async expectInnerMenuContains(itemName: string): Promise<void> {
    const item = this.innerNavItems.filter({ hasText: itemName });
    await expect(item).toBeVisible();
  }

  /**
   * Assert current page matches navigation item
   * @param expectedItem - Expected active navigation item
   */
  async expectActiveNavItem(expectedItem: string): Promise<void> {
    const activeItem = await this.getActiveInnerNavItem();
    expect(activeItem.toLowerCase()).toContain(expectedItem.toLowerCase());
  }

  /**
   * Assert Add menu options are available
   */
  async expectAddMenuOptions(): Promise<void> {
    await this.openAddMenu();
    await expect(this.addVisitOption.or(this.addPatientOption)).toBeVisible();
  }
}
