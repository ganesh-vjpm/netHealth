using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_FootAnkleDocumentViewer : DocumentViewer<FootAnkleDocument>
{

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
        else
        {
            hdrOverview.Visible = false;
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        #region FOOT/ANKLE: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints, false);

        if (Document.ScreeningComments.HasValue() || Document.Observations.HasValue() ||
            Document.Palpation.HasValue() ||
            Document.AssociatedJoints.Count > 0)
        {
            hdrOverview.Visible = false;
        }

        lblPlantarPressure.Text = Document.PlantarPressure.Sanitize();

        lblOrthosis.Text = Formatting.CheckboxAnswers(
            Document.OrthosisNone, "None",
            Document.OrthosisRightFoot, "Right Foot",
            Document.OrthosisLeftFoot, "Left Foot",
            Document.Orthosis.HasValue(), Document.Orthosis.Sanitize());

        #endregion

        #region FOOT/ANKLE: RANGE OF MOTION

        lblAnkleDorsiflexionInitialStrengthRight.Text = Document.AnkleDorsiflexionInitialStrengthRight.Sanitize();
        lblAnkleDorsiflexionInitialAromRight.Text = Document.AnkleDorsiflexionInitialAromRight.Sanitize();
        lblAnkleDorsiflexionInitialPromRight.Text = Document.AnkleDorsiflexionInitialPromRight.Sanitize();
        lblAnkleDorsiflexionCurrentStrengthRight.Text = Document.AnkleDorsiflexionCurrentStrengthRight.Sanitize();
        lblAnkleDorsiflexionCurrentAromRight.Text = Document.AnkleDorsiflexionCurrentAromRight.Sanitize();
        lblAnkleDorsiflexionCurrentPromRight.Text = Document.AnkleDorsiflexionCurrentPromRight.Sanitize();
        lblAnkleDorsiflexionGoalStrengthRight.Text = Document.AnkleDorsiflexionGoalStrengthRight.Sanitize();
        lblAnkleDorsiflexionGoalAromRight.Text = Document.AnkleDorsiflexionGoalAromRight.Sanitize();
        lblAnkleDorsiflexionGoalPromRight.Text = Document.AnkleDorsiflexionGoalPromRight.Sanitize();

        lblAnklePlantarflexionInitialStrengthRight.Text = Document.AnklePlantarflexionInitialStrengthRight.Sanitize();
        lblAnklePlantarflexionInitialAromRight.Text = Document.AnklePlantarflexionInitialAromRight.Sanitize();
        lblAnklePlantarflexionInitialPromRight.Text = Document.AnklePlantarflexionInitialPromRight.Sanitize();
        lblAnklePlantarflexionCurrentStrengthRight.Text = Document.AnklePlantarflexionCurrentStrengthRight.Sanitize();
        lblAnklePlantarflexionCurrentAromRight.Text = Document.AnklePlantarflexionCurrentAromRight.Sanitize();
        lblAnklePlantarflexionCurrentPromRight.Text = Document.AnklePlantarflexionCurrentPromRight.Sanitize();
        lblAnklePlantarflexionGoalStrengthRight.Text = Document.AnklePlantarflexionGoalStrengthRight.Sanitize();
        lblAnklePlantarflexionGoalAromRight.Text = Document.AnklePlantarflexionGoalAromRight.Sanitize();
        lblAnklePlantarflexionGoalPromRight.Text = Document.AnklePlantarflexionGoalPromRight.Sanitize();

        lblAnkleEversionInitialStrengthRight.Text = Document.AnkleEversionInitialStrengthRight.Sanitize();
        lblAnkleEversionInitialAromRight.Text = Document.AnkleEversionInitialAromRight.Sanitize();
        lblAnkleEversionInitialPromRight.Text = Document.AnkleEversionInitialPromRight.Sanitize();
        lblAnkleEversionCurrentStrengthRight.Text = Document.AnkleEversionCurrentStrengthRight.Sanitize();
        lblAnkleEversionCurrentAromRight.Text = Document.AnkleEversionCurrentAromRight.Sanitize();
        lblAnkleEversionCurrentPromRight.Text = Document.AnkleEversionCurrentPromRight.Sanitize();
        lblAnkleEversionGoalStrengthRight.Text = Document.AnkleEversionGoalStrengthRight.Sanitize();
        lblAnkleEversionGoalAromRight.Text = Document.AnkleEversionGoalAromRight.Sanitize();
        lblAnkleEversionGoalPromRight.Text = Document.AnkleEversionGoalPromRight.Sanitize();

        lblAnkleInversionInitialStrengthRight.Text = Document.AnkleInversionInitialStrengthRight.Sanitize();
        lblAnkleInversionInitialAromRight.Text = Document.AnkleInversionInitialAromRight.Sanitize();
        lblAnkleInversionInitialPromRight.Text = Document.AnkleInversionInitialPromRight.Sanitize();
        lblAnkleInversionCurrentStrengthRight.Text = Document.AnkleInversionCurrentStrengthRight.Sanitize();
        lblAnkleInversionCurrentAromRight.Text = Document.AnkleInversionCurrentAromRight.Sanitize();
        lblAnkleInversionCurrentPromRight.Text = Document.AnkleInversionCurrentPromRight.Sanitize();
        lblAnkleInversionGoalStrengthRight.Text = Document.AnkleInversionGoalStrengthRight.Sanitize();
        lblAnkleInversionGoalAromRight.Text = Document.AnkleInversionGoalAromRight.Sanitize();
        lblAnkleInversionGoalPromRight.Text = Document.AnkleInversionGoalPromRight.Sanitize();

        lblAnkleDorsiflexionInitialStrengthLeft.Text = Document.AnkleDorsiflexionInitialStrengthLeft.Sanitize();
        lblAnkleDorsiflexionInitialAromLeft.Text = Document.AnkleDorsiflexionInitialAromLeft.Sanitize();
        lblAnkleDorsiflexionInitialPromLeft.Text = Document.AnkleDorsiflexionInitialPromLeft.Sanitize();
        lblAnkleDorsiflexionCurrentStrengthLeft.Text = Document.AnkleDorsiflexionCurrentStrengthLeft.Sanitize();
        lblAnkleDorsiflexionCurrentAromLeft.Text = Document.AnkleDorsiflexionCurrentAromLeft.Sanitize();
        lblAnkleDorsiflexionCurrentPromLeft.Text = Document.AnkleDorsiflexionCurrentPromLeft.Sanitize();
        lblAnkleDorsiflexionGoalStrengthLeft.Text = Document.AnkleDorsiflexionGoalStrengthLeft.Sanitize();
        lblAnkleDorsiflexionGoalAromLeft.Text = Document.AnkleDorsiflexionGoalAromLeft.Sanitize();
        lblAnkleDorsiflexionGoalPromLeft.Text = Document.AnkleDorsiflexionGoalPromLeft.Sanitize();

        lblAnklePlantarflexionInitialStrengthLeft.Text = Document.AnklePlantarflexionInitialStrengthLeft.Sanitize();
        lblAnklePlantarflexionInitialAromLeft.Text = Document.AnklePlantarflexionInitialAromLeft.Sanitize();
        lblAnklePlantarflexionInitialPromLeft.Text = Document.AnklePlantarflexionInitialPromLeft.Sanitize();
        lblAnklePlantarflexionCurrentStrengthLeft.Text = Document.AnklePlantarflexionCurrentStrengthLeft.Sanitize();
        lblAnklePlantarflexionCurrentAromLeft.Text = Document.AnklePlantarflexionCurrentAromLeft.Sanitize();
        lblAnklePlantarflexionCurrentPromLeft.Text = Document.AnklePlantarflexionCurrentPromLeft.Sanitize();
        lblAnklePlantarflexionGoalStrengthLeft.Text = Document.AnklePlantarflexionGoalStrengthLeft.Sanitize();
        lblAnklePlantarflexionGoalAromLeft.Text = Document.AnklePlantarflexionGoalAromLeft.Sanitize();
        lblAnklePlantarflexionGoalPromLeft.Text = Document.AnklePlantarflexionGoalPromLeft.Sanitize();

        lblAnkleEversionInitialStrengthLeft.Text = Document.AnkleEversionInitialStrengthLeft.Sanitize();
        lblAnkleEversionInitialAromLeft.Text = Document.AnkleEversionInitialAromLeft.Sanitize();
        lblAnkleEversionInitialPromLeft.Text = Document.AnkleEversionInitialPromLeft.Sanitize();
        lblAnkleEversionCurrentStrengthLeft.Text = Document.AnkleEversionCurrentStrengthLeft.Sanitize();
        lblAnkleEversionCurrentAromLeft.Text = Document.AnkleEversionCurrentAromLeft.Sanitize();
        lblAnkleEversionCurrentPromLeft.Text = Document.AnkleEversionCurrentPromLeft.Sanitize();
        lblAnkleEversionGoalStrengthLeft.Text = Document.AnkleEversionGoalStrengthLeft.Sanitize();
        lblAnkleEversionGoalAromLeft.Text = Document.AnkleEversionGoalAromLeft.Sanitize();
        lblAnkleEversionGoalPromLeft.Text = Document.AnkleEversionGoalPromLeft.Sanitize();

        lblAnkleInversionInitialStrengthLeft.Text = Document.AnkleInversionInitialStrengthLeft.Sanitize();
        lblAnkleInversionInitialAromLeft.Text = Document.AnkleInversionInitialAromLeft.Sanitize();
        lblAnkleInversionInitialPromLeft.Text = Document.AnkleInversionInitialPromLeft.Sanitize();
        lblAnkleInversionCurrentStrengthLeft.Text = Document.AnkleInversionCurrentStrengthLeft.Sanitize();
        lblAnkleInversionCurrentAromLeft.Text = Document.AnkleInversionCurrentAromLeft.Sanitize();
        lblAnkleInversionCurrentPromLeft.Text = Document.AnkleInversionCurrentPromLeft.Sanitize();
        lblAnkleInversionGoalStrengthLeft.Text = Document.AnkleInversionGoalStrengthLeft.Sanitize();
        lblAnkleInversionGoalAromLeft.Text = Document.AnkleInversionGoalAromLeft.Sanitize();
        lblAnkleInversionGoalPromLeft.Text = Document.AnkleInversionGoalPromLeft.Sanitize();

        lblFootSupinationPromRight.Text = Document.FootSupinationPromRight.Sanitize();
        lblFootSupinationPromLeft.Text = Document.FootSupinationPromLeft.Sanitize();
        lblFootSupinationEndFeel.Text = Document.FootSupinationEndFeel.Sanitize();
        lblFootPronationPromRight.Text = Document.FootPronationPromRight.Sanitize();
        lblFootPronationPromLeft.Text = Document.FootPronationPromLeft.Sanitize();
        lblFootPronationEndFeel.Text = Document.FootPronationEndFeel.Sanitize();
        lblFootCalcanealInversionPromRight.Text = Document.FootCalcanealInversionPromRight.Sanitize();
        lblFootCalcanealInversionPromLeft.Text = Document.FootCalcanealInversionPromLeft.Sanitize();
        lblFootCalcanealInversionEndFeel.Text = Document.FootCalcanealInversionEndFeel.Sanitize();
        lblFootCalcanealEversionPromRight.Text = Document.FootCalcanealEversionPromRight.Sanitize();
        lblFootCalcanealEversionPromLeft.Text = Document.FootCalcanealEversionPromLeft.Sanitize();
        lblFootCalcanealEversionEndFeel.Text = Document.FootCalcanealEversionEndFeel.Sanitize();
        lblFootForefootOnHindfootInSubtalarNeutralPromRight.Text = Document.FootForefootOnHindfootInSubtalarNeutralPromRight.Sanitize();
        lblFootForefootOnHindfootInSubtalarNeutralPromLeft.Text = Document.FootForefootOnHindfootInSubtalarNeutralPromLeft.Sanitize();
        lblFootForefootOnHindfootInSubtalarNeutralEndFeel.Text = Document.FootForefootOnHindfootInSubtalarNeutralEndFeel.Sanitize();
        lblFootGreatToeExtensionPromRight.Text = Document.FootGreatToeExtensionPromRight.Sanitize();
        lblFootGreatToeExtensionPromLeft.Text = Document.FootGreatToeExtensionPromLeft.Sanitize();
        lblFootGreatToeExtensionEndFeel.Text = Document.FootGreatToeExtensionEndFeel.Sanitize();

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

        #endregion

        #region FOOT/ANKLE: SPECIAL TEST AND MEASURES
        if (Document.BaseOfSupport.HasValue())
            lblBaseSupport.Text = Document.BaseOfSupport.Sanitize();
        lblBaseSupportUnit.Text = Document.StanceUnit.Sanitize();

        if (Document.CalcanealRestingPositionRight.HasValue)
            lblCalcanealRight.Text = Document.CalcanealRestingPositionRight.ToString();
        if (Document.CalcanealRestingPositionLeft.HasValue)
            lblCalcanealLeft.Text = Document.CalcanealRestingPositionLeft.ToString();
        if (Document.TibialVaruminStanceRight.HasValue)
            lblTibialRight.Text = Document.TibialVaruminStanceRight.ToString();
        if (Document.TibialVaruminStanceLeft.HasValue)
            lblTibialLeft.Text = Document.TibialVaruminStanceLeft.ToString();
        if (Document.RelaxedEversionAngleRight.HasValue)
            lblAngleRight.Text = Document.RelaxedEversionAngleRight.ToString();
        if (Document.RelaxedEversionAngleLeft.HasValue)
            lblAngleLeft.Text = Document.RelaxedEversionAngleLeft.ToString();
        lblStanceComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.StanceComments).Sanitize();
        lblFootDuringGait.Text = Formatting.CheckboxAnswers(
            Document.CalcaneusinNeutral, "Calcaneus in neutral at heel strike",
            Document.OverPronationofForefoot, "Over pronation of forefoot",
            Document.WeightisPosterior, "Weight is posterior",
            Document.SupinationofForefoot, "Supination of forefoot");
        lblRunningComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RunningComments).Sanitize();

        if (Document.Figure8MeasurementRight.HasValue)
            lblFigure8Right.Text = Document.Figure8MeasurementRight.ToString();
        lblFigure8RightUnit.Text = Document.EdemaUnit;

        if (Document.Figure8MeasurementLeft.HasValue)
            lblFigure8Left.Text = Document.Figure8MeasurementLeft.ToString();
        lblFigure8LeftUnit.Text = lblFigure8RightUnit.Text;
        if (Document.Figure8Difference.HasValue)
            lblFigure8Diff.Text = Document.Figure8Difference.ToString();
        lblFigure8DiffUnit.Text = lblFigure8RightUnit.Text;

        if (Document.MetatarsalPhalangealGirthRight.HasValue)
            lblMetatarsalRight.Text = Document.MetatarsalPhalangealGirthRight.ToString();
        lblMetatarsalRightUnit.Text = Document.EdemaUnit.Sanitize();

        if (Document.MetatarsalPhalangealGirthLeft.HasValue)
            lblMetatarsalLeft.Text = Document.MetatarsalPhalangealGirthLeft.ToString();
        lblMetatarsalLeftUnit.Text = lblFigure8RightUnit.Text;
        if (Document.MetatarsalPhalangealGirthDiff.HasValue)
            lblMetatarsalDiff.Text = Document.MetatarsalPhalangealGirthDiff.ToString();
        lblMetatarsalDiffUnit.Text = lblFigure8RightUnit.Text;
        lblEdemaComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.EdemaComments).Sanitize();

        if (Document.PosteriorTibialArteryPulse.HasValue)
        {
            lblArteryPulse.Text = Formatting.CheckboxAnswers(
                Document.PosteriorTibialArteryPulse == 1, "Within normal limits",
                Document.PosteriorTibialArteryPulse == 2, "Abnormal",
                Document.PosteriorTibialArteryPulseText.HasValue(), Document.PosteriorTibialArteryPulseText.Sanitize());
        }

        if (Document.DorsalisPedisArteryPulse.HasValue)
        {
            lblDorsalis.Text = Formatting.CheckboxAnswers(
                Document.DorsalisPedisArteryPulse == 1, "Within normal limits",
                Document.DorsalisPedisArteryPulse == 2, "Abnormal",
                Document.DorsalisPedisArteryPulseText.HasValue(), Document.DorsalisPedisArteryPulseText.Sanitize());
        }
        specialTestsViewer.BindLabels(Document.SpecialTests);

        #endregion
    }

    private void HideAnswers()
    {
        #region FOOT/ANKLE: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints, false);
        if (!Document.PlantarPressure.HasValue())
            tblPlantarPressure.Visible = false;
        if (!Document.OrthosisNone && !Document.OrthosisRightFoot && !Document.OrthosisLeftFoot && !Document.Orthosis.HasValue())
            tblOrthosis.Visible = false;

        if (!Document.ScreeningComments.HasValue() && !Document.Observations.HasValue() &&
            !Document.Palpation.HasValue() &&
            Document.AssociatedJoints.Count == 0 && !tblPlantarPressure.Visible && !tblOrthosis.Visible)
        {
            hdrOverview.Visible = false;
        }

        #endregion

        #region FOOT/ANKLE: RANGE OF MOTION

        if (!Document.ShowInitial)
        {
            trAnkleDorsiflexionInitialRight.Visible = false;
            trAnklePlantarflexionInitialRight.Visible = false;
            trAnkleEversionInitialRight.Visible = false;
            trAnkleInversionInitialRight.Visible = false;
            trAnkleDorsiflexionInitialLeft.Visible = false;
            trAnklePlantarflexionInitialLeft.Visible = false;
            trAnkleEversionInitialLeft.Visible = false;
            trAnkleInversionInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trAnkleDorsiflexionCurrentRight.Visible = false;
            trAnklePlantarflexionCurrentRight.Visible = false;
            trAnkleEversionCurrentRight.Visible = false;
            trAnkleInversionCurrentRight.Visible = false;
            trAnkleDorsiflexionCurrentLeft.Visible = false;
            trAnklePlantarflexionCurrentLeft.Visible = false;
            trAnkleEversionCurrentLeft.Visible = false;
            trAnkleInversionCurrentLeft.Visible = false;
        }
        if (!Document.ShowGoal)
        {
            trAnkleDorsiflexionGoalRight.Visible = false;
            trAnklePlantarflexionGoalRight.Visible = false;
            trAnkleEversionGoalRight.Visible = false;
            trAnkleInversionGoalRight.Visible = false;
            trAnkleDorsiflexionGoalLeft.Visible = false;
            trAnklePlantarflexionGoalLeft.Visible = false;
            trAnkleEversionGoalLeft.Visible = false;
            trAnkleInversionGoalLeft.Visible = false;
        }

        if (!Document.ShowInitial && !Document.ShowCurrent && !Document.ShowGoal)
        {
            trLeftHeader.Visible = false;
            trRightHeader.Visible = false;
        }

        if (!Document.AnkleDorsiflexionInitialAromRight.HasValue() && !Document.AnkleDorsiflexionInitialPromRight.HasValue() && !Document.AnkleDorsiflexionInitialStrengthRight.HasValue())
        {
            trAnkleDorsiflexionInitialRight.Visible = false;
        }
        if (!Document.AnkleDorsiflexionCurrentAromRight.HasValue() && !Document.AnkleDorsiflexionCurrentPromRight.HasValue() && !Document.AnkleDorsiflexionCurrentStrengthRight.HasValue())
        {
            trAnkleDorsiflexionCurrentRight.Visible = false;
        }
        if (!Document.AnkleDorsiflexionGoalAromRight.HasValue() && !Document.AnkleDorsiflexionGoalPromRight.HasValue() && !Document.AnkleDorsiflexionGoalStrengthRight.HasValue())
        {
            trAnkleDorsiflexionGoalRight.Visible = false;
        }
        if (!trAnkleDorsiflexionInitialRight.Visible && !trAnkleDorsiflexionCurrentRight.Visible &&
            !trAnkleDorsiflexionGoalRight.Visible)
        {
            trAnkleDorsiflexionHeaderRight.Visible = false;
        }

        if (!Document.AnklePlantarflexionInitialAromRight.HasValue() && !Document.AnklePlantarflexionInitialPromRight.HasValue() && !Document.AnklePlantarflexionInitialStrengthRight.HasValue())
        {
            trAnklePlantarflexionInitialRight.Visible = false;
        }
        if (!Document.AnklePlantarflexionCurrentAromRight.HasValue() && !Document.AnklePlantarflexionCurrentPromRight.HasValue() && !Document.AnklePlantarflexionCurrentStrengthRight.HasValue())
        {
            trAnklePlantarflexionCurrentRight.Visible = false;
        }
        if (!Document.AnklePlantarflexionGoalAromRight.HasValue() && !Document.AnklePlantarflexionGoalPromRight.HasValue() && !Document.AnklePlantarflexionGoalStrengthRight.HasValue())
        {
            trAnklePlantarflexionGoalRight.Visible = false;
        }
        if (!trAnklePlantarflexionInitialRight.Visible && !trAnklePlantarflexionCurrentRight.Visible &&
            !trAnklePlantarflexionGoalRight.Visible)
        {
            trAnklePlantarflexionHeaderRight.Visible = false;
        }

        if (!Document.AnkleEversionInitialAromRight.HasValue() && !Document.AnkleEversionInitialPromRight.HasValue() && !Document.AnkleEversionInitialStrengthRight.HasValue())
        {
            trAnkleEversionInitialRight.Visible = false;
        }
        if (!Document.AnkleEversionCurrentAromRight.HasValue() && !Document.AnkleEversionCurrentPromRight.HasValue() && !Document.AnkleEversionCurrentStrengthRight.HasValue())
        {
            trAnkleEversionCurrentRight.Visible = false;
        }
        if (!Document.AnkleEversionGoalAromRight.HasValue() && !Document.AnkleEversionGoalPromRight.HasValue() && !Document.AnkleEversionGoalStrengthRight.HasValue())
        {
            trAnkleEversionGoalRight.Visible = false;
        }
        if (!trAnkleEversionInitialRight.Visible && !trAnkleEversionCurrentRight.Visible &&
            !trAnkleEversionGoalRight.Visible)
        {
            trAnkleEversionHeaderRight.Visible = false;
        }

        if (!Document.AnkleInversionInitialAromRight.HasValue() && !Document.AnkleInversionInitialPromRight.HasValue() && !Document.AnkleInversionInitialStrengthRight.HasValue())
        {
            trAnkleInversionInitialRight.Visible = false;
        }
        if (!Document.AnkleInversionCurrentAromRight.HasValue() && !Document.AnkleInversionCurrentPromRight.HasValue() && !Document.AnkleInversionCurrentStrengthRight.HasValue())
        {
            trAnkleInversionCurrentRight.Visible = false;
        }
        if (!Document.AnkleInversionGoalAromRight.HasValue() && !Document.AnkleInversionGoalPromRight.HasValue() && !Document.AnkleInversionGoalStrengthRight.HasValue())
        {
            trAnkleInversionGoalRight.Visible = false;
        }
        if (!trAnkleInversionInitialRight.Visible && !trAnkleInversionCurrentRight.Visible &&
            !trAnkleInversionGoalRight.Visible)
        {
            trAnkleInversionHeaderRight.Visible = false;
        }

        if (!trAnkleDorsiflexionHeaderRight.Visible && !trAnklePlantarflexionHeaderRight.Visible &&
            !trAnkleEversionHeaderRight.Visible && !trAnkleInversionHeaderRight.Visible)
        {
            trRightHeader.Visible = false;
        }


        if (!Document.AnkleDorsiflexionInitialAromLeft.HasValue() && !Document.AnkleDorsiflexionInitialPromLeft.HasValue() && !Document.AnkleDorsiflexionInitialStrengthLeft.HasValue())
        {
            trAnkleDorsiflexionInitialLeft.Visible = false;
        }
        if (!Document.AnkleDorsiflexionCurrentAromLeft.HasValue() && !Document.AnkleDorsiflexionCurrentPromLeft.HasValue() && !Document.AnkleDorsiflexionCurrentStrengthLeft.HasValue())
        {
            trAnkleDorsiflexionCurrentLeft.Visible = false;
        }
        if (!Document.AnkleDorsiflexionGoalAromLeft.HasValue() && !Document.AnkleDorsiflexionGoalPromLeft.HasValue() && !Document.AnkleDorsiflexionGoalStrengthLeft.HasValue())
        {
            trAnkleDorsiflexionGoalLeft.Visible = false;
        }
        if (!trAnkleDorsiflexionInitialLeft.Visible && !trAnkleDorsiflexionCurrentLeft.Visible &&
            !trAnkleDorsiflexionGoalLeft.Visible)
        {
            trAnkleDorsiflexionHeaderLeft.Visible = false;
        }

        if (!Document.AnklePlantarflexionInitialAromLeft.HasValue() && !Document.AnklePlantarflexionInitialPromLeft.HasValue() && !Document.AnklePlantarflexionInitialStrengthLeft.HasValue())
        {
            trAnklePlantarflexionInitialLeft.Visible = false;
        }
        if (!Document.AnklePlantarflexionCurrentAromLeft.HasValue() && !Document.AnklePlantarflexionCurrentPromLeft.HasValue() && !Document.AnklePlantarflexionCurrentStrengthLeft.HasValue())
        {
            trAnklePlantarflexionCurrentLeft.Visible = false;
        }
        if (!Document.AnklePlantarflexionGoalAromLeft.HasValue() && !Document.AnklePlantarflexionGoalPromLeft.HasValue() && !Document.AnklePlantarflexionGoalStrengthLeft.HasValue())
        {
            trAnklePlantarflexionGoalLeft.Visible = false;
        }
        if (!trAnklePlantarflexionInitialLeft.Visible && !trAnklePlantarflexionCurrentLeft.Visible &&
            !trAnklePlantarflexionGoalLeft.Visible)
        {
            trAnklePlantarflexionHeaderLeft.Visible = false;
        }

        if (!Document.AnkleEversionInitialAromLeft.HasValue() && !Document.AnkleEversionInitialPromLeft.HasValue() && !Document.AnkleEversionInitialStrengthLeft.HasValue())
        {
            trAnkleEversionInitialLeft.Visible = false;
        }
        if (!Document.AnkleEversionCurrentAromLeft.HasValue() && !Document.AnkleEversionCurrentPromLeft.HasValue() && !Document.AnkleEversionCurrentStrengthLeft.HasValue())
        {
            trAnkleEversionCurrentLeft.Visible = false;
        }
        if (!Document.AnkleEversionGoalAromLeft.HasValue() && !Document.AnkleEversionGoalPromLeft.HasValue() && !Document.AnkleEversionGoalStrengthLeft.HasValue())
        {
            trAnkleEversionGoalLeft.Visible = false;
        }
        if (!trAnkleEversionInitialLeft.Visible && !trAnkleEversionCurrentLeft.Visible &&
            !trAnkleEversionGoalLeft.Visible)
        {
            trAnkleEversionHeaderLeft.Visible = false;
        }

        if (!Document.AnkleInversionInitialAromLeft.HasValue() && !Document.AnkleInversionInitialPromLeft.HasValue() && !Document.AnkleInversionInitialStrengthLeft.HasValue())
        {
            trAnkleInversionInitialLeft.Visible = false;
        }
        if (!Document.AnkleInversionCurrentAromLeft.HasValue() && !Document.AnkleInversionCurrentPromLeft.HasValue() && !Document.AnkleInversionCurrentStrengthLeft.HasValue())
        {
            trAnkleInversionCurrentLeft.Visible = false;
        }
        if (!Document.AnkleInversionGoalAromLeft.HasValue() && !Document.AnkleInversionGoalPromLeft.HasValue() && !Document.AnkleInversionGoalStrengthLeft.HasValue())
        {
            trAnkleInversionGoalLeft.Visible = false;
        }
        if (!trAnkleInversionInitialLeft.Visible && !trAnkleInversionCurrentLeft.Visible &&
            !trAnkleInversionGoalLeft.Visible)
        {
            trAnkleInversionHeaderLeft.Visible = false;
        }

        if (!trAnkleDorsiflexionHeaderLeft.Visible && !trAnklePlantarflexionHeaderLeft.Visible &&
            !trAnkleEversionHeaderLeft.Visible && !trAnkleInversionHeaderLeft.Visible)
        {
            trLeftHeader.Visible = false;
        }

        if (!Document.FootSupinationPromRight.HasValue() && !Document.FootSupinationPromLeft.HasValue() &&
            !Document.FootSupinationEndFeel.HasValue())
        {
            trSupination.Visible = false;
        }
        if (!Document.FootPronationPromRight.HasValue() && !Document.FootPronationPromLeft.HasValue() &&
            !Document.FootPronationEndFeel.HasValue())
        {
            trPronation.Visible = false;
        }
        if (!Document.FootCalcanealInversionPromRight.HasValue() && !Document.FootCalcanealInversionPromLeft.HasValue() &&
            !Document.FootCalcanealInversionEndFeel.HasValue())
        {
            trCalcanealInversion.Visible = false;
        }
        if (!Document.FootCalcanealEversionPromRight.HasValue() && !Document.FootCalcanealEversionPromLeft.HasValue() &&
            !Document.FootCalcanealEversionEndFeel.HasValue())
        {
            trCalcanealEversion.Visible = false;
        }
        if (!Document.FootForefootOnHindfootInSubtalarNeutralPromRight.HasValue() && !Document.FootForefootOnHindfootInSubtalarNeutralPromLeft.HasValue() &&
            !Document.FootForefootOnHindfootInSubtalarNeutralEndFeel.HasValue())
        {
            trForefootOnHindfootInSubtalarNeutral.Visible = false;
        }
        if (!Document.FootGreatToeExtensionPromRight.HasValue() && !Document.FootGreatToeExtensionPromLeft.HasValue() &&
            !Document.FootGreatToeExtensionEndFeel.HasValue())
        {
            trGreatToeExtension.Visible = false;
        }
    
        if (!trSupination.Visible && !trPronation.Visible && !trCalcanealInversion.Visible &&
            !trCalcanealEversion.Visible
            && !trForefootOnHindfootInSubtalarNeutral.Visible && !trGreatToeExtension.Visible)
        {
            tblFootROM.Visible = false;
            spnFootROMHeader.Visible = false;
        }

        if (!Document.RangeOfMotionComments.HasValue())
        {
            tblRangeOfMotionComments.Visible = false;
        }

        if (!trRightHeader.Visible && !trLeftHeader.Visible)
        {
            spnAnkleROMHeader.Visible = false;
        }

        if (!trRightHeader.Visible && !trLeftHeader.Visible && !tblRangeOfMotionComments.Visible && !tblFootROM.Visible)
        {
            hdrROM.Visible = false;
        }

        #endregion

        #region FOOT/ANKLE: SPECIAL TEST AND MEASURES

        trBaseSupport.Visible = Document.BaseOfSupport.HasValue();
        if (!Document.CalcanealRestingPositionRight.HasValue)
            tdCalcanealRestingRight.InnerText = "";
        if (!Document.CalcanealRestingPositionLeft.HasValue)
            tdCalcanealRestingLeft.InnerText = "";
        trCalcanealResting.Visible = Document.CalcanealRestingPositionRight.HasValue || Document.CalcanealRestingPositionLeft.HasValue;
        if(!Document.TibialVaruminStanceRight.HasValue)
            tdTibialVarumRight.InnerText = "";
        if (!Document.TibialVaruminStanceLeft.HasValue)
            tdTibialVarumLeft.InnerText = "";
        trTibialVarum.Visible = Document.TibialVaruminStanceRight.HasValue || Document.TibialVaruminStanceLeft.HasValue;
        if (!Document.RelaxedEversionAngleRight.HasValue)
            tdRelaxedAngleRight.InnerText = "";
        if(!Document.RelaxedEversionAngleLeft.HasValue)
            tdRelaxedAngleLeft.InnerText = "";
        trRelaxedAngle.Visible = Document.RelaxedEversionAngleRight.HasValue || Document.RelaxedEversionAngleLeft.HasValue;
        trStanceComments.Visible = Document.StanceComments.HasValue();

        trRunnigComments.Visible = Document.RunningComments.HasValue();
        trFootDuringGait.Visible = Document.CalcaneusinNeutral ||
                                   Document.OverPronationofForefoot ||
                                   Document.WeightisPosterior ||
                                   Document.SupinationofForefoot ||
                                   trRunnigComments.Visible;

        if (!Document.Figure8MeasurementRight.HasValue)
            tdFigure8Right.InnerText = "";
        if (!Document.Figure8MeasurementLeft.HasValue)
            tdFigure8Left.InnerText = "";
        trFigure8.Visible = Document.Figure8MeasurementRight.HasValue || Document.Figure8MeasurementLeft.HasValue;
        tdFigure8Diff.Visible = Document.Figure8Difference.HasValue;
        if (!Document.MetatarsalPhalangealGirthRight.HasValue)
            tdMetatarsalRight.InnerText = "";
        if (!Document.MetatarsalPhalangealGirthLeft.HasValue)
            tdMetatarsalLeft.InnerText = "";
        trMetatarsal.Visible = Document.MetatarsalPhalangealGirthRight.HasValue || Document.MetatarsalPhalangealGirthLeft.HasValue;
        tdMetatarsalDiff.Visible = Document.MetatarsalPhalangealGirthDiff.HasValue;
        trEdemaComments.Visible = Document.EdemaComments.HasValue();

        trArteryPulse.Visible = Document.PosteriorTibialArteryPulse.HasValue || Document.PosteriorTibialArteryPulseText.HasValue();
        trDorsalis.Visible = Document.DorsalisPedisArteryPulse.HasValue || Document.DorsalisPedisArteryPulseText.HasValue();

        trCirculation.Visible = trArteryPulse.Visible || trDorsalis.Visible;

        trFootStance.Visible = trBaseSupport.Visible || trCalcanealResting.Visible || trTibialVarum.Visible || trStanceComments.Visible;
        trEdema.Visible = trFigure8.Visible || trMetatarsal.Visible || trEdemaComments.Visible;

        specialTestsViewer.HideAnswers(Document.SpecialTests);
        trSpecialTests.Visible = Document.SpecialTests.Count > 0;
        spanSpecialTests.Visible = trFootStance.Visible || trFootDuringGait.Visible || trCirculation.Visible || trSpecialTests.Visible;

        #endregion
    }

    #endregion

}