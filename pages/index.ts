/**
 * @file index.ts
 * @description Barrel export for all Page Objects in the framework
 * @module pages
 */

// Base page class
export { BasePage } from './base.page';

// Login page
export { LoginPage } from './login.page';

// Common pages and components shared between WoundExpert and ReDoc
export * from './common';

// WoundExpert pages
export * from './woundexpert';

// ReDoc pages
export { DocumentBase } from './Redoc/DocumentBase';
