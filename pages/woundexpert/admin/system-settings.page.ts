import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * System Settings Page Object
 *
 * Represents the system-wide settings and configuration page for managing
 * global application settings, code tables, DME lists, custom forms,
 * and other system-level configurations.
 *
 * @extends BasePage
 */
export class SystemSettingsPage extends BasePage {
  /** URL pattern for system settings page */
  public static readonly URL_PATTERN = '**/SystemSettings**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/admin/system-settings';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/SystemSettings|\/admin\/system-settings/;
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * System Settings page header label
   */
  get systemSettingsLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'System Settings' });
  }

  /**
   * Code Table Admin page header label
   */
  get codeTableAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Code Table Admin' });
  }

  /**
   * DME Global List page header label
   */
  get dmeGlobalListLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'DME Global List' });
  }

  /**
   * DME Type label in the table
   */
  get dmeTypeLabel(): Locator {
    return this.page.locator('td').filter({ hasText: 'DME Type' });
  }

  /**
   * Custom Forms Admin page header label
   */
  get customFormsAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Custom Forms' });
  }

  /**
   * Scheduler General Admin page header label
   */
  get schedulerAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Scheduler' });
  }

  /**
   * Claim Rules Admin page header label
   */
  get claimRulesAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Claim Rules' });
  }

  /**
   * FAQ Admin page header label
   */
  get faqAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'FAQ' });
  }

  /**
   * Office Hours Admin page header label
   */
  get officeHoursAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Office Hours' });
  }

  /**
   * Release Education Materials Admin page header label
   */
  get releaseEducationMaterialsLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Release Education Materials' });
  }

  /**
   * User Manuals Admin page header label
   */
  get userManualsAdminLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'User Manuals' });
  }

  /**
   * Coming Soon Sections Admin page header label
   */
  get comingSoonSectionsLabel(): Locator {
    return this.page.locator('h2').filter({ hasText: 'Coming Soon' });
  }

  // ============================================================================
  // Navigation Menu Locators
  // ============================================================================

  /**
   * Admin menu container
   */
  get adminMenu(): Locator {
    return this.page.locator('.admin-menu, .settings-menu, nav.admin-navigation');
  }

  /**
   * Get admin menu item by name
   * @param menuItemName - The menu item name
   */
  getAdminMenuItem(menuItemName: string): Locator {
    return this.page.locator(`a, span`).filter({ hasText: menuItemName });
  }

  // ============================================================================
  // Code Table Admin Locators
  // ============================================================================

  /**
   * Code table dropdown selector
   */
  get codeTableDropdown(): Locator {
    return this.page.locator('select[id*="ddlCodeTables"]');
  }

  /**
   * Code table search textbox
   */
  get codeTableSearchTextbox(): Locator {
    return this.page.locator('input[id*="txtSearch"]');
  }

  /**
   * Code table search button
   */
  get codeTableSearchButton(): Locator {
    return this.page.locator('input[id*="btnSearch"]');
  }

  /**
   * Code table results grid
   */
  get codeTableResultsGrid(): Locator {
    return this.page.locator('table[id*="grdCodeTable"], .code-table-grid');
  }

  /**
   * Add new code button
   */
  get addNewCodeButton(): Locator {
    return this.page.locator('a, input').filter({ hasText: 'Add New' });
  }

  // ============================================================================
  // Custom Forms Admin Locators
  // ============================================================================

  /**
   * Custom forms list/grid
   */
  get customFormsList(): Locator {
    return this.page.locator('table[id*="grdCustomForms"], .custom-forms-list');
  }

  /**
   * Add custom form button
   */
  get addCustomFormButton(): Locator {
    return this.page.locator('a, input').filter({ hasText: 'Add Custom Form' });
  }

  /**
   * Custom form name textbox
   */
  get customFormNameTextbox(): Locator {
    return this.page.locator('input[id*="txtFormName"]');
  }

  /**
   * Custom form description textbox
   */
  get customFormDescriptionTextbox(): Locator {
    return this.page.locator('textarea[id*="txtFormDescription"]');
  }

  /**
   * Custom form active checkbox
   */
  get customFormActiveCheckbox(): Locator {
    return this.page.locator('input[id*="chkActive"]');
  }

  // ============================================================================
  // Scheduler Admin Locators
  // ============================================================================

  /**
   * Scheduler settings container
   */
  get schedulerSettingsContainer(): Locator {
    return this.page.locator('.scheduler-settings, #scheduler-admin');
  }

  /**
   * Appointment duration dropdown
   */
  get appointmentDurationDropdown(): Locator {
    return this.page.locator('select[id*="ddlAppointmentDuration"]');
  }

  /**
   * Business hours start time
   */
  get businessHoursStartTime(): Locator {
    return this.page.locator('input[id*="txtStartTime"]');
  }

  /**
   * Business hours end time
   */
  get businessHoursEndTime(): Locator {
    return this.page.locator('input[id*="txtEndTime"]');
  }

  /**
   * Allow double booking checkbox
   */
  get allowDoubleBookingCheckbox(): Locator {
    return this.page.locator('input[id*="chkAllowDoubleBooking"]');
  }

  // ============================================================================
  // Claim Rules Admin Locators
  // ============================================================================

  /**
   * Claim rules list/grid
   */
  get claimRulesList(): Locator {
    return this.page.locator('table[id*="grdClaimRules"], .claim-rules-list');
  }

  /**
   * Add claim rule button
   */
  get addClaimRuleButton(): Locator {
    return this.page.locator('a, input').filter({ hasText: 'Add Rule' });
  }

  /**
   * Claim rule name textbox
   */
  get claimRuleNameTextbox(): Locator {
    return this.page.locator('input[id*="txtRuleName"]');
  }

  /**
   * Claim rule description textbox
   */
  get claimRuleDescriptionTextbox(): Locator {
    return this.page.locator('textarea[id*="txtRuleDescription"]');
  }

  /**
   * Claim rule active checkbox
   */
  get claimRuleActiveCheckbox(): Locator {
    return this.page.locator('input[id*="chkRuleActive"]');
  }

  // ============================================================================
  // General Settings Locators
  // ============================================================================

  /**
   * Session timeout textbox (in minutes)
   */
  get sessionTimeoutTextbox(): Locator {
    return this.page.locator('input[id*="txtSessionTimeout"]');
  }

  /**
   * Password expiration days textbox
   */
  get passwordExpirationDaysTextbox(): Locator {
    return this.page.locator('input[id*="txtPasswordExpiration"]');
  }

  /**
   * Minimum password length textbox
   */
  get minPasswordLengthTextbox(): Locator {
    return this.page.locator('input[id*="txtMinPasswordLength"]');
  }

  /**
   * Require uppercase checkbox
   */
  get requireUppercaseCheckbox(): Locator {
    return this.page.locator('input[id*="chkRequireUppercase"]');
  }

  /**
   * Require lowercase checkbox
   */
  get requireLowercaseCheckbox(): Locator {
    return this.page.locator('input[id*="chkRequireLowercase"]');
  }

  /**
   * Require numbers checkbox
   */
  get requireNumbersCheckbox(): Locator {
    return this.page.locator('input[id*="chkRequireNumbers"]');
  }

  /**
   * Require special characters checkbox
   */
  get requireSpecialCharsCheckbox(): Locator {
    return this.page.locator('input[id*="chkRequireSpecialChars"]');
  }

  /**
   * Max login attempts textbox
   */
  get maxLoginAttemptsTextbox(): Locator {
    return this.page.locator('input[id*="txtMaxLoginAttempts"]');
  }

  /**
   * Lockout duration textbox (in minutes)
   */
  get lockoutDurationTextbox(): Locator {
    return this.page.locator('input[id*="txtLockoutDuration"]');
  }

  // ============================================================================
  // Notification Settings Locators
  // ============================================================================

  /**
   * Email notifications enabled checkbox
   */
  get emailNotificationsCheckbox(): Locator {
    return this.page.locator('input[id*="chkEmailNotifications"]');
  }

  /**
   * SMS notifications enabled checkbox
   */
  get smsNotificationsCheckbox(): Locator {
    return this.page.locator('input[id*="chkSMSNotifications"]');
  }

  /**
   * System admin email textbox
   */
  get systemAdminEmailTextbox(): Locator {
    return this.page.locator('input[id*="txtSystemAdminEmail"]');
  }

  /**
   * SMTP server textbox
   */
  get smtpServerTextbox(): Locator {
    return this.page.locator('input[id*="txtSmtpServer"]');
  }

  /**
   * SMTP port textbox
   */
  get smtpPortTextbox(): Locator {
    return this.page.locator('input[id*="txtSmtpPort"]');
  }

  // ============================================================================
  // Audit Settings Locators
  // ============================================================================

  /**
   * Enable audit logging checkbox
   */
  get enableAuditLoggingCheckbox(): Locator {
    return this.page.locator('input[id*="chkEnableAuditLogging"]');
  }

  /**
   * Audit log retention days textbox
   */
  get auditLogRetentionDaysTextbox(): Locator {
    return this.page.locator('input[id*="txtAuditLogRetention"]');
  }

  // ============================================================================
  // Integration Settings Locators
  // ============================================================================

  /**
   * API enabled checkbox
   */
  get apiEnabledCheckbox(): Locator {
    return this.page.locator('input[id*="chkAPIEnabled"]');
  }

  /**
   * API key display/textbox
   */
  get apiKeyTextbox(): Locator {
    return this.page.locator('input[id*="txtAPIKey"]');
  }

  /**
   * Generate new API key button
   */
  get generateApiKeyButton(): Locator {
    return this.page.locator('input, button').filter({ hasText: 'Generate Key' });
  }

  /**
   * HL7 integration enabled checkbox
   */
  get hl7IntegrationCheckbox(): Locator {
    return this.page.locator('input[id*="chkHL7Integration"]');
  }

  /**
   * FHIR integration enabled checkbox
   */
  get fhirIntegrationCheckbox(): Locator {
    return this.page.locator('input[id*="chkFHIRIntegration"]');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Submit/Save button
   */
  get submitButton(): Locator {
    return this.page.locator('input[id*="btnSubmit"], input[id*="btnSave"]');
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('input[id*="btnCancel"]');
  }

  /**
   * Reset to defaults button
   */
  get resetToDefaultsButton(): Locator {
    return this.page.locator('input, button').filter({ hasText: 'Reset to Defaults' });
  }

  /**
   * Confirm dialog Yes button
   */
  get confirmYesButton(): Locator {
    return this.page.locator('input.yesNo[value="Yes"], button').filter({ hasText: 'Yes' });
  }

  /**
   * Confirm dialog No button
   */
  get confirmNoButton(): Locator {
    return this.page.locator('input.yesNo[value="No"], button').filter({ hasText: 'No' });
  }

  /**
   * Page index label for pagination
   */
  get pageIndexLabel(): Locator {
    return this.page.locator('#ctl01_MainBodyContent_cgPageWrapper_lblPageCount');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the system settings page
   */
  async navigateToSystemSettings(): Promise<void> {
    await this.goto(SystemSettingsPage.PATH);
  }

  /**
   * Navigate to a specific admin section
   * @param sectionName - The name of the admin section
   */
  async navigateToAdminSection(sectionName: string): Promise<void> {
    await this.clickElement(this.getAdminMenuItem(sectionName));
    await this.waitForNavigation();
  }

  /**
   * Navigate to Code Table Admin
   */
  async navigateToCodeTableAdmin(): Promise<void> {
    await this.navigateToAdminSection('Code Table Admin');
  }

  /**
   * Navigate to Custom Forms Admin
   */
  async navigateToCustomFormsAdmin(): Promise<void> {
    await this.navigateToAdminSection('Custom Forms');
  }

  /**
   * Navigate to Scheduler Admin
   */
  async navigateToSchedulerAdmin(): Promise<void> {
    await this.navigateToAdminSection('Scheduler');
  }

  /**
   * Navigate to Claim Rules Admin
   */
  async navigateToClaimRulesAdmin(): Promise<void> {
    await this.navigateToAdminSection('Claim Rules');
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the system settings page is loaded
   * @returns True if the page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      return await this.isVisible(this.systemSettingsLabel);
    } catch {
      return false;
    }
  }

  /**
   * Check if the code table admin page is loaded
   * @returns True if the page is loaded
   */
  async isCodeTableAdminLoaded(): Promise<boolean> {
    try {
      return await this.isVisible(this.codeTableAdminLabel);
    } catch {
      return false;
    }
  }

  /**
   * Check if the DME global list page is loaded
   * @returns True if the page is loaded
   */
  async isDmeGlobalListLoaded(): Promise<boolean> {
    try {
      return await this.isVisible(this.dmeGlobalListLabel);
    } catch {
      return false;
    }
  }

  /**
   * Wait for system settings page to load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Code Table Methods
  // ============================================================================

  /**
   * Select a code table from the dropdown
   * @param tableName - The code table name
   */
  async selectCodeTable(tableName: string): Promise<void> {
    await this.codeTableDropdown.selectOption({ label: tableName });
    await this.waitForNetworkIdle();
  }

  /**
   * Search within code table
   * @param searchTerm - The search term
   */
  async searchCodeTable(searchTerm: string): Promise<void> {
    await this.fillInput(this.codeTableSearchTextbox, searchTerm);
    await this.clickElement(this.codeTableSearchButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Add a new code to the table
   */
  async clickAddNewCode(): Promise<void> {
    await this.clickElement(this.addNewCodeButton);
    await this.waitForNavigation();
  }

  // ============================================================================
  // Custom Forms Methods
  // ============================================================================

  /**
   * Add a new custom form
   * @param formDetails - Object containing form details
   */
  async addCustomForm(formDetails: {
    name: string;
    description?: string;
    active?: boolean;
  }): Promise<void> {
    await this.clickElement(this.addCustomFormButton);
    await this.waitForNavigation();
    await this.fillInput(this.customFormNameTextbox, formDetails.name);
    if (formDetails.description) {
      await this.fillInput(this.customFormDescriptionTextbox, formDetails.description);
    }
    if (formDetails.active !== undefined) {
      const isChecked = await this.customFormActiveCheckbox.isChecked();
      if (isChecked !== formDetails.active) {
        await this.clickElement(this.customFormActiveCheckbox);
      }
    }
  }

  // ============================================================================
  // Scheduler Settings Methods
  // ============================================================================

  /**
   * Configure scheduler settings
   * @param settings - Object containing scheduler settings
   */
  async configureSchedulerSettings(settings: {
    appointmentDuration?: string;
    startTime?: string;
    endTime?: string;
    allowDoubleBooking?: boolean;
  }): Promise<void> {
    if (settings.appointmentDuration) {
      await this.appointmentDurationDropdown.selectOption({ label: settings.appointmentDuration });
    }
    if (settings.startTime) {
      await this.fillInput(this.businessHoursStartTime, settings.startTime);
    }
    if (settings.endTime) {
      await this.fillInput(this.businessHoursEndTime, settings.endTime);
    }
    if (settings.allowDoubleBooking !== undefined) {
      const isChecked = await this.allowDoubleBookingCheckbox.isChecked();
      if (isChecked !== settings.allowDoubleBooking) {
        await this.clickElement(this.allowDoubleBookingCheckbox);
      }
    }
  }

  // ============================================================================
  // Security Settings Methods
  // ============================================================================

  /**
   * Configure password policy settings
   * @param policy - Object containing password policy settings
   */
  async configurePasswordPolicy(policy: {
    expirationDays?: number;
    minLength?: number;
    requireUppercase?: boolean;
    requireLowercase?: boolean;
    requireNumbers?: boolean;
    requireSpecialChars?: boolean;
  }): Promise<void> {
    if (policy.expirationDays !== undefined) {
      await this.fillInput(this.passwordExpirationDaysTextbox, policy.expirationDays.toString());
    }
    if (policy.minLength !== undefined) {
      await this.fillInput(this.minPasswordLengthTextbox, policy.minLength.toString());
    }
    if (policy.requireUppercase !== undefined) {
      const isChecked = await this.requireUppercaseCheckbox.isChecked();
      if (isChecked !== policy.requireUppercase) {
        await this.clickElement(this.requireUppercaseCheckbox);
      }
    }
    if (policy.requireLowercase !== undefined) {
      const isChecked = await this.requireLowercaseCheckbox.isChecked();
      if (isChecked !== policy.requireLowercase) {
        await this.clickElement(this.requireLowercaseCheckbox);
      }
    }
    if (policy.requireNumbers !== undefined) {
      const isChecked = await this.requireNumbersCheckbox.isChecked();
      if (isChecked !== policy.requireNumbers) {
        await this.clickElement(this.requireNumbersCheckbox);
      }
    }
    if (policy.requireSpecialChars !== undefined) {
      const isChecked = await this.requireSpecialCharsCheckbox.isChecked();
      if (isChecked !== policy.requireSpecialChars) {
        await this.clickElement(this.requireSpecialCharsCheckbox);
      }
    }
  }

  /**
   * Configure login lockout settings
   * @param settings - Object containing lockout settings
   */
  async configureLockoutSettings(settings: {
    maxAttempts?: number;
    lockoutDurationMinutes?: number;
  }): Promise<void> {
    if (settings.maxAttempts !== undefined) {
      await this.fillInput(this.maxLoginAttemptsTextbox, settings.maxAttempts.toString());
    }
    if (settings.lockoutDurationMinutes !== undefined) {
      await this.fillInput(this.lockoutDurationTextbox, settings.lockoutDurationMinutes.toString());
    }
  }

  /**
   * Set session timeout
   * @param timeoutMinutes - The timeout in minutes
   */
  async setSessionTimeout(timeoutMinutes: number): Promise<void> {
    await this.fillInput(this.sessionTimeoutTextbox, timeoutMinutes.toString());
  }

  // ============================================================================
  // Notification Settings Methods
  // ============================================================================

  /**
   * Configure email notification settings
   * @param settings - Object containing email settings
   */
  async configureEmailSettings(settings: {
    enabled?: boolean;
    adminEmail?: string;
    smtpServer?: string;
    smtpPort?: number;
  }): Promise<void> {
    if (settings.enabled !== undefined) {
      const isChecked = await this.emailNotificationsCheckbox.isChecked();
      if (isChecked !== settings.enabled) {
        await this.clickElement(this.emailNotificationsCheckbox);
      }
    }
    if (settings.adminEmail) {
      await this.fillInput(this.systemAdminEmailTextbox, settings.adminEmail);
    }
    if (settings.smtpServer) {
      await this.fillInput(this.smtpServerTextbox, settings.smtpServer);
    }
    if (settings.smtpPort !== undefined) {
      await this.fillInput(this.smtpPortTextbox, settings.smtpPort.toString());
    }
  }

  /**
   * Enable/disable SMS notifications
   * @param enabled - True to enable, false to disable
   */
  async setSmsNotifications(enabled: boolean): Promise<void> {
    const isChecked = await this.smsNotificationsCheckbox.isChecked();
    if (isChecked !== enabled) {
      await this.clickElement(this.smsNotificationsCheckbox);
    }
  }

  // ============================================================================
  // Audit Settings Methods
  // ============================================================================

  /**
   * Configure audit logging settings
   * @param settings - Object containing audit settings
   */
  async configureAuditSettings(settings: {
    enabled?: boolean;
    retentionDays?: number;
  }): Promise<void> {
    if (settings.enabled !== undefined) {
      const isChecked = await this.enableAuditLoggingCheckbox.isChecked();
      if (isChecked !== settings.enabled) {
        await this.clickElement(this.enableAuditLoggingCheckbox);
      }
    }
    if (settings.retentionDays !== undefined) {
      await this.fillInput(this.auditLogRetentionDaysTextbox, settings.retentionDays.toString());
    }
  }

  // ============================================================================
  // Integration Settings Methods
  // ============================================================================

  /**
   * Configure API settings
   * @param settings - Object containing API settings
   */
  async configureApiSettings(settings: {
    enabled?: boolean;
    generateNewKey?: boolean;
  }): Promise<void> {
    if (settings.enabled !== undefined) {
      const isChecked = await this.apiEnabledCheckbox.isChecked();
      if (isChecked !== settings.enabled) {
        await this.clickElement(this.apiEnabledCheckbox);
      }
    }
    if (settings.generateNewKey) {
      await this.clickElement(this.generateApiKeyButton);
      await this.waitForNetworkIdle();
    }
  }

  /**
   * Get the current API key
   * @returns The API key value
   */
  async getApiKey(): Promise<string> {
    return await this.apiKeyTextbox.inputValue();
  }

  /**
   * Enable/disable HL7 integration
   * @param enabled - True to enable, false to disable
   */
  async setHl7Integration(enabled: boolean): Promise<void> {
    const isChecked = await this.hl7IntegrationCheckbox.isChecked();
    if (isChecked !== enabled) {
      await this.clickElement(this.hl7IntegrationCheckbox);
    }
  }

  /**
   * Enable/disable FHIR integration
   * @param enabled - True to enable, false to disable
   */
  async setFhirIntegration(enabled: boolean): Promise<void> {
    const isChecked = await this.fhirIntegrationCheckbox.isChecked();
    if (isChecked !== enabled) {
      await this.clickElement(this.fhirIntegrationCheckbox);
    }
  }

  // ============================================================================
  // Form Action Methods
  // ============================================================================

  /**
   * Submit the system settings form
   */
  async submitForm(): Promise<void> {
    await this.clickElement(this.submitButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Cancel and discard changes
   */
  async cancelForm(): Promise<void> {
    await this.clickElement(this.cancelButton);
    await this.waitForNavigation();
  }

  /**
   * Reset all settings to defaults
   * @param confirm - Whether to confirm the reset
   */
  async resetToDefaults(confirm: boolean = true): Promise<void> {
    await this.clickElement(this.resetToDefaultsButton);
    if (confirm) {
      await this.clickElement(this.confirmYesButton);
    } else {
      await this.clickElement(this.confirmNoButton);
    }
    await this.waitForNetworkIdle();
  }

  /**
   * Save all system settings
   */
  async saveSettings(): Promise<void> {
    await this.submitForm();
  }
}
