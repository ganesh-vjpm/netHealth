import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { SwallowingDocViewer } from '../../../../pages/Redoc/DocViewer/OldDocViewer/SwallowingDocViewer';
import { Swallowing } from '../../../../pages/Redoc/Documents/Swallowing';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';


test('SwallowingDocument Testing', async ({ page }) => {

    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const patientDelete = new PatientDelete(page);
    const swallowingDocument = new Swallowing(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Swallowing';

    await page.goto(devConfig.redoc.baseURL)
    await page.waitForTimeout(3000);
    await calendarHome.navAddPatient();
    await addPatient.patientCreation(patientFName, patientLName);
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDashboard.navStartVisit();
    await startVisit.startVisit(patientFullName, primaryTherapist);
    await documentBase.navDocumentWorkflowPage(docName);
    await documentBase.saveDocument(docName);
    await documentBase.navDocViewerPage(docName);

    const [page1] = await Promise.all([page.context().waitForEvent('page')]);
    const swallowingDocViewer = new SwallowingDocViewer(page1);
    await swallowingDocViewer.swallowingVersion1Detail(patientFullName, primaryTherapist);
    await page1.close();

    await swallowingDocument.swallowingNotes().fill('SwallowingNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(3000);
    await documentBase.navDocViewerPage(docName);

    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const swallowingDocViewer2 = new SwallowingDocViewer(page2);
    await swallowingDocViewer2.swallowingVersion2Detail(patientFullName, primaryTherapist);
    await swallowingDocViewer2.navigateToVersion1();
    await page.waitForTimeout(2000);
    await swallowingDocViewer2.swallowingVersion1Detail(patientFullName, primaryTherapist);
    await page2.close();


    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
