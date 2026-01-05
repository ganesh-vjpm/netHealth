import { chromium, FullConfig } from '@playwright/test';
import path from 'path';
import fs from 'fs';
import dotenv from 'dotenv';

dotenv.config();

const ENV = process.env.ENV || 'dev';
const envConfig = require(`./config/${ENV}.config`).default;

async function globalSetup(config: FullConfig) {
  console.log(`🚀 Starting global setup for ${envConfig.name} environment...`);

  // Ensure auth directory exists
  const authDir = path.join(__dirname, 'auth');
  if (!fs.existsSync(authDir)) {
    fs.mkdirSync(authDir, { recursive: true });
  }

  // Setup authentication states for Redoc application
  console.log('\n📋 Setting up Redoc authentication...');
  await setupAuth('redoc-admin', envConfig.redoc.users.admin, envConfig.redoc.baseURL, 'SQA');
  
  // Setup authentication states for WoundCare application
  console.log('\n📋 Setting up WoundCare authentication...');
  await setupAuth('wc-admin', envConfig.wc.users.admin, envConfig.wc.baseURL, 'SQA_WC');

  console.log('\n✅ Global setup completed successfully!');
}

async function setupAuth(userType: string, credentials: { username: string; password: string }, baseURL: string, facility: string) {
  const authFile = path.join(__dirname, 'auth', `${userType}-auth.json`);

  console.log(`🔐 Setting up ${userType} authentication for ${baseURL} with facility ${facility}...`);

  const browser = await chromium.launch();
  const context = await browser.newContext();
  const page = await context.newPage();

  try {
    // Navigate to login page
    await page.goto(baseURL);

    // Step 1: Enter username and password
    await page.getByRole('textbox', { name: 'Username:' }).fill(credentials.username);
    await page.getByRole('textbox', { name: 'Password:' }).fill(credentials.password);
    await page.getByRole('button', { name: 'Login' }).click();

    // Step 2: Select facility if present (only for applications that have facility selection)
    const facilityDropdown = page.getByRole('combobox', { name: 'Facility:' });
    const isFacilityVisible = await facilityDropdown.isVisible().catch(() => false);
    
    if (isFacilityVisible) {
      await facilityDropdown.waitFor({ state: 'visible', timeout: 10000 });
      await facilityDropdown.selectOption(facility);
      await page.getByRole('button', { name: 'Login' }).click();
    }

    // Wait for successful login - wait for the main app to load
    await page.waitForTimeout(5000);
    
    // Check for common post-login indicators
    const addButton = page.locator('a').filter({ hasText: /^Add$/ });
    const isAddButtonVisible = await addButton.isVisible().catch(() => false);
    
    if (isAddButtonVisible) {
      await addButton.waitFor({ state: 'visible', timeout: 30000 });
    } else {
      // For apps without Add button, wait for URL change or other indicator
      await page.waitForLoadState('networkidle', { timeout: 30000 });
    }

    // Save authentication state
    await context.storageState({ path: authFile });
    console.log(`✅ ${userType} auth state saved to ${authFile}`);

  } catch (error) {
    console.error(`❌ Failed to setup ${userType} authentication:`, error);
    throw error;
  } finally {
    await context.close();
    await browser.close();
  }
}

export default globalSetup;
