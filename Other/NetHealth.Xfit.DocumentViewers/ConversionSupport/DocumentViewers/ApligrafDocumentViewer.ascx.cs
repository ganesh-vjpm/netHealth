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

public partial class DocumentViewers_ApligrafDocumentViewer : DocumentViewer<ApligrafDocument>
{
  public override void RenderViewer()
  {
    if (!Document.SitePrepProvidedCode.HasValue || Document.SitePrepProvidedCode.Value == 1 )
    {
      trSitePrepLocationSubItem.Attributes["class"] = "";  //Clear the subItem class.
    }

    if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
    {      
      lblApplicationNumber.Text = Document.ApplicationNumber;
      lblSizeLabel.Text = "Application Area (sq cm):";
      lblSitePrepProvidedLabel.Text = "Wound Debrided:";
      lblWasteLabel.Text = "Product Wasted (sq cm):";
      trProductApplied.Visible = true;
      trApplicationNumber.Visible = true;
      lblProductApplied.Text = Formatting.NullableFloatToString(Document.ProductApplied);
    }
    else
    {
      lblSizeLabel.Text = "Size (sq cm):";
      lblSitePrepProvidedLabel.Text = "Site Prep Provided:";
      lblWasteLabel.Text = "Waste Product (sq cm):";
    }

    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);
    
    lblPerformedBy.Text = strPerformedBy;

    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblSitePrepProvided.Text = Document.SitePrepProvided;
    lblSitePrepLocation.Text = Document.SitePrepLocation;
    lblSize.Text = Formatting.NullableFloatToString(Document.Size);
    lblLotNum.Text = Document.LotNum;
    lblOrderNum.Text = Document.OrderNum;
    lblExpDate.Text = Formatting.NullableDateTimeToString(Document.ExpirationDate);

    trLotNum.Visible = false;
    trOrderNum.Visible = false;
    trExpDate.Visible = false;

    if (this.CurrentFacility.Settings.HasSetting("ApligrafLotNum"))
    {
        trLotNum.Visible = true;
    }
    if (this.CurrentFacility.Settings.HasSetting("ApligrafOrderNum"))
    {
        trOrderNum.Visible = true;
    }
    if (this.CurrentFacility.Settings.HasAnySetting(new string[] {"ApligrafLotNum", "ApligrafOrderNum"}) && this.CurrentFacility.Settings.HasSetting("ApligrafExpDate"))
    {
        trExpDate.Visible = true;
    }



    lblWaste.Text = Formatting.NullableFloatToString(Document.WasteProduct);
    lblWasteReason.Text = Document.WasteReason;
    lblFenestrated.Text = Document.Fenestrated;

    if (Document.FenestratedInstruments.Count > 0)
    {
      StringBuilder sbInstruments = new StringBuilder();
      foreach (ProcedureInstrument instrument in Document.FenestratedInstruments)
      {
        sbInstruments.Append(instrument.Instrument + ", ");
      }
      lblInstrument.Text = sbInstruments.ToString().Trim().Trim(',').Trim();
    }

    lblSecured.Text = Document.Secured;

    if (Document.SecuredWith.Count > 0)
    {
      StringBuilder sbSecurityDevices = new StringBuilder();
      foreach (DressingAdhesive adhesiveDevice in Document.SecuredWith)
      {
        sbSecurityDevices.Append(adhesiveDevice.Adhesive + ", ");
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
        //trSitePrepLocation.Visible = false;
        trSitePrepProvided.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblSitePrepLocation.Text))
        trSitePrepLocation.Visible = false;

      if (!Methods.DisplayAnswer(lblSize.Text))
        trSize.Visible = false;
      if (!Methods.DisplayAnswer(lblWaste.Text))
        trWaste.Visible = false;
      if (!Methods.DisplayAnswer(lblWasteReason.Text))
        trWasteReason.Visible = false;

      if (!Methods.DisplayAnswer(lblFenestrated.Text))
      {
        trInstrument.Visible = false;
        trFenestrated.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblInstrument.Text))
        trInstrument.Visible = false;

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
      if (!Methods.DisplayAnswer(lblDressingAppliedComments.Text))
        trDressingAppliedComments.Visible = false;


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
