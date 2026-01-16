# CLAUDE.md - NetHealth xFit Test Automation Framework

This file provides context for Claude Code when working on this repository. Keep this file updated as the project evolves.

---

## Project Overview

**Project Name:** NetHealth xFit Test Automation Framework
**Repository:** `https://dev.azure.com/nethealth/xfit/_git/NetHealth.xfit.Tests.Automation`
**Purpose:** End-to-end automated testing for NetHealth's xFit healthcare EMR/EHR platform
**Primary Applications:**
- **ReDoc** - Clinical document management and workflow system
- **WoundExpert** - Wound care management module

---

## Technology Stack

| Component | Technology | Version |
|-----------|------------|---------|
| Test Framework | Playwright | 1.57.0 |
| Language | TypeScript | 5.9.3 |
| Runtime | Node.js | 18+ |
| Module System | CommonJS | - |
| Reporting | Allure | 2.34.1 |
| Test Data | Faker.js | 10.1.0 |
| Date Utilities | date-fns | 4.1.0 |

---

## Project Structure

```
NetHealth.xfit.Tests.Automation/
├── playwright.config.ts          # Main configuration
├── global-setup.ts               # Pre-test authentication
├── global-teardown.ts            # Post-test cleanup
├── tsconfig.json                 # TypeScript config
├── package.json                  # Dependencies & scripts
├── .env / .env.example           # Environment variables
│
├── pages/                        # Page Object Models (241 files)
│   ├── base.page.ts              # Abstract base class - ALL pages extend this
│   ├── login.page.ts             # Legacy login page
│   ├── index.ts                  # Barrel exports
│   ├── common/                   # Shared pages (WoundExpert & ReDoc)
│   │   ├── components/           # Reusable UI components
│   │   │   └── vuetify/          # Vuetify-specific wrappers
│   │   ├── login.page.ts
│   │   ├── navigation.page.ts
│   │   └── ...
│   ├── Redoc/                    # ReDoc-specific pages
│   │   ├── Documents/            # 90+ clinical document POMs
│   │   ├── DocViewer/            # Document viewer pages
│   │   ├── CalendarHome.ts
│   │   ├── AddPatient.ts
│   │   ├── PatientDashboard.ts
│   │   ├── DocumentBase.ts       # Base for document pages
│   │   └── ...
│   └── woundexpert/              # WoundExpert-specific pages
│       ├── patient/
│       ├── encounters/
│       ├── documents/
│       ├── clinical/
│       ├── billing/
│       └── admin/
│
├── tests/                        # Test specifications (91 files)
│   └── Redoc/
│       └── DocViewer/
│           ├── NewUI/            # New document viewer tests (65)
│           └── OldUI/            # Legacy UI tests (26)
│
├── fixtures/                     # Custom Playwright fixtures
│   ├── auth.fixture.ts           # Authentication fixtures
│   └── data.fixture.ts           # Test data fixtures
│
├── utils/                        # Utility functions
│   ├── test-data-generator.ts    # Faker-based data generation
│   ├── randomUtils.ts            # Random name generation
│   └── page-helpers.ts           # Common page helpers
│
├── config/                       # Environment configs
│   ├── dev.config.ts
│   ├── staging.config.ts
│   └── prod.config.ts
│
├── data/                         # Test data
│   ├── dev/staging/prod/         # Per-environment data
│   └── document-test-configs.ts  # Document type configs
│
└── auth/                         # Stored auth states
    ├── redoc-admin-auth.json
    └── wc-admin-auth.json
```

---

## Key Files Reference

### Base Page Class (`pages/base.page.ts`)

All page objects extend `BasePage`. Key features:

**Common Locators (available to all pages):**
- `loadingSpinner` - Various loading indicators
- `loadingOverlay` - Full-page loading overlays
- `progressBar` - Linear progress indicators
- `toastNotification` - Vuetify snackbars/toasts
- `errorMessage` - Error alerts

**Abstract Methods (must implement in child classes):**
```typescript
abstract get urlPattern(): RegExp;    // URL regex for the page
abstract isLoaded(): Promise<boolean>; // Verify page is loaded
```

**Common Methods:**
- `goto(path)` - Navigate to URL
- `waitForPageLoad()` - Wait for network idle + loading
- `waitForLoadingToComplete(timeout)` - Wait for spinners
- `waitForNetworkIdle(timeout)` - Wait for network idle
- `waitForApiResponse(urlPattern, timeout)` - Wait for specific API
- `waitForDOMStable(timeout)` - Wait for DOM stability
- `getToastMessage()` - Get notification text
- `waitForToastWithText(text)` - Wait for specific toast
- `hasError()` / `getErrorMessages()` - Error handling
- `fillInput(locator, text)` - Fill form fields
- `enterDateField(locator, text)` - Handle date inputs
- `findAndSelectDropdownValue(value)` - Vuetify dropdown selection
- `takeScreenshot(name)` - Capture screenshots

