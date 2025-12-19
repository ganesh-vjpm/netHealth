# Activities Balance Confidence Document – Enhanced Workflow with Document Versioning

## Objective
Verify that a user can create an Activities Balance Confidence Document, save it, edit it to create a new version, verify version differences in the Document Viewer, and complete cleanup.

## Scenario: Complete Document Lifecycle with Version Verification

**Seed:** `tests/seed.spec.ts`

### Steps:

#### Part 1: Initial Setup and Document Creation (Version 1)
1. Launch the XFIT application at `https://redoc-integration.nhsinc.com/`.
2. Log in using valid credentials (username: mganesh, password: Simplify!123).
3. Select facility "SQA" from the facility dropdown.
4. Create a new patient with randomly generated first and last name.
5. Click the **Start Visit** button.
6. Select primary therapist "1Provider, 1Test" from the dropdown.
7. Click the collapse arrow if visible to expand the document navigation menu.
8. Navigate to the **Activities-specific Balance Confidence Scale** document from the left navigation menu.
9. Wait for the document iframe to load (2 seconds).
10. Fill **initial minimal data** for Version 1:
    - Enter value `50` for "1. Walk around the house" field
    - Enter value `45` for "2. Walk up or down stairs" field
    - Leave ABC Scale Comments empty for Version 1
11. Click **Save** button.
12. Wait for save operation to complete (5 seconds).
13. Verify the document check icon (fa-check) appears next to "Activities-specific Balance Confidence Scale" in the left menu.
14. Click the search icon (fa-search) next to the document name.
15. Click on the document link to open in Document Viewer.
16. Wait for Document Viewer popup to open in new tab.
17. In the Document Viewer popup, verify Version 1 content:
    - Patient name matches the created patient
    - Document title displays "Activities-specific Balance Confidence"
    - "1. Walk around the house" shows `50%`
    - "2. Walk up or down stairs" shows `45%`
    - ABC Scale Comments section is empty or not displayed
18. Close the Document Viewer tab and return to main application tab.

#### Part 2: Re-open Document and Create Version 2
19. Re-open the **Activities-specific Balance Confidence Scale** document by clicking on it in the left navigation menu.
20. Wait for the document to load in the iframe (2 seconds).
21. Verify existing data from Version 1 is displayed:
    - "1. Walk around the house" shows `50`
    - "2. Walk up or down stairs" shows `45`
22. Add **one additional field entry** to create Version 2:
    - Enter value `60` for "3. Bend over and pick up a slipper from the front of a closet floor" field
23. Add **ABC Scale Comments**: "Version 2 - Added bending activity assessment"
24. Click **Save** button.
25. Wait for save operation to complete (5 seconds).
26. Verify the document check icon remains visible in the left menu.

#### Part 3: Navigate to Document Viewer and Verify Two Versions
27. Click the search icon (fa-search) next to "Activities-specific Balance Confidence Scale" in the left menu.
28. Verify that the document list shows **two versions** with different timestamps:
    - Version 1 (earlier timestamp)
    - Version 2 (later timestamp/most recent)
29. Click on **Version 2** (most recent) document link.
30. Wait for Document Viewer popup to open in new tab (3 seconds).
31. In Version 2 Document Viewer, verify the following data **exists**:
    - Patient name matches the created patient
    - "1. Walk around the house" shows `50%` (original from Version 1)
    - "2. Walk up or down stairs" shows `45%` (original from Version 1)
    - "3. Bend over and pick up a slipper from the front of a closet floor" shows `60%` (NEW in Version 2)
    - ABC Scale Comments displays "Version 2 - Added bending activity assessment" (NEW in Version 2)
32. Close Version 2 Document Viewer tab.

#### Part 4: Verify Version 1 Does NOT Contain Version 2 Data
33. Click the search icon (fa-search) again next to the document name.
34. Click on **Version 1** (earlier timestamp) document link.
35. Wait for Version 1 Document Viewer to open in new tab (3 seconds).
36. In Version 1 Document Viewer, verify:
    - Patient name matches the created patient
    - "1. Walk around the house" shows `50%`
    - "2. Walk up or down stairs" shows `45%`
    - "3. Bend over and pick up a slipper from the front of a closet floor" is **NOT displayed** or shows no value (confirm data does NOT exist in Version 1)
    - ABC Scale Comments section is **empty** or not displayed (confirm comments do NOT exist in Version 1)
