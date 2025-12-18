

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class GeneralAssessmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "General Assessment ID")]
        public int? GeneralAssessmentId { get; set; }

        [Display(Name = "General Observations")]
        public string GeneralObservations { get; set; }

        [Display(Name = "Gross Muscle Strength Functional")]
        public bool GrossMuscleStrengthFunctional { get; set; }

        public int? GrossMuscleStrengthRightUpperExtremity { get; set; }
        public int? GrossMuscleStrengthLeftUpperExtremity { get; set; }
        public int? GrossMuscleStrengthRightLowerExtremity { get; set; }
        public int? GrossMuscleStrengthLeftLowerExtremity { get; set; }

        public bool GrossMuscleStrengthRightUpperExtremityLimited { get; set; }
        public bool GrossMuscleStrengthLeftUpperExtremityLimited { get; set; }
        public bool GrossMuscleStrengthRightLowerExtremityLimited { get; set; }
        public bool GrossMuscleStrengthLeftLowerExtremityLimited { get; set; }

        [Display(Name = "Gross Muscle Strength Comments")]
        public string GrossMuscleStrengthComments { get; set; }

        [Display(Name = "Flexibility Functional")]
        public bool FlexibilityFunctional { get; set; }

        public int? FlexibilityRightUpperExtremity { get; set; }
        public int? FlexibilityLeftUpperExtremity { get; set; }
        public int? FlexibilityRightLowerExtremity { get; set; }
        public int? FlexibilityLeftLowerExtremity { get; set; }

        public bool FlexibilityRightUpperExtremityLimited { get; set; }
        public bool FlexibilityLeftUpperExtremityLimited { get; set; }
        public bool FlexibilityRightLowerExtremityLimited { get; set; }
        public bool FlexibilityLeftLowerExtremityLimited { get; set; }

        [Display(Name = "Flexibility Comments")]
        public string FlexibilityComments { get; set; }

        // Computed properties for complex string building logic
        [Display(Name = "Gross Muscle Strength Functional Status")]
        public string GrossMuscleStrengthFunctionalText => 
            GrossMuscleStrengthFunctional ? "Gross muscle strength is within functional limits." : null;

        [Display(Name = "Right Upper Extremity")]
        public string GrossMuscleStrengthRightUpperText => 
            !GrossMuscleStrengthFunctional ? BuildExtremityText("Right upper extremity", 
                GrossMuscleStrengthRightUpperExtremity, 
                GrossMuscleStrengthRightUpperExtremityLimited, true) : null;

        [Display(Name = "Left Upper Extremity")]
        public string GrossMuscleStrengthLeftUpperText => 
            !GrossMuscleStrengthFunctional ? BuildExtremityText("Left upper extremity", 
                GrossMuscleStrengthLeftUpperExtremity, 
                GrossMuscleStrengthLeftUpperExtremityLimited, true) : null;

        [Display(Name = "Right Lower Extremity")]
        public string GrossMuscleStrengthRightLowerText => 
            !GrossMuscleStrengthFunctional ? BuildExtremityText("Right lower extremity", 
                GrossMuscleStrengthRightLowerExtremity, 
                GrossMuscleStrengthRightLowerExtremityLimited, true) : null;

        [Display(Name = "Left Lower Extremity")]
        public string GrossMuscleStrengthLeftLowerText => 
            !GrossMuscleStrengthFunctional ? BuildExtremityText("Left lower extremity", 
                GrossMuscleStrengthLeftLowerExtremity, 
                GrossMuscleStrengthLeftLowerExtremityLimited, true) : null;

        [Display(Name = "Flexibility Functional Status")]
        public string FlexibilityFunctionalText => 
            FlexibilityFunctional ? "Flexibility is within functional limits." : null;

        [Display(Name = "Right Upper Extremity")]
        public string FlexibilityRightUpperText => 
            !FlexibilityFunctional ? BuildExtremityText("Right upper extremity", 
                FlexibilityRightUpperExtremity, 
                FlexibilityRightUpperExtremityLimited, false) : null;

        [Display(Name = "Left Upper Extremity")]
        public string FlexibilityLeftUpperText => 
            !FlexibilityFunctional ? BuildExtremityText("Left upper extremity", 
                FlexibilityLeftUpperExtremity, 
                FlexibilityLeftUpperExtremityLimited, false) : null;

        [Display(Name = "Right Lower Extremity")]
        public string FlexibilityRightLowerText => 
            !FlexibilityFunctional ? BuildExtremityText("Right lower extremity", 
                FlexibilityRightLowerExtremity, 
                FlexibilityRightLowerExtremityLimited, false) : null;

        [Display(Name = "Left Lower Extremity")]
        public string FlexibilityLeftLowerText => 
            !FlexibilityFunctional ? BuildExtremityText("Left lower extremity", 
                FlexibilityLeftLowerExtremity, 
                FlexibilityLeftLowerExtremityLimited, false) : null;

        // Visibility properties for sections
        public bool ShouldShowGrossMuscleStrengthDetails => 
            !GrossMuscleStrengthFunctional &&
            (!string.IsNullOrWhiteSpace(GrossMuscleStrengthRightUpperText) ||
             !string.IsNullOrWhiteSpace(GrossMuscleStrengthLeftUpperText) ||
             !string.IsNullOrWhiteSpace(GrossMuscleStrengthRightLowerText) ||
             !string.IsNullOrWhiteSpace(GrossMuscleStrengthLeftLowerText));

        public bool ShouldShowFlexibilityDetails => 
            !FlexibilityFunctional &&
            (!string.IsNullOrWhiteSpace(FlexibilityRightUpperText) ||
             !string.IsNullOrWhiteSpace(FlexibilityLeftUpperText) ||
             !string.IsNullOrWhiteSpace(FlexibilityRightLowerText) ||
             !string.IsNullOrWhiteSpace(FlexibilityLeftLowerText));

        public GeneralAssessmentDocumentModel()
        {
            GeneralObservations = string.Empty;
            GrossMuscleStrengthComments = string.Empty;
            FlexibilityComments = string.Empty;
        }

        private string BuildExtremityText(string extremityName, int? level, bool limited, bool isStrength)
        {
            var text = extremityName;
            var hasLevelInfo = false;

            if (level.HasValue)
            {
                text += isStrength ? GetLevelOfWeaknessText(level.Value) : GetLevelOfStiffnessText(level.Value);
                hasLevelInfo = text.Contains("has") || text.Contains("is");
            }

            if (limited)
            {
                if (hasLevelInfo)
                {
                    text += ", limited by pain.";
                }
                else
                {
                    text += " is limited by pain.";
                }
            }
            else if (hasLevelInfo)
            {
                text += ".";
            }
            else
            {
                return null; // No information to display
            }

            return text;
        }

        private string GetLevelOfWeaknessText(int choice)
        {
            return choice switch
            {
                0 => " is within functional limits",
                1 => " has mild weakness",
                2 => " has moderate weakness",
                3 => " has severe weakness",
                _ => ""
            };
        }

        private string GetLevelOfStiffnessText(int choice)
        {
            return choice switch
            {
                0 => " is within functional limits",
                1 => " has mild stiffness",
                2 => " has moderate stiffness",
                3 => " has severe stiffness",
                _ => ""
            };
        }
    }
}
