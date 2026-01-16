import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * User Management Page Object
 *
 * Represents the user administration page for managing users including
 * creating, editing, searching, and deleting user accounts. Handles
 * user roles, facilities, and permissions assignment.
 *
 * @extends BasePage
 */
export class UserManagementPage extends BasePage {
  /** URL pattern for user management page */
  public static readonly URL_PATTERN = '**/UserAdmin**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/admin/users';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/UserAdmin|\/admin\/users/;
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * User Admin page header label
   */
  get userAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'User Admin' });
  }

  /**
   * Add User page header label
   */
  get addUserLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Add User' });
  }

  /**
   * Physician List page header label
   */
  get physicianListLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Physician List' });
  }

  // ============================================================================
  // Search Section Locators
  // ============================================================================

  /**
   * Add User link to open new user form
   */
  get addUserLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Add User' });
  }

  /**
   * Search name/username text input
   */
  get searchNameTextbox(): Locator {
    return this.page.locator('input[id*="_txtSearch"]');
  }

  /**
   * Search by dropdown selector
   */
  get searchByDropdown(): Locator {
    return this.page.locator('select[id*="_ddlSearchTypes"]');
  }

  /**
   * Search button
   */
  get searchButton(): Locator {
    return this.page.locator('input[id*="_btnSearch"]');
  }

  /**
   * Search results table
   */
  get searchResultsTable(): Locator {
    return this.page.locator('table[id*="_listUsers"]');
  }

  /**
   * No search results message container
   */
  get noSearchResultsText(): Locator {
    return this.page.locator('div[id*="divNoResults"]');
  }

  /**
   * Page index label for pagination
   */
  get pageIndexLabel(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_cgPageWrapper_lblPageCount');
  }

  // ============================================================================
  // User Form - Basic Information Locators
  // ============================================================================

  /**
   * Username text input
   */
  get usernameTextbox(): Locator {
    return this.page.locator('input[id$="txtUsername"]');
  }

  /**
   * First name text input
   */
  get firstNameTextbox(): Locator {
    return this.page.locator('input[id*="_txtFirstName"]');
  }

  /**
   * Middle name text input
   */
  get middleNameTextbox(): Locator {
    return this.page.locator('input[id*="_txtMiddleName"], input[id*="_txtMiddlename"]');
  }

  /**
   * Last name text input
   */
  get lastNameTextbox(): Locator {
    return this.page.locator('input[id*="_txtLastname"], input[id*="_txtLastName"]');
  }

  /**
   * Phone number (single field) text input
   */
  get phoneNumberTextbox(): Locator {
    return this.page.locator('input[id$="txtPhoneNumber"]');
  }

  /**
   * Phone area code text input
   */
  get phoneAreaCodeTextbox(): Locator {
    return this.page.locator('input[id*="_txtPhoneAreaCode"]');
  }

  /**
   * Phone prefix text input
   */
  get phonePrefixTextbox(): Locator {
    return this.page.locator('input[id*="_txtPhonePrefix"]');
  }

  /**
   * Phone last 4 digits text input
   */
  get phoneLast4Textbox(): Locator {
    return this.page.locator('input[id*="_txtPhoneLast4Numbers"]');
  }

  /**
   * Email address text input
   */
  get emailAddressTextbox(): Locator {
    return this.page.locator('input[id*="_txtEmailAddress"]');
  }

  /**
   * Home page dropdown selector
   */
  get homePageDropdown(): Locator {
    return this.page.locator('select[id$="ddlHomePages"]');
  }

  /**
   * SES Direct Email enabled checkbox
   */
  get sesDirectEmailCheckbox(): Locator {
    return this.page.locator('input[id$="chkSESDirectEmail"]');
  }

  /**
   * Dictation Author ID text input
   */
  get dictationAuthorIdTextbox(): Locator {
    return this.page.locator('input[id$="txtDictationAuthorID"]');
  }

  /**
   * E-Signature credentials text input
   */
  get eSignatureCredentialsTextbox(): Locator {
    return this.page.locator('input[id$="txtCredentials"]');
  }

  // ============================================================================
  // User Form - Password Locators
  // ============================================================================

  /**
   * Create Password button
   */
  get createPasswordButton(): Locator {
    return this.page.locator('input[id*="btnCreatePassword"]');
  }

  /**
   * Generated password text input (read-only display)
   */
  get passwordTextbox(): Locator {
    return this.page.locator('input[id$="txtGeneratedPassword"]');
  }

  /**
   * New password text input (manual entry)
   */
  get newPasswordTextbox(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_ucPassword_txtNewPassword');
  }

  /**
   * Confirm password text input
   */
  get confirmPasswordTextbox(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_ucPassword_txtConfirmPassword');
  }

  /**
   * Email password to user checkbox
   */
  get emailPasswordToUserCheckbox(): Locator {
    return this.page.locator('input[id$="chkEmailPasswordToUser"]');
  }

  // ============================================================================
  // User Form - Roles Section Locators
  // ============================================================================

  /**
   * Available roles multi-select listbox
   */
  get availableRolesSelect(): Locator {
    return this.page.locator('select[id$="lboAvailableRoles"]');
  }

  /**
   * User's assigned roles multi-select listbox
   */
  get userRolesSelect(): Locator {
    return this.page.locator('select[id$="lboUserRoles"]');
  }

  /**
   * Add role button (move from available to assigned)
   */
  get addRoleButton(): Locator {
    return this.page.locator('input[id*="btnAddRole"]');
  }

  /**
   * Remove role button (move from assigned to available)
   */
  get removeRoleButton(): Locator {
    return this.page.locator('input[id*="btnRemoveRole"]');
  }

  /**
   * Facility Administrator role radio button
   */
  get facilityAdministratorRadio(): Locator {
    return this.page.locator('input[id*="_rbFacilityAdminRole"]');
  }

  /**
   * Facility User role radio button
   */
  get facilityUserRadio(): Locator {
    return this.page.locator('input[id*="_rbFacilityUser"]');
  }

  /**
   * Read Only User role radio button
   */
  get readOnlyUserRadio(): Locator {
    return this.page.locator('input[id*="_rbReadOnly"]');
  }

  /**
   * Report Only User role radio button
   */
  get reportOnlyUserRadio(): Locator {
    return this.page.locator('input[id*="_rbReportOnly"]');
  }

  /**
   * Discipline dropdown for user type
   */
  get disciplineDropdown(): Locator {
    return this.page.locator('select[id*="_ddlDiscipline"]');
  }

  // ============================================================================
  // User Form - Facilities Section Locators
  // ============================================================================

  /**
   * Available facilities multi-select listbox
   */
  get availableFacilitiesSelect(): Locator {
    return this.page.locator('select[id$="lboAvailableFacilities"]');
  }

  /**
   * User's assigned facilities multi-select listbox
   */
  get userFacilitiesSelect(): Locator {
    return this.page.locator('select[id$="lboUserFacilities"]');
  }

  /**
   * Add facility button
   */
  get addFacilityButton(): Locator {
    return this.page.locator('input[id*="btnAddFacility"]');
  }

  /**
   * Remove facility button
   */
  get removeFacilityButton(): Locator {
    return this.page.locator('input[id*="btnRemoveFacility"]');
  }

  // ============================================================================
  // User Form - Permissions Section Locators
  // ============================================================================

  /**
   * Prevent user from adding patients checkbox
   */
  get preventAddPatientsCheckbox(): Locator {
    return this.page.locator('input[id*="_chkPreventAddPatients"]');
  }

  /**
   * Prevent user from deleting patients checkbox
   */
  get preventDeletePatientsCheckbox(): Locator {
    return this.page.locator('input[id*="_chkPreventDeletingPatients"], input[id*="_ChkPreventDeletingPatients"]');
  }

  /**
   * Prevent user from deleting documentation checkbox
   */
  get preventDeleteDocumentationCheckbox(): Locator {
    return this.page.locator('input[id*="_chkPreventDeletingDocumentation"]');
  }

  /**
   * Deny user access to system (locked out) checkbox
   */
  get denyAccessCheckbox(): Locator {
    return this.page.locator('input[id*="_chkLockedOut"]');
  }

  /**
   * Use Standardize Form checkbox
   */
  get standardizeFormCheckbox(): Locator {
    return this.page.locator('input[id*="chkUseStandardizeForm"]');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Submit/Save button
   */
  get submitButton(): Locator {
    return this.page.locator('input[id*="btnSave"]');
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('input[id*="_btnCancel"]');
  }

  /**
   * Delete user confirmation Yes button
   */
  get deleteConfirmYesButton(): Locator {
    return this.page.locator('input.yesNo[value="Yes"]');
  }

  /**
   * Delete user confirmation No button
   */
  get deleteConfirmNoButton(): Locator {
    return this.page.locator('input.yesNo[value="No"]');
  }

  // ============================================================================
  // Table Row Locators
  // ============================================================================

  /**
   * Get user row by username
   * @param username - The username to find
   */
  getUserRowByUsername(username: string): Locator {
    return this.page.locator(`//table[contains(@id,'listUsers')]//tr[td[contains(text(),'${username}')]]`);
  }

  /**
   * Get edit link for a specific user
   * @param username - The username to edit
   */
  getEditLinkForUser(username: string): Locator {
    return this.page.locator(`//td[contains(text(),'${username}')]/parent::tr/td/a[text()='Edit']`);
  }

  /**
   * Get delete link for a specific user
   * @param username - The username to delete
   */
  getDeleteLinkForUser(username: string): Locator {
    return this.page.locator(`//td[contains(text(),'${username}')]/parent::tr/td/a[text()='Delete']`);
  }

  /**
   * Generic Edit button (first result)
   */
  get editButton(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_cgPageWrapper_dlSearchResults_ctl01_lnkEdit');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the user management page
   */
  async navigateToUserManagement(): Promise<void> {
    await this.goto(UserManagementPage.PATH);
  }

  /**
   * Click Add User link to open new user form
   */
  async clickAddUser(): Promise<void> {
    await this.clickElement(this.addUserLink);
    await this.waitForNavigation();
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the user management page is loaded
   * @returns True if the page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      return await this.isVisible(this.userAdminLabel);
    } catch {
      return false;
    }
  }

  /**
   * Check if the add user form is displayed
   * @returns True if add user form is visible
   */
  async isAddUserFormDisplayed(): Promise<boolean> {
    try {
      return await this.isVisible(this.addUserLabel);
    } catch {
      return false;
    }
  }

  /**
   * Wait for user management page to load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.userAdminLabel);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Search Methods
  // ============================================================================

  /**
   * Search for users by name or username
   * @param searchTerm - The search term
   * @param searchBy - The search type (optional)
   */
  async searchUsers(searchTerm: string, searchBy?: string): Promise<void> {
    await this.fillInput(this.searchNameTextbox, searchTerm);
    if (searchBy) {
      await this.searchByDropdown.selectOption({ label: searchBy });
    }
    await this.clickElement(this.searchButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Check if search returned results
   * @returns True if search results are displayed
   */
  async hasSearchResults(): Promise<boolean> {
    const noResults = await this.isVisible(this.noSearchResultsText);
    return !noResults;
  }

  /**
   * Get the count of users in search results
   * @returns Number of user rows in results table
   */
  async getSearchResultsCount(): Promise<number> {
    const rows = this.searchResultsTable.locator('tbody tr');
    return await rows.count();
  }

  // ============================================================================
  // User CRUD Methods
  // ============================================================================

  /**
   * Fill in the basic user information
   * @param userData - Object containing user data
   */
  async fillUserBasicInfo(userData: {
    username: string;
    firstName: string;
    lastName: string;
    middleName?: string;
    email: string;
    phone?: string;
  }): Promise<void> {
    await this.fillInput(this.usernameTextbox, userData.username);
    await this.fillInput(this.firstNameTextbox, userData.firstName);
    await this.fillInput(this.lastNameTextbox, userData.lastName);
    if (userData.middleName) {
      await this.fillInput(this.middleNameTextbox, userData.middleName);
    }
    await this.fillInput(this.emailAddressTextbox, userData.email);
    if (userData.phone) {
      await this.fillInput(this.phoneNumberTextbox, userData.phone);
    }
  }

  /**
   * Generate a random password for the user
   */
  async generatePassword(): Promise<void> {
    await this.clickElement(this.createPasswordButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set password manually
   * @param password - The password to set
   */
  async setPassword(password: string): Promise<void> {
    await this.fillInput(this.newPasswordTextbox, password);
    await this.fillInput(this.confirmPasswordTextbox, password);
  }

  /**
   * Add a role to the user
   * @param roleName - The role name to add
   */
  async addRole(roleName: string): Promise<void> {
    await this.availableRolesSelect.selectOption({ label: roleName });
    await this.clickElement(this.addRoleButton);
  }

  /**
   * Remove a role from the user
   * @param roleName - The role name to remove
   */
  async removeRole(roleName: string): Promise<void> {
    await this.userRolesSelect.selectOption({ label: roleName });
    await this.clickElement(this.removeRoleButton);
  }

  /**
   * Add a facility to the user
   * @param facilityName - The facility name to add
   */
  async addFacility(facilityName: string): Promise<void> {
    await this.availableFacilitiesSelect.selectOption({ label: facilityName });
    await this.clickElement(this.addFacilityButton);
  }

  /**
   * Remove a facility from the user
   * @param facilityName - The facility name to remove
   */
  async removeFacility(facilityName: string): Promise<void> {
    await this.userFacilitiesSelect.selectOption({ label: facilityName });
    await this.clickElement(this.removeFacilityButton);
  }

  /**
   * Set user role type via radio button
   * @param roleType - The role type: 'admin', 'user', 'readonly', 'reportonly'
   */
  async setUserRoleType(roleType: 'admin' | 'user' | 'readonly' | 'reportonly'): Promise<void> {
    switch (roleType) {
      case 'admin':
        await this.clickElement(this.facilityAdministratorRadio);
        break;
      case 'user':
        await this.clickElement(this.facilityUserRadio);
        break;
      case 'readonly':
        await this.clickElement(this.readOnlyUserRadio);
        break;
      case 'reportonly':
        await this.clickElement(this.reportOnlyUserRadio);
        break;
    }
  }

  /**
   * Submit the user form
   */
  async submitForm(): Promise<void> {
    await this.clickElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel the user form
   */
  async cancelForm(): Promise<void> {
    await this.clickElement(this.cancelButton);
    await this.waitForNavigation();
  }

  /**
   * Edit a user by username
   * @param username - The username to edit
   */
  async editUser(username: string): Promise<void> {
    await this.searchUsers(username);
    await this.clickElement(this.getEditLinkForUser(username));
    await this.waitForNavigation();
  }

  /**
   * Delete a user by username
   * @param username - The username to delete
   * @param confirm - Whether to confirm the deletion
   */
  async deleteUser(username: string, confirm: boolean = true): Promise<void> {
    await this.searchUsers(username);
    await this.clickElement(this.getDeleteLinkForUser(username));
    if (confirm) {
      await this.clickElement(this.deleteConfirmYesButton);
    } else {
      await this.clickElement(this.deleteConfirmNoButton);
    }
    await this.waitForNetworkIdle();
  }

  /**
   * Set user permission flags
   * @param permissions - Object containing permission settings
   */
  async setUserPermissions(permissions: {
    preventAddPatients?: boolean;
    preventDeletePatients?: boolean;
    preventDeleteDocumentation?: boolean;
    denyAccess?: boolean;
  }): Promise<void> {
    if (permissions.preventAddPatients !== undefined) {
      const isChecked = await this.preventAddPatientsCheckbox.isChecked();
      if (isChecked !== permissions.preventAddPatients) {
        await this.clickElement(this.preventAddPatientsCheckbox);
      }
    }
    if (permissions.preventDeletePatients !== undefined) {
      const isChecked = await this.preventDeletePatientsCheckbox.isChecked();
      if (isChecked !== permissions.preventDeletePatients) {
        await this.clickElement(this.preventDeletePatientsCheckbox);
      }
    }
    if (permissions.preventDeleteDocumentation !== undefined) {
      const isChecked = await this.preventDeleteDocumentationCheckbox.isChecked();
      if (isChecked !== permissions.preventDeleteDocumentation) {
        await this.clickElement(this.preventDeleteDocumentationCheckbox);
      }
    }
    if (permissions.denyAccess !== undefined) {
      const isChecked = await this.denyAccessCheckbox.isChecked();
      if (isChecked !== permissions.denyAccess) {
        await this.clickElement(this.denyAccessCheckbox);
      }
    }
  }

  /**
   * Select home page for user
   * @param homePage - The home page option to select
   */
  async selectHomePage(homePage: string): Promise<void> {
    await this.homePageDropdown.selectOption({ label: homePage });
  }

  /**
   * Select discipline for user
   * @param discipline - The discipline to select
   */
  async selectDiscipline(discipline: string): Promise<void> {
    await this.disciplineDropdown.selectOption({ label: discipline });
  }
}
