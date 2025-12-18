using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BergBalanceTestDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Berg Balance Test ID")]
        public int? BergBalanceTestId { get; set; }
        
        [Display(Name = "Manual Score")]
        public int? BergBalanceTestManualScore { get; set; }
        
        [Display(Name = "Total Score")]
        public int? BergBalanceTestScore { get; set; }
        
        [Display(Name = "1. Sitting to Standing")]
        public int? SittingToStanding { get; set; }
        
        [Display(Name = "2. Standing Unsupported")]
        public int? StandingUnsupported { get; set; }
        
        [Display(Name = "3. Sitting with Back Unsupported but Feet Supported on the Floor or on a Stool")]
        public int? SittingBackUnsupportedFeetSupported { get; set; }
        
        [Display(Name = "4. Standing to Sitting")]
        public int? StandingToSitting { get; set; }
        
        [Display(Name = "5. Transfers")]
        public int? Transfers { get; set; }
        
        [Display(Name = "6. Standing Unsupported with Eyes Closed")]
        public int? StandingUnsupportedEyesClosed { get; set; }
        
        [Display(Name = "7. Standing Unsupported with Feet Together")]
        public int? StandingUnsupportedFeetTogether { get; set; }
        
        [Display(Name = "8. Reaching Forward with Outstretched Arm while Standing")]
        public int? ReachingForwardOutstretchedArmStanding { get; set; }
        
        [Display(Name = "9. Pick up Object from the Floor from a Standing Position")]
        public int? PickUpObjectFromFloorStanding { get; set; }
        
        [Display(Name = "10. Turning to Look Behind over Left Shoulder and Right Shoulder while Standing")]
        public int? TurningLookBehindLeftShoulder { get; set; }
        
        [Display(Name = "11. Turn 360 Degrees")]
        public int? Turn360Degrees { get; set; }
        
        [Display(Name = "12. Placing Alternate Foot on Step or Stool while Standing Unsupported")]
        public int? PlacingAlternateFootStandingUnsupported { get; set; }
        
        [Display(Name = "13. Standing Unsupported One Foot in Front")]
        public int? StandingUnsupportedOneFoot { get; set; }
        
        [Display(Name = "14. Standing on one leg")]
        public int? StandingOnOneLeg { get; set; }
        
        [Display(Name = "Berg Balance Scale Comments")]
        public string BergBalanceTestComments { get; set; }
        
        public string SittingToStandingText { get; set; }
        public string StandingUnsupportedText { get; set; }
        public string SittingBackUnsupportedFeetSupportedText { get; set; }
        public string StandingToSittingText { get; set; }
        public string TransfersText { get; set; }
        public string StandingUnsupportedEyesClosedText { get; set; }
        public string StandingUnsupportedFeetTogetherText { get; set; }
        public string ReachingForwardOutstretchedArmStandingText { get; set; }
        public string PickUpObjectFromFloorStandingText { get; set; }
        public string TurningLookBehindLeftShoulderText { get; set; }
        public string Turn360DegreesText { get; set; }
        public string PlacingAlternateFootStandingUnsupportedText { get; set; }
        public string StandingUnsupportedOneFootText { get; set; }
        public string StandingOnOneLegText { get; set; }

        public BergBalanceTestDocumentModel()
        {
            BergBalanceTestComments = string.Empty;
        }

        // Computed properties for formatted display of assessment scores
        [Display(Name = "Berg Balance Assessment Score")]
        public string FormattedOverallScore => $"{BergBalanceTestManualScore ?? 0} / 56";

        [Display(Name = "Total Score")]
        public string FormattedTotalScore => $"{BergBalanceTestScore ?? 0} / 56";

        // Formatted individual assessment items with scores and descriptions
        [Display(Name = "1. Sitting to Standing")]
        public string FormattedSittingToStanding => FormatAnswer(SittingToStanding, SittingToStandingText);

        [Display(Name = "2. Standing Unsupported")]
        public string FormattedStandingUnsupported => FormatAnswer(StandingUnsupported, StandingUnsupportedText);

        [Display(Name = "3. Sitting with Back Unsupported but Feet Supported on the Floor or on a Stool")]
        public string FormattedSittingBackUnsupportedFeetSupported => FormatAnswer(SittingBackUnsupportedFeetSupported, SittingBackUnsupportedFeetSupportedText);

        [Display(Name = "4. Standing to Sitting")]
        public string FormattedStandingToSitting => FormatAnswer(StandingToSitting, StandingToSittingText);

        [Display(Name = "5. Transfers")]
        public string FormattedTransfers => FormatAnswer(Transfers, TransfersText);

        [Display(Name = "6. Standing Unsupported with Eyes Closed")]
        public string FormattedStandingUnsupportedEyesClosed => FormatAnswer(StandingUnsupportedEyesClosed, StandingUnsupportedEyesClosedText);

        [Display(Name = "7. Standing Unsupported with Feet Together")]
        public string FormattedStandingUnsupportedFeetTogether => FormatAnswer(StandingUnsupportedFeetTogether, StandingUnsupportedFeetTogetherText);

        [Display(Name = "8. Reaching Forward with Outstretched Arm while Standing")]
        public string FormattedReachingForwardOutstretchedArmStanding => FormatAnswer(ReachingForwardOutstretchedArmStanding, ReachingForwardOutstretchedArmStandingText);

        [Display(Name = "9. Pick up Object from the Floor from a Standing Position")]
        public string FormattedPickUpObjectFromFloorStanding => FormatAnswer(PickUpObjectFromFloorStanding, PickUpObjectFromFloorStandingText);

        [Display(Name = "10. Turning to Look Behind over Left Shoulder and Right Shoulder while Standing")]
        public string FormattedTurningLookBehindLeftShoulder => FormatAnswer(TurningLookBehindLeftShoulder, TurningLookBehindLeftShoulderText);

        [Display(Name = "11. Turn 360 Degrees")]
        public string FormattedTurn360Degrees => FormatAnswer(Turn360Degrees, Turn360DegreesText);

        [Display(Name = "12. Placing Alternate Foot on Step or Stool while Standing Unsupported")]
        public string FormattedPlacingAlternateFootStandingUnsupported => FormatAnswer(PlacingAlternateFootStandingUnsupported, PlacingAlternateFootStandingUnsupportedText);

        [Display(Name = "13. Standing Unsupported One Foot in Front")]
        public string FormattedStandingUnsupportedOneFoot => FormatAnswer(StandingUnsupportedOneFoot, StandingUnsupportedOneFootText);

        [Display(Name = "14. Standing on one leg")]
        public string FormattedStandingOnOneLeg => FormatAnswer(StandingOnOneLeg, StandingOnOneLegText);

        private string FormatAnswer(int? value, string text)
        {
            if (!value.HasValue) return string.Empty;
            
            if (!string.IsNullOrWhiteSpace(text))
            {
                return $"({value}) {text}";
            }

            // If no custom text provided, return just the score in parentheses
            // The default answer text handling was moved to constants or other logic in the WebForms
            // For simplicity in this conversion, we'll just show the score
            return $"({value})";
        }

        // Properties for conditional display based on WebForms HideAnswers logic
        public bool ShowWorksheet => BergBalanceTestScore.HasValue;
        public bool ShowComments => !string.IsNullOrWhiteSpace(BergBalanceTestComments);
    }
}
