import { Page, Locator } from '@playwright/test';
import { BasePage } from '../../base.page';

/**
 * Treatment Plan Page Object
 *
 * Represents the treatment planning section in the WoundExpert clinical workflow.
 * This page handles treatment activities, exercises, modalities, education,
 * functional training, and planned interventions for wound care.
 *
 * @remarks
 * Source References:
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\TreatmentPageObjects.cs
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\PlanPageObjects.cs
 * - c:\git\xfit\NetHealth.EHR.Web\App\Components\Editors\ (treatment components)
 *
 * @extends BasePage
 */
export class TreatmentPlanPage extends BasePage {
  /** URL pattern for treatment plan page */
  public static readonly URL_PATTERN = '**/treatment-plan**';

  /** Partial URL path for navigation */
  public static readonly PATH = '/workflow/treatment-plan';

  constructor(page: Page) {
    super(page);
  }

  /**
   * URL pattern that identifies this page
   */
  get urlPattern(): RegExp {
    return /\/treatment-plan|\/workflow\/treatment-plan/;
  }

  // ============================================================================
  // Page Header and Navigation Locators
  // ============================================================================

  /**
   * Plan document heading
   */
  get planDocumentHeading(): Locator {
    return this.page.locator("//h3[contains(text(),'Plan')]");
  }

  /**
   * Treatment Plan section header
   */
  get treatmentPlanHeader(): Locator {
    return this.page.locator("//span[contains(text(),'Treatment plan was reviewed with:')]/../..");
  }

  /**
   * Visit heading showing current visit info
   */
  get visitHeading(): Locator {
    return this.page.locator("//span[contains(text(),'Visit:')]");
  }

  // ============================================================================
  // Treatment Activities Section Locators (SLP)
  // ============================================================================

  /**
   * Treatment Activities section heading
   */
  get treatmentActivitiesHeading(): Locator {
    return this.page.locator('#Treatment-TreatmentActivities-heading');
  }

  /**
   * Treatment Activities section container
   */
  get treatmentActivitiesSection(): Locator {
    return this.page.locator('#Treatment-TreatmentActivities');
  }

  /**
   * Previous Treatment Activities Document Dates dropdown
   */
  get previousTreatmentActivitiesDropdown(): Locator {
    return this.page.locator('#ddlPreviousTreatmentActivitiesDocumentDates');
  }

  /**
   * Treatment Activities Add link
   */
  get treatmentActivitiesAddLink(): Locator {
    return this.page.locator('#treatmentActivitiesLink');
  }

  /**
   * Treatment Activities Add Custom link
   */
  get treatmentActivitiesAddCustomLink(): Locator {
    return this.page.locator("//div[@id='Treatment-TreatmentActivities']//a[text()='+ Add Custom']");
  }

  /**
   * Target Skill Add link
   */
  get targetSkillAddLink(): Locator {
    return this.page.locator('#targetSkill_0Link');
  }

  /**
   * Treatment Task textbox
   */
  get treatmentTaskTextbox(): Locator {
    return this.page.locator('#treatmentTask_0');
  }

  /**
   * Complexity Add link
   */
  get complexityAddLink(): Locator {
    return this.page.locator('#complexity_0Link');
  }

  /**
   * Cueing Add link
   */
  get cueingAddLink(): Locator {
    return this.page.locator('#cueing_0Link');
  }

  /**
   * Attempted textbox (performance)
   */
  get attemptedTextbox(): Locator {
    return this.page.locator('#performanceAttempted_0');
  }

  /**
   * Successful textbox (performance)
   */
  get successfulTextbox(): Locator {
    return this.page.locator('#performanceSuccessful_0');
  }

  /**
   * Success Rate textbox
   */
  get successRateTextbox(): Locator {
    return this.page.locator('#performanceSuccessRate_0');
  }

  /**
   * Performance Comment textbox
   */
  get performanceCommentTextbox(): Locator {
    return this.page.locator('#performanceComment_0');
  }

  /**
   * Plan For Next Session Add link
   */
  get planForNextSessionAddLink(): Locator {
    return this.page.locator('#planForNextSession_0Link');
  }

  // ============================================================================
  // Treatment Activities Modal Locators
  // ============================================================================

  /**
   * Treatment Activities modal
   */
  get treatmentActivitiesModal(): Locator {
    return this.page.locator('#treatmentActivitiesModal');
  }

