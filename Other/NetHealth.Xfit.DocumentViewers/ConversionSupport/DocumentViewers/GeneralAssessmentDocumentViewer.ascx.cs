using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_GeneralAssessmentDocumentViewer : DocumentViewer<GeneralAssessmentDocument>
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
        //variable(s)
        var limited = ", limited by pain.";
        var onlyLimited = " is limited by pain.";

        lblGeneralObservations.Text = Formatting.ReplaceLineBreaksForHTML(Document.GeneralObservations).Sanitize();

        #region Gross Muscle Strength

        if (Document.GrossMuscleStrengthFunctional)
        {
            lblGrossMuscleStrengthFunctional.Text = "Gross muscle strength is within functional limits.";
            tblGrossMuscleStrength.Visible = false;
            lblGrossMuscleStrengthRightUpper.Text = null;
            lblGrossMuscleStrengthLeftUpper.Text = null;
            lblGrossMuscleStrengthRightLower.Text = null;
            lblGrossMuscleStrengthLeftLower.Text = null;
        }
        else
        {
            lblGrossMuscleStrengthFunctional.Text = null;

            lblGrossMuscleStrengthRightUpper.Text = "Right upper extremity";
            lblGrossMuscleStrengthLeftUpper.Text = "Left upper extremity";
            lblGrossMuscleStrengthRightLower.Text = "Right lower extremity";
            lblGrossMuscleStrengthLeftLower.Text = "Left lower extremity";

            #region Level of Weakness
            if (Document.GrossMuscleStrengthRightUpperExtremity.HasValue)
            {
                lblGrossMuscleStrengthRightUpper.Text += LevelOfWeakness(Document.GrossMuscleStrengthRightUpperExtremity.Value);
            }
            if (Document.GrossMuscleStrengthLeftUpperExtremity.HasValue)
            {
                lblGrossMuscleStrengthLeftUpper.Text += LevelOfWeakness(Document.GrossMuscleStrengthLeftUpperExtremity.Value);
            }
            if (Document.GrossMuscleStrengthRightLowerExtremity.HasValue)
            {
                lblGrossMuscleStrengthRightLower.Text += LevelOfWeakness(Document.GrossMuscleStrengthRightLowerExtremity.Value);
            }
            if (Document.GrossMuscleStrengthLeftLowerExtremity.HasValue)
            {
                lblGrossMuscleStrengthLeftLower.Text += LevelOfWeakness(Document.GrossMuscleStrengthLeftLowerExtremity.Value);
            }
            #endregion

            #region Right Upper Extremity Limited
            if (Document.GrossMuscleStrengthRightUpperExtremityLimited)
            {
                if (lblGrossMuscleStrengthRightUpper.Text.Contains("has") ||
                    lblGrossMuscleStrengthRightUpper.Text.Contains("is"))
                {
                    lblGrossMuscleStrengthRightUpper.Text += limited;
                }
                else
                {
                    lblGrossMuscleStrengthRightUpper.Text += onlyLimited;
                }
            }
            else if (lblGrossMuscleStrengthRightUpper.Text.Contains("has") ||
                lblGrossMuscleStrengthRightUpper.Text.Contains("is"))
            {
                lblGrossMuscleStrengthRightUpper.Text += ".";
            }
            else
            {
                lblGrossMuscleStrengthRightUpper.Text = null;
            }
            #endregion

            #region Left Upper Extremity Limited
            if (Document.GrossMuscleStrengthLeftUpperExtremityLimited)
            {
                if (lblGrossMuscleStrengthLeftUpper.Text.Contains("has") ||
                     lblGrossMuscleStrengthLeftUpper.Text.Contains("is"))
                {
                    lblGrossMuscleStrengthLeftUpper.Text += limited;
                }
                else
                {
                    lblGrossMuscleStrengthLeftUpper.Text += onlyLimited;
                }
            }
            else if (lblGrossMuscleStrengthLeftUpper.Text.Contains("has") ||
                     lblGrossMuscleStrengthLeftUpper.Text.Contains("is"))
            {
                lblGrossMuscleStrengthLeftUpper.Text += ".";
            }
            else
            {
                lblGrossMuscleStrengthLeftUpper.Text = null;
            }
            #endregion

            #region Right Lower Extremity Limited
            if (Document.GrossMuscleStrengthRightLowerExtremityLimited)
            {
                if (lblGrossMuscleStrengthRightLower.Text.Contains("has") ||
                    lblGrossMuscleStrengthRightLower.Text.Contains("is"))
                {
                    lblGrossMuscleStrengthRightLower.Text += limited;
                }
                else
                {
                    lblGrossMuscleStrengthRightLower.Text += onlyLimited;
                }
            }
            else if (lblGrossMuscleStrengthRightLower.Text.Contains("has") ||
                     lblGrossMuscleStrengthRightLower.Text.Contains("is"))
            {
                lblGrossMuscleStrengthRightLower.Text += ".";
            }
            else
            {
                lblGrossMuscleStrengthRightLower.Text = null;
            }
            #endregion

            #region Left Lower Extremity Limited
            if (Document.GrossMuscleStrengthLeftLowerExtremityLimited)
            {
                if (lblGrossMuscleStrengthLeftLower.Text.Contains("has") ||
                    lblGrossMuscleStrengthLeftLower.Text.Contains("is"))
                {
                    lblGrossMuscleStrengthLeftLower.Text += limited;
                }
                else
                {
                    lblGrossMuscleStrengthLeftLower.Text += onlyLimited;
                }
            }
            else if (lblGrossMuscleStrengthLeftLower.Text.Contains("has") ||
                     lblGrossMuscleStrengthLeftLower.Text.Contains("is"))
            {
                lblGrossMuscleStrengthLeftLower.Text += ".";
            }
            else
            {
                lblGrossMuscleStrengthLeftLower.Text = null;
            }
            #endregion
        }

        lblGrossMuscleStrengthComments.Text = Document.GrossMuscleStrengthComments.Sanitize();

        #endregion

        #region Flexibility

        if (Document.FlexibilityFunctional)
        {
            lblFlexibilityFunctional.Text = "Flexibility is within functional limits.";
            tblFlexibility.Visible = false;
            lblFlexibilityRightUpper.Text = null;
            lblFlexibilityLeftUpper.Text = null;
            lblFlexibilityRightLower.Text = null;
            lblFlexibilityLeftLower.Text = null;
        }
        else
        {
            lblFlexibilityFunctional.Text = null;

            lblFlexibilityRightUpper.Text = "Right upper extremity";
            lblFlexibilityLeftUpper.Text = "Left upper extremity";
            lblFlexibilityRightLower.Text = "Right lower extremity";
            lblFlexibilityLeftLower.Text = "Left lower extremity";

            #region Level of Weakness
            if (Document.FlexibilityRightUpperExtremity.HasValue)
            {
                lblFlexibilityRightUpper.Text += LevelOfStiffness(Document.FlexibilityRightUpperExtremity.Value);
            }
            if (Document.FlexibilityLeftUpperExtremity.HasValue)
            {
                lblFlexibilityLeftUpper.Text += LevelOfStiffness(Document.FlexibilityLeftUpperExtremity.Value);
            }
            if (Document.FlexibilityRightLowerExtremity.HasValue)
            {
                lblFlexibilityRightLower.Text += LevelOfStiffness(Document.FlexibilityRightLowerExtremity.Value);
            }
            if (Document.FlexibilityLeftLowerExtremity.HasValue)
            {
                lblFlexibilityLeftLower.Text += LevelOfStiffness(Document.FlexibilityLeftLowerExtremity.Value);
            }
            #endregion

            #region Right Upper Extremity Limited
            if (Document.FlexibilityRightUpperExtremityLimited)
            {
                if (lblFlexibilityRightUpper.Text.Contains("has") ||
                     lblFlexibilityRightUpper.Text.Contains("is"))
                {
                    lblFlexibilityRightUpper.Text += limited;
                }
                else
                {
                    lblFlexibilityRightUpper.Text += onlyLimited;
                }
            }
            else if (lblFlexibilityRightUpper.Text.Contains("has") ||
                     lblFlexibilityRightUpper.Text.Contains("is"))
            {
                lblFlexibilityRightUpper.Text += ".";
            }
            else
            {
                lblFlexibilityRightUpper.Text = null;
            }
            #endregion

            #region Left Upper Extremity Limited
            if (Document.FlexibilityLeftUpperExtremityLimited)
            {
                if (lblFlexibilityLeftUpper.Text.Contains("has") ||
                    lblFlexibilityLeftUpper.Text.Contains("is"))
                {
                    lblFlexibilityLeftUpper.Text += limited;
                }
                else
                {
                    lblFlexibilityLeftUpper.Text += onlyLimited;
                }
            }
            else if (lblFlexibilityLeftUpper.Text.Contains("has") ||
                     lblFlexibilityLeftUpper.Text.Contains("is"))
            {
                lblFlexibilityLeftUpper.Text += ".";
            }
            else
            {
                lblFlexibilityLeftUpper.Text = null;
            }
            #endregion

            #region Right Lower Extremity Limited
            if (Document.FlexibilityRightLowerExtremityLimited)
            {
                if (lblFlexibilityRightLower.Text.Contains("has") ||
                   lblFlexibilityRightLower.Text.Contains("is"))
                {
                    lblFlexibilityRightLower.Text += limited;
                }
                else
                {
                    lblFlexibilityRightLower.Text += onlyLimited;
                }
            }
            else if (lblFlexibilityRightLower.Text.Contains("has") ||
                     lblFlexibilityRightLower.Text.Contains("is"))
            {
                lblFlexibilityRightLower.Text += ".";
            }
            else
            {
                lblFlexibilityRightLower.Text = null;
            }
            #endregion

            #region Left Lower Extremity Limited
            if (Document.FlexibilityLeftLowerExtremityLimited)
            {
                if (lblFlexibilityLeftLower.Text.Contains("has") ||
                   lblFlexibilityLeftLower.Text.Contains("is"))
                {
                    lblFlexibilityLeftLower.Text += limited;
                }
                else
                {
                    lblFlexibilityLeftLower.Text += onlyLimited;
                }
            }
            else if (lblFlexibilityLeftLower.Text.Contains("has") ||
                     lblFlexibilityLeftLower.Text.Contains("is"))
            {
                lblFlexibilityLeftLower.Text += ".";
            }
            else
            {
                lblFlexibilityLeftLower.Text = null;
            }
            #endregion
        }

        lblFlexibilityComments.Text = Document.FlexibilityComments.Sanitize();

        #endregion
    }

    private string LevelOfWeakness(int choice)
    {
        string limits = "";
        switch (choice)
        {
            case 0:
                limits = " is within functional limits";
                break;
            case 1:
                limits = " has mild weakness";
                break;
            case 2:
                limits = " has moderate weakness";
                break;
            case 3:
                limits = " has severe weakness";
                break;
        }
        return limits;
    }

    private string LevelOfStiffness(int choice)
    {
        string limits = "";
        switch (choice)
        {
            case 0:
                limits = " is within functional limits";
                break;
            case 1:
                limits = " has mild stiffness";
                break;
            case 2:
                limits = " has moderate stiffness";
                break;
            case 3:
                limits = " has severe stiffness";
                break;
        }
        return limits;
    }

    private void HideAnswers()
    {
        if (!Document.GeneralObservations.HasValue())
        {
            divGeneralObservations.Visible = false;
        }

        if (!lblGrossMuscleStrengthRightUpper.Text.HasValue() &&
            !lblGrossMuscleStrengthLeftUpper.Text.HasValue() &&
            !lblGrossMuscleStrengthRightLower.Text.HasValue() &&
            !lblGrossMuscleStrengthLeftLower.Text.HasValue())
        {
            tblGrossMuscleStrength.Visible = false;
        }

        if (!Document.GrossMuscleStrengthComments.HasValue())
        {
            tblGrossMuscleStrengthComments.Visible = false;
        }

        divGrossMuscleStrength.Visible = !(!tblGrossMuscleStrength.Visible && !tblGrossMuscleStrengthComments.Visible && !lblGrossMuscleStrengthFunctional.Text.HasValue());

        if (!lblFlexibilityRightUpper.Text.HasValue() &&
            !lblFlexibilityLeftUpper.Text.HasValue() &&
            !lblFlexibilityRightLower.Text.HasValue() &&
            !lblFlexibilityLeftLower.Text.HasValue())
        {
            tblFlexibility.Visible = false;
        }

        if (!Document.FlexibilityComments.HasValue())
        {
            tblFlexibilityComments.Visible = false;
        }

        divFlexibility.Visible = !(!tblFlexibility.Visible && !tblFlexibilityComments.Visible && !lblFlexibilityFunctional.Text.HasValue());
    }
    #endregion
}