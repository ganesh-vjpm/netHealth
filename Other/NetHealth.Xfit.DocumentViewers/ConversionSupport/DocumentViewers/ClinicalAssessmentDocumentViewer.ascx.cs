using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_ClinicalAssessmentDocumentViewer : DocumentViewer<ClinicalAssessmentDocument>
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
        #region Sensory Tolerance
        rptClinicalAssessment.DataSource = Document.ClinicalAssessments;
        rptClinicalAssessment.DataBind();
        #endregion
    }

    private void HideAnswers()
    {
        #region Sensory Tolerance
        if (Document.ClinicalAssessments.Count <= 0)
            divClinicalAssessmentList.Visible = false;
        else
            divClinicalAssessmentList.Visible = true;
        #endregion
    }


    protected void rptClinicalAssessment_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (ClinicalAssessment)e.Item.DataItem;
            var lblInjuryValue = (Label)e.Item.FindControl("lblInjuryValue");
            lblInjuryValue.Text = item.InjuryName.Sanitize();
            if (lblInjuryValue.Text.Trim().Length == 0)
            {

                e.Item.FindControl("lblInjury").Visible = false;
                lblInjuryValue.Visible = false;
            }

            var lblConditionValue = (Label)e.Item.FindControl("lblConditionValue");
            lblConditionValue.Text = item.ConditionName.Sanitize();
            if (lblConditionValue.Text.Trim().Length == 0)
            {
                e.Item.FindControl("lblCondition").Visible = false;
                lblConditionValue.Visible = false;
            }

            var lblBodyPartValue = (Label)e.Item.FindControl("lblBodyPartValue");
            var lblBodyPart = (Label)e.Item.FindControl("lblBodyPart");
            lblBodyPartValue.Text = item.BodyPartName.Sanitize();
            if (lblInjuryValue.Text.Trim().Length > 0)
            {
                lblBodyPart.Text = "Body Location:";
            }
            else if (lblConditionValue.Text.Trim().Length > 0)
            {
                lblBodyPart.Text = "Body Location/System:";
            }

            if (lblBodyPartValue.Text.Trim().Length == 0)
            {
                e.Item.FindControl("lblBodyPart").Visible = false;
                lblBodyPartValue.Visible = false;
            }

            var lblCause = (Label)e.Item.FindControl("lblCause");
            var lblCauseValue = (Label)e.Item.FindControl("lblCauseValue");
            lblCauseValue.Text = item.Cause.Sanitize();
            if (lblCauseValue.Text.Trim().Length == 0)
            {
                lblCause.Visible = false;
                lblCauseValue.Visible = false;
            }

            var lblActivity = (Label)e.Item.FindControl("lblActivity");
            var lblActivityValue = (Label)e.Item.FindControl("lblActivityValue");
            lblActivityValue.Text = item.Activity.Sanitize();
            if (lblActivityValue.Text.Trim().Length == 0)
            {
                lblActivity.Visible = false;
                lblActivityValue.Visible = false;
            }

            var lblLocation = (Label)e.Item.FindControl("lblLocation");
            var lblLocationValue = (Label)e.Item.FindControl("lblLocationValue");
            lblLocationValue.Text = item.Location.Sanitize();
            if (lblLocationValue.Text.Trim().Length == 0)
            {
                lblLocation.Visible = false;
                lblLocationValue.Visible = false;
            }

            var lblInjuryConditionNotes = (Label)e.Item.FindControl("lblInjuryConditionNotes");
            var lblInjuryConditionNotesValue = (Label)e.Item.FindControl("lblInjuryConditionNotesValue");
            lblInjuryConditionNotesValue.Text = item.InjuryConditionNotes.Sanitize();
            if (lblInjuryConditionNotesValue.Text.Trim().Length == 0)
            {
                e.Item.FindControl("lblInjuryConditionNotes").Visible = false;
                lblInjuryConditionNotesValue.Visible = false;
            }


            if (item.InjuryId != null)
            {
                lblInjuryConditionNotes.Text = "Injury Notes:";
                lblCause.Text = "Cause of Injury:";
                lblActivity.Text = "Activity at time of Injury:";
                lblLocation.Text = "Location where Injury occurred:";

            }
            else
            {
                lblInjuryConditionNotes.Text = "Condition Notes:";
                lblCause.Text = "Cause of Condition:";
                lblActivity.Text = "Activity at time of Condition:";
                lblLocation.Text = "Location where Condition occurred:";
            }
        }
    }



    #endregion
}