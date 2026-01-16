import { Page, expect } from '@playwright/test';
import { BasePage } from '../base.page';

export class StartVisit extends BasePage {
  constructor(page: Page) {
    super(page);
  }

  // ============================================
  // ABSTRACT METHOD IMPLEMENTATIONS
  // ============================================

  get urlPattern(): RegExp {
    return /\/StartVisit|\/Visit\/Start/;
  }

  async isLoaded(): Promise<boolean> {
    return await this.startVisitHeader.isVisible().catch(() => false);
  }

  get startVisitHeader() {
    return this.page.getByRole('heading', { name: 'Start Visit' });
  }

  patientName(patientFullName: string) {
  return this.page.locator(`xpath=//div[text()='Patient']/..//div[contains(text(),'${patientFullName}')]`);
}

  get visitDate() {
    return this.page.getByRole('textbox', { name: 'Visit Date' });
  }
  get visitTime() {
    return this.page.getByRole('textbox', { name: 'Visit Time' });
  }
  get treatmentCycleBtn() {
    return this.page.getByRole('button', { name: 'Treatment Cycle Manju - PT' });
  }
  get primaryTherapistBtn() {
    return this.page.locator("//input[@id='startVisitClinician']/../..");
  }
  get visitTypeBtn() {
    return this.page.getByRole('button', { name: 'Visit Type PT Treatment' });
  }
  get componentOfCareBtn() {
    return this.page.getByRole('button', { name: 'Component Of Care Dave Test' });
  }
  get roomBtn() {
    return this.page.getByRole('button', { name: 'Room' });
  }
  get startBtn() {
    return this.page.getByRole('button', { name: 'Start', exact: true });
  }
  get acceptConflictBtn() {
    return this.page.getByRole('button', { name: 'Accept Conflicts' });
  }
  async startVisit(patientName: string, primaryTherapist: string) {
    await expect(this.startVisitHeader).toBeVisible();
    await expect(this.patientName(patientName)).toBeVisible();
    await this.primaryTherapistBtn.click();
    await this.findAndSelectDropdownValue(primaryTherapist);
    await this.startBtn.click();
    try {
      const acceptConflictBtn = this.page.getByRole('button', { name: 'Accept Conflicts' });
      await acceptConflictBtn.waitFor({ state: 'visible', timeout: 3000 });
      await acceptConflictBtn.click();
      await this.page.waitForTimeout(3000);
    } catch (error) {
      console.log('Conflict button didn\'t appear, continue');
    }
  }
}