using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_HBOSafetyChecklistDocumentViewer : DocumentViewer<HBOSafetyChecklistDocument>
{
  private int groupNumber = 0;
  private string lastItemTitle = String.Empty;

  public override void RenderViewer()
  {
    checkListRepeater.DataSource = Document.ChecklistItems;
    checkListRepeater.DataBind();
  }

  public bool IsTableDataVisible()
  {
    return 
      CurrentFacility.Settings.HasSetting("PDFResultsInterface") ||
      CurrentFacility.Settings.HasSetting("UnsignedPDFResultsInterface");
  }

  protected void checkListRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var checklistItem = e.Item.DataItem as SafetyChecklistItem;
      if (checklistItem != null)
      {
        // Toggle line Item titles on/off and set up group checkbox functionality.
        if (lastItemTitle == checklistItem.GroupName)
        {
          e.Item.FindControl("trItem").Visible = true;
          e.Item.FindControl("trHeader").Visible = false;
        }
        else   // on first item of new group
        {
          groupNumber += 1;
          e.Item.FindControl("trItem").Visible = true;
          e.Item.FindControl("trHeader").Visible = true;
        }

        if (!checklistItem.Answered)
        {
          ((Image)e.Item.FindControl("imgCheck")).ImageUrl = "../images/checkbox_unchecked.gif";
        }
        lastItemTitle = checklistItem.GroupName;
      }
    }
  }
}
