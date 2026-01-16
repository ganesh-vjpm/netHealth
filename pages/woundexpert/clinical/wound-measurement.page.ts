import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Wound Measurement Page Object
 *
 * Represents the wound measurement tools in the WoundExpert clinical workflow.
 * This page handles wound dimension measurements, tunneling, undermining,
 * sinus tract documentation, and calculated area/volume metrics.
 *
 * @remarks
 * Source References:
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\WoundAssessmentPageObjects.cs
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Xfit\TestMethods\Documents\WoundAssessment.cs
 * - c:\git\xfit\NetHealth.WoundExpert.Controls\ (wound measurement controls)
 *
 * @extends BasePage
 */
export class WoundMeasurementPage extends BasePage {
  /** URL pattern for wound measurement page */
  public static readonly URL_PATTERN = '**/wound-measurement**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/workflow/wound-measurement';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/wound-measurement|\/workflow\/wound-measurement/;
  }

  // ============================================================================
  // Page Header Locators
  // ============================================================================

  /**
   * Wound Measurements section heading
   */
  get woundMeasurementsHeading(): Locator {
    return this.page.locator('h2, h3').filter({ hasText: 'Wound Measurements' });
  }

  /**
   * Measurement Grid container
   */
  get measurementGrid(): Locator {
    return this.page.locator('#measurementGrid, .measurement-grid');
  }

  /**
   * Measurement Grid Tab Row for wound selection
   */
  get measurementGridTabRow(): Locator {
    return this.page.locator('.measurement-tab-row, [data-measurement-tabs]');
  }

  // ============================================================================
  // Primary Measurement Locators (Length, Width, Depth)
  // ============================================================================

  /**
   * Length text input
   */
  get lengthInput(): Locator {
    return this.page.locator("input[id$='divWoundMeasurements_txtLength']");
  }

  /**
   * Width text input
   */
  get widthInput(): Locator {
    return this.page.locator("input[id$='divWoundMeasurements_txtWidth']");
  }

  /**
   * Depth text input
   */
  get depthInput(): Locator {
    return this.page.locator("input[id$='divWoundMeasurements_txtDepth']");
  }

  /**
   * Area text input (calculated or manual)
   */
  get areaInput(): Locator {
    return this.page.locator("input[id$='divWoundMeasurements_txtArea']");
  }

  /**
   * Volume text input (calculated or manual)
   */
  get volumeInput(): Locator {
    return this.page.locator("input[id$='divWoundMeasurements_txtVolume']");
  }

  /**
   * No Measurable Depth checkbox
   */
  get noMeasurableDepthCheckbox(): Locator {
    return this.page.locator("//input[@id='ctl08_woundTabs_lvWounds_ctrl1_ctl01_divWoundMeasurements_chkNoMeasurableDepth']");
  }

  /**
   * No Measurable Depth confirmation Yes button
   */
  get noMeasurableDepthYesButton(): Locator {
    return this.page.locator("(//img[@alt='Yes'])[4]");
  }

  // ============================================================================
  // Previous Measurement Values Locators
  // ============================================================================

  /**
   * Previous Length value label
   */
  get previousLengthValue(): Locator {
    return this.page.locator("//span[contains(@id,'PrevLength')]");
  }

  /**
   * Previous Width value label
   */
  get previousWidthValue(): Locator {
    return this.page.locator("//span[contains(@id,'PrevWidth')]");
  }

  /**
   * Previous Depth value label
   */
  get previousDepthValue(): Locator {
    return this.page.locator("//span[contains(@id,'PrevDepth')]");
  }

  /**
   * Previous Area value label
   */
  get previousAreaValue(): Locator {
    return this.page.locator("//span[contains(@id,'PrevArea')]");
  }

  /**
   * Previous Volume value label
   */
  get previousVolumeValue(): Locator {
    return this.page.locator("//span[contains(@id,'PrevVolume')]");
  }

  // ============================================================================
  // Tunneling Section Locators
  // ============================================================================

  /**
   * Tunneling dropdown (Yes/No)
   */
  get tunnelingDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'divWoundMeasurements_ddlTunneling') and @class='bwatControl']");
  }

  /**
   * Tunneling Position 1 dropdown
   */
  get tunnelingPosition1Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlTunnelingPosition1')]");
  }

  /**
   * Tunneling Max Distance 1 input
   */
  get tunnelingMaxDistance1Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtTunnelingDistance1')]");
  }

  /**
   * Add Location link for Tunneling
   */
  get addTunnelingLocationLink(): Locator {
    return this.page.locator("//a[contains(@id,'addTunnelingLocationsLink')]");
  }

  /**
   * Tunneling Position 2 dropdown
   */
  get tunnelingPosition2Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlTunnelingPosition2')]");
  }

  /**
   * Tunneling Max Distance 2 input
   */
  get tunnelingMaxDistance2Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtTunnelingDistance2')]");
  }

  /**
   * Is Tunneling Performed reference value
   */
  get isTunnelingPerformedValue(): Locator {
    return this.page.locator("//span[contains(@id,'lblPrevTunneling') and @class = 'p']");
  }

  // ============================================================================
  // Undermining Section Locators
  // ============================================================================

  /**
   * Undermining dropdown (Yes/No)
   */
  get underminingDropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlUndermining') and @class='bwatControl']");
  }

  /**
   * Undermining Starting Position 1 dropdown
   */
  get underminingStartingPosition1Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlUnderminingStartingPosition1')]");
  }

  /**
   * Undermining Ending Position 1 dropdown
   */
  get underminingEndingPosition1Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlUnderminingEndingPosition1')]");
  }

  /**
   * Undermining Max Distance 1 input
   */
  get underminingMaxDistance1Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtUnderminingDistance1')]");
  }

  /**
   * Add Location link for Undermining
   */
  get addUnderminingLocationLink(): Locator {
    return this.page.locator("//a[contains(@id,'addUnderminingLocationsLink')]");
  }

  /**
   * Undermining Starting Position 2 dropdown
   */
  get underminingStartingPosition2Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlUnderminingStartingPosition2')]");
  }

  /**
   * Undermining Ending Position 2 dropdown
   */
  get underminingEndingPosition2Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlUnderminingEndingPosition2')]");
  }

  /**
   * Undermining Max Distance 2 input
   */
  get underminingMaxDistance2Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtUnderminingDistance2')]");
  }

  /**
   * Is Undermining Performed reference value
   */
  get isUnderminingPerformedValue(): Locator {
    return this.page.locator("//span[contains(@id,'lblPrevUndermining') and @class = 'p']");
  }

  // ============================================================================
  // Sinus Tract Section Locators
  // ============================================================================

  /**
   * Sinus Tract dropdown (Yes/No)
   */
  get sinusTractDropdown(): Locator {
    return this.page.locator("(//select[contains(@id,'ddlSinusTract')])[1]");
  }

  /**
   * Sinus Tract Position 1 dropdown
   */
  get sinusTractPosition1Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlSinusTractPosition1')]");
  }

  /**
   * Sinus Tract Max Distance 1 input
   */
  get sinusTractMaxDistance1Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtSinusTractDistance1')]");
  }

  /**
   * Add Location link for Sinus Tract
   */
  get addSinusTractLocationLink(): Locator {
    return this.page.locator("//a[contains(@id,'addSinusTractLocationsLink')]");
  }

  /**
   * Sinus Tract Position 2 dropdown
   */
  get sinusTractPosition2Dropdown(): Locator {
    return this.page.locator("//select[contains(@id,'ddlSinusTractPosition2')]");
  }

  /**
   * Sinus Tract Max Distance 2 input
   */
  get sinusTractMaxDistance2Input(): Locator {
    return this.page.locator("//input[contains(@id,'txtSinusTractDistance2')]");
  }

  /**
   * Is Sinus Tract Performed reference value
   */
  get isSinusTractPerformedValue(): Locator {
    return this.page.locator("//span[contains(@id,'lblPrevSinusTract') and @class = 'p']");
  }

  // ============================================================================
  // Viewer Section Locators (Tunneling)
  // ============================================================================

  /**
   * Viewer Tunneling Position 1 value
   */
  get viewerTunnelingPosition1(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[1]");
  }

  /**
   * Viewer Tunneling Max Distance 1 value
   */
  get viewerTunnelingMaxDistance1(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[1]");
  }

  /**
   * Viewer Tunneling Position 2 value
   */
  get viewerTunnelingPosition2(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[2]");
  }

  /**
   * Viewer Tunneling Max Distance 2 value
   */
  get viewerTunnelingMaxDistance2(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[2]");
  }

  // ============================================================================
  // Viewer Section Locators (Undermining)
  // ============================================================================

  /**
   * Viewer Undermining Starting Position 1 value
   */
  get viewerUnderminingStartingPosition1(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[3]");
  }

  /**
   * Viewer Undermining Ending Position 1 value
   */
  get viewerUnderminingEndingPosition1(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[4]");
  }

  /**
   * Viewer Undermining Max Distance 1 value
   */
  get viewerUnderminingMaxDistance1(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[3]");
  }

  /**
   * Viewer Undermining Starting Position 2 value
   */
  get viewerUnderminingStartingPosition2(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[5]");
  }

  /**
   * Viewer Undermining Ending Position 2 value
   */
  get viewerUnderminingEndingPosition2(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[6]");
  }

  /**
   * Viewer Undermining Max Distance 2 value
   */
  get viewerUnderminingMaxDistance2(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[4]");
  }

  // ============================================================================
  // Viewer Section Locators (Sinus Tract)
  // ============================================================================

  /**
   * Viewer Sinus Tract Position 1 value
   */
  get viewerSinusTractPosition1(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[7]");
  }

  /**
   * Viewer Sinus Tract Max Distance 1 value
   */
  get viewerSinusTractMaxDistance1(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[5]");
  }

  /**
   * Viewer Sinus Tract Position 2 value
   */
  get viewerSinusTractPosition2(): Locator {
    return this.page.locator("(//td[contains(text(),'Position')]//following-sibling::td)[8]");
  }

  /**
   * Viewer Sinus Tract Max Distance 2 value
   */
  get viewerSinusTractMaxDistance2(): Locator {
    return this.page.locator("(//td[contains(text(),'Maximum')]//following-sibling::td)[6]");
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

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to wound measurement page
   */
  async navigateToWoundMeasurement(): Promise<void> {
    await this.goto(WoundMeasurementPage.PATH);
  }

  /**
   * Navigate to wound measurement via workflow
   * @param patientId - The patient ID
   * @param visitId - The visit ID
   */
  async navigateViaWorkflow(patientId: string, visitId: string): Promise<void> {
    await this.goto(`/patient/${patientId}/visit/${visitId}/workflow/wound-measurement`);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the wound measurement page is loaded
   * @returns True if the wound measurement page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const lengthVisible = await this.isVisible(this.lengthInput);
      const widthVisible = await this.isVisible(this.widthInput);
      const depthVisible = await this.isVisible(this.depthInput);
      return lengthVisible && widthVisible && depthVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for wound measurement page to fully load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.lengthInput);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Primary Measurement Methods
  // ============================================================================

  /**
   * Set the wound length
   * @param length - The length value in cm
   */
  async setLength(length: string): Promise<void> {
    await this.fillInput(this.lengthInput, length);
  }

  /**
   * Set the wound width
   * @param width - The width value in cm
   */
  async setWidth(width: string): Promise<void> {
    await this.fillInput(this.widthInput, width);
  }

  /**
   * Set the wound depth
   * @param depth - The depth value in cm
   */
  async setDepth(depth: string): Promise<void> {
    await this.fillInput(this.depthInput, depth);
  }

  /**
   * Set the wound area (manual override)
   * @param area - The area value in cm^2
   */
  async setArea(area: string): Promise<void> {
    await this.fillInput(this.areaInput, area);
  }

  /**
   * Set the wound volume (manual override)
   * @param volume - The volume value in cm^3
   */
  async setVolume(volume: string): Promise<void> {
    await this.fillInput(this.volumeInput, volume);
  }

  /**
   * Set all primary measurements at once
   * @param length - The length value
   * @param width - The width value
   * @param depth - The depth value
   */
  async setMeasurements(length: string, width: string, depth: string): Promise<void> {
    await this.setLength(length);
    await this.setWidth(width);
    await this.setDepth(depth);
  }

  /**
   * Get the current length value
   * @returns The length value
   */
  async getLength(): Promise<string> {
    return await this.lengthInput.inputValue();
  }

  /**
   * Get the current width value
   * @returns The width value
   */
  async getWidth(): Promise<string> {
    return await this.widthInput.inputValue();
  }

  /**
   * Get the current depth value
   * @returns The depth value
   */
  async getDepth(): Promise<string> {
    return await this.depthInput.inputValue();
  }

  /**
   * Get the calculated area value
   * @returns The area value
   */
  async getArea(): Promise<string> {
    return await this.areaInput.inputValue();
  }

  /**
   * Get the calculated volume value
   * @returns The volume value
   */
  async getVolume(): Promise<string> {
    return await this.volumeInput.inputValue();
  }

  /**
   * Enable "No Measurable Depth" option
   */
  async enableNoMeasurableDepth(): Promise<void> {
    await this.noMeasurableDepthCheckbox.check();
    await this.clickElement(this.noMeasurableDepthYesButton);
  }

  // ============================================================================
  // Previous Value Methods
  // ============================================================================

  /**
   * Get the previous length value
   * @returns The previous length value
   */
  async getPreviousLength(): Promise<string> {
    return await this.getTextContent(this.previousLengthValue);
  }

  /**
   * Get the previous width value
   * @returns The previous width value
   */
  async getPreviousWidth(): Promise<string> {
    return await this.getTextContent(this.previousWidthValue);
  }

  /**
   * Get the previous depth value
   * @returns The previous depth value
   */
  async getPreviousDepth(): Promise<string> {
    return await this.getTextContent(this.previousDepthValue);
  }

  /**
   * Get the previous area value
   * @returns The previous area value
   */
  async getPreviousArea(): Promise<string> {
    return await this.getTextContent(this.previousAreaValue);
  }

  /**
   * Get the previous volume value
   * @returns The previous volume value
   */
  async getPreviousVolume(): Promise<string> {
    return await this.getTextContent(this.previousVolumeValue);
  }

  // ============================================================================
  // Tunneling Methods
  // ============================================================================

  /**
   * Enable tunneling
   */
  async enableTunneling(): Promise<void> {
    await this.tunnelingDropdown.selectOption({ label: 'Yes' });
  }

  /**
   * Disable tunneling
   */
  async disableTunneling(): Promise<void> {
    await this.tunnelingDropdown.selectOption({ label: 'No' });
  }

  /**
   * Set tunneling location 1
   * @param position - Clock position (e.g., "12 o'clock")
   * @param distance - Max distance in cm
   */
  async setTunnelingLocation1(position: string, distance: string): Promise<void> {
    await this.tunnelingPosition1Dropdown.selectOption({ label: position });
    await this.fillInput(this.tunnelingMaxDistance1Input, distance);
  }

  /**
   * Add and set tunneling location 2
   * @param position - Clock position (e.g., "6 o'clock")
   * @param distance - Max distance in cm
   */
  async addTunnelingLocation2(position: string, distance: string): Promise<void> {
    await this.clickElement(this.addTunnelingLocationLink);
    await this.tunnelingPosition2Dropdown.selectOption({ label: position });
    await this.fillInput(this.tunnelingMaxDistance2Input, distance);
  }

  // ============================================================================
  // Undermining Methods
  // ============================================================================

  /**
   * Enable undermining
   */
  async enableUndermining(): Promise<void> {
    await this.underminingDropdown.selectOption({ label: 'Yes' });
  }

  /**
   * Disable undermining
   */
  async disableUndermining(): Promise<void> {
    await this.underminingDropdown.selectOption({ label: 'No' });
  }

  /**
   * Set undermining location 1
   * @param startPosition - Starting clock position
   * @param endPosition - Ending clock position
   * @param distance - Max distance in cm
   */
  async setUnderminingLocation1(startPosition: string, endPosition: string, distance: string): Promise<void> {
    await this.underminingStartingPosition1Dropdown.selectOption({ label: startPosition });
    await this.underminingEndingPosition1Dropdown.selectOption({ label: endPosition });
    await this.fillInput(this.underminingMaxDistance1Input, distance);
  }

  /**
   * Add and set undermining location 2
   * @param startPosition - Starting clock position
   * @param endPosition - Ending clock position
   * @param distance - Max distance in cm
   */
  async addUnderminingLocation2(startPosition: string, endPosition: string, distance: string): Promise<void> {
    await this.clickElement(this.addUnderminingLocationLink);
    await this.underminingStartingPosition2Dropdown.selectOption({ label: startPosition });
    await this.underminingEndingPosition2Dropdown.selectOption({ label: endPosition });
    await this.fillInput(this.underminingMaxDistance2Input, distance);
  }

  // ============================================================================
  // Sinus Tract Methods
  // ============================================================================

  /**
   * Enable sinus tract
   */
  async enableSinusTract(): Promise<void> {
    await this.sinusTractDropdown.selectOption({ label: 'Yes' });
  }

  /**
   * Disable sinus tract
   */
  async disableSinusTract(): Promise<void> {
    await this.sinusTractDropdown.selectOption({ label: 'No' });
  }

  /**
   * Set sinus tract location 1
   * @param position - Clock position
   * @param distance - Max distance in cm
   */
  async setSinusTractLocation1(position: string, distance: string): Promise<void> {
    await this.sinusTractPosition1Dropdown.selectOption({ label: position });
    await this.fillInput(this.sinusTractMaxDistance1Input, distance);
  }

  /**
   * Add and set sinus tract location 2
   * @param position - Clock position
   * @param distance - Max distance in cm
   */
  async addSinusTractLocation2(position: string, distance: string): Promise<void> {
    await this.clickElement(this.addSinusTractLocationLink);
    await this.sinusTractPosition2Dropdown.selectOption({ label: position });
    await this.fillInput(this.sinusTractMaxDistance2Input, distance);
  }

  // ============================================================================
  // Comprehensive Entry Methods
  // ============================================================================

  /**
   * Perform comprehensive tunneling, undermining, and sinus tract entry
   * @param data - Object containing all measurement data
   */
  async setTunnelingUnderminingSinusTract(data: {
    tunnelingPos1: string;
    tunnelingDist1: string;
    tunnelingPos2?: string;
    tunnelingDist2?: string;
    underminingStartPos1: string;
    underminingEndPos1: string;
    underminingDist1: string;
    underminingStartPos2?: string;
    underminingEndPos2?: string;
    underminingDist2?: string;
    sinusTractPos1: string;
    sinusTractDist1: string;
    sinusTractPos2?: string;
    sinusTractDist2?: string;
  }): Promise<void> {
    // Set tunneling
    await this.enableTunneling();
    await this.setTunnelingLocation1(data.tunnelingPos1, data.tunnelingDist1);
    if (data.tunnelingPos2 && data.tunnelingDist2) {
      await this.addTunnelingLocation2(data.tunnelingPos2, data.tunnelingDist2);
    }

    // Set undermining
    await this.enableUndermining();
    await this.setUnderminingLocation1(data.underminingStartPos1, data.underminingEndPos1, data.underminingDist1);
    if (data.underminingStartPos2 && data.underminingEndPos2 && data.underminingDist2) {
      await this.addUnderminingLocation2(data.underminingStartPos2, data.underminingEndPos2, data.underminingDist2);
    }

    // Set sinus tract
    await this.enableSinusTract();
    await this.setSinusTractLocation1(data.sinusTractPos1, data.sinusTractDist1);
    if (data.sinusTractPos2 && data.sinusTractDist2) {
      await this.addSinusTractLocation2(data.sinusTractPos2, data.sinusTractDist2);
    }
  }

  // ============================================================================
  // Verification Methods
  // ============================================================================

  /**
   * Check if tunneling is enabled
   * @returns True if tunneling is set to Yes
   */
  async isTunnelingEnabled(): Promise<boolean> {
    const value = await this.getTextContent(this.isTunnelingPerformedValue);
    return value === 'Yes';
  }

  /**
   * Check if undermining is enabled
   * @returns True if undermining is set to Yes
   */
  async isUnderminingEnabled(): Promise<boolean> {
    const value = await this.getTextContent(this.isUnderminingPerformedValue);
    return value === 'Yes';
  }

  /**
   * Check if sinus tract is enabled
   * @returns True if sinus tract is set to Yes
   */
  async isSinusTractEnabled(): Promise<boolean> {
    const value = await this.getTextContent(this.isSinusTractPerformedValue);
    return value === 'Yes';
  }

  // ============================================================================
  // Save/Submit Methods
  // ============================================================================

  /**
   * Save the wound measurements
   */
  async save(): Promise<void> {
    await this.clickElement(this.saveButton);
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
   * Cancel changes
   */
  async cancel(): Promise<void> {
    await this.clickElement(this.cancelButton);
  }
}
