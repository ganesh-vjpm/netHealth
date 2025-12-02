# Pediatric Articulation And Phonology – Mandatory Fields Smoke Test

## Objective
Verify that a user can create a Pediatric Articulation And Phonology document by filling only mandatory fields, save it successfully, and confirm the saved values appear correctly in the Document Viewer.

## Scenario: Save mandatory fields and verify in Document Viewer

1. Launch the XFIT application.
2. Log in using valid credentials (mganesh/Simplify!123).
3. Create a new patient with random first and last name.
4. Start a visit with Primary Therapist: 1Provider, 1Test.
5. Navigate to the **Pediatric Articulation And Phonology** document creation page.
6. Fill **ONLY mandatory fields** (to be identified during test execution/analysis).
7. Click **Save**.
8. Confirm no validation errors appear.
9. Navigate to the **Document Viewer** by clicking the search icon.
10. Open the newly created Pediatric Articulation And Phonology document.
11. Verify each mandatory field value matches what was entered.
12. Verify Patient Name and Primary Therapist are displayed correctly.

## Expected Result
- Document saves successfully.
- No validation errors appear.
- The document is visible in Document Viewer.
- Mandatory fields show the correct saved values.
- Patient Name and Primary Therapist match the test data.