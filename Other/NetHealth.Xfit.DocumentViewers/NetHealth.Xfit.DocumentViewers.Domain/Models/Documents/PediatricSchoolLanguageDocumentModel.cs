
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PediatricSchoolLanguageDocumentModel : BaseDocumentModel
    {
        #region Properties
        [Display(Name = "Show Initial")]
        public bool ShowInitial { get; set; }
        
        [Display(Name = "Show Current")]
        public bool ShowCurrent { get; set; }

        [Display(Name = "Pediatric School Language Patient Instance ID")]
        public int? PediatricSchoolLanguagePatientInstanceID { get; set; }
        
        [Display(Name = "Pre-School")]
        public bool PreSchool { get; set; }
        
        [Display(Name = "School Age")]
        public bool SchoolAge { get; set; }

        #region Expressive Communication Skills

        #region Subjective Report/Observations

        [Display(Name = "Reporter")]
        public string Reporter { get; set; }
        
        [Display(Name = "Primary Means of Communication - None Selected")]
        public bool PrimaryMeansOfCommunicationNone { get; set; }
        
        [Display(Name = "Primary Means of Communication")]
        public List<OptionListBaseModel> PrimaryMeansOfCommunication { get; set; }
        
        [Display(Name = "Primary Means of Communication Comments")]
        public string PrimaryMeansOfCommunicationComment { get; set; }
        
        [Display(Name = "Augmentative Communication - None Selected")]
        public bool AugmentativeCommunicationNone { get; set; }
        
        [Display(Name = "Augmentative Communication")]
        public List<OptionListBaseModel> AugmentativeCommunication { get; set; }
        
        [Display(Name = "Augmentative Communication Comments")]
        public string AugmentativeCommunicationComment { get; set; }
        
        [Display(Name = "Play Stage Observed/Reported - None Selected")]
        public bool PlayStageObservedReportedNone { get; set; }
        
        [Display(Name = "Play Stage Observed/Reported")]
        public List<OptionListBaseModel> PlayStageObservedReported { get; set; }
        
        [Display(Name = "Play Stage Observed/Reported Comments")]
        public string PlayStageObservedReportedComment { get; set; }

        #endregion

        #region Objective

        [Display(Name = "Early Sound Development - Meets Developmental Expectations (None Selected)")]
        public bool EarlySoundObservedMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Early Sound Development - Meets Developmental Expectations")]
        public List<OptionListBaseModel> EarlySoundMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Early Sound Development - Does Not Meet Developmental Expectations (None Selected)")]
        public bool EarlySoundObservedDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Early Sound Development - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> EarlySoundDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Early Sound Development Observed Comments")]
        public string EarlySoundObservedComment { get; set; }

        [Display(Name = "Vocabulary - Meets Developmental Expectations (None Selected)")]
        public bool VocabularyObservedMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Expressive Vocabulary - Meets Developmental Expectations")]
        public List<OptionListBaseModel> VocabularyMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Vocabulary - Does Not Meet Developmental Expectations (None Selected)")]
        public bool VocabularyObservedDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Expressive Vocabulary - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> VocabularyDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Expressive Vocabulary Observed Comments")]
        public string VocabularyObservedComment { get; set; }

        [Display(Name = "Early Grammar/Morphology - Meets Developmental Expectations (None Selected)")]
        public bool EarlyGrammarObservedMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Early Grammar/Morphology - Meets Developmental Expectations")]
        public List<OptionListBaseModel> EarlyGrammarMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Early Grammar/Morphology - Does Not Meet Developmental Expectations (None Selected)")]
        public bool EarlyGrammarObservedDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Early Grammar/Morphology - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> EarlyGrammarDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "MLU")]
        public float? Mlu { get; set; }
        
        [Display(Name = "Meets Developmental Expectations")]
        public bool? MeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Early Grammar/Morphology Observed Comments")]
        public string EarlyGrammarObservedComment { get; set; }

        [Display(Name = "Grammar/Syntax - Meets Developmental Expectations (None Selected)")]
        public bool GrammarSyntaxMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Grammar/Syntax - Meets Developmental Expectations")]
        public List<OptionListBaseModel> GrammarSyntaxMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Grammar/Syntax - Does Not Meet Developmental Expectations (None Selected)")]
        public bool GrammarSyntaxDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Grammar/Syntax - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> GrammarSyntaxDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Grammar/Syntax Comments")]
        public string GrammarSyntaxComment { get; set; }

        [Display(Name = "Pragmatics Production - Meets Developmental Expectations (None Selected)")]
        public bool PragmaticsProductionObservedMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pragmatics Production - Meets Developmental Expectations")]
        public List<OptionListBaseModel> PragmaticsProductionMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pragmatics Production - Does Not Meet Developmental Expectations (None Selected)")]
        public bool PragmaticsProductionObservedDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pragmatics Production - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> PragmaticsProductionDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pragmatics Production Observed Comments")]
        public string PragmaticsProductionObservedComment { get; set; }

        [Display(Name = "Written Mechanics - Meets Developmental Expectations (None Selected)")]
        public bool WrittenMechanicsMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Written Mechanics - Meets Developmental Expectations")]
        public List<OptionListBaseModel> WrittenMechanicsMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Written Mechanics - Does Not Meet Developmental Expectations (None Selected)")]
        public bool WrittenMechanicsDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Written Mechanics - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> WrittenMechanicsDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Written Mechanics Comments")]
        public string WrittenMechanicsComment { get; set; }

        [Display(Name = "Written Expression - Meets Developmental Expectations (None Selected)")]
        public bool WrittenExpressionMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Written Expression - Meets Developmental Expectations")]
        public List<OptionListBaseModel> WrittenExpressionMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Written Expression - Does Not Meet Developmental Expectations (None Selected)")]
        public bool WrittenExpressionDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Written Expression - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> WrittenExpressionDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Written Expression Comments")]
        public string WrittenExpressionComment { get; set; }

        [Display(Name = "Verbal Expression - Meets Developmental Expectations (None Selected)")]
        public bool VerbalExpressionObservedMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Verbal Expression - Meets Developmental Expectations")]
        public List<OptionListBaseModel> VerbalExpressionObservedMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Verbal Expression - Does Not Meet Developmental Expectations (None Selected)")]
        public bool VerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Verbal Expression - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Verbal Expression Observed Comments")]
        public string VerbalExpressionObservedComment { get; set; }

        [Display(Name = "Expressive Standardized Tests")]
        public List<StandardizedTestModel> ExpressiveTests { get; set; }

        #endregion

        #endregion


        #region Receptive Communication Skills

        #region Subjective Report/Observations

        [Display(Name = "Reporter")]
        public string SubjectiveReporter { get; set; }
        
        [Display(Name = "Receptive Vocabulary - Meets Developmental Expectations (None Selected)")]
        public bool ReceptiveVocabularyMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Receptive Vocabulary - Meets Developmental Expectations")]
        public List<OptionListBaseModel> ReceptiveVocabularyMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Receptive Vocabulary - Does Not Meet Developmental Expectations (None Selected)")]
        public bool ReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Receptive Vocabulary - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Receptive Vocabulary Comments")]
        public string ReceptiveVocabularyComment { get; set; }
        
        [Display(Name = "Auditory Comprehension - Meets Developmental Expectations (None Selected)")]
        public bool AuditoryComprehensionMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Auditory Comprehension - Meets Developmental Expectations")]
        public List<OptionListBaseModel> AuditoryComprehensionMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Auditory Comprehension - Does Not Meet Developmental Expectations (None Selected)")]
        public bool AuditoryComprehensionDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Auditory Comprehension - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> AuditoryComprehensionDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Auditory Comprehension Comments")]
        public string AuditoryComprehensionComment { get; set; }
        
        [Display(Name = "Pragmatics Comprehension - Meets Developmental Expectations (None Selected)")]
        public bool PragmaticsComprehensionMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pragmatics Comprehension - Meets Developmental Expectations")]
        public List<OptionListBaseModel> PragmaticsComprehensionMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pragmatics Comprehension - Does Not Meet Developmental Expectations (None Selected)")]
        public bool PragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pragmatics Comprehension - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pragmatics Comprehension Comments")]
        public string PragmaticsComprehensionComment { get; set; }
        
        [Display(Name = "Phonological Awareness - Meets Developmental Expectations (None Selected)")]
        public bool PhonologicalAwarenessMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Phonological Awareness - Meets Developmental Expectations")]
        public List<OptionListBaseModel> PhonologicalAwarenessMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Phonological Awareness - Does Not Meet Developmental Expectations (None Selected)")]
        public bool PhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Phonological Awareness - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Phonological Awareness Comments")]
        public string PhonologicalAwarenessComment { get; set; }
        
        [Display(Name = "Pre-Literacy Skills - Meets Developmental Expectations (None Selected)")]
        public bool PreLiteracySkillsMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pre-Literacy Skills - Meets Developmental Expectations")]
        public List<OptionListBaseModel> PreLiteracySkillsMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pre-Literacy Skills - Does Not Meet Developmental Expectations (None Selected)")]
        public bool PreLiteracySkillsDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Pre-Literacy Skills - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> PreLiteracySkillsDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Pre-Literacy Skills Comments")]
        public string PreLiteracySkillsComment { get; set; }
        
        [Display(Name = "Reading Comprehension - Meets Developmental Expectations (None Selected)")]
        public bool ReadingComprehensionMeetsDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Reading Comprehension - Meets Developmental Expectations")]
        public List<OptionListBaseModel> ReadingComprehensionMeetsDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Reading Comprehension - Does Not Meet Developmental Expectations (None Selected)")]
        public bool ReadingComprehensionDoesNotMeetDevelopmentalExpectationsNone { get; set; }
        
        [Display(Name = "Reading Comprehension - Does Not Meet Developmental Expectations")]
        public List<OptionListBaseModel> ReadingComprehensionDoesNotMeetDevelopmentalExpectations { get; set; }
        
        [Display(Name = "Reading Comprehension Comments")]
        public string ReadingComprehensionComment { get; set; }

        #endregion

        #region Objective

        [Display(Name = "Receptive Standardized Tests")]
        public List<StandardizedTestModel> ReceptiveTests { get; set; }

        #endregion

        #endregion



        // Inherited properties flags
        [Display(Name = "Reporter Inherited")]
        public bool ReporterInherrited { get; set; }
        
        [Display(Name = "Primary Means of Communication Inherited")]
        public bool PrimaryMeansOfCommunicationInherrited { get; set; }
        
        [Display(Name = "Augmentative Communication Inherited")]
        public bool AugmentativeCommunicationInherrited { get; set; }
        
        [Display(Name = "Play Stage Observed/Reported Inherited")]
        public bool PlayStageObservedReportedInherrited { get; set; }
        
        [Display(Name = "Early Sound Meets Developmental Expectations Inherited")]
        public bool EarlySoundMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Early Sound Does Not Meet Developmental Expectations Inherited")]
        public bool EarlySoundDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Vocabulary Meets Developmental Expectations Inherited")]
        public bool VocabularyMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Vocabulary Does Not Meet Developmental Expectations Inherited")]
        public bool VocabularyDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Early Grammar Meets Developmental Expectations Inherited")]
        public bool EarlyGrammarMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Early Grammar Does Not Meet Developmental Expectations Inherited")]
        public bool EarlyGrammarDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pragmatics Production Meets Developmental Expectations Inherited")]
        public bool PragmaticsProductionMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pragmatics Production Does Not Meet Developmental Expectations Inherited")]
        public bool PragmaticsProductionDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Receptive Vocabulary Meets Developmental Expectations Inherited")]
        public bool ReceptiveVocabularyMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Receptive Vocabulary Does Not Meet Developmental Expectations Inherited")]
        public bool ReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Receptive Abilities Meets Developmental Expectations Inherited")]
        public bool ReceptiveAbilitiesMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Receptive Abilities Does Not Meet Developmental Expectations Inherited")]
        public bool ReceptiveAbilitiesDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pragmatics Comprehension Meets Developmental Expectations Inherited")]
        public bool PragmaticsComprehensionMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pragmatics Comprehension Does Not Meet Developmental Expectations Inherited")]
        public bool PragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Phonological Awareness Meets Developmental Expectations Inherited")]
        public bool PhonologicalAwarenessMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Phonological Awareness Does Not Meet Developmental Expectations Inherited")]
        public bool PhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pre-Literacy Skills Meets Developmental Expectations Inherited")]
        public bool PreLiteracySkillsMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Pre-Literacy Skills Does Not Meet Developmental Expectations Inherited")]
        public bool PreLiteracySkillsDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Auditory Comprehension Meets Developmental Expectations Inherited")]
        public bool AuditoryComprehensionMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Auditory Comprehension Does Not Meet Developmental Expectations Inherited")]
        public bool AuditoryComprehensionDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Auditory Comprehension Comments Inherited")]
        public bool AuditoryComprehensionCommentInherrited { get; set; }

        [Display(Name = "Written Mechanics Meets Developmental Expectations Inherited")]
        public bool WrittenMechanicsMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Written Mechanics Does Not Meet Developmental Expectations Inherited")]
        public bool WrittenMechanicsDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Written Mechanics Comments Inherited")]
        public bool WrittenMechanicsCommentInherrited { get; set; }
        
        [Display(Name = "Written Expression Meets Developmental Expectations Inherited")]
        public bool WrittenExpressionMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Written Expression Does Not Meet Developmental Expectations Inherited")]
        public bool WrittenExpressionDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Written Expression Comments Inherited")]
        public bool WrittenExpressionCommentInherrited { get; set; }

        [Display(Name = "Grammar/Syntax Meets Developmental Expectations Inherited")]
        public bool GrammarSyntaxMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Grammar/Syntax Does Not Meet Developmental Expectations Inherited")]
        public bool GrammarSyntaxDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Grammar/Syntax Comments Inherited")]
        public bool GrammarSyntaxCommentInherrited { get; set; }
        
        [Display(Name = "Reading Comprehension Meets Developmental Expectations Inherited")]
        public bool ReadingComprehensionMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Reading Comprehension Does Not Meet Developmental Expectations Inherited")]
        public bool ReadingComprehensionDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Reading Comprehension Comments Inherited")]
        public bool ReadingComprehensionCommentInherrited { get; set; }

        [Display(Name = "Verbal Expression Meets Developmental Expectations Inherited")]
        public bool VerbalExpressionObservedMeetsDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Verbal Expression Does Not Meet Developmental Expectations Inherited")]
        public bool VerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsInherrited { get; set; }
        
        [Display(Name = "Verbal Expression Comments Inherited")]
        public bool VerbalExpressionObservedCommentInherrited { get; set; }

        // Section visibility properties based on age group and data
        public bool ShouldShowPreSchoolSections => PreSchool;
        public bool ShouldShowSchoolAgeSections => SchoolAge;
        
        // Helper method to check if developmental expectation section has any data
        private bool HasDevelopmentalData(List<OptionListBaseModel> meets, List<OptionListBaseModel> doesNotMeet, 
            bool meetsNone, bool doesNotMeetNone, string comments)
        {
            return (meets?.Any() == true || meetsNone) || 
                   (doesNotMeet?.Any() == true || doesNotMeetNone) || 
                   !string.IsNullOrWhiteSpace(comments);
        }

        public bool ShouldShowEarlySoundDevelopment => 
            ShouldShowPreSchoolSections && 
            HasDevelopmentalData(EarlySoundMeetsDevelopmentalExpectations, 
                EarlySoundDoesNotMeetDevelopmentalExpectations,
                EarlySoundObservedMeetsDevelopmentalExpectationsNone,
                EarlySoundObservedDoesNotMeetDevelopmentalExpectationsNone,
                EarlySoundObservedComment);

        public bool ShouldShowVocabularySection => 
            HasDevelopmentalData(VocabularyMeetsDevelopmentalExpectations, 
                VocabularyDoesNotMeetDevelopmentalExpectations,
                VocabularyObservedMeetsDevelopmentalExpectationsNone,
                VocabularyObservedDoesNotMeetDevelopmentalExpectationsNone,
                VocabularyObservedComment);

        public bool ShouldShowEarlyGrammarSection => 
            ShouldShowPreSchoolSections && 
            (HasDevelopmentalData(EarlyGrammarMeetsDevelopmentalExpectations, 
                EarlyGrammarDoesNotMeetDevelopmentalExpectations,
                EarlyGrammarObservedMeetsDevelopmentalExpectationsNone,
                EarlyGrammarObservedDoesNotMeetDevelopmentalExpectationsNone,
                EarlyGrammarObservedComment) || 
             Mlu.HasValue || 
             MeetsDevelopmentalExpectations.HasValue);

        public bool ShouldShowGrammarSyntaxSection => 
            ShouldShowSchoolAgeSections && 
            HasDevelopmentalData(GrammarSyntaxMeetsDevelopmentalExpectations, 
                GrammarSyntaxDoesNotMeetDevelopmentalExpectations,
                GrammarSyntaxMeetsDevelopmentalExpectationsNone,
                GrammarSyntaxDoesNotMeetDevelopmentalExpectationsNone,
                GrammarSyntaxComment);

        public bool ShouldShowPragmaticsProductionSection => 
            HasDevelopmentalData(PragmaticsProductionMeetsDevelopmentalExpectations, 
                PragmaticsProductionDoesNotMeetDevelopmentalExpectations,
                PragmaticsProductionObservedMeetsDevelopmentalExpectationsNone,
                PragmaticsProductionObservedDoesNotMeetDevelopmentalExpectationsNone,
                PragmaticsProductionObservedComment);

        public bool ShouldShowWrittenMechanicsSection => 
            ShouldShowSchoolAgeSections && 
            HasDevelopmentalData(WrittenMechanicsMeetsDevelopmentalExpectations, 
                WrittenMechanicsDoesNotMeetDevelopmentalExpectations,
                WrittenMechanicsMeetsDevelopmentalExpectationsNone,
                WrittenMechanicsDoesNotMeetDevelopmentalExpectationsNone,
                WrittenMechanicsComment);

        public bool ShouldShowWrittenExpressionSection => 
            ShouldShowSchoolAgeSections && 
            HasDevelopmentalData(WrittenExpressionMeetsDevelopmentalExpectations, 
                WrittenExpressionDoesNotMeetDevelopmentalExpectations,
                WrittenExpressionMeetsDevelopmentalExpectationsNone,
                WrittenExpressionDoesNotMeetDevelopmentalExpectationsNone,
                WrittenExpressionComment);

        public bool ShouldShowVerbalExpressionSection => 
            ShouldShowSchoolAgeSections && 
            HasDevelopmentalData(VerbalExpressionObservedMeetsDevelopmentalExpectations, 
                VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations,
                VerbalExpressionObservedMeetsDevelopmentalExpectationsNone,
                VerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsNone,
                VerbalExpressionObservedComment);

        public bool ShouldShowReceptiveVocabularySection => 
            ShouldShowPreSchoolSections && 
            HasDevelopmentalData(ReceptiveVocabularyMeetsDevelopmentalExpectations, 
                ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations,
                ReceptiveVocabularyMeetsDevelopmentalExpectationsNone,
                ReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsNone,
                ReceptiveVocabularyComment);

        public bool ShouldShowAuditoryComprehensionSection => 
            HasDevelopmentalData(AuditoryComprehensionMeetsDevelopmentalExpectations, 
                AuditoryComprehensionDoesNotMeetDevelopmentalExpectations,
                AuditoryComprehensionMeetsDevelopmentalExpectationsNone,
                AuditoryComprehensionDoesNotMeetDevelopmentalExpectationsNone,
                AuditoryComprehensionComment);

        public bool ShouldShowPragmaticsComprehensionSection => 
            HasDevelopmentalData(PragmaticsComprehensionMeetsDevelopmentalExpectations, 
                PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations,
                PragmaticsComprehensionMeetsDevelopmentalExpectationsNone,
                PragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsNone,
                PragmaticsComprehensionComment);

        public bool ShouldShowPhonologicalAwarenessSection => 
            HasDevelopmentalData(PhonologicalAwarenessMeetsDevelopmentalExpectations, 
                PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations,
                PhonologicalAwarenessMeetsDevelopmentalExpectationsNone,
                PhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsNone,
                PhonologicalAwarenessComment);

        public bool ShouldShowPreLiteracySection => 
            ShouldShowPreSchoolSections && 
            HasDevelopmentalData(PreLiteracySkillsMeetsDevelopmentalExpectations, 
                PreLiteracySkillsDoesNotMeetDevelopmentalExpectations,
                PreLiteracySkillsMeetsDevelopmentalExpectationsNone,
                PreLiteracySkillsDoesNotMeetDevelopmentalExpectationsNone,
                PreLiteracySkillsComment);

        public bool ShouldShowReadingComprehensionSection => 
            ShouldShowSchoolAgeSections && 
            HasDevelopmentalData(ReadingComprehensionMeetsDevelopmentalExpectations, 
                ReadingComprehensionDoesNotMeetDevelopmentalExpectations,
                ReadingComprehensionMeetsDevelopmentalExpectationsNone,
                ReadingComprehensionDoesNotMeetDevelopmentalExpectationsNone,
                ReadingComprehensionComment);


        public PediatricSchoolLanguageDocumentModel()
        {
            PrimaryMeansOfCommunication = new List<OptionListBaseModel>();
            AugmentativeCommunication = new List<OptionListBaseModel>();
            PlayStageObservedReported = new List<OptionListBaseModel>();
            EarlySoundMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            EarlySoundDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            VocabularyMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            VocabularyDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            EarlyGrammarMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            EarlyGrammarDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            PragmaticsProductionMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            ReceptiveVocabularyMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            ReceptiveVocabularyDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            PragmaticsComprehensionMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            PragmaticsComprehensionDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            PhonologicalAwarenessMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            PhonologicalAwarenessDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            PreLiteracySkillsMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            PreLiteracySkillsDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            AuditoryComprehensionMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            AuditoryComprehensionDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            WrittenMechanicsMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            WrittenMechanicsDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            WrittenExpressionMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            WrittenExpressionDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            GrammarSyntaxMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            GrammarSyntaxDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();
            ReadingComprehensionMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            ReadingComprehensionDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();

            VerbalExpressionObservedMeetsDevelopmentalExpectations = new List<OptionListBaseModel>();
            VerbalExpressionObservedDoesNotMeetDevelopmentalExpectations = new List<OptionListBaseModel>();

            ExpressiveTests = new List<StandardizedTestModel>();
            ReceptiveTests = new List<StandardizedTestModel>();
        }

        #endregion

    }
}
