/**
 * @file date-picker.component.ts
 * @description Component wrapper for date picker interactions.
 * Handles Vuetify v-date-picker and NhDateField component patterns.
 * @module pages/common/components
 *
 * Source Files Referenced (from xfit repo):
 * - xfit/NetHealth.EHR.Web/App/Components/Controls/NhDateField.vue
 * - xfit/NetHealth.EHR.Web/App/Components/Editors/DocumentDateField.vue
 */
import { Page, Locator } from '@playwright/test';

/**
 * Configuration options for DatePickerComponent
 */
export interface DatePickerOptions {
  /** CSS selector or locator for the date field container */
  containerSelector?: string;
  /** Date format used by the application (default: MM/DD/YYYY) */
  dateFormat?: string;
  /** Timeout for operations in milliseconds */
  timeout?: number;
}

/**
 * Component wrapper for interacting with date picker fields.
 * Supports Vuetify date pickers and custom NhDateField components.
 *
 * @example
 * ```typescript
 * const datePicker = new DatePickerComponent(page, page.getByLabel('Birth Date'));
 * await datePicker.setDate('01/15/2024');
 * await datePicker.selectDateFromCalendar(15, 1, 2024);
 * ```
 */
export class DatePickerComponent {
  protected readonly page: Page;
  protected readonly container: Locator;
  protected readonly options: DatePickerOptions;

  // ============================================
  // LOCATORS
  // ============================================

  /** Text input field for direct date entry */
  readonly input: Locator;

  /** Calendar icon/button to open date picker */
  readonly calendarButton: Locator;

  /** Date picker popup/menu */
  readonly datePickerPopup: Locator;

  /** Calendar grid within the picker */
  readonly calendarGrid: Locator;

  /** Previous month navigation button */
  readonly prevMonthButton: Locator;

  /** Next month navigation button */
  readonly nextMonthButton: Locator;

  /** Month/Year header in the calendar */
  readonly calendarHeader: Locator;

  /** Clear button (if available) */
  readonly clearButton: Locator;

  constructor(page: Page, containerOrSelector: Locator | string, options: DatePickerOptions = {}) {
    this.page = page;
    this.options = {
      dateFormat: 'MM/DD/YYYY',
      timeout: 10000,
      ...options
    };

    // Set container based on input type
    if (typeof containerOrSelector === 'string') {
      this.container = page.locator(containerOrSelector);
    } else {
      this.container = containerOrSelector;
    }

    // Initialize locators
    this.input = this.container.locator('input[type="text"], input');
    this.calendarButton = this.container.locator('.fa-calendar, [aria-label*="calendar"], .v-input__icon--append');

    // Date picker popup (appears in document body, not in container)
    this.datePickerPopup = page.locator('.v-picker--date, .v-date-picker, [data-testid="date-picker"]');
    this.calendarGrid = this.datePickerPopup.locator('.v-date-picker-table, .v-picker__body');
    this.prevMonthButton = this.datePickerPopup.locator('.v-date-picker-header button:first-child, [aria-label="Previous month"]');
    this.nextMonthButton = this.datePickerPopup.locator('.v-date-picker-header button:last-child, [aria-label="Next month"]');
    this.calendarHeader = this.datePickerPopup.locator('.v-date-picker-header__value, .v-picker__title');
    this.clearButton = this.container.locator('.v-input__icon--clear, [aria-label="clear"]');
  }

  // ============================================
  // INPUT METHODS
  // ============================================

  /**
   * Set date by typing directly into the input field
   * Clears existing value before entering new date
   * @param dateString - Date string in the expected format (e.g., "01/15/2024")
   */
  async setDate(dateString: string): Promise<void> {
    await this.input.waitFor({ state: 'visible', timeout: this.options.timeout });
    await this.input.click();
    await this.input.press('Control+A');
    await this.input.press('Backspace');
    await this.input.type(dateString, { delay: 30 });
    await this.input.blur();
  }

  /**
   * Set date using fill (faster but may not trigger all events)
   * @param dateString - Date string in the expected format
   */
  async fillDate(dateString: string): Promise<void> {
    await this.input.waitFor({ state: 'visible', timeout: this.options.timeout });
    await this.input.fill(dateString);
    await this.input.blur();
  }

  /**
   * Clear the date field
   */
  async clear(): Promise<void> {
    // Try clear button first
    if (await this.clearButton.isVisible().catch(() => false)) {
      await this.clearButton.click();
    } else {
      // Fall back to clearing input directly
      await this.input.click();
      await this.input.press('Control+A');
      await this.input.press('Backspace');
      await this.input.blur();
    }
  }

  /**
   * Get the current date value from the input
   * @returns Promise resolving to the date string
   */
  async getValue(): Promise<string> {
    return await this.input.inputValue();
  }

  // ============================================
  // CALENDAR PICKER METHODS
  // ============================================

  /**
   * Open the date picker calendar
   */
  async openCalendar(): Promise<void> {
    await this.calendarButton.click();
    await this.datePickerPopup.waitFor({ state: 'visible', timeout: this.options.timeout });
  }

  /**
   * Close the date picker calendar (if open)
   */
  async closeCalendar(): Promise<void> {
    if (await this.datePickerPopup.isVisible()) {
      // Click outside to close
      await this.page.keyboard.press('Escape');
      await this.datePickerPopup.waitFor({ state: 'hidden', timeout: this.options.timeout });
    }
  }

