using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_WristDocumentViewer : DocumentViewer<WristDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        #region WRIST: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion

        #region WRIST: RANGE OF MOTION

        lblFlexionInitialAromRight.Text = Document.FlexionInitialAromRight.Sanitize();
        lblFlexionInitialPromRight.Text = Document.FlexionInitialPromRight.Sanitize();
        lblFlexionInitialStrengthRight.Text = Document.FlexionInitialStrengthRight.Sanitize();

        lblFlexionCurrentAromRight.Text = Document.FlexionCurrentAromRight.Sanitize();
        lblFlexionCurrentPromRight.Text = Document.FlexionCurrentPromRight.Sanitize();
        lblFlexionCurrentStrengthRight.Text = Document.FlexionCurrentStrengthRight.Sanitize();

        lblFlexionGoalAromRight.Text = Document.FlexionGoalAromRight.Sanitize();
        lblFlexionGoalPromRight.Text = Document.FlexionGoalPromRight.Sanitize();
        lblFlexionGoalStrengthRight.Text = Document.FlexionGoalStrengthRight.Sanitize();

        lblExtensionInitialAromRight.Text = Document.ExtensionInitialAromRight.Sanitize();
        lblExtensionInitialPromRight.Text = Document.ExtensionInitialPromRight.Sanitize();
        lblExtensionInitialStrengthRight.Text = Document.ExtensionInitialStrengthRight.Sanitize();

        lblExtensionCurrentAromRight.Text = Document.ExtensionCurrentAromRight.Sanitize();
        lblExtensionCurrentPromRight.Text = Document.ExtensionCurrentPromRight.Sanitize();
        lblExtensionCurrentStrengthRight.Text = Document.ExtensionCurrentStrengthRight.Sanitize();

        lblExtensionGoalAromRight.Text = Document.ExtensionGoalAromRight.Sanitize();
        lblExtensionGoalPromRight.Text = Document.ExtensionGoalPromRight.Sanitize();
        lblExtensionGoalStrengthRight.Text = Document.ExtensionGoalStrengthRight.Sanitize();

        lblUlnarDeviationInitialAromRight.Text = Document.UlnarDeviationInitialAromRight.Sanitize();
        lblUlnarDeviationInitialPromRight.Text = Document.UlnarDeviationInitialPromRight.Sanitize();
        lblUlnarDeviationInitialStrengthRight.Text = Document.UlnarDeviationInitialStrengthRight.Sanitize();

        lblUlnarDeviationCurrentAromRight.Text = Document.UlnarDeviationCurrentAromRight.Sanitize();
        lblUlnarDeviationCurrentPromRight.Text = Document.UlnarDeviationCurrentPromRight.Sanitize();
        lblUlnarDeviationCurrentStrengthRight.Text = Document.UlnarDeviationCurrentStrengthRight.Sanitize();

        lblUlnarDeviationGoalAromRight.Text = Document.UlnarDeviationGoalAromRight.Sanitize();
        lblUlnarDeviationGoalPromRight.Text = Document.UlnarDeviationGoalPromRight.Sanitize();
        lblUlnarDeviationGoalStrengthRight.Text = Document.UlnarDeviationGoalStrengthRight.Sanitize();

        lblRadialDeviationInitialAromRight.Text = Document.RadialDeviationInitialAromRight.Sanitize();
        lblRadialDeviationInitialPromRight.Text = Document.RadialDeviationInitialPromRight.Sanitize();
        lblRadialDeviationInitialStrengthRight.Text = Document.RadialDeviationInitialStrengthRight.Sanitize();

        lblRadialDeviationCurrentAromRight.Text = Document.RadialDeviationCurrentAromRight.Sanitize();
        lblRadialDeviationCurrentPromRight.Text = Document.RadialDeviationCurrentPromRight.Sanitize();
        lblRadialDeviationCurrentStrengthRight.Text = Document.RadialDeviationCurrentStrengthRight.Sanitize();

        lblRadialDeviationGoalAromRight.Text = Document.RadialDeviationGoalAromRight.Sanitize();
        lblRadialDeviationGoalPromRight.Text = Document.RadialDeviationGoalPromRight.Sanitize();
        lblRadialDeviationGoalStrengthRight.Text = Document.RadialDeviationGoalStrengthRight.Sanitize();


        lblFlexionInitialAromLeft.Text = Document.FlexionInitialAromLeft.Sanitize();
        lblFlexionInitialPromLeft.Text = Document.FlexionInitialPromLeft.Sanitize();
        lblFlexionInitialStrengthLeft.Text = Document.FlexionInitialStrengthLeft.Sanitize();

        lblFlexionCurrentAromLeft.Text = Document.FlexionCurrentAromLeft.Sanitize();
        lblFlexionCurrentPromLeft.Text = Document.FlexionCurrentPromLeft.Sanitize();
        lblFlexionCurrentStrengthLeft.Text = Document.FlexionCurrentStrengthLeft.Sanitize();

        lblFlexionGoalAromLeft.Text = Document.FlexionGoalAromLeft.Sanitize();
        lblFlexionGoalPromLeft.Text = Document.FlexionGoalPromLeft.Sanitize();
        lblFlexionGoalStrengthLeft.Text = Document.FlexionGoalStrengthLeft.Sanitize();

        lblExtensionInitialAromLeft.Text = Document.ExtensionInitialAromLeft.Sanitize();
        lblExtensionInitialPromLeft.Text = Document.ExtensionInitialPromLeft.Sanitize();
        lblExtensionInitialStrengthLeft.Text = Document.ExtensionInitialStrengthLeft.Sanitize();

        lblExtensionCurrentAromLeft.Text = Document.ExtensionCurrentAromLeft.Sanitize();
        lblExtensionCurrentPromLeft.Text = Document.ExtensionCurrentPromLeft.Sanitize();
        lblExtensionCurrentStrengthLeft.Text = Document.ExtensionCurrentStrengthLeft.Sanitize();

        lblExtensionGoalAromLeft.Text = Document.ExtensionGoalAromLeft.Sanitize();
        lblExtensionGoalPromLeft.Text = Document.ExtensionGoalPromLeft.Sanitize();
        lblExtensionGoalStrengthLeft.Text = Document.ExtensionGoalStrengthLeft.Sanitize();

        lblUlnarDeviationInitialAromLeft.Text = Document.UlnarDeviationInitialAromLeft.Sanitize();
        lblUlnarDeviationInitialPromLeft.Text = Document.UlnarDeviationInitialPromLeft.Sanitize();
        lblUlnarDeviationInitialStrengthLeft.Text = Document.UlnarDeviationInitialStrengthLeft.Sanitize();

        lblUlnarDeviationCurrentAromLeft.Text = Document.UlnarDeviationCurrentAromLeft.Sanitize();
        lblUlnarDeviationCurrentPromLeft.Text = Document.UlnarDeviationCurrentPromLeft.Sanitize();
        lblUlnarDeviationCurrentStrengthLeft.Text = Document.UlnarDeviationCurrentStrengthLeft.Sanitize();

        lblUlnarDeviationGoalAromLeft.Text = Document.UlnarDeviationGoalAromLeft.Sanitize();
        lblUlnarDeviationGoalPromLeft.Text = Document.UlnarDeviationGoalPromLeft.Sanitize();
        lblUlnarDeviationGoalStrengthLeft.Text = Document.UlnarDeviationGoalStrengthLeft.Sanitize();

        lblRadialDeviationInitialAromLeft.Text = Document.RadialDeviationInitialAromLeft.Sanitize();
        lblRadialDeviationInitialPromLeft.Text = Document.RadialDeviationInitialPromLeft.Sanitize();
        lblRadialDeviationInitialStrengthLeft.Text = Document.RadialDeviationInitialStrengthLeft.Sanitize();

        lblRadialDeviationCurrentAromLeft.Text = Document.RadialDeviationCurrentAromLeft.Sanitize();
        lblRadialDeviationCurrentPromLeft.Text = Document.RadialDeviationCurrentPromLeft.Sanitize();
        lblRadialDeviationCurrentStrengthLeft.Text = Document.RadialDeviationCurrentStrengthLeft.Sanitize();

        lblRadialDeviationGoalAromLeft.Text = Document.RadialDeviationGoalAromLeft.Sanitize();
        lblRadialDeviationGoalPromLeft.Text = Document.RadialDeviationGoalPromLeft.Sanitize();
        lblRadialDeviationGoalStrengthLeft.Text = Document.RadialDeviationGoalStrengthLeft.Sanitize();

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

        #endregion

        #region WRIST: EDEMA & SPECIAL TESTS
        specialTestsViewer.BindLabels(Document.SpecialTests);
        #endregion
    }

    private void HideAnswers()
    {
        #region WRIST: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion

        #region WRIST: RANGE OF MOTION

        if (!Document.ShowInitial)
        {
            trFlexionInitialRight.Visible = false;
            trExtensionInitialRight.Visible = false;
            trUlnarDeviationInitialRight.Visible = false;
            trRadialDeviationInitialRight.Visible = false;
            trFlexionInitialLeft.Visible = false;
            trExtensionInitialLeft.Visible = false;
            trUlnarDeviationInitialLeft.Visible = false;
            trRadialDeviationInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trFlexionCurrentRight.Visible = false;
            trExtensionCurrentRight.Visible = false;
            trUlnarDeviationCurrentRight.Visible = false;
            trRadialDeviationCurrentRight.Visible = false;
            trFlexionCurrentLeft.Visible = false;
            trExtensionCurrentLeft.Visible = false;
            trUlnarDeviationCurrentLeft.Visible = false;
            trRadialDeviationCurrentLeft.Visible = false;
        }
        if (!Document.ShowGoal)
        {
            trFlexionGoalRight.Visible = false;
            trExtensionGoalRight.Visible = false;
            trUlnarDeviationGoalRight.Visible = false;
            trRadialDeviationGoalRight.Visible = false;
            trFlexionGoalLeft.Visible = false;
            trExtensionGoalLeft.Visible = false;
            trUlnarDeviationGoalLeft.Visible = false;
            trRadialDeviationGoalLeft.Visible = false;
        }

        if (!Document.ShowInitial && !Document.ShowCurrent && !Document.ShowGoal)
        {
            trLeftHeader.Visible = false;
            trRightHeader.Visible = false;
        }

        if (!Document.FlexionInitialAromRight.HasValue() && !Document.FlexionInitialPromRight.HasValue() && !Document.FlexionInitialStrengthRight.HasValue())
        {
            trFlexionInitialRight.Visible = false;
        }
        if (!Document.FlexionCurrentAromRight.HasValue() && !Document.FlexionCurrentPromRight.HasValue() && !Document.FlexionCurrentStrengthRight.HasValue())
        {
            trFlexionCurrentRight.Visible = false;
        }
        if (!Document.FlexionGoalAromRight.HasValue() && !Document.FlexionGoalPromRight.HasValue() && !Document.FlexionGoalStrengthRight.HasValue())
        {
            trFlexionGoalRight.Visible = false;
        }
        if (!trFlexionInitialRight.Visible && !trFlexionCurrentRight.Visible && !trFlexionGoalRight.Visible)
        {
            trFlexionHeaderRight.Visible = false;
        }

        if (!Document.ExtensionInitialAromRight.HasValue() && !Document.ExtensionInitialPromRight.HasValue() && !Document.ExtensionInitialStrengthRight.HasValue())
        {
            trExtensionInitialRight.Visible = false;
        }
        if (!Document.ExtensionCurrentAromRight.HasValue() && !Document.ExtensionCurrentPromRight.HasValue() && !Document.ExtensionCurrentStrengthRight.HasValue())
        {
            trExtensionCurrentRight.Visible = false;
        }
        if (!Document.ExtensionGoalAromRight.HasValue() && !Document.ExtensionGoalPromRight.HasValue() && !Document.ExtensionGoalStrengthRight.HasValue())
        {
            trExtensionGoalRight.Visible = false;
        }
        if (!trExtensionInitialRight.Visible && !trExtensionCurrentRight.Visible && !trExtensionGoalRight.Visible)
        {
            trExtensionHeaderRight.Visible = false;
        }

        if (!Document.UlnarDeviationInitialAromRight.HasValue() && !Document.UlnarDeviationInitialPromRight.HasValue() && !Document.UlnarDeviationInitialStrengthRight.HasValue())
        {
            trUlnarDeviationInitialRight.Visible = false;
        }
        if (!Document.UlnarDeviationCurrentAromRight.HasValue() && !Document.UlnarDeviationCurrentPromRight.HasValue() && !Document.UlnarDeviationCurrentStrengthRight.HasValue())
        {
            trUlnarDeviationCurrentRight.Visible = false;
        }
        if (!Document.UlnarDeviationGoalAromRight.HasValue() && !Document.UlnarDeviationGoalPromRight.HasValue() && !Document.UlnarDeviationGoalStrengthRight.HasValue())
        {
            trUlnarDeviationGoalRight.Visible = false;
        }
        if (!trUlnarDeviationInitialRight.Visible && !trUlnarDeviationCurrentRight.Visible && !trUlnarDeviationGoalRight.Visible)
        {
            trUlnarDeviationHeaderRight.Visible = false;
        }

        if (!Document.RadialDeviationInitialAromRight.HasValue() && !Document.RadialDeviationInitialPromRight.HasValue() && !Document.RadialDeviationInitialStrengthRight.HasValue())
        {
            trRadialDeviationInitialRight.Visible = false;
        }
        if (!Document.RadialDeviationCurrentAromRight.HasValue() && !Document.RadialDeviationCurrentPromRight.HasValue() && !Document.RadialDeviationCurrentStrengthRight.HasValue())
        {
            trRadialDeviationCurrentRight.Visible = false;
        }
        if (!Document.RadialDeviationGoalAromRight.HasValue() && !Document.RadialDeviationGoalPromRight.HasValue() && !Document.RadialDeviationGoalStrengthRight.HasValue())
        {
            trRadialDeviationGoalRight.Visible = false;
        }
        if (!trRadialDeviationInitialRight.Visible && !trRadialDeviationCurrentRight.Visible && !trRadialDeviationGoalRight.Visible)
        {
            trRadialDeviationHeaderRight.Visible = false;
        }

        if (!trFlexionHeaderRight.Visible && !trExtensionHeaderRight.Visible && 
            !trUlnarDeviationHeaderRight.Visible && !trRadialDeviationHeaderRight.Visible)
        {
            trRightHeader.Visible = false;
        }

        if (!Document.FlexionInitialAromLeft.HasValue() && !Document.FlexionInitialPromLeft.HasValue() && !Document.FlexionInitialStrengthLeft.HasValue())
        {
            trFlexionInitialLeft.Visible = false;
        }
        if (!Document.FlexionCurrentAromLeft.HasValue() && !Document.FlexionCurrentPromLeft.HasValue() && !Document.FlexionCurrentStrengthLeft.HasValue())
        {
            trFlexionCurrentLeft.Visible = false;
        }
        if (!Document.FlexionGoalAromLeft.HasValue() && !Document.FlexionGoalPromLeft.HasValue() && !Document.FlexionGoalStrengthLeft.HasValue())
        {
            trFlexionGoalLeft.Visible = false;
        }
        if (!trFlexionInitialLeft.Visible && !trFlexionCurrentLeft.Visible && !trFlexionGoalLeft.Visible)
        {
            trFlexionHeaderLeft.Visible = false;
        }

        if (!Document.ExtensionInitialAromLeft.HasValue() && !Document.ExtensionInitialPromLeft.HasValue() && !Document.ExtensionInitialStrengthLeft.HasValue())
        {
            trExtensionInitialLeft.Visible = false;
        }
        if (!Document.ExtensionCurrentAromLeft.HasValue() && !Document.ExtensionCurrentPromLeft.HasValue() && !Document.ExtensionCurrentStrengthLeft.HasValue())
        {
            trExtensionCurrentLeft.Visible = false;
        }
        if (!Document.ExtensionGoalAromLeft.HasValue() && !Document.ExtensionGoalPromLeft.HasValue() && !Document.ExtensionGoalStrengthLeft.HasValue())
        {
            trExtensionGoalLeft.Visible = false;
        }
        if (!trExtensionInitialLeft.Visible && !trExtensionCurrentLeft.Visible && !trExtensionGoalLeft.Visible)
        {
            trExtensionHeaderLeft.Visible = false;
        }

        if (!Document.UlnarDeviationInitialAromLeft.HasValue() && !Document.UlnarDeviationInitialPromLeft.HasValue() && !Document.UlnarDeviationInitialStrengthLeft.HasValue())
        {
            trUlnarDeviationInitialLeft.Visible = false;
        }
        if (!Document.UlnarDeviationCurrentAromLeft.HasValue() && !Document.UlnarDeviationCurrentPromLeft.HasValue() && !Document.UlnarDeviationCurrentStrengthLeft.HasValue())
        {
            trUlnarDeviationCurrentLeft.Visible = false;
        }
        if (!Document.UlnarDeviationGoalAromLeft.HasValue() && !Document.UlnarDeviationGoalPromLeft.HasValue() && !Document.UlnarDeviationGoalStrengthLeft.HasValue())
        {
            trUlnarDeviationGoalLeft.Visible = false;
        }
        if (!trUlnarDeviationInitialLeft.Visible && !trUlnarDeviationCurrentLeft.Visible && !trUlnarDeviationGoalLeft.Visible)
        {
            trUlnarDeviationHeaderLeft.Visible = false;
        }

        if (!Document.RadialDeviationInitialAromLeft.HasValue() && !Document.RadialDeviationInitialPromLeft.HasValue() && !Document.RadialDeviationInitialStrengthLeft.HasValue())
        {
            trRadialDeviationInitialLeft.Visible = false;
        }
        if (!Document.RadialDeviationCurrentAromLeft.HasValue() && !Document.RadialDeviationCurrentPromLeft.HasValue() && !Document.RadialDeviationCurrentStrengthLeft.HasValue())
        {
            trRadialDeviationCurrentLeft.Visible = false;
        }
        if (!Document.RadialDeviationGoalAromLeft.HasValue() && !Document.RadialDeviationGoalPromLeft.HasValue() && !Document.RadialDeviationGoalStrengthLeft.HasValue())
        {
            trRadialDeviationGoalLeft.Visible = false;
        }
        if (!trRadialDeviationInitialLeft.Visible && !trRadialDeviationCurrentLeft.Visible && !trRadialDeviationGoalLeft.Visible)
        {
            trRadialDeviationHeaderLeft.Visible = false;
        }

        if (!trFlexionHeaderLeft.Visible && !trExtensionHeaderLeft.Visible &&
            !trUlnarDeviationHeaderLeft.Visible && !trRadialDeviationHeaderLeft.Visible)
        {
            trLeftHeader.Visible = false;
        }

        if (!Document.RangeOfMotionComments.HasValue())
        {
            tblRangeOfMotionComments.Visible = false;
        }

        if(!trRightHeader.Visible && !trLeftHeader.Visible && !tblRangeOfMotionComments.Visible)
        {
            hdrROM.Visible = false;
        }

        #endregion

        #region WRIST: EDEMA & SPECIAL TESTS
        hdrEdema.Visible = (Document.SpecialTests.Count > 0);
        specialTestsViewer.HideAnswers(Document.SpecialTests);
        #endregion
    }

    #endregion

}