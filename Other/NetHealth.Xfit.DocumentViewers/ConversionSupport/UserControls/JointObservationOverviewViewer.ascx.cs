using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using NetHealth.WoundExpert.Common;

public partial class UserControls_JointObservationOverviewViewer : NetHealthUserControl
{
    public string JointDisplayName { get; set; }

    public void BindLabels(string screeningComments, string observations, string palpation, List<AssociatedJoint> associatedJoints, bool showDivider = true)
    {
        lblScreeningComments.Text = Formatting.ReplaceLineBreaksForHTML(screeningComments).Sanitize();
        lblObservations.Text = Formatting.ReplaceLineBreaksForHTML(observations).Sanitize();
        lblPalpation.Text = Formatting.ReplaceLineBreaksForHTML(palpation).Sanitize();
        rptAssociatedJoints.DataSource = associatedJoints;
        rptAssociatedJoints.DataBind();
    }

    public void HideAnswers(string screeningComments, string observations, string palpation, List<AssociatedJoint> associatedJoints, bool showDivider = true)
    {
        divAssociatedJoints.Visible = (associatedJoints.Count > 0);
        divScreeningComments.Visible = screeningComments.HasValue();
        divObservations.Visible = observations.HasValue();
        divPalpation.Visible = palpation.HasValue();
    }

    protected void rptAssociatedJoints_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (AssociatedJoint)e.Item.DataItem;
            var lblAssociatedJoint = (Label)e.Item.FindControl("lblAssociatedJoint");
            string labelText = "";
            if (item.ScreeningResult.HasValue)
            {
                switch (item.ScreeningResult.Value)
                {
                    case 1:
                        labelText = item.AssociatedJointText + " joint was screened and no deficits found.";
                        break;
                    case 2:
                        labelText = item.AssociatedJointText + " joint was screened. Findings are not determined to be contributing to " + JointDisplayName.ToLower() + " concerns at this time.";
                        break;
                    case 3:
                        labelText = item.AssociatedJointText + " joint was screened and found to be outside of normal limits.";
                        break;
                    default: break;
                }
            }
            else
                labelText = item.AssociatedJointText + " was selected but no screening result was selected.";

            lblAssociatedJoint.Text = labelText;
        }
    }
}