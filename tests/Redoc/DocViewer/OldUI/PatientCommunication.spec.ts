import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { PatientCommunicationDocViewer } from '../../../../pages/Redoc/DocViewer/OldDocViewer/PatientCommunicationDocViewer';
import { PatientCommunication } from '../../../../pages/Redoc/Documents/PatientCommunication';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';


test('PatientCommunicationDocument Testing', async ({ page }) => {

    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const patientDelete = new PatientDelete(page);
    const patientCommunicationDocument = new PatientCommunication(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Patient Communication Log';

    await page.goto(devConfig.redoc.baseURL)
    await page.waitForTimeout(3000);
    await calendarHome.navAddPatient();
    await addPatient.patientCreation(patientFName, patientLName);
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDashboard.navStartVisit();
    await startVisit.startVisit(patientFullName, primaryTherapist);
    await documentBase.navDocumentWorkflowPage(docName);
    await patientCommunicationDocument.communicationType.selectOption('Incoming Call');
    await documentBase.saveDocument(docName);
    await documentBase.navDocViewerPage(docName);

    const [page1] = await Promise.all([page.context().waitForEvent('page')]);
    const patientCommunicationDocViewer = new PatientCommunicationDocViewer(page1);
    await patientCommunicationDocViewer.patientCommunicationVersion1Detail(patientFullName, primaryTherapist);
    await page1.close();

    await patientCommunicationDocument.patientCommunicationNotes().fill('PatientCommunicationNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(3000);
    await documentBase.navDocViewerPage(docName);

    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const patientCommunicationDocViewer2 = new PatientCommunicationDocViewer(page2);
    await patientCommunicationDocViewer2.patientCommunicationVersion2Detail(patientFullName, primaryTherapist);
    await patientCommunicationDocViewer2.navigateToVersion1();
    await page.waitForTimeout(2000);
    await patientCommunicationDocViewer2.patientCommunicationVersion1Detail(patientFullName, primaryTherapist);
    await page2.close();


    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
