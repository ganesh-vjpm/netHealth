

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TinettiBalanceAssessmentDocumentModel : BaseDocumentModel
    {
        public int? TinettiBalanceAssessmentId { get; set; }
        public int? TinettiBalanceAssessmentManualScore { get; set; }
        public int? BalanceManualScore { get; set; }
        public int? GaitManualScore { get; set; }
        public int? TinettiBalanceAssessmentScore { get; set; }
        public int? BalanceScore { get; set; }
        public int? GaitScore { get; set; }
        public int? SittingBalance { get; set; }
        public int? RisesFromChair { get; set; }
        public int? AttemptsToRise { get; set; }
        public int? ImmediateStandingBalance { get; set; }
        public int? StandingBalance { get; set; }
        public int? Nudged { get; set; }
        public int? EyesClosed { get; set; }
        public int? Turn360DegreesA { get; set; }
        public int? Turn360DegreesB { get; set; }
        public int? SittingDown { get; set; }
        public int? InitiationOfGait { get; set; }
        public int? StepLengthAndHeightRight1 { get; set; }
        public int? StepLengthAndHeightRight2 { get; set; }
        public int? StepLengthAndHeightLeft1 { get; set; }
        public int? StepLengthAndHeightLeft2 { get; set; }
        public int? StepSymmetry { get; set; }
        public int? StepContinuity { get; set; }
        public int? Path { get; set; }
        public int? Trunk { get; set; }
        public int? WalkingStance { get; set; }
		[Display(Name = "Assistive Device Used During Test")]
		public string AssistiveDeviceUsed { get; set; }
        public string TinettiBalanceAssessmentComments { get; set; }

        // Visibility properties  
        public bool HasScores => TinettiBalanceAssessmentScore.HasValue || BalanceScore.HasValue || GaitScore.HasValue;

        public bool HasBalanceAssessment => SittingBalance.HasValue || RisesFromChair.HasValue || AttemptsToRise.HasValue || 
                                            ImmediateStandingBalance.HasValue || StandingBalance.HasValue || Nudged.HasValue ||
                                            EyesClosed.HasValue || Turn360DegreesA.HasValue || Turn360DegreesB.HasValue || SittingDown.HasValue;

        public bool HasGaitAssessment => InitiationOfGait.HasValue || StepLengthAndHeightRight1.HasValue || StepLengthAndHeightRight2.HasValue ||
                                         StepLengthAndHeightLeft1.HasValue || StepLengthAndHeightLeft2.HasValue || StepSymmetry.HasValue ||
                                         StepContinuity.HasValue || Path.HasValue || Trunk.HasValue || WalkingStance.HasValue;

        public bool HasAdditionalInformation => !string.IsNullOrEmpty(AssistiveDeviceUsed) || !string.IsNullOrEmpty(TinettiBalanceAssessmentComments);

        // Helper method to format answers
        public string FormatAnswer(int? value, string[] options)
        {
            if (!value.HasValue || value < 0 || value >= options.Length)
                return string.Empty;
            return $"({value}) {options[value.Value]}";
        }

        // Question text and answer formatting methods
        public string FormatSittingBalance(int? value)
        {
            var options = new[] { "Leans or slides in chair", "Steady, safe" };
            return FormatAnswer(value, options);
        }

        public string FormatRisesFromChair(int? value)
        {
            var options = new[] { "Unable to without help", "Able, uses arms to help", "Able without use of arms" };
            return FormatAnswer(value, options);
        }

        public string FormatAttemptsToRise(int? value)
        {
            var options = new[] { "Unable to without help", "Able, requires > 1 attempt", "Able to rise, 1 attempt" };
            return FormatAnswer(value, options);
        }

        public string FormatImmediateStandingBalance(int? value)
        {
            var options = new[] { "Unsteady (staggers, moves feet, sways trunk)", "Steady but uses walker or other support", "Steady without walker or other support" };
            return FormatAnswer(value, options);
        }

        public string FormatStandingBalance(int? value)
        {
            var options = new[] { "Unsteady", "Steady but wide stance and uses support", "Narrow stance without support" };
            return FormatAnswer(value, options);
        }

        public string FormatNudged(int? value)
        {
            var options = new[] { "Begins to fall", "Staggers, catches self", "Steady" };
            return FormatAnswer(value, options);
        }

        public string FormatEyesClosed(int? value)
        {
            var options = new[] { "Unsteady", "Steady" };
            return FormatAnswer(value, options);
        }

        public string FormatTurn360DegreesA(int? value)
        {
            var options = new[] { "Discontinuous steps", "Continuous" };
            return FormatAnswer(value, options);
        }

        public string FormatTurn360DegreesB(int? value)
        {
            var options = new[] { "Unsteady (grabs/staggers)", "Steady" };
            return FormatAnswer(value, options);
        }

        public string FormatSittingDown(int? value)
        {
            var options = new[] { "Unsafe (misjudged distance, falls into chair)", "Uses arms or not a smooth motion", "Safe, smooth motion" };
            return FormatAnswer(value, options);
        }

        public string FormatInitiationOfGait(int? value)
        {
            var options = new[] { "Any hesitancy or multiple attempts", "No hesitancy" };
            return FormatAnswer(value, options);
        }

        public string FormatStepLengthAndHeightRight1(int? value)
        {
            var options = new[] { "Does not pass left stance foot with step", "Passes left stance foot" };
            return FormatAnswer(value, options);
        }

        public string FormatStepLengthAndHeightRight2(int? value)
        {
            var options = new[] { "Right foot does not clear floor with step", "Right foot does completely clear the floor" };
            return FormatAnswer(value, options);
        }

        public string FormatStepLengthAndHeightLeft1(int? value)
        {
            var options = new[] { "Does not pass right stance foot with step", "Passes right stance foot" };
            return FormatAnswer(value, options);
        }

        public string FormatStepLengthAndHeightLeft2(int? value)
        {
            var options = new[] { "Left foot does not clear floor with step", "Left foot does completely clear the floor" };
            return FormatAnswer(value, options);
        }

        public string FormatStepSymmetry(int? value)
        {
            var options = new[] { "Right and left step length not equal", "Right and left step appear equal" };
            return FormatAnswer(value, options);
        }

        public string FormatStepContinuity(int? value)
        {
            var options = new[] { "Stopping or discontinuity between steps", "Steps appear continuous" };
            return FormatAnswer(value, options);
        }

        public string FormatPath(int? value)
        {
            var options = new[] { "Marked deviation", "Mild/moderate deviation or uses with aid", "Straight without aid" };
            return FormatAnswer(value, options);
        }

        public string FormatTrunk(int? value)
        {
            var options = new[] { "Marked sway or uses with aid", "No sway but flex knees or back or uses arms for stability", "No sway, flex, use of arms with aid" };
            return FormatAnswer(value, options);
        }

        public string FormatWalkingStance(int? value)
        {
            var options = new[] { "Heels apart", "Heels almost touching while walking" };
            return FormatAnswer(value, options);
        }

        public TinettiBalanceAssessmentDocumentModel()
        {
            AssistiveDeviceUsed = string.Empty;
            TinettiBalanceAssessmentComments = string.Empty;
        }

    }

}