### Playwright Config (`playwright.config.ts`)

**Key Settings:**
- Test timeout: 60 seconds
- Assertion timeout: 10 seconds
- Viewport: 1920x1080
- Navigation timeout: 30 seconds
- Action timeout: 15 seconds
- Retries: 2 in CI, 0 locally
- Workers: 2 in CI, unlimited locally

**Projects:**
- `chromium` (default) - Uses `auth/redoc-admin-auth.json`
- `firefox`, `webkit` - Desktop browsers
- `mobile-chrome`, `mobile-safari` - Mobile devices
- `smoke`, `regression`, `critical`, `ai-generated` - Tagged suites
- `api` - API testing (no browser)

---

## Test Patterns

### Standard Test Structure
```typescript
import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { RandomUtils } from '../../../../utils/randomUtils';
// ... other imports

test('Document Testing', async ({ page }) => {
  // 1. Initialize Page Objects
  const calendarHome = new CalendarHome(page);

  // 2. Generate Test Data
  const patientFName = RandomUtils.generateFirstName();
  const patientLName = RandomUtils.generateLastName();

  // 3. Navigate
  await page.goto(devConfig.redoc.baseURL);

  // 4. Perform Actions
  await calendarHome.navAddPatient();

  // 5. Verify Results
  // ...
});
```

### Test Tagging
```typescript
test('@smoke @critical - Login flow', async ({ page }) => { ... });
test('@regression - Full workflow', async ({ page }) => { ... });
test('@ai-generated - Generated test', async ({ page }) => { ... });
test('@prod-safe - Safe for production', async ({ page }) => { ... });
```

---

## NPM Scripts

```bash
# Test Execution
npm test                    # Run all tests
npm run test:smoke          # Run @smoke tagged tests
npm run test:regression     # Run regression tests
npm run test:ui             # Run with Playwright UI
npm run test:headed         # Run with visible browser
npm run test:debug          # Run in debug mode

# Browser Specific
npm run test:chromium
npm run test:firefox
npm run test:webkit

# Environment Specific
npm run test:dev
npm run test:staging
npm run test:prod           # Uses @prod-safe tag only

# Reporting
npm run report              # Open Playwright HTML report
npm run report:allure       # Generate and open Allure report

# Setup
npm run install:browsers    # Install browser dependencies
npm run codegen             # Launch Playwright codegen
```

---

## Environment Configuration

### Environment Variables (`.env`)
```env
ENV=dev                                          # dev | staging | prod
REDOC_BASE_URL=https://redoc-integration.nhsinc.com/
REDOC_ADMIN_USER=mganesh
REDOC_ADMIN_PASS=Simplify!1234
WC_BASE_URL=https://wc-integration.nhsinc.com/
WC_ADMIN_USER=pbiswas
WC_ADMIN_PASS=Simplify!1234
```

### Config Structure (`config/dev.config.ts`)
```typescript
export default {
  name: 'Development',
  redoc: {
    baseURL: process.env.REDOC_BASE_URL || 'https://redoc-integration.nhsinc.com/',
    users: {
      admin: { username: '...', password: '...' }
    }
  },
  wc: {
    baseURL: process.env.WC_BASE_URL || 'https://wc-integration.nhsinc.com/',
    users: {
      admin: { username: '...', password: '...' }
    }
  },
  timeout: 30000,
  retries: 1,
};
```

---

## Page Object Model Guidelines

### Creating New Pages

1. **Extend BasePage**
```typescript
import { Page, Locator } from '@playwright/test';
import { BasePage } from '../base.page';

export class MyNewPage extends BasePage {
  // Locators as readonly properties
  readonly pageTitle: Locator;
  readonly submitButton: Locator;

  constructor(page: Page) {
    super(page);
    this.pageTitle = page.getByRole('heading', { level: 1 });
    this.submitButton = page.getByRole('button', { name: 'Submit' });
  }

  get urlPattern(): RegExp {
    return /\/my-page/;
  }

  async isLoaded(): Promise<boolean> {
    return await this.pageTitle.isVisible();
  }

  // Action methods
  async submit(): Promise<void> {
    await this.submitButton.click();
    await this.waitForLoadingToComplete();
  }
}
```

2. **Locator Priority (Playwright Best Practices)**
```typescript
// Priority 1: Role-based (PREFERRED)
page.getByRole('button', { name: 'Submit' })
page.getByRole('textbox', { name: 'Email' })
page.getByLabel('Patient Name')

// Priority 2: Test IDs
page.getByTestId('patient-search-input')
page.locator('[data-testid="save-button"]')

// Priority 3: CSS Selectors
page.locator('.v-data-table')
page.locator('.v-select__selections')

// Priority 4: XPath (last resort)
page.locator('xpath=//div[contains(@class, "widget")]//button')
```

