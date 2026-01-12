import { test, expect } from '@playwright/test';
import devConfig from '../../../../config/dev.config';
import { CalendarHome } from '../../../../pages/Redoc/CalendarHome';
import { AddPatient } from '../../../../pages/Redoc/AddPatient';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Search } from '../../../../pages/Redoc/Search';
import { PatientDashboard } from '../../../../pages/Redoc/PatientDashboard';
import { StartVisit } from '../../../../pages/Redoc/StartVisit';
import { DocumentBase } from '../../../../pages/Redoc/DocumentBase';
import { AllergyListDocViewer } from '../../../../pages/Redoc/DocViewer/OldDocViewer/AllergyListDocViewer';
import { AllergyList } from '../../../../pages/Redoc/Documents/AllergyList';
import { PatientDelete } from '../../../../pages/Redoc/PatientDelete';


test('Document Testing', async ({ page }) => {

  // Initialize Page Objects
  const calendarHome = new CalendarHome(page);
  const addPatient = new AddPatient(page);
  const search = new Search(page);
  const patientDashboard = new PatientDashboard(page);
  const startVisit = new StartVisit(page);
  const documentBase = new DocumentBase(page);
  const patientDelete = new PatientDelete(page);
  const allergyListDocument = new AllergyList(page);

  // Test data generation
  const patientFName = RandomUtils.generateFirstName();
  const patientLName = RandomUtils.generateLastName();
  const patientFullName = `${patientLName}, ${patientFName}`;
  const primaryTherapist = '1Provider, 1Test';
  const docName = 'Allergy List';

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
  const allergyListDocViewer = new AllergyListDocViewer(page1);
  await allergyListDocViewer.allergyListVersion1Detail(patientFullName, primaryTherapist);
  await page1.close();

  await allergyListDocument.allergyListNotes().fill('Automation Test Notes for Allergy List Document');
  await documentBase.saveDocument(docName);
  await page.waitForTimeout(3000);
  await documentBase.navDocViewerPage(docName);

  const [page2] = await Promise.all([page.context().waitForEvent('page')]);
  const allergyListDocViewer2 = new AllergyListDocViewer(page2);
  await allergyListDocViewer2.allergyListVersion2Detail(patientFullName, primaryTherapist);
  await allergyListDocViewer2.navigateToVersion1();
  await page.waitForTimeout(2000);
  await allergyListDocViewer2.allergyListVersion1Detail(patientFullName, primaryTherapist);
  await page2.close();


  await calendarHome.navSearch();
  await search.patientdashboardnavigation(patientLName, patientFName);
  await patientDelete.deletePatient();
});