// spec: specs/Redoc/activities-balance-confidence.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import devConfig from '../../../../config/dev.config';

test.describe('Activities Balance Confidence Document - Enhanced Workflow with Document Versioning @Redoc @DocViewer', () => {
  
  test('Complete Document Lifecycle with Version Verification', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';

    test.setTimeout(240000); // 4 minutes
    const redoc = new Redoc(page);

    console.log('=== PART 1: Initial Setup and Document Creation (Version 1) ===');
    
    // Launch XFIT application and create patient
    await page.goto(devConfig.baseURL);
    await page.waitForTimeout(3000);
    await redoc.patientCreation(patientFName, patientLName);

    // Start a Visit
    await redoc.startVisit(primaryTherapist);

    // Navigate to document
    await page.waitForTimeout(3000);
    try {
      await page.click("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']", { timeout: 2000 });
    } catch (e) {
      console.log("Collapse arrow not found, skipping click.");
    }
    await page.click("//a[text()='Activities-specific Balance Confidence Scale']");
    await expect(page.locator("//div[@class='document_ABCTest editor-inline']/h3[text()='Activities-specific Balance Confidence (ABC) Scale']")).toBeVisible();
    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    await expect(page.locator("//a[text()='Activities-specific Balance Confidence Scale']/../..//i[@class='vertdoc-menu-icon fa fa-check']")).toBeVisible();
    console.log('✓ Version 1 saved successfully');

    // Open Document Viewer
    await page.click("//a[text()='Activities-specific Balance Confidence Scale']/../..//span/i[@class='vertdoc-menu-icon fa fa-search']");
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page1Promise = page.waitForEvent('popup');
    const page1 = await page1Promise;
    await page1.waitForLoadState('load');
    await page1.waitForTimeout(3000);
    
    await expect(page1.locator(`//h4[contains(@class,'border-bottom') and contains(normalize-space(.),'Activities-specific Balance Confidence')]`).first()).toBeVisible();
    await expect(page1.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`)).toBeVisible();
    await expect(page1.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`)).toBeVisible();
    console.log('✓ Version 1 - Document saved with no fields (as expected)');

    
    await page1.close();
    console.log('✓ Version 1 Document Viewer closed');

    // Reopen document
    await page.click("//a[text()='Activities-specific Balance Confidence Scale']");
    await expect(page.locator("//div[@class='document_ABCTest editor-inline']/h3[text()='Activities-specific Balance Confidence (ABC) Scale']")).toBeVisible();
    await page.waitForTimeout(2000);
    console.log('✓ Document reopened');

    // Add Version 2 data
    await page.locator("//input[@id='walkAroundHouse']").fill("50");
    console.log('✓ Entered 50 for Walk around the house');
    
    await page.locator("//input[@id='walkUpDownStairs']").fill("45");
    console.log('✓ Entered 45 for Walk up or down stairs');

    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    await expect(page.locator("//a[text()='Activities-specific Balance Confidence Scale']/../..//i[@class='vertdoc-menu-icon fa fa-check']")).toBeVisible();
    console.log('✓ Version 2 saved successfully');
    await page.click("//a[text()='Activities-specific Balance Confidence Scale']/../..//span/i[@class='vertdoc-menu-icon fa fa-search']");
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page2Promise = page.waitForEvent('popup');
    const page2 = await page2Promise;
    await page2.waitForLoadState('load');
    await page2.waitForTimeout(3000);
    
    // Verify Version 2 contains all data
    await expect(page2.locator(`//h3[text()='Current Version']/..//div[@class='apply-background active']`)).toBeVisible();
    await expect(page2.locator(`//h3[text()='Older Versions']`)).toBeVisible();
    
    await expect(page2.locator(`//h4[contains(@class,'border-bottom') and contains(normalize-space(.),'Activities-specific Balance Confidence')]`).first()).toBeVisible({ timeout: 5000 });
    await expect(page2.locator(`//strong[text()='Patient Name']/../..//span[contains(text(),'${patientFullName}')]`)).toBeVisible();
    await expect(page2.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`)).toBeVisible();
    await expect(page2.locator(`//div[contains(text(),'1. Walk around the house?')]/../div[contains(text(),'50')]`)).toBeVisible();
    await expect(page2.locator(`//div[contains(text(),'2. Walk up or down stairs?')]/../div[contains(text(),'45')]`)).toBeVisible();

    // open Version 1 from Version 2 viewer
    await page2.click("//h3[text()='Older Versions']/..//div/a");
    await expect(page2.locator(`//h4[contains(@class,'border-bottom') and contains(normalize-space(.),'Activities-specific Balance Confidence')]`).first()).toBeVisible();
    await expect(page2.locator(`//strong[text()='Patient Name']/../span[contains(text(),'${patientFullName}')]`)).toBeVisible();
    await expect(page2.locator(`//strong[text()='Primary Therapist']/../..//span[contains(text(),'${primaryTherapist}')]`)).toBeVisible();
    await expect(page2.locator(`//div[contains(text(),'1. Walk around the house?')]/../div[contains(text(),'50')]`)).not.toBeVisible();

    await page2.close();
    console.log('✓ Version 1 Document Viewer closed');
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('✓ Patient deleted successfully');
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY!');

  });
});




