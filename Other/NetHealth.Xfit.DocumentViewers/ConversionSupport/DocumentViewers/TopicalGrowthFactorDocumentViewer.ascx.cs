using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_TopicalGrowthFactorDocumentViewer : DocumentViewer<TopicalGrowthFactorDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

    lblPerformedBy.Text = strPerformedBy;

    ddlTopicalGrowthFactorType.Text = Document.TopicalGrowthFactorType;

    switch (Document.TopicalGrowthFactorTypeCode)
    {
      case 1:
        txtTotalVolumeApplied.Text = Formatting.NullableIntToString(Document.TotalVolumeApplied);
        ddlTimeOutTaken.Text = Document.TimeOutTaken;
        ddlBleeding.Text = Document.Bleeding;
        ddlHemostasisAchieved.Text = Document.HemostasisAchieved;
        ddlProceduralPain.Text = Document.ProceduralPain;
        ddlPostProceduralPain.Text = Document.PostProceduralPain;
        txtApplicationNumber.Text = Formatting.NullableIntToString(Document.ApplicationNumber);

        ddlTreatmentResponse.Text = Document.TreatmentResponse;
        if (Document.TreatmentResponseCode == 2)
        {
          trTreatmentResponseReason.Visible = true;
          txtNegativeTreatmentResponseReason.Text = Document.NegativeTreatmentResponseReason;
        }
        else
        {
          trTreatmentResponseReason.Visible = false;
        }

        trApplicationStartDate.Visible = false;
        trApplicationEndDate.Visible = false;

        break;
      case 2:
        lblApplicationStartDate.Text = Formatting.NullableDateTimeToString(Document.ApplicationStartDate);
        lblApplicationEndDate.Text = Formatting.NullableDateTimeToString(Document.ApplicationEndDate);

        trApplicationNumber.Visible = false;
        trTotalVolumeApplied.Visible = false;
        trTimeOutTaken.Visible = false;
        trBleeding.Visible = false;
        trHemostasisAchieved.Visible = false;
        trProcPain.Visible = false;
        trPostProcPain.Visible = false;
        trTreatmentResponse.Visible = false;
        trTreatmentResponseReason.Visible = false;

        break;
    }

    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      trTotalVolumeApplied.Visible = (Methods.DisplayAnswer(txtTotalVolumeApplied.Text));
      trTimeOutTaken.Visible = (Methods.DisplayAnswer(ddlTimeOutTaken.Text));
      trBleeding.Visible = (Methods.DisplayAnswer(ddlBleeding.Text));
      trHemostasisAchieved.Visible = (Methods.DisplayAnswer(ddlHemostasisAchieved.Text));
      trProcPain.Visible = (Methods.DisplayAnswer(ddlProceduralPain.Text));
      trPostProcPain.Visible = (Methods.DisplayAnswer(ddlPostProceduralPain.Text));

      trTreatmentResponse.Visible = (Methods.DisplayAnswer(ddlTreatmentResponse.Text));
      trTreatmentResponseReason.Visible = (Methods.DisplayAnswer(txtNegativeTreatmentResponseReason.Text));

      trApplicationNumber.Visible = (Methods.DisplayAnswer(txtApplicationNumber.Text));
      trApplicationStartDate.Visible = (Methods.DisplayAnswer(lblApplicationStartDate.Text));
      trApplicationEndDate.Visible = (Methods.DisplayAnswer(lblApplicationEndDate.Text));
    }
  }
}
