/**
 * BATCH CONVERSION SCRIPT FOR NEWUI DOCUMENTS
 * ============================================
 * 
 * This TypeScript utility helps automate the conversion of traditional test files
 * to Page Object Model for simple NewUI documents (those with only Notes field)
 * 
 * Usage:
 * ------
 * 1. Update DOCUMENTS_TO_CONVERT array with document names
 * 2. Run: npx ts-node utils/batch-pom-converter.ts
 * 3. Review generated files in tests/docViewer/Redoc/NewUI/*-POM.spec.ts
 * 
 */

import * as fs from 'fs';
import * as path from 'path';

interface DocumentConversion {
  originalFileName: string;
  documentDisplayName: string;
  testData: string;
  useGeneric: boolean;
}

// Documents to convert (simple Notes-only documents)
const DOCUMENTS_TO_CONVERT: DocumentConversion[] = [
  {
    originalFileName: 'arrival-info-document.spec.ts',
    documentDisplayName: 'Arrival Info',
    testData: 'Patient arrived on time',
    useGeneric: true
  },
  {
    originalFileName: 'chief-complaint-document.spec.ts',
    documentDisplayName: 'Chief Complaint',
    testData: 'Lower back pain',
    useGeneric: true
  },
  {
    originalFileName: 'general-assessment-document.spec.ts',
    documentDisplayName: 'General Assessment',
    testData: 'General assessment notes',
    useGeneric: true
  },
  {
    originalFileName: 'patient-profile-document.spec.ts',
    documentDisplayName: 'Patient Profile',
    testData: 'Patient profile information',
    useGeneric: true
  },
  {
    originalFileName: 'physical-finding-document.spec.ts',
    documentDisplayName: 'Physical Finding',
    testData: 'Physical examination findings',
    useGeneric: true
  },
  {
    originalFileName: 'subjective-document.spec.ts',
    documentDisplayName: 'Subjective',
    testData: 'Patient subjective report',
    useGeneric: true
  },
  {
    originalFileName: 'treatment-document.spec.ts',
    documentDisplayName: 'Treatment',
    testData: 'Treatment plan notes',
    useGeneric: true
  },
  {
    originalFileName: 'barriers-to-goals-document.spec.ts',
    documentDisplayName: 'Barriers to Goals',
    testData: 'Transportation issues',
    useGeneric: true
  },
  {
    originalFileName: 'advanced-directives-document.spec.ts',
    documentDisplayName: 'Advanced Directives',
    testData: 'DNR discussed with patient',
    useGeneric: true
  },
  {
    originalFileName: 'mental-status-document.spec.ts',
    documentDisplayName: 'Mental Status',
    testData: 'Alert and oriented x3',
    useGeneric: true
  },
  // Speech/Language Documents
  {
    originalFileName: 'adult-language-evaluation-document.spec.ts',
    documentDisplayName: 'Adult Language Evaluation',
    testData: 'Language comprehension assessed',
    useGeneric: true
  },
  {
    originalFileName: 'augmentative-alternative-communication-document.spec.ts',
    documentDisplayName: 'Augmentative Alternative Communication',
    testData: 'AAC device evaluation completed',
    useGeneric: true
  },
  {
    originalFileName: 'fluency-evaluation-document.spec.ts',
    documentDisplayName: 'Fluency Evaluation',
    testData: 'Stuttering patterns observed',
    useGeneric: true
  },
  {
    originalFileName: 'infant-pediatric-feeding-document.spec.ts',
    documentDisplayName: 'Infant Pediatric Feeding',
    testData: 'Feeding assessment notes',
    useGeneric: true
  },
  {
    originalFileName: 'intelligibility-ratings-document.spec.ts',
    documentDisplayName: 'Intelligibility Ratings',
    testData: 'Speech intelligibility rated',
    useGeneric: true
  },
  {
    originalFileName: 'oral-motor-exam-document.spec.ts',
    documentDisplayName: 'Oral Motor Exam',
    testData: 'Oral motor skills assessed',
    useGeneric: true
  },
  {
    originalFileName: 'pediatric-articulation-and-phonology.spec.ts',
    documentDisplayName: 'Pediatric Articulation And Phonology',
    testData: 'Articulation patterns documented',
    useGeneric: true
  },
  {
    originalFileName: 'pediatric-school-language.spec.ts',
    documentDisplayName: 'Pediatric School Language',
    testData: 'School language skills evaluated',
    useGeneric: true
  },
  {
    originalFileName: 'perceptual-analysis-of-voice.spec.ts',
    documentDisplayName: 'Perceptual Analysis Of Voice',
    testData: 'Voice quality analyzed',
    useGeneric: true
  },
  // Assessment Scales
  {
    originalFileName: 'activities-balance-confidence-document.spec.ts',
    documentDisplayName: 'Activities Balance Confidence',
    testData: 'Balance confidence assessment',
    useGeneric: true
  },
  {
    originalFileName: 'fear-avoidance-document.spec.ts',
    documentDisplayName: 'Fear Avoidance',
    testData: 'Fear avoidance beliefs assessed',
    useGeneric: true
  },
  {
    originalFileName: 'functional-gait-assessment-document.spec.ts',
    documentDisplayName: 'Functional Gait Assessment',
    testData: 'Gait assessment completed',
    useGeneric: true
  },
  {
    originalFileName: 'harris-hip-document.spec.ts',
    documentDisplayName: 'Harris Hip',
    testData: 'Hip function score recorded',
    useGeneric: true
  },
  {
    originalFileName: 'lower-extremity-scale-document.spec.ts',
    documentDisplayName: 'Lower Extremity Scale',
    testData: 'Lower extremity function assessed',
    useGeneric: true
  },
  {
    originalFileName: 'lysholm-knee-score-document.spec.ts',
    documentDisplayName: 'Lysholm Knee Score',
    testData: 'Knee score documented',
    useGeneric: true
  },
  {
    originalFileName: 'mini-bes-test-document.spec.ts',
    documentDisplayName: 'Mini Bes Test',
    testData: 'Balance evaluation system test',
    useGeneric: true
  },
  {
    originalFileName: 'modified-falls-efficacy-scale-document.spec.ts',
    documentDisplayName: 'Modified Falls Efficacy Scale',
    testData: 'Falls efficacy assessed',
    useGeneric: true
  },
  {
    originalFileName: 'motion-sensitivity-score-document.spec.ts',
    documentDisplayName: 'Motion Sensitivity Score',
    testData: 'Motion sensitivity evaluated',
    useGeneric: true
  },
  {
    originalFileName: 'neck-disability-index-document.spec.ts',
    documentDisplayName: 'Neck Disability Index',
    testData: 'Neck disability score recorded',
    useGeneric: true
  },
  {
    originalFileName: 'quick-dash-outcome-measure.spec.ts',
    documentDisplayName: 'Quick Dash Outcome Measure',
    testData: 'DASH outcome measure completed',
    useGeneric: true
  },
  {
    originalFileName: 'tinetti-balance-assessment-document.spec.ts',
    documentDisplayName: 'Tinetti Balance Assessment',
    testData: 'Tinetti balance test completed',
    useGeneric: true
  },
  {
    originalFileName: 'voice-diagnostic-therapy-probes-document.spec.ts',
    documentDisplayName: 'Voice Diagnostic Therapy Probes',
    testData: 'Voice therapy probes documented',
    useGeneric: true
  },
  {
    originalFileName: 'voice-handicap-index-document.spec.ts',
    documentDisplayName: 'Voice Handicap Index',
    testData: 'Voice handicap score recorded',
    useGeneric: true
  },
  {
    originalFileName: 'videostroboscopy-document.spec.ts',
    documentDisplayName: 'Videostroboscopy',
    testData: 'Videostroboscopy findings noted',
    useGeneric: true
  },
  // OT/PT Evaluations
  {
    originalFileName: 'functional-activities-document.spec.ts',
    documentDisplayName: 'Functional Activities',
    testData: 'Functional activities assessed',
    useGeneric: true
  },
  {
    originalFileName: 'neuromotor-system-document.spec.ts',
    documentDisplayName: 'Neuromotor System',
    testData: 'Neuromotor assessment completed',
    useGeneric: true
  },
  {
    originalFileName: 'ot-neuro-evaluation-document.spec.ts',
    documentDisplayName: 'Ot Neuro Evaluation',
    testData: 'OT neuro evaluation notes',
    useGeneric: true
  },
  {
    originalFileName: 'ot-ortho-evaluation-document.spec.ts',
    documentDisplayName: 'Ot Ortho Evaluation',
    testData: 'OT ortho evaluation notes',
    useGeneric: true
  },
  {
    originalFileName: 'posture.spec.ts',
    documentDisplayName: 'Posture',
    testData: 'Posture assessment completed',
    useGeneric: true
  },
  {
    originalFileName: 'praxis.spec.ts',
    documentDisplayName: 'Praxis',
    testData: 'Praxis skills evaluated',
    useGeneric: true
  },
  {
    originalFileName: 'sensation.spec.ts',
    documentDisplayName: 'Sensation',
    testData: 'Sensory assessment completed',
    useGeneric: true
  },
  {
    originalFileName: 'sensory-processing.spec.ts',
    documentDisplayName: 'Sensory Processing',
    testData: 'Sensory processing evaluated',
    useGeneric: true
  },
  {
    originalFileName: 'splint-evaluation.spec.ts',
    documentDisplayName: 'Splint Evaluation',
    testData: 'Splint fit and function assessed',
    useGeneric: true
  },
  {
    originalFileName: 'standardized-tests.spec.ts',
    documentDisplayName: 'Standardized Tests',
    testData: 'Standardized testing completed',
    useGeneric: true
  },
  {
    originalFileName: 'vestibular-document.spec.ts',
    documentDisplayName: 'Vestibular',
    testData: 'Vestibular assessment notes',
    useGeneric: true
  },
  {
    originalFileName: 'vision-assessment-document.spec.ts',
    documentDisplayName: 'Vision Assessment',
    testData: 'Vision screening completed',
    useGeneric: true
  },
];

