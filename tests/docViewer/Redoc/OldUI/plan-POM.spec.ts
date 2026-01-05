// spec: specs/InProgress/plan.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import devConfig from '../../../../config/dev.config';
import { GenericOldUIDocumentPage } from '../../../../pages/docViewer/documents/GenericOldUIDocumentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';

test.describe('Plan Document - Enhanced Workflow with Document Versioning @oldDoc @POM', () => {
  
  test('Complete Document Lifecycle with Version Verification - POM Version', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';

    test.setTimeout(240000); // 4 minutes
    const redoc = new Redoc(page);
    const planDoc = new GenericOldUIDocumentPage(page, 'Plan');

    console.log('=== PART 1: Initial Setup and Document Creation (Version 1) ===');
    
    // Launch XFIT application and create patient
    await page.goto(devConfig.redoc.baseURL);
    await page.waitForTimeout(3000);
    await redoc.patientCreation(patientFName, patientLName);
    await redoc.navPatientDashboard(patientFName, patientLName);

    // Start a Visit
    await redoc.startVisit(primaryTherapist);

    // Navigate to document
    await page.waitForTimeout(3000);
    await planDoc.openDocument('Plan');
    await expect(page.locator("//div[contains(@class,'document-Plan')]/h3[text()='Plan']")).toBeVisible();

    // Save Version 1 (no data)
    await planDoc.saveDocument();
    console.log('✓ Version 1 saved successfully');

    // Open Document Viewer for Version 1
    const viewerPage1 = await planDoc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, 'Plan', true); // true = Old UI
    
    await viewer1.waitForViewerToLoad();
    await viewer1.verifyPatientInfo(patientFullName, primaryTherapist);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();

    // Reopen document for Version 2
    await planDoc.openDocument('Plan');

    // Add Version 2 data
    await page.fill('#doc-editor-notes', 'entered notes for plan document');

    // Save Version 2
    await planDoc.saveDocument();
    console.log('✓ Version 2 saved successfully');
    
    // Open Document Viewer for Version 2
    const viewerPage2 = await planDoc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, 'Plan', true); // true = Old UI
    
    await viewer2.waitForViewerToLoad();
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await expect(viewerPage2.locator("//*[contains(text(),'entered notes for plan document')]")).toBeVisible();
    console.log('✓ Version 2 - All data verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await expect(viewerPage2.locator("(//*/text()[contains(.,'entered notes for plan document')])[last()]")).not.toBeVisible();
    console.log('✓ Version 1 - Verified no notes data (as expected)');

    await viewer2.close();
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('✓ Patient deleted successfully');
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY!');
  });
});

