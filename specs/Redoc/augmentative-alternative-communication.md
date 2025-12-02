# Augmentative Alternative Communication Document  Mandatory Fields Smoke Test

## Objective
Verify that a user can create a Augmentative Alternative Communication Document by filling only mandatory fields, save it successfully, and confirm the saved values appear correctly in the Document Viewer.

## Scenario: Save mandatory fields and verify in Document Viewer

1. Launch the XFIT application at `https://redoc-integration.nhsinc.com/`.
2. Log in using valid credentials (username: mganesh, password: Simplify!123).
3. Select facility "SQA" from the facility dropdown.
4. Create a new patient or select an existing patient.
5. Click the **Start Visit** button.
6. Select primary therapist (e.g., "1Provider, 1Test") from the dropdown.
7. Navigate to the **Augmentative Alternative Communication** document from the left navigation menu.
8. Fill **ONLY mandatory fields**:
   - Note: This document is for AAC evaluation and communication strategies
   - Based on the standard document pattern, attempt to save with empty fields first
   - If validation errors appear, fill the indicated required fields with valid test data
   - Document any fields marked with asterisks (*) or "required" labels
9. Click **Save** button.
10. Confirm success message "Save was successful!" appears.
11. Verify the document check icon (fa-check) appears next to "Augmentative Alternative Communication" in the left menu.
12. Click the search icon (fa-search) next to the document name.
13. Click on the document link to open in Document Viewer.
14. In the Document Viewer popup, verify:
    - Patient name matches the created/selected patient
    - All mandatory field values are correctly displayed
    - No data loss or discrepancies between entered and displayed values

## Expected Result
- Document saves successfully without validation errors.
- Success message is displayed.
- The document is visible in Document Viewer with a check mark indicator.
- All mandatory field values show correctly in the viewer.
- Document can be saved with minimal or no required fields (most XFIT clinical documents allow empty save).
