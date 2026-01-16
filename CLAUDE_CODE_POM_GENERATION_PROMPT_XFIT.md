# Claude Code Prompt: WoundExpert Playwright Page Object Model Generation

## 🎯 Objective

Generate comprehensive, production-ready Playwright Page Object Model (POM) pages for the **WoundExpert** application. This is a healthcare EMR/EHR platform built with ASP.NET Web Forms, Vue.js 2.6, Vuetify 2.5, and Knockout.js. The pages must follow Playwright best practices, use reliable locator strategies, and be maintainable for a large-scale test automation framework.

---

## 📋 Project Context

### Application Under Test
- **Application**: WoundExpert (part of NetHealth xFit platform)
- **Technology Stack**: 
  - Backend: .NET Framework 4.8, ASP.NET Web Forms, ASP.NET MVC 5
  - Frontend: Vue.js 2.6, Vuetify 2.5, Knockout.js, TypeScript
  - UI Components: Vuetify component library
- **Integration Environment URL**: `https://woundexpert-integration.nhsinc.com/`
- **User Persona**: Clinician (primary focus)

### Repository Information

| Repository | URL | Purpose |
|------------|-----|---------|
| **Playwright Test Framework** | `https://dev.azure.com/nethealth/xfit/_git/NetHealth.xfit.Tests.Automation` | Target repo for Page Objects |
| **xfit (Main Application)** | `https://dev.azure.com/nethealth/xfit/_git/xfit` | Source code for WoundExpert/ReDoc UI components |
| **Selenium Legacy Tests** | `https://dev.azure.com/nethealth/xfit/_git/Test.Automation` | Reference for existing locators |
| **Document Viewers** | `https://dev.azure.com/nethealth/xfit/_git/NetHealth.Xfit.DocumentViewers` | Document type definitions |

### Source Code Locations for Locator Analysis

All source code paths below are within the **xfit repository** (`https://dev.azure.com/nethealth/xfit/_git/xfit`):

**WebForms Components:**
- `xfit/WebApplication/DocumentEditors/` - Document editor forms
- `xfit/WebApplication/UserControls/` - Reusable user controls  
- `xfit/NetHealth.WoundExpert.Controls/` - WoundExpert-specific controls

**Vue/Knockout Components:**
- `xfit/NetHealth.EHR.Web/App/Components/` - Reusable Vue components
- `xfit/NetHealth.EHR.Web/App/Modules/` - Feature modules
- `xfit/NetHealth.EHR.Web/App/Pages/` - Page-level Vue components
- `xfit/NetHealth.EHR.Web/App/Popovers/` - Popover/modal components

