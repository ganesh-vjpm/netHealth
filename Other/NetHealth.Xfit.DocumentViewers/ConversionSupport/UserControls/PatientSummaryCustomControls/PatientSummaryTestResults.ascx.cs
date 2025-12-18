using System;
using System.Text;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Collections;

public partial class UserControls_PatientSummaryCustomControls_PatientSummaryTestResults : PatientSummaryCustomControl
{
    private string GroupTitle;
    protected void Page_Load(object sender, EventArgs e)
    {
        cgTestResults.Title = "Diagnostic Test Results (for " + this.StartDate.ToShortDateString() + " - " + this.EndDate.ToShortDateString() + " Admission)";
        PendingOrdersSearchCriteriaTO searchCriteria = new PendingOrdersSearchCriteriaTO();

        searchCriteria.PatientID = this.PatientID;
		if (this.VisitID != 0)
		{
	        DateTime VisitDate = Visit.GetVisitDate(this.VisitID);
	        searchCriteria.VisitDate = VisitDate;
	        AdmissionTO admission = Admission.GetAdmission(this.AdmissionID);
	        searchCriteria.PatietAdmissionDate = admission.AdmissionDate;
	        searchCriteria.StatusFilter = 1;
	        List<PendingOrderTO> PendingOrdersFromDatabase = PhysicianOrders.GetTestResultsPendingOrdersForPatient(searchCriteria);
	        if (PendingOrdersFromDatabase.Count > 0)
	        {
	            rptTestResults.DataSource = PendingOrdersFromDatabase;
	            rptTestResults.DataBind();
	            HasData = true;
	        }
	        else
	        {
	            this.Visible = false;
			}
        }
    }

    protected void rptTestResults_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            ((Label)e.Item.FindControl("lblNameHeader")).Visible = false;
            ((Label)e.Item.FindControl("lblTestDateHeader")).Visible = false;
            ((Label)e.Item.FindControl("lblResultsHeader")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdGroup")).Visible = false;
            PendingOrderTO pendingOrder = (PendingOrderTO)e.Item.DataItem;
            if (String.IsNullOrEmpty(GroupTitle) || GroupTitle != pendingOrder.GroupTitle)
            {
                GroupTitle = pendingOrder.GroupTitle;
                ((Label)e.Item.FindControl("lblAncillaryGroup")).Text = pendingOrder.GroupTitle;
                ((Label)e.Item.FindControl("lblNameHeader")).Visible = true;
                ((Label)e.Item.FindControl("lblTestDateHeader")).Visible = true;
                ((Label)e.Item.FindControl("lblResultsHeader")).Visible = true;
                ((HtmlTableCell)e.Item.FindControl("tdGroup")).Visible = true;
            }
            ((Label)e.Item.FindControl("lblAncillaryService")).Text = pendingOrder.AncillaryServiceTitle;
            if (!string.IsNullOrEmpty(pendingOrder.DateOfTest))
                ((Label)e.Item.FindControl("lblTestDate")).Text = DateTime.Parse(pendingOrder.DateOfTest).ToShortDateString();
            if (pendingOrder.Results.Count > 0)
            {
                Repeater rptLineItems = ((Repeater)e.Item.FindControl("rptLineItems"));
                rptLineItems.Visible = true;
                rptLineItems.DataSource = pendingOrder.Results;
                rptLineItems.DataBind();
                ((Label)e.Item.FindControl("lblTestResults")).Visible = false;
            }
            else
            {
                ((Label)e.Item.FindControl("lblTestResults")).Text = pendingOrder.ObservationResults;
                Repeater rptLineItems = ((Repeater)e.Item.FindControl("rptLineItems"));
                rptLineItems.Visible = false;
            }

        }
    }

    protected void rptLineItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            PendingOrderResultsTO pendingOrderResults = (PendingOrderResultsTO)e.Item.DataItem;
            if (pendingOrderResults.Label == String.Empty)
                ((HtmlTableRow)e.Item.FindControl("trLabel")).Visible = false;
            else
                ((Label)e.Item.FindControl("lblLabel")).Text = pendingOrderResults.Label;

            if (pendingOrderResults.Result.HasValue)
                ((Label)e.Item.FindControl("lblLabResult")).Text = pendingOrderResults.Result.ToString() + pendingOrderResults.Unit;
            else if (pendingOrderResults.PlusMinusResult.HasValue)
                ((Label)e.Item.FindControl("lblLabResult")).Text = pendingOrderResults.PlusMinusResult > 0 ? "+" : "-";
            else
                ((HtmlTableRow)e.Item.FindControl("trLabResult")).Visible = false;

            if (pendingOrderResults.LoNormValue == null)
                ((HtmlTableRow)e.Item.FindControl("trLoNorm")).Visible = false;
            else
                ((Label)e.Item.FindControl("lblLoNorm")).Text += pendingOrderResults.LoNormValue.ToString();
            if (pendingOrderResults.HiNormValue == null)
                ((HtmlTableRow)e.Item.FindControl("trHiNorm")).Visible = false;
            else
                ((Label)e.Item.FindControl("lblHiNorm")).Text += pendingOrderResults.HiNormValue.ToString();
        }
    }   
}
