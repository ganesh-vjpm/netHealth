/**
 * @file index.ts
 * @description Barrel export for WoundExpert Documents module
 * @module pages/woundexpert/documents
 *
 * This file exports all document-related page objects for easy importing.
 *
 * @example
 * ```typescript
 * import { DocumentListPage, DocumentViewerPage, DocumentEditorPage } from './pages/woundexpert/documents';
 *
 * // Or import specific types
 * import { DocumentStatusType, DocumentFilterOptions, DocumentMetadata } from './pages/woundexpert/documents';
 * ```
 */

// Page Objects
export { DocumentListPage } from './document-list.page';
export { DocumentViewerPage } from './document-viewer.page';
export { DocumentEditorPage } from './document-editor.page';

// Types from document-list.page.ts
export type {
  DocumentStatusType,
  DocumentCategory,
  DocumentFilterOptions,
  DocumentSummary
} from './document-list.page';

// Types from document-viewer.page.ts
export type {
  DocumentVersion,
  DocumentMetadata
} from './document-viewer.page';

// Types from document-editor.page.ts
export type {
  DocumentWorkflowStatus,
  SaveResult
} from './document-editor.page';
