import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { DizzinessHandicapInventoryDocViewer } from '../../../../pages/Redoc/DocViewer/OldDocViewer/DizzinessHandicapInventoryDocViewer';
import { DizzinessHandicapInventory } from '../../../../pages/Redoc/Documents/DizzinessHandicapInventory';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';


test('DizzinessHandicapInventoryDocument Testing', async ({ page }) => {

    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const patientDelete = new PatientDelete(page);
    const dizzinessHandicapInventoryDocument = new DizzinessHandicapInventory(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Dizziness Handicap Inventory';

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
    const dizzinessHandicapInventoryDocViewer = new DizzinessHandicapInventoryDocViewer(page1);
    await dizzinessHandicapInventoryDocViewer.dizzinessHandicapInventoryVersion1Detail(patientFullName, primaryTherapist);
    await page1.close();

    await dizzinessHandicapInventoryDocument.dizzinessHandicapInventoryNotes().fill('DizzinessHandicapInventoryNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(3000);
    await documentBase.navDocViewerPage(docName);

    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const dizzinessHandicapInventoryDocViewer2 = new DizzinessHandicapInventoryDocViewer(page2);
    await dizzinessHandicapInventoryDocViewer2.dizzinessHandicapInventoryVersion2Detail(patientFullName, primaryTherapist);
    await dizzinessHandicapInventoryDocViewer2.navigateToVersion1();
    await page.waitForTimeout(2000);
    await dizzinessHandicapInventoryDocViewer2.dizzinessHandicapInventoryVersion1Detail(patientFullName, primaryTherapist);
    await page2.close();


    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
