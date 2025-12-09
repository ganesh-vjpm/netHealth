// spec: specs/InProgress/pediatric-articulation-and-phonology.md

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../utils/randomUtils';
import { Redoc } from '../../../pages/redoc';
import devConfig from '../../../config/dev.config';

test.describe('Pediatric Articulation And Phonology Document - Mandatory Fields Smoke Test @newDoc', () => {
  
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
        el.textContent.trim() === 'Pediatric Articulation and Phonology'
      );
      if (docLink) {
        docLink.click();
        return true;
      }
      return false;
    });
    console.log('Document link found and clicked:', linkFound);
    await page.waitForTimeout(2000);

    // Pediatric Articulation and Phonology document loads
    await expect(page.locator("//div[contains(@class,'editor-inline')]/h3[text()='Pediatric Articulation and Phonology']")).toBeVisible();
   
    // Fill mandatory fields (to be identified during test execution/analysis)
    // No mandatory fields identified - attempting save with empty document
    
    console.log('Clicking Save button...');
    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    
    const checkIcon = page.locator(`xpath=//a[text()='Pediatric Articulation and Phonology']/../..//i[@class="vertdoc-menu-icon fa fa-check"]`);
    await expect(checkIcon).toBeVisible({ timeout: 15000 });
    console.log('✓ Document saved successfully');

    const searchIcon = page.locator(`xpath=//a[text()='Pediatric Articulation and Phonology']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`);
    await searchIcon.click();
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page1Promise = page.waitForEvent('popup');
    const page1 = await page1Promise;
    await page1.waitForLoadState('load');
    await page1.waitForTimeout(3000);
    
    await expect(page1.locator("//h4[contains(@class,'border-bottom') and normalize-space(.)='Pediatric Articulation and Phonology Details']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Patient Name']/../span[text()='" + patientFullName + "']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Primary Therapist']/../span[text()='" + primaryTherapist + "']")).toBeVisible();
  
    console.log('✓ Patient name verified in Document Viewer');
    await page1.close();
    await redoc.deletePatient(patientFName, patientLName);
    console.log('✅ Test completed successfully!');
  });
});
