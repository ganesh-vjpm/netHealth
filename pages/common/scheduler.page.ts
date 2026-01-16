/**
 * @file scheduler.page.ts
 * @description Page Object for the shared Scheduler component used for appointments.
 * Handles calendar view, visit management, filters, and scheduling operations.
 * @module pages/common
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Pages/Calendar/Scheduler.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Scheduler/Sidebar/SchedulerSidebar.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Scheduler/Sidebar/SchedulerSidebarFilters.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Scheduler/Calendar/SchedulerCalendarView.vue
 *
 * Selenium Migration (from Test.Automation repo):
 * - Test.Automation/Test.Automation.Core/PageObjects/Scheduler/SchedulerPageObjects.cs
 * - Test.Automation/Test.Automation.Core/PageObjects/CalendarPageObjects.cs
 */
import { Page, Locator, expect } from '@playwright/test';
import { BasePage } from '../base.page';

/**
 * Enum for scheduler view types
 */
export enum SchedulerView {
  Day = 'day',
  Week = 'week',
  List = 'list'
}

/**
 * Enum for scheduler resource view types
 */
export enum SchedulerResourceView {
  PrimaryClinician = 'primary',
  SecondaryClinician = 'secondary',
  Room = 'room'
}

/**
 * Interface for scheduler filter options
 */
export interface SchedulerFilters {
  componentOfCare?: string[];
  clinicians?: string[];
  secondaryClinicians?: string[];
  rooms?: string[];
  visitTypes?: string[];
  showCancelledVisits?: boolean;
  showNonOfficeHours?: boolean;
  showUnavailableProviders?: boolean;
}

/**
 * Page Object for Scheduler functionality.
 * Handles calendar views, visit management, filters, and scheduling operations.
 *
 * @example
 * ```typescript
 * const scheduler = new SchedulerPage(page);
 * await scheduler.navigate();
 * await scheduler.selectDayView();
 * await scheduler.filterByClinician('Dr. Smith');
 * ```
 */
export class SchedulerPage extends BasePage {
  // ============================================
  // URL CONFIGURATION
  // ============================================

  /** URL pattern for scheduler page */
  readonly urlPattern = /\/Calendar\/Scheduler|\/scheduler/i;

  // ============================================
  // LOCATORS - Main Container
  // ============================================

  /** Scheduler content container - From Scheduler.vue: #scheduler-content-container */
  readonly schedulerContainer: Locator;

  /** Scheduler calendar container - Migrated from Selenium: By.Id("scheduler-calendar") */
  readonly calendarContainer: Locator;

  /** Inner navigation menu */
  readonly innerNavMenu: Locator;

  // ============================================
  // LOCATORS - Sidebar/Filters Panel
  // ============================================

  /** Scheduler sidebar - From SchedulerSidebar.vue: #scheduler-filters */
  readonly sidebar: Locator;

  /** Sidebar collapse/expand button */
  readonly sidebarToggleButton: Locator;

  /** Filters container - From SchedulerSidebarFilters.vue: #scheduler-filters-container */
  readonly filtersContainer: Locator;

  /** Calendar tab in sidebar */
  readonly calendarTab: Locator;

  /** Requests tab in sidebar - Migrated from Selenium: By.XPath("//div[contains(text(), 'Requests')]") */
  readonly requestsTab: Locator;

  /** Pending requests badge - From SchedulerSidebar.vue: #pending-requests-badge */
  readonly pendingRequestsBadge: Locator;

  // ============================================
  // LOCATORS - Date Picker
  // ============================================

  /** Date picker control */
  readonly datePicker: Locator;

  /** Date picker month display - Migrated from Selenium: By.XPath("//div[contains(@class, 'v-date-picker-header__value')]//button") */
  readonly datePickerMonth: Locator;

  /** Previous date navigation */
  readonly previousDateButton: Locator;

  /** Next date navigation */
  readonly nextDateButton: Locator;

  /** Today button */
  readonly todayButton: Locator;

