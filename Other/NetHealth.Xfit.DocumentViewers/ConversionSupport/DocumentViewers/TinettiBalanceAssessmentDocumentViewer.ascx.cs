using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_TinettiBalanceAssessmentDocumentViewer : DocumentViewer<TinettiBalanceAssessmentDocument>
{
    string radio_checked = "~/images/radio_checked.gif";

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblOverallScore.Text = Document.TinettiBalanceAssessmentManualScore.ToString();
        lblBalanceOverallScore.Text = Document.BalanceManualScore.ToString();
        lblGaitOverallScore.Text = Document.GaitManualScore.ToString();
        lblBalanceScore.Text = Document.BalanceScore.ToString();
        lblGaitScore.Text = Document.GaitScore.ToString();
        lblTotalScore.Text = Document.TinettiBalanceAssessmentScore.ToString();

        if (Document.SittingBalance == 0) lblSittingBalance.Text = FormatAnswer(Document.SittingBalance, "Leans or slides in chair");
        else if (Document.SittingBalance == 1) lblSittingBalance.Text = FormatAnswer(Document.SittingBalance, "Steady, safe");

        if (Document.RisesFromChair == 0) lblRisesFromChair.Text = FormatAnswer(Document.RisesFromChair, "Unable to without help");
        else if (Document.RisesFromChair == 1) lblRisesFromChair.Text = FormatAnswer(Document.RisesFromChair, "Able, uses arms to help");
        else if (Document.RisesFromChair == 2) lblRisesFromChair.Text = FormatAnswer(Document.RisesFromChair, "Able without use of arms");

        if (Document.AttemptsToRise == 0) lblAttemptsToRise.Text = FormatAnswer(Document.AttemptsToRise, "Unable to without help");
        else if (Document.AttemptsToRise == 1) lblAttemptsToRise.Text = FormatAnswer(Document.AttemptsToRise, "Able, requires > 1 attempt");
        else if (Document.AttemptsToRise == 2) lblAttemptsToRise.Text = FormatAnswer(Document.AttemptsToRise, "Able to rise, 1 attempt");

        if (Document.ImmediateStandingBalance == 0) lblImmediateStandingBalance.Text = FormatAnswer(Document.ImmediateStandingBalance, "Unsteady (staggers, moves feet, sways trunk)");
        else if (Document.ImmediateStandingBalance == 1) lblImmediateStandingBalance.Text = FormatAnswer(Document.ImmediateStandingBalance, "Steady but uses walker or other support");
        else if (Document.ImmediateStandingBalance == 2) lblImmediateStandingBalance.Text = FormatAnswer(Document.ImmediateStandingBalance, "Steady without walker or other support");

        if (Document.StandingBalance == 0) lblStandingBalance.Text = FormatAnswer(Document.StandingBalance, "Unsteady");
        else if (Document.StandingBalance == 1) lblStandingBalance.Text = FormatAnswer(Document.StandingBalance, "Steady but wide stance and uses support");
        else if (Document.StandingBalance == 2) lblStandingBalance.Text = FormatAnswer(Document.StandingBalance, "Narrow stance without support");

        if (Document.Nudged == 0) lblNudged.Text = FormatAnswer(Document.Nudged, "Begins to fall");
        else if (Document.Nudged == 1) lblNudged.Text = FormatAnswer(Document.Nudged, "Staggers, catches self");
        else if (Document.Nudged == 2) lblNudged.Text = FormatAnswer(Document.Nudged, "Steady");

        if (Document.EyesClosed == 0) lblEyesClosed.Text = FormatAnswer(Document.EyesClosed, "Unsteady");
        else if (Document.EyesClosed == 1) lblEyesClosed.Text = FormatAnswer(Document.EyesClosed, "Steady");

        if (Document.Turn360DegreesA == 0) lblTurn360DegreesA.Text = FormatAnswer(Document.Turn360DegreesA, "Discontinuous steps");
        else if (Document.Turn360DegreesA == 1) lblTurn360DegreesA.Text = FormatAnswer(Document.Turn360DegreesA, "Continuous");

        if (Document.Turn360DegreesB == 0) lblTurn360DegreesB.Text = FormatAnswer(Document.Turn360DegreesB, "Unsteady (grabs/staggers)");
        else if (Document.Turn360DegreesB == 1) lblTurn360DegreesB.Text = FormatAnswer(Document.Turn360DegreesB, "Steady");

        if (Document.SittingDown == 0) lblSittingDown.Text = FormatAnswer(Document.SittingDown, "Unsafe (misjudged distance, falls into chair)");
        else if (Document.SittingDown == 1) lblSittingDown.Text = FormatAnswer(Document.SittingDown, "Uses arms or not a smooth motion");
        else if (Document.SittingDown == 2) lblSittingDown.Text = FormatAnswer(Document.SittingDown, "Safe, smooth motion");

        if (Document.InitiationOfGait == 0) lblInitiationOfGait.Text = FormatAnswer(Document.InitiationOfGait, "Any hesitancy or multiple attempts");
        else if (Document.InitiationOfGait == 1) lblInitiationOfGait.Text = FormatAnswer(Document.InitiationOfGait, "No hesitancy");

        if (Document.StepLengthAndHeightRight1 == 0) lblStepLengthAndHeightRight1.Text = FormatAnswer(Document.StepLengthAndHeightRight1, "Does not pass left stance foot with step");
        else if (Document.StepLengthAndHeightRight1 == 1) lblStepLengthAndHeightRight1.Text = FormatAnswer(Document.StepLengthAndHeightRight1, "Passes left stance foot");

        if (Document.StepLengthAndHeightRight2 == 0) lblStepLengthAndHeightRight2.Text = FormatAnswer(Document.StepLengthAndHeightRight2, "Right foot does not clear floor with step");
        else if (Document.StepLengthAndHeightRight2 == 1) lblStepLengthAndHeightRight2.Text = FormatAnswer(Document.StepLengthAndHeightRight2, "Right foot does completely clear the floor");

        if (Document.StepLengthAndHeightLeft1 == 0) lblStepLengthAndHeightLeft1.Text = FormatAnswer(Document.StepLengthAndHeightLeft1, "Does not pass right stance foot with step");
        else if (Document.StepLengthAndHeightLeft1 == 1) lblStepLengthAndHeightLeft1.Text = FormatAnswer(Document.StepLengthAndHeightLeft1, "Passes right stance foot");

        if (Document.StepLengthAndHeightLeft2 == 0) lblStepLengthAndHeightLeft2.Text = FormatAnswer(Document.StepLengthAndHeightLeft2, "Left foot does not clear floor with step");
        else if (Document.StepLengthAndHeightLeft2 == 1) lblStepLengthAndHeightLeft2.Text = FormatAnswer(Document.StepLengthAndHeightLeft2, "Left foot does completely clear the floor");


        if (Document.StepSymmetry == 0) lblStepSymmetry.Text = FormatAnswer(Document.StepSymmetry, "Right and left step length not equal");
        else if (Document.StepSymmetry == 1) lblStepSymmetry.Text = FormatAnswer(Document.StepSymmetry, "Right and left step appear equal");

        if (Document.StepContinuity == 0) lblStepContinuity.Text = FormatAnswer(Document.StepContinuity, "Stopping or discontinuity between steps");
        else if (Document.StepContinuity == 1) lblStepContinuity.Text = FormatAnswer(Document.StepContinuity, "Steps appear continuous");

        if (Document.Path == 0) lblPath.Text = FormatAnswer(Document.Path, "Marked deviation");
        else if (Document.Path == 1) lblPath.Text = FormatAnswer(Document.Path, "Mild/moderate deviation or uses with aid");
        else if (Document.Path == 2) lblPath.Text = FormatAnswer(Document.Path, "Straight without aid");

        if (Document.Trunk == 0) lblTrunk.Text = FormatAnswer(Document.Trunk, "Marked sway or uses with aid");
        else if (Document.Trunk == 1) lblTrunk.Text = FormatAnswer(Document.Trunk, "No sway but flex knees or back or uses arms for stability");
        else if (Document.Trunk == 2) lblTrunk.Text = FormatAnswer(Document.Trunk, "No sway, flex, use of arms with aid");

        if (Document.WalkingStance == 0) lblWalkingStance.Text = FormatAnswer(Document.WalkingStance, "Heels apart");
        else if (Document.WalkingStance == 1) lblWalkingStance.Text = FormatAnswer(Document.WalkingStance, "Heels almost touching while walking");
        
        lblAssistiveDeviceUsed.Text = Document.AssistiveDeviceUsed.Sanitize();
        lblTinettiBalanceScaleComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TinettiBalanceAssessmentComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.TinettiBalanceAssessmentScore.HasValue;
        tblAssistiveDeviceUsedDuringTest.Visible = Document.AssistiveDeviceUsed.HasValue();
        tblComments.Visible = Document.TinettiBalanceAssessmentComments.HasValue();

    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }
    #endregion
}