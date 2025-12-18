

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FallRiskAssessmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Unable to perform assessment")]
        public bool UnableToPerformAssessment { get; set; }
        
        [Display(Name = "Patient is not ambulatory")]
        public bool PatientNotAmbulatory { get; set; }
        
        [Display(Name = "Bed Ridden")]
        public bool BedRidden { get; set; }
        
        [Display(Name = "Immobile")]
        public bool Immobile { get; set; }
        
        [Display(Name = "Confined to a chair or wheelchair")]
        public bool ConfinedToChairOrWheelchair { get; set; }
        
        [Display(Name = "Dependent on helper pushing wheelchair")]
        public bool DependentOnHelperPushingWheelchair { get; set; }
        
        [Display(Name = "Independent or minimal help in wheelchair")]
        public bool IndependentOrMinimalHelpInWheelchair { get; set; }
        
        [Display(Name = "Other")]
        public bool OtherMedicalReason { get; set; }
        
        [Display(Name = "Other medical reason")]
        public string OtherMedicalReasonText { get; set; }
        
        [Display(Name = "History of Falls")]
        public bool? TwoOrMoreFalls { get; set; }
        
        [Display(Name = "Postural blood pressure")]
        public bool PosturalBloodPressure { get; set; }
        
        [Display(Name = "Vision")]
        public bool Vision { get; set; }
        
        [Display(Name = "Home fall hazards")]
        public bool HomeFallHazards { get; set; }
        
        [Display(Name = "Medications")]
        public bool Medications { get; set; }
        
        [Display(Name = "Fear")]
        public bool Fear { get; set; }
        
        [Display(Name = "Musculoskeletal or balance deficits")]
        public bool MusculoskeletalOrBalanceDeficits { get; set; }
        
        [Display(Name = "Other")]
        public bool OtherContributingFactors { get; set; }
        
        [Display(Name = "Other contributing factors")]
        public string OtherContributingFactorsText { get; set; }
        
        public int? FallsPocDocumented { get; set; }
        public int? FallsPocGoals { get; set; }
        public int? FallsPocNoReason { get; set; }
        public string FallsPocReason { get; set; }
        public string FallsPocDescription { get; set; }
        
        [Display(Name = "Falls Plan of Care Comments")]
        public string FallsPocComments { get; set; }

        // Computed properties for complex Falls Plan of Care logic
        [Display(Name = "Falls Plan of Care")]
        public string FallsPocStatus
        {
            get
            {
                if (FallsPocDocumented == 0)
                {
                    if (FallsPocGoals == 0)
                    {
                        return $"Patient has had a falls plan of care documented in the last 12 months. {FallsPocDescription} See goals for falls plan of care.";
                    }
                    else
                    {
                        return $"Patient has had a falls plan of care documented in the last 12 months. {FallsPocDescription}";
                    }
                }
                else if (FallsPocDocumented == 1)
                {
                    if (FallsPocNoReason == 0)
                    {
                        return "Patient has not had a falls plan of care documented in the last 12 months, no reason specified.";
                    }
                    else
                    {
                        return $"Patient has not had a falls plan of care documented in the last 12 months. Reason: {FallsPocReason}";
                    }
                }
                return string.Empty;
            }
        }

        [Display(Name = "History of Falls")]
        public string HistoryOfFallsStatus
        {
            get
            {
                if (TwoOrMoreFalls.HasValue)
                {
                    return TwoOrMoreFalls.Value
                        ? "In the past year the patient has experienced two (2) or more falls, or a fall with an injury."
                        : "In the past year the patient has not experienced two (2) or more falls, or a fall with an injury.";
                }
                return string.Empty;
            }
        }

        public FallRiskAssessmentDocumentModel()
        {
            OtherMedicalReasonText = string.Empty;
            OtherContributingFactorsText = string.Empty;
            FallsPocReason = string.Empty;
            FallsPocDescription = string.Empty;
            FallsPocComments = string.Empty;
        }   
    }
}
