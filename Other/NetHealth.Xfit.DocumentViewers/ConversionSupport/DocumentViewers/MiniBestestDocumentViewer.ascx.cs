using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_MiniBESTestDocumentViewer : DocumentViewer<MiniBESTestDocument>
{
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
        lblOverallScore.Text = Document.MiniBESManualScore.ToString();
        lblAnticipatorySubScore.Text = Document.AnticipatorySubScore.ToString();

        if (Document.SitToStand == 2) lblSitToStand.Text = FormatAnswer(Document.SitToStand, "Normal: Comes to stand without use of hands and stabilizes independently");
        else if (Document.SitToStand == 1) lblSitToStand.Text = FormatAnswer(Document.SitToStand, "Moderate: Comes to stand WITH use of hands on first attempt");
        else if (Document.SitToStand == 0) lblSitToStand.Text = FormatAnswer(Document.SitToStand, "Severe: Impossible to stand up from chair without OR several attempts with use of hands");

        if (Document.RiseToToes == 2) lblRiseToToes.Text = FormatAnswer(Document.RiseToToes, "Normal: Stable for 3 seconds with maximum height");
        else if (Document.RiseToToes == 1) lblRiseToToes.Text = FormatAnswer(Document.RiseToToes, "Moderate: Heels up, but not full range (smaller that with holding hands) OR noticeable instability for 3 seconds");
        else if (Document.RiseToToes == 0) lblRiseToToes.Text = FormatAnswer(Document.RiseToToes, "Severe: ≤ 3 seconds");

        if (Document.StandOnLeftLeg == 2) lblStandOnLeftLeg.Text = FormatAnswer(Document.StandOnLeftLeg, "Normal: 20 seconds");
        else if (Document.StandOnLeftLeg == 1) lblStandOnLeftLeg.Text = FormatAnswer(Document.StandOnLeftLeg, "Moderate: < 20 seconds");
        else if (Document.StandOnLeftLeg == 0) lblStandOnLeftLeg.Text = FormatAnswer(Document.StandOnLeftLeg, "Severe: Unable");

        if (lblStandOnLeftLeg.Text.HasValue())
        {
            lblStandOnLeftLeg.Text += string.Format(" [ Trial 1: {0}s &nbsp; Trial 2: {1}s ]", Document.StandOnLeftLegTrial1,
                Document.StandOnLeftLegTrial2);
        }

        if (Document.StandOnRightLeg == 2) lblStandOnRightLeg.Text = FormatAnswer(Document.StandOnRightLeg, "Normal: 20 seconds");
        else if (Document.StandOnRightLeg == 1) lblStandOnRightLeg.Text = FormatAnswer(Document.StandOnRightLeg, "Moderate: < 20 seconds");
        else if (Document.StandOnRightLeg == 0) lblStandOnRightLeg.Text = FormatAnswer(Document.StandOnRightLeg, "Severe: Unable");

        if (lblStandOnRightLeg.Text.HasValue())
        {
            lblStandOnRightLeg.Text += string.Format(" [ Trial 1: {0}s &nbsp; Trial 2: {1}s ]", Document.StandOnRightLegTrial1,
                Document.StandOnRightLegTrial2);
        }

        if (Document.CompensatorySteppingCorrectionForward == 2) lblCompensatorySteppingCorrectionForward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionForward, "Normal: Recovers independently, one single large step (second realignment step is allowed)");
        else if (Document.CompensatorySteppingCorrectionForward == 1) lblCompensatorySteppingCorrectionForward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionForward, "Moderate: More than one step used to recover equilibrium");
        else if (Document.CompensatorySteppingCorrectionForward == 0) lblCompensatorySteppingCorrectionForward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionForward, "Severe: No step, OR would fall if not caught, OR falls spontaneously");

        if (Document.CompensatorySteppingCorrectionBackward == 2) lblCompensatorySteppingCorrectionBackward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionBackward, "Normal: Recovers independently, one single large step");
        else if (Document.CompensatorySteppingCorrectionBackward == 1) lblCompensatorySteppingCorrectionBackward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionBackward, "Moderate: More than one step used to recover equilibrium");
        else if (Document.CompensatorySteppingCorrectionBackward == 0) lblCompensatorySteppingCorrectionBackward.Text = FormatAnswer(Document.CompensatorySteppingCorrectionBackward, "Severe: No step, OR would fall if not caught, OR falls spontaneously");

        if (Document.CompensatorySteppingCorrectionLateralLeft == 2) lblCompensatorySteppingCorrectionLateralLeft.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralLeft, "Recovers independently with 1 step (crossover or lateral OK)");
        else if (Document.CompensatorySteppingCorrectionLateralLeft == 1) lblCompensatorySteppingCorrectionLateralLeft.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralLeft, "Moderate: Several steps to recover equilibrium");
        else if (Document.CompensatorySteppingCorrectionLateralLeft == 0) lblCompensatorySteppingCorrectionLateralLeft.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralLeft, "Severe: Falls, or cannot step");

        if (Document.CompensatorySteppingCorrectionLateralRight == 2) lblCompensatorySteppingCorrectionLateralRight.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralRight, "Recovers independently with 1 step (crossover or lateral OK)");
        else if (Document.CompensatorySteppingCorrectionLateralRight == 1) lblCompensatorySteppingCorrectionLateralRight.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralRight, "Moderate: Several steps to recover equilibrium");
        else if (Document.CompensatorySteppingCorrectionLateralRight == 0) lblCompensatorySteppingCorrectionLateralRight.Text = FormatAnswer(Document.CompensatorySteppingCorrectionLateralRight, "Severe: Falls, or cannot step");

        if (Document.EyesOpenFirmSurface == 2) lblEyesOpenFirmSurface.Text = FormatAnswer(Document.EyesOpenFirmSurface, "Normal: 30 seconds");
        else if (Document.EyesOpenFirmSurface == 1) lblEyesOpenFirmSurface.Text = FormatAnswer(Document.EyesOpenFirmSurface, "Moderate: < 30 seconds");
        else if (Document.EyesOpenFirmSurface == 0) lblEyesOpenFirmSurface.Text = FormatAnswer(Document.EyesOpenFirmSurface, "Severe: Unable");
        if (Document.EyesOpenFirmSurfaceTime.HasValue) 
            lblEyesOpenFirmSurfaceTime.Text = string.Format(" &nbsp; [{0}s]", Document.EyesOpenFirmSurfaceTime);

        if (Document.EyesClosedFirmSurface == 2) lblEyesClosedFirmSurface.Text = FormatAnswer(Document.EyesClosedFirmSurface, "Normal: 30 seconds");
        else if (Document.EyesClosedFirmSurface == 1) lblEyesClosedFirmSurface.Text = FormatAnswer(Document.EyesClosedFirmSurface, "Moderate: < 30 seconds");
        else if (Document.EyesClosedFirmSurface == 0) lblEyesClosedFirmSurface.Text = FormatAnswer(Document.EyesClosedFirmSurface, "Severe: Unable");
        if (Document.EyesClosedFirmSurfaceTime.HasValue)
            lblEyesClosedFirmSurfaceTime.Text = string.Format(" &nbsp; [{0}s]", Document.EyesClosedFirmSurfaceTime);


        if (Document.InclineEyesClosed == 2) lblInclineEyesClosed.Text = FormatAnswer(Document.InclineEyesClosed, "Normal: Stands independently 30 seconds and aligns with gravity");
        else if (Document.InclineEyesClosed == 1) lblInclineEyesClosed.Text = FormatAnswer(Document.InclineEyesClosed, "Moderate: Stands independently < 30 seconds OR aligns with surface");
        else if (Document.InclineEyesClosed == 0) lblInclineEyesClosed.Text = FormatAnswer(Document.InclineEyesClosed, "Severe: Unable");
        if (Document.InclineEyesClosedTime.HasValue)
            lblInclineEyesClosedTime.Text = string.Format(" &nbsp; [{0}s]", Document.InclineEyesClosedTime);

        if (Document.ChangeInGaitSpeed == 2) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Normal: Significantly changes walking speed without imbalance");
        else if (Document.ChangeInGaitSpeed == 1) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Moderate: Unable to change walking speed or signs of imbalance");
        else if (Document.ChangeInGaitSpeed == 0) lblChangeInGaitSpeed.Text = FormatAnswer(Document.ChangeInGaitSpeed, "Severe: Unable to achieve significant change in walking speed AND signs of imbalance");

        if (Document.WalkingWithHeadTurnsHorizontal == 2) lblWalkingWithHeadTurnsHorizontal.Text = FormatAnswer(Document.WalkingWithHeadTurnsHorizontal, "Normal: Performs head turns with no change in gait speed and good balance");
        else if (Document.WalkingWithHeadTurnsHorizontal == 1) lblWalkingWithHeadTurnsHorizontal.Text = FormatAnswer(Document.WalkingWithHeadTurnsHorizontal, "Moderate: Performs head turns with reduction in gait speed");
        else if (Document.WalkingWithHeadTurnsHorizontal == 0) lblWalkingWithHeadTurnsHorizontal.Text = FormatAnswer(Document.WalkingWithHeadTurnsHorizontal, "Severe: Performs head turns with imbalance");

        if (Document.WalkWithPivotTurns == 2) lblWalkWithPivotTurns.Text = FormatAnswer(Document.WalkWithPivotTurns, "Normal: Turns with feet close FAST (≤ 3 steps) with good balance");
        else if (Document.WalkWithPivotTurns == 1) lblWalkWithPivotTurns.Text = FormatAnswer(Document.WalkWithPivotTurns, "Moderate: Turns with feet close SLOW (≥ 4 steps) with good balance");
        else if (Document.WalkWithPivotTurns == 0) lblWalkWithPivotTurns.Text = FormatAnswer(Document.WalkWithPivotTurns, "Severe: Cannot turn with feet close at any speed without imbalance");

        if (Document.StepsOverObstacles == 2) lblStepsOverObstacles.Text = FormatAnswer(Document.StepsOverObstacles, "Normal: Able to step over box with minimal change of gait speed and with good balance");
        else if (Document.StepsOverObstacles == 1) lblStepsOverObstacles.Text = FormatAnswer(Document.StepsOverObstacles, "Moderate: Steps over box but touches box OR displays cautious behavior by slowing gait");
        else if (Document.StepsOverObstacles == 0) lblStepsOverObstacles.Text = FormatAnswer(Document.StepsOverObstacles, "Severe: Unable to step over box OR steps around box");

        if (Document.TimedUpandGowithDualTasks == 2) lblTimedUpandGowithDualTasks.Text = FormatAnswer(Document.TimedUpandGowithDualTasks, "Normal: No noticeable change in sitting, standing or walking while backward counting when compared to TUG without Dual Task");
        else if (Document.TimedUpandGowithDualTasks == 1) lblTimedUpandGowithDualTasks.Text = FormatAnswer(Document.TimedUpandGowithDualTasks, "Moderate: Dual Task affects either counting OR walking (> 10%) when compared to the TUG without Dual Task");
        else if (Document.TimedUpandGowithDualTasks == 0) lblTimedUpandGowithDualTasks.Text = FormatAnswer(Document.TimedUpandGowithDualTasks, "Severe: Stops counting while walking OR stops walking while counting");

        lblReactivePosturalControlSubScore.Text = Document.ReactivePosturalControlSubScore.ToString();
        lblSensoryOrientationSubScore.Text = Document.SensoryOrientationSubScore.ToString();
        lblDynamicGaitSubScore.Text = Document.DynamicGaitSubScore.ToString();
        lblTotalScore.Text = Document.MiniBESTestScore.ToString();
        lblAssistiveDeviceUsedDuringTest.Text = Document.AssistiveDeviceUsed.Sanitize();
        lblBesComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MiniBESComments).Sanitize();
        
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.MiniBESTestScore.HasValue;
        tblAssistiveDeviceUsedDuringTest.Visible = Document.AssistiveDeviceUsed.HasValue();
        tblComments.Visible = Document.MiniBESComments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    #endregion
}