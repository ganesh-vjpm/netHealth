# Custom Form 10 Document – Mandatory Fields Smoke Test

## Objective
Verify that a user can create a Custom Form 10 Document by filling only mandatory fields, save it successfully, and confirm the saved values appear correctly in the Document Viewer.

## Scenario: Save mandatory fields and verify in Document Viewer

1. Launch the XFIT application at `https://redoc-integration.nhsinc.com/`.
2. Log in using valid credentials (username: mganesh, password: Simplify!123).
3. Select facility "SQA" from the facility dropdown.
4. Create a new patient or select an existing patient.
5. Click the **Start Visit** button.
6. Select primary therapist from the dropdown.
7. Navigate to the **Custom Form 10** document from the left navigation menu.
8. Attempt to save the document to identify mandatory fields (if any).
9. Fill **ONLY mandatory fields** as identified:
   - *(Note: Custom Forms are facility-configurable. Mandatory fields will vary based on facility configuration.)*
   - *(To be determined by attempting save - check for asterisks or validation messages)*
10. Click **Save** button.
11. Confirm success message "Save was successful!" appears.
12. Verify the document check icon (fa-check) appears next to "Custom Form 10" in the left menu.
13. Click the search icon (fa-search) next to the document name.
14. Click on the document link to open in Document Viewer.
15. In the Document Viewer popup, verify:
    - Patient name matches the created/selected patient
    - Primary therapist name is displayed correctly
    - All entered field values are correctly displayed

## Expected Result
- Document saves successfully without validation errors.
- Success message is displayed.
- The document is visible in Document Viewer with a check mark indicator.
- All mandatory fields show the correct saved values in the viewer.
- No data loss or discrepancies between entered and displayed values.
