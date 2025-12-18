using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_KneeDocumentViewer : DocumentViewer<KneeDocument>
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
        lblRight.Text = "RIGHT";
        lblLeft.Text = "LEFT";

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);
        specialTestsViewer.BindLabels(Document.SpecialTests);

        if (Document.FlexionInitialAromRight.HasValue())
            lblFlexionRightInitialArom.Text = Document.FlexionInitialAromRight.Sanitize();
        if (Document.FlexionInitialPromRight.HasValue())
            lblFlexionRightInitialProm.Text = Document.FlexionInitialPromRight.Sanitize();
        if (Document.FlexionInitialStrengthRight.HasValue())
            lblFlexionRightInitialStrength.Text = Document.FlexionInitialStrengthRight.Sanitize();
        if (Document.FlexionCurrentAromRight.HasValue())
            lblFlexionRightCurrentArom.Text = Document.FlexionCurrentAromRight.Sanitize();
        if (Document.FlexionCurrentPromRight.HasValue())
            lblFlexionRightCurrentProm.Text = Document.FlexionCurrentPromRight.Sanitize();
        if (Document.FlexionCurrentStrengthRight.HasValue())
            lblFlexionRightCurrentStrength.Text = Document.FlexionCurrentStrengthRight.Sanitize();
        if (Document.FlexionGoalAromRight.HasValue())
            lblFlexionRightGoalArom.Text = Document.FlexionGoalAromRight.Sanitize();
        if (Document.FlexionGoalPromRight.HasValue())
            lblFlexionRightGoalProm.Text = Document.FlexionGoalPromRight.Sanitize();
        if (Document.FlexionGoalStrengthRight.HasValue())
            lblFlexionRightGoalStrength.Text = Document.FlexionGoalStrengthRight.Sanitize();

        if (Document.FlexionInitialAromLeft.HasValue())
            lblFlexionLeftInitialArom.Text = Document.FlexionInitialAromLeft.Sanitize();
        if (Document.FlexionInitialPromLeft.HasValue())
            lblFlexionLeftInitialProm.Text = Document.FlexionInitialPromLeft.Sanitize();
        if (Document.FlexionInitialStrengthLeft.HasValue())
            lblFlexionLeftInitialStrength.Text = Document.FlexionInitialStrengthLeft.Sanitize();
        if (Document.FlexionCurrentAromLeft.HasValue())
            lblFlexionLeftCurrentArom.Text = Document.FlexionCurrentAromLeft.Sanitize();
        if (Document.FlexionCurrentPromLeft.HasValue())
            lblFlexionLeftCurrentProm.Text = Document.FlexionCurrentPromLeft.Sanitize();
        if (Document.FlexionCurrentStrengthLeft.HasValue())
            lblFlexionLeftCurrentStrength.Text = Document.FlexionCurrentStrengthLeft.Sanitize();
        if (Document.FlexionGoalAromLeft.HasValue())
            lblFlexionLeftGoalArom.Text = Document.FlexionGoalAromLeft.Sanitize();
        if (Document.FlexionGoalPromLeft.HasValue())
            lblFlexionLeftGoalProm.Text = Document.FlexionGoalPromLeft.Sanitize();
        if (Document.FlexionGoalStrengthLeft.HasValue())
            lblFlexionLeftGoalStrength.Text = Document.FlexionGoalStrengthLeft.Sanitize();

        if (Document.ExtensionInitialAromRight.HasValue())
            lblExtensionRightInitialArom.Text = Document.ExtensionInitialAromRight.Sanitize();
        if (Document.ExtensionInitialPromRight.HasValue())
            lblExtensionRightInitialProm.Text = Document.ExtensionInitialPromRight.Sanitize();
        if (Document.ExtensionInitialStrengthRight.HasValue())
            lblExtensionRightInitialStrength.Text = Document.ExtensionInitialStrengthRight.Sanitize();
        if (Document.ExtensionCurrentAromRight.HasValue())
            lblExtensionRightCurrentArom.Text = Document.ExtensionCurrentAromRight.Sanitize();
        if (Document.ExtensionCurrentPromRight.HasValue())
            lblExtensionRightCurrentProm.Text = Document.ExtensionCurrentPromRight.Sanitize();
        if (Document.ExtensionCurrentStrengthRight.HasValue())
            lblExtensionRightCurrentStrength.Text = Document.ExtensionCurrentStrengthRight.Sanitize();
        if (Document.ExtensionGoalAromRight.HasValue())
            lblExtensionRightGoalArom.Text = Document.ExtensionGoalAromRight.Sanitize();
        if (Document.ExtensionGoalPromRight.HasValue())
            lblExtensionRightGoalProm.Text = Document.ExtensionGoalPromRight.Sanitize();
        if (Document.ExtensionGoalStrengthRight.HasValue())
            lblExtensionRightGoalStrength.Text = Document.ExtensionGoalStrengthRight.Sanitize();

        if (Document.ExtensionInitialAromLeft.HasValue())
            lblExtensionLeftInitialArom.Text = Document.ExtensionInitialAromLeft.Sanitize();
        if (Document.ExtensionInitialPromLeft.HasValue())
            lblExtensionLeftInitialProm.Text = Document.ExtensionInitialPromLeft.Sanitize();
        if (Document.ExtensionInitialStrengthLeft.HasValue())
            lblExtensionLeftInitialStrength.Text = Document.ExtensionInitialStrengthLeft.Sanitize();
        if (Document.ExtensionCurrentAromLeft.HasValue())
            lblExtensionLeftCurrentArom.Text = Document.ExtensionCurrentAromLeft.Sanitize();
        if (Document.ExtensionCurrentPromLeft.HasValue())
            lblExtensionLeftCurrentProm.Text = Document.ExtensionCurrentPromLeft.Sanitize();
        if (Document.ExtensionCurrentStrengthLeft.HasValue())
            lblExtensionLeftCurrentStrength.Text = Document.ExtensionCurrentStrengthLeft.Sanitize();
        if (Document.ExtensionGoalAromLeft.HasValue())
            lblExtensionLeftGoalArom.Text = Document.ExtensionGoalAromLeft.Sanitize();
        if (Document.ExtensionGoalPromLeft.HasValue())
            lblExtensionLeftGoalProm.Text = Document.ExtensionGoalPromLeft.Sanitize();
        if (Document.ExtensionGoalStrengthLeft.HasValue())
            lblExtensionLeftGoalStrength.Text = Document.ExtensionGoalStrengthLeft.Sanitize();

        lblStrengthComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

    }

    private void HideAnswers()
    {
        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);
        specialTestsViewer.HideAnswers(Document.SpecialTests);

        if (!Document.FlexionInitialAromRight.HasValue() &&
            !Document.FlexionInitialPromRight.HasValue() &&
            !Document.FlexionInitialStrengthRight.HasValue())
        {
            trFlexionRightInitial.Visible = false;
        }
        if (!Document.FlexionCurrentAromRight.HasValue() &&
            !Document.FlexionCurrentPromRight.HasValue() &&
            !Document.FlexionCurrentStrengthRight.HasValue())
        {
            trFlexionRightCurrent.Visible = false;
        }
        if (!Document.FlexionGoalAromRight.HasValue() &&
            !Document.FlexionGoalPromRight.HasValue() &&
            !Document.FlexionGoalStrengthRight.HasValue())
        {
            trFlexionRightGoal.Visible = false;
        }

        if (!Document.FlexionInitialAromLeft.HasValue() &&
            !Document.FlexionInitialPromLeft.HasValue() &&
            !Document.FlexionInitialStrengthLeft.HasValue())
        {
            trFlexionLeftInitial.Visible = false;
        }
        if (!Document.FlexionCurrentAromLeft.HasValue() &&
            !Document.FlexionCurrentPromLeft.HasValue() &&
            !Document.FlexionCurrentStrengthLeft.HasValue())
        {
            trFlexionLeftCurrent.Visible = false;
        }
        if (!Document.FlexionGoalAromLeft.HasValue() &&
            !Document.FlexionGoalPromLeft.HasValue() &&
            !Document.FlexionGoalStrengthLeft.HasValue())
        {
            trFlexionLeftGoal.Visible = false;
        }

        if (!Document.ExtensionInitialAromLeft.HasValue() &&
            !Document.ExtensionInitialPromLeft.HasValue() &&
            !Document.ExtensionInitialStrengthLeft.HasValue())
        {
            trExtensionLeftInitial.Visible = false;
        }
        if (!Document.ExtensionCurrentAromLeft.HasValue() &&
            !Document.ExtensionCurrentPromLeft.HasValue() &&
            !Document.ExtensionCurrentStrengthLeft.HasValue())
        {
            trExtensionLeftCurrent.Visible = false;
        }
        if (!Document.ExtensionGoalAromLeft.HasValue() &&
            !Document.ExtensionGoalPromLeft.HasValue() &&
            !Document.ExtensionGoalStrengthLeft.HasValue())
        {
            trExtensionLeftGoal.Visible = false;
        }

        if (!Document.ExtensionInitialAromRight.HasValue() &&
            !Document.ExtensionInitialPromRight.HasValue() &&
            !Document.ExtensionInitialStrengthRight.HasValue())
        {
            trExtensionRightInitial.Visible = false;
        }
        if (!Document.ExtensionCurrentAromRight.HasValue() &&
            !Document.ExtensionCurrentPromRight.HasValue() &&
            !Document.ExtensionCurrentStrengthRight.HasValue())
        {
            trExtensionRightCurrent.Visible = false;
        }
        if (!Document.ExtensionGoalAromRight.HasValue() &&
            !Document.ExtensionGoalPromRight.HasValue() &&
            !Document.ExtensionGoalStrengthRight.HasValue())
        {
            trExtensionRightGoal.Visible = false;
        }

        if(!Document.ShowInitial)
        {
            trFlexionLeftInitial.Visible = false;
            trExtensionLeftInitial.Visible = false;
            trFlexionRightInitial.Visible = false;
            trExtensionRightInitial.Visible = false;
        }
        if (!Document.ShowCurrent)
        {
            trFlexionLeftCurrent.Visible = false;
            trExtensionLeftCurrent.Visible = false;
            trFlexionRightCurrent.Visible = false;
            trExtensionRightCurrent.Visible = false;
        }
        if (!Document.ShowGoal)
        {
            trFlexionLeftGoal.Visible = false;
            trExtensionLeftGoal.Visible = false;
            trFlexionRightGoal.Visible = false;
            trExtensionRightGoal.Visible = false;
        }
        
        if(trFlexionRightInitial.Visible == false &&
            trFlexionRightCurrent.Visible == false &&
            trFlexionRightGoal.Visible == false &&
            trExtensionRightInitial.Visible == false &&
            trExtensionRightCurrent.Visible == false &&
            trExtensionRightGoal.Visible == false)
        {
            tblFlexionRight.Visible = false;
        }

        if(trFlexionRightInitial.Visible == false &&
            trFlexionRightCurrent.Visible == false &&
            trFlexionRightGoal.Visible == false)
        {
            trFlexionRight.Visible = false;
        }
        if (trExtensionRightInitial.Visible == false &&
            trExtensionRightCurrent.Visible == false &&
            trExtensionRightGoal.Visible == false)
        {
            trExtensionRight.Visible = false;
        }

        if (trFlexionLeftInitial.Visible == false &&
            trFlexionLeftCurrent.Visible == false &&
            trFlexionLeftGoal.Visible == false &&
            trExtensionLeftInitial.Visible == false &&
            trExtensionLeftCurrent.Visible == false &&
            trExtensionLeftGoal.Visible == false)
        {
            tblFlexionLeft.Visible = false;
        }

        if (trFlexionLeftInitial.Visible == false &&
            trFlexionLeftCurrent.Visible == false &&
            trFlexionLeftGoal.Visible == false)
        {
            trFlexionLeft.Visible = false;
        }
        if (trExtensionLeftInitial.Visible == false &&
            trExtensionLeftCurrent.Visible == false &&
            trExtensionLeftGoal.Visible == false)
        {
            trExtensionLeft.Visible = false;
        }

        if((tblFlexionRight.Visible == false &&
            tblFlexionLeft.Visible == false) || (!Document.ShowCurrent && !Document.ShowInitial && !Document.ShowGoal))
        {
            tblStrength.Visible = false;
        }

        if (tblFlexionLeft.Visible == false)
            lblLeft.Visible = false;
        if (tblFlexionRight.Visible == false && tblFlexionLeft.Visible)
            lblRight.Text = "";

        if (!Document.RangeOfMotionComments.HasValue())
            divStrengthComments.Visible = false;

        if (!tblStrength.Visible && !divStrengthComments.Visible)
        {
            hdrROM.Visible = false;
        }

        hdrEdema.Visible = (Document.SpecialTests.Count > 0);
    }

    #endregion
}