import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Wound Assessment Page Object
 *
 * Represents the wound assessment form in the WoundExpert clinical workflow.
 * This page handles wound status documentation, wound details, and clinical
 * wound characteristics assessment.
 *
 * @remarks
 * Source References:
 * - c:\git\xfit\NetHealth.EHR.Web\App\Pages\Reports\Wounds\WoundAnalysisReport.vue
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\WoundAssessmentPageObjects.cs
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Xfit\TestMethods\Documents\WoundAssessment.cs
 *
 * @extends BasePage
 */
export class WoundAssessmentPage extends BasePage {
  /** URL pattern for wound assessment page */
  public static readonly URL_PATTERN = '**/wound-assessment**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/workflow/wound-assessment';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/wound-assessment|\/workflow\/wound-assessment/;
  }

  // ============================================================================
  // Page Header and Navigation Locators
  // ============================================================================

  /**
   * Wound Assessment page heading
   */
  get woundAssessmentHeading(): Locator {
    return this.page.locator('h2, h3').filter({ hasText: 'Wound Assessment' });
  }

  /**
   * Active Wounds label
   */
  get activeWoundsLabel(): Locator {
    return this.page.locator('h2, h3').filter({ hasText: 'Active Wounds' });
  }

  /**
   * Wound Assessment Details heading (viewer mode)
   */
  get woundAssessmentDetailsHeading(): Locator {
    return this.page.locator('#ctl02_headerDocumentName');
  }

  /**
   * Previous Versions dropdown
   */
  get previousVersionsDropdown(): Locator {
    return this.page.locator("//a[contains(text(),'Previous')]");
  }

  // ============================================================================
  // Wound Status Section Locators
  // ============================================================================

  /**
   * Wound Status section heading
   */
  get woundStatusLabel(): Locator {
    return this.page.locator("//h2[text()='Wound Status']");
  }

  /**
   * Wound Location label
   */
  get woundLocationLabel(): Locator {
    return this.page.locator("span[id$='divWoundStatus_lblWoundLocation']");
  }

  /**
   * Wound Type label
   */
  get woundTypeLabel(): Locator {
    return this.page.locator("span[id$='divWoundStatus_lblWoundType']");
  }

  /**
   * Wound Status dropdown
   */
  get woundStatusDropdown(): Locator {
    return this.page.locator("//select[@id='ctl08_woundTabs_lvWounds_ctrl0_ctl01_divWoundStatus_ddlWoundStatus']");
  }

  /**
   * Expand Wound Details link
   */
  get expandWoundDetailsLink(): Locator {
    return this.page.locator('#lnkToggleWoundDetails');
  }

  /**
   * Date Acquired text field
   */
  get dateAcquiredInput(): Locator {
    return this.page.locator("input[id$='divWoundStatus_dcDateAcquired']");
  }

  // ============================================================================
  // Wound Tabs and Selection Locators
  // ============================================================================

  /**
   * Wound Tabs container for multiple wounds
   */
  get woundTabsContainer(): Locator {
    return this.page.locator('#woundTabs, .wound-tabs');
  }

  /**
   * Active wound tabs toggle (Active/Inactive)
   */
  get activeWoundsToggle(): Locator {
    return this.page.locator('.v-btn-toggle');
  }

  /**
   * Active Wounds button in toggle
   */
  get activeWoundsButton(): Locator {
    return this.page.locator('.v-btn').filter({ hasText: 'Active Wounds' });
  }

  /**
   * Inactive Wounds button in toggle
   */
  get inactiveWoundsButton(): Locator {
    return this.page.locator('.v-btn').filter({ hasText: 'Inactive Wounds' });
  }

  /**
   * Get wound tab by wound number
   * @param woundNumber - The wound number (e.g., "1", "2")
   */
  getWoundTab(woundNumber: string): Locator {
    return this.page.locator(`//a[contains(text(),'Wound ${woundNumber}')]`);
  }

  /**
   * Get wound tab containing specific text
   * @param text - Text content in the wound tab
   */
  getWoundTabByText(text: string): Locator {
    return this.page.locator(`.//a[contains(text(),'${text}')]`);
  }

  // ============================================================================
  // Wound Type Selection Locators
  // ============================================================================

  /**
   * Wound Type dropdown for adding new wound
   */
  get woundTypeDropdown(): Locator {
    return this.page.locator("select[id$='ddlWoundType'], #ddlWoundType");
  }

  /**
   * Body Part dropdown for wound location
   */
  get bodyPartDropdown(): Locator {
    return this.page.locator("select[id$='ddlBodyPart'], #ddlBodyPart");
  }

  // ============================================================================
  // Wound Description Section Locators
  // ============================================================================

  /**
   * Wound Encounter dropdown
   */
  get woundEncounterDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlWoundEncounter')]");
  }

  /**
   * Wound Progress dropdown
   */
  get woundProgressDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlWoundProgress')]");
  }

  /**
   * Thickness/Stage dropdown
   */
  get thicknessDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlStage')]");
  }

  /**
   * Exudate Amount dropdown
   */
  get exudateAmountDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlExudateAmount') and not(ancestor::tr[contains(@style,'display:none')])]");
  }

  /**
   * Exudate Type dropdown
   */
  get exudateTypeDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlExudateTypeBWAT')]");
  }

  /**
   * Wound Color dropdown
   */
  get colorDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlColor')]");
  }

  /**
   * Culture Sent dropdown
   */
  get cultureSentDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlCultureSent')]");
  }

  /**
   * Date Culture Sent input
   */
  get dateCultureSentInput(): Locator {
    return this.page.locator("//input[contains(@id,'DateCultureSent')]");
  }

  /**
   * Odor dropdown
   */
  get odorDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'Odor')]");
  }

  /**
   * Pain dropdown
   */
  get painDropdown(): Locator {
    return this.page.locator("(//select[contains(@id,'ddlPain')])[1]");
  }

  /**
   * Edges dropdown
   */
  get edgesDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlEdges')]");
  }

  /**
   * Less Than 20% Slough dropdown
   */
  get lessThan20SloughDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'LessThan20')]");
  }

  /**
   * Necrotic Tissue Amount dropdown
   */
  get necroticTissueAmountDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'NecroticTissueAmount')]");
  }

  /**
   * Necrotic Tissue Type dropdown
   */
  get necroticTissueTypeDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'NecroticTissueType')]");
  }

  /**
   * Skin Color Surrounding Wound dropdown
   */
  get skinColorSurroundingWoundDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ColorSurroundingWound')]");
  }

  /**
   * Peripheral Tissue Edema dropdown
   */
  get peripheralTissueEdemaDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlPeripheralTissueEdema')]");
  }

  /**
   * Peripheral Tissue Induration dropdown
   */
  get peripheralTissueIndurationDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlPeripheralTissueInduration')]");
  }

  /**
   * Slough dropdown
   */
  get sloughDropdown(): Locator {
    return this.page.locator("(//select[contains(@id,'ddlSlough')])[2]");
  }

  /**
   * Epithelialization dropdown
   */
  get epithelializationDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlEpithelializationBWAT')]");
  }

  /**
   * Granulation Tissue Type dropdown
   */
  get granulationTissueTypeDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlGranulationTissueType')]");
  }

  // ============================================================================
  // Stage/Wagner Scale Section Locators
  // ============================================================================

  /**
   * Wagner Scale link label
   */
  get wagnerScaleLink(): Locator {
    return this.page.locator("//a[text()='Wagner Scale:']");
  }

  /**
   * Wagner Scale popup
   */
  get wagnerScalePopup(): Locator {
    return this.page.locator("//div[@class='PopUp OpenPopUp']");
  }

  /**
   * Wagner Scale dropdown
   */
  get wagnerScaleDropdown(): Locator {
    return this.page.locator("//select[@id='ctl08_woundTabs_lvWounds_ctrl0_ctl01_ddlStage']");
  }

  /**
   * Stage link label
   */
  get stageLink(): Locator {
    return this.page.locator("//a[text()='Stage:']");
  }

  /**
   * Stage popup
   */
  get stagePopup(): Locator {
    return this.page.locator("//div[@class='PopUp OpenPopUp' and @id='divStageDescription']");
  }

  /**
   * Stage dropdown
   */
  get stageDropdown(): Locator {
    return this.page.locator("//select[@id='ctl08_woundTabs_lvWounds_ctrl0_ctl01_ddlStage']");
  }

  // ============================================================================
  // Photos Section Locators
  // ============================================================================

  /**
   * Photos section heading
   */
  get photosSectionHeading(): Locator {
    return this.page.locator("//h2[text()='Photos']");
  }

  /**
   * Browse button for photo upload
   */
  get browseButton(): Locator {
    return this.page.locator('#photoInput0');
  }

  /**
   * Photo upload container
   */
  get photoUploadContainer(): Locator {
    return this.page.locator('.photo-upload-container, [data-photo-upload]');
  }

  // ============================================================================
  // Hypergranulation Section Locators
  // ============================================================================

  /**
   * Hypergranulated Yes radio button
   */
  get hypergranulatedYesRadio(): Locator {
    return this.page.locator("//table[@id='ctl08_woundTabs_lvWounds_ctrl1_ctl01_divWoundMeasurements_rbHypergranulated']//label[text()='Yes']");
  }

  /**
   * Hypergranulated No radio button
   */
  get hypergranulatedNoRadio(): Locator {
    return this.page.locator("//table[@id='ctl08_woundTabs_lvWounds_ctrl1_ctl01_divWoundMeasurements_rbHypergranulated']//label[text()='No']");
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.getByRole('button', { name: 'Save', exact: true });
  }

  /**
   * Save and Next button
   */
  get saveAndNextButton(): Locator {
    return this.page.locator('#btnWorkflowSaveNext, [id$="WorkflowSaveAndNextButton"]');
  }

  /**
   * Save and Next Wound button
   */
  get saveAndNextWoundButton(): Locator {
    return this.page.locator('[id$="WorkflowSaveAndNextWoundButton"]');
  }

  /**
   * Cancel button
   */
  get cancelButton(): Locator {
    return this.page.locator('#btnWorkflowCancel');
  }

  /**
   * Discard button
   */
  get discardButton(): Locator {
    return this.page.getByRole('button', { name: 'Discard' });
  }

  // ============================================================================
  // Viewer Section Locators
  // ============================================================================

  /**
   * Viewer Length value
   */
  get viewerLengthValue(): Locator {
    return this.page.locator('#ctl03_lblLength');
  }

  /**
   * Viewer Width value
   */
  get viewerWidthValue(): Locator {
    return this.page.locator('#ctl03_lblWidth');
  }

  /**
   * Viewer Depth value
   */
  get viewerDepthValue(): Locator {
    return this.page.locator('#ctl03_lblDepth');
  }

  /**
   * Viewer Wound Encounter value
   */
  get viewerWoundEncounterValue(): Locator {
    return this.page.locator('#ctl03_lblWoundEncounter');
  }

  /**
   * Viewer Wound Progress value
   */
  get viewerWoundProgressValue(): Locator {
    return this.page.locator('#ctl03_lblWoundProgress');
  }

  /**
   * Viewer Thickness/Stage value
   */
  get viewerThicknessValue(): Locator {
    return this.page.locator('#ctl03_lblStage');
  }

  /**
   * Viewer Exudate Amount value
   */
  get viewerExudateAmountValue(): Locator {
    return this.page.locator('#ctl03_lblExudateAmmount');
  }

  /**
   * Viewer Exudate Type value
   */
  get viewerExudateTypeValue(): Locator {
    return this.page.locator('#ctl03_lblExudateType');
  }

  /**
   * Viewer Color value
   */
  get viewerColorValue(): Locator {
    return this.page.locator('#ctl03_lblColor');
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to wound assessment page
   */
  async navigateToWoundAssessment(): Promise<void> {
    await this.goto(WoundAssessmentPage.PATH);
  }

  /**
   * Navigate to wound assessment via workflow
   * @param patientId - The patient ID
   * @param visitId - The visit ID
   */
  async navigateViaWorkflow(patientId: string, visitId: string): Promise<void> {
    await this.goto(`/patient/${patientId}/visit/${visitId}/workflow/wound-assessment`);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the wound assessment page is loaded
   * @returns True if the wound assessment page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const headingVisible = await this.isVisible(this.woundAssessmentHeading);
      const activeWoundsVisible = await this.isVisible(this.activeWoundsLabel);
      return headingVisible || activeWoundsVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for wound assessment page to fully load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.woundStatusLabel);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Wound Tab Methods
  // ============================================================================

  /**
   * Select a wound tab by wound number
   * @param woundNumber - The wound number to select
   */
  async selectWoundTab(woundNumber: string): Promise<void> {
    await this.clickElement(this.getWoundTab(woundNumber));
    await this.waitForNetworkIdle();
  }

  /**
   * Toggle to active wounds view
   */
  async showActiveWounds(): Promise<void> {
    await this.clickElement(this.activeWoundsButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Toggle to inactive wounds view
   */
  async showInactiveWounds(): Promise<void> {
    await this.clickElement(this.inactiveWoundsButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Expand wound details section
   */
  async expandWoundDetails(): Promise<void> {
    await this.clickElement(this.expandWoundDetailsLink);
  }

  // ============================================================================
  // Wound Status Methods
  // ============================================================================

  /**
   * Get the current wound location text
   * @returns The wound location text
   */
  async getWoundLocation(): Promise<string> {
    return await this.getTextContent(this.woundLocationLabel);
  }

  /**
   * Get the current wound type text
   * @returns The wound type text
   */
  async getWoundType(): Promise<string> {
    return await this.getTextContent(this.woundTypeLabel);
  }

  /**
   * Set the wound status
   * @param status - The status to set (e.g., "Active", "Resolved")
   */
  async setWoundStatus(status: string): Promise<void> {
    await this.woundStatusDropdown.selectOption({ label: status });
  }

  /**
   * Set the date acquired
   * @param date - The date string (MM/DD/YYYY format)
   */
  async setDateAcquired(date: string): Promise<void> {
    await this.enterDateField(this.dateAcquiredInput, date);
  }

  // ============================================================================
  // Wound Description Methods
  // ============================================================================

  /**
   * Set the wound encounter type
   * @param encounterType - The encounter type value
   */
  async setWoundEncounter(encounterType: string): Promise<void> {
    await this.woundEncounterDropdown.selectOption({ label: encounterType });
  }

  /**
   * Set the wound progress
   * @param progress - The progress value
   */
  async setWoundProgress(progress: string): Promise<void> {
    await this.woundProgressDropdown.selectOption({ label: progress });
  }

  /**
   * Set the thickness/stage
   * @param thickness - The thickness/stage value
   */
  async setThickness(thickness: string): Promise<void> {
    await this.thicknessDropdown.selectOption({ label: thickness });
  }

  /**
   * Set the exudate amount
   * @param amount - The exudate amount value
   */
  async setExudateAmount(amount: string): Promise<void> {
    await this.exudateAmountDropdown.selectOption({ label: amount });
  }

  /**
   * Set the exudate type
   * @param type - The exudate type value
   */
  async setExudateType(type: string): Promise<void> {
    await this.exudateTypeDropdown.selectOption({ label: type });
  }

  /**
   * Set the wound color
   * @param color - The color value
   */
  async setColor(color: string): Promise<void> {
    await this.colorDropdown.selectOption({ label: color });
  }

  /**
   * Set the culture sent status
   * @param status - The culture sent status
   */
  async setCultureSent(status: string): Promise<void> {
    await this.cultureSentDropdown.selectOption({ label: status });
  }

  /**
   * Set the odor
   * @param odor - The odor value
   */
  async setOdor(odor: string): Promise<void> {
    await this.odorDropdown.selectOption({ label: odor });
  }

  /**
   * Set the pain level
   * @param pain - The pain level value
   */
  async setPain(pain: string): Promise<void> {
    await this.painDropdown.selectOption({ label: pain });
  }

  /**
   * Set the edges
   * @param edges - The edges value
   */
  async setEdges(edges: string): Promise<void> {
    await this.edgesDropdown.selectOption({ label: edges });
  }

  // ============================================================================
  // Add/Delete Wound Methods
  // ============================================================================

  /**
   * Add a new wound
   * @param woundType - The type of wound
   * @param bodyPart - The body part location
   */
  async addWound(woundType: string, bodyPart: string): Promise<void> {
    await this.woundTypeDropdown.selectOption({ label: woundType });
    await this.bodyPartDropdown.selectOption({ label: bodyPart });
    await this.clickElement(this.saveAndNextWoundButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Delete/Resolve the current wound
   */
  async resolveWound(): Promise<void> {
    await this.setWoundStatus('Resolved');
    await this.clickElement(this.saveAndNextWoundButton);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Wagner Scale / Stage Methods
  // ============================================================================

  /**
   * Set the Wagner Scale value
   * @param value - The Wagner Scale value
   */
  async setWagnerScale(value: string): Promise<void> {
    await this.wagnerScaleDropdown.selectOption({ label: value });
  }

  /**
   * Open Wagner Scale popup and select value
   * @param value - The value to select from popup
   */
  async selectWagnerScaleFromPopup(value: string): Promise<void> {
    await this.clickElement(this.wagnerScaleLink);
    await this.page.waitForTimeout(500);
    if (await this.isVisible(this.wagnerScalePopup)) {
      await this.page.locator(`//a[contains(text(),'${value}')]`).click();
    }
  }

  /**
   * Set the Stage value
   * @param value - The Stage value
   */
  async setStage(value: string): Promise<void> {
    await this.stageDropdown.selectOption({ label: value });
  }

  /**
   * Open Stage popup and select value
   * @param value - The value to select from popup
   */
  async selectStageFromPopup(value: string): Promise<void> {
    await this.clickElement(this.stageLink);
    await this.page.waitForTimeout(500);
    if (await this.isVisible(this.stagePopup)) {
      await this.page.locator(`//a[contains(text(),'${value}')]`).click();
    }
  }

  // ============================================================================
  // Save/Submit Methods
  // ============================================================================

  /**
   * Save the wound assessment
   */
  async save(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Save and continue to next step
   */
  async saveAndNext(): Promise<void> {
    await this.clickElement(this.saveAndNextButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Save and continue to next wound
   */
  async saveAndNextWound(): Promise<void> {
    await this.clickElement(this.saveAndNextWoundButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Discard changes
   */
  async discard(): Promise<void> {
    await this.clickElement(this.discardButton);
  }

  // ============================================================================
  // Previous Versions Methods
  // ============================================================================

  /**
   * Open previous versions dropdown
   */
  async openPreviousVersions(): Promise<void> {
    await this.clickElement(this.previousVersionsDropdown);
  }

  /**
   * Select a previous version by date
   * @param date - The submission date of the version
   */
  async selectPreviousVersion(date: string): Promise<void> {
    await this.openPreviousVersions();
    await this.page.locator(`//*[contains(@class,'v-list-item')]/div//a[contains(text(),'${date}')]`).click();
  }

  // ============================================================================
  // Viewer Verification Methods
  // ============================================================================

  /**
   * Get viewer length value
   * @returns The length value from viewer
   */
  async getViewerLength(): Promise<string> {
    return await this.getTextContent(this.viewerLengthValue);
  }

  /**
   * Get viewer width value
   * @returns The width value from viewer
   */
  async getViewerWidth(): Promise<string> {
    return await this.getTextContent(this.viewerWidthValue);
  }

  /**
   * Get viewer depth value
   * @returns The depth value from viewer
   */
  async getViewerDepth(): Promise<string> {
    return await this.getTextContent(this.viewerDepthValue);
  }
}
