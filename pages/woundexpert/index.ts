/**
 * @file index.ts
 * @description Barrel export for WoundExpert module Page Objects
 * Provides centralized exports for all WoundExpert-related page objects.
 *
 * @module pages/woundexpert
 *
 * @example
 * ```typescript
 * // Import all WoundExpert pages
 * import {
 *   DashboardPage,
 *   PatientDemographicsPage,
 *   PatientProfilePage,
 *   PatientEncountersPage,
 *   PatientDocumentsPage
 * } from './pages/woundexpert';
 *
 * // Use in tests
 * const dashboardPage = new DashboardPage(page);
 * const demographicsPage = new PatientDemographicsPage(page);
 * ```
 */

// Dashboard Page
export { DashboardPage } from './dashboard.page';

// Patient Module Pages
export {
  PatientDemographicsPage,
  PatientProfilePage,
  PatientEncountersPage,
  PatientDocumentsPage
} from './patient';

// Re-export patient interfaces for convenience
export type {
  PatientDemographicData
} from './patient/patient-demographics.page';

export type {
  PatientProfileSummary,
  MobilityStatus,
  HandDominance
} from './patient/patient-profile.page';

export type {
  EncounterRow,
  EncounterFilters,
  PaginationOptions
} from './patient/patient-encounters.page';

export type {
  DocumentRow,
  DocumentFilters,
  DocumentStatus
} from './patient/patient-documents.page';
