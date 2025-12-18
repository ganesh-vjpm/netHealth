using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_FallRiskDocumentViewer : DocumentViewer<FallRiskDocument>
{
  private string lastItemTitle = String.Empty;

  #region Overrides

  public override void RenderViewer()
  {
    cgMain.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    if (Document.UnableToObtain)
    {
        dlAssessmentItem.Visible = false;
        tblFooter.Visible = false;
        divFallRiskUnableToObtainWrapper.Visible = true;
        lblUnableToObtain.Text = Document.UnableToObtainReason;

    }
    else
    {
    this.lblCalculatedRiskLevel.Text = Document.RiskLevel;
    this.lblCalculatedScore.Text = Formatting.NullableFloatToString(Document.Score);
    this.txtPlanOfCare.Text = Document.PlanOfCare;
    this.plHold.Visible = (Document.PlanOfCare != String.Empty);

    dlAssessmentItem.DataSource = Document.AssessmentItems;
    dlAssessmentItem.DataBind();
    }
  }

  #endregion


  #region Private
  
  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var assessmentItem = e.Item.DataItem as FallAssessmentItem;
      if (assessmentItem != null)
      {
        // Toggle line Item titles on/off and set up group checkbox functionality.
        e.Item.FindControl("trAssessmentGroup").Visible = (lastItemTitle != assessmentItem.GroupName);
      }

      // Need to hide the score when no option is selected
      if (assessmentItem.Score == 0 && assessmentItem.Answer == String.Empty)
      {
        ((Label)(e.Item.FindControl("lblAssessmentItemScore"))).Text = "";
      }

      lastItemTitle = assessmentItem.GroupName;
    }
  }

  #endregion
}
