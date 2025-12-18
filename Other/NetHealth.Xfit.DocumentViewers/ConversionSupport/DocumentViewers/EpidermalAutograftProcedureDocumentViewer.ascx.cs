using System;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;

public partial class DocumentViewers_EpidermalAutograftProcedureDocumentViewer : DocumentViewer<EpidermalAutograftProcedureDocument>
{
  public override void RenderViewer()
  {
    var title = (this.Parent.Controls[0].FindControl("headerDocumentName") as HtmlGenericControl);
    if (title != null)
      title.InnerText = Document.Product + " Details";

    lblPerformedOnWound.Text = Document.EntityLocation;
    lblProduct.Text = Document.Product;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

    lblPerformedBy.Text = strPerformedBy;
    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblSitePrepLocation.Text = Document.SitePrepLocation;
    lblApplicationArea.Text = Formatting.NullableFloatToString(Document.ApplicationArea);
    lblDonorSitePrep.Text = Document.DonorSitePrep;
    lblDonorSitePrepOther.Text = Document.DonorSitePrepOther;
    lblHarvesterPlacement.Text = Document.HarvesterPlacement;
    lblHarvesterPlacementOther.Text = Document.HarvesterPlacementOther;
    lblHarvesterApplicationTimeInMinutes.Text = Formatting.NullableFloatToString(Document.HarvesterApplicationTimeInMinutes);
    lblMicrodomeVerification.Text = Document.MicrodomeVerification;
    if (Document.MicrodomeVerification == "Yes")
      lblMicrodomeVerificationDetailsLabel.Text = "What percentage of the microdomes are translucent/shiny/raised?:";
    else if (Document.MicrodomeVerification == "No")
      lblMicrodomeVerificationDetailsLabel.Text = "Why?:";
    else
      trMicrodomeVerificationDetails.Visible = false;
    lblMicrodomeVerificationDetails.Text = Document.MicrodomeVerificationDetails;
    StringBuilder microdomeAssessment = new StringBuilder();
    if (Document.MicrodomeAssessmentFluid)
      microdomeAssessment.Append("Fluid, ");
    if (Document.MicrodomeAssessmentDry)
      microdomeAssessment.Append("Dry, ");
    if (Document.MicrodomeAssessmentCircular)
      microdomeAssessment.Append("Circular, ");
    if (Document.MicrodomeAssessmentFlat)
      microdomeAssessment.Append("Flat, ");
    if (Document.MicrodomeAssessmentFolded)
      microdomeAssessment.Append("Folded, ");
    if (Document.MicrodomeAssessmentRolled)
      microdomeAssessment.Append("Rolled, ");

    if (microdomeAssessment.Length > 0)
      microdomeAssessment.Remove(microdomeAssessment.Length - 2, 2);

    lblMicrodomeAssessment.Text = microdomeAssessment.ToString();

    lblTransferDrapeMaterial.Text = Document.TransferDrapeMaterial;
    lblTransferDrapeMaterialOther.Text = Document.TransferDrapeMaterialOther;
    lblTransferDrapePerforated.Text = Document.TransferDrapePerforated;
    lblGraftSecured.Text = Document.GraftSecured;
    if (Document.GraftSecurityDevices.Count > 0)
    {
      System.Text.StringBuilder sbSecurityDevices = new System.Text.StringBuilder();
      foreach (string securityDevice in Document.GraftSecurityDevices)
      {
        sbSecurityDevices.Append(securityDevice + ", ");
      }
      lblGraftSecuredWith.Text = sbSecurityDevices.ToString().Trim().Trim(',').Trim();
    }
    lblGraftSecuredWithOther.Text = Document.GraftSecurityDeviceOther;
    lblDonorSiteAssessment.Text = Document.DonorSiteAssessment;
    lblBleeding.Text = Document.Bleeding;
    lblHemostasisAcheivedWith.Text = Document.HemostasisAcheivedWith;
    lblDonorSiteDressing.Text = Document.DonorSiteDressing;
    lblDonorSiteDressingOther.Text = Document.DonorSiteDressingOther;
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

    if (Document.GuidelinesFollowed)
      divGuidelinesFollowed.Visible = true;
    else
      lblGuidelinesFollowed.Text = "The manufacturer instructions and guidelines may not have been followed.";

    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
        trTimeOutTaken.Visible = false;
      if (!Methods.DisplayAnswer(lblSitePrepLocation.Text))
        trSitePrepLocation.Visible = false;
      if (!Methods.DisplayAnswer(lblApplicationArea.Text))
        trApplicationArea.Visible = false;
      if (!Methods.DisplayAnswer(lblDonorSitePrep.Text))
        trDonorSitePrep.Visible = false;
      if (!Methods.DisplayAnswer(lblHarvesterPlacement.Text))
        trHarvesterPlacement.Visible = false;
      if (!Methods.DisplayAnswer(lblHarvesterApplicationTimeInMinutes.Text))
        trHarvesterApplicationTimeInMinutes.Visible = false;
      if (!Methods.DisplayAnswer(lblMicrodomeVerification.Text))
      {
        trMicrodomeVerification.Visible = false;
        trMicrodomeVerificationDetails.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblMicrodomeVerificationDetails.Text))
        trMicrodomeVerificationDetails.Visible = false;
      if (!Methods.DisplayAnswer(lblMicrodomeAssessment.Text))
        trMicrodomeAssessment.Visible = false;
      if (!Methods.DisplayAnswer(lblTransferDrapeMaterial.Text))
        trTransferDrapeMaterial.Visible = false;
      if (!Methods.DisplayAnswer(lblTransferDrapePerforated.Text))
        trTransferDrapePerforated.Visible = false;
      if (!Methods.DisplayAnswer(lblGraftSecured.Text))
      {
        trGraftSecured.Visible = false;
        trGraftSecuredWith.Visible = false;
      }
      if(!Methods.DisplayAnswer(lblGraftSecuredWith.Text))
        trGraftSecuredWith.Visible = false;
      if (!Methods.DisplayAnswer(lblDonorSiteAssessment.Text))
        trDonorSiteAssessment.Visible = false;
      if (!Methods.DisplayAnswer(lblBleeding.Text))
        trBleeding.Visible = false;
      if (!Methods.DisplayAnswer(lblHemostasisAcheivedWith.Text))
        trHemostasisAcheivedWith.Visible = false;
      if (!Methods.DisplayAnswer(lblDonorSiteDressing.Text))
        trDonorSiteDressing.Visible = false;
      if (!Methods.DisplayAnswer(lblProceduralPain.Text))
        divProcPain.Visible = false;
      if (!Methods.DisplayAnswer(lblPostProceduralPain.Text))
        divPostProcPain.Visible = false;
      if (!Methods.DisplayAnswer(lblTreatmentResponse.Text))
      {
        divTreatmentResponse.Visible = false;
        divTreatmentResponseReason.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblNegativeTreatmentResponseReason.Text))
        divTreatmentResponseReason.Visible = false;
    }
  }
}