  /** Current date label - Migrated from Selenium: By.XPath("//*[contains(@class, 'scheduler-filter-summary')]") */
  readonly currentDateLabel: Locator;

  // ============================================
  // LOCATORS - View Toggle
  // ============================================

  /** View toggle container - From SchedulerSidebarFilters.vue: #scheduler-filter-view-toggle */
  readonly viewToggle: Locator;

  /** Single day view button - Migrated from Selenium: By.XPath("//*[@id='scheduler-filter-view-toggle']/button[@value='day']") */
  readonly dayViewButton: Locator;

  /** Week view button */
  readonly weekViewButton: Locator;

  /** List view button */
  readonly listViewButton: Locator;

  // ============================================
  // LOCATORS - Filters
  // ============================================

  /** Saved filters dropdown - From SchedulerSidebarFilters.vue: #scheduler-filter-userCalendarFilters */
  readonly savedFiltersDropdown: Locator;

  /** Default filter button - From SchedulerSidebarFilters.vue: #scheduler-filter-default-button */
  readonly defaultFilterButton: Locator;

  /** Resource view toggle - From SchedulerSidebarResourceViewToggle.vue: #scheduler-filter-column-view-toggle */
  readonly resourceViewToggle: Locator;

  /** Component of Care filter - From SchedulerSidebarFilters.vue: #scheduler-filter-components-of-care */
  readonly componentOfCareFilter: Locator;

  /** Clear CoC filter button - Migrated from Selenium */
  readonly clearCoCFilterButton: Locator;

  /** Clinician filter - From SchedulerSidebarFilters.vue: #scheduler-filter-clinicians */
  readonly clinicianFilter: Locator;

  /** Clinician filter ellipsis button - Migrated from Selenium */
  readonly clinicianEllipsisButton: Locator;

  /** Clear clinician filter button */
  readonly clearClinicianFilterButton: Locator;

  /** Secondary clinician filter - From SchedulerSidebarFilters.vue: #scheduler-filter-secondary-clinicians */
  readonly secondaryClinicianFilter: Locator;

  /** Room filter - From SchedulerSidebarFilters.vue: #scheduler-filter-rooms */
  readonly roomFilter: Locator;

  /** Room filter ellipsis button */
  readonly roomEllipsisButton: Locator;

  /** Clear room filter button */
  readonly clearRoomFilterButton: Locator;

  /** Visit types filter - From SchedulerSidebarFilters.vue: #scheduler-filter-visit-types */
  readonly visitTypesFilter: Locator;

  /** Clear visit types filter button */
  readonly clearVisitTypesFilterButton: Locator;

  /** Show cancelled/missed visits checkbox - Migrated from Selenium: By.Id("scheduler-filter-show-cancelled") */
  readonly showMissedVisitsCheckbox: Locator;

  /** Show unavailable providers checkbox - From SchedulerSidebarFilters.vue: #scheduler-filter-show-unavailable */
  readonly showUnavailableProvidersCheckbox: Locator;

  /** Clear filters button - From SchedulerSidebarFilters.vue: #scheduler-clear-filters */
  readonly clearFiltersButton: Locator;

  // ============================================
  // LOCATORS - Multi-Select Modal
  // ============================================

  /** Multi-select sort modal - Migrated from Selenium */
  readonly multiSelectModal: Locator;

  /** Multi-select clear button */
  readonly multiSelectClearButton: Locator;

  /** Multi-select save button */
  readonly multiSelectSaveButton: Locator;

  /** Multi-select all button */
  readonly multiSelectAllButton: Locator;

  // ============================================
  // LOCATORS - Calendar View
  // ============================================

  /** Calendar table/grid - Migrated from Selenium: By.Id("schedulerCalendar") */
  readonly calendarTable: Locator;

  /** Calendar column headers */
  readonly calendarColumnHeaders: Locator;

  /** Visit events on calendar */
  readonly visitEvents: Locator;

  /** Reserved time events on calendar */
  readonly reservedTimeEvents: Locator;