const TEMPLATE = `// REFACTORED VERSION - Using Page Object Model with GenericNewUIDocumentPage
// Auto-generated by batch-pom-converter.ts

import { test, expect } from '@playwright/test';
import { RandomUtils } from '../../../../utils/randomUtils';
import { Redoc } from '../../../../pages/redoc';
import { GenericNewUIDocumentPage } from '../../../../pages/docViewer/documents/GenericNewUIDocumentPage';
import { DocumentViewerPage } from '../../../../pages/docViewer/DocumentViewerPage';
import devConfig from '../../../../config/dev.config';

test.describe('{{DISPLAY_NAME}} Document - Enhanced Workflow with Document Versioning @Redoc @DocViewer @POM', () => {
  
  test('Complete Document Lifecycle with Version Verification - POM Version', async ({ page }) => {
    // Test data generation
    const patientFName = RandomUtils.generateFirstName();
    const patientLName = RandomUtils.generateLastName();
    const patientFullName = \`\${patientLName}, \${patientFName}\`;
    const primaryTherapist = '1Provider, 1Test';

    test.setTimeout(240000); // 4 minutes

    // Initialize page objects
    const redoc = new Redoc(page);
    const doc = new GenericNewUIDocumentPage(page, '{{DISPLAY_NAME}}');

    console.log('=== PART 1: Initial Setup and Document Creation (Version 1) ===');
    
    // Launch XFIT application and create patient
    await page.goto(devConfig.baseURL);
    await page.waitForTimeout(3000);
    await redoc.patientCreation(patientFName, patientLName);

    // Start a Visit
    await redoc.startVisit(primaryTherapist);

    // Navigate to and save document (Version 1 - empty)
    await page.waitForTimeout(3000);
    await doc.openDocument();
    await doc.saveDocument();

    // Open Document Viewer for Version 1
    const viewerPage1 = await doc.openDocumentViewer();
    const viewer1 = new DocumentViewerPage(viewerPage1, '{{DISPLAY_NAME}}', false);
    
    await viewer1.waitForViewerToLoad();
    await viewer1.verifyPatientInfo(patientFullName, primaryTherapist);
    console.log('✓ Version 1 - Document saved with no fields (as expected)');
    await viewer1.close();

    // Reopen document and add Version 2 data
    await doc.openDocument();
    await doc.fillNotes("{{TEST_DATA}}");
    await doc.saveDocument();

    // Open Document Viewer for Version 2
    const viewerPage2 = await doc.openDocumentViewer();
    const viewer2 = new DocumentViewerPage(viewerPage2, '{{DISPLAY_NAME}}', false);
    
    await viewer2.waitForViewerToLoad();
    await viewer2.verifyVersionTabs();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await viewer2.verifyFieldVisible('Notes', '{{TEST_DATA}}');
    console.log('✓ Version 2 - All data verified successfully');

    // Open Version 1 from Version 2 viewer
    await viewer2.openOlderVersion();
    await viewer2.verifyPatientInfo(patientFullName, primaryTherapist);
    await viewer2.verifyFieldNotVisible('Notes', '{{TEST_DATA}}');
    console.log('✓ Version 1 - Verified no notes data (as expected)');

    await viewer2.close();
    
    // Delete patient and verify
    await redoc.deletePatient(patientFName, patientLName);
    console.log('\\n✅ TEST COMPLETED SUCCESSFULLY - POM VERSION (Generic)!');
  });
});
`;

