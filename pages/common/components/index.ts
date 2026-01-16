/**
 * @file index.ts
 * @description Barrel export for common UI components
 * @module pages/common/components
 */

// Core component wrappers
export { DataGridComponent } from './data-grid.component';
export type { DataGridOptions } from './data-grid.component';

export { DatePickerComponent } from './date-picker.component';
export type { DatePickerOptions } from './date-picker.component';

export { DropdownComponent } from './dropdown.component';
export type { DropdownOptions } from './dropdown.component';

export { ModalComponent, ConfirmationDialog } from './modal.component';
export type { ModalOptions } from './modal.component';

export { ToastNotificationComponent, NotificationType } from './toast-notification.component';
export type { ToastNotificationOptions } from './toast-notification.component';

// Re-export all Vuetify component wrappers
export * from './vuetify';
