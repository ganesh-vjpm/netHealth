using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;

public partial class DocumentViewers_ChiefComplaintDocumentViewer : DocumentViewer<ChiefComplaintDocument>
{
  #region Overrides

  public override void RenderViewer()
  {
    lblChiefComplaintNotes.Text = Formatting.ReplaceLineBreaksForHTML(Document.ChiefComplaintNotes);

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
                    if (lblInformationObtained.Text.HasValue())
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

    if (CurrentFacility.Settings.HasSetting("ReDoc"))
    {
        if (Document.ReasonForVisit.HasValue())
        {
            lblReasonforVisit.Text = Formatting.ReplaceLineBreaksForHTML(Document.ReasonForVisit.Sanitize());
            cgviewer.Visible = true;
            cgviewer.Title = string.Empty;
        }
        cgNotes.Visible = false;
        cgInfoObtained.Visible = false;
    }

  }

  #endregion
}