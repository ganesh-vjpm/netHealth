/**
 * @file patient-search.page.ts
 * @description Page Object for patient search functionality.
 * Handles patient search via autocomplete, advanced search, and search results.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Patient/PatientSearchResultList.vue
 * - xfit/NetHealth.EHR.Web/App/Pages/FacilityAdmin/PatientSearchLanding.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Modals/Billing/Claims/PatientAccountSearchModal.vue
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/PatientSearchFacilityAdminPageObjects.cs
 * - Test.Automation/Test.Automation.Core/PageObjects/PatientSearchModalPageObjects.cs
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';
import { VAutocompleteComponent } from './components/vuetify/v-autocomplete.component';

/**
 * Interface for patient search criteria
 */
export interface PatientSearchCriteria {
  /** Patient first name */
  firstName?: string;
  /** Patient last name */
  lastName?: string;
  /** Patient medical record number (MRN) */
  mrn?: string;
  /** Patient date of birth (MM/DD/YYYY) */
  dateOfBirth?: string;
  /** Patient account number */
  accountNumber?: string;
  /** Search text (for quick search) */
  searchText?: string;
  /** Facility location filter */
  facilityLocation?: string;
}

/**
 * Interface for patient search result
 */
export interface PatientSearchResult {
  /** Patient ID */
  patientId: string;
  /** Patient full name */
  name: string;
  /** Patient date of birth */
  dateOfBirth: string;
  /** Patient account number */
  accountNumber?: string;
  /** Treatment cycle name (if applicable) */
  treatmentCycleName?: string;
  /** Whether patient/admission is inactive */
  isInactive: boolean;
}

/**
 * Page Object for Patient Search functionality.
 * Handles both quick search (autocomplete) and advanced search.
 *
 * @example
 * ```typescript
 * const patientSearch = new PatientSearchPage(page);
 * await patientSearch.quickSearch('John Doe');
 * await patientSearch.selectPatientFromResults('John Doe');
 * ```
 */
