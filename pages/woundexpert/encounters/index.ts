/**
 * @file index.ts
 * @description Barrel export for WoundExpert Encounters module
 * @module pages/woundexpert/encounters
 *
 * This file exports all encounter-related page objects for easy importing.
 *
 * @example
 * ```typescript
 * import { EncounterListPage, EncounterDetailsPage, EncounterCreationPage } from './pages/woundexpert/encounters';
 *
 * // Or import specific types
 * import { EncounterStatus, EncounterFilterOptions, EncounterFormData } from './pages/woundexpert/encounters';
 * ```
 */

// Page Objects
export { EncounterListPage } from './encounter-list.page';
export { EncounterDetailsPage } from './encounter-details.page';
export { EncounterCreationPage } from './encounter-creation.page';

// Types from encounter-list.page.ts
export type { EncounterFilterOptions } from './encounter-list.page';
export type { EncounterStatus as ListEncounterStatus } from './encounter-list.page';

// Types from encounter-details.page.ts
export type { EncounterStatus, DocumentStatus, EncounterInfo } from './encounter-details.page';

// Types from encounter-creation.page.ts
export type { VisitType, EncounterFormData, TimeSlot } from './encounter-creation.page';
