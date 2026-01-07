// spec: specs/InProgress/elbow-forearm.md
// seed: tests/seed.spec.ts
// REFACTORED VERSION - Using Page Object Model

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';
import devConfig from '../../../../config/dev.config';
import { GenericNewUIDocumentPage } from '../../../../pages/docViewer/documents/GenericNewUIDocumentPage';

test.describe('Elbow Forearm Document - Enhanced Workflow with Document Versioning @Redoc @DocViewer @POM', () => {
  
  test('Complete Document Lifecycle with Version Verification - POM Version', async ({ page }) => {
    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';

    test.setTimeout(240000); // 4 minutes

    // Initialize page objects
    const redoc = new Redoc(page);
    const elbowForearmDoc = new GenericNewUIDocumentPage(page, 'Elbow/Forearm');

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
    await elbowForearmDoc.openDocument('Elbow/Forearm');
    await elbowForearmDoc.saveDocument();

    // Open Document Viewer for Version 1
    const viewerPage1 = await elbowForearmDoc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, 'Elbow/Forearm', false);
    
    await viewer1.waitForViewerToLoad();
    await viewer1.verifyPatientInfo(patientFullName, primaryTherapist);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();

    // Reopen document and add Version 2 data
    await elbowForearmDoc.openDocument('Elbow/Forearm');
    await elbowForearmDoc.fillNotes("Test");
    await elbowForearmDoc.saveDocument();

    // Open Document Viewer for Version 2
    const viewerPage2 = await elbowForearmDoc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, 'Elbow/Forearm', false);
    
    await viewer2.waitForViewerToLoad();
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await viewer2.verifyFieldVisible('Notes', 'Test');
    console.log('✓ Version 2 - All data verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await viewer2.verifyFieldNotVisible('Notes', 'Test');
    console.log('✓ Version 1 - Verified no notes data (as expected)');

    await viewer2.close();
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY - POM VERSION!');
  });
});
