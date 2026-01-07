import { test as base, Page } from '@playwright/test';
import { LoginPage } from '../pages/login.page';
import { Redoc } from '../pages/redoc';
import { ElbowForearmPage } from '../pages/docViewer/documents/ElbowForearmPage';
import { AllergyListPage } from '../pages/docViewer/documents/AllergyListPage';

type AuthFixtures = {
  authenticatedPage: Page;
  loginAsAdmin: Page;
  loginAsClinician: Page;
};

// Page Object fixtures
type PageObjectFixtures = {
  loginPage: LoginPage;
  redocPage: Redoc;
  elbowForearmPage: ElbowForearmPage;
  allergyListPage: AllergyListPage;
};

export const test = base.extend<AuthFixtures & PageObjectFixtures>({
  // Default authenticated page (uses saved auth state)
  authenticatedPage: async ({ page }, use) => {
    // Page already has auth state from playwright.config.ts
    await page.goto('/dashboard');
    await use(page);
  },

  // Login as admin on-demand (without using saved state)
  loginAsAdmin: async ({ browser }, use) => {
    const context = await browser.newContext({
      viewport: null, // Use null for full screen
    });

    const page = await context.newPage();
    const loginPage = new LoginPage(page);
    
    const ENV = process.env.ENV || 'dev';
    const envConfig = require(`../config/${ENV}.config`).default;
    
    await loginPage.login(
      envConfig.users.admin.username,
      envConfig.users.admin.password
    );
    
    await use(page);
    await context.close();
  },

  // Login as clinician on-demand (without using saved state)
  loginAsClinician: async ({ browser }, use) => {
    const context = await browser.newContext({
      viewport: null, // Use null for full screen
    });
    const page = await context.newPage();
    const loginPage = new LoginPage(page);
    
    const ENV = process.env.ENV || 'dev';
    const envConfig = require(`../config/${ENV}.config`).default;
    
    await loginPage.login(
      envConfig.users.clinician.username,
      envConfig.users.clinician.password
    );
    
    await use(page);
    await context.close();
  },

  // Page Object Fixtures
  loginPage: async ({ page }, use) => {
    const loginPage = new LoginPage(page);
    await use(loginPage);
  },

  redocPage: async ({ page }, use) => {
    const redocPage = new Redoc(page);
    await use(redocPage);
  },

  elbowForearmPage: async ({ page }, use) => {
    const elbowForearmPage = new ElbowForearmPage(page);
    await use(elbowForearmPage);
  },

  allergyListPage: async ({ page }, use) => {
    const allergyListPage = new AllergyListPage(page);
    await use(allergyListPage);
  },
});

export { expect } from '@playwright/test';
