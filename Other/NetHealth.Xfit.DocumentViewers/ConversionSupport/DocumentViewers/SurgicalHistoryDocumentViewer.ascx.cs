using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_SurgicalHistoryDocumentViewer : DocumentViewer<SurgicalHistoryDocument>
{
    private bool showAge = false;
    public override void RenderViewer()
    {
        SetupDetailsView();
    }

    private void SetupDetailsView()
    {
        SurgicalHistoryDocument record = Document;

        if (record.SurgicalHistoryLines.Any(item => item.HistoryAge.HasValue))
        {
            showAge = true;
        }

        if (Document.InformationObtainedFrom.HasValue())
        {
          lblInformationObtained.Text = Document.InformationObtainedFrom;
          if (Document.UnableToObtainDetail.HasValue())
            lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
        }
        else if (Document.InformationObtainedFromPatient || Document.InformationObtainedFromCareGiver || Document.InformationObtainedFromChart || Document.UnableToObtainInformation)
        {
            if (Document.UnableToObtainInformation)
            {
                lblInformationObtained.Text = "Unable To Obtain";
                if (Document.UnableToObtainDetail.HasValue())
                    lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
            }
            else
            {
                if (Document.InformationObtainedFromPatient && Document.InformationObtainedFromCareGiver && Document.InformationObtainedFromChart)
                    lblInformationObtained.Text = "Patient, caregiver and chart";
                else
                {
                    if (Document.InformationObtainedFromPatient)
                        lblInformationObtained.Text = "Patient";
                    if (Document.InformationObtainedFromCareGiver)
                    {
                        if (Document.InformationObtainedFromPatient && lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", caregiver";
                        else
                            lblInformationObtained.Text = "Caregiver";
                    }
                    if (Document.InformationObtainedFromChart)
                    {
                        if (lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", chart";
                        else
                            lblInformationObtained.Text = "Chart";
                    }
                }
            }
        }
        else
          cgInfoObtained.Visible = false;

        if (record.SurgicalHistoryLines.Count > 0)
        {
            rptSurgicalHistory.DataSource = record.SurgicalHistoryLines;
            rptSurgicalHistory.DataBind();
            rptSurgicalHistory.Visible = true;
            
        }
        else
            rptSurgicalHistory.Visible = false;
      

        if (record.HospitalHistoryLines.Count > 0)
        {
            rptHospitalization.DataSource = record.HospitalHistoryLines;
            rptHospitalization.DataBind();
            rptHospitalization.Visible = true;          
        }
        else
        {          
           rptHospitalization.Visible = false; 
        }

		cgSurgicalHistory.Visible = rptHospitalization.Visible || rptSurgicalHistory.Visible;
    }

    protected void rptSurgicalHistory_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            var thSurgeryAge = (HtmlTableCell) e.Item.FindControl("thSurgeryAge");
            var thSurgeryAgeSpacer = (HtmlTableCell) e.Item.FindControl("thSurgeryAgeSpacer");
            thSurgeryAge.Visible = showAge;
            thSurgeryAgeSpacer.Visible = showAge;
        }

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var tdSurgeryAge = (HtmlTableCell)e.Item.FindControl("tdSurgeryAge");
            var tdSurgeryAgeSpacer = (HtmlTableCell)e.Item.FindControl("tdSurgeryAgeSpacer");
            tdSurgeryAge.Visible = showAge;
            tdSurgeryAgeSpacer.Visible = showAge;

            if (((SurgicalHistoryDocument.SurgicalHistoryLine) e.Item.DataItem).ImplantableDevices == null)
            {
                ((HtmlTableRow) e.Item.FindControl("trImplantableDevice")).Visible = false;
            }
        }
    }
}