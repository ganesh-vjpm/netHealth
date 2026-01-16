import { Page, Locator } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * WoundExpert Dashboard Page Object
 *
 * Represents the main WoundExpert dashboard containing widgets, metrics,
 * quick actions, and navigation to various application modules.
 *
 * @extends BasePage
 */
export class DashboardPage extends BasePage {
  /** URL pattern for dashboard page */
  public static readonly URL_PATTERN = '**/dashboard**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/dashboard';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/dashboard/;
  }

  // ============================================================================
  // Header and Navigation Locators
  // ============================================================================

  /**
   * Dashboard page title/header
   */
  get dashboardTitle(): Locator {
    return this.page.locator('h3').filter({ hasText: 'Dashboard' });
  }

  /**
   * Patient Dashboard title for patient-specific dashboard view
   */
  get patientDashboardTitle(): Locator {
    return this.page.locator('h3').filter({ hasText: 'Patient Dashboard' });
  }

  /**
   * Quick actions dropdown for common operations
   */
  get quickActionsDropdown(): Locator {
    return this.page.locator('#ddlQuickActions');
  }

  /**
   * Add Widgets button to customize dashboard
   */
  get addWidgetsButton(): Locator {
    return this.page.locator('a').filter({ hasText: 'Add Widgets' });
  }

  /**
   * Add More Widgets button in widget configuration
   */
  get addMoreWidgetsButton(): Locator {
    return this.page.locator('input[value="Add More Widgets"]');
  }

  /**
   * Save button for dashboard configuration
   */
  get saveButton(): Locator {
    return this.page.locator('input[value="Save"]');
  }

  /**
   * Back to Dashboard link
   */
  get backToDashboardLink(): Locator {
    return this.page.locator('a').filter({ hasText: 'Back to Dashboard' });
  }

  // ============================================================================
  // Widget Container Locators
  // ============================================================================

  /**
   * Container for all dashboard widgets
   */
  get widgetContainer(): Locator {
    return this.page.locator('.dashboard-widgetBox');
  }

  /**
   * Empty placeholder for adding new widgets
   */
  get widgetPlaceholder(): Locator {
    return this.page.locator('.dashboard-widgetBox.ui-droppable.widgetBox-empty:not([style*="display: none"])');
  }

  /**
   * Toast/alert container for widget notifications
   */
  get widgetBoxAlert(): Locator {
    return this.page.locator('#toast-container');
  }

  /**
   * Get widget by its title text
   * @param title - The title of the widget
   */
  getWidgetByTitle(title: string): Locator {
    return this.page.locator('.widget-header').filter({ hasText: title });
  }

  /**
   * Get widget's "more" link by widget title
   * @param widgetTitle - The title of the widget
   */
  getWidgetMoreLink(widgetTitle: string): Locator {
    return this.page.locator(`//div[@class='widget-header'][./span[.='${widgetTitle}']]/a[contains(text(),'more')]`);
  }

  // ============================================================================
  // Patient Dashboard Specific Locators
  // ============================================================================

  /**
   * Start Visit button on patient dashboard
   */
  get startVisitButton(): Locator {
    return this.page.locator('input[value*="Start Visit"]');
  }

  /**
   * Create Visit button on patient dashboard
   */
  get createVisitButton(): Locator {
    return this.page.locator('input[value*="Create Visit"]');
  }

  /**
   * Check Eligibility button in start visit modal
   */
  get checkEligibilityButton(): Locator {
    return this.page.locator('button').filter({ hasText: 'Check Eligibility' });
  }

  /**
   * Treatment Cycles widget title
   */
  get treatmentCyclesWidget(): Locator {
    return this.page.locator('span').filter({ hasText: 'Treatment Cycles' });
  }

  /**
   * Treatment Cycles "more" link
   */
  get treatmentCyclesMoreLink(): Locator {
    return this.page.locator("//span[.='Treatment Cycles']/../a");
  }

  /**
   * Patient Visit Documentation "more" link
   */
  get patientVisitDocumentationMoreLink(): Locator {
    return this.getWidgetMoreLink('Patient Visit Documentation');
  }

  /**
   * Patient Visit "more" link
   */
  get patientVisitMoreLink(): Locator {
    return this.getWidgetMoreLink('Patient Visit');
  }

  /**
   * Patient Encounter "more" link
   */
  get patientEncounterMoreLink(): Locator {
    return this.getWidgetMoreLink('Patient Encounter');
  }

  /**
   * Insurance widget "more" link
   */
  get insuranceMoreLink(): Locator {
    return this.getWidgetMoreLink('Insurance');
  }

  /**
   * Communications widget "more" link
   */
  get communicationsMoreLink(): Locator {
    return this.getWidgetMoreLink('Communications');
  }

  /**
   * Digital Intake link for patient
   */
  get digitalIntakeLink(): Locator {
    return this.page.locator('.patient-digital-intake-link');
  }

  /**
   * Account Number display
   */
  get accountNumber(): Locator {
    return this.page.locator("//label[text()='A/C #:']/../following-sibling::div/label");
  }

  /**
   * Payment alert for overdue balance
   */
  get paymentAlert(): Locator {
    return this.page.locator("span:has(i.fa-warning)").filter({ hasText: 'Patient has Overdue Balance' });
  }

  // ============================================================================
  // Modal Locators
  // ============================================================================

  /**
   * Modal OK button
   */
  get modalOkButton(): Locator {
    return this.page.locator('button').filter({ hasText: 'OK' });
  }

  /**
   * Modal Cancel button
   */
  get modalCancelButton(): Locator {
    return this.page.locator('button').filter({ hasText: 'Cancel' });
  }

  /**
   * Visit outside admission warning popup OK button
   */
  get visitOutsideAdmissionOkButton(): Locator {
    return this.page.locator('#btnWarningModalOk');
  }

  /**
   * Patient Eligibility Verification modal cancel button
   */
  get eligibilityModalCancelButton(): Locator {
    return this.page.locator("//h2[text()='Patient Eligibility Verification']/..//button[text()='Cancel']");
  }

  /**
   * View Eligibility Report icon (enabled state)
   */
  get viewEligibilityReportIcon(): Locator {
    return this.page.locator("//a[.='Check Eligibility']/following-sibling::a/i[contains(@class,'fa-file-text')]");
  }

  /**
   * Patient Feedback Request modal
   */
  get patientFeedbackRequestModal(): Locator {
    return this.page.locator('#request-patient-feedback-modal');
  }

  /**
   * Feedback Requested confirmation text
   */
  get feedbackRequestedText(): Locator {
    return this.page.locator('div').filter({ hasText: 'Feedback Requested' });
  }

  /**
   * Patient feedback success message
   */
  get patientFeedbackSuccessMessage(): Locator {
    return this.page.locator('span').filter({ hasText: 'Patient feedback successfully requested.' });
  }

  // ============================================================================
  // Statement Locators
  // ============================================================================

  /**
   * Create Statement button
   */
  get createStatementButton(): Locator {
    return this.page.locator('button').filter({ hasText: 'Create Statement' });
  }

  /**
   * Create Statement tab
   */
  get createStatementTab(): Locator {
    return this.page.locator('input[value="Create Statement"]');
  }

  /**
   * Next Statement Date label
   */
  get nextStatementDate(): Locator {
    return this.page.locator('#nextStatementDate');
  }

  /**
   * Next Statement Number label
   */
  get nextStatementNumber(): Locator {
    return this.page.locator('#nextStatementNumber');
  }

  /**
   * Next Statement Past Due Date label
   */
  get nextStatementPastDueDate(): Locator {
    return this.page.locator('#nextStatementPastDueDate');
  }

  /**
   * Next Statement Dunning Message label
   */
  get nextStatementDunningMessage(): Locator {
    return this.page.locator('#nextStatementDunningMessage');
  }

  // ============================================================================
  // Address Warning Locators
  // ============================================================================

  /**
   * Address update warning message
   */
  get addressUpdateWarningMessage(): Locator {
    return this.page.locator('.error--text');
  }

  /**
   * Address update warning hyperlink
   */
  get addressUpdateWarningHyperlink(): Locator {
    return this.page.locator("//div/a[contains(text(),'here')]");
  }

  // ============================================================================
  // Component of Care Locators
  // ============================================================================

  /**
   * Component of Care label text
   */
  get componentOfCareText(): Locator {
    return this.page.locator("//div[text()='component of care label:']/following-sibling::div");
  }

  // ============================================================================
  // Dashboard Metrics/KPI Widgets
  // ============================================================================

  /**
   * Dashboard section container
   */
  get dashboardSection(): Locator {
    return this.page.locator('#claims-dashboard-section, .dashboard-section');
  }

  /**
   * Dashboard header component
   */
  get dashboardHeader(): Locator {
    return this.page.locator('.claims-dashboard-header, .dashboard-header');
  }

  /**
   * Dashboard top bar with KPI widgets
   */
  get dashboardTopBar(): Locator {
    return this.page.locator('.claims-dashboard-top-bar, .dashboard-top-bar');
  }

  /**
   * Dashboard overview section
   */
  get dashboardOverview(): Locator {
    return this.page.locator('.claims-overview-container, .dashboard-overview');
  }

  /**
   * Graphs collapse/expand arrow
   */
  get graphsCollapseArrow(): Locator {
    return this.page.locator('.collapse-arrow-claim-graphs, .collapse-arrow');
  }

  /**
   * Graph container for dashboard charts
   */
  get graphContainer(): Locator {
    return this.page.locator('.claims-dashboard-graph-container, .graph-container');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to the main dashboard page
   */
  async navigateToDashboard(): Promise<void> {
    await this.goto(DashboardPage.PATH);
  }

  /**
   * Navigate to a patient's dashboard by patient ID
   * @param patientId - The patient ID
   */
  async navigateToPatientDashboard(patientId: string): Promise<void> {
    await this.goto(`/patient/${patientId}/dashboard`);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the dashboard page is loaded
   * @returns True if the dashboard is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const quickActionsVisible = await this.isVisible(this.quickActionsDropdown);
      const addWidgetsVisible = await this.isVisible(this.addWidgetsButton);
      return quickActionsVisible && addWidgetsVisible;
    } catch {
      return false;
    }
  }

  /**
   * Check if the patient dashboard is loaded
   * @returns True if the patient dashboard is loaded
   */
  async isPatientDashboardLoaded(): Promise<boolean> {
    try {
      return await this.isVisible(this.patientDashboardTitle);
    } catch {
      return false;
    }
  }

  /**
   * Wait for dashboard to fully load
   */
  async waitForDashboardLoad(): Promise<void> {
    await this.waitForElement(this.quickActionsDropdown);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Widget Management Methods
  // ============================================================================

  /**
   * Open the add widgets configuration panel
   */
  async openAddWidgetsPanel(): Promise<void> {
    await this.clickElement(this.addWidgetsButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Save dashboard widget configuration
   */
  async saveWidgetConfiguration(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Check if a specific widget is displayed
   * @param widgetTitle - The title of the widget to check
   * @returns True if the widget is visible
   */
  async isWidgetDisplayed(widgetTitle: string): Promise<boolean> {
    return await this.isVisible(this.getWidgetByTitle(widgetTitle));
  }

  /**
   * Click the "more" link on a specific widget
   * @param widgetTitle - The title of the widget
   */
  async clickWidgetMoreLink(widgetTitle: string): Promise<void> {
    await this.clickElement(this.getWidgetMoreLink(widgetTitle));
    await this.waitForNavigation();
  }

  /**
   * Get the count of visible widget placeholders
   * @returns Number of empty widget placeholders
   */
  async getEmptyWidgetPlaceholderCount(): Promise<number> {
    return await this.widgetPlaceholder.count();
  }

  // ============================================================================
  // Quick Actions Methods
  // ============================================================================

  /**
   * Select an option from the quick actions dropdown
   * @param action - The action to select
   */
  async selectQuickAction(action: string): Promise<void> {
    await this.quickActionsDropdown.selectOption({ label: action });
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Visit Methods
  // ============================================================================

  /**
   * Click the Start Visit button
   */
  async clickStartVisit(): Promise<void> {
    await this.clickElement(this.startVisitButton);
  }

  /**
   * Click the Create Visit button
   */
  async clickCreateVisit(): Promise<void> {
    await this.clickElement(this.createVisitButton);
  }

  /**
   * Click Check Eligibility button
   */
  async clickCheckEligibility(): Promise<void> {
    await this.clickElement(this.checkEligibilityButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Modal Methods
  // ============================================================================

  /**
   * Click OK button on modal dialog
   */
  async clickModalOk(): Promise<void> {
    await this.clickElement(this.modalOkButton);
  }

  /**
   * Click Cancel button on modal dialog
   */
  async clickModalCancel(): Promise<void> {
    await this.clickElement(this.modalCancelButton);
  }

  /**
   * Dismiss the visit outside admission warning
   */
  async dismissVisitOutsideAdmissionWarning(): Promise<void> {
    if (await this.isVisible(this.visitOutsideAdmissionOkButton)) {
      await this.clickElement(this.visitOutsideAdmissionOkButton);
    }
  }

  // ============================================================================
  // Statement Methods
  // ============================================================================

  /**
   * Click Create Statement button
   */
  async clickCreateStatement(): Promise<void> {
    await this.clickElement(this.createStatementButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Get the next statement date value
   * @returns The next statement date text
   */
  async getNextStatementDateText(): Promise<string> {
    return await this.getTextContent(this.nextStatementDate);
  }

  // ============================================================================
  // Graph Methods
  // ============================================================================

  /**
   * Toggle the graphs panel collapse/expand state
   */
  async toggleGraphsPanel(): Promise<void> {
    await this.clickElement(this.graphsCollapseArrow);
  }

  /**
   * Check if graphs panel is collapsed
   * @returns True if graphs are collapsed
   */
  async isGraphsPanelCollapsed(): Promise<boolean> {
    const arrowClass = await this.graphsCollapseArrow.locator('i').getAttribute('class');
    return arrowClass?.includes('fa-angle-double-left') ?? false;
  }
}