3. **Vuetify Component Mapping**

| Vuetify Component | Playwright Locator |
|-------------------|-------------------|
| `v-btn` | `getByRole('button', { name: '...' })` |
| `v-text-field` | `getByLabel('...')` or `getByPlaceholder('...')` |
| `v-select` | `getByRole('combobox', { name: '...' })` |
| `v-autocomplete` | `getByRole('combobox', { name: '...' })` |
| `v-checkbox` | `getByRole('checkbox', { name: '...' })` |
| `v-data-table` | `getByRole('table')` or `.v-data-table` |
| `v-dialog` | `getByRole('dialog')` or `.v-dialog--active` |
| `v-tabs` | `getByRole('tablist')` |
| `v-tab` | `getByRole('tab', { name: '...' })` |

---

## Utility Functions

### Random Data Generation
```typescript
import { RandomUtils } from '../utils/randomUtils';

RandomUtils.generateFirstName()   // Random first name
RandomUtils.generateLastName()    // Random last name
RandomUtils.generateFullName()    // Random full name
```

### Test Data Generator
```typescript
import { TestDataGenerator } from '../utils/test-data-generator';

TestDataGenerator.generatePatient()       // Fake patient data
TestDataGenerator.generateEncounterNote() // Fake encounter
TestDataGenerator.generateAppointment()   // Fake appointment
TestDataGenerator.generateUniqueId(prefix) // Unique IDs
```

---

## Authentication

**Global Setup Flow:**
1. `global-setup.ts` runs before all tests
2. Authenticates with both ReDoc and WoundExpert
3. Stores auth state in `auth/` directory
4. Tests reuse stored auth (no login per test)

**Auth State Files:**
- `auth/redoc-admin-auth.json` - ReDoc admin session
- `auth/wc-admin-auth.json` - WoundExpert admin session

---

## Related Repositories

| Repository | Purpose |
|------------|---------|
| `xfit` | Main application source code (locator analysis) |
| `Test.Automation` | Selenium legacy tests (migration reference) |
| `NetHealth.Xfit.DocumentViewers` | Document type definitions |

---

## CI/CD (Azure Pipelines)

**Pipeline Stages:**
1. **Quick Validation** - Smoke tests on every commit
2. **Comprehensive Validation** - Full regression after smoke passes

**Triggers:**
- Commits to: main, develop, release/*
- Pull requests to: main, develop

---

## Code Style & Conventions

- **File naming:** `kebab-case.page.ts`, `kebab-case.component.ts`
- **Class naming:** `PascalCase` (e.g., `PatientDashboard`)
- **Method naming:** `camelCase` (e.g., `navAddPatient`)
- **Locator naming:** `camelCase` as readonly properties
- **Test naming:** Descriptive with optional tags `@smoke`, `@regression`

---

## Common Workflows

### Adding a New Document Test
1. Create POM in `pages/Redoc/Documents/NewDocument.ts`
2. Create DocViewer POM in `pages/Redoc/DocViewer/NewDocViewer/NewDocViewer.ts`
3. Create test in `tests/Redoc/DocViewer/NewUI/newdocument.spec.ts`
4. Follow existing pattern from similar document tests

### Adding a New WoundExpert Page
1. Identify the module (patient, clinical, billing, etc.)
2. Create POM in appropriate `pages/woundexpert/<module>/` folder
3. Extend `BasePage` and implement required abstract methods
4. Export from module's `index.ts`
5. Update `pages/woundexpert/index.ts` if needed

---

## Troubleshooting

### Common Issues

**Locators not finding elements:**
- Check for loading states - use `waitForLoadingToComplete()`
- Verify Vuetify dynamic classes (`.v-dialog--active`)
- Try `waitForDOMStable()` for Vue reactivity issues

**Authentication failures:**
- Delete `auth/*.json` files and re-run
- Check `.env` credentials
- Verify environment URLs are accessible

**Flaky tests:**
- Replace `page.waitForTimeout()` with proper waits
- Use `waitForNetworkIdle()` or `waitForApiResponse()`
- Add `waitForLoadingToComplete()` after actions

---

## Important Notes

- Never use `page.waitForTimeout()` except where absolutely necessary
- Always use BasePage wait methods for reliability
- Handle multi-page scenarios (popups) with `page.context().waitForEvent('page')`
- Clean up test data (delete created patients) at test end
- Keep page objects focused on single pages
- Assertions belong in tests, not page objects

---

## Session Context (Update as needed)

*This section can be updated during development sessions to track current work.*

**Current Focus:** (Update when starting new work)
- [ ] Area of work
- [ ] Specific tasks

**Recent Changes:** (Update after significant changes)
-

**Known Issues:** (Track ongoing issues)
-

---

*Last Updated: January 2026*