  /**
   * Treatment Activities modal list
   */
  get treatmentActivitiesModalList(): Locator {
    return this.page.locator('#ms-treatmentActivities');
  }

  /**
   * Treatment Activities modal Save button
   */
  get treatmentActivitiesModalSaveButton(): Locator {
    return this.page.locator("//div[@id='treatmentActivitiesModal']//button[text()='Save']");
  }

  /**
   * Treatment Activities modal Cancel button
   */
  get treatmentActivitiesModalCancelButton(): Locator {
    return this.page.locator("//div[@id='treatmentActivitiesModal']//button[text()='Cancel']");
  }

  // ============================================================================
  // Planned Interventions Section Locators
  // ============================================================================

  /**
   * Planned Interventions section header
   */
  get plannedInterventionsSection(): Locator {
    return this.page.locator('#accordion-header-planned-intervention');
  }

  /**
   * Planned Interventions content
   */
  get plannedInterventionsContent(): Locator {
    return this.page.locator('#accordion-content-planned-intervention');
  }

  /**
   * Planned Interventions Add link
   */
  get plannedInterventionsAddLink(): Locator {
    return this.page.locator('#interventionsLink');
  }

  /**
   * Intervention list container
   */
  get interventionList(): Locator {
    return this.page.locator("//div[@class='plan-intervention-desc']");
  }

  /**
   * Remove intervention links
   */
  get removeInterventionLinks(): Locator {
    return this.page.locator("//div[@id='accordion-content-planned-intervention']//a[i[normalize-space(text()='Remove')]]");
  }

  // ============================================================================
  // Treatment Frequency and Duration Section Locators
  // ============================================================================

  /**
   * Treatment section header
   */
  get treatmentSection(): Locator {
    return this.page.locator('#accordion-header-treatment');
  }

  /**
   * Treatment content section
   */
  get treatmentContent(): Locator {
    return this.page.locator('#accordion-content-treatment');
  }

  /**
   * Number of Visits textbox
   */
  get numberOfVisitsTextbox(): Locator {
    return this.page.locator('#numberOfVisits');
  }

  /**
   * Frequency Count textbox
   */
  get frequencyCountTextbox(): Locator {
    return this.page.locator('#plan-frequencyCount');
  }

  /**
   * Frequency Unit dropdown container
   */
  get frequencyUnitDropdown(): Locator {
    return this.page.locator("//input[@id='plan-frequencyUnit']/parent::div");
  }

  /**
   * Frequency Unit - Times per day option
   */
  get frequencyUnitTimesPerDay(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')][contains(text(),'time(s) per day')]");
  }

  /**
   * Frequency Unit - Times per week option
   */
  get frequencyUnitTimesPerWeek(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')]//div[contains(text(),'time(s) per week')]");
  }

  /**
   * Frequency Unit - Times per month option
   */
  get frequencyUnitTimesPerMonth(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')][contains(text(),'time(s) per month')]");
  }

  /**
   * Duration textbox
   */
  get durationTextbox(): Locator {
    return this.page.locator('#txtDuration');
  }

  /**
   * Duration Unit dropdown container
   */
  get durationUnitDropdown(): Locator {
    return this.page.locator("//input[@id='ddlDurationUnit']/parent::div");
  }

  /**
   * Duration Unit - Days option
   */
  get durationUnitDays(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')][contains(text(),'Day(s)')]");
  }

  /**
   * Duration Unit - Weeks option
   */
  get durationUnitWeeks(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')]//div[contains(text(),'Week(s)')]");
  }

  /**
   * Duration Unit - Months option
   */
  get durationUnitMonths(): Locator {
    return this.page.locator("//div[contains(@id,'list-item-')][contains(text(),'Month(s)')]");
  }

  /**
   * Frequency Notes textarea
   */
  get frequencyNotesTextarea(): Locator {
    return this.page.locator('#frequencyNotes');
  }

  // ============================================================================
  // Exercise Section Locators
  // ============================================================================

  /**
   * Exercise section heading
   */
  get exerciseHeading(): Locator {
    return this.page.locator('#Treatment-Exercise-heading');
  }

  /**
   * Exercise section container
   */
  get exerciseSection(): Locator {
    return this.page.locator('#Treatment-Exercise');
  }

