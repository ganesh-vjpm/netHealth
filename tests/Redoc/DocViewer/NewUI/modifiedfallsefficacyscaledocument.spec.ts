import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { ModifiedFallsEfficacyScaleDocViewer } from '../../../../pages/Redoc/DocViewer/NewDocViewer/ModifiedFallsEfficacyScaleDocViewer';
import { ModifiedFallsEfficacyScaleDocument } from '../../../../pages/Redoc/Documents/ModifiedFallsEfficacyScaleDocument';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';

test('ModifiedFallsEfficacyScaleDocument Testing', async ({ page }) => {
    // Initialize Page Objects
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const modifiedFallsEfficacyScaleDocument = new ModifiedFallsEfficacyScaleDocument(page);
    const patientDelete = new PatientDelete(page);

    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Modified Falls Efficacy Scale';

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
    const modifiedFallsEfficacyScaleDocViewer = new ModifiedFallsEfficacyScaleDocViewer(page1);
    await modifiedFallsEfficacyScaleDocViewer.verifyOlderVersion(patientFullName, primaryTherapist);
    await page1.close();
    await modifiedFallsEfficacyScaleDocument.notesTextarea.fill('modifiedFallsEfficacyScaleDocumentNotes');
    await documentBase.saveDocument(docName);
    await page.waitForTimeout(5000);
    await documentBase.navDocViewerPage(docName);
    const [page2] = await Promise.all([page.context().waitForEvent('page')]);
    const modifiedFallsEfficacyScaleDocViewer1 = new ModifiedFallsEfficacyScaleDocViewer(page2);
    await modifiedFallsEfficacyScaleDocViewer1.verifyCurrentVersion(patientFullName, primaryTherapist);
    await modifiedFallsEfficacyScaleDocViewer1.openOlderVersion();
    await modifiedFallsEfficacyScaleDocViewer1.verifyOlderVersion(patientFullName, primaryTherapist);
    await page2.close();
    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
