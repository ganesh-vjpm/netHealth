using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_ShoulderDocumentViewer : DocumentViewer<ShoulderDocument>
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
        #region SHOULDER: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion

        #region SHOULDER: RANGE OF MOTION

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
        lblAbductionInitialAromRight.Text = Document.AbductionInitialAromRight.Sanitize();
        lblAbductionInitialPromRight.Text = Document.AbductionInitialPromRight.Sanitize();
        lblAbductionInitialStrengthRight.Text = Document.AbductionInitialStrengthRight.Sanitize();
        lblAbductionCurrentAromRight.Text = Document.AbductionCurrentAromRight.Sanitize();
        lblAbductionCurrentPromRight.Text = Document.AbductionCurrentPromRight.Sanitize();
        lblAbductionCurrentStrengthRight.Text = Document.AbductionCurrentStrengthRight.Sanitize();
        lblAbductionGoalAromRight.Text = Document.AbductionGoalAromRight.Sanitize();
        lblAbductionGoalPromRight.Text = Document.AbductionGoalPromRight.Sanitize();
        lblAbductionGoalStrengthRight.Text = Document.AbductionGoalStrengthRight.Sanitize();
        lblHorizontalAbductionInitialAromRight.Text = Document.HorizontalAbductionInitialAromRight.Sanitize();
        lblHorizontalAbductionInitialPromRight.Text = Document.HorizontalAbductionInitialPromRight.Sanitize();
        lblHorizontalAbductionInitialStrengthRight.Text = Document.HorizontalAbductionInitialStrengthRight.Sanitize();
        lblHorizontalAbductionCurrentAromRight.Text = Document.HorizontalAbductionCurrentAromRight.Sanitize();
        lblHorizontalAbductionCurrentPromRight.Text = Document.HorizontalAbductionCurrentPromRight.Sanitize();
        lblHorizontalAbductionCurrentStrengthRight.Text = Document.HorizontalAbductionCurrentStrengthRight.Sanitize();
        lblHorizontalAbductionGoalAromRight.Text = Document.HorizontalAbductionGoalAromRight.Sanitize();
        lblHorizontalAbductionGoalPromRight.Text = Document.HorizontalAbductionGoalPromRight.Sanitize();
        lblHorizontalAbductionGoalStrengthRight.Text = Document.HorizontalAbductionGoalStrengthRight.Sanitize();
        lblHorizontalAdductionInitialAromRight.Text = Document.HorizontalAdductionInitialAromRight.Sanitize();
        lblHorizontalAdductionInitialPromRight.Text = Document.HorizontalAdductionInitialPromRight.Sanitize();
        lblHorizontalAdductionInitialStrengthRight.Text = Document.HorizontalAdductionInitialStrengthRight.Sanitize();
        lblHorizontalAdductionCurrentAromRight.Text = Document.HorizontalAdductionCurrentAromRight.Sanitize();
        lblHorizontalAdductionCurrentPromRight.Text = Document.HorizontalAdductionCurrentPromRight.Sanitize();
        lblHorizontalAdductionCurrentStrengthRight.Text = Document.HorizontalAdductionCurrentStrengthRight.Sanitize();
        lblHorizontalAdductionGoalAromRight.Text = Document.HorizontalAdductionGoalAromRight.Sanitize();
        lblHorizontalAdductionGoalPromRight.Text = Document.HorizontalAdductionGoalPromRight.Sanitize();
        lblHorizontalAdductionGoalStrengthRight.Text = Document.HorizontalAdductionGoalStrengthRight.Sanitize();
        lblInternalRotationInitialAromRight.Text = Document.InternalRotationInitialAromRight.Sanitize();
        lblInternalRotationInitialPromRight.Text = Document.InternalRotationInitialPromRight.Sanitize();
        lblInternalRotationInitialStrengthRight.Text = Document.InternalRotationInitialStrengthRight.Sanitize();
        lblInternalRotationCurrentAromRight.Text = Document.InternalRotationCurrentAromRight.Sanitize();
        lblInternalRotationCurrentPromRight.Text = Document.InternalRotationCurrentPromRight.Sanitize();
        lblInternalRotationCurrentStrengthRight.Text = Document.InternalRotationCurrentStrengthRight.Sanitize();
        lblInternalRotationGoalAromRight.Text = Document.InternalRotationGoalAromRight.Sanitize();
        lblInternalRotationGoalPromRight.Text = Document.InternalRotationGoalPromRight.Sanitize();
        lblInternalRotationGoalStrengthRight.Text = Document.InternalRotationGoalStrengthRight.Sanitize();
        lblExternalRotationInitialAromRight.Text = Document.ExternalRotationInitialAromRight.Sanitize();
        lblExternalRotationInitialPromRight.Text = Document.ExternalRotationInitialPromRight.Sanitize();
        lblExternalRotationInitialStrengthRight.Text = Document.ExternalRotationInitialStrengthRight.Sanitize();
        lblExternalRotationCurrentAromRight.Text = Document.ExternalRotationCurrentAromRight.Sanitize();
        lblExternalRotationCurrentPromRight.Text = Document.ExternalRotationCurrentPromRight.Sanitize();
        lblExternalRotationCurrentStrengthRight.Text = Document.ExternalRotationCurrentStrengthRight.Sanitize();
        lblExternalRotationGoalAromRight.Text = Document.ExternalRotationGoalAromRight.Sanitize();
        lblExternalRotationGoalPromRight.Text = Document.ExternalRotationGoalPromRight.Sanitize();
        lblExternalRotationGoalStrengthRight.Text = Document.ExternalRotationGoalStrengthRight.Sanitize();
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
        lblAbductionInitialAromLeft.Text = Document.AbductionInitialAromLeft.Sanitize();
        lblAbductionInitialPromLeft.Text = Document.AbductionInitialPromLeft.Sanitize();
        lblAbductionInitialStrengthLeft.Text = Document.AbductionInitialStrengthLeft.Sanitize();
        lblAbductionCurrentAromLeft.Text = Document.AbductionCurrentAromLeft.Sanitize();
        lblAbductionCurrentPromLeft.Text = Document.AbductionCurrentPromLeft.Sanitize();
        lblAbductionCurrentStrengthLeft.Text = Document.AbductionCurrentStrengthLeft.Sanitize();
        lblAbductionGoalAromLeft.Text = Document.AbductionGoalAromLeft.Sanitize();
        lblAbductionGoalPromLeft.Text = Document.AbductionGoalPromLeft.Sanitize();
        lblAbductionGoalStrengthLeft.Text = Document.AbductionGoalStrengthLeft.Sanitize();
        lblHorizontalAbductionInitialAromLeft.Text = Document.HorizontalAbductionInitialAromLeft.Sanitize();
        lblHorizontalAbductionInitialPromLeft.Text = Document.HorizontalAbductionInitialPromLeft.Sanitize();
        lblHorizontalAbductionInitialStrengthLeft.Text = Document.HorizontalAbductionInitialStrengthLeft.Sanitize();
        lblHorizontalAbductionCurrentAromLeft.Text = Document.HorizontalAbductionCurrentAromLeft.Sanitize();
        lblHorizontalAbductionCurrentPromLeft.Text = Document.HorizontalAbductionCurrentPromLeft.Sanitize();
        lblHorizontalAbductionCurrentStrengthLeft.Text = Document.HorizontalAbductionCurrentStrengthLeft.Sanitize();
        lblHorizontalAbductionGoalAromLeft.Text = Document.HorizontalAbductionGoalAromLeft.Sanitize();
        lblHorizontalAbductionGoalPromLeft.Text = Document.HorizontalAbductionGoalPromLeft.Sanitize();
        lblHorizontalAbductionGoalStrengthLeft.Text = Document.HorizontalAbductionGoalStrengthLeft.Sanitize();
        lblHorizontalAdductionInitialAromLeft.Text = Document.HorizontalAdductionInitialAromLeft.Sanitize();
        lblHorizontalAdductionInitialPromLeft.Text = Document.HorizontalAdductionInitialPromLeft.Sanitize();
        lblHorizontalAdductionInitialStrengthLeft.Text = Document.HorizontalAdductionInitialStrengthLeft.Sanitize();
        lblHorizontalAdductionCurrentAromLeft.Text = Document.HorizontalAdductionCurrentAromLeft.Sanitize();
        lblHorizontalAdductionCurrentPromLeft.Text = Document.HorizontalAdductionCurrentPromLeft.Sanitize();
        lblHorizontalAdductionCurrentStrengthLeft.Text = Document.HorizontalAdductionCurrentStrengthLeft.Sanitize();
        lblHorizontalAdductionGoalAromLeft.Text = Document.HorizontalAdductionGoalAromLeft.Sanitize();
        lblHorizontalAdductionGoalPromLeft.Text = Document.HorizontalAdductionGoalPromLeft.Sanitize();
        lblHorizontalAdductionGoalStrengthLeft.Text = Document.HorizontalAdductionGoalStrengthLeft.Sanitize();
        lblInternalRotationInitialAromLeft.Text = Document.InternalRotationInitialAromLeft.Sanitize();
        lblInternalRotationInitialPromLeft.Text = Document.InternalRotationInitialPromLeft.Sanitize();
        lblInternalRotationInitialStrengthLeft.Text = Document.InternalRotationInitialStrengthLeft.Sanitize();
        lblInternalRotationCurrentAromLeft.Text = Document.InternalRotationCurrentAromLeft.Sanitize();
        lblInternalRotationCurrentPromLeft.Text = Document.InternalRotationCurrentPromLeft.Sanitize();
        lblInternalRotationCurrentStrengthLeft.Text = Document.InternalRotationCurrentStrengthLeft.Sanitize();
        lblInternalRotationGoalAromLeft.Text = Document.InternalRotationGoalAromLeft.Sanitize();
        lblInternalRotationGoalPromLeft.Text = Document.InternalRotationGoalPromLeft.Sanitize();
        lblInternalRotationGoalStrengthLeft.Text = Document.InternalRotationGoalStrengthLeft.Sanitize();
        lblExternalRotationInitialAromLeft.Text = Document.ExternalRotationInitialAromLeft.Sanitize();
        lblExternalRotationInitialPromLeft.Text = Document.ExternalRotationInitialPromLeft.Sanitize();
        lblExternalRotationInitialStrengthLeft.Text = Document.ExternalRotationInitialStrengthLeft.Sanitize();
        lblExternalRotationCurrentAromLeft.Text = Document.ExternalRotationCurrentAromLeft.Sanitize();
        lblExternalRotationCurrentPromLeft.Text = Document.ExternalRotationCurrentPromLeft.Sanitize();
        lblExternalRotationCurrentStrengthLeft.Text = Document.ExternalRotationCurrentStrengthLeft.Sanitize();
        lblExternalRotationGoalAromLeft.Text = Document.ExternalRotationGoalAromLeft.Sanitize();
        lblExternalRotationGoalPromLeft.Text = Document.ExternalRotationGoalPromLeft.Sanitize();
        lblExternalRotationGoalStrengthLeft.Text = Document.ExternalRotationGoalStrengthLeft.Sanitize();

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

        #endregion

        #region SHOULDER: EDEMA & SPECIAL TESTS
        specialTestsViewer.BindLabels(Document.SpecialTests);
        #endregion
    }

    private void HideAnswers()
    {
        #region SHOULDER: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion

        #region SHOULDER: RANGE OF MOTION

        if (!Document.ShowInitial)
        {
            trFlexionInitialRight.Visible = false;
            trExtensionInitialRight.Visible = false;
            trAbductionInitialRight.Visible = false;
            trHorizontalAbductionInitialRight.Visible = false;
            trHorizontalAdductionInitialRight.Visible = false;
            trInternalRotationInitialRight.Visible = false;
            trExternalRotationInitialRight.Visible = false;
            trFlexionInitialLeft.Visible = false;
            trExtensionInitialLeft.Visible = false;
            trAbductionInitialLeft.Visible = false;
            trHorizontalAbductionInitialLeft.Visible = false;
            trHorizontalAdductionInitialLeft.Visible = false;
            trInternalRotationInitialLeft.Visible = false;
            trExternalRotationInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trFlexionCurrentRight.Visible = false;
            trExtensionCurrentRight.Visible = false;
            trAbductionCurrentRight.Visible = false;
            trHorizontalAbductionCurrentRight.Visible = false;
            trHorizontalAdductionCurrentRight.Visible = false;
            trInternalRotationCurrentRight.Visible = false;
            trExternalRotationCurrentRight.Visible = false;
            trFlexionCurrentLeft.Visible = false;
            trExtensionCurrentLeft.Visible = false;
            trAbductionCurrentLeft.Visible = false;
            trHorizontalAbductionCurrentLeft.Visible = false;
            trHorizontalAdductionCurrentLeft.Visible = false;
            trInternalRotationCurrentLeft.Visible = false;
            trExternalRotationCurrentLeft.Visible = false;
        }
        if (!Document.ShowGoal)
        {
            trFlexionGoalRight.Visible = false;
            trExtensionGoalRight.Visible = false;
            trAbductionGoalRight.Visible = false;
            trHorizontalAbductionGoalRight.Visible = false;
            trHorizontalAdductionGoalRight.Visible = false;
            trInternalRotationGoalRight.Visible = false;
            trExternalRotationGoalRight.Visible = false;
            trFlexionGoalLeft.Visible = false;
            trExtensionGoalLeft.Visible = false;
            trAbductionGoalLeft.Visible = false;
            trHorizontalAbductionGoalLeft.Visible = false;
            trHorizontalAdductionGoalLeft.Visible = false;
            trInternalRotationGoalLeft.Visible = false;
            trExternalRotationGoalLeft.Visible = false;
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

        if (!Document.AbductionInitialAromRight.HasValue() && !Document.AbductionInitialPromRight.HasValue() && !Document.AbductionInitialStrengthRight.HasValue())
        {
            trAbductionInitialRight.Visible = false;
        }
        if (!Document.AbductionCurrentAromRight.HasValue() && !Document.AbductionCurrentPromRight.HasValue() && !Document.AbductionCurrentStrengthRight.HasValue())
        {
            trAbductionCurrentRight.Visible = false;
        }
        if (!Document.AbductionGoalAromRight.HasValue() && !Document.AbductionGoalPromRight.HasValue() && !Document.AbductionGoalStrengthRight.HasValue())
        {
            trAbductionGoalRight.Visible = false;
        }
        if (!trAbductionInitialRight.Visible && !trAbductionCurrentRight.Visible && !trAbductionGoalRight.Visible)
        {
            trAbductionHeaderRight.Visible = false;
        }

        if (!Document.HorizontalAbductionInitialAromRight.HasValue() && !Document.HorizontalAbductionInitialPromRight.HasValue() && !Document.HorizontalAbductionInitialStrengthRight.HasValue())
        {
            trHorizontalAbductionInitialRight.Visible = false;
        }
        if (!Document.HorizontalAbductionCurrentAromRight.HasValue() && !Document.HorizontalAbductionCurrentPromRight.HasValue() && !Document.HorizontalAbductionCurrentStrengthRight.HasValue())
        {
            trHorizontalAbductionCurrentRight.Visible = false;
        }
        if (!Document.HorizontalAbductionGoalAromRight.HasValue() && !Document.HorizontalAbductionGoalPromRight.HasValue() && !Document.HorizontalAbductionGoalStrengthRight.HasValue())
        {
            trHorizontalAbductionGoalRight.Visible = false;
        }
        if (!trHorizontalAbductionInitialRight.Visible && !trHorizontalAbductionCurrentRight.Visible && !trHorizontalAbductionGoalRight.Visible)
        {
            trHorizontalAbductionHeaderRight.Visible = false;
        }

        if (!Document.HorizontalAdductionInitialAromRight.HasValue() && !Document.HorizontalAdductionInitialPromRight.HasValue() && !Document.HorizontalAdductionInitialStrengthRight.HasValue())
        {
            trHorizontalAdductionInitialRight.Visible = false;
        }
        if (!Document.HorizontalAdductionCurrentAromRight.HasValue() && !Document.HorizontalAdductionCurrentPromRight.HasValue() && !Document.HorizontalAdductionCurrentStrengthRight.HasValue())
        {
            trHorizontalAdductionCurrentRight.Visible = false;
        }
        if (!Document.HorizontalAdductionGoalAromRight.HasValue() && !Document.HorizontalAdductionGoalPromRight.HasValue() && !Document.HorizontalAdductionGoalStrengthRight.HasValue())
        {
            trHorizontalAdductionGoalRight.Visible = false;
        }
        if (!trHorizontalAdductionInitialRight.Visible && !trHorizontalAdductionCurrentRight.Visible && !trHorizontalAdductionGoalRight.Visible)
        {
            trHorizontalAdductionHeaderRight.Visible = false;
        }

        if (!Document.InternalRotationInitialAromRight.HasValue() && !Document.InternalRotationInitialPromRight.HasValue() && !Document.InternalRotationInitialStrengthRight.HasValue())
        {
            trInternalRotationInitialRight.Visible = false;
        }
        if (!Document.InternalRotationCurrentAromRight.HasValue() && !Document.InternalRotationCurrentPromRight.HasValue() && !Document.InternalRotationCurrentStrengthRight.HasValue())
        {
            trInternalRotationCurrentRight.Visible = false;
        }
        if (!Document.InternalRotationGoalAromRight.HasValue() && !Document.InternalRotationGoalPromRight.HasValue() && !Document.InternalRotationGoalStrengthRight.HasValue())
        {
            trInternalRotationGoalRight.Visible = false;
        }
        if (!trInternalRotationInitialRight.Visible && !trInternalRotationCurrentRight.Visible && !trInternalRotationGoalRight.Visible)
        {
            trInternalRotationHeaderRight.Visible = false;
        }

        if (!Document.ExternalRotationInitialAromRight.HasValue() && !Document.ExternalRotationInitialPromRight.HasValue() && !Document.ExternalRotationInitialStrengthRight.HasValue())
        {
            trExternalRotationInitialRight.Visible = false;
        }
        if (!Document.ExternalRotationCurrentAromRight.HasValue() && !Document.ExternalRotationCurrentPromRight.HasValue() && !Document.ExternalRotationCurrentStrengthRight.HasValue())
        {
            trExternalRotationCurrentRight.Visible = false;
        }
        if (!Document.ExternalRotationGoalAromRight.HasValue() && !Document.ExternalRotationGoalPromRight.HasValue() && !Document.ExternalRotationGoalStrengthRight.HasValue())
        {
            trExternalRotationGoalRight.Visible = false;
        }
        if (!trExternalRotationInitialRight.Visible && !trExternalRotationCurrentRight.Visible && !trExternalRotationGoalRight.Visible)
        {
            trExternalRotationHeaderRight.Visible = false;
        }

        if (!trFlexionHeaderRight.Visible && !trExtensionHeaderRight.Visible && 
            !trAbductionHeaderRight.Visible && !trHorizontalAbductionHeaderRight.Visible &&
            !trHorizontalAdductionHeaderRight.Visible && !trInternalRotationHeaderRight.Visible &&
            !trExternalRotationHeaderRight.Visible)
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

        if (!Document.AbductionInitialAromLeft.HasValue() && !Document.AbductionInitialPromLeft.HasValue() && !Document.AbductionInitialStrengthLeft.HasValue())
        {
            trAbductionInitialLeft.Visible = false;
        }
        if (!Document.AbductionCurrentAromLeft.HasValue() && !Document.AbductionCurrentPromLeft.HasValue() && !Document.AbductionCurrentStrengthLeft.HasValue())
        {
            trAbductionCurrentLeft.Visible = false;
        }
        if (!Document.AbductionGoalAromLeft.HasValue() && !Document.AbductionGoalPromLeft.HasValue() && !Document.AbductionGoalStrengthLeft.HasValue())
        {
            trAbductionGoalLeft.Visible = false;
        }
        if (!trAbductionInitialLeft.Visible && !trAbductionCurrentLeft.Visible && !trAbductionGoalLeft.Visible)
        {
            trAbductionHeaderLeft.Visible = false;
        }

        if (!Document.HorizontalAbductionInitialAromLeft.HasValue() && !Document.HorizontalAbductionInitialPromLeft.HasValue() && !Document.HorizontalAbductionInitialStrengthLeft.HasValue())
        {
            trHorizontalAbductionInitialLeft.Visible = false;
        }
        if (!Document.HorizontalAbductionCurrentAromLeft.HasValue() && !Document.HorizontalAbductionCurrentPromLeft.HasValue() && !Document.HorizontalAbductionCurrentStrengthLeft.HasValue())
        {
            trHorizontalAbductionCurrentLeft.Visible = false;
        }
        if (!Document.HorizontalAbductionGoalAromLeft.HasValue() && !Document.HorizontalAbductionGoalPromLeft.HasValue() && !Document.HorizontalAbductionGoalStrengthLeft.HasValue())
        {
            trHorizontalAbductionGoalLeft.Visible = false;
        }
        if (!trHorizontalAbductionInitialLeft.Visible && !trHorizontalAbductionCurrentLeft.Visible && !trHorizontalAbductionGoalLeft.Visible)
        {
            trHorizontalAbductionHeaderLeft.Visible = false;
        }

        if (!Document.HorizontalAdductionInitialAromLeft.HasValue() && !Document.HorizontalAdductionInitialPromLeft.HasValue() && !Document.HorizontalAdductionInitialStrengthLeft.HasValue())
        {
            trHorizontalAdductionInitialLeft.Visible = false;
        }
        if (!Document.HorizontalAdductionCurrentAromLeft.HasValue() && !Document.HorizontalAdductionCurrentPromLeft.HasValue() && !Document.HorizontalAdductionCurrentStrengthLeft.HasValue())
        {
            trHorizontalAdductionCurrentLeft.Visible = false;
        }
        if (!Document.HorizontalAdductionGoalAromLeft.HasValue() && !Document.HorizontalAdductionGoalPromLeft.HasValue() && !Document.HorizontalAdductionGoalStrengthLeft.HasValue())
        {
            trHorizontalAdductionGoalLeft.Visible = false;
        }
        if (!trHorizontalAdductionInitialLeft.Visible && !trHorizontalAdductionCurrentLeft.Visible && !trHorizontalAdductionGoalLeft.Visible)
        {
            trHorizontalAdductionHeaderLeft.Visible = false;
        }

        if (!Document.InternalRotationInitialAromLeft.HasValue() && !Document.InternalRotationInitialPromLeft.HasValue() && !Document.InternalRotationInitialStrengthLeft.HasValue())
        {
            trInternalRotationInitialLeft.Visible = false;
        }
        if (!Document.InternalRotationCurrentAromLeft.HasValue() && !Document.InternalRotationCurrentPromLeft.HasValue() && !Document.InternalRotationCurrentStrengthLeft.HasValue())
        {
            trInternalRotationCurrentLeft.Visible = false;
        }
        if (!Document.InternalRotationGoalAromLeft.HasValue() && !Document.InternalRotationGoalPromLeft.HasValue() && !Document.InternalRotationGoalStrengthLeft.HasValue())
        {
            trInternalRotationGoalLeft.Visible = false;
        }
        if (!trInternalRotationInitialLeft.Visible && !trInternalRotationCurrentLeft.Visible && !trInternalRotationGoalLeft.Visible)
        {
            trInternalRotationHeaderLeft.Visible = false;
        }

        if (!Document.ExternalRotationInitialAromLeft.HasValue() && !Document.ExternalRotationInitialPromLeft.HasValue() && !Document.ExternalRotationInitialStrengthLeft.HasValue())
        {
            trExternalRotationInitialLeft.Visible = false;
        }
        if (!Document.ExternalRotationCurrentAromLeft.HasValue() && !Document.ExternalRotationCurrentPromLeft.HasValue() && !Document.ExternalRotationCurrentStrengthLeft.HasValue())
        {
            trExternalRotationCurrentLeft.Visible = false;
        }
        if (!Document.ExternalRotationGoalAromLeft.HasValue() && !Document.ExternalRotationGoalPromLeft.HasValue() && !Document.ExternalRotationGoalStrengthLeft.HasValue())
        {
            trExternalRotationGoalLeft.Visible = false;
        }
        if (!trExternalRotationInitialLeft.Visible && !trExternalRotationCurrentLeft.Visible && !trExternalRotationGoalLeft.Visible)
        {
            trExternalRotationHeaderLeft.Visible = false;
        }

        if (!trFlexionHeaderLeft.Visible && !trExtensionHeaderLeft.Visible &&
            !trAbductionHeaderLeft.Visible && !trHorizontalAbductionHeaderLeft.Visible &&
            !trHorizontalAdductionHeaderLeft.Visible && !trInternalRotationHeaderLeft.Visible &&
            !trExternalRotationHeaderLeft.Visible)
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

        #region SHOULDER: EDEMA & SPECIAL TESTS
        hdrEdema.Visible = (Document.SpecialTests.Count > 0);
        specialTestsViewer.HideAnswers(Document.SpecialTests);
        #endregion
    }

    #endregion

}