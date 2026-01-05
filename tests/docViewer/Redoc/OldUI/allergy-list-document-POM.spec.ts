// spec: specs/Medical History & Documentation/allergy-list.md
// seed: tests/seed.spec.ts
// REFACTORED VERSION - Using Page Object Model with GenericOldUIDocumentPage

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import { GenericOldUIDocumentPage } from '../../../../pages/docViewer/documents/GenericOldUIDocumentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';
import devConfig from '../../../../config/dev.config';

test.describe('Allergy List Document - Enhanced Workflow with Document Versioning @oldDoc @POM', () => {
  
  test('Complete Document Lifecycle with Version Verification - POM Version', async ({ page }) => {
    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const allergyName = 'soybean extract';
    const docName = 'Allergy List';

    test.setTimeout(240000); // 4 minutes

    // Initialize page objects
    const redoc = new Redoc(page);
    const doc = new GenericOldUIDocumentPage(page, docName);

    console.log('=== PART 1: Initial Setup and Document Creation (Version 1) ===');
    
    // Launch XFIT application and create patient
    await page.goto(devConfig.redoc.baseURL);
    await page.waitForTimeout(3000);
    await redoc.patientCreation(patientFName, patientLName);
    await redoc.navPatientDashboard(patientFName, patientLName);
    // Start a Visit
    await redoc.startVisit(primaryTherapist);

    // Navigate to and save document (Version 1 - empty)
    await page.waitForTimeout(3000);
    await doc.openDocument(docName);
    await doc.saveDocument();

    // Open Document Viewer for Version 1
    const viewerPage1 = await doc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, docName, true); // true = Old UI
    
    await viewer1.waitForViewerToLoad();
    await viewer1.verifyPatientInfo(patientFullName, primaryTherapist);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();

    // Reopen document and add Version 2 data
    await doc.openDocument(docName);
    
    // Add allergy manually using direct page interactions
    await page.locator('#allergyDescription_0').getByRole('textbox').click();
    await page.locator('#allergyDescription_0').getByRole('textbox').fill(allergyName.substring(0, allergyName.length - 2));
    await page.waitForTimeout(1000);
    await page.locator(`//div[@class='suggest-item']/span[text()='${allergyName}']`).click();
    console.log(`✓ Added allergy: ${allergyName}`);
    
    await doc.saveDocument();

    // Open Document Viewer for Version 2
    const viewerPage2 = await doc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, docName, true); // true = Old UI
    
    await viewer2.waitForViewerToLoad();
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    
    // Verify allergy is visible (Old UI uses specific locator)
    await expect(
      viewerPage2.locator(`//span[contains(@id,'AllergyDescription') and text()='${allergyName}']`)
    ).toBeVisible();
    console.log('✓ Version 2 - All data verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    
    // Verify allergy is NOT visible in Version 1 (using last() for Old UI)
    await expect(
      viewerPage2.locator(`(//span[contains(@id,'AllergyDescription') and text()='${allergyName}'])[last()]`)
    ).not.toBeVisible();
    console.log('✓ Version 1 - Verified no allergy data (as expected)');

    await viewer2.close();
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY - POM VERSION (Generic OldUI)!');
  });
});
