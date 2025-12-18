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

public partial class DocumentViewers_ClinicLevelOfCareDocumentViewer : DocumentViewer<ClinicLevelOfCareDocument>
{
  private string lastItemTitle = String.Empty;

  #region Overrides

  public override void RenderViewer()
  {
    cgRepeaters.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    dlAssessmentItem.DataSource = Document.Items;
    dlAssessmentItem.DataBind();

    this.lblFirstVisit.Text = "No";
    if (Document.FirstVisit)
    {
      this.lblFirstVisit.Text = "Yes";
    }

    this.lblTotalScore.Text = Formatting.NullableIntToString(Document.Score);
    this.lblLevelOfCareDescription.Text = Document.LevelOfCareDescription;

    if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
      lblFirstVisitLabel.Text = "Has it been 3 years or more since the patient's last registration in the hospital (inpatient or outpatient)?: ";
    else
      lblFirstVisitLabel.Text = "Is this the patient's first visit: ";
  }

  #endregion

  #region Private

  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var item = e.Item.DataItem as ClinicLevelOfCareItem;
      if (item != null)
      {
        // Toggle line Item titles on/off and set up group checkbox functionality.
        e.Item.FindControl("trHeader").Visible = (lastItemTitle != item.GroupName);

        // Only display the quantity and score title once
        if (e.Item.ItemIndex != 0)
        {
          ((Literal)e.Item.FindControl("litHeaderQty")).Text = "&nbsp;";
          ((Literal)e.Item.FindControl("litHeaderScore")).Text = "&nbsp;";
        }

        e.Item.FindControl("TableCell2").Visible = 
             !(CurrentFacility.Settings.HasSetting("PDFResultsInterface") || 
               CurrentFacility.Settings.HasSetting("UnsignedPDFResultsInterface"));

        e.Item.FindControl("TableCell1").Visible =
              (CurrentFacility.Settings.HasSetting("PDFResultsInterface") ||
               CurrentFacility.Settings.HasSetting("UnsignedPDFResultsInterface"));

        // Display whether or not the questions is selected
        if (item.IsSelected)
        {
          ((Image)e.Item.FindControl("imgCheck")).ImageUrl = ResolveUrl("~/images/checkbox_checked.gif");
          ((Label)e.Item.FindControl("lblAssessed")).Text = "X - ";
        }
        else
        {
          ((Image)e.Item.FindControl("imgCheck")).ImageUrl = ResolveUrl("~/images/checkbox_unchecked.gif");
          ((Label)e.Item.FindControl("lblAssessed")).Text = "[] - ";
          (e.Item.FindControl("lblMultiplier")).Visible = false;
        }
        lastItemTitle = item.GroupName;
      }
    }
  }

  #endregion
}
