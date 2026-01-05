# Script to fix all OldUI POM tests to use proper DocumentViewerPage pattern

$filesToFix = @(
    'custom-form-1-document-POM.spec.ts',
    'custom-form-2-document-POM.spec.ts',
    'custom-form-3-document-POM.spec.ts',
    'custom-form-4-document-POM.spec.ts',
    'custom-form-5-document-POM.spec.ts',
    'custom-form-6-document-POM.spec.ts',
    'custom-form-7-document-POM.spec.ts',
    'custom-form-8-document-POM.spec.ts',
    'custom-form-9-document-POM.spec.ts',
    'custom-form-10-document-POM.spec.ts',
    'dizziness-handicap-inventory-document-POM.spec.ts',
    'fall-risk-assessment-document-POM.spec.ts',
    'oswestry-disability-index-document-POM.spec.ts',
    'patient-communication-POM.spec.ts',
    'plan-POM.spec.ts',
    'swallowing-POM.spec.ts'
)

foreach ($fileName in $filesToFix) {
    $filePath = "tests\docViewer\Redoc\OldUI\$fileName"
    
    if (Test-Path $filePath) {
        Write-Host "Processing $fileName..." -ForegroundColor Cyan
        $content = Get-Content $filePath -Raw
        
        # Fix page1 and page2 close calls
        $content = $content -replace 'await page1\.close\(\);', 'await viewer1.close();'
        $content = $content -replace 'await page2\.close\(\);', 'await viewer2.close();'
        
        # Fix page2 locator references to viewerPage2
        $content = $content -replace 'page2\.locator\(', 'viewerPage2.locator('
        
        Set-Content -Path $filePath -Value $content -Force
        Write-Host "Fixed $fileName" -ForegroundColor Green
    } else {
        Write-Host "File not found: $fileName" -ForegroundColor Red
    }
}

Write-Host "`nAll files processed!" -ForegroundColor Green