  /** Reserved time container - Migrated from Selenium: By.Id("reserved-time-container") */
  readonly reservedTimeContainer: Locator;

  // ============================================
  // LOCATORS - Visit Tile
  // ============================================

  /** Visit status icon */
  readonly visitStatusIcon: Locator;

  /** Check-in icon - Migrated from Selenium: By.CssSelector("[class*='finalize-checkbox']") */
  readonly checkInIcon: Locator;

  /** Visit cancelled reason */
  readonly visitCancelledReason: Locator;

  // ============================================
  // LOCATORS - Notes
  // ============================================

  /** Facility notes display */
  readonly facilityNotes: Locator;

  /** Add note link - Migrated from Selenium */
  readonly addNoteLink: Locator;

  /** Notes modal */
  readonly notesModal: Locator;

  /** Note body input */
  readonly noteBodyInput: Locator;

  /** Save note button */
  readonly saveNoteButton: Locator;

  /** Delete note link */
  readonly deleteNoteLink: Locator;

  /** Close notes modal button */
  readonly closeNotesModalButton: Locator;

  // ============================================
  // LOCATORS - Snackbars/Notifications
  // ============================================

  /** Scheduler snackbar message - Migrated from Selenium */
  readonly snackbarMessage: Locator;

  /** Scheduling appointment snackbar */
  readonly appointmentSnackbar: Locator;

  /** Snackbar cancel button */
  readonly snackbarCancelButton: Locator;

  // ============================================
  // LOCATORS - Confirmation Modal
  // ============================================

  /** Confirmation modal - Migrated from Selenium: By.Id("confirmation-modal") */
  readonly confirmationModal: Locator;

  /** Confirmation yes button */
  readonly confirmYesButton: Locator;

  /** Confirmation no button */
  readonly confirmNoButton: Locator;

  // ============================================
  // LOCATORS - Actions
  // ============================================

  /** Schedule visit link */
  readonly scheduleVisitLink: Locator;

  /** Collect payment button - Migrated from Selenium */
  readonly collectPaymentButton: Locator;

  /** Print button */
  readonly printButton: Locator;

