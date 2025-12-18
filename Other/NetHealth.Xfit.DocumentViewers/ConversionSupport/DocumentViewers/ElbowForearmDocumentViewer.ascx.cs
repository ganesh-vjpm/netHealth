using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_ElbowForearmDocumentViewer : DocumentViewer<ElbowForearmDocument>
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
        #region ELBOW/FOREARM: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region ELBOW/FOREARM: RANGE OF MOTION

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

        lblSupinationInitialAromRight.Text = Document.SupinationInitialAromRight.Sanitize();
        lblSupinationInitialPromRight.Text = Document.SupinationInitialPromRight.Sanitize();
        lblSupinationInitialStrengthRight.Text = Document.SupinationInitialStrengthRight.Sanitize();

        lblSupinationCurrentAromRight.Text = Document.SupinationCurrentAromRight.Sanitize();
        lblSupinationCurrentPromRight.Text = Document.SupinationCurrentPromRight.Sanitize();
        lblSupinationCurrentStrengthRight.Text = Document.SupinationCurrentStrengthRight.Sanitize();

        lblSupinationGoalAromRight.Text = Document.SupinationGoalAromRight.Sanitize();
        lblSupinationGoalPromRight.Text = Document.SupinationGoalPromRight.Sanitize();
        lblSupinationGoalStrengthRight.Text = Document.SupinationGoalStrengthRight.Sanitize();

        lblPronationInitialAromRight.Text = Document.PronationInitialAromRight.Sanitize();
        lblPronationInitialPromRight.Text = Document.PronationInitialPromRight.Sanitize();
        lblPronationInitialStrengthRight.Text = Document.PronationInitialStrengthRight.Sanitize();

        lblPronationCurrentAromRight.Text = Document.PronationCurrentAromRight.Sanitize();
        lblPronationCurrentPromRight.Text = Document.PronationCurrentPromRight.Sanitize();
        lblPronationCurrentStrengthRight.Text = Document.PronationCurrentStrengthRight.Sanitize();

        lblPronationGoalAromRight.Text = Document.PronationGoalAromRight.Sanitize();
        lblPronationGoalPromRight.Text = Document.PronationGoalPromRight.Sanitize();
        lblPronationGoalStrengthRight.Text = Document.PronationGoalStrengthRight.Sanitize();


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

        lblSupinationInitialAromLeft.Text = Document.SupinationInitialAromLeft.Sanitize();
        lblSupinationInitialPromLeft.Text = Document.SupinationInitialPromLeft.Sanitize();
        lblSupinationInitialStrengthLeft.Text = Document.SupinationInitialStrengthLeft.Sanitize();

        lblSupinationCurrentAromLeft.Text = Document.SupinationCurrentAromLeft.Sanitize();
        lblSupinationCurrentPromLeft.Text = Document.SupinationCurrentPromLeft.Sanitize();
        lblSupinationCurrentStrengthLeft.Text = Document.SupinationCurrentStrengthLeft.Sanitize();

        lblSupinationGoalAromLeft.Text = Document.SupinationGoalAromLeft.Sanitize();
        lblSupinationGoalPromLeft.Text = Document.SupinationGoalPromLeft.Sanitize();
        lblSupinationGoalStrengthLeft.Text = Document.SupinationGoalStrengthLeft.Sanitize();

        lblPronationInitialAromLeft.Text = Document.PronationInitialAromLeft.Sanitize();
        lblPronationInitialPromLeft.Text = Document.PronationInitialPromLeft.Sanitize();
        lblPronationInitialStrengthLeft.Text = Document.PronationInitialStrengthLeft.Sanitize();

        lblPronationCurrentAromLeft.Text = Document.PronationCurrentAromLeft.Sanitize();
        lblPronationCurrentPromLeft.Text = Document.PronationCurrentPromLeft.Sanitize();
        lblPronationCurrentStrengthLeft.Text = Document.PronationCurrentStrengthLeft.Sanitize();

        lblPronationGoalAromLeft.Text = Document.PronationGoalAromLeft.Sanitize();
        lblPronationGoalPromLeft.Text = Document.PronationGoalPromLeft.Sanitize();
        lblPronationGoalStrengthLeft.Text = Document.PronationGoalStrengthLeft.Sanitize();

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

        #endregion

        #region ELBOW/FOREARM: EDEMA & SPECIAL TESTS
        specialTestsViewer.BindLabels(Document.SpecialTests);

        #endregion
    }

    private void HideAnswers()
    {
        #region ELBOW/FOREARM: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region ELBOW/FOREARM: RANGE OF MOTION

        if (!Document.ShowInitial)
        {
            trFlexionInitialRight.Visible = false;
            trExtensionInitialRight.Visible = false;
            trSupinationInitialRight.Visible = false;
            trPronationInitialRight.Visible = false;
            trFlexionInitialLeft.Visible = false;
            trExtensionInitialLeft.Visible = false;
            trSupinationInitialLeft.Visible = false;
            trPronationInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trFlexionCurrentRight.Visible = false;
            trExtensionCurrentRight.Visible = false;
            trSupinationCurrentRight.Visible = false;
            trPronationCurrentRight.Visible = false;
            trFlexionCurrentLeft.Visible = false;
            trExtensionCurrentLeft.Visible = false;
            trSupinationCurrentLeft.Visible = false;
            trPronationCurrentLeft.Visible = false;
        }
        if (!Document.ShowGoal)
        {
            trFlexionGoalRight.Visible = false;
            trExtensionGoalRight.Visible = false;
            trSupinationGoalRight.Visible = false;
            trPronationGoalRight.Visible = false;
            trFlexionGoalLeft.Visible = false;
            trExtensionGoalLeft.Visible = false;
            trSupinationGoalLeft.Visible = false;
            trPronationGoalLeft.Visible = false;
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

        if (!Document.SupinationInitialAromRight.HasValue() && !Document.SupinationInitialPromRight.HasValue() && !Document.SupinationInitialStrengthRight.HasValue())
        {
            trSupinationInitialRight.Visible = false;
        }
        if (!Document.SupinationCurrentAromRight.HasValue() && !Document.SupinationCurrentPromRight.HasValue() && !Document.SupinationCurrentStrengthRight.HasValue())
        {
            trSupinationCurrentRight.Visible = false;
        }
        if (!Document.SupinationGoalAromRight.HasValue() && !Document.SupinationGoalPromRight.HasValue() && !Document.SupinationGoalStrengthRight.HasValue())
        {
            trSupinationGoalRight.Visible = false;
        }
        if (!trSupinationInitialRight.Visible && !trSupinationCurrentRight.Visible && !trSupinationGoalRight.Visible)
        {
            trSupinationHeaderRight.Visible = false;
        }

        if (!Document.PronationInitialAromRight.HasValue() && !Document.PronationInitialPromRight.HasValue() && !Document.PronationInitialStrengthRight.HasValue())
        {
            trPronationInitialRight.Visible = false;
        }
        if (!Document.PronationCurrentAromRight.HasValue() && !Document.PronationCurrentPromRight.HasValue() && !Document.PronationCurrentStrengthRight.HasValue())
        {
            trPronationCurrentRight.Visible = false;
        }
        if (!Document.PronationGoalAromRight.HasValue() && !Document.PronationGoalPromRight.HasValue() && !Document.PronationGoalStrengthRight.HasValue())
        {
            trPronationGoalRight.Visible = false;
        }
        if (!trPronationInitialRight.Visible && !trPronationCurrentRight.Visible && !trPronationGoalRight.Visible)
        {
            trPronationHeaderRight.Visible = false;
        }

        if (!trFlexionHeaderRight.Visible && !trExtensionHeaderRight.Visible && 
            !trSupinationHeaderRight.Visible && !trPronationHeaderRight.Visible)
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

        if (!Document.SupinationInitialAromLeft.HasValue() && !Document.SupinationInitialPromLeft.HasValue() && !Document.SupinationInitialStrengthLeft.HasValue())
        {
            trSupinationInitialLeft.Visible = false;
        }
        if (!Document.SupinationCurrentAromLeft.HasValue() && !Document.SupinationCurrentPromLeft.HasValue() && !Document.SupinationCurrentStrengthLeft.HasValue())
        {
            trSupinationCurrentLeft.Visible = false;
        }
        if (!Document.SupinationGoalAromLeft.HasValue() && !Document.SupinationGoalPromLeft.HasValue() && !Document.SupinationGoalStrengthLeft.HasValue())
        {
            trSupinationGoalLeft.Visible = false;
        }
        if (!trSupinationInitialLeft.Visible && !trSupinationCurrentLeft.Visible && !trSupinationGoalLeft.Visible)
        {
            trSupinationHeaderLeft.Visible = false;
        }

        if (!Document.PronationInitialAromLeft.HasValue() && !Document.PronationInitialPromLeft.HasValue() && !Document.PronationInitialStrengthLeft.HasValue())
        {
            trPronationInitialLeft.Visible = false;
        }
        if (!Document.PronationCurrentAromLeft.HasValue() && !Document.PronationCurrentPromLeft.HasValue() && !Document.PronationCurrentStrengthLeft.HasValue())
        {
            trPronationCurrentLeft.Visible = false;
        }
        if (!Document.PronationGoalAromLeft.HasValue() && !Document.PronationGoalPromLeft.HasValue() && !Document.PronationGoalStrengthLeft.HasValue())
        {
            trPronationGoalLeft.Visible = false;
        }
        if (!trPronationInitialLeft.Visible && !trPronationCurrentLeft.Visible && !trPronationGoalLeft.Visible)
        {
            trPronationHeaderLeft.Visible = false;
        }

        if (!trFlexionHeaderLeft.Visible && !trExtensionHeaderLeft.Visible &&
            !trSupinationHeaderLeft.Visible && !trPronationHeaderLeft.Visible)
        {
            trLeftHeader.Visible = false;
        }

        if (!Document.RangeOfMotionComments.HasValue())
        {
            tblRangeOfMotionComments.Visible = false;
        }

        if (!trRightHeader.Visible && !trLeftHeader.Visible)
            tblROM.Visible = false;

        if (!trRightHeader.Visible && !trLeftHeader.Visible && !tblRangeOfMotionComments.Visible)
        {
            hdrROM.Visible = false;
        }

        #endregion

        #region ELBOW/FOREARM: EDEMA & SPECIAL TESTS
        hdrEdema.Visible = (Document.SpecialTests.Count > 0);
        specialTestsViewer.HideAnswers(Document.SpecialTests);
        #endregion
    }

    #endregion

}