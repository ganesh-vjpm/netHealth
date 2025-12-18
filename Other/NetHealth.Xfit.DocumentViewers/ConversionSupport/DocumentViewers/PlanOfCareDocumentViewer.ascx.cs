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
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;

public partial class DocumentViewers_PlanOfCareDocumentViewer : DocumentViewer<PlanOfCareDocument>
{
  #region Overrides

  public override void RenderViewer()
  {
    rptMain.DataSource = Document.Protocols;
    rptMain.DataBind();
  }

  #endregion

  #region Private

  protected void Main_RepeaterBinding(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var protocol = (Protocol)e.Item.DataItem;
      Repeater rptSteps = (Repeater)e.Item.FindControl("rptSteps");
      rptSteps.DataSource = protocol.Steps;
      rptSteps.DataBind();

      // Hide the protocol description when there are no selected steps
      if (protocol.Steps.Count == 0)
      {
        e.Item.Visible = false;
      }
    }
  }

  protected void Steps_RepeaterBinding(object sender, RepeaterItemEventArgs e)
  {
	  if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
	  {
		  var steps = (Step) e.Item.DataItem;
			//	Step name written via Eval() call
			//	Notes
			if (steps.PlanOfCareNotes.HasValue())
			{
				((System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("PlanOfCareNotes")).InnerHtml = " - " + steps.PlanOfCareNotes;
			}
			//	Status & Date
		  if (steps.PlanOfCareStatusID.HasValue())
		  {
				string PlanOfCareStatusString = string.Empty;
				PlanOfCareStatusString += "<b>Status: </b>" + steps.PlanOfCareStatusID;
				if (steps.PlanOfCareStatusDate.HasValue)
				{
					PlanOfCareStatusString += " <b>Date: </b>" + Convert.ToDateTime(steps.PlanOfCareStatusDate).ToShortDateString(); ;
				}
				((System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("PlanOfCareStatus")).InnerHtml = PlanOfCareStatusString;
		  }
		  // Display the products (If necessary)
		  if (CurrentFacility.Settings.HasSetting("POCProducts") && steps.Products.Count > 0)
		  {
			  string strItem = "";  //Typically only 1 or 2 items per use, so string preferred over stringbuilder.
			  foreach (NetHealth.WoundExpert.Documents.Product product in steps.Products)
			  {
				  ProductTO oProductTO = NetHealth.WoundExpert.Business.Product.GetProductDetails(Convert.ToInt32(product.ProductID));
					if (oProductTO.ProductName.HasValue())
						strItem += "<li>" + oProductTO.ProductName + "</li>" + Environment.NewLine;
			  }
				if ((strItem).HasValue())
			  {
				  ((System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("ulProducts")).InnerHtml = strItem;
			  }
			  else
			  {
				  (e.Item.FindControl("ulProducts")).Visible = false;
			  }
		  }
		  else
		  {
			  (e.Item.FindControl("ulProducts")).Visible = false;
		  }
	  }
  }
  #endregion
}