  constructor(page: Page) {
    super(page);

    // Main Container
    this.schedulerContainer = page.locator('#scheduler-content-container');
    this.calendarContainer = page.locator('#scheduler-calendar, #scheduler-calendar-container');
    this.innerNavMenu = page.locator('#inner-nav-menu');

    // Sidebar/Filters Panel
    this.sidebar = page.locator('#scheduler-filters');
    this.sidebarToggleButton = page.locator('.collapse-button, .fa-angle-double-left, .fa-angle-double-right');
    this.filtersContainer = page.locator('#scheduler-filters-container');
    this.calendarTab = page.getByRole('tab', { name: 'Calendar' });
    this.requestsTab = page.getByRole('tab', { name: 'Requests' });
    this.pendingRequestsBadge = page.locator('#pending-requests-badge');

    // Date Picker
    this.datePicker = page.locator('.v-date-picker, .scheduler-date-picker');
    this.datePickerMonth = page.locator('.v-date-picker-header__value button');
    this.previousDateButton = page.locator('.v-date-picker-header .v-btn').first();
    this.nextDateButton = page.locator('.v-date-picker-header .v-btn').last();
    this.todayButton = page.getByRole('button', { name: /today/i });
    this.currentDateLabel = page.locator('.scheduler-filter-summary, [data-bind="text: currentViewDates"]');

    // View Toggle
    this.viewToggle = page.locator('#scheduler-filter-view-toggle');
    this.dayViewButton = page.locator('#scheduler-filter-view-toggle button[value="day"]');
    this.weekViewButton = page.locator('#scheduler-filter-view-toggle button[value="week"]');
    this.listViewButton = page.locator('#scheduler-filter-view-toggle button[value="list"]');

    // Filters
    this.savedFiltersDropdown = page.locator('#scheduler-filter-userCalendarFilters').or(page.locator('label').filter({ hasText: 'Saved Filter' }).locator('..'));
    this.defaultFilterButton = page.locator('#scheduler-filter-default-button');
    this.resourceViewToggle = page.locator('#scheduler-filter-column-view-toggle, [label="scheduler-filter-column-view-toggle"]');
    this.componentOfCareFilter = page.locator('#scheduler-filter-components-of-care').or(page.locator('div').filter({ has: page.locator('label[for="scheduler-filter-components-of-care"]') }));
    this.clearCoCFilterButton = page.locator('#scheduler-filter-components-of-care button[aria-label="clear icon"]');
    this.clinicianFilter = page.locator('#scheduler-filter-clinicians').or(page.locator('div').filter({ has: page.locator('label[for="scheduler-filter-clinicians"]') }));
    this.clinicianEllipsisButton = page.locator('#scheduler-filter-clinicians button.fa-ellipsis-h, #scheduler-filter-clinicians [class*="ellipsis"]');
    this.clearClinicianFilterButton = page.locator('#scheduler-filter-clinicians button[aria-label="clear icon"]');
    this.secondaryClinicianFilter = page.locator('#scheduler-filter-secondary-clinicians');
    this.roomFilter = page.locator('#scheduler-filter-rooms');
    this.roomEllipsisButton = page.locator('#scheduler-filter-rooms button.fa-ellipsis-h');
    this.clearRoomFilterButton = page.locator('#scheduler-filter-rooms button[aria-label="clear icon"]');
    this.visitTypesFilter = page.locator('#scheduler-filter-visit-types');
    this.clearVisitTypesFilterButton = page.locator('#scheduler-filter-visit-types button[aria-label="clear icon"]');
    this.showMissedVisitsCheckbox = page.locator('#scheduler-filter-show-cancelled');
    this.showUnavailableProvidersCheckbox = page.locator('#scheduler-filter-show-unavailable');
    this.clearFiltersButton = page.locator('#scheduler-clear-filters');

    // Multi-Select Modal
    this.multiSelectModal = page.locator('#multi-select-sort-modal');
    this.multiSelectClearButton = this.multiSelectModal.locator('span').filter({ hasText: 'Clear' });
    this.multiSelectSaveButton = page.locator('.modal-slot-footer button').filter({ hasText: 'Save' });
    this.multiSelectAllButton = this.multiSelectModal.locator('span').filter({ hasText: 'Select All' });

    // Calendar View
    this.calendarTable = page.locator('#schedulerCalendar, .fc-scrollgrid, .scheduler-calendar-list-table');
    this.calendarColumnHeaders = page.locator('.fc-col-header, table[contains(@class, "fc-col-header")]');
    this.visitEvents = page.locator('.scheduler-calendar-event, .fc-event');
    this.reservedTimeEvents = page.locator('.scheduler-calendar-event-reserved, [class*="reserved-time"]');
    this.reservedTimeContainer = page.locator('#reserved-time-container');

    // Visit Tile
    this.visitStatusIcon = page.locator('[class*="event-status-select"], .event-status-icon');
    this.checkInIcon = page.locator('[class*="finalize-checkbox"], .check-in-icon');
    this.visitCancelledReason = page.locator('[data-bind="text: event.reasonCancelled"], .visit-cancelled-reason');

    // Notes
    this.facilityNotes = page.locator('#scheduler-filters .facility-notes, #scheduler-filters div:has-text("Notes") + div');
    this.addNoteLink = page.locator('a.note-link, #manage-notes-link');
    this.notesModal = page.locator('#edit-note-editor, #new-notes-modal');
    this.noteBodyInput = page.locator('#note-body');
    this.saveNoteButton = page.locator('#note-editor-save-note');
    this.deleteNoteLink = page.locator('#delete-note-link');
    this.closeNotesModalButton = page.getByRole('button', { name: 'Close' });

    // Snackbars/Notifications
    this.snackbarMessage = page.locator('#scheduler-content-container [role="status"] .notify-body');
    this.appointmentSnackbar = page.locator('text=/Scheduling appointment request for/');
    this.snackbarCancelButton = page.locator('button span').filter({ hasText: 'Cancel' });

    // Confirmation Modal
    this.confirmationModal = page.locator('#confirmation-modal');
    this.confirmYesButton = page.getByRole('button', { name: 'Yes' });
    this.confirmNoButton = page.getByRole('button', { name: 'No' });

    // Actions
    this.scheduleVisitLink = page.locator('text=/Schedule Visit/i');
    this.collectPaymentButton = page.getByRole('button', { name: 'Collect Payment' });
    this.printButton = page.locator('.print-button, [aria-label="Print"]');
  }

