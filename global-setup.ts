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
    await page.goto(envConfig.baseURL + '/login');

    // Perform login - CUSTOMIZE THESE SELECTORS FOR YOUR APP
    await page.getByLabel('Username').fill(credentials.username);
    await page.getByLabel('Password').fill(credentials.password);
    await page.getByRole('button', { name: 'Login' }).click();

    // Wait for successful login (customize this selector)
    await page.waitForURL('**/dashboard', { timeout: 30000 });
    await page.waitForLoadState('networkidle');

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
