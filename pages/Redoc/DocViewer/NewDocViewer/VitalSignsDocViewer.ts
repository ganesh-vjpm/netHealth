import { Page, Locator, expect } from '@playwright/test';

export class VitalSignsDocViewer {

  constructor(private page: Page) { }

  get currentVersionActive(): Locator {
    return this.page.locator('//h3[text()="Current Version"]');
  }
  get olderVersionsHeading(): Locator {
    return this.page.locator('//h3[text()="Older Versions"]');
  }
  get vitalSignsDetailsTitle(): Locator {
    return this.page.locator('//h4[text()="Vital Signs Details"]');
  }
  get notes(): Locator {
    return this.page.locator(`//h4[text()='Notes']/../../..//div[@id='Notes']//div[text()='vitalSignsNotes']`);
  }
  get openOlderVersionLink(): Locator {
    return this.page.locator('//h3[text()="Older Versions"]/..//div/a');
  }
  patientName(patientFullName: string): Locator {
    return this.page.locator(
      `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`);
  }
  primaryTherapist(primaryTherapist: string): Locator {
    return this.page.locator(
      `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`);
  }
  async verifyCurrentVersion(patientFullName: string, primaryTherapist: string) {
    await expect(this.currentVersionActive).toBeVisible();
    await expect(this.olderVersionsHeading).toBeVisible();
    await expect(this.vitalSignsDetailsTitle).toBeVisible();
    await expect(this.patientName(patientFullName)).toBeVisible();
    await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
    await expect(this.notes).toBeVisible();
  }
  async openOlderVersion() {
    await this.openOlderVersionLink.click();
  }
  async verifyOlderVersion(patientFullName: string, primaryTherapist: string) {
    await expect(this.vitalSignsDetailsTitle).toBeVisible();
    await expect(this.patientName(patientFullName)).toBeVisible();
    await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
    await expect(this.notes).not.toBeVisible();
  }
}