37. Close Version 1 Document Viewer tab and return to main application tab.

#### Part 5: Delete Patient and Cleanup
38. Navigate to Patient Dashboard or search function.
39. Use the Search function to locate the patient by last name.
40. Click "View Patient" for the created patient.
41. Select **Delete Patient** from the Quick Actions dropdown (ddlQuickActions).
42. Confirm deletion by clicking **Yes** in the confirmation dialog.
43. Wait for deletion to complete (8 seconds).
44. Verify patient deletion was successful.

## Expected Results

### Version 1 Verification:
- Document saves successfully with initial two fields (50%, 45%)
- No comments in Version 1
- Document viewer displays only the two initial fields

### Version 2 Verification:
- Document edit saves successfully with additional field
- Version 2 contains: Field 1 (50%), Field 2 (45%), Field 3 (60%), and Comments
- System maintains both versions separately

### Version Comparison:
- Two distinct versions are visible in document list with different timestamps
- **Version 2 shows:** Walk around house (50%), Walk stairs (45%), Bend over (60%), and Comments "Version 2 - Added bending activity assessment"
- **Version 1 shows:** Walk around house (50%), Walk stairs (45%), NO bend over field, NO comments
- Version differences are accurately preserved and observable

### Cleanup:
- Patient deletion completes successfully
- Patient no longer appears in search results

## Document Field Details

### Activities Balance Confidence Scale Fields (All Optional):

All fields accept integer values from 0-100 representing confidence percentage:

1. Walk around the house
2. Walk up or down stairs
3. Bend over and pick up a slipper from the front of a closet floor *(Used for Version 2)*
4. Reach for a small can off a shelf at eye level
5. Stand on your tip toes and reach for something above your head
6. Stand on a chair and reach for something
7. Sweep the floor
8. Walk outside the house to a car parked in the driveway
9. Get into or out of a car
10. Walk across a parking lot to the mall
11. Walk up or down a ramp
12. Walk in a crowded mall where people rapidly walk past you
13. Are bumped into by people as you walk through the mall
14. Step onto or off of an escalator while you are holding onto a railing
15. Step onto or off an escalator while holding onto parcels such that you cannot hold onto the railing
16. Walk outside on icy sidewalks

**Additional Fields:**
- **Manual ABC Score** (float): Can be entered directly
- **Calculated ABC Score** (float): Automatically calculated from individual activities
- **ABC Scale Comments** (text area): Free text field for additional notes *(Used for Version 2)*

**Validation Notes:**
- No fields are mandatory - document can be saved empty
- All confidence ratings are nullable integers
- Scores are displayed with "%" symbol in viewer
- Comments support multi-line text
- Document supports versioning - each save creates a new version

## Technical Implementation Notes

### UI Identifiers:
- Document navigation link text: `"Activities-specific Balance Confidence Scale"`
- Check icon XPath: `"//a[text()='Activities-specific Balance Confidence Scale']/../..//i[@class='vertdoc-menu-icon fa fa-check']"`
- Search icon XPath: `"//a[text()='Activities-specific Balance Confidence Scale']/../..//span/i[@class='vertdoc-menu-icon fa fa-search']"`
- Save button: `getByRole('button', { name: 'Save', exact: true })`
- Collapse arrow XPath: `"//a[@class='collapse-arrow collapse-icon']/i[@class='fa fa-angle-double-right']"`
- Document title in viewer: `"//h4[contains(@class,'border-bottom') and contains(normalize-space(.),'Activities-specific Balance Confidence')]"`
- Patient name verification: `"//strong[text()='Patient Name']/../span"` or `"//*[contains(text(),'Patient Name')]/following-sibling::*"`

### Version Management:
- Each save operation creates a new document version
- Versions are timestamped and displayed in chronological order
- Document Viewer displays version-specific data
- Version history is preserved and accessible via search icon

### Iframe Handling:
- Document loads in iframe: `page.frameLocator('iframe').first()`
- Wait for iframe content to load before interacting with form fields

## Success Criteria Summary

✅ Initial document creation saves successfully with two fields (Version 1)

✅ Document can be reopened and edited

✅ Second save creates Version 2 with additional field and comments

✅ Document Viewer shows two distinct versions in the list

✅ Version 2 contains all data: original fields + new field + comments

✅ Version 1 contains only original data: no new field, no comments

✅ Version differences are clearly observable and accurately preserved

✅ Patient deletion completes successfully with no orphaned data