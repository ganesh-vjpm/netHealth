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

  // Setup authentication states for different user types
  await setupAuth('admin', envConfig.users.admin);
  await setupAuth('clinician', envConfig.users.clinician);

  console.log('✅ Global setup completed successfully!');
}

async function setupAuth(userType: string, credentials: { username: string; password: string }) {
  const authFile = path.join(__dirname, 'auth', `${userType}-auth.json`);

  console.log(`🔐 Setting up ${userType} authentication...`);

  const browser = await chromium.launch();
  const context = await browser.newContext();
  const page = await context.newPage();

  try {
    // Navigate to login page
    await page.goto(envConfig.baseURL);

    // Step 1: Enter username and password
    await page.getByRole('textbox', { name: 'Username:' }).fill(credentials.username);
    await page.getByRole('textbox', { name: 'Password:' }).fill(credentials.password);
    await page.getByRole('button', { name: 'Login' }).click();

    // Step 2: Select facility and complete login
    const facilityDropdown = page.getByRole('combobox', { name: 'Facility:' });
    await facilityDropdown.waitFor({ state: 'visible', timeout: 10000 });
    await facilityDropdown.selectOption('SQA');
    await page.getByRole('button', { name: 'Login' }).click();

    // Wait for successful login - wait for the main app to load
    // Check for the Add button or patient search which indicates successful login
    await page.waitForTimeout(5000);
    const addButton = page.locator('a').filter({ hasText: /^Add$/ });
    await addButton.waitFor({ state: 'visible', timeout: 30000 });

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