> **Note:** All paths use forward slashes (`/`) for consistency. When working on Windows, these translate to backslashes in file explorer (e.g., `xfit\NetHealth.EHR.Web\App\Components\`).

---

## 🔧 Setup Instructions

### Step 1: Repository Setup

```bash
# Clone all required repositories
git clone https://dev.azure.com/nethealth/xfit/_git/NetHealth.xfit.Tests.Automation
git clone https://dev.azure.com/nethealth/xfit/_git/xfit
git clone https://dev.azure.com/nethealth/xfit/_git/Test.Automation
git clone https://dev.azure.com/nethealth/xfit/_git/NetHealth.Xfit.DocumentViewers

# Navigate to the Playwright framework
cd NetHealth.xfit.Tests.Automation

# Pull latest from main branch
git checkout main
git pull origin main

# Create feature branch
git checkout -b feature/playwright-pom-pages

# Install dependencies
npm install
```

### Step 2: Understand Existing Framework Structure

Review the existing framework structure before creating new pages:

```
NetHealth.xfit.Tests.Automation/
├── pages/                      # Page Object Models (YOUR FOCUS)
│   ├── base.page.ts           # Base page class - EXTEND THIS
│   ├── login.page.ts          # Existing login page - REVIEW FOR PATTERNS
│   ├── redoc.ts               # Existing document page - REVIEW FOR PATTERNS
│   ├── common/                # CREATE: Shared pages between WoundExpert & ReDoc
│   ├── woundexpert/           # CREATE: WoundExpert-specific pages
│   └── index.ts               # CREATE: Barrel export file
├── fixtures/                   # Custom Playwright fixtures
├── tests/                      # Test specifications
├── utils/                      # Utility functions
└── config/                     # Environment configurations
```

---

## 🏗️ Architecture Requirements

### Folder Structure to Create

```
pages/
├── base.page.ts                    # REVIEW & REFACTOR if needed
├── index.ts                        # Barrel export for all pages
├── common/                         # Shared pages (WoundExpert & ReDoc)
│   ├── index.ts
│   ├── login.page.ts              # MOVE & REFACTOR existing
│   ├── navigation.page.ts         # Main navigation/menu
│   ├── header.page.ts             # Application header
│   ├── scheduler.page.ts          # Shared scheduler component
│   ├── patient-search.page.ts     # Patient search functionality
│   ├── patient-list.page.ts       # Patient listing/grid
│   └── components/                # Shared UI components
│       ├── index.ts
│       ├── data-grid.component.ts
│       ├── date-picker.component.ts
│       ├── dropdown.component.ts
│       ├── modal.component.ts
│       ├── toast-notification.component.ts
│       └── vuetify/               # Vuetify-specific component wrappers
│           ├── v-select.component.ts
│           ├── v-autocomplete.component.ts
│           ├── v-data-table.component.ts
│           ├── v-dialog.component.ts
│           └── v-menu.component.ts
├── woundexpert/                    # WoundExpert-specific pages
│   ├── index.ts
│   ├── dashboard.page.ts
│   ├── patient/
│   │   ├── index.ts
│   │   ├── patient-demographics.page.ts
│   │   ├── patient-profile.page.ts
│   │   ├── patient-encounters.page.ts
│   │   └── patient-documents.page.ts
│   ├── encounters/
│   │   ├── index.ts
│   │   ├── encounter-list.page.ts
│   │   ├── encounter-details.page.ts
│   │   └── encounter-creation.page.ts
│   ├── documents/
│   │   ├── index.ts
│   │   ├── document-viewer.page.ts
│   │   ├── document-editor.page.ts
│   │   └── document-list.page.ts
│   ├── clinical/
│   │   ├── index.ts
│   │   ├── wound-assessment.page.ts
│   │   ├── wound-measurement.page.ts
│   │   ├── treatment-plan.page.ts
│   │   └── clinical-notes.page.ts
│   ├── billing/
│   │   ├── index.ts
│   │   ├── billing-dashboard.page.ts
│   │   ├── claims.page.ts
│   │   └── charge-capture.page.ts
│   ├── reports/
│   │   ├── index.ts
│   │   ├── reports-dashboard.page.ts
│   │   └── report-viewer.page.ts
│   └── admin/
│       ├── index.ts
│       ├── user-management.page.ts
│       ├── facility-settings.page.ts
│       └── system-settings.page.ts
```

---

## 📐 Page Object Model Standards

### Base Page Class Pattern

Review and refactor `base.page.ts` to ensure it follows this pattern:

```typescript
import { Page, Locator, expect } from '@playwright/test';

export abstract class BasePage {
  readonly page: Page;
  
  // Common elements across all pages
  protected readonly loadingSpinner: Locator;
  protected readonly toastNotification: Locator;
  protected readonly errorMessage: Locator;

  constructor(page: Page) {
    this.page = page;
    this.loadingSpinner = page.locator('[data-testid="loading-spinner"], .v-progress-circular, .loading-overlay');
    this.toastNotification = page.locator('.v-snack, .toast-notification, [role="alert"]');
    this.errorMessage = page.locator('.error-message, .v-alert--error, [data-testid="error-message"]');
  }

  /**
   * Wait for page to be fully loaded
   */
  async waitForPageLoad(): Promise<void> {
    await this.page.waitForLoadState('networkidle');
    await this.waitForLoadingToComplete();
  }

  /**
   * Wait for loading spinners to disappear
   */
  async waitForLoadingToComplete(): Promise<void> {
    await this.loadingSpinner.waitFor({ state: 'hidden', timeout: 30000 }).catch(() => {});
  }

  /**
   * Get toast notification message
   */
  async getToastMessage(): Promise<string> {
    await this.toastNotification.waitFor({ state: 'visible' });
    return await this.toastNotification.textContent() || '';
  }

  /**
   * Check if error is displayed
   */
  async hasError(): Promise<boolean> {
    return await this.errorMessage.isVisible();
  }

  /**
   * Take screenshot with descriptive name
   */
  async takeScreenshot(name: string): Promise<void> {
    await this.page.screenshot({ path: `screenshots/${name}-${Date.now()}.png` });
  }

  /**
   * Abstract method - each page must define its URL pattern
   */
  abstract get urlPattern(): RegExp;

  /**
   * Abstract method - each page must define how to verify it's loaded
   */
  abstract isLoaded(): Promise<boolean>;
}
```

### Page Object Template

Use this template for all new page objects:

```typescript
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Page Object for [Page Name]
 * 
 * This page handles [brief description of page functionality]
 * 
 * @example
 * ```typescript
 * const page = new ExamplePage(page);
 * await page.navigate();
 * await page.performAction();
 * ```
 */
export class ExamplePage extends BasePage {
  // ============================================
  // LOCATORS - Organized by page section
  // ============================================
  
  // --- Header Section ---
  readonly pageTitle: Locator;
  readonly backButton: Locator;
  
  // --- Form Section ---
  readonly nameInput: Locator;
  readonly submitButton: Locator;
  
  // --- Table/Grid Section ---
  readonly dataGrid: Locator;
  readonly gridRows: Locator;

  constructor(page: Page) {
    super(page);
    
    // Header Section
    this.pageTitle = page.getByRole('heading', { level: 1 });
    this.backButton = page.getByRole('button', { name: /back|cancel/i });
    
    // Form Section - Using recommended locator strategies
    this.nameInput = page.getByLabel('Name');
    this.submitButton = page.getByRole('button', { name: 'Submit' });
    
    // Table/Grid Section
    this.dataGrid = page.locator('[data-testid="data-grid"], .v-data-table');
    this.gridRows = this.dataGrid.locator('tbody tr');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================
  
  get urlPattern(): RegExp {
    return /\/example-page/;
  }

  async navigate(): Promise<void> {
    await this.page.goto('/example-page');
    await this.waitForPageLoad();
  }

  async isLoaded(): Promise<boolean> {
    return await this.pageTitle.isVisible();
  }

  // ============================================
  // ACTIONS - User interactions
  // ============================================
  
  async fillName(name: string): Promise<void> {
    await this.nameInput.fill(name);
  }

  async submit(): Promise<void> {
    await this.submitButton.click();
    await this.waitForLoadingToComplete();
  }

  // ============================================
  // GETTERS - Retrieve page state/data
  // ============================================
  
  async getRowCount(): Promise<number> {
    return await this.gridRows.count();
  }

  async getPageTitle(): Promise<string> {
    return await this.pageTitle.textContent() || '';
  }

  // ============================================
  // ASSERTIONS - Built-in verification methods
  // ============================================
  
  async expectPageLoaded(): Promise<void> {
    await expect(this.pageTitle).toBeVisible();
  }

  async expectRowCount(count: number): Promise<void> {
    await expect(this.gridRows).toHaveCount(count);
  }
}
```

---

## 🎯 Locator Strategy Priority

Follow this priority order when creating locators (Playwright best practices):

### Priority 1: User-Facing Attributes (PREFERRED)
```typescript
// Role-based selectors (most resilient)
page.getByRole('button', { name: 'Submit' })
page.getByRole('textbox', { name: 'Email' })
page.getByRole('checkbox', { name: 'Remember me' })
page.getByRole('link', { name: 'View Details' })
page.getByRole('heading', { level: 1 })
page.getByRole('tab', { name: 'Patient Info' })
page.getByRole('row', { name: /John Doe/ })

// Label-based selectors
page.getByLabel('Patient Name')
page.getByPlaceholder('Search patients...')
page.getByText('Save Changes')
page.getByTitle('Close dialog')
page.getByAltText('Patient photo')
```

### Priority 2: Test IDs (When Available)
```typescript
// data-testid attributes
page.getByTestId('patient-search-input')
page.getByTestId('save-button')
page.locator('[data-testid="wound-assessment-form"]')
```

### Priority 3: CSS Selectors (When Necessary)
```typescript
// Vuetify-specific selectors
page.locator('.v-data-table')
page.locator('.v-select__selections')
page.locator('.v-dialog--active')
page.locator('.v-btn--primary')

// Semantic HTML selectors
page.locator('form#patient-form')
page.locator('table.patient-list')
page.locator('nav.main-navigation')
```

### Priority 4: XPath (Last Resort)
```typescript
// Only when absolutely necessary
page.locator('xpath=//div[contains(@class, "complex-widget")]//button[text()="Save"]')
```

### Locator Anti-Patterns to AVOID
```typescript
// ❌ AVOID: Brittle selectors
page.locator('.btn-primary')                    // Too generic
page.locator('div > div > span > button')       // Structural coupling
page.locator('#auto-generated-id-12345')        // Auto-generated IDs
page.locator('.ng-binding')                     // Framework internals
page.locator('[style*="display"]')              // Style-based
```

---

## 🔍 Locator Discovery Process

### Step 1: Analyze Source Code

For each page, analyze the source code in the **xfit repository** in this order:

1. **Vue/TypeScript Components** (`xfit/NetHealth.EHR.Web/App/`)
   - Look for `data-testid`, `ref`, `id` attributes in templates
   - Identify Vuetify components (`v-btn`, `v-text-field`, `v-select`, etc.)
   - Note any custom component names and their props
   - Key folders to analyze:
     - `xfit/NetHealth.EHR.Web/App/Components/` - Reusable components
     - `xfit/NetHealth.EHR.Web/App/Modules/` - Feature modules
     - `xfit/NetHealth.EHR.Web/App/Pages/` - Page components
     - `xfit/NetHealth.EHR.Web/App/Popovers/` - Modal/popover components

2. **WebForms/ASPX** (`xfit/WebApplication/`)
   - Look for `ID`, `ClientIDMode`, `CssClass` attributes
   - Identify ASP.NET control types
   - Note any `data-*` attributes
   - Key folders to analyze:
     - `xfit/WebApplication/DocumentEditors/` - Document editor forms
     - `xfit/WebApplication/UserControls/` - Reusable controls
     - `xfit/NetHealth.WoundExpert.Controls/` - WoundExpert controls

3. **Selenium Legacy Tests** (`Test.Automation` repo)
   - Extract existing locator strategies
   - Identify which locators are still valid
   - Migrate working patterns to Playwright syntax

### Step 2: Vuetify Component Mapping

Map Vuetify components to appropriate Playwright locators:

| Vuetify Component | Playwright Locator Strategy |
|-------------------|----------------------------|
| `v-btn` | `getByRole('button', { name: '...' })` |
| `v-text-field` | `getByLabel('...')` or `getByPlaceholder('...')` |
| `v-select` | `getByRole('combobox', { name: '...' })` |
| `v-autocomplete` | `getByRole('combobox', { name: '...' })` |
| `v-checkbox` | `getByRole('checkbox', { name: '...' })` |
| `v-radio` | `getByRole('radio', { name: '...' })` |
| `v-data-table` | `getByRole('table')` or `locator('.v-data-table')` |
| `v-dialog` | `getByRole('dialog')` or `locator('.v-dialog--active')` |
| `v-tabs` | `getByRole('tablist')` |
| `v-tab` | `getByRole('tab', { name: '...' })` |
| `v-menu` | `getByRole('menu')` |
| `v-list-item` | `getByRole('option')` or `getByRole('menuitem')` |

### Step 3: Use Playwright Agents for Verification

After creating locators from source code, verify them using Playwright Agents:

```typescript
// Use Playwright's test generator to verify locators
// npx playwright codegen https://woundexpert-integration.nhsinc.com/

// Or use the Inspector for debugging
// npx playwright test --debug
```

**Playwright Agent Instructions:**
1. Navigate to the target page in the integration environment
2. Inspect elements to verify locator accuracy
3. Test locator uniqueness (should match exactly 1 element)
4. Verify locator stability across page states
5. Document any discrepancies between source code and live application

---

## 🤖 Multi-Agent Work Distribution

Divide work among **5-7 parallel agents** for optimal efficiency:

### Agent 1: Core Infrastructure & Common Components
**Scope:**
- Review and refactor `base.page.ts`
- Create `pages/common/components/` directory and all component wrappers
- Create Vuetify component wrappers
- Set up barrel export files (`index.ts`)

**Files to Create:**
```
pages/base.page.ts (refactor)
pages/index.ts
pages/common/index.ts
pages/common/components/index.ts
pages/common/components/data-grid.component.ts
pages/common/components/date-picker.component.ts
pages/common/components/dropdown.component.ts
pages/common/components/modal.component.ts
pages/common/components/toast-notification.component.ts
pages/common/components/vuetify/index.ts
pages/common/components/vuetify/v-select.component.ts
pages/common/components/vuetify/v-autocomplete.component.ts
pages/common/components/vuetify/v-data-table.component.ts
pages/common/components/vuetify/v-dialog.component.ts
pages/common/components/vuetify/v-menu.component.ts
```

### Agent 2: Common/Shared Pages
**Scope:**
- Login, navigation, header pages
- Scheduler (shared between WoundExpert & ReDoc)
- Patient search and list pages

**Files to Create:**
```
pages/common/login.page.ts (migrate & refactor existing)
pages/common/navigation.page.ts
pages/common/header.page.ts
pages/common/scheduler.page.ts
pages/common/patient-search.page.ts
pages/common/patient-list.page.ts
```

### Agent 3: Patient Module Pages
**Scope:**
- All patient-related pages for WoundExpert

**Files to Create:**
```
pages/woundexpert/index.ts
pages/woundexpert/patient/index.ts
pages/woundexpert/patient/patient-demographics.page.ts
pages/woundexpert/patient/patient-profile.page.ts
pages/woundexpert/patient/patient-encounters.page.ts
pages/woundexpert/patient/patient-documents.page.ts
```

### Agent 4: Encounters & Documents Module
**Scope:**
- Encounter management pages
- Document viewer and editor pages

**Files to Create:**
```
pages/woundexpert/encounters/index.ts
pages/woundexpert/encounters/encounter-list.page.ts
pages/woundexpert/encounters/encounter-details.page.ts
pages/woundexpert/encounters/encounter-creation.page.ts
pages/woundexpert/documents/index.ts
pages/woundexpert/documents/document-viewer.page.ts
pages/woundexpert/documents/document-editor.page.ts
pages/woundexpert/documents/document-list.page.ts
```

### Agent 5: Clinical Assessment Pages
**Scope:**
- Wound assessment and measurement pages
- Treatment planning
- Clinical notes

**Files to Create:**
```
pages/woundexpert/clinical/index.ts
pages/woundexpert/clinical/wound-assessment.page.ts
pages/woundexpert/clinical/wound-measurement.page.ts
pages/woundexpert/clinical/treatment-plan.page.ts
pages/woundexpert/clinical/clinical-notes.page.ts
```

### Agent 6: Billing & Reports Module
**Scope:**
- Billing dashboard and claims
- Reports functionality

**Files to Create:**
```
pages/woundexpert/billing/index.ts
pages/woundexpert/billing/billing-dashboard.page.ts
pages/woundexpert/billing/claims.page.ts
pages/woundexpert/billing/charge-capture.page.ts
pages/woundexpert/reports/index.ts
pages/woundexpert/reports/reports-dashboard.page.ts
pages/woundexpert/reports/report-viewer.page.ts
```

### Agent 7: Admin & Dashboard Pages
**Scope:**
- Main dashboard
- Admin/settings pages

**Files to Create:**
```
pages/woundexpert/dashboard.page.ts
pages/woundexpert/admin/index.ts
pages/woundexpert/admin/user-management.page.ts
pages/woundexpert/admin/facility-settings.page.ts
pages/woundexpert/admin/system-settings.page.ts
```

---

## ✅ Verification & Quality Checklist

### After Creating Each Page Object:

1. **TypeScript Compilation**
   ```bash
   npx tsc --noEmit
   ```

2. **Locator Verification Script**
   Create and run a verification test for each page:
   ```typescript
   // tests/verification/page-locators.spec.ts
   import { test, expect } from '@playwright/test';
   import { ExamplePage } from '../../pages/woundexpert/example.page';

   test.describe('ExamplePage Locator Verification', () => {
     test('all locators should find exactly one element', async ({ page }) => {
       const examplePage = new ExamplePage(page);
       await examplePage.navigate();
       
       // Verify each critical locator
       await expect(examplePage.pageTitle).toHaveCount(1);
       await expect(examplePage.submitButton).toHaveCount(1);
       // ... verify all locators
     });
   });
   ```

3. **Playwright Agent Cross-Check**
   - Launch the integration environment
   - Navigate to each page
   - Verify locators match actual elements
   - Test interactions work correctly

### Final Verification Steps:

1. **Run Full TypeScript Build**
   ```bash
   npm run build
   ```

2. **Run ESLint**
   ```bash
   npm run lint
   ```

3. **Run Locator Verification Tests**
   ```bash
   npx playwright test tests/verification/ --project=chromium
   ```

4. **Generate Import Report**
   Verify all pages are properly exported:
   ```bash
   # All pages should be importable from the barrel file
   npx ts-node -e "import * as pages from './pages'; console.log(Object.keys(pages));"
   ```

---

## 📝 Documentation Requirements

Each page object file must include:

1. **File Header Comment**
   ```typescript
   /**
    * @file patient-demographics.page.ts
    * @description Page Object for Patient Demographics form
    * @module pages/woundexpert/patient
    * 
    * Source Files Referenced (from xfit repo):
    * - xfit/NetHealth.EHR.Web/App/Pages/PatientDemographics.vue
    * - xfit/WebApplication/UserControls/PatientInfo.ascx
    * 
    * Selenium Migration (from Test.Automation repo):
    * - Test.Automation/Pages/PatientDemographicsPage.cs (migrated locators)
    */
   ```

2. **Method JSDoc Comments**
   ```typescript
   /**
    * Fill in patient demographic information
    * @param demographics - Patient demographic data
    * @returns Promise that resolves when form is filled
    * @example
    * await page.fillDemographics({ firstName: 'John', lastName: 'Doe' });
    */
   async fillDemographics(demographics: PatientDemographics): Promise<void> {
     // implementation
   }
   ```

3. **Locator Source Comments**
   ```typescript
   // Locator from: PatientDemographics.vue line 45
   // Migrated from Selenium: By.Id("txtFirstName")
   readonly firstNameInput: Locator;
   ```

---

## 🚀 Execution Command

Run this prompt in Claude Code with the following command:

```bash
claude --model opus "Execute the Playwright POM generation task as defined in CLAUDE_CODE_POM_GENERATION_PROMPT.md. 

1. First, clone all repositories and set up the feature branch:
   - NetHealth.xfit.Tests.Automation (Playwright framework - working repo)
   - xfit (main application source code for locator analysis)
   - Test.Automation (Selenium legacy tests for migration reference)
   - NetHealth.Xfit.DocumentViewers (document type definitions)

2. Analyze existing framework structure and base.page.ts in NetHealth.xfit.Tests.Automation

3. Spawn 5-7 parallel agents to work on different modules

4. Each agent should:
   - Analyze source code in xfit repo for locators (Vue components in NetHealth.EHR.Web/App/, WebForms in WebApplication/)
   - Reference Selenium tests in Test.Automation repo for migration
   - Create page objects in NetHealth.xfit.Tests.Automation/pages/ following the templates
   - Use Playwright Agents to verify locators against the live application

5. Run verification tests after all pages are created

6. Generate a summary report of all created pages

Use the integration environment (https://woundexpert-integration.nhsinc.com/) for verification."
```

---

## 📊 Expected Deliverables

1. **Refactored `base.page.ts`** with enhanced base functionality
2. **40+ Page Object files** organized by module
3. **Component wrapper classes** for reusable UI elements
4. **Barrel export files** (`index.ts`) for clean imports
5. **Verification test file** for locator validation
6. **Summary report** documenting:
   - All pages created
   - Locator sources (source code line numbers)
   - Migrated Selenium locators
   - Any locators requiring manual verification
   - Recommended improvements to the application (e.g., adding data-testid attributes)

---

## ⚠️ Important Notes

1. **Do NOT modify existing test files** - only create/modify page objects
2. **Preserve existing authentication workflow** - it's already implemented
3. **Follow existing naming conventions** - `kebab-case` for files, `PascalCase` for classes
4. **Use composition over inheritance** where appropriate for components
5. **Handle Vuetify's dynamic classes** - many Vuetify elements add/remove classes dynamically
6. **Account for loading states** - the application has various loading indicators
7. **Consider Vue's reactivity** - elements may not be immediately available after actions

---

## 🔗 Quick Reference Links

**Repositories:**
- [xfit Main Repo (Source Code)](https://dev.azure.com/nethealth/xfit/_git/xfit)
- [Playwright Test Framework](https://dev.azure.com/nethealth/xfit/_git/NetHealth.xfit.Tests.Automation)
- [Selenium Legacy Tests](https://dev.azure.com/nethealth/xfit/_git/Test.Automation)
- [Document Viewers](https://dev.azure.com/nethealth/xfit/_git/NetHealth.Xfit.DocumentViewers)
- [xFit ADO Project](https://dev.azure.com/nethealth/xfit)

**Documentation:**
- [Playwright Locators Best Practices](https://playwright.dev/docs/locators)
- [Playwright Test Agents](https://playwright.dev/docs/test-agents)
- [Playwright Page Object Model](https://playwright.dev/docs/pom)
- [Vuetify 2.5 Components](https://v2.vuetifyjs.com/en/components/buttons/)

**Environment:**
- [WoundExpert Integration](https://woundexpert-integration.nhsinc.com/)