  /**
   * Previous Exercise Document Dates dropdown
   */
  get previousExerciseDropdown(): Locator {
    return this.page.locator('#ddlPreviousExerciseDocumentDates');
  }

  /**
   * Exercises Add link
   */
  get exercisesAddLink(): Locator {
    return this.page.locator('#exercisesLink');
  }

  /**
   * Exercises Add Custom link
   */
  get exercisesAddCustomLink(): Locator {
    return this.page.locator("//div[@id='Treatment-Exercise']//a[text()='+ Add Custom']");
  }

  /**
   * Exercises Protocol Add link
   */
  get exercisesProtocolAddLink(): Locator {
    return this.page.locator("//div[@id='Treatment-Exercise']//a[text()='+ Add Protocol']");
  }

  /**
   * Exercises modal
   */
  get exercisesModal(): Locator {
    return this.page.locator('#exercisesModal');
  }

  /**
   * Exercise Protocols modal
   */
  get exerciseProtocolsModal(): Locator {
    return this.page.locator('#exerciseProtocolsModal');
  }

  /**
   * Exercises modal list
   */
  get exercisesModalList(): Locator {
    return this.page.locator('#ms-exercises');
  }

  /**
   * Exercises modal Save button
   */
  get exercisesModalSaveButton(): Locator {
    return this.page.locator("//div[@id='exercisesModal']//button[text()='Save']");
  }

  /**
   * Exercise item textbox
   */
  get exerciseItemTextbox(): Locator {
    return this.page.locator('#exerciseText_');
  }

  /**
   * Parameter item textbox
   */
  get parameterItemTextbox(): Locator {
    return this.page.locator('#parameters_');
  }

  /**
   * Exercise Comments textbox
   */
  get exerciseCommentsTextbox(): Locator {
    return this.page.locator('#exerciseComments');
  }

  // ============================================================================
  // Functional Training Section Locators
  // ============================================================================

  /**
   * Functional Training section heading
   */
  get functionalTrainingHeading(): Locator {
    return this.page.locator('#Treatment-FunctionalTraining-heading');
  }

  /**
   * Previous Functional Training Document Dates dropdown
   */
  get previousFunctionalTrainingDropdown(): Locator {
    return this.page.locator('#ddlPreviousFunctionalTrainingDocumentDates');
  }

  /**
   * Activities of Daily Living checkbox
   */
  get activitiesOfDailyLivingCheckbox(): Locator {
    return this.page.locator('#activitiesOfDailyLiving');
  }

  /**
   * Activities of Daily Living textbox
   */
  get activitiesOfDailyLivingTextbox(): Locator {
    return this.page.locator('#activitiesOfDailyLivingText');
  }

  /**
   * Balance checkbox
   */
  get balanceCheckbox(): Locator {
    return this.page.locator('#balance');
  }

  /**
   * Balance textbox
   */
  get balanceTextbox(): Locator {
    return this.page.locator('#balanceText');
  }

  /**
   * Bed Mobility checkbox
   */
  get bedMobilityCheckbox(): Locator {
    return this.page.locator('#bedMobility');
  }

  /**
   * Bed Mobility textbox
   */
  get bedMobilityTextbox(): Locator {
    return this.page.locator('#bedMobilityText');
  }

  /**
   * Gait/Ambulation checkbox
   */
  get gaitAmbulationCheckbox(): Locator {
    return this.page.locator('#gaitAmbulation');
  }

  /**
   * Gait/Ambulation textbox
   */
  get gaitAmbulationTextbox(): Locator {
    return this.page.locator('#gaitAmbulationText');
  }

  /**
   * Transfers checkbox
   */
  get transfersCheckbox(): Locator {
    return this.page.locator('#transfers');
  }

  /**
   * Transfers textbox
   */
  get transfersTextbox(): Locator {
    return this.page.locator('#transfersText');
  }

  /**
   * Functional Training Comments textbox
   */
  get functionalTrainingCommentsTextbox(): Locator {
    return this.page.locator('#functionalTrainingComments');
  }

  // ============================================================================
  // Manual Therapy Section Locators
  // ============================================================================

  /**
   * Manual Therapy section heading
   */
  get manualTherapyHeading(): Locator {
    return this.page.locator('#Treatment-ManualTherapy-heading');
  }

