// spec: Physical Therapy Treatment Note Document - Woundcare OldUI
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { WoundCare } from '../../../../pages/wc';
import devConfig from '../../../../config/dev.config';
import { GenericOldUIDocumentPage } from '../../../../pages/docViewer/documents/GenericOldUIDocumentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';

// Use WoundCare authentication instead of Redoc
test.use({ storageState: 'auth/wc-admin-auth.json' });

test.describe('Physical Therapy Treatment Note Document - Enhanced Workflow with Document Versioning @oldDoc @POM @woundcare', () => {
  
  test('Complete Document Lifecycle with Version Verification - Physical Therapy Treatment Note POM Version', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const Physician = '1Phy, 1Demo';
    const docName = 'Physical Therapy Treatment Note';

    test.setTimeout(240000); // 4 minutes
    
    // Initialize page objects
    const wc = new WoundCare(page);
    const doc = new GenericOldUIDocumentPage(page, docName);
    
    // Launch XFIT application and create patient
    await page.goto(devConfig.wc.baseURL);
    await page.waitForTimeout(3000);
    await wc.patientCreation(patientFName, patientLName);
    await wc.navPatientDashboard(patientFName, patientLName);

    // Start a Visit
    await wc.startVisit(Physician);
    
    // Navigate to and save document (Version 1 - empty)
    await page.waitForTimeout(3000);
    await page.locator("//h5[text()='Additional Documents']").click();
    await doc.openDocument(docName);
    await doc.saveDocument();

    // Open Document Viewer for Version 1
    const viewerPage1 = await doc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, docName, true); // true = Old UI
    await viewer1.verifyPatientInfo(patientFullName, Physician);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();
    await page.waitForTimeout(3000);
    
    // Reopen document and add Version 2 data - Add ONE field only
    await doc.openDocument(docName);
    await page.waitForTimeout(5000);
    
    // Add Physical Therapy Treatment Note field (single field for Version 2)
    await page.locator("//h4[text()='Treatment Summary']/..//p").fill('Gait training completed, therapeutic exercises performed, patient progressing well');
    await doc.saveDocument();
    console.log('✓ Version 2 saved successfully with partial data');
    
    // Open Document Viewer for Version 2
    const viewerPage2 = await doc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, docName, true); // true = Old UI
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, Physician);
    
    // Verify Version 2 contains the physical therapy treatment note
   await expect(viewerPage2.locator("//h2[text()='Treatment Summary']/..//p[text()='Gait training completed, therapeutic exercises performed, patient progressing well']")).toBeVisible();
    console.log('✓ Version 2 - Physical Therapy Treatment Note verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, Physician);
    
    // Verify physical therapy treatment note is NOT visible in Version 1 (using last() for Old UI)
    await expect(viewerPage2.locator("//h2[text()='Treatment Summary']/..//p[text()='Gait training completed, therapeutic exercises performed, patient progressing well']")).not.toBeVisible();
    console.log('✓ Version 1 - Verified no data (as expected)');
    await viewer2.close();
    
    // Delete patient and verify
    await wc.deletePatient(patientFName, patientLName);
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY - POM VERSION (Generic OldUI)!');
  });
});
