import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { ActivitiesBalanceConfidenceDocViewer } from '../../../../pages/Redoc/DocViewer/NewDocViewer/ActivitiesBalanceConfidenceDocViewer';
import { ActivitiesBalanceConfidence } from '../../../../pages/Redoc/Documents/ActivitiesBalanceConfidence';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';

test('ActivitiesBalanceConfidenceDocument Testing', async ({ page }) => {
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const activitiesBalanceConfidenceDocument = new ActivitiesBalanceConfidence(page);
    const patientDelete = new PatientDelete(page);

    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Activities-specific Balance Confidence Scale';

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
    const activitiesBalanceConfidenceDocViewer = new ActivitiesBalanceConfidenceDocViewer(page1);
    await activitiesBalanceConfidenceDocViewer.verifyOlderVersion(patientFullName, primaryTherapist);
    await page1.close();
    await activitiesBalanceConfidenceDocument.notesTextarea.fill('activitiesBalanceConfidenceNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(5000);
    await documentBase.navDocViewerPage(docName);
    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const activitiesBalanceConfidenceDocViewer1 = new ActivitiesBalanceConfidenceDocViewer(page2);
    await activitiesBalanceConfidenceDocViewer1.verifyCurrentVersion(patientFullName, primaryTherapist);
    await activitiesBalanceConfidenceDocViewer1.openOlderVersion();
    await activitiesBalanceConfidenceDocViewer1.verifyOlderVersion(patientFullName, primaryTherapist);
    await page2.close();
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});