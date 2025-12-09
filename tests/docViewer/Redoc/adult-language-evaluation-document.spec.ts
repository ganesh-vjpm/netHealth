// spec: specs/Clinical Assessment Documents/adult-language-evaluation.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../utils/randomUtils';
import { Redoc } from '../../../pages/redoc';
import devConfig from '../../../config/dev.config';

test.describe('Adult Language Evaluation Document - Mandatory Fields Smoke Test @newDoc', () => {
  
  test('Save mandatory fields and verify in Document Viewer', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';

    // Increase test timeout
    test.setTimeout(180000); // 3 minutes
    const redoc = new Redoc(page);

    // 1-3. Launch the XFIT application and navigate (already authenticated via storageState)
        await page.goto(devConfig.baseURL);
        await page.waitForTimeout(3000);
    
    // 4. Create a Patient
    await redoc.patientCreation(patientFName, patientLName);

    // 5-6. Start a Visit with primary therapist
    await redoc.startVisit(primaryTherapist);
    try {
      await page.click("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']", { timeout: 2000 });
    } catch (e) {
      console.log("Collapse arrow not found, skipping click.");
    }

    // 7. Navigate to Adult Language Evaluation document
    await page.waitForTimeout(3000);
    const linkFound = await page.evaluate(() => {
      const docLink = Array.from(document.querySelectorAll('a')).find(el => el.textContent === 'Adult Language Evaluation');
      if (docLink) {
        docLink.click();
        return true;
      }
      return false;
    });
    console.log('Document link found and clicked:', linkFound);
    await page.waitForTimeout(2000);

    // Switch to the iframe where the document is loaded
    const iframe = page.frameLocator('iframe').first();
    await page.waitForTimeout(2000);
    console.log('Document iframe loaded');

    // 8-9. Adult Language Evaluation document has NO mandatory fields
    // Based on source code analysis: all bool/string fields default to false/empty
    // Save() method accepts empty values
    console.log('Clicking Save button...');
    
    await page.getByRole('button', { name: 'Save', exact: true }).click();
    await page.waitForTimeout(5000);
    
    // 10-11. Verify the document check icon appears
    const checkIcon = page.locator(`xpath=//a[text()='Adult Language Evaluation']/../..//i[@class="vertdoc-menu-icon fa fa-check"]`);
    await expect(checkIcon).toBeVisible({ timeout: 15000 });
    console.log('✓ Document saved successfully (check icon visible)');

    // 12. Click the search icon next to the document name
    const searchIcon = page.locator(`xpath=//a[text()='Adult Language Evaluation']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`);
    await searchIcon.click();

    // 13. Click on the document link to open in Document Viewer
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    const page1Promise = page.waitForEvent('popup');
    const page1 = await page1Promise;
    await page1.waitForLoadState('load');
    await page1.waitForTimeout(3000);
    
    // 14. In the Document Viewer popup, verify patient name
    await expect(page1.locator("//h4[contains(@class,'border-bottom') and normalize-space(.)='Adult Language Evaluation Details']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Patient Name']/../span[text()='" + patientFullName + "']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Primary Therapist']/../span[text()='" + primaryTherapist + "']")).toBeVisible();
    
    console.log('✓ Patient name verified in Document Viewer');
    
    await page1.close();
    await redoc.deletePatient(patientFName, patientLName);

    console.log('✅ Test completed successfully!');
  });
});