function generatePOMTest(conversion: DocumentConversion): string {
  return TEMPLATE
    .replace(/{{DISPLAY_NAME}}/g, conversion.documentDisplayName)
    .replace(/{{TEST_DATA}}/g, conversion.testData);
}

function convertFiles() {
  const outputDir = path.join(__dirname, '..', 'tests', 'docViewer', 'Redoc', 'NewUI');
  
  console.log('🚀 Starting batch POM conversion...');
  console.log(`📁 Output directory: ${outputDir}`);
  console.log(`📄 Files to convert: ${DOCUMENTS_TO_CONVERT.length}\n`);

  let successCount = 0;
  let errorCount = 0;

  DOCUMENTS_TO_CONVERT.forEach((doc, index) => {
    try {
      const pomFileName = doc.originalFileName.replace('.spec.ts', '-POM.spec.ts');
      const outputPath = path.join(outputDir, pomFileName);
      
      const content = generatePOMTest(doc);
      
      fs.writeFileSync(outputPath, content, 'utf-8');
      
      console.log(`✅ [${index + 1}/${DOCUMENTS_TO_CONVERT.length}] Generated: ${pomFileName}`);
      successCount++;
    } catch (error) {
      console.error(`❌ [${index + 1}/${DOCUMENTS_TO_CONVERT.length}] Failed: ${doc.originalFileName}`);
      console.error(`   Error: ${error}`);
      errorCount++;
    }
  });

  console.log('\n' + '='.repeat(60));
  console.log('📊 CONVERSION SUMMARY');
  console.log('='.repeat(60));
  console.log(`✅ Successfully converted: ${successCount}`);
  console.log(`❌ Failed: ${errorCount}`);
  console.log(`📈 Total processed: ${DOCUMENTS_TO_CONVERT.length}`);
  console.log('='.repeat(60));
  
  if (successCount > 0) {
    console.log('\n💡 Next steps:');
    console.log('1. Review generated POM test files');
    console.log('2. Run tests to validate: npx playwright test --grep "@POM"');
    console.log('3. Compare code reduction vs original files');
    console.log('4. Update POM-CONVERSION-TRACKING.md');
  }
}

// Execute conversion
if (require.main === module) {
  convertFiles();
}

export { generatePOMTest, DOCUMENTS_TO_CONVERT };
