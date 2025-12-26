// spec: specs/InProgress/patient-communication.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import devConfig from '../../../../config/dev.config';

test.describe('Patient Communication Document - Mandatory Fields Smoke Test @oldDoc', () => {
  
  test('Save mandatory fields and verify in Document Viewer', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';

    test.setTimeout(180000);
    const redoc = new Redoc(page);
    // 1-3. Launch the XFIT application and navigate (already authenticated via storageState)
    await page.goto(devConfig.baseURL);
    await page.waitForTimeout(3000);

    await redoc.patientCreation(patientFName, patientLName);
    await redoc.startVisit(primaryTherapist);
    try {
      await page.click("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']", { timeout: 2000 });
    } catch (e) {
      console.log("Collapse arrow not found, skipping click.");
    }

    await page.waitForTimeout(3000);
    const linkFound = await page.evaluate(() => {
      const docLink = Array.from(document.querySelectorAll('a')).find(el => 
        el.textContent.trim() === 'Patient Communication Log'
      );
      if (docLink) {
        docLink.click();
        return true;
      }
      return false;
    });
    console.log('Document link found and clicked:', linkFound);
    await page.waitForTimeout(2000);

    // Patient Communication document loads
    const iframe = page.frameLocator('iframe').first();
    await expect(iframe.locator("//div[@id='tblDocumentTitle']/h2[text()='Patient Communication Log']")).toBeVisible();
   
    // Fill mandatory fields (to be identified during test execution/analysis)
    await iframe.locator("//td[text()='Communication Type: ']/..//select[contains(@name,'CallType')]").selectOption('Incoming Call');
    // Attempting save with mandatory fields filled
    console.log('Clicking Save button...');
    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    
    const checkIcon = page.locator(`//a[text()='Patient Communication Log']/../..//i[@class="vertdoc-menu-icon fa fa-check"]`);
    await expect(checkIcon).toBeVisible({ timeout: 15000 });
    console.log('✓ Document saved successfully');

    const searchIcon = page.locator(`//a[text()='Patient Communication Log']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`);
    await searchIcon.click();
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page1Promise = page.waitForEvent('popup');
    const page1 = await page1Promise;
    await page1.waitForLoadState('load');
    await page1.waitForTimeout(3000);
    
    await expect(page1.locator("//h2[@id='ctl02_headerDocumentName' and text()='Patient Communication Log Details']")).toBeVisible();
    await expect(page1.locator("//b[text()='Communication Type:']/../..//span[text()='Incoming Call']")).toBeVisible();
    await expect(page1.locator("//span[text()='Patient Name:']/../..//span[text()='" + patientFullName + "']")).toBeVisible();

    console.log('✓ Version 1 - Document saved with no fields (as expected)');

    
    await page1.close();
    console.log('✓ Version 1 Document Viewer closed');

    // Reopen document
    const linkFound2 = await page.evaluate(() => {
      const docLink = Array.from(document.querySelectorAll('a')).find(el => el.textContent === 'Patient Communication Log');
      if (docLink) {
        docLink.click();
        return true;
      }
      return false;
    });
    await page.waitForTimeout(2000);
    console.log('✓ Document reopened');

    // Add Version 2 data - for this document we don't need to fill fields as it's a questionnaire
    //await page.locator('#iFrameResizer0').contentFrame().locator('#ctl09_ctl00_cgNotes_txtCommLog').click();
    await page.locator('#iFrameResizer0').contentFrame().locator('#ctl09_ctl00_cgNotes_txtCommLog').fill('Additional notes');

    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    await expect(page.locator("//a[text()='Patient Communication Log']/../..//i[contains(@class,'fa-check')]")).toBeVisible();
    console.log('✓ Version 2 saved successfully');
    
    await page.locator(`xpath=//a[text()='Patient Communication Log']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`).click();
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page2Promise = page.waitForEvent('popup');
    const page2 = await page2Promise;
    await page2.waitForLoadState('load');
    await page2.waitForTimeout(3000);
    
    // Verify Version 2 contains all data
    await expect(page2.locator(`//a[@class='active' and text()='Current']`)).toBeVisible();
    await expect(page2.locator(`//a[@id='OldVersionTab' and text()='Previous Versions']`)).toBeVisible();
    
    await expect(page2.locator("//h2[@id='ctl02_headerDocumentName' and text()='Patient Communication Log Details']")).toBeVisible({ timeout: 5000 });
    await expect(page2.locator("//span[text()='Patient Name:']/../..//span[text()='" + patientFullName + "']")).toBeVisible();
    await expect(page2.locator("//*[contains(text(),'Additional notes')]")).toBeVisible();
    console.log('✓ Version 2 - All data verified successfully');

    // open Version 1 from Version 2 viewer
    await page2.click("//a[@id='OldVersionTab' and text()='Previous Versions']");
    await page2.waitForTimeout(2000);
    await page2.selectOption('#ddlChangeTrail', { index: 1 });
    await page2.waitForTimeout(2000);
    await expect(page2.locator("(//h2[@id='ctl02_headerDocumentName' and text()='Patient Communication Log Details'])[last()]")).toBeVisible();
    await expect(page2.locator("(//span[text()='Patient Name:']/../..//span[text()='" + patientFullName + "'])[last()]")).toBeVisible();
    await expect(page2.locator("//*[contains(text(),'Additional notes')]")).not.toBeVisible();
    console.log('✓ Version 1 - Verified (as expected)');

    await page2.close();
    console.log('✓ Version 2 Document Viewer closed');
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('✓ Patient deleted successfully');
    console.log('\n✅ TEST COMPLETED SUCCESSFULLY!');
  });
});