  /**
   * Previous Manual Therapy Document Dates dropdown
   */
  get previousManualTherapyDropdown(): Locator {
    return this.page.locator('#ddlPreviousManualTherapyDocumentDates');
  }

  /**
   * Soft Tissue/Deep Tissue Mobilization textbox
   */
  get softTissueMobilizationTextbox(): Locator {
    return this.page.locator('#softTissueDeepTissueMobilization');
  }

  /**
   * Myofascial Release textbox
   */
  get myofascialReleaseTextbox(): Locator {
    return this.page.locator('#myofascialRelease');
  }

  /**
   * Joint Mobilization textbox
   */
  get jointMobilizationTextbox(): Locator {
    return this.page.locator('#jointMobilization');
  }

  // ============================================================================
  // Modalities Section Locators
  // ============================================================================

  /**
   * Modalities section heading
   */
  get modalitiesHeading(): Locator {
    return this.page.locator('#Treatment-Modalities-heading');
  }

  /**
   * Modalities section container
   */
  get modalitiesSection(): Locator {
    return this.page.locator('#Treatment-Modalities');
  }

  /**
   * Previous Modality Document Dates dropdown
   */
  get previousModalityDropdown(): Locator {
    return this.page.locator('#ddlPreviousModalityDocumentDates');
  }

  /**
   * Modalities Add link
   */
  get modalitiesAddLink(): Locator {
    return this.page.locator('#modalitiesLink');
  }

  /**
   * Modalities Add Custom link
   */
  get modalitiesAddCustomLink(): Locator {
    return this.page.locator("//div[@id='Treatment-Modalities']//a[text()='+ Add Custom']");
  }

  /**
   * Modalities modal
   */
  get modalitiesModal(): Locator {
    return this.page.locator('#modalitiesModal');
  }

  /**
   * Modalities modal list
   */
  get modalitiesModalList(): Locator {
    return this.page.locator('#ms-modalities');
  }

  /**
   * Modalities modal Save button
   */
  get modalitiesModalSaveButton(): Locator {
    return this.page.locator("//div[@id='modalitiesModal']//button[text()='Save']");
  }

  /**
   * Modality Comments textbox
   */
  get modalityCommentsTextbox(): Locator {
    return this.page.locator('#modalityComments');
  }

  // ============================================================================
  // Education Section Locators
  // ============================================================================

  /**
   * Education section heading
   */
  get educationHeading(): Locator {
    return this.page.locator('#Treatment-Education-heading');
  }

  /**
   * Education section container
   */
  get educationSection(): Locator {
    return this.page.locator('#Treatment-Education');
  }

  /**
   * Education Add link
   */
  get educationAddLink(): Locator {
    return this.page.locator('#ptOtEducationLink');
  }

  /**
   * Education modal list
   */
  get educationModalList(): Locator {
    return this.page.locator('#ms-ptOtEducation');
  }

  /**
   * Education modal Save button
   */
  get educationModalSaveButton(): Locator {
    return this.page.locator("//div[@id='ptOtEducationModal']//button[text()='Save']");
  }

  /**
   * Home Exercise Program - Patient checkbox
   */
  get homeExerciseProgramPatientCheckbox(): Locator {
    return this.page.locator('#homeExerciseProgramPatient');
  }

  /**
   * Home Exercise Program - Family checkbox
   */
  get homeExerciseProgramFamilyCheckbox(): Locator {
    return this.page.locator('#homeExerciseProgramFamily');
  }

  /**
   * Pain Management Techniques - Patient checkbox
   */
  get painManagementTechniquesPatientCheckbox(): Locator {
    return this.page.locator('#painManagementTechniquesPatient');
  }

  /**
   * Safety Measures - Patient checkbox
   */
  get safetyMeasuresPatientCheckbox(): Locator {
    return this.page.locator('#safetyMeasuresPatient');
  }

  /**
   * Education Detail Comments textbox
   */
  get educationDetailCommentsTextbox(): Locator {
    return this.page.locator('#educationDetailComments');
  }

  // ============================================================================
  // Treatment Plan Reviewed With Section Locators
  // ============================================================================

  /**
   * Treatment Plan Reviewed With Add link
   */
  get treatmentPlanReviewedWithAddLink(): Locator {
    return this.page.locator('#treatmentPlanReviewedWithLink');
  }

  /**
   * Treatment Plan Reviewed With modal list
   */
  get treatmentPlanReviewedWithModalList(): Locator {
    return this.page.locator('#ms-treatmentPlanReviewedWith');
  }

  /**
   * Treatment Plan Reviewed With modal Save button
   */
  get treatmentPlanReviewedWithModalSaveButton(): Locator {
    return this.page.locator("//div[@id='treatmentPlanReviewedWithModal']//button[text()='Save']");
  }

  /**
   * Treatment Plan and Goal Agreement Comments textbox
   */
  get treatmentPlanGoalCommentsTextbox(): Locator {
    return this.page.locator('#goalAgreementComments');
  }

  // ============================================================================
  // Certification Section Locators
  // ============================================================================

  /**
   * Certification section header
   */
  get certificationSection(): Locator {
    return this.page.locator('#accordion-header-certification');
  }

  /**
   * Certification content section
   */
  get certificationContent(): Locator {
    return this.page.locator('#accordion-content-certification');
  }

  /**
   * Certification From date textbox
   */
  get certificationFromTextbox(): Locator {
    return this.page.locator('#dcCertificationFrom');
  }

  /**
   * Certification To date textbox
   */
  get certificationToTextbox(): Locator {
    return this.page.locator('#dcCertificationTo');
  }

  // ============================================================================
  // Equipment Needs Section Locators
  // ============================================================================

  /**
   * Equipment Needs section header
   */
  get equipmentNeedsSection(): Locator {
    return this.page.locator('#accordion-header-equipment-needs');
  }

  /**
   * Equipment Needs content section
   */
  get equipmentNeedsContent(): Locator {
    return this.page.locator('#accordion-content-equipment-needs');
  }

  /**
   * Equipment field
   */
  get equipmentField(): Locator {
    return this.page.locator('#equipment');
  }

  // ============================================================================
  // Referral Section Locators
  // ============================================================================

  /**
   * Referral section header
   */
  get referralSection(): Locator {
    return this.page.locator('#accordion-header-referral');
  }

  /**
   * Referral content section
   */
  get referralContent(): Locator {
    return this.page.locator('#accordion-content-referral');
  }

  /**
   * Referral Comments textbox
   */
  get referralCommentsTextbox(): Locator {
    return this.page.locator('#referralComments');
  }

  /**
   * Referred To field
   */
  get referredToField(): Locator {
    return this.page.locator('#referredTo');
  }

  // ============================================================================
  // Discharge Planning Section Locators
  // ============================================================================

  /**
   * Discharge Planning section header (same as Recommendations)
   */
  get dischargePlanningSection(): Locator {
    return this.page.locator('#accordion-header-recommendations');
  }

  /**
   * Plan for Next Visit textbox
   */
  get planForNextVisitTextbox(): Locator {
    return this.page.locator('#planForNextVisit');
  }

  /**
   * Discharge Plans field
   */
  get dischargePlansField(): Locator {
    return this.page.locator('#dischargePlans');
  }

  /**
   * Discharge Plan Comments textbox
   */
  get dischargePlanCommentsTextbox(): Locator {
    return this.page.locator('#dischargePlanComments');
  }

  // ============================================================================
  // Notes Section Locators
  // ============================================================================

  /**
   * Treatment Notes textbox
   */
  get treatmentNotesTextbox(): Locator {
    return this.page.locator('#txtNotes');
  }

  // ============================================================================
  // Action Button Locators
  // ============================================================================

  /**
   * Save button
   */
  get saveButton(): Locator {
    return this.page.locator('#btnWorkflowSave');
  }

  /**
   * Discard button
   */
  get discardButton(): Locator {
    return this.page.locator('#btnWorkflowCancel');
  }

  /**
   * Recommendations modal Okay button
   */
  get recommendationsOkayButton(): Locator {
    return this.page.locator("//div[@id='PayerRuleCptSelectable-modal']//input[@value='Okay']");
  }

  /**
   * Recommendations modal Cancel button
   */
  get recommendationsCancelButton(): Locator {
    return this.page.locator("//div[@id='PayerRuleCptSelectable-modal']//input[@value='Cancel']");
  }

  // ============================================================================
  // Navigation Methods
  // ============================================================================

  /**
   * Navigate to treatment plan page
   */
  async navigateToTreatmentPlan(): Promise<void> {
    await this.goto(TreatmentPlanPage.PATH);
  }

  /**
   * Navigate to treatment plan via workflow
   * @param patientId - The patient ID
   * @param visitId - The visit ID
   */
  async navigateViaWorkflow(patientId: string, visitId: string): Promise<void> {
    await this.goto(`/patient/${patientId}/visit/${visitId}/workflow/treatment-plan`);
  }

  // ============================================================================
  // Page State Methods
  // ============================================================================

  /**
   * Check if the treatment plan page is loaded
   * @returns True if the treatment plan page is loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      const headingVisible = await this.isVisible(this.planDocumentHeading);
      const interventionsVisible = await this.isVisible(this.plannedInterventionsSection);
      const treatmentVisible = await this.isVisible(this.treatmentSection);
      return headingVisible && interventionsVisible && treatmentVisible;
    } catch {
      return false;
    }
  }

  /**
   * Wait for treatment plan page to fully load
   */
  async waitForPageLoad(): Promise<void> {
    await this.waitForElement(this.planDocumentHeading);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Planned Interventions Methods
  // ============================================================================

  /**
   * Open planned interventions section
   */
  async openPlannedInterventionsSection(): Promise<void> {
    await this.clickElement(this.plannedInterventionsSection);
  }

  /**
   * Add planned intervention via link
   */
  async addPlannedIntervention(): Promise<void> {
    await this.clickElement(this.plannedInterventionsAddLink);
    await this.waitForNetworkIdle();
  }

  // ============================================================================
  // Treatment Frequency Methods
  // ============================================================================

  /**
   * Set number of visits
   * @param visits - Number of visits
   */
  async setNumberOfVisits(visits: string): Promise<void> {
    await this.fillInput(this.numberOfVisitsTextbox, visits);
  }

  /**
   * Set treatment frequency
   * @param count - Frequency count
   */
  async setFrequencyCount(count: string): Promise<void> {
    await this.fillInput(this.frequencyCountTextbox, count);
  }

  /**
   * Select frequency unit - times per week
   */
  async selectFrequencyTimesPerWeek(): Promise<void> {
    await this.clickElement(this.frequencyUnitDropdown);
    await this.clickElement(this.frequencyUnitTimesPerWeek);
  }

  /**
   * Select frequency unit - times per month
   */
  async selectFrequencyTimesPerMonth(): Promise<void> {
    await this.clickElement(this.frequencyUnitDropdown);
    await this.clickElement(this.frequencyUnitTimesPerMonth);
  }

  /**
   * Set treatment duration
   * @param duration - Duration value
   */
  async setDuration(duration: string): Promise<void> {
    await this.fillInput(this.durationTextbox, duration);
  }

  /**
   * Select duration unit - weeks
   */
  async selectDurationWeeks(): Promise<void> {
    await this.clickElement(this.durationUnitDropdown);
    await this.clickElement(this.durationUnitWeeks);
  }

  /**
   * Select duration unit - months
   */
  async selectDurationMonths(): Promise<void> {
    await this.clickElement(this.durationUnitDropdown);
    await this.clickElement(this.durationUnitMonths);
  }

  /**
   * Set frequency notes
   * @param notes - Notes text
   */
  async setFrequencyNotes(notes: string): Promise<void> {
    await this.fillInput(this.frequencyNotesTextarea, notes);
  }

  // ============================================================================
  // Exercises Methods
  // ============================================================================

  /**
   * Add exercise via link
   */
  async addExercise(): Promise<void> {
    await this.clickElement(this.exercisesAddLink);
    await this.waitForElement(this.exercisesModal);
  }

  /**
   * Save exercises from modal
   */
  async saveExercisesModal(): Promise<void> {
    await this.clickElement(this.exercisesModalSaveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set exercise comments
   * @param comments - Comments text
   */
  async setExerciseComments(comments: string): Promise<void> {
    await this.fillInput(this.exerciseCommentsTextbox, comments);
  }

  // ============================================================================
  // Functional Training Methods
  // ============================================================================

  /**
   * Enable Activities of Daily Living
   * @param details - Optional details text
   */
  async enableActivitiesOfDailyLiving(details?: string): Promise<void> {
    await this.activitiesOfDailyLivingCheckbox.check();
    if (details) {
      await this.fillInput(this.activitiesOfDailyLivingTextbox, details);
    }
  }

  /**
   * Enable Balance training
   * @param details - Optional details text
   */
  async enableBalance(details?: string): Promise<void> {
    await this.balanceCheckbox.check();
    if (details) {
      await this.fillInput(this.balanceTextbox, details);
    }
  }

  /**
   * Enable Gait/Ambulation training
   * @param details - Optional details text
   */
  async enableGaitAmbulation(details?: string): Promise<void> {
    await this.gaitAmbulationCheckbox.check();
    if (details) {
      await this.fillInput(this.gaitAmbulationTextbox, details);
    }
  }

  /**
   * Enable Transfers training
   * @param details - Optional details text
   */
  async enableTransfers(details?: string): Promise<void> {
    await this.transfersCheckbox.check();
    if (details) {
      await this.fillInput(this.transfersTextbox, details);
    }
  }

  /**
   * Set functional training comments
   * @param comments - Comments text
   */
  async setFunctionalTrainingComments(comments: string): Promise<void> {
    await this.fillInput(this.functionalTrainingCommentsTextbox, comments);
  }

  // ============================================================================
  // Modalities Methods
  // ============================================================================

  /**
   * Add modality via link
   */
  async addModality(): Promise<void> {
    await this.clickElement(this.modalitiesAddLink);
    await this.waitForElement(this.modalitiesModal);
  }

  /**
   * Save modalities from modal
   */
  async saveModalitiesModal(): Promise<void> {
    await this.clickElement(this.modalitiesModalSaveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Set modality comments
   * @param comments - Comments text
   */
  async setModalityComments(comments: string): Promise<void> {
    await this.fillInput(this.modalityCommentsTextbox, comments);
  }

  // ============================================================================
  // Education Methods
  // ============================================================================

  /**
   * Add education via link
   */
  async addEducation(): Promise<void> {
    await this.clickElement(this.educationAddLink);
    await this.waitForNetworkIdle();
  }

  /**
   * Enable home exercise program education for patient
   */
  async enableHomeExerciseProgramPatient(): Promise<void> {
    await this.homeExerciseProgramPatientCheckbox.check();
  }

  /**
   * Enable pain management techniques education for patient
   */
  async enablePainManagementTechniquesPatient(): Promise<void> {
    await this.painManagementTechniquesPatientCheckbox.check();
  }

  /**
   * Enable safety measures education for patient
   */
  async enableSafetyMeasuresPatient(): Promise<void> {
    await this.safetyMeasuresPatientCheckbox.check();
  }

  /**
   * Set education detail comments
   * @param comments - Comments text
   */
  async setEducationDetailComments(comments: string): Promise<void> {
    await this.fillInput(this.educationDetailCommentsTextbox, comments);
  }

  // ============================================================================
  // Certification Methods
  // ============================================================================

  /**
   * Set certification date range
   * @param fromDate - Start date (MM/DD/YYYY)
   * @param toDate - End date (MM/DD/YYYY)
   */
  async setCertificationDateRange(fromDate: string, toDate: string): Promise<void> {
    await this.enterDateField(this.certificationFromTextbox, fromDate);
    await this.enterDateField(this.certificationToTextbox, toDate);
  }

  // ============================================================================
  // Discharge Planning Methods
  // ============================================================================

  /**
   * Set plan for next visit
   * @param plan - Plan text
   */
  async setPlanForNextVisit(plan: string): Promise<void> {
    await this.fillInput(this.planForNextVisitTextbox, plan);
  }

  /**
   * Set discharge plan comments
   * @param comments - Comments text
   */
  async setDischargePlanComments(comments: string): Promise<void> {
    await this.fillInput(this.dischargePlanCommentsTextbox, comments);
  }

  // ============================================================================
  // Notes Methods
  // ============================================================================

  /**
   * Set treatment notes
   * @param notes - Notes text
   */
  async setTreatmentNotes(notes: string): Promise<void> {
    await this.fillInput(this.treatmentNotesTextbox, notes);
  }

  // ============================================================================
  // Save/Submit Methods
  // ============================================================================

  /**
   * Save the treatment plan
   */
  async save(): Promise<void> {
    await this.clickElement(this.saveButton);
    await this.waitForNetworkIdle();
  }

  /**
   * Discard changes
   */
  async discard(): Promise<void> {
    await this.clickElement(this.discardButton);
  }
}
