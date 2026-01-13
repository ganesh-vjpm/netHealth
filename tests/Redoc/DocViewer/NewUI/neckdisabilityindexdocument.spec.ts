import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { NeckDisabilityIndexDocViewer } from '../../../../pages/Redoc/DocViewer/NewDocViewer/NeckDisabilityIndexDocViewer';
import { NeckDisabilityIndexDocument } from '../../../../pages/Redoc/Documents/NeckDisabilityIndexDocument';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';

test('NeckDisabilityIndexDocument Testing', async ({ page }) => {
    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const neckDisabilityIndexDocument = new NeckDisabilityIndexDocument(page);
    const patientDelete = new PatientDelete(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Neck Disability Index';

    await page.goto(devConfig.redoc.baseURL)
    await page.waitForTimeout(3000);
    await calendarHome.navAddPatient();
    await addPatient.patientCreation(patientFName, patientLName);
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDashboard.navStartVisit();
    await startVisit.startVisit(patientFullName, primaryTherapist);
    await documentBase.navDocumentWorkflowPage(docName);
    await page.waitForTimeout(3000);
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(2000);
    await documentBase.navDocViewerPage(docName);
    const [page1] = await Promise.all([page.context().waitForEvent('page')]);
    const neckDisabilityIndexDocViewer = new NeckDisabilityIndexDocViewer(page1);
    await neckDisabilityIndexDocViewer.verifyOlderVersion(patientFullName, primaryTherapist);
    await page1.close();
    await neckDisabilityIndexDocument.notesTextarea.fill('neckDisabilityIndexDocumentNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(5000);
    await documentBase.navDocViewerPage(docName);
    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const neckDisabilityIndexDocViewer1 = new NeckDisabilityIndexDocViewer(page2);
    await neckDisabilityIndexDocViewer1.verifyCurrentVersion(patientFullName, primaryTherapist);
    await neckDisabilityIndexDocViewer1.openOlderVersion();
    await neckDisabilityIndexDocViewer1.verifyOlderVersion(patientFullName, primaryTherapist);
    await page2.close();
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
