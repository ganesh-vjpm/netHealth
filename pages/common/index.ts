/**
 * @file index.ts
 * @description Barrel export for common pages shared between WoundExpert and ReDoc
 * @module pages/common
 */

// Common Page Objects
export { LoginPage } from './login.page';
export type { LoginCredentials } from './login.page';

export { NavigationPage, MainNavItem } from './navigation.page';
export type { NavigationMenuItem } from './navigation.page';

export { HeaderPage } from './header.page';
export type { UserProfile } from './header.page';

export { SchedulerPage, SchedulerView, SchedulerResourceView } from './scheduler.page';
export type { SchedulerFilters } from './scheduler.page';

export { PatientSearchPage } from './patient-search.page';
export type { PatientSearchCriteria, PatientSearchResult } from './patient-search.page';

export { PatientListPage, SortDirection } from './patient-list.page';
export type { PatientListColumn, PatientListRow, PaginationInfo } from './patient-list.page';

// Re-export all components
export * from './components';
