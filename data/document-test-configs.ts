/**
 * Document test configurations for data-driven testing
 * Centralizes document metadata and name mappings
 */

export interface DocumentTestConfig {
  name: string;
  displayName?: string;  // For name mappings in document header
  type: 'NewUI' | 'OldUI';
  notesField: string;
  testNotes: string;
  tags: string[];
  customFields?: {
    selector: string;
    value: string;
    type: 'input' | 'select' | 'textarea';
  }[];
}

/**
 * Document name mappings - maps document link name to header display name
 * Some documents have different names in the link vs the header
 */
export const DocumentNameMappings: Record<string, string> = {
  'Gait Ambulation': 'Gait/Ambulation',
  'Mini BESTest': 'Mini-BESTest',
  'Perceptual Analysis of Voice': 'Perceptual Analysis Of Voice',
  'Activities-specific Balance Confidence Scale': 'Activities-specific Balance Confidence (ABC) Scale',
  'Arrival Information': 'Arrival Info',
  'Voice Diagnostic Therapy Probes': 'Diagnostic Therapy Probes - Voice',
};

/**
 * NewUI Document configurations (61 documents)
 */
export const NewUIDocuments: DocumentTestConfig[] = [
  { name: 'Activities-specific Balance Confidence Scale', displayName: 'Activities-specific Balance Confidence (ABC) Scale', type: 'NewUI', notesField: 'Notes', testNotes: 'Test ABC scale notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Adult Language Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test adult language evaluation notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Advance Directives', type: 'NewUI', notesField: 'Notes', testNotes: 'Test advance directives notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Arrival Information', displayName: 'Arrival Info', type: 'NewUI', notesField: 'Notes', testNotes: 'Test arrival info notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Augmentative/Alternative Communication', type: 'NewUI', notesField: 'Notes', testNotes: 'Test AAC notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Balance', type: 'NewUI', notesField: 'Notes', testNotes: 'Test balance notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Barriers to Goals', type: 'NewUI', notesField: 'Notes', testNotes: 'Test barriers notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Chief Complaint', type: 'NewUI', notesField: 'Notes', testNotes: 'Test chief complaint notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Clinical Swallow Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test swallow eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Cognitive Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test cognitive eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Elbow/Forearm', type: 'NewUI', notesField: 'Notes', testNotes: 'Test elbow forearm notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Fear Avoidance', type: 'NewUI', notesField: 'Notes', testNotes: 'Test fear avoidance notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Fluency Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test fluency eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Foot/Ankle', type: 'NewUI', notesField: 'Notes', testNotes: 'Test foot ankle notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Functional Activities', type: 'NewUI', notesField: 'Notes', testNotes: 'Test functional activities notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Functional Gait Assessment', type: 'NewUI', notesField: 'Notes', testNotes: 'Test FGA notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Gait Ambulation', displayName: 'Gait/Ambulation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test gait notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'General Assessment', type: 'NewUI', notesField: 'Notes', testNotes: 'Test general assessment notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Hand', type: 'NewUI', notesField: 'Notes', testNotes: 'Test hand notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Harris Hip', type: 'NewUI', notesField: 'Notes', testNotes: 'Test harris hip notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Hip', type: 'NewUI', notesField: 'Notes', testNotes: 'Test hip notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Infant/Pediatric Feeding', type: 'NewUI', notesField: 'Notes', testNotes: 'Test infant feeding notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Instrumental Swallow Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test instrumental swallow notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Intelligibility Ratings', type: 'NewUI', notesField: 'Notes', testNotes: 'Test intelligibility notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Knee', type: 'NewUI', notesField: 'Notes', testNotes: 'Test knee evaluation', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Lower Extremity Functional Scale', type: 'NewUI', notesField: 'Notes', testNotes: 'Test LEFS notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Lysholm Knee Score', type: 'NewUI', notesField: 'Notes', testNotes: 'Test lysholm notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Mental Status', type: 'NewUI', notesField: 'Notes', testNotes: 'Test mental status notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Mini BESTest', displayName: 'Mini-BESTest', type: 'NewUI', notesField: 'Notes', testNotes: 'Test mini BESTest notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Modified Falls Efficacy Scale', type: 'NewUI', notesField: 'Notes', testNotes: 'Test MFES notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Motion Sensitivity Score', type: 'NewUI', notesField: 'Notes', testNotes: 'Test motion sensitivity notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Neck Disability Index', type: 'NewUI', notesField: 'Notes', testNotes: 'Test NDI notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Neuromotor System', type: 'NewUI', notesField: 'Notes', testNotes: 'Test neuromotor notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Oral Motor Exam', type: 'NewUI', notesField: 'Notes', testNotes: 'Test oral motor notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'OT Neuro Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test OT neuro eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'OT Ortho Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test OT ortho eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Patient History', type: 'NewUI', notesField: 'Notes', testNotes: 'Test patient history notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Patient Profile', type: 'NewUI', notesField: 'Notes', testNotes: 'Test patient profile notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Pediatric Articulation and Phonology', type: 'NewUI', notesField: 'Notes', testNotes: 'Test pediatric artic notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Perceptual Analysis of Voice', displayName: 'Perceptual Analysis Of Voice', type: 'NewUI', notesField: 'Notes', testNotes: 'Test voice analysis notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Physical Findings', type: 'NewUI', notesField: 'Notes', testNotes: 'Test physical findings notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Posture', type: 'NewUI', notesField: 'Notes', testNotes: 'Test posture notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Praxis', type: 'NewUI', notesField: 'Notes', testNotes: 'Test praxis notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Preschool/School Age Language', type: 'NewUI', notesField: 'Notes', testNotes: 'Test language notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Quick DASH Outcome Measure', type: 'NewUI', notesField: 'Notes', testNotes: 'Test Quick DASH notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Sensation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test sensation notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Sensory Processing', type: 'NewUI', notesField: 'Notes', testNotes: 'Test sensory processing notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Shoulder', type: 'NewUI', notesField: 'Notes', testNotes: 'Test shoulder notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Spine', type: 'NewUI', notesField: 'Notes', testNotes: 'Test spine notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Splint Evaluation', type: 'NewUI', notesField: 'Notes', testNotes: 'Test splint eval notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Standardized Tests', type: 'NewUI', notesField: 'Notes', testNotes: 'Test standardized tests notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Subjective', type: 'NewUI', notesField: 'Notes', testNotes: 'Test subjective notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Tinetti Balance Assessment', type: 'NewUI', notesField: 'Notes', testNotes: 'Test tinetti notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Treatment', type: 'NewUI', notesField: 'Notes', testNotes: 'Test treatment notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Vestibular', type: 'NewUI', notesField: 'Notes', testNotes: 'Test vestibular notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Videostroboscopy', type: 'NewUI', notesField: 'Notes', testNotes: 'Test videostroboscopy notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Vision Assessment', type: 'NewUI', notesField: 'Notes', testNotes: 'Test vision assessment notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Vital Signs', type: 'NewUI', notesField: 'Notes', testNotes: 'Test vital signs notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Voice Diagnostic Therapy Probes', displayName: 'Diagnostic Therapy Probes - Voice', type: 'NewUI', notesField: 'Notes', testNotes: 'Test voice therapy probes notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Voice Handicap Index', type: 'NewUI', notesField: 'Notes', testNotes: 'Test VHI notes', tags: ['@Redoc', '@DocViewer'] },
  { name: 'Wrist', type: 'NewUI', notesField: 'Notes', testNotes: 'Test wrist notes', tags: ['@Redoc', '@DocViewer'] },
];

