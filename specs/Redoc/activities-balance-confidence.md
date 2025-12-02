# Activities Balance Confidence Document – Mandatory Fields Smoke Test

## Objective
Verify that a user can create an Activities Balance Confidence Document by filling only mandatory fields, save it successfully, and confirm the saved values appear correctly in the Document Viewer.

## Scenario: Save mandatory fields and verify in Document Viewer

1. Launch the XFIT application at `https://redoc-integration.nhsinc.com/`.
2. Log in using valid credentials (username: mganesh, password: Simplify!123).
3. Select facility "SQA" from the facility dropdown.
4. Create a new patient or select an existing patient.
5. Click the **Start Visit** button.
6. Select primary therapist (e.g., "1Provider, 1Test") from the dropdown.
7. Navigate to the **Activities Balance Confidence** document from the left navigation menu.
8. Fill **ONLY mandatory fields**:
   - Note: Based on code analysis, this document allows empty save with calculated scores set to NULL
   - Can optionally fill any confidence rating fields (0-100% scale) for 16 activities
   - **Manual ABC Score** can be entered directly, or
   - Individual activity confidence ratings can be entered to calculate score
9. Click **Save** button.
10. Confirm success message "Save was successful!" appears.
11. Verify the document check icon (fa-check) appears next to "Activities Balance Confidence" in the left menu.
12. Click the search icon (fa-search) next to the document name.
13. Click on the document link to open in Document Viewer.
14. In the Document Viewer popup, verify:
    - Patient name matches the created/selected patient
    - Any entered confidence ratings are correctly displayed
    - Calculated ABC Score is shown if applicable

## Expected Result
- Document saves successfully without validation errors.
- Success message is displayed.
- The document is visible in Document Viewer with a check mark indicator.
- All entered field values are correctly displayed in the viewer.
- Empty document can be saved (no true mandatory fields).