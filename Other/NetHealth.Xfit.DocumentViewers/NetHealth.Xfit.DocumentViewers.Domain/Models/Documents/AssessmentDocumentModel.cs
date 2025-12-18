using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AssessmentDocumentModel : BaseDocumentModel
    {
        public int? AssessmentId { get; set; }

        public List<AssessmentDiagnosisModel> Diagnoses { get; set; }

        [Display(Name = "Assessment")]
        public string AssessmentAnalysis { get; set; }
        public int? PrognosisId { get; set; }
        [Display(Name = "Prognosis")]
        public string Prognosis { get; set; }
        [Display(Name = "Safety Concerns Comments")]
        public string SafetyConcerns { get; set; }
        public string PatientAdherence { get; set; }
        public string PatientAdherenceOther { get; set; }
        public int? PainLevel { get; set; }
        public List<BillingFLRGCodeCategoryModel> FLRGCodeCategories { get; set; }
        [Display(Name = "Functional Limitation Reporting (FLR) Comments")]
        public string FLRComments { get; set; }
        public bool FLRReported { get; set; }
        public bool OneTimeDischargeCode { get; set; }
        public int? FirstFLRBillingVisitId { get; set; }
        public List<SafetyConcernTypesModel> SafetyConcernsTypes { get; set; }
        public bool UpdateClaim { get; set; }
        
        // Progress reporting dates
        public DateTime? ProgressReportStartDate { get; set; }
        public DateTime? ProgressReportEndDate { get; set; }

        public AssessmentDocumentModel()
        {
            Diagnoses = new List<AssessmentDiagnosisModel>();
            FLRGCodeCategories = new List<BillingFLRGCodeCategoryModel>();
            SafetyConcernsTypes = new List<SafetyConcernTypesModel>();
        }

        #region Visibility Properties

        // Main sections visibility
        public bool ShouldShowDiagnoses => Diagnoses?.Count > 0;
        public bool ShouldShowAssessment => !string.IsNullOrWhiteSpace(AssessmentAnalysis);  
        public bool ShouldShowProgressReporting => ProgressReportStartDate.HasValue && ProgressReportEndDate.HasValue;
        public bool ShouldShowFLRCategories => HasActiveFLRCategories;
        public bool ShouldShowFLRComments => !string.IsNullOrWhiteSpace(FLRComments);
        public bool ShouldShowPrognosis => !string.IsNullOrWhiteSpace(Prognosis);
        public bool ShouldShowSafetyConcernsTypes => SafetyConcernsTypes?.Count > 0;
        public bool ShouldShowSafetyConcerns => !string.IsNullOrWhiteSpace(SafetyConcerns);
        public bool ShouldShowPatientAdherence => !string.IsNullOrWhiteSpace(PatientAdherence);
        public bool ShouldShowPainLevel => PainLevel.HasValue;

        // Safety concerns sub-sections
        public bool ShouldShowCognitiveConcerns => SafetyConcernsTypes?.Any(c => c.ConcernType == "Cognitive") == true;
        public bool ShouldShowLanguageConcerns => SafetyConcernsTypes?.Any(c => c.ConcernType == "Language") == true;
        public bool ShouldShowSpeechConcerns => SafetyConcernsTypes?.Any(c => c.ConcernType == "Speech") == true;
        public bool ShouldShowSwallowingConcerns => SafetyConcernsTypes?.Any(c => c.ConcernType == "Swallowing") == true;
        public bool ShouldShowVoiceConcerns => SafetyConcernsTypes?.Any(c => c.ConcernType == "Voice") == true;

        // Diagnosis helpers
        public bool HasDiagnosesWithOnsetDates => Diagnoses?.Any(d => d.OnsetDate.HasValue && d.OnsetDate != DateTime.MinValue) == true;

        // FLR helpers - this would need to be implemented based on the business logic from the legacy viewer
        private bool HasActiveFLRCategories => FLRGCodeCategories?.Count > 0; // Simplified for now

        // Computed properties with Display attributes for safety concerns
        [Display(Name = "Cognitive")]
        public string CognitiveConcernText => GetCognitiveConcernText();

        [Display(Name = "Language")]
        public string LanguageConcernText => GetLanguageConcernText();

        [Display(Name = "Speech")]
        public string SpeechConcernText => GetSpeechConcernText();

        [Display(Name = "Swallowing")]
        public string SwallowingConcernText => GetSwallowingConcernText();

        [Display(Name = "Voice")]
        public string VoiceConcernText => GetVoiceConcernText();

        [Display(Name = "Patient Adherence")]
        public string PatientAdherenceText => GetPatientAdherenceText();

        // Helper methods for getting safety concern texts
        public string GetCognitiveConcernText()
        {
            var concerns = SafetyConcernsTypes?.Where(c => c.ConcernType == "Cognitive").ToList();
            return concerns?.Count > 0 ? string.Join(", ", concerns.Select(c => c.ConcernText)) : string.Empty;
        }

        public string GetLanguageConcernText()
        {
            var concerns = SafetyConcernsTypes?.Where(c => c.ConcernType == "Language").ToList();
            return concerns?.Count > 0 ? string.Join(", ", concerns.Select(c => c.ConcernText)) : string.Empty;
        }

        public string GetSpeechConcernText()
        {
            var concerns = SafetyConcernsTypes?.Where(c => c.ConcernType == "Speech").ToList();
            return concerns?.Count > 0 ? string.Join(", ", concerns.Select(c => c.ConcernText)) : string.Empty;
        }

        public string GetSwallowingConcernText()
        {
            var concerns = SafetyConcernsTypes?.Where(c => c.ConcernType == "Swallowing").ToList();
            return concerns?.Count > 0 ? string.Join(", ", concerns.Select(c => c.ConcernText)) : string.Empty;
        }

        public string GetVoiceConcernText()
        {
            var concerns = SafetyConcernsTypes?.Where(c => c.ConcernType == "Voice").ToList();
            return concerns?.Count > 0 ? string.Join(", ", concerns.Select(c => c.ConcernText)) : string.Empty;
        }

        // Helper to get formatted patient adherence text
        public string GetPatientAdherenceText()
        {
            if (string.IsNullOrWhiteSpace(PatientAdherence))
                return string.Empty;
                
            return PatientAdherence == "Other" && !string.IsNullOrWhiteSpace(PatientAdherenceOther) 
                ? PatientAdherenceOther 
                : PatientAdherence;
        }

        // Helper to get G-Code modifier text
        public static string GetGCodeModifierText(int? modifier)
        {
            if (!modifier.HasValue)
                return string.Empty;

            return modifier switch
            {
                1 => "CH: 0%",
                2 => "CI: At least 1% but less than 20%",
                3 => "CJ: At least 20% but less than 40%",
                4 => "CK: At least 40% but less than 60%",
                5 => "CL: At least 60% but less than 80%",
                6 => "CM: At least 80% but less than 100%",
                7 => "CN: 100%",
                _ => string.Empty
            };
        }

        // Helper to get determined by text for FLR categories
        public static string GetDeterminedByText(BillingFLRGCodeCategoryModel category)
        {
            var determinedBy = "";
            if (category.DeterminedByTool && !string.IsNullOrWhiteSpace(category.DeterminedByToolDescription))
                determinedBy = category.DeterminedByToolDescription;
            
            if (category.DeterminedByJudgement)
            {
                if (!string.IsNullOrWhiteSpace(determinedBy))
                    determinedBy += " and";
                determinedBy += " clinical judgement";
            }
            
            if (!string.IsNullOrWhiteSpace(determinedBy))
                determinedBy += ".";
                
            return determinedBy;
        }

        #endregion
    }


    public class AssessmentDiagnosisModel
    {
        public int? DiagnosisId { get; set; }
        public int? ParentInstanceId { get; set; }

        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime? OnsetDate { get; set; }
        public string Comment { get; set; }

    }

    public class SafetyConcernTypesModel
    {
        public int? ConcernCode { get; set; }
        public string ConcernType { get; set; }
        public string ConcernText { get; set; }
    }
}