/**
 * OldUI Document configurations (23 documents)
 */
export const OldUIDocuments: DocumentTestConfig[] = [
  { name: 'Allergy List', type: 'OldUI', notesField: 'Notes', testNotes: 'Test allergy notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Assessment', type: 'OldUI', notesField: 'Notes', testNotes: 'Test assessment notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Berg Balance Scale', type: 'OldUI', notesField: 'Notes', testNotes: 'Test berg balance notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Coordination', type: 'OldUI', notesField: 'Notes', testNotes: 'Test coordination notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 1', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 1 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 2', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 2 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 3', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 3 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 4', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 4 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 5', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 5 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 6', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 6 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 7', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 7 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 8', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 8 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 9', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 9 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Custom Form 10', type: 'OldUI', notesField: 'Notes', testNotes: 'Test custom form 10 notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Dizziness Handicap Inventory', type: 'OldUI', notesField: 'Notes', testNotes: 'Test DHI notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Fall Risk Assessment', type: 'OldUI', notesField: 'Notes', testNotes: 'Test fall risk notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Medical History', type: 'OldUI', notesField: 'Notes', testNotes: 'Test medical history notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Oswestry Disability Index', type: 'OldUI', notesField: 'Notes', testNotes: 'Test ODI notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Pain Assessment', type: 'OldUI', notesField: 'Notes', testNotes: 'Test pain assessment notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Patient Communication', type: 'OldUI', notesField: 'Notes', testNotes: 'Test patient communication notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Physical Exam', type: 'OldUI', notesField: 'Notes', testNotes: 'Test physical exam notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Plan', type: 'OldUI', notesField: 'Notes', testNotes: 'Test plan notes', tags: ['@Redoc', '@oldDoc'] },
  { name: 'Swallowing', type: 'OldUI', notesField: 'Notes', testNotes: 'Test swallowing notes', tags: ['@Redoc', '@oldDoc'] },
];

/**
 * All documents combined
 */
export const AllDocuments: DocumentTestConfig[] = [...NewUIDocuments, ...OldUIDocuments];

/**
 * Get display name for a document (handles name mappings)
 */
export function getDocumentDisplayName(documentName: string): string {
  return DocumentNameMappings[documentName] || documentName;
}
