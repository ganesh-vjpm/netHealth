// spec: specs/Clinical Assessment Documents/instrument-swallow-eval.md
// seed: tests/seed.spec.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../utils/randomUtils';
import { Redoc } from '../../../pages/redoc';
import devConfig from '../../../config/dev.config';

test.describe('Instrumental Swallowing Evaluation Document - Mandatory Fields Smoke Test @newDoc', () => {
  
  test('Save mandatory fields and verify in Document Viewer', async ({ page }) => {
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = patientLName + ', ' + patientFName;
    const primaryTherapist = '1Provider, 1Test';

    // Increase test timeout
    test.setTimeout(180000); // 3 minutes
    const redoc = new Redoc(page);

    // 1. Launch the XFIT application and navigate (already authenticated via storageState)
    // 1-3. Launch the XFIT application and navigate (already authenticated via storageState)
    await page.goto(devConfig.baseURL);
    await page.waitForTimeout(3000);

    
    // 2-4. Create a Patient
    await redoc.patientCreation(patientFName, patientLName);

    // 5-6. Start a Visit with primary therapist
    await redoc.startVisit(primaryTherapist);
    try {
      await page.click("//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']", { timeout: 2000 });
    } catch (e) {
      console.log("Collapse arrow not found, skipping click.");
    }

    // 7. Navigate to Instrumental Swallowing Evaluation document using evaluate to find the link
    await page.waitForTimeout(3000);
    const linkFound = await page.evaluate(() => {
      const docLink = Array.from(document.querySelectorAll('a')).find(el => el.textContent === 'Instrumental Swallowing Evaluation');
      if (docLink) {
        docLink.click();
        return true;
      }
      return false;
    });
    console.log('Document link found and clicked:', linkFound);
    await page.waitForTimeout(2000);

    // 8. Verify document page loaded (h3 heading on main page, not in iframe)
    await expect(page.getByRole('heading', { name: 'Instrumental Swallowing Evaluation', level: 3 })).toBeVisible({ timeout: 15000 });

    // 9. The Instrumental Swallowing Evaluation document has NO mandatory fields
    // Based on source code analysis: all fields are optional
    // Click Save button
    console.log('Clicking Save button...');
    
    await page.getByRole('button', { name: 'Save', exact: true }).click();
    
    // 10. Wait for save to process
    await page.waitForTimeout(5000);
    
    // 11. Verify the document check icon appears next to "Instrumental Swallowing Evaluation"
    // This confirms the document was saved successfully
    const checkIcon = page.locator(`xpath=//a[text()='Instrumental Swallowing Evaluation']/../..//i[@class="vertdoc-menu-icon fa fa-check"]`);
    await expect(checkIcon).toBeVisible({ timeout: 15000 });
    console.log('✓ Document saved successfully (check icon visible)');

    // 12. Click the search icon next to the document name
    const searchIcon = page.locator(`xpath=//a[text()='Instrumental Swallowing Evaluation']/../..//i[@class="vertdoc-menu-icon fa fa-search"]`);
    await searchIcon.click();

    // 13. Click on the document link to open in Document Viewer
    await page.locator('[data-bind="click: documentId ? $parent.openPreviousDocumentVerticalWorkflow : null"]').click();
    
    // Wait for popup and get the new page
    const page1Promise = page.waitForEvent('popup');
    const page1 = await page1Promise;
    
    // Wait for the popup to fully load
    await page1.waitForLoadState('load');
    
    // Wait for the document to render
    await page1.waitForTimeout(3000);
    
    // 14. In the Document Viewer popup, verify patient name and primary therapist
    // Use flexible XPath selectors that work with the ASP.NET WebForms viewer structure
    await expect(page1.locator("//h4[contains(@class,'border-bottom') and normalize-space(.)='Instrumental Swallowing Evaluation Details']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Patient Name']/../span[text()='" + patientFullName + "']")).toBeVisible();
    await expect(page1.locator("//strong[text()='Primary Therapist']/../span[text()='" + primaryTherapist + "']")).toBeVisible();
    
    console.log('✓ Patient name verified in Document Viewer');
    await page1.close();
    
    // Clean up - delete the test patient
    await redoc.deletePatient(patientFName, patientLName);

    console.log('✅ Test completed successfully!');

    // Logout
  });
});
