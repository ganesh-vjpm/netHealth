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

public partial class DocumentViewers_DermalMatrixSubstituteDocumentViewer : DocumentViewer<DermalMatrixSubstituteDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

    lblPerformedBy.Text = strPerformedBy;

    lblDermalMatrixSubstituteType.Text = Document.DermalMatrixSubstituteType;
    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblSitePrepProvided.Text = Document.SitePrepProvided;

    //lblSitePrepLocation.Text = Facility.GetCodeValue("ProcedurePrepLocation", Convert.ToInt32(Document.SitePrepLocation));
    lblSize.Text = Formatting.NullableFloatToString(Document.Size);
    lblWaste.Text = Formatting.NullableFloatToString(Document.WasteProduct);
    lblSecured.Text = Document.Secured;

    if (Document.SecuredWith.Count > 0)
    {
      StringBuilder sbSecurityDevices = new StringBuilder();
      foreach (DressingAdhesive securityDevice in Document.SecuredWith)
      {
        sbSecurityDevices.Append(securityDevice.Adhesive + ", ");
      }
      lblSecuredWith.Text = sbSecurityDevices.ToString().Trim().Trim(',').Trim();
    }

    lblDressingApplied.Text = Document.DressingApplied;
    lblDressingAppliedComments.Text = Document.DressingAppliedComments;

    lblProceduralPain.Text = Document.ProceduralPain;
    lblPostProceduralPain.Text = Document.PostProceduralPain;

    lblTreatmentResponse.Text = Document.TreatmentResponse;
    if (Document.TreatmentResponseCode == 2)
    {
      divTreatmentResponseReason.Visible = true;
      lblNegativeTreatmentResponseReason.Text = Document.NegativeTreatmentResponseReason;
    }
    else
    {
      divTreatmentResponseReason.Visible = false;
    }
    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
        trTimeOutTaken.Visible = false;

      if (!Methods.DisplayAnswer(lblSitePrepProvided.Text))
      {
        trSitePrepProvided.Visible = false;
      }
      trDermalMatrixSubstituteType.Visible = Methods.DisplayAnswer(lblDermalMatrixSubstituteType.Text);
      trSitePrepProvided.Visible = Methods.DisplayAnswer(lblSitePrepProvided.Text);
      trSize.Visible = Methods.DisplayAnswer(lblSize.Text);
      trWaste.Visible = Methods.DisplayAnswer(lblWaste.Text);

      if (!Methods.DisplayAnswer(lblSecured.Text))
      {
        trSecured.Visible = false;
        trSecuredWith.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblSecuredWith.Text))
        trSecuredWith.Visible = false;

      if (!Methods.DisplayAnswer(lblDressingApplied.Text))
      {
        trDressingAppliedComments.Visible = false;
        trDressingApplied.Visible = false;
      }
      else
        trDressingAppliedComments.Visible = Methods.DisplayAnswer(lblDressingAppliedComments.Text);

      divProcPain.Visible = Methods.DisplayAnswer(lblProceduralPain.Text);
      divPostProcPain.Visible = Methods.DisplayAnswer(lblPostProceduralPain.Text);

      if (!Methods.DisplayAnswer(lblTreatmentResponse.Text))
      {
        divTreatmentResponse.Visible = false;
        divTreatmentResponseReason.Visible = false;
      }

      divTreatmentResponseReason.Visible = Methods.DisplayAnswer(lblNegativeTreatmentResponseReason.Text);
    }
  }
}
