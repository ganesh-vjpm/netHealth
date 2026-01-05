# Quick Reference - Page Object Model Usage

## Import Page Objects
```typescript
// Import specific page objects
import { Redoc } from '../../../../pages/redoc';
import { ElbowForearmPage } from '../../../../pages/docViewer/documents/ElbowForearmPage';
import { AllergyListPage } from '../../../../pages/docViewer/documents/AllergyListPage';
import { AssessmentPage } from '../../../../pages/docViewer/documents/AssessmentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';

// Or import from index
import { ElbowForearmPage, AllergyListPage, DocumentViewerPage } from '../../../../pages/docViewer';
```

## Basic Test Structure
```typescript
test('test name', async ({ page }) => {
  // 1. Initialize page objects
  const redoc = new Redoc(page);
  const documentPage = new ElbowForearmPage(page);
  
  // 2. Setup patient and visit
  await page.goto(devConfig.baseURL);
  await redoc.patientCreation('John', 'Doe');
  await redoc.startVisit('Therapist Name');
  
  // 3. Work with document
  await documentPage.openDocument();
  await documentPage.fillNotes('Test notes');
  await documentPage.saveDocument();
  
  // 4. Verify in viewer
  const viewerPage = await documentPage.openDocumentViewer();
  const viewer = new DocumentViewerPage(viewerPage, 'Elbow/Forearm');
  await viewer.verifyFieldVisible('Notes', 'Test notes');
  await viewer.close();
  
  // 5. Cleanup
  await redoc.deletePatient('John', 'Doe');
});
```

## Common Patterns

### Pattern 1: Simple Document Test
```typescript
const docPage = new ElbowForearmPage(page);
await docPage.openDocument();
await docPage.fillNotes("Test");
await docPage.saveDocument();
```

### Pattern 2: Document with Viewer Verification
```typescript
const docPage = new ElbowForearmPage(page);
await docPage.openDocument();
await docPage.fillNotes("Test");
await docPage.saveDocument();

const viewer = new DocumentViewerPage(
  await docPage.openDocumentViewer(),
  'Elbow/Forearm'
);
await viewer.verifyFieldVisible('Notes', 'Test');
await viewer.close();
```

### Pattern 3: Multiple Versions
```typescript
// Version 1 - Empty
await docPage.openDocument();
await docPage.saveDocument();

// Version 2 - With data
await docPage.openDocument();
await docPage.fillNotes("Version 2 data");
await docPage.saveDocument();

// Verify both versions
const viewer = new DocumentViewerPage(
  await docPage.openDocumentViewer(),
  'Document Name'
);
await viewer.verifyVersionTabs();
await viewer.openOlderVersion();
await viewer.verifyFieldNotVisible('Notes', 'Version 2 data');
```

### Pattern 4: Complex Form (Assessment)
```typescript
const assessmentPage = new AssessmentPage(page);
await assessmentPage.openDocument();

// Add diagnosis with typeahead
await assessmentPage.addDiagnosis('M25', 'M25.51 - Pain in right shoulder');
await assessmentPage.setDiagnosisOnsetDate(0, '01/15/2025');

// Add allergy
await assessmentPage.addAllergy('penicillin');

await assessmentPage.saveDocument();
```

### Pattern 5: Old UI Document
```typescript
const allergyPage = new AllergyListPage(page);
await allergyPage.openDocument(); // Uses JS method automatically
await allergyPage.addAllergy('soybean extract');
await allergyPage.saveDocument();

const viewer = new DocumentViewerPage(
  await allergyPage.openDocumentViewer(),
  'Allergy List',
  true // true = Old UI
);
```

## Available Methods by Page Object

### DocumentBasePage (All Documents Inherit)
- `openDocument()` - Navigate to document
- `openDocumentWithJS()` - Navigate using JavaScript
- `saveDocument()` - Save with verification
- `openDocumentViewer()` - Open viewer popup
- `verifySaved()` - Check save status
- `isDocumentOpen()` - Check if document is open
- `collapseNavigation()` - Collapse side menu
- `waitForDocumentToLoad()` - Wait for document ready

### DocumentViewerPage
- `waitForViewerToLoad()` - Wait for popup
- `verifyPatientInfo(name, therapist)` - Verify header
- `verifyFieldVisible(label, value)` - Check field
- `verifyFieldNotVisible(label, value)` - Verify absence
- `verifyVersionTabs()` - Check version UI
- `openOlderVersion()` - Navigate to old version
- `close()` - Close popup

### Redoc (Patient & Visit Management)
- `login(username, password)` - Login to system
- `patientCreation(firstName, lastName)` - Create patient
- `startVisit(therapist)` - Start clinical visit
- `deletePatient(firstName, lastName)` - Remove patient
- `openDocument(name)` - Navigate to document
- `openDocumentWithJS(name)` - Navigate via JS
- `redocLogout()` - Logout

### ElbowForearmPage (New UI Example)
- All DocumentBasePage methods +
- `fillNotes(text)` - Fill notes field
- `goToOverviewTab()` - Navigate to tab
- `goToRangeOfMotionTab()` - Navigate to ROM tab
- `toggleROMDisplay(options)` - Show/hide ROM fields
- `fillInitialROMRight(data)` - Fill ROM measurements

### AllergyListPage (Old UI Example)
- All DocumentBasePage methods +
- `addAllergy(name, reaction?)` - Add allergy entry
- `deleteAllergy(index)` - Remove allergy
- `toggleNoChanges(checked)` - Toggle no changes checkbox
- `clickAddNewAllergy()` - Add new row

### AssessmentPage (Advanced Example)
- All DocumentBasePage methods +
- `addDiagnosis(code, fullText)` - Add via typeahead
- `setDiagnosisOnsetDate(index, date)` - Set date
- `deleteDiagnosis(index)` - Remove diagnosis
- `applyFirstDateToAll()` - Copy first date
- `verifyDiagnosisPresent(text)` - Check presence
- `getDiagnosisCount()` - Count diagnoses
- `addAllergy(name, partial?)` - Add allergy

## Helper Utilities (page-helpers.ts)
```typescript
import { waitAndClick, fillWithRetry, handlePopup } from '../utils/page-helpers';

// Reliable click with wait
await waitAndClick(locator);

// Fill with automatic retry
await fillWithRetry(locator, 'text', 3);

// Handle popups
const popup = await handlePopup(page, async () => {
  await button.click();
});
```

## Tips & Best Practices

### ✅ DO:
- Use page objects for all UI interactions
- Create reusable methods for common actions
- Keep test logic in test files, UI logic in page objects
- Use meaningful method names that describe the action
- Add console.log for debugging in page methods
- Handle both New UI and Old UI in page objects

### ❌ DON'T:
- Put assertions in page objects (except internal verification)
- Use direct `page.locator()` in test files
- Hardcode test data in page objects
- Create overly specific methods (keep them reusable)
- Forget to document complex page object methods

## File Locations
```
pages/docViewer/
├── DocumentBasePage.ts           # Base for all documents
├── DocumentViewerPage.ts         # Viewer popup handler
├── index.ts                      # Central exports
└── documents/
    ├── ElbowForearmPage.ts       # New UI example
    ├── AllergyListPage.ts        # Old UI example
    └── AssessmentPage.ts         # Advanced example
```

## Next Steps
1. Copy an existing page object as template
2. Identify unique locators from source HTML or existing test
3. Create methods for common document actions
4. Test with one test file
5. Add to `index.ts` exports
6. Refactor related test files

---
**For detailed guide, see:** [POM-CONVERSION-GUIDE.md](../POM-CONVERSION-GUIDE.md)
