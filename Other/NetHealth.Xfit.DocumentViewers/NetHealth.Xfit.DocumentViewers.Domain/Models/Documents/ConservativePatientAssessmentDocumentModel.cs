using System;

using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   

    public class ConservativePatientAssessmentDocumentModel : BaseDocumentModel
    {
        public int? ConservativePatientAssessmentInstanceID { get; set; }
        public bool NutritionalSupport { get; set; }
        public bool NotRevascularizationCandidate { get; set; }
        public string NotRevascularizationCandidateReason { get; set; }
        public bool SurgicalProcedureNotAccepted { get; set; }
        public string SurgicalProcedureDescription { get; set; }
        public bool SurgicalProcedureNotAcceptedMedicalStatus { get; set; }
        public bool SurgicalProcedureNotAcceptedPatientDeclined { get; set; }
        public bool RemarkableOrComplexCoMorbidities { get; set; }
        public string MorbiditiesDescription { get; set; }
        public bool UnableToAdhereConservativePlanSelected { get; set; }
        public bool UnableToAdhereAggressivePlanSelected { get; set; }
        public bool TerminalIllnessDiagnosis { get; set; }
        public string TerminalIllnessDiagnosisDescription { get; set; }
        public bool UnresponsiveToExternalStimuli { get; set; }
        public bool HealingNotExpectedOutcomeGoal { get; set; }
        public string HealingNotExpectedOutcomeGoalReason { get; set; }
        public bool WoundCarePlanReviewedAndAgreedTo { get; set; }
        public WoundCareApproach? WoundCareApproach { get; set; }

        public ConservativePatientAssessmentDocumentModel()
        {
            NutritionalSupport = false;
            NotRevascularizationCandidate = false;
            NotRevascularizationCandidateReason = string.Empty;
            SurgicalProcedureNotAccepted = false;
            SurgicalProcedureDescription = string.Empty;
            RemarkableOrComplexCoMorbidities = false;
            MorbiditiesDescription = string.Empty;
            UnableToAdhereConservativePlanSelected = false;
            UnableToAdhereAggressivePlanSelected = false;
            TerminalIllnessDiagnosis = false;
            TerminalIllnessDiagnosisDescription = string.Empty;
            UnresponsiveToExternalStimuli = false;
            HealingNotExpectedOutcomeGoal = false;
            HealingNotExpectedOutcomeGoalReason = string.Empty;
            WoundCarePlanReviewedAndAgreedTo = false;
        }
    }

    public enum WoundCareApproach
    {
        Aggressive = 0,
        Palliative = 1,
        Complex = 2
    }
}