export class PatientSearchPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern for patient search page */
  readonly urlPattern = /\/FacilityAdmin\/PatientSearch|\/patient.*search/i;

  // ============================================
  // LOCATORS - Page Header
  // ============================================

  /** Patient search page label - Migrated from Selenium: By.XPath("//h2[contains(text(),'Patient Search')]") */
  readonly pageTitle: Locator;

  // ============================================
  // LOCATORS - Quick Search (Autocomplete)
  // ============================================

  /** Patient search autocomplete container - From PatientSearchResultList.vue */
  readonly patientSearchAutocomplete: Locator;

  /** Patient search input */
  readonly searchInput: Locator;

  /** Search icon/button */
  readonly searchIcon: Locator;

  /** Search results dropdown */
  readonly searchResultsDropdown: Locator;

  /** Individual search result items */
  readonly searchResultItems: Locator;

  /** No patients found message */
  readonly noResultsMessage: Locator;

  /** Loading indicator in search */
  readonly searchLoading: Locator;

  // ============================================
  // LOCATORS - Advanced Search Form
  // ============================================

  /** Advanced search section */
  readonly advancedSearchSection: Locator;

  /** First name input - Migrated from Selenium: By.Id("searchFirstName") */
  readonly firstNameInput: Locator;

  /** Last name input - Migrated from Selenium: By.Id("searchLastName") */
  readonly lastNameInput: Locator;

  /** MRN input */
  readonly mrnInput: Locator;

  /** Date of birth input */
  readonly dateOfBirthInput: Locator;

  /** Account number input */
  readonly accountNumberInput: Locator;

  /** Facility location dropdown - Migrated from Selenium */
  readonly facilityLocationDropdown: Locator;

  /** Search by dropdown - Migrated from Selenium: By.Id("ctl01_MainBodyContent_cgPatients_ddlSearchBy") */
  readonly searchByDropdown: Locator;

  /** Search button - Migrated from Selenium */
  readonly searchButton: Locator;

  /** Clear/Reset button */
  readonly clearButton: Locator;

  /** Cancel button */
  readonly cancelButton: Locator;

  // ============================================
  // LOCATORS - Search Results Table
  // ============================================

  /** Search results table/grid */
  readonly resultsTable: Locator;

  /** Results table header */
  readonly resultsTableHeader: Locator;

  /** Results table rows */
  readonly resultsTableRows: Locator;

  /** No results message in table */
  readonly noResultsTableMessage: Locator;

  /** Pagination controls */
  readonly pagination: Locator;

  // ============================================
  // LOCATORS - Patient Modal (Search Modal)
  // ============================================

  /** Patient search modal container - Migrated from Selenium: divPatientSearchModal */
  readonly searchModal: Locator;

  /** Modal first name input */
  readonly modalFirstNameInput: Locator;

  /** Modal last name input */
  readonly modalLastNameInput: Locator;

  /** Modal search button */
  readonly modalSearchButton: Locator;

  /** Modal cancel button */
  readonly modalCancelButton: Locator;

  /** Modal results list */
  readonly modalResultsList: Locator;

  // ============================================
  // LOCATORS - Actions
  // ============================================

  /** Add patient link/button - Migrated from Selenium */
  readonly addPatientButton: Locator;

  /** Select patient button (in results) */
  readonly selectPatientButton: Locator;

  // ============================================
  // COMPONENT WRAPPERS
  // ============================================

  /** Patient autocomplete component wrapper */
  readonly patientAutocomplete: VAutocompleteComponent;

  constructor(page: Page) {
    super(page);

    // Page Header
    this.pageTitle = page.locator('h2').filter({ hasText: /patient search/i });

    // Quick Search (Autocomplete) - Based on PatientSearchResultList.vue
    this.patientSearchAutocomplete = page.locator('.v-autocomplete').filter({ has: page.locator('[prepend-inner-icon="fa-search"]') }).or(page.locator('#patient-search-autocomplete'));
    this.searchInput = page.locator('.v-autocomplete input[type="text"]').or(page.getByPlaceholder(/search by patient name|find patient/i));
    this.searchIcon = page.locator('.v-input__prepend-inner .fa-search');
    this.searchResultsDropdown = page.locator('.v-menu__content.menuable__content__active, .v-autocomplete__content');
    this.searchResultItems = this.searchResultsDropdown.locator('.v-list-item');
    this.noResultsMessage = this.searchResultsDropdown.locator('text=/no patients found/i');
    this.searchLoading = page.locator('.v-autocomplete .v-progress-circular, .v-autocomplete .v-progress-linear');

    // Advanced Search Form
    this.advancedSearchSection = page.locator('.advanced-search, #advanced-search, form[name="patientSearch"]');
    this.firstNameInput = page.locator('#searchFirstName').or(page.getByLabel('First Name'));
    this.lastNameInput = page.locator('#searchLastName').or(page.getByLabel('Last Name'));
    this.mrnInput = page.locator('#searchMRN').or(page.getByLabel('MRN'));
    this.dateOfBirthInput = page.locator('#searchDOB').or(page.getByLabel('Date of Birth'));
    this.accountNumberInput = page.locator('#searchAccountNumber').or(page.getByLabel('Account Number'));
    this.facilityLocationDropdown = page.locator('#ctl01_MainBodyContent_cgPatients_ddlComponentOfCare').or(page.getByLabel('Facility Location'));
    this.searchByDropdown = page.locator('#ctl01_MainBodyContent_cgPatients_ddlSearchBy').or(page.getByLabel('Search By'));
    this.searchButton = page.locator('#ctl01_MainBodyContent_cgPatients_btnSearch').or(page.getByRole('button', { name: 'Search' }));
    this.clearButton = page.getByRole('button', { name: /clear|reset/i });
    this.cancelButton = page.getByRole('button', { name: 'Cancel' });

    // Search Results Table
    this.resultsTable = page.locator('.patient-results-table, .v-data-table, table.patient-list');
    this.resultsTableHeader = this.resultsTable.locator('thead');
    this.resultsTableRows = this.resultsTable.locator('tbody tr');
    this.noResultsTableMessage = page.locator('text=/no patients found|no results/i');
    this.pagination = page.locator('.v-pagination, .pagination');

    // Patient Modal
    this.searchModal = page.locator('#divPatientSearchModal, [role="dialog"]').filter({ has: page.locator('text=/patient search/i') });
    this.modalFirstNameInput = this.searchModal.locator('#searchFirstName').or(this.searchModal.getByLabel('First Name'));
    this.modalLastNameInput = this.searchModal.locator('#searchLastName').or(this.searchModal.getByLabel('Last Name'));
    this.modalSearchButton = this.searchModal.locator('button').filter({ hasText: 'Search' });
    this.modalCancelButton = this.searchModal.locator('button').filter({ hasText: 'Cancel' });
    this.modalResultsList = this.searchModal.locator('.search-results, .v-list');

    // Actions
    this.addPatientButton = page.locator('img[src*="btn_add"], a').filter({ hasText: /add patient/i }).or(page.getByRole('link', { name: /add patient/i }));
    this.selectPatientButton = page.getByRole('button', { name: /select/i });

    // Component wrapper for autocomplete
    this.patientAutocomplete = new VAutocompleteComponent(page, this.patientSearchAutocomplete, {
      multiple: false,
      searchDebounce: 500
    });
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Navigate to the patient search page
   */
  async navigate(): Promise<void> {
    await this.goto('/FacilityAdmin/PatientSearch');
    await this.waitForPageLoad();
  }

  /**
   * Check if the patient search page is loaded
   * @returns Promise resolving to true if loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const isQuickSearchVisible = await this.searchInput.isVisible().catch(() => false);
      const isAdvancedSearchVisible = await this.advancedSearchSection.isVisible().catch(() => false);
      return isQuickSearchVisible || isAdvancedSearchVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for page to fully load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForNetworkIdle();
    await this.waitForDOMStable();
  }

  // ============================================
  // ACTIONS - Quick Search
  // ============================================

  /**
   * Perform quick search using autocomplete
   * @param searchText - Text to search for (name, MRN, or account number)
   */
  async quickSearch(searchText: string): Promise<void> {
    await this.searchInput.click();
    await this.searchInput.fill(searchText);
    await this.page.waitForTimeout(500); // Wait for debounce
    await this.waitForSearchResults();
  }

  /**
   * Wait for search results to load
   */
  async waitForSearchResults(): Promise<void> {
    await this.searchLoading.waitFor({ state: 'hidden', timeout: 10000 }).catch(() => {});
    await Promise.race([
      this.searchResultItems.first().waitFor({ state: 'visible', timeout: 10000 }),
      this.noResultsMessage.waitFor({ state: 'visible', timeout: 10000 })
    ]).catch(() => {});
  }

  /**
   * Select a patient from search results
   * @param patientName - Name of patient to select
   */
  async selectPatientFromResults(patientName: string): Promise<void> {
    const result = this.searchResultItems.filter({ hasText: patientName }).first();
    await result.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select a patient from search results by index
   * @param index - Zero-based index of result to select
   */
  async selectPatientByIndex(index: number): Promise<void> {
    const result = this.searchResultItems.nth(index);
    await result.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Clear the quick search input
   */
  async clearQuickSearch(): Promise<void> {
    await this.searchInput.clear();
  }

  // ============================================
  // ACTIONS - Advanced Search
  // ============================================

  /**
   * Perform advanced search with criteria
   * @param criteria - Search criteria
   */
  async advancedSearch(criteria: PatientSearchCriteria): Promise<void> {
    if (criteria.firstName) {
      await this.firstNameInput.fill(criteria.firstName);
    }

    if (criteria.lastName) {
      await this.lastNameInput.fill(criteria.lastName);
    }

    if (criteria.mrn) {
      await this.mrnInput.fill(criteria.mrn);
    }

    if (criteria.dateOfBirth) {
      await this.dateOfBirthInput.fill(criteria.dateOfBirth);
    }

    if (criteria.accountNumber) {
      await this.accountNumberInput.fill(criteria.accountNumber);
    }

    if (criteria.facilityLocation) {
      await this.facilityLocationDropdown.selectOption(criteria.facilityLocation);
    }

    await this.clickSearch();
  }

  /**
   * Click the search button
   */
  async clickSearch(): Promise<void> {
    await this.searchButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Clear all search criteria
   */
  async clearSearchCriteria(): Promise<void> {
    if (await this.clearButton.isVisible()) {
      await this.clearButton.click();
    } else {
      await this.firstNameInput.clear();
      await this.lastNameInput.clear();
      if (await this.mrnInput.isVisible()) {
        await this.mrnInput.clear();
      }
      if (await this.dateOfBirthInput.isVisible()) {
        await this.dateOfBirthInput.clear();
      }
      if (await this.accountNumberInput.isVisible()) {
        await this.accountNumberInput.clear();
      }
    }
  }

  // ============================================
  // ACTIONS - Search Modal
  // ============================================

  /**
   * Search in patient search modal
   * @param firstName - Patient first name
   * @param lastName - Patient last name
   */
  async searchInModal(firstName: string, lastName: string): Promise<void> {
    await this.searchModal.waitFor({ state: 'visible' });
    await this.modalFirstNameInput.fill(firstName);
    await this.modalLastNameInput.fill(lastName);
    await this.modalSearchButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Close the search modal
   */
  async closeModal(): Promise<void> {
    await this.modalCancelButton.click();
    await this.searchModal.waitFor({ state: 'hidden' });
  }

  // ============================================
  // ACTIONS - Navigation
  // ============================================

  /**
   * Navigate to add new patient
   */
  async navigateToAddPatient(): Promise<void> {
    await this.addPatientButton.click();
    await this.waitForNavigation();
  }

  /**
   * Select a patient from table results
   * @param patientName - Name of patient to select
   */
  async selectPatientFromTable(patientName: string): Promise<void> {
    const row = this.resultsTableRows.filter({ hasText: patientName }).first();
    await row.click();
    await this.waitForNetworkIdle();
  }

  // ============================================
  // GETTERS - Search Results
  // ============================================

  /**
   * Get number of quick search results
   * @returns Promise resolving to result count
   */
  async getQuickSearchResultCount(): Promise<number> {
    if (await this.noResultsMessage.isVisible()) {
      return 0;
    }
    return await this.searchResultItems.count();
  }

  /**
   * Get all quick search result texts
   * @returns Promise resolving to array of result texts
   */
  async getQuickSearchResultTexts(): Promise<string[]> {
    const count = await this.searchResultItems.count();
    const results: string[] = [];

    for (let i = 0; i < count; i++) {
      const text = await this.searchResultItems.nth(i).textContent();
      if (text) {
        results.push(text.trim());
      }
    }

    return results;
  }

  /**
   * Get number of table search results
   * @returns Promise resolving to result count
   */
  async getTableResultCount(): Promise<number> {
    return await this.resultsTableRows.count();
  }

  /**
   * Get search results from table
   * @returns Promise resolving to array of PatientSearchResult
   */
  async getTableResults(): Promise<PatientSearchResult[]> {
    const results: PatientSearchResult[] = [];
    const rowCount = await this.resultsTableRows.count();

    for (let i = 0; i < rowCount; i++) {
      const row = this.resultsTableRows.nth(i);
      const cells = row.locator('td');

      const result: PatientSearchResult = {
        patientId: await cells.nth(0).getAttribute('data-patient-id') || '',
        name: await cells.nth(0).textContent() || '',
        dateOfBirth: await cells.nth(1).textContent() || '',
        accountNumber: await cells.nth(2).textContent() || undefined,
        isInactive: (await row.getAttribute('class'))?.includes('inactive') || false
      };

      results.push(result);
    }

    return results;
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if quick search results are visible
   * @returns Promise resolving to true if results are visible
   */
  async hasQuickSearchResults(): Promise<boolean> {
    return await this.searchResultsDropdown.isVisible() && await this.searchResultItems.first().isVisible();
  }

  /**
   * Check if no results message is displayed
   * @returns Promise resolving to true if no results
   */
  async hasNoResults(): Promise<boolean> {
    return await this.noResultsMessage.isVisible() || await this.noResultsTableMessage.isVisible();
  }

  /**
   * Check if search modal is open
   * @returns Promise resolving to true if modal is open
   */
  async isModalOpen(): Promise<boolean> {
    return await this.searchModal.isVisible();
  }

  /**
   * Check if search is loading
   * @returns Promise resolving to true if loading
   */
  async isSearchLoading(): Promise<boolean> {
    return await this.searchLoading.isVisible();
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert page is loaded
   */
  async expectPageLoaded(): Promise<void> {
    await expect(this.searchInput.or(this.advancedSearchSection)).toBeVisible();
  }

  /**
   * Assert search results contain patient
   * @param patientName - Expected patient name in results
   */
  async expectResultsContainPatient(patientName: string): Promise<void> {
    const result = this.searchResultItems.filter({ hasText: patientName });
    await expect(result).toBeVisible();
  }

  /**
   * Assert no results are found
   */
  async expectNoResults(): Promise<void> {
    await expect(this.noResultsMessage.or(this.noResultsTableMessage)).toBeVisible();
  }

  /**
   * Assert specific number of results
   * @param expectedCount - Expected result count
   */
  async expectResultCount(expectedCount: number): Promise<void> {
    const count = await this.getQuickSearchResultCount();
    expect(count).toBe(expectedCount);
  }

  /**
   * Assert search modal is visible
   */
  async expectModalVisible(): Promise<void> {
    await expect(this.searchModal).toBeVisible();
  }
}
