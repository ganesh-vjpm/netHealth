using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PediatricArticulationAndPhonologyDocumentModel : BaseDocumentModel
    {
        #region Properties
        [Display(Name = "Document ID")]
        public int? PediatricArticulationAndPhonologyInstanceID { get; set; }
        
        #region Articulation
        [Display(Name = "Formal Assessment")]
        public string formalAssessmentText { get; set; }
        
        public int? formalAssessmentId { get; set; }
        
        [Display(Name = "Other Assessment")]
        public string formalAssessmentOther { get; set; }
        
        [Display(Name = "Raw Score")]
        public string rawScore { get; set; }
        
        [Display(Name = "Standard Score")]
        public string standardScore { get; set; }
        
        [Display(Name = "SS Confidence Level (95% Level)")]
        public string ssConfidenceLevel { get; set; }
        
        [Display(Name = "Percentile")]
        public string Percentile { get; set; }
        #endregion
        
        #region Impact Compensations for Reduced Speech Intelligibility
        [Display(Name = "Impact of/Compensations for Reduced Speech Intelligibility")]
        public List<OptionListBaseModel> ImpactCompensationsReducedSpeechIntelligibility { get; set; }
        
        [Display(Name = "Impact of/Compensations for Reduced Speech Intelligibility Comments")]
        public string ImpactCompensationsReducedSpeechIntelligibilityComments { get; set; }
        #endregion

        //Developmentally Appropriate Patterns
        [Display(Name = "Developmentally Appropriate Error Patterns")]
        public List<DevelopmentallyAppropriateErrorPatternModel> DevelopmentallyAppropriatePatterns { get; set; }
        
        [Display(Name = "Developmentally Appropriate Error Patterns Comments")]
        public string DevelopmentallyAppropriateComments { get; set; }

        //Dialectically Appropriate Articulation
        [Display(Name = "Dialectically Appropriate Articulation Patterns")]
        public List<DialecticallyAppropriateArticulationPatternModel> DialecticallyAppropriatePatterns { get; set; }
        
        [Display(Name = "Dialectically Appropriate Articulation Patterns Comments")]
        public string DialecticallyAppropriateComments { get; set; }

        //Developmentally Inappropriate Patterns
        [Display(Name = "Developmentally Inappropriate Error Patterns")]
        public List<DevelopmentallyInappropriateErrorPatternModel> DevelopmentallyInappropriatePatterns { get; set; }
        
        [Display(Name = "Developmentally Inappropriate Error Patterns Comments")]
        public string DevelopmentallyInappropriateComments { get; set; }

        //Phonetic Inventory
        [Display(Name = "Initial Phoneme")]
        public string PhoneticInventoryInitialPhoneme { get; set; }
        
        [Display(Name = "Medial Phoneme")]
        public string PhoneticInventoryMedialPhoneme { get; set; }
        
        [Display(Name = "Final Phoneme")]
        public string PhoneticInventoryFinalPhoneme { get; set; }
        
        [Display(Name = "Phonetic Inventory Comments")]
        public string PhoneticInventoryComments { get; set; }

        //Phonological Processes Present
        [Display(Name = "Phonological Processes Present")]
        public List<PhonologicalProcessesPresentModel> PhonologicalProcessesPresent { get; set; }
        
        [Display(Name = "Phonological Processes Present Comments")]
        public string PhonologicalProcessesComments { get; set; }

        //Atypical Phonological Processes
        [Display(Name = "Deletion of Initial Consonants")]
        public bool? DeletionOfInitialConsonants { get; set; }
        
        [Display(Name = "Glottal Replacement")]
        public bool? GlottalReplacement { get; set; }
        
        [Display(Name = "Backing (to Velars)")]
        public bool? BackingToVelars { get; set; }

        public bool DevelopmentallyAppropriatePatternsInherited { get; set; }
        public bool DialecticallyAppropriatePatternsInherited { get; set; }
        public bool DevelopmentallyInappropriatePatternsInherited { get; set; }
        public bool PhonologicalProcessesPresentInherited { get; set; }

        public bool PhoneticInventoryInitialPhonemeInherited { get; set; }
        public bool PhoneticInventoryMedialPhonemeInherited { get; set; }
        public bool PhoneticInventoryFinalPhonemeInherited { get; set; }

        // Computed properties for complex logic
        [Display(Name = "Formal Assessment")]
        public string FormalAssessmentDisplay => 
            !string.IsNullOrWhiteSpace(formalAssessmentOther) ? formalAssessmentOther : formalAssessmentText;

        // Section visibility properties
        public bool ShouldShowScoreSummary => 
            !string.IsNullOrWhiteSpace(rawScore) || 
            !string.IsNullOrWhiteSpace(standardScore) || 
            !string.IsNullOrWhiteSpace(ssConfidenceLevel) || 
            !string.IsNullOrWhiteSpace(Percentile);

        public bool ShouldShowArticulation => ShouldShowScoreSummary || !string.IsNullOrWhiteSpace(FormalAssessmentDisplay);

		public bool ShouldShowImpactCompensations => 
            ImpactCompensationsReducedSpeechIntelligibility?.Any() == true || 
            !string.IsNullOrWhiteSpace(ImpactCompensationsReducedSpeechIntelligibilityComments);

        public bool ShouldShowDevelopmentallyAppropriatePatterns => 
            DevelopmentallyAppropriatePatterns?.Any() == true || 
            !string.IsNullOrWhiteSpace(DevelopmentallyAppropriateComments);

        public bool ShouldShowDialecticallyAppropriatePatterns => 
            DialecticallyAppropriatePatterns?.Any() == true || 
            !string.IsNullOrWhiteSpace(DialecticallyAppropriateComments);

        public bool ShouldShowDevelopmentallyInappropriatePatterns => 
            DevelopmentallyInappropriatePatterns?.Any() == true || 
            !string.IsNullOrWhiteSpace(DevelopmentallyInappropriateComments);

        public bool ShouldShowPhoneticInventory => 
            !string.IsNullOrWhiteSpace(PhoneticInventoryInitialPhoneme) || 
            !string.IsNullOrWhiteSpace(PhoneticInventoryMedialPhoneme) || 
            !string.IsNullOrWhiteSpace(PhoneticInventoryFinalPhoneme) || 
            !string.IsNullOrWhiteSpace(PhoneticInventoryComments);

        public bool ShouldShowPhonologicalProcesses => 
            PhonologicalProcessesPresent?.Any() == true || 
            !string.IsNullOrWhiteSpace(PhonologicalProcessesComments);

        public bool ShouldShowAtypicalPhonologicalProcesses => 
            DeletionOfInitialConsonants.HasValue || 
            GlottalReplacement.HasValue || 
            BackingToVelars.HasValue;

        public bool ShouldShowErrorAnalysis =>
            ShouldShowDevelopmentallyAppropriatePatterns || ShouldShowDialecticallyAppropriatePatterns ||
            ShouldShowDevelopmentallyInappropriatePatterns || ShouldShowPhoneticInventory || ShouldShowPhonologicalProcesses ||
            ShouldShowAtypicalPhonologicalProcesses || !string.IsNullOrEmpty(PhonologicalProcessesComments);


		// HashSet properties for grouped word positions - using backing fields for stateful tracking
		private HashSet<string> _processedDevAppropriatePositions;
        private HashSet<string> _processedDialectPositions;
        private HashSet<string> _processedDevInappropriatePositions;

        public HashSet<string> ProcessedDevelopmentallyAppropriatePositions => 
            _processedDevAppropriatePositions ??= new HashSet<string>();

        public HashSet<string> ProcessedDialecticallyAppropriatePositions => 
            _processedDialectPositions ??= new HashSet<string>();

        public HashSet<string> ProcessedDevelopmentallyInappropriatePositions => 
            _processedDevInappropriatePositions ??= new HashSet<string>();

        // Helper methods to check if a position should be displayed
        public bool ShouldDisplayDevelopmentallyAppropriatePosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position)) return false;
            if (ProcessedDevelopmentallyAppropriatePositions.Contains(position)) return false;
            ProcessedDevelopmentallyAppropriatePositions.Add(position);
            return true;
        }

        public bool ShouldDisplayDialecticallyAppropriatePosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position)) return false;
            if (ProcessedDialecticallyAppropriatePositions.Contains(position)) return false;
            ProcessedDialecticallyAppropriatePositions.Add(position);
            return true;
        }

        public bool ShouldDisplayDevelopmentallyInappropriatePosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position)) return false;
            if (ProcessedDevelopmentallyInappropriatePositions.Contains(position)) return false;
            ProcessedDevelopmentallyInappropriatePositions.Add(position);
            return true;
        }


        public PediatricArticulationAndPhonologyDocumentModel()
        {
            DevelopmentallyAppropriatePatterns = new List<DevelopmentallyAppropriateErrorPatternModel>();
            DialecticallyAppropriatePatterns = new List<DialecticallyAppropriateArticulationPatternModel>();
            DevelopmentallyInappropriatePatterns = new List<DevelopmentallyInappropriateErrorPatternModel>();
            PhonologicalProcessesPresent = new List<PhonologicalProcessesPresentModel>();
        }

        #endregion

    }


    public class DevelopmentallyAppropriateErrorPatternModel
    {
        public int DevelopmentallyAppropriateErrorPatternID { get; set; }
        public int PediatricSpeechPatientInstanceID { get; set; }
        
        [Display(Name = "Word Position")]
        public string WordPosition { get; set; }
        
        [Display(Name = "Production Error")]
        public string ProductionError { get; set; }
        
        [Display(Name = "Target Word")]
        public string TargetWord { get; set; }
        
        [Display(Name = "Expected Age Years")]
        public int? ExpectedAgeYears { get; set; }
        
        [Display(Name = "Expected Age Months")]
        public int? ExpectedAgeMonths { get; set; }

        // Computed property for age formatting
        [Display(Name = "Expected Age of Acquisition")]
        public string ExpectedAgeDisplay
        {
            get
            {
                var result = string.Empty;
                if (ExpectedAgeYears.HasValue)
                {
                    result = $"{ExpectedAgeYears} Yrs";
                }
                if (ExpectedAgeMonths.HasValue)
                {
                    if (!string.IsNullOrEmpty(result))
                    {
                        result += $" {ExpectedAgeMonths} Months";
                    }
                    else
                    {
                        result = $"{ExpectedAgeMonths} Months";
                    }
                }
                return result;
            }
        }

    }

    public class DialecticallyAppropriateArticulationPatternModel
    {
        public int DialecticallyAppropriateArticulationPatternID { get; set; }
        public int PediatricSpeechPatientInstanceID { get; set; }
        
        [Display(Name = "Word Position")]
        public string WordPosition { get; set; }
        
        [Display(Name = "Production Pattern")]
        public string ProductionPattern { get; set; }
        
        public string ProductionPatternId { get; set; }
        
        [Display(Name = "Production Pattern Other")]
        public string ProductionPatternOther { get; set; }
        
        [Display(Name = "Target Word")]
        public string TargetWord { get; set; }
        
        // Computed property for handling "Other" logic
        [Display(Name = "Production Pattern")]
        public string ProductionPatternDisplay => 
            !string.IsNullOrWhiteSpace(ProductionPattern) && ProductionPattern.Equals("Other", StringComparison.InvariantCultureIgnoreCase) 
                ? ProductionPatternOther 
                : ProductionPattern;
    }

    public class DevelopmentallyInappropriateErrorPatternModel
    {
        public int DevelopmentallyInappropriateErrorPatternID { get; set; }
        public int PediatricSpeechPatientInstanceID { get; set; }
        
        [Display(Name = "Word Position")]
        public string WordPosition { get; set; }
        
        [Display(Name = "Production Error")]
        public string ProductionError { get; set; }
        
        [Display(Name = "Target Word")]
        public string TargetWord { get; set; }
        
        [Display(Name = "Expected Age Years")]
        public int? ExpectedAgeYears { get; set; }
        
        [Display(Name = "Expected Age Months")]
        public int? ExpectedAgeMonths { get; set; }
        
        [Display(Name = "Stimulability")]
        public bool? Stimulability { get; set; }
        
        // Computed property for age formatting
        [Display(Name = "Expected Age of Acquisition")]
        public string ExpectedAgeDisplay
        {
            get
            {
                var result = string.Empty;
                if (ExpectedAgeYears.HasValue)
                {
                    result = $"{ExpectedAgeYears} Yrs";
                }
                if (ExpectedAgeMonths.HasValue)
                {
                    if (!string.IsNullOrEmpty(result))
                    {
                        result += $" {ExpectedAgeMonths} Months";
                    }
                    else
                    {
                        result = $"{ExpectedAgeMonths} Months";
                    }
                }
                return result;
            }
        }
    }

    public class PhonologicalProcessesPresentModel
    {
        public int PhonologicalProcessesPresentID { get; set; }
        public int PediatricSpeechPatientInstanceID { get; set; }
        public string PhonologicalProcessSelectionID { get; set; }
        
        [Display(Name = "Typical Phonological Processes Characteristic")]
        public string TypicalPhonologiccalProcessesCharacteristic { get; set; }
        
        [Display(Name = "Phonological Process Persists Beyond Expected Age")]
        public bool? PhonologicalProcessPersists { get; set; }
    }
}
