

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HarrisHipDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Harris Hip Scale ID")]
        public int? HarrisHipScaleId { get; set; }

        public int? HarrisHipManualScore { get; set; }
        public int? Pain { get; set; }
        public int? LimpFunction { get; set; }
        public int? SupportFunction { get; set; }
        public int? DistanceWalked { get; set; }
        public int? Sitting { get; set; }
        public int? EnterPublicTransport { get; set; }
        public int? Stairs { get; set; }
        public int? PutonShoes { get; set; }
        public int? AbsenceOfDeformity { get; set; }
        public int? LessThan30FlexionContracture { get; set; }
        public int? LessThan10Adduction { get; set; }
        public int? LessThan10InternalRotation { get; set; }
        public int? LimbLengthDescrepancy { get; set; }
        public int? Flexion { get; set; }
        public int? Abduction { get; set; }
        public int? Adduction { get; set; }
        public int? ExternalRotation { get; set; }
        public int? InternalRotation { get; set; }
        public float? RangeOfMotionScore { get; set; }
        public string RangeOfMotionScale { get; set; }
        public float? TotalHarrisHipScore { get; set; }
        
        [Display(Name = "Harris Hip Scale Comments")]
        public string HarrisHipScaleComments { get; set; }

        // Computed properties for formatted answers
        [Display(Name = "Pain")]
        public string PainText => FormatAnswer(Pain, GetPainDescription(Pain));

        [Display(Name = "Limp")]
        public string LimpFunctionText => FormatAnswer(LimpFunction, GetLimpDescription(LimpFunction));

        [Display(Name = "Support")]
        public string SupportFunctionText => FormatAnswer(SupportFunction, GetSupportDescription(SupportFunction));

        [Display(Name = "Distance Walked")]
        public string DistanceWalkedText => FormatAnswer(DistanceWalked, GetDistanceWalkedDescription(DistanceWalked));

        [Display(Name = "Sitting")]
        public string SittingText => FormatAnswer(Sitting, GetSittingDescription(Sitting));

        [Display(Name = "Enter Public Transportation")]
        public string EnterPublicTransportText => FormatAnswer(EnterPublicTransport, GetEnterPublicTransportDescription(EnterPublicTransport));

        [Display(Name = "Stairs")]
        public string StairsText => FormatAnswer(Stairs, GetStairsDescription(Stairs));

        [Display(Name = "Put on Shoes and Socks")]
        public string PutonShoesText => FormatAnswer(PutonShoes, GetPutonShoesDescription(PutonShoes));

        [Display(Name = "Absence of Deformity")]
        public string AbsenceOfDeformityText => FormatAnswer(AbsenceOfDeformity, GetAbsenceOfDeformityDescription(AbsenceOfDeformity));

        [Display(Name = "Range of Motion")]
        public string RangeOfMotionScaleText => FormatRangeOfMotionScale();

        // Individual deformity components
        public string LessThan30FlexionContractureText => GetYesNoText(LessThan30FlexionContracture);
        public string LessThan10AdductionText => GetYesNoText(LessThan10Adduction);
        public string LessThan10InternalRotationText => GetYesNoText(LessThan10InternalRotation);
        public string LimbLengthDescrepancyText => GetYesNoText(LimbLengthDescrepancy);

        // Range of motion components with degree formatting
        public string FlexionDegrees => FormatDegrees(Flexion);
        public string AbductionDegrees => FormatDegrees(Abduction);
        public string AdductionDegrees => FormatDegrees(Adduction);
        public string ExternalRotationDegrees => FormatDegrees(ExternalRotation);
        public string InternalRotationDegrees => FormatDegrees(InternalRotation);
        public string RangeOfMotionScoreDegrees => FormatDegrees((int?)RangeOfMotionScore);

        // Visibility properties
        public bool ShowWorksheet => HarrisHipManualScore.HasValue || Pain.HasValue || LimpFunction.HasValue || 
            SupportFunction.HasValue || DistanceWalked.HasValue || Sitting.HasValue || 
            EnterPublicTransport.HasValue || Stairs.HasValue || PutonShoes.HasValue || 
            AbsenceOfDeformity.HasValue || LessThan30FlexionContracture.HasValue || 
            LessThan10Adduction.HasValue || LessThan10InternalRotation.HasValue || 
            LimbLengthDescrepancy.HasValue || Flexion.HasValue || Abduction.HasValue || 
            Adduction.HasValue || ExternalRotation.HasValue || InternalRotation.HasValue || 
            RangeOfMotionScore.HasValue || TotalHarrisHipScore.HasValue;
        
        public bool ShowComments => !string.IsNullOrWhiteSpace(HarrisHipScaleComments);

        public HarrisHipDocumentModel()
        {
            HarrisHipScaleComments = string.Empty;
            RangeOfMotionScale = string.Empty;
        }

        private string FormatAnswer(int? value, string description)
        {
            return value.HasValue && !string.IsNullOrEmpty(description) 
                ? $"({value}) {description}" 
                : string.Empty;
        }

        private string FormatDegrees(int? value)
        {
            return value.HasValue ? $"{value}°" : string.Empty;
        }

        private string GetYesNoText(int? value)
        {
            return value switch
            {
                1 => "Yes",
                0 => "No",
                _ => string.Empty
            };
        }

        private string FormatRangeOfMotionScale()
        {
            if (!string.IsNullOrWhiteSpace(RangeOfMotionScale) && int.TryParse(RangeOfMotionScale, out int scale))
            {
                var description = GetRangeOfMotionScaleDescription(scale);
                return !string.IsNullOrEmpty(description) ? $"({scale}) {description}" : string.Empty;
            }
            return string.Empty;
        }

        private string GetPainDescription(int? value) => value switch
        {
            44 => "None or ignore it",
            40 => "Slight, occasional, no compromise in activities",
            30 => "Mild pain, no effect on average activities, rarely moderate pain with unusual activity; may take aspirin",
            20 => "Moderate pain, tolerable but makes concession to pain. Some limitation of ordinary activity or work. May require occasional pain medication stronger than aspirin",
            10 => "Marked pain, serious limitations of activities",
            0 => "Totally disabled, crippled, pain in bed, bedridden",
            _ => string.Empty
        };

        private string GetLimpDescription(int? value) => value switch
        {
            11 => "None",
            8 => "Slight",
            5 => "Moderate",
            0 => "Severe",
            _ => string.Empty
        };

        private string GetSupportDescription(int? value) => value switch
        {
            11 => "None",
            7 => "Cane for long walks",
            5 => "Cane most of the time",
            3 => "One crutch",
            2 => "Two canes",
            0 => "Two crutches or not able to walk",
            _ => string.Empty
        };

        private string GetDistanceWalkedDescription(int? value) => value switch
        {
            11 => "None",
            8 => "Six blocks",
            5 => "Two or three blocks",
            2 => "Indoors only",
            0 => "Bed and chair only",
            _ => string.Empty
        };

        private string GetSittingDescription(int? value) => value switch
        {
            5 => "Comfortably in ordinary chair for one hour",
            3 => "On a high chair for 30 minutes",
            0 => "Unable to sit comfortably in any chair",
            _ => string.Empty
        };

        private string GetEnterPublicTransportDescription(int? value) => value switch
        {
            1 => "Yes",
            0 => "No",
            _ => string.Empty
        };

        private string GetStairsDescription(int? value) => value switch
        {
            4 => "Normally without using a railing",
            2 => "Normally using a railing",
            1 => "In any manner",
            0 => "Unable to do stairs",
            _ => string.Empty
        };

        private string GetPutonShoesDescription(int? value) => value switch
        {
            4 => "With ease",
            2 => "With difficulty",
            0 => "Unable",
            _ => string.Empty
        };

        private string GetAbsenceOfDeformityDescription(int? value) => value switch
        {
            4 => "All Yes's",
            0 => "Less than 4 Yes's",
            _ => string.Empty
        };

        private string GetRangeOfMotionScaleDescription(int scale) => scale switch
        {
            5 => "211° - 300°",
            4 => "161° - 210°",
            3 => "101° - 160°",
            2 => "61° - 100°",
            1 => "31° - 60°",
            0 => "0° - 30°",
            _ => string.Empty
        };
    }
}
