import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { OswestryDisabilityIndexDocViewer } from '../../../../pages/Redoc/DocViewer/OldDocViewer/OswestryDisabilityIndexDocViewer';
import { OswestryDisabilityIndex } from '../../../../pages/Redoc/Documents/OswestryDisabilityIndex';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';


test('OswestryDisabilityIndexDocument Testing', async ({ page }) => {

    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const patientDelete = new PatientDelete(page);
    const oswestryDisabilityIndexDocument = new OswestryDisabilityIndex(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Oswestry Disability Index';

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
    const oswestryDisabilityIndexDocViewer = new OswestryDisabilityIndexDocViewer(page1);
    await oswestryDisabilityIndexDocViewer.oswestryDisabilityIndexVersion1Detail(patientFullName, primaryTherapist);
    await page1.close();

    await oswestryDisabilityIndexDocument.oswestryDisabilityIndexNotes().fill('OswestryDisabilityIndexNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(3000);
    await documentBase.navDocViewerPage(docName);

    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const oswestryDisabilityIndexDocViewer2 = new OswestryDisabilityIndexDocViewer(page2);
    await oswestryDisabilityIndexDocViewer2.oswestryDisabilityIndexVersion2Detail(patientFullName, primaryTherapist);
    await oswestryDisabilityIndexDocViewer2.navigateToVersion1();
    await page.waitForTimeout(2000);
    await oswestryDisabilityIndexDocViewer2.oswestryDisabilityIndexVersion1Detail(patientFullName, primaryTherapist);
    await page2.close();


    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