  /**
   * Select a specific date from the calendar picker
   * @param day - Day of month (1-31)
   * @param month - Month (1-12)
   * @param year - Full year (e.g., 2024)
   */
  async selectDateFromCalendar(day: number, month: number, year: number): Promise<void> {
    await this.openCalendar();

    // Navigate to correct month/year
    await this.navigateToMonthYear(month, year);

    // Select the day
    const dayButton = this.calendarGrid.locator(
      `button:has-text("${day}"):not(.v-btn--disabled), ` +
      `.v-btn:has-text("${day}"):not(.v-btn--disabled)`
    ).first();

    await dayButton.click();

    // Calendar should close automatically, but wait to be sure
    await this.datePickerPopup.waitFor({ state: 'hidden', timeout: this.options.timeout }).catch(() => { });
  }

  /**
   * Navigate the calendar to a specific month and year
   * @param targetMonth - Month (1-12)
   * @param targetYear - Full year
   */
  async navigateToMonthYear(targetMonth: number, targetYear: number): Promise<void> {
    const maxIterations = 120; // Prevent infinite loops (10 years)
    let iterations = 0;

    while (iterations < maxIterations) {
      const currentHeader = await this.calendarHeader.textContent() || '';
      const { month: currentMonth, year: currentYear } = this.parseCalendarHeader(currentHeader);

      if (currentMonth === targetMonth && currentYear === targetYear) {
        return; // We're at the right month/year
      }

      // Calculate direction
      const currentDate = new Date(currentYear, currentMonth - 1);
      const targetDate = new Date(targetYear, targetMonth - 1);

      if (targetDate < currentDate) {
        await this.prevMonthButton.click();
      } else {
        await this.nextMonthButton.click();
      }

      await this.page.waitForTimeout(100); // Brief pause for animation
      iterations++;
    }

    throw new Error(`Could not navigate to month ${targetMonth}/${targetYear}`);
  }

  /**
   * Parse calendar header to extract month and year
   * @param headerText - Header text (e.g., "January 2024")
   * @returns Object with month and year numbers
   */
  private parseCalendarHeader(headerText: string): { month: number; year: number } {
    const months = [
      'january', 'february', 'march', 'april', 'may', 'june',
      'july', 'august', 'september', 'october', 'november', 'december'
    ];

    const lowerHeader = headerText.toLowerCase();
    let month = 1;
    let year = new Date().getFullYear();

    for (let i = 0; i < months.length; i++) {
      if (lowerHeader.includes(months[i])) {
        month = i + 1;
        break;
      }
    }

    const yearMatch = headerText.match(/\d{4}/);
    if (yearMatch) {
      year = parseInt(yearMatch[0], 10);
    }

    return { month, year };
  }

  /**
   * Select today's date from the calendar
   */
  async selectToday(): Promise<void> {
    await this.openCalendar();

    // Look for "Today" button or current date button
    const todayButton = this.datePickerPopup.locator(
      'button:has-text("Today"), .v-date-picker-table__current'
    ).first();

    if (await todayButton.isVisible()) {
      await todayButton.click();
    } else {
      // Select today's date manually
      const today = new Date();
      await this.selectDateFromCalendar(today.getDate(), today.getMonth() + 1, today.getFullYear());
    }
  }

  // ============================================
  // VALIDATION & STATE METHODS
  // ============================================

  /**
   * Check if the date picker is disabled
   * @returns Promise resolving to true if disabled
   */
  async isDisabled(): Promise<boolean> {
    return await this.input.isDisabled();
  }

  /**
   * Check if the date field has a validation error
   * @returns Promise resolving to true if error is present
   */
  async hasError(): Promise<boolean> {
    const errorState = await this.container.locator('.v-input--error, .error--text').count();
    return errorState > 0;
  }

  /**
   * Get validation error message
   * @returns Promise resolving to error message text
   */
  async getErrorMessage(): Promise<string> {
    const errorMessage = this.container.locator('.v-messages__message, .error-message');
    if (await errorMessage.isVisible()) {
      return await errorMessage.textContent() || '';
    }
    return '';
  }

  /**
   * Check if the date picker calendar is open
   * @returns Promise resolving to true if calendar is visible
   */
  async isCalendarOpen(): Promise<boolean> {
    return await this.datePickerPopup.isVisible().catch(() => false);
  }

  // ============================================
  // UTILITY METHODS
  // ============================================

  /**
   * Set date using JavaScript Date object
   * @param date - JavaScript Date object
   */
  async setDateFromObject(date: Date): Promise<void> {
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const year = date.getFullYear();

    const dateString = `${month}/${day}/${year}`;
    await this.setDate(dateString);
  }

  /**
   * Get date as JavaScript Date object
   * @returns Promise resolving to Date object or null if invalid
   */
  async getDateObject(): Promise<Date | null> {
    const value = await this.getValue();
    if (!value) return null;

    const parsed = new Date(value);
    return isNaN(parsed.getTime()) ? null : parsed;
  }

  /**
   * Set date to a relative date (e.g., days from today)
   * @param daysFromToday - Number of days from today (negative for past)
   */
  async setRelativeDate(daysFromToday: number): Promise<void> {
    const date = new Date();
    date.setDate(date.getDate() + daysFromToday);
    await this.setDateFromObject(date);
  }

  /**
   * Wait for the date picker to be ready for interaction
   */
  async waitForReady(): Promise<void> {
    await this.input.waitFor({ state: 'visible', timeout: this.options.timeout });
    await this.page.waitForTimeout(100); // Brief pause for any animations
  }
}
