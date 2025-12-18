using System;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Collections.Generic;
using System.Web.UI.WebControls;

public partial class DocumentViewers_AncillaryServiceDocumentViewer : DocumentViewer<AncillaryServiceDocument>
{
    private string lastItemTitle = String.Empty;

    public override void RenderViewer()
    {
        if (!Page.IsPostBack)
        {
            cgItems.Title = Document.Properties.Title + " Items";
            SetupDetailsView();
            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            {
                cgItems.Visible = !Methods.ControlIsEmpty(cgItems);
            }
        }   
    }

    private void SetupDetailsView()
    {
        BuildServicesRepeaters();
    }

    private void BuildServicesRepeaters()
    {
        // split data into two columns & bind to repeaters
        List<Service> leftHalf = new List<Service>();
        List<Service> rightHalf = new List<Service>();

        //Determine start position for copying elements.
        int startAt = 0;
        if (Document.Services != null)
        {
            startAt = (int)Math.Ceiling((double)Document.Services.Count / 2);
        }

        for (int i = 0; i < Document.Services.Count; i++)
        {
            if (i < startAt)
            {
                leftHalf.Add(Document.Services[i]);
            }
            else
            {
                rightHalf.Add(Document.Services[i]);
            }
        }

        if (leftHalf.Count > 0 && rightHalf.Count > 0)
        {
          if (leftHalf[leftHalf.Count - 1].GroupName == rightHalf[0].GroupName)
          {
            foreach (Service serv in rightHalf)
              if (serv.GroupName == leftHalf[leftHalf.Count - 1].GroupName)
                serv.GroupName += " (cont'd)";
          }
        }

        rptLeftSide.DataSource = leftHalf;
        rptLeftSide.DataBind();

        rptRightSide.DataSource = rightHalf;
        rptRightSide.DataBind();
    }

    protected void rptLeftSide_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Service currentService = (Service)e.Item.DataItem;
            //data repeater is bound to.

            if (lastItemTitle == currentService.GroupName)
            {
                e.Item.FindControl("trItem").Visible = true;
                e.Item.FindControl("trHeader").Visible = false;
            }
            else
            {
                e.Item.FindControl("trItem").Visible = true;
                e.Item.FindControl("trHeader").Visible = true;
            }

            lastItemTitle = currentService.GroupName;

            if (!String.IsNullOrEmpty(currentService.EnteredText)) //we're in a textbox
            {
                ((Label)e.Item.FindControl("txtItem")).Text = currentService.EnteredText;
            }
            else if (currentService.ReferredAway.HasValue) {
                // (was a radio button)
                if (currentService.ReferredAway.Value == 1)
                    ((Label)e.Item.FindControl("txtItem")).Text = "Referred Away";
                else
                    ((Label)e.Item.FindControl("txtItem")).Text = "Yes";
            }
        }
    }
}
