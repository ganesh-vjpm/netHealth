using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_FunctionalGaitAssessmentDocumentViewer : DocumentViewer<FunctionalGaitAssessmentDocument>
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
        lblOverallScore.Text = Document.FunctionalGaitAssessmentManualScore.ToString();
        lblTotalScore.Text = Document.FunctionalGaitAssessmentScore.ToString();

        if (Document.GaitLevelSurface == 3) lblGaitLevelSurface.Text = FormatAnswer(Document.GaitLevelSurface, "Normal: Walks 6 m (20 ft) in less than 5.5 seconds, no assistive devices, good speed, no evidence for imbalance, normal gait pattern, deviates no more than 15.24 cm, (6 in), outside of the 30.48 cm (12 in) walkway width.");
        else if (Document.GaitLevelSurface == 2) lblGaitLevelSurface.Text = FormatAnswer(Document.GaitLevelSurface, "Mild impairment: Walks 6 m (20 ft) in less than 7 seconds but greater than 5.5 seconds, uses assistive device, slower speed, mild gait deviations, deviates 15.24-25.4 cm (6-10 in) outside the 30.48 cm (12 in) walkway width.");
        else if (Document.GaitLevelSurface == 1) lblGaitLevelSurface.Text = FormatAnswer(Document.GaitLevelSurface, "Moderate impairment: Walks 6 m (20 ft), slow speed, abnormal gait pattern, evidence for imbalance, or deviates 25.4-38.1 cm (10-15 in) outside of the 30.48 cm (12 in) walkway width. Requires more than 7 seconds to ambulate 6 m (20 ft).");
        else if (Document.GaitLevelSurface == 0) lblGaitLevelSurface.Text = FormatAnswer(Document.GaitLevelSurface, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations, deviates greater than 38.1 cm (15 in)outside of the 30.48 cm (12 in) walkway width or reaches and touches the wall.");

        if (Document.ChangeInGaitSpeed == 3) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Normal: Able to smoothly change walking speed without loss of balance or gait deviation. Shows a significant difference in walking speeds between normal, fast, and slow speeds. Deviates no more than 15.24 cm (6 in) outside of the 30.48 cm (12 in) walkway width.");
        else if (Document.ChangeInGaitSpeed == 2) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Mild impairment: Is able to change speed but demonstrates mild gait deviations, 15.24-25.4 cm (6 in) outside of the 30.48 cm (12 in) walkway width, or changes speed or loses balance but is able to recover and resume walking.");
        else if (Document.ChangeInGaitSpeed == 1) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Moderate impairment: Makes only minor adjustments to walking speed, or accomplishes a change in speed with significant gait deviations, deviates 25.4–38.1 cm (10–15 in) outside the 30.48 cm (12-in) walkway width, or changes speed but loses balance but is able to recover and continue walking.");
        else if (Document.ChangeInGaitSpeed == 0) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Severe impairment: Cannot change speeds, deviates greater than 38.1 cm (15 in) outside 30.48 (12 in) walkway width, or loses balance and has to reach for wall or be caught.");

        if (Document.GaitWithHorizontalHeadTurns == 3) lblGaitWithHorizontalHeadTurns.Text = FormatAnswer(Document.GaitWithHorizontalHeadTurns, "Normal: Performs head turns smoothly with no change in gait. Deviates no more than 15.24 cm (6 in) outside 30.48 cm (12 in) walkway width.");
        else if (Document.GaitWithHorizontalHeadTurns == 2) lblGaitWithHorizontalHeadTurns.Text = FormatAnswer(Document.GaitWithHorizontalHeadTurns, "Mild impairment: Performs head turns smoothly with slight change in gait velocity [e.g. minor disruption to smooth gait path]. Deviates 15.24-25.4 cm (6-10 in) outside 30.48 cm (12 in) walkway width, or uses an assistive device.");
        else if (Document.GaitWithHorizontalHeadTurns == 1) lblGaitWithHorizontalHeadTurns.Text = FormatAnswer(Document.GaitWithHorizontalHeadTurns, "Moderate impairment: Performs head turns with moderate change in gait velocity, slows down, deviates 25.4-38.1 cm (10-15 in) outside 30.48 cm (12 in) walkway width but recovers, but can continue to walk.");
        else if (Document.GaitWithHorizontalHeadTurns == 0) lblGaitWithHorizontalHeadTurns.Text = FormatAnswer(Document.GaitWithHorizontalHeadTurns, "Severe impairment: Performs tasks with severe disruption of gait, [eg. staggers 38.1 cm (15 in) outside 30.48 cm (12 in) walkway width, loses balance, stops, or reaches for wall].");

        if (Document.GaitWithVerticalHeadTurns == 3) lblGaitWithVerticalHeadTurns.Text = FormatAnswer(Document.GaitWithVerticalHeadTurns, "Normal: Performs head turns with no change in gait. Deviates no more than 15..24 cm (6 in) outside 30.48 cm (12 in) walkway width.");
        else if (Document.GaitWithVerticalHeadTurns == 2) lblGaitWithVerticalHeadTurns.Text = FormatAnswer(Document.GaitWithVerticalHeadTurns, "Mild impairment: Performs tasks with slight change in gait velocity, [eg. minor disruption to smooth gait path], deviates 15.24-25.4 cm (6-10 in)outside 30.48 cm (12 in) walkway width, or uses assistive device.");
        else if (Document.GaitWithVerticalHeadTurns == 1) lblGaitWithVerticalHeadTurns.Text = FormatAnswer(Document.GaitWithVerticalHeadTurns, "Moderate impairment: Performs task with moderate change in gait velocity, slows down, deviates 25.4-38.1 cm (12 in) outside 30.48 cm (12 in) walkway width but recovers, can continue to walk.");
        else if (Document.GaitWithVerticalHeadTurns == 0) lblGaitWithVerticalHeadTurns.Text = FormatAnswer(Document.GaitWithVerticalHeadTurns, "Severe impairment: Performs task with severe disruption or gait [eg. staggers outside 15 degree path, loses balance, stops reaches for wall].");

        if (Document.GaitAndPivotTurn == 3) lblGaitAndPivotTurn.Text = FormatAnswer(Document.GaitAndPivotTurn, "Normal: Pivot turns safely within 3 seconds and stops quickly with no loss of balance.");
        else if (Document.GaitAndPivotTurn == 2) lblGaitAndPivotTurn.Text = FormatAnswer(Document.GaitAndPivotTurn, "Mild impairment: Pivot turns safely in 3 seconds and stops with no loss of balance, or pivot turns safely within 3 seconds and stops with mild imbalance. requires small steps to catch balance.");
        else if (Document.GaitAndPivotTurn == 1) lblGaitAndPivotTurn.Text = FormatAnswer(Document.GaitAndPivotTurn, "Moderate impairment: Turn slowly, requires verbal cueing, requires several small steps to catch balance following turn and stop.");
        else if (Document.GaitAndPivotTurn == 0) lblGaitAndPivotTurn.Text = FormatAnswer(Document.GaitAndPivotTurn, "Severe impairment: Cannot turn safely, requires assistance to turn and stop.");

        if (Document.StepOverObstacle == 3) lblStepOverObstacle.Text = FormatAnswer(Document.StepOverObstacle, "Normal: Is able to step over 2 stacked shoe boxes taped together 22.86 cm ( 9 in) total height without changing gait speed, no evidence of imbalance.");
        else if (Document.StepOverObstacle == 2) lblStepOverObstacle.Text = FormatAnswer(Document.StepOverObstacle, "Mild impairment: Is able to step over 1 shoe box 11.43 cm (4.5 in) total height without changing gait speed, no evidence of imbalance.");
        else if (Document.StepOverObstacle == 1) lblStepOverObstacle.Text = FormatAnswer(Document.StepOverObstacle, "Moderate impairment: Is able to step over one shoe box 11.43 cm (4.5 in) in total height but must slow down and adjust steps to clear box safely. May require verbal cueing.");
        else if (Document.StepOverObstacle == 0) lblStepOverObstacle.Text = FormatAnswer(Document.StepOverObstacle, "Severe impairment: Cannot perform without assistance.");

        if (Document.GaitWithNarrowBaseOfSupport == 3) lblGaitWithNarrowBaseOfSupport.Text = FormatAnswer(Document.GaitWithNarrowBaseOfSupport, "Normal: Is able to ambulate for 10 steps heel to toe with no staggering.");
        else if (Document.GaitWithNarrowBaseOfSupport == 2) lblGaitWithNarrowBaseOfSupport.Text = FormatAnswer(Document.GaitWithNarrowBaseOfSupport, "Mild impairment: Ambulates 7-9 steps.");
        else if (Document.GaitWithNarrowBaseOfSupport == 1) lblGaitWithNarrowBaseOfSupport.Text = FormatAnswer(Document.GaitWithNarrowBaseOfSupport, "Moderate impairment: Ambulates 4-7 steps.");
        else if (Document.GaitWithNarrowBaseOfSupport == 0) lblGaitWithNarrowBaseOfSupport.Text = FormatAnswer(Document.GaitWithNarrowBaseOfSupport, "Severe impairment: Ambulates less than 4 steps heel to toe or cannot perform without assistance.");

        if (Document.GaitWithEyesClosed == 3) lblGaitWithEyesClosed.Text = FormatAnswer(Document.GaitWithEyesClosed, "Normal: Walks 6 m (20 ft), no assistive devices, good speed, no evidence of imbalance, normal gait pattern, deviates no more than 15.24 (6 in) outside 30.48 cm (12 in) walkway width. Ambulates 6 m (20 ft) in less than 7 seconds.");
        else if (Document.GaitWithEyesClosed == 2) lblGaitWithEyesClosed.Text = FormatAnswer(Document.GaitWithEyesClosed, "Mild impairment: Walks 6 m (20 ft), uses assistive device, slower speed, mild gait deviations, deviates 15.25-25.4 cm (6-10 in) outside 30.48 cm (12 in) walkway width. Ambulates 6 m (20 ft) in less than 9 seconds, but greater than 7 seconds.");
        else if (Document.GaitWithEyesClosed == 1) lblGaitWithEyesClosed.Text = FormatAnswer(Document.GaitWithEyesClosed, "Moderate impairment: Walks 6 m (20 ft) slow speed, abnormal gait pattern, evidence for imbalance, deviates 25.4-38.1 cm (10-15 in) outside 30.48 cm (12 in) walkway width. Require more than 9 seconds to ambulate 6 m (20 ft).");
        else if (Document.GaitWithEyesClosed == 0) lblGaitWithEyesClosed.Text = FormatAnswer(Document.GaitWithEyesClosed, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations or imbalance, deviates more than 38.1 cm (15 in) outside 30.48 cm (12 in)walkway width or will not attempt task.");

        if (Document.AmbulatingBackwards == 3) lblAmbulatingBackwards.Text = FormatAnswer(Document.AmbulatingBackwards, "Normal: Walks 6 m (20 ft), no assistive devices, good speed, no evidence for imbalance, normal gait pattern, deviates no more than 15.24 m (6 in) outside 30.48 cm (12 in) walkway width.");
        else if (Document.AmbulatingBackwards == 2) lblAmbulatingBackwards.Text = FormatAnswer(Document.AmbulatingBackwards, "Mild impairment: Walks 6 m (20 ft), uses assistive device, slower speed, mild gait deviations, deviates 15.24-25.4 cm (6-10 in), outside 30.48 cm (12 in) walkway width.");
        else if (Document.AmbulatingBackwards == 1) lblAmbulatingBackwards.Text = FormatAnswer(Document.AmbulatingBackwards, "Moderate impairment: Walks 6 m (20 ft) slow speed, mild gait deviations, deviates 15.4-25.4 cm (6-10 in)outside 30.48 cm (12 in) walkway width.");
        else if (Document.AmbulatingBackwards == 0) lblAmbulatingBackwards.Text = FormatAnswer(Document.AmbulatingBackwards, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations or imbalance, deviates greater than 38.1 cm (15 in) outside 30.48 cm (12 in) walkway width or will not attempt task.");

        if (Document.Steps == 3) lblSteps.Text = FormatAnswer(Document.Steps, "Normal: Alternating feet, no rail.");
        else if (Document.Steps == 2) lblSteps.Text = FormatAnswer(Document.Steps, "Mild impairment: Alternating feet, must use rail.");
        else if (Document.Steps == 1) lblSteps.Text = FormatAnswer(Document.Steps, "Moderate impairment: Two feet to a stair, must use rail.");
        else if (Document.Steps == 0) lblSteps.Text = FormatAnswer(Document.Steps, "Severe impairment: Cannot do safely.");
        

        lblAssistiveDeviceUsedDuringTest.Text = Document.AssistiveDeviceUsedDuringTest.Sanitize();
        lblFunctionalGaitAssessmentComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FunctionalGaitAssessmentComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.FunctionalGaitAssessmentScore.HasValue;
        tblAssistiveDeviceUsedDuringTest.Visible = Document.AssistiveDeviceUsedDuringTest.HasValue();
        tblComments.Visible = Document.FunctionalGaitAssessmentComments.HasValue();
        
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    #endregion
}