using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_VestibularDocumentViewer : DocumentViewer<VestibularDocument>
{
    public string Discipline { get; set; }
    public const string PTAOTADescriptionHeader = "Description";
    public const string PTAOTAMinutesHeader = "Minutes";
    public string PTAOTAAssitantLabel { get; set; } = "";
    public string PTAOTALabel { get; set; } = "";

    #region overrides

    public override void RenderViewer()
    {
        if (this.Document.TreatmentCycleID.HasValue)
        {
            var treatmentCycle = TreatmentCycle.GetTreatmentCycle(this.Document.TreatmentCycleID.Value);
            Discipline = treatmentCycle.Discipline;
            PTAOTAAssitantLabel = $"{Discipline}A provided treatment independent of {Discipline}";
            PTAOTALabel = $"{Discipline} treatment";
        }
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        rptVestibularCpt4CodeGroupAssistant.DataSource = Document.VestibularCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptVestibularCpt4CodeGroupAssistant.DataBind();
        divPTAOTAVestibularAssitant.Visible = Document.VestibularCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptVestibularCpt4CodeGroup.DataSource = Document.VestibularCpt4CodeGroup.Cpt4CodeModels;
        rptVestibularCpt4CodeGroup.DataBind();
        divPTAOTAVestibular.Visible = Document.VestibularCpt4CodeGroup.Cpt4CodeModels.Any();

        lblPrimaryComplaints.Text = Formatting.CheckboxAnswers(
            Document.Dysequilibrium, "Dysequilibrium",
            Document.Vertigo, "Vertigo",
            Document.Oscillopsia, "Oscillopsia",
            Document.MotionSickness, "Motion Sickness",
            Document.Lightheadedness, "Lightheadedness",
            Document.RockingOrSwaying, "Rocking or Swaying",
            Document.Diplopia, "Diplopia",
            Document.FloatingSwimmingDisconnected, "Floating, Swimming, Disconnected");

        lblNatureOfOnset.Text = Formatting.ReplaceLineBreaksForHTML(Document.NatureOfOnset).Sanitize();


        lblExacerbatingFactors.Text = Formatting.CheckboxAnswers(
            Document.BendingOver, "Bending over",
            Document.RollingInBed, "Rolling in bed",
            Document.LookingUp, "Looking up",
            Document.OptokineticMovement, "Optokinetic movement",
            Document.TurningHead, "Turning head",
            Document.Walking, "Walking",
            Document.SupineToFromSitting, "Supine to/from sitting",
            Document.WalkingInBusyEnvironment, "Walking in busy environment");

        lblDuration.Text = string.Format("Duration: {0} {1}", Document.Duration.Sanitize(), Document.DurationUnit);
        lblFrequency.Text = string.Format("Frequency: {0} {1}", Document.Frequency.Sanitize(),
            Document.FrequencyConstant ? "Constant" : null);

        lblExacerbatingFactorComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ExacerbatingFactorComments).Sanitize();

        lblRelievingFactors.Text = Formatting.CheckboxAnswers(
            Document.Medication, "Medication",
            Document.SittingStill, "Sitting still",
            Document.LyingDown, "Lying down",
            Document.ClosingEyes, "Closing eyes");

        lblRelievingFactorsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RelievingFactorComments).Sanitize();

        lblConcurrentComplaints.Text = Formatting.CheckboxAnswers(
            Document.HearingLoss, string.Format("Hearing Loss{0}", Document.HearingLossRLB.HasValue() ? TranslateRLB(Document.HearingLossRLB) : null),
            Document.PeripheralNeuropathy, "Peripheral Neuropathy",
            Document.AuralFullness, string.Format("Aural Fullness{0}", Document.AuralFullnessRLB.HasValue() ? TranslateRLB(Document.AuralFullnessRLB) : null),
            Document.CervicalPain, "Cervical Pain",
            Document.Tinnitus, string.Format("Tinnitus{0}", Document.TinnitusRLB.HasValue() ? TranslateRLB(Document.TinnitusRLB) : null),
            Document.Headache, "Headache",
            Document.NauseaVomiting, "Nausea, Vomiting",
            Document.FallsOrNearFalls, "Falls or Near Falls",
            Document.Burning, "Burning",
            Document.ConcurrentComplaintOrthostaticHypotension, "Orthostatic Hypotension",
            Document.Electrical, "Electrical",
            Document.MemoryLoss, "Memory Loss");

        lblConcurrentComplaintComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ConcurrentComplaintComments).Sanitize();

        lblSymptomRatingVertigo.Text = Document.SymptomRatingVertigo.Sanitize();
        lblSymptomRatingDysequilibrium.Text = Document.SymptomRatingDysequilibrium.Sanitize();
        lblSymptomRatingOscillopsia.Text = Document.SymptomRatingOscillopsia.Sanitize();

        lblSpontaneousNystagmusRoomlight.Text = TranslatePositiveNegative(Document.SpontaneousNystagmusRoomLight);
        lblSpontaneousNystagmusSuppress.Text = TranslatePositiveNegative(Document.SpontaneousNystagmusVisionSuppressed);
        lblGazeHoldingRoomlight.Text = TranslatePositiveNegative(Document.GazeHoldingNystgmusRoomLight);
        lblGazeHoldingNystagmusVisionSupressed.Text = TranslatePositiveNegative(Document.GazeHoldingNystagmusVisionSuppressed);

        lblSkewDeviation.Text = TranslateSkewDeviationRoomLight(Document.SkewDeviationRoomLight);
        lblSmoothPursuit.Text = TranslateSmoothPursuit(Document.SmoothPursuit);
        lblSaccadesRoomLight.Text = TranslateSaccadesAndVOR(Document.SaccadesRoomLight);

        lblHorizontalHeadImpulseTest.Text = TranslateAssessmentMethods(Document.HorizontalHeadImpulseTest);
        lblVerticalHeadImpulseTest.Text = TranslateAssessmentMethods(Document.VerticalHeadImpulseTest);

        lblSnellenChart.Text = TranslateAssessmentMethods(Document.SnellenChart);
        lblHeadShakingNystagmus.Text = TranslateAssessmentMethods(Document.HeadShakingNystagmus);

        lblVORCancellation.Text = TranslateSaccadesAndVOR(Document.VorCancellation);

        lblStaticVisualAcuity.Text = Document.StaticVisualAcuity.Sanitize();
        lblDynamicVisualAcuityHorizontal.Text = Document.DynamicVisualAcuityHorizontal.Sanitize();
        lblDynamicVisualAcuityVertical.Text = Document.DynamicVisualAcuityVertical.Sanitize();
        lblDynamicVisualAcuityHorizontalActivity.Text = TranslateVisualAcuitityActivity(Document.DynamicVisualAcuityHorizontalActivity);
        lblDynamicVisualAcuityVerticalActivity.Text = TranslateVisualAcuitityActivity(Document.DynamicVisualAcuityVerticalActivity);

        lblPressureTestinRoomLight.Text = TranslatePositiveNegative(Document.PressureTestinRoomLight);
        lblPressureTestwithVisionSuppressed.Text = TranslatePositiveNegative(Document.PressureTestwithVisionSuppressed);
        lblHyperventilationTestinRoomLight.Text = TranslatePositiveNegative(Document.HyperVentilationinRoomLight);
        lblHyperventilationTestwithVisionSupressed.Text = TranslatePositiveNegative(Document.HyperVentilationTestwithVisionSuppressed);

        lblOcularComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.OcularComments).Sanitize();
        lblCervicogenicAssessment.Text = Formatting.ReplaceLineBreaksForHTML(Document.CervicogenicAssessmentComments).Sanitize();

        if (Document.OrthostaticHypotension.HasValue)
        {
            lblOrthostaticHypotension.Text = Document.OrthostaticHypotension == 1 ? "Yes" : "No";
        }

        lblSupineFiveMinutes.Text = Document.SupineFiveMinutes.Sanitize();
        lblSupineToStanding.Text = Document.SupineToStanding.Sanitize();

        if (Document.VertebralArteryScreen.HasValue)
        {
            lblVertebralArteryScreen.Text = TranslatePositiveNegative(Document.VertebralArteryScreen);
        }

        if (Document.SharpPurserTest.HasValue)
        {
            lblSharpPurserTest.Text = TranslatePositiveNegative(Document.SharpPurserTest);
        }

        if (Document.DixHallpikeLeft.HasValue)
        {
            lblDixHallpikeLeft.Text = TranslatePositiveNegative(Document.DixHallpikeLeft);
        }

        lblLeftLatency.Text = Document.LeftLatency.Sanitize();
        lblLeftDuration.Text = Document.LeftDuration.Sanitize();
        lblLeftRebound.Text = Document.LeftRebound.Sanitize();

        if (Document.NystagmusTorsionalLeft)
        {
            lblLeftTorsional.Text = string.Format("Torsional{0}",
                Document.NystagmusTorsionalLeftSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusTorsionalLeftSide)
                    : null);
        }

        if (Document.NystagmusUpbeatingLeft)
        {
            lblLeftUpbeating.Text = string.Format("Upbeating{0}",
                Document.NystagmusUpbeatingLeftSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusUpbeatingLeftSide)
                    : null);
        }

        if (Document.NystagmusDownBeatingLeft)
        {
            lblLeftDownbeating.Text = string.Format("Downbeating{0}",
                Document.NystagmusDownbeatingLeftSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusDownbeatingLeftSide)
                    : null);
        }

        if (Document.DixHallpikeRight.HasValue)
        {
            lblDixhallpikeRight.Text = TranslatePositiveNegative(Document.DixHallpikeRight);
        }

        lblRightLatency.Text = Document.RightLatency.Sanitize();
        lblRightDuration.Text = Document.RightDuration.Sanitize();
        lblRightRebound.Text = Document.RightRebound.Sanitize();

        if (Document.NystagmusTorsionalRight)
        {
            lblRightTorsional.Text = string.Format("Torsional{0}",
                Document.NystagmusTorsionalRightSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusTorsionalRightSide)
                    : null);
        }

        if (Document.NystagmusUpbeatingRight)
        {
            lblRightUpbeating.Text = string.Format("Upbeating{0}",
                Document.NystagmusUpbeatingRightSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusUpbeatingRightSide)
                    : null);
        }

        if (Document.NystagmusDownBeatingRight)
        {
            lblRightDownbeating.Text = string.Format("Downbeating{0}",
                Document.NystagmusDownbeatingRightSide.HasValue
                    ? " - " + TranslateLeftRight(Document.NystagmusDownbeatingRightSide)
                    : null);
        }

        if (Document.RollTestLeft.HasValue)
        {
            lblRollTestLeft.Text = TranslatePositiveNegative(Document.RollTestLeft);
        }

        if (Document.RollTestLeftGeotropic.HasValue)
        {
            lblRollTestLeftGeotropic.Text = TranslateRollTest(Document.RollTestLeftGeotropic);
        }

        lblRollTestLeftDuration.Text = Document.RollTestLeftDuration.Sanitize();
        
        if (Document.RollTestRight.HasValue)
        {
            lblRollTestRight.Text = TranslatePositiveNegative(Document.RollTestRight);
        }

        if (Document.RollTestRightGeotropic.HasValue)
        {
            lblRollTestRightGeotropic.Text = TranslateRollTest(Document.RollTestRightGeotropic);
        }

        lblRollTestRightDuration.Text = Document.RollTestRightDuration.Sanitize();

        if (Document.AffectedSideTreatment.HasValue)
        {
            lblAffectedSideTreatment.Text = TranslateLeftRight(Document.AffectedSideTreatment);
        }

        lblPositionalTestingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PositionalTestingComments).Sanitize();

    }

    private void HideAnswers()
    {
        
        //Vestibular Symptoms

        if (!Document.Dysequilibrium && !Document.Vertigo && !Document.Oscillopsia && !Document.MotionSickness
            && !Document.Lightheadedness && !Document.RockingOrSwaying && !Document.Diplopia &&
            !Document.FloatingSwimmingDisconnected)
        {
            divPrimaryComplaints.Visible = false;
        }
        if (!Document.NatureOfOnset.HasValue())
        {
            divNatureOfOnset.Visible = false;
        }
        if (!Document.BendingOver && !Document.RollingInBed && !Document.LookingUp && !Document.OptokineticMovement
            && !Document.TurningHead && !Document.Walking && !Document.SupineToFromSitting &&
            !Document.WalkingInBusyEnvironment)
        {
            divExacerbatingFactors.Visible = false;
        }
        if (!Document.Duration.HasValue() && !Document.DurationUnit.HasValue() && !Document.Frequency.HasValue() && !Document.FrequencyConstant)
        {
            divDurationFrequency.Visible = false;
        }
        if (!Document.Duration.HasValue() && !Document.DurationUnit.HasValue())
        {
            tdDuration.Visible = false;
        }
        if (!Document.Frequency.HasValue() && !Document.FrequencyConstant)
        {
            tdFrequency.Visible = false;
        }
        if (!Document.ExacerbatingFactorComments.HasValue())
        {
            divExacerbatingFactorComments.Visible = false;
        }
        if (!Document.Medication && !Document.SittingStill && !Document.LyingDown && !Document.ClosingEyes)
        {
            divRelievingFactors.Visible = false;
        }
        if (!Document.RelievingFactorComments.HasValue())
        {
            divRelievingFactorsComments.Visible = false;
        }
        if (!Document.HearingLoss && !Document.PeripheralNeuropathy && !Document.AuralFullness && !Document.CervicalPain
            && !Document.Tinnitus && !Document.Headache && !Document.NauseaVomiting && !Document.FallsOrNearFalls
            && !Document.Burning && !Document.ConcurrentComplaintOrthostaticHypotension && !Document.Electrical && !Document.MemoryLoss)
        {
            divConcurrentComplaints.Visible = false;
        }
        if (!Document.ConcurrentComplaintComments.HasValue())
        {
            divConcurrentComplaintComments.Visible = false;
        }
        if (!Document.SymptomRatingVertigo.HasValue() && !Document.SymptomRatingDysequilibrium.HasValue() && !Document.SymptomRatingOscillopsia.HasValue())
        {
            divSymptomRatingVisualAnalogScales.Visible = false;
        }
        if (!Document.SymptomRatingVertigo.HasValue())
        {
            tdSymptomRatingVertigo.Visible = false;
        }
        if (!Document.SymptomRatingDysequilibrium.HasValue())
        {
            tdSymptomRatingDysequilibrium.Visible = false;
        }
        if (!Document.SymptomRatingOscillopsia.HasValue())
        {
            tdSymptomRatingOscillopsia.Visible = false;
        }

        if (!divPrimaryComplaints.Visible && !divNatureOfOnset.Visible && !divExacerbatingFactors.Visible && !divDurationFrequency.Visible && !tdDuration.Visible &&
            !tdFrequency.Visible && !divExacerbatingFactorComments.Visible && !divRelievingFactors.Visible && !divRelievingFactorsComments.Visible &&
            !divConcurrentComplaints.Visible && !divConcurrentComplaintComments.Visible && !divSymptomRatingVisualAnalogScales.Visible && !tdSymptomRatingVertigo.Visible &&
            !tdSymptomRatingDysequilibrium.Visible && !tdSymptomRatingOscillopsia.Visible)
        {
            headerVestibularSymptoms.Visible = false;
        }

        //Oculomotor Function

        tblOcularComments.Visible = lblOcularComments.Text.HasValue();
        tblCerviogenicComments.Visible = lblCervicogenicAssessment.Text.HasValue();
        trSpontaneousNystagmusRoomlight.Visible = Document.SpontaneousNystagmusRoomLight.HasValue;
        trSpontaneousNystagmusSuppress.Visible = Document.SpontaneousNystagmusVisionSuppressed.HasValue;
        trGazeHoldingRoomlight.Visible = Document.GazeHoldingNystgmusRoomLight.HasValue;
        trGazeHoldingNystagmusVisionSupressed.Visible = Document.GazeHoldingNystagmusVisionSuppressed.HasValue;
        trSkewDeviation.Visible = Document.SkewDeviationRoomLight.HasValue;
        trSmoothPursuit.Visible = Document.SmoothPursuit.HasValue;
        trSaccadesRoomLight.Visible = Document.SaccadesRoomLight.HasValue;
        trHorizontalHeadImpulseTest.Visible = Document.HorizontalHeadImpulseTest.HasValue;
        trVerticalHeadImpulseTest.Visible = Document.VerticalHeadImpulseTest.HasValue;
        trSnellenChart.Visible = Document.SnellenChart.HasValue;
        trHeadShakingNystagmus.Visible = Document.HeadShakingNystagmus.HasValue;
        trVORCancellation.Visible = Document.VorCancellation.HasValue;
        trStaticVisualAcuity.Visible = Document.StaticVisualAcuity.HasValue();
        tdDynamicVisualAcuityHorizontal.Visible = Document.DynamicVisualAcuityHorizontal.HasValue();
        tdDynamicVisualAcuityVertical.Visible = Document.DynamicVisualAcuityVertical.HasValue();
        trDynamicVisualAcuityActivity.Visible = Document.DynamicVisualAcuityHorizontalActivity.HasValue ||
                                                Document.DynamicVisualAcuityVerticalActivity.HasValue;
        trPressureTestinRoomLight.Visible = Document.PressureTestinRoomLight.HasValue;
        trPressureTestwithVisionSuppressed.Visible = Document.PressureTestwithVisionSuppressed.HasValue;
        trHyperventilationTestinRoomLight.Visible = Document.HyperVentilationinRoomLight.HasValue;
        trHyperventilationTestwithVisionSupressed.Visible = Document.HyperVentilationTestwithVisionSuppressed.HasValue;

        var showSection1 = true;
        var showSection2 = true;
        var showSection3 = true;
        var showSection4 = true;
        var showSection5 = true;
        var showSection6 = true;

        if (!trSpontaneousNystagmusRoomlight.Visible && !trSpontaneousNystagmusSuppress.Visible && !trGazeHoldingRoomlight.Visible && !trGazeHoldingNystagmusVisionSupressed.Visible)
            showSection1 = false;
        if (!trSkewDeviation.Visible && !trSmoothPursuit.Visible && !trSaccadesRoomLight.Visible)
            showSection2 = false;
        if (!trHorizontalHeadImpulseTest.Visible && !trVerticalHeadImpulseTest.Visible && !trSnellenChart.Visible && !trHeadShakingNystagmus.Visible)
        {
            trAssessmentMethods.Visible = false;
            showSection3 = false;
        }
        if (!trVORCancellation.Visible)
            showSection4 = false;
        if (!trStaticVisualAcuity.Visible && !tdDynamicVisualAcuityHorizontal.Visible && !tdDynamicVisualAcuityVertical.Visible)
        {
            trLogMAText.Visible = false;
            showSection5 = false;
        }
        if (!trPressureTestinRoomLight.Visible && !trPressureTestwithVisionSuppressed.Visible && !trHyperventilationTestinRoomLight.Visible && !trHyperventilationTestwithVisionSupressed.Visible)
            showSection6 = false;

        // Hide the entire oculomotor section if no questions are visible
        if (!showSection1 && !showSection2 && !showSection3 && !showSection4 &&
            !showSection5 && !showSection6 && !tblOcularComments.Visible && !tblCerviogenicComments.Visible)
            divOculomotor.Visible = false;

        if (!Document.OrthostaticHypotension.HasValue)
            tblOrthostaticHypotension.Visible = false;

        if (!Document.SupineFiveMinutes.HasValue())
        {
            tdSupineFiveMinutes.Visible = false;
        }

        if (!Document.SupineToStanding.HasValue())
        {
            tdSupineToStanding.Visible = false;
        }

        if (!Document.SupineFiveMinutes.HasValue() && !Document.SupineToStanding.HasValue())
        {
            tblSupineToStanding.Visible = false;
        }

        if (!Document.VertebralArteryScreen.HasValue)
            trVertebralArteryScreen.Visible = false;
        if (!Document.SharpPurserTest.HasValue)
            trSharpPurserTest.Visible = false;

        if (!Document.VertebralArteryScreen.HasValue && !Document.SharpPurserTest.HasValue)
        {
            divVertebralArteryScreen.Visible = false;
        }

        if (!Document.DixHallpikeLeft.HasValue)
        {
            trDixHallpikeLeft.Visible = false;
            trNystagmusLeft.Visible = false;
        }
        else
        {
            if (Document.DixHallpikeLeft.Value == 2)
            {
                tdLeftLatency.Visible = false;
                tdLeftDuration.Visible = false;
                tdLeftRebound.Visible = false;
                trNystagmusLeft.Visible = false;
            }
        }
        if (!Document.LeftLatency.HasValue())
            tdLeftLatency.Visible = false;
        if (!Document.LeftDuration.HasValue())
            tdLeftDuration.Visible = false;
        if (!Document.LeftRebound.HasValue())
            tdLeftRebound.Visible = false;
        if (!Document.NystagmusTorsionalLeft)
            tdLeftTorsional.Visible = false;
        if (!Document.NystagmusUpbeatingLeft)
            tdLeftUpbeating.Visible = false;
        if (!Document.NystagmusDownBeatingLeft)
            tdLeftDownbeating.Visible = false;

        if (!Document.DixHallpikeRight.HasValue)
        {
            trDixhallpikeRight.Visible = false;
            trNystagmusRight.Visible = false;
        }
        else
        {
            if (Document.DixHallpikeRight.Value == 2)
            {
                tdRightLatency.Visible = false;
                tdRightDuration.Visible = false;
                tdRightRebound.Visible = false;
                trNystagmusRight.Visible = false;
            }
        }
        if (!Document.RightLatency.HasValue())
            tdRightLatency.Visible = false;
        if (!Document.RightDuration.HasValue())
            tdRightDuration.Visible = false;
        if (!Document.RightRebound.HasValue())
            tdRightRebound.Visible = false;
        if (!Document.NystagmusTorsionalRight)
            tdRightTorsional.Visible = false;
        if (!Document.NystagmusUpbeatingRight)
            tdRightUpbeating.Visible = false;
        if (!Document.NystagmusDownBeatingRight)
            tdRightDownbeating.Visible = false;
        
        if (!Document.RollTestLeft.HasValue)
            trRollTestLeft.Visible = false;

        if (Document.RollTestLeft.HasValue && Document.RollTestLeft.Value != 1)
        {
            tdRollTestLeftGeotropic.Visible = false;
        }

        if (!Document.RollTestLeftDuration.HasValue())
            tdRollTestLeftDuration.Visible = false;

        if (!Document.RollTestRight.HasValue)
            trRollTestRight.Visible = false;

        if (Document.RollTestRight.HasValue && Document.RollTestRight.Value != 1)
        {
            tdRollTestRightGeotropic.Visible = false;
        }

        if (!Document.RollTestRightDuration.HasValue())
            tdRollTestRightDuration.Visible = false;

        if (!Document.AffectedSideTreatment.HasValue)
            tblAffectedSideTreatment.Visible = false;

        if (!Document.RollTestLeft.HasValue && !Document.RollTestRight.HasValue && !Document.AffectedSideTreatment.HasValue)
        {
            divRollTest.Visible = false;
        }

        if (!Document.PositionalTestingComments.HasValue())
            divPositionalTestingComments.Visible = false;

        if (!Document.OrthostaticHypotension.HasValue && !Document.SupineFiveMinutes.HasValue() &&
            !Document.SupineToStanding.HasValue() && !Document.DixHallpikeLeft.HasValue &&
            !Document.VertebralArteryScreen.HasValue && !Document.SharpPurserTest.HasValue &&
            !Document.DixHallpikeLeft.HasValue && !Document.LeftLatency.HasValue() &&
            !Document.LeftDuration.HasValue() && !Document.LeftRebound.HasValue() && !Document.DixHallpikeRight.HasValue &&
            !Document.RightLatency.HasValue() &&
            !Document.RightDuration.HasValue() && !Document.RightRebound.HasValue() && !Document.RollTestLeft.HasValue &&
            !Document.RollTestRight.HasValue &&
            !Document.AffectedSideTreatment.HasValue && !Document.PositionalTestingComments.HasValue())
        {
            headerVestibularPositionalTests.Visible = false;
        }
    }

    private string TranslateRLB(string value)
    {
        var text = string.Empty;

        switch (value)
        {
            case "R":
                text = " (Right)";
                break;
            case "L":
                text = " (Left)";
                break;
            case "B":
                text = " (Both)";
                break;
        }

        return text;
    }

    private string TranslateLeftRight(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Left";
                break;
            case 2:
                text = "Right";
                break;
        }

        return text;
    }

    private string TranslatePositiveNegative(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Positive";
                break;
            case 2:
                text = "Negative";
                break;
        }

        return text;
    }

    private string TranslateSkewDeviationRoomLight(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Positive Right (Eye Up)";
                break;
            case 2:
                text = "Positive Left (Eye Up)";
                break;
            case 3:
                text = "Negative";
                break;
        }

        return text;
    }

    private string TranslateSmoothPursuit(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Normal";
                break;
            case 2:
                text = "Asymmetrical";
                break;
            case 3:
                text = "Saccadic";
                break;
            case 4:
                text = "Direction Changing Nystagmus";
                break;
        }

        return text;
    }

    private string TranslateSaccadesAndVOR(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Normal";
                break;
            case 2:
                text = "Abnormal (central sign)";
                break;
        }

        return text;
    }

    private string TranslateAssessmentMethods(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Normal";
                break;
            case 2:
                text = "Abnormal Left";
                break;
            case 3:
                text = "Abnormal Right";
                break;
            case 4:
                text = "Abnormal Bilaterally";
                break;
        }

        return text;
    }

    private string TranslateVisualAcuitityActivity(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                text = "Adequate for Normal Functional Activity";
                break;
            case 2:
                text = "Inadequate for Normal Functional Activity";
                break;
        }

        return text;
    }

    private string TranslateRollTest(int? value)
    {
        var text = string.Empty;

        switch (value)
        {
            case 1:
                if(Document.Version.HasValue && Document.Version.Value == 2)
                {
                    text = "Geotropic (Canalithiasis)";
                }
                else
                {
                    text = "Geotropic (Canaliathiasis)";
                }

                break;
            case 2:
                text = "Apogeotropic (Cupulolithiasis)";
                break;
        }

        return text;
    }

    #endregion
    protected void rptVestibularCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblVestibularCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblVestibularCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptVestibularCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblVestibularCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblVestibularCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }
}