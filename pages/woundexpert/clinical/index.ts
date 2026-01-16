/**
 * Clinical Assessment Pages Module
 *
 * This barrel export provides access to all clinical assessment page objects
 * for the WoundExpert application, including wound assessment, measurement,
 * treatment planning, and clinical notes documentation.
 *
 * @module woundexpert/clinical
 *
 * @example
 * ```typescript
 * import {
 *   WoundAssessmentPage,
 *   WoundMeasurementPage,
 *   TreatmentPlanPage,
 *   ClinicalNotesPage
 * } from '../pages/woundexpert/clinical';
 *
 * // Usage in test
 * const woundAssessment = new WoundAssessmentPage(page);
 * await woundAssessment.navigateToWoundAssessment();
 * ```
 *
 * @remarks
 * Source References:
 * - c:\git\xfit\NetHealth.EHR.Web\App\Pages\Reports\Wounds\ (Vue components)
 * - c:\git\Test.Automation\Test.Automation\Test.Automation.Core\PageObjects\Documents\ (Selenium POs)
 * - c:\git\xfit\NetHealth.WoundExpert.Controls\ (WoundExpert controls)
 */

// Wound Assessment - Wound status, characteristics, and clinical assessment
export { WoundAssessmentPage } from './wound-assessment.page';

// Wound Measurement - Dimensions, tunneling, undermining, sinus tract
export { WoundMeasurementPage } from './wound-measurement.page';

// Treatment Plan - Treatment activities, exercises, modalities, education
export { TreatmentPlanPage } from './treatment-plan.page';

// Clinical Notes - Progress notes, treatment notes, documentation
export { ClinicalNotesPage } from './clinical-notes.page';
