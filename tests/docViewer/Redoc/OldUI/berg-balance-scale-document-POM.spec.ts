// spec: specs/Clinical Assessment Documents/berg-balance-test.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import devConfig from '../../../../config/dev.config';
import { GenericOldUIDocumentPage } from '../../../../pages/docViewer/documents/GenericOldUIDocumentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';

test.describe('Berg Balance Scale Document - Enhanced Workflow with Document Versioning @oldDoc', () => {
  
  test('Complete Document Lifecycle with Version Verification', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Berg Balance Scale';

    test.setTimeout(240000); // 4 minutes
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

    // Navigate to document
    await page.waitForTimeout(3000);
    await doc.openDocument(docName);

    // Save Version 1 (no data)
    await doc.saveDocument();

    // Open Document Viewer for Version 1
    const viewerPage1 = await doc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, docName, true); // true = Old UI
    
    await viewer1.waitForViewerToLoad();
    await viewer1.verifyPatientInfo(patientFullName, primaryTherapist);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();
    console.log('✓ Version 1 Document Viewer closed');

    // Reopen document for Version 2
    await doc.openDocument(docName);

    // Add Version 2 data
    await page.locator('#documentEditorContent #notes').fill('Berg balance notes');
    console.log('✓ Entered Berg balance notes');

    // Save Version 2
    await doc.saveDocument();
    
    // Open Document Viewer for Version 2
    const viewerPage2 = await doc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, docName, true); // true = Old UI
    
    await viewer2.waitForViewerToLoad();
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    
    // Verify Version 2 contains all data
    await expect(viewerPage2.locator("//*[contains(text(),'Berg balance notes')]")).toBeVisible();
    console.log('✓ Version 2 - All data verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    
    // Verify notes are NOT visible in Version 1 (using last() for Old UI)
    await expect(viewerPage2.locator("//*[contains(text(),'Berg balance notes')]")).not.toBeVisible();
    console.log('✓ Version 1 - Verified no data (as expected)');

    await viewer2.close();
    console.log('✓ Version 2 Document Viewer closed');
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('✓ Patient deleted successfully');
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY!');
  });
});
