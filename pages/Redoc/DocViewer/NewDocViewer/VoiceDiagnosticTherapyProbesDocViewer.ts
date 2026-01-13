import { Page, Locator, expect } from '@playwright/test';

export class VoiceDiagnosticTherapyProbesDocViewer {
  constructor(private page: Page) { }

  get currentVersionActive(): Locator {
    return this.page.locator(`//button[text()='Current Version']/parent::div[contains(@class,'active')]`);
  }

  get olderVersionsHeading(): Locator {
    return this.page.locator(`//button[text()='Older Versions']`);
  }

  get assessmentDetailsTitle(): Locator {
    return this.page.locator(`//strong[text()='Assessment Details']`);
  }

  patientName(patientFullName: string): Locator {
    return this.page.locator(
      `//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`
    );
  }

  primaryTherapist(primaryTherapist: string): Locator {
    return this.page.locator(
      `//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`
    );
  }

  get notesTextarea(): Locator {
    return this.page.locator(`//strong[text()='Notes']/../p`);
  }

  async verifyCurrentVersion(patientFullName: string, primaryTherapist: string) {
    await expect(this.currentVersionActive).toBeVisible();
    await expect(this.assessmentDetailsTitle).toBeVisible();
    await expect(this.patientName(patientFullName)).toBeVisible();
    await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
    await expect(this.notesTextarea).toHaveText('voiceDiagnosticTherapyProbesDocumentNotes');
  }

  async verifyOlderVersion(patientFullName: string, primaryTherapist: string) {
    await expect(this.assessmentDetailsTitle).toBeVisible();
    await expect(this.patientName(patientFullName)).toBeVisible();
    await expect(this.primaryTherapist(primaryTherapist)).toBeVisible();
  }

  async openOlderVersion() {
    await this.olderVersionsHeading.click();
    await this.page.waitForTimeout(2000);
  }
}