  // ============================================
  // URL & NAVIGATION
  // ============================================

  /**
   * Navigate to the scheduler page
   */
  async navigate(): Promise<void> {
    await this.goto('/Calendar/Scheduler');
    await this.waitForSchedulerLoaded();
  }

  /**
   * Check if the scheduler is fully loaded
   * @returns Promise resolving to true if loaded
   */
  async isLoaded(): Promise<boolean> {
    try {
      await this.schedulerContainer.waitFor({ state: 'visible', timeout: 10000 });
      await this.calendarContainer.or(this.calendarTable).waitFor({ state: 'visible', timeout: 10000 });
      return true;
    } catch {
      return false;
    }
  }

  /**
   * Wait for scheduler to fully load including calendar events
   */
  async waitForSchedulerLoaded(): Promise<void> {
    await this.schedulerContainer.waitFor({ state: 'visible', timeout: 15000 });
    await this.waitForNetworkIdle();
    await this.waitForDOMStable();
  }

  // ============================================
  // ACTIONS - View Selection
  // ============================================

  /**
   * Select day view
   */
  async selectDayView(): Promise<void> {
    await this.dayViewButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select week view
   */
  async selectWeekView(): Promise<void> {
    await this.weekViewButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select list view
   */
  async selectListView(): Promise<void> {
    await this.listViewButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select a specific view
   * @param view - The view type to select
   */
  async selectView(view: SchedulerView): Promise<void> {
    switch (view) {
      case SchedulerView.Day:
        await this.selectDayView();
        break;
      case SchedulerView.Week:
        await this.selectWeekView();
        break;
      case SchedulerView.List:
        await this.selectListView();
        break;
    }
  }

  // ============================================
  // ACTIONS - Resource View
  // ============================================

  /**
   * Select resource view (clinician, secondary clinician, or room)
   * @param resourceView - The resource view to select
   */
  async selectResourceView(resourceView: SchedulerResourceView): Promise<void> {
    await this.resourceViewToggle.click();
    const option = this.page.locator(`[role="listbox"] [class*="${resourceView}"]`);
    await option.click();
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ACTIONS - Date Navigation
  // ============================================

  /**
   * Navigate to previous day/week
   */
  async goToPreviousDate(): Promise<void> {
    await this.previousDateButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to next day/week
   */
  async goToNextDate(): Promise<void> {
    await this.nextDateButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Navigate to today
   */
  async goToToday(): Promise<void> {
    await this.todayButton.click();
    await this.waitForNetworkIdle();
  }

  /**
   * Select a specific date from the date picker
   * @param date - Date to select in format MM/DD/YYYY
   */
  async selectDate(date: string): Promise<void> {
    await this.datePicker.click();
    // Date picker interaction would depend on the specific date picker component
    await this.page.fill('.v-date-picker input, input[type="date"]', date);
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ACTIONS - Sidebar
  // ============================================

  /**
   * Toggle sidebar collapse/expand
   */
  async toggleSidebar(): Promise<void> {
    await this.sidebarToggleButton.click();
    await this.page.waitForTimeout(300); // Wait for animation
  }

  /**
   * Expand sidebar if collapsed
   */
  async expandSidebar(): Promise<void> {
    const isCollapsed = await this.sidebar.locator('.collapsed').isVisible().catch(() => false);
    if (isCollapsed) {
      await this.toggleSidebar();
    }
  }

  /**
   * Switch to Calendar tab
   */
  async switchToCalendarTab(): Promise<void> {
    await this.calendarTab.click();
  }

  /**
   * Switch to Requests tab
   */
  async switchToRequestsTab(): Promise<void> {
    await this.requestsTab.click();
  }

  // ============================================
  // ACTIONS - Filters
  // ============================================

  /**
   * Apply a saved filter
   * @param filterName - Name of the saved filter to apply
   */
  async applySavedFilter(filterName: string): Promise<void> {
    await this.savedFiltersDropdown.click();
    await this.findAndSelectDropdownValue(filterName);
    await this.waitForNetworkIdle();
  }

  /**
   * Apply default filter
   */
  async applyDefaultFilter(): Promise<void> {
    if (await this.defaultFilterButton.isEnabled()) {
      await this.defaultFilterButton.click();
      await this.waitForNetworkIdle();
    }
  }

  /**
   * Filter by component of care
   * @param componentOfCare - Component of care to filter by
   */
  async filterByComponentOfCare(componentOfCare: string): Promise<void> {
    await this.componentOfCareFilter.click();
    await this.findAndSelectDropdownValue(componentOfCare);
    await this.waitForNetworkIdle();
  }

  /**
   * Filter by clinician
   * @param clinicianName - Clinician name to filter by
   */
  async filterByClinician(clinicianName: string): Promise<void> {
    await this.clinicianFilter.click();
    await this.findAndSelectDropdownValue(clinicianName);
    await this.waitForNetworkIdle();
  }

  /**
   * Open clinician multi-select modal
   */
  async openClinicianMultiSelect(): Promise<void> {
    await this.clinicianEllipsisButton.click();
    await this.multiSelectModal.waitFor({ state: 'visible' });
  }

  /**
   * Filter by room
   * @param roomName - Room name to filter by
   */
  async filterByRoom(roomName: string): Promise<void> {
    await this.roomFilter.click();
    await this.findAndSelectDropdownValue(roomName);
    await this.waitForNetworkIdle();
  }

  /**
   * Filter by visit type
   * @param visitType - Visit type to filter by
   */
  async filterByVisitType(visitType: string): Promise<void> {
    await this.visitTypesFilter.click();
    await this.findAndSelectDropdownValue(visitType);
    await this.waitForNetworkIdle();
  }

  /**
   * Toggle show missed/cancelled visits
   * @param show - Whether to show missed visits
   */
  async toggleShowMissedVisits(show: boolean): Promise<void> {
    const isChecked = await this.showMissedVisitsCheckbox.isChecked();
    if (isChecked !== show) {
      await this.showMissedVisitsCheckbox.click();
      await this.waitForNetworkIdle();
    }
  }

  /**
   * Clear all filters
   */
  async clearAllFilters(): Promise<void> {
    await this.clearFiltersButton.click();
    await this.waitForNetworkIdle();
  }

  // ============================================
  // ACTIONS - Visits
  // ============================================

  /**
   * Click on a visit event by patient name
   * @param patientName - Patient name to find
   */
  async clickVisitByPatientName(patientName: string): Promise<void> {
    const visit = this.visitEvents.filter({ hasText: patientName }).first();
    await visit.click();
  }

  /**
   * Navigate to schedule a new visit
   */
  async navigateToScheduleVisit(): Promise<void> {
    await this.scheduleVisitLink.click();
    await this.waitForNavigation();
  }

  /**
   * Confirm action in confirmation modal
   */
  async confirmAction(): Promise<void> {
    await this.confirmationModal.waitFor({ state: 'visible' });
    await this.confirmYesButton.click();
    await this.confirmationModal.waitFor({ state: 'hidden' });
  }

  /**
   * Cancel action in confirmation modal
   */
  async cancelAction(): Promise<void> {
    await this.confirmationModal.waitFor({ state: 'visible' });
    await this.confirmNoButton.click();
    await this.confirmationModal.waitFor({ state: 'hidden' });
  }

  // ============================================
  // ACTIONS - Notes
  // ============================================

  /**
   * Add a new note
   * @param noteText - Text for the note
   */
  async addNote(noteText: string): Promise<void> {
    await this.addNoteLink.click();
    await this.notesModal.waitFor({ state: 'visible' });
    await this.noteBodyInput.fill(noteText);
    await this.saveNoteButton.click();
    await this.notesModal.waitFor({ state: 'hidden' });
  }

  // ============================================
  // GETTERS - Calendar State
  // ============================================

  /**
   * Get current date displayed
   * @returns Promise resolving to current date string
   */
  async getCurrentDate(): Promise<string> {
    return await this.currentDateLabel.textContent() || '';
  }

  /**
   * Get count of visible visits
   * @returns Promise resolving to visit count
   */
  async getVisibleVisitCount(): Promise<number> {
    return await this.visitEvents.count();
  }

  /**
   * Get count of pending appointment requests
   * @returns Promise resolving to pending requests count
   */
  async getPendingRequestsCount(): Promise<number> {
    if (await this.pendingRequestsBadge.isVisible()) {
      const text = await this.pendingRequestsBadge.textContent();
      return parseInt(text || '0', 10);
    }
    return 0;
  }

  /**
   * Get snackbar message text
   * @returns Promise resolving to snackbar message
   */
  async getSnackbarMessage(): Promise<string> {
    if (await this.snackbarMessage.isVisible()) {
      return await this.snackbarMessage.textContent() || '';
    }
    return '';
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if day view is active
   * @returns Promise resolving to true if in day view
   */
  async isDayViewActive(): Promise<boolean> {
    const activeClass = await this.dayViewButton.getAttribute('class');
    return activeClass?.includes('active') || activeClass?.includes('v-btn--active') || false;
  }

  /**
   * Check if sidebar is collapsed
   * @returns Promise resolving to true if collapsed
   */
  async isSidebarCollapsed(): Promise<boolean> {
    const sidebarClass = await this.sidebar.getAttribute('class');
    return sidebarClass?.includes('collapsed') || false;
  }

  /**
   * Check if visit exists for patient
   * @param patientName - Patient name to search for
   * @returns Promise resolving to true if visit exists
   */
  async hasVisitForPatient(patientName: string): Promise<boolean> {
    const visit = this.visitEvents.filter({ hasText: patientName });
    return await visit.count() > 0;
  }

  // ============================================
  // ASSERTIONS
  // ============================================

  /**
   * Assert scheduler is loaded
   */
  async expectSchedulerLoaded(): Promise<void> {
    await expect(this.schedulerContainer).toBeVisible();
    await expect(this.calendarContainer.or(this.calendarTable)).toBeVisible();
  }

  /**
   * Assert specific view is active
   * @param view - Expected active view
   */
  async expectViewActive(view: SchedulerView): Promise<void> {
    let button: Locator;
    switch (view) {
      case SchedulerView.Day:
        button = this.dayViewButton;
        break;
      case SchedulerView.Week:
        button = this.weekViewButton;
        break;
      case SchedulerView.List:
        button = this.listViewButton;
        break;
    }
    await expect(button).toHaveClass(/active/);
  }

  /**
   * Assert visit count matches expected
   * @param expectedCount - Expected number of visits
   */
  async expectVisitCount(expectedCount: number): Promise<void> {
    const count = await this.getVisibleVisitCount();
    expect(count).toBe(expectedCount);
  }

  /**
   * Assert snackbar displays message
   * @param expectedMessage - Expected message text
   */
  async expectSnackbarMessage(expectedMessage: string): Promise<void> {
    await expect(this.snackbarMessage).toBeVisible();
    await expect(this.snackbarMessage).toContainText(expectedMessage);
  }
}
