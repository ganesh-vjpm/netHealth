import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { AdultLanguageEvaluationDocViewer } from '../../../../pages/Redoc/DocViewer/NewDocViewer/AdultLanguageEvaluationDocViewer';
import { AdultLanguageEvaluation } from '../../../../pages/Redoc/Documents/AdultLanguageEvaluation';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';

test('AdultLanguageEvaluationDocument Testing', async ({ page }) => {
    const calendarHome = new CalendarHome(page);
    const addPatient = new AddPatient(page);
    const search = new Search(page);
    const patientDashboard = new PatientDashboard(page);
    const startVisit = new StartVisit(page);
    const documentBase = new DocumentBase(page);
    const adultLanguageEvaluationDocument = new AdultLanguageEvaluation(page);
    const patientDelete = new PatientDelete(page);

    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = `${patientLName}, ${patientFName}`;
    const primaryTherapist = '1Provider, 1Test';
    const docName = 'Adult Language Evaluation';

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

    const [page1] = await Promise.all([
        page.context().waitForEvent('page'),
        documentBase.navDocViewerPage(docName)
    ]);
    const adultLanguageEvaluationDocViewer = new AdultLanguageEvaluationDocViewer(page1);
    await adultLanguageEvaluationDocViewer.verifyOlderVersion(patientFullName, primaryTherapist);
    await page1.close();
    await adultLanguageEvaluationDocument.notesTextarea.fill('adultLanguageEvaluationNotes');

    await documentBase.saveDocument(docName);
    await page.waitForTimeout(5000);

    const [page2] = await Promise.all([
        page.context().waitForEvent('page'),
        documentBase.navDocViewerPage(docName)
    ]);
    const adultLanguageEvaluationDocViewer1 = new AdultLanguageEvaluationDocViewer(page2);
    await adultLanguageEvaluationDocViewer1.verifyCurrentVersion(patientFullName, primaryTherapist);
    await adultLanguageEvaluationDocViewer1.openOlderVersion();
    await adultLanguageEvaluationDocViewer1.verifyOlderVersion(patientFullName, primaryTherapist);
    await page2.close();

    await calendarHome.navSearch();
    await search.patientdashboardnavigation(patientLName, patientFName);
    await patientDelete.deletePatient();
});
 