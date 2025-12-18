using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_SkinSubstituteProcedureDocumentViewer : DocumentViewer<SkinSubstituteProcedureDocument>
{
    public override void RenderViewer()
    {
        var title = (this.Parent.Controls[0].FindControl("headerDocumentName") as HtmlGenericControl);
        if (title != null)
            title.InnerText = Document.Product + " Details";

        if (!Document.SitePrepProvidedCode.HasValue || Document.SitePrepProvidedCode.Value == 1)
        {
            trSitePrepLocationSubItem.Attributes["class"] = "";  //Clear the subItem class.
        }

        string productUnit = "sq cm";
        switch (Document.Product)
        {
            case "Cymetra Injectable":
            case "Graftjacket Xpress":
            case "Integra Flowable Wound Matrix":
                productUnit = "cc";
                break;
            case "Matristem Micromatrix":
                productUnit = "mg";
                break;
        }


        if (DocumentSettings.HasSetting("ShowSkinSubProductSizeField"))
        {
            if (Document.ProductSize.HasValue())
            {
                trProductSize.Visible = true;
                lblProductSize.Text = Document.ProductSize;
            }
        }

        if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
        {
            lblApplicationNumber.Text = Document.ApplicationNumber;
            lblSitePrepProvidedLabel.Text = "Wound Debrided:";
            trApplicationNumber.Visible = true;
        }
        else
        {
            lblSitePrepProvidedLabel.Text = "Site Prep Provided:";
        }
        lblProductWasteLabel.Text = "Product Waste (" + productUnit + "):";
        lblProductAppliedLabel.Text = "Product Applied (" + productUnit + "):";

        if (Document.SizeLabel.HasValue())
            lblSizeLabel.Text = Document.SizeLabel;

        lblProduct.Text = Document.Product;

        lblPerformedOnWound.Text = Document.EntityLocation;

        string strPerformedBy = string.Empty;
        strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

        lblPerformedBy.Text = strPerformedBy;
        lblProductApplied.Text = Formatting.NullableFloatToString(Document.ProductApplied);
        lblTimeOutTaken.Text = Document.TimeOutTaken;
        lblSitePrepProvided.Text = Document.SitePrepProvided;
        lblSitePrepLocation.Text = Document.SitePrepLocation;
        lblApplicationArea.Text = Formatting.NullableFloatToString(Document.Size);
        lblLotNum.Text = Document.LotNum;
        lblOrderNum.Text = Document.OrderNum;
        lblExpDate.Text = Formatting.NullableDateTimeToString(Document.ExpirationDate);

        trLotNum.Visible = false;
        trOrderNum.Visible = false;
        trExpDate.Visible = false;

        if (this.CurrentFacility.Settings.HasSetting("SkinSubstituteLotNum"))
        {
            trLotNum.Visible = true;
        }
        if (this.CurrentFacility.Settings.HasSetting("SkinSubstituteOrderNum"))
        {
            trOrderNum.Visible = true;
        }
        if (this.CurrentFacility.Settings.HasAnySetting(new string[] { "SkinSubstituteLotNum", "SkinSubstituteOrderNum" }) && this.CurrentFacility.Settings.HasSetting("SkinSubstituteExpDate"))
        {
            trExpDate.Visible = true;
        }

        lblProductWaste.Text = Formatting.NullableFloatToString(Document.WasteProduct);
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

        if (Document.FollowedDirectionsForUse)
            divFollowedDirectionsForUse.Visible = true;
        else
            lblFollowedDirectionsForUse.Text = "The 24 steps outlined in “Directions for Use” may not have been followed.";

        ProcessPrintAllQuestions();
    }

    private void ProcessPrintAllQuestions()
    {
        if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
                trTimeOutTaken.Visible = false;

            if (!Methods.DisplayAnswer(lblProductApplied.Text))
                trProductApplied.Visible = false;

            if (!Methods.DisplayAnswer(lblSitePrepProvided.Text))
                trSitePrepProvided.Visible = false;

            if (!Methods.DisplayAnswer(lblSitePrepLocation.Text))
                trSitePrepLocation.Visible = false;

            if (!Methods.DisplayAnswer(lblApplicationArea.Text))
                trApplicationArea.Visible = false;

            if (!Methods.DisplayAnswer(lblProductWaste.Text))
                trProductWaste.Visible = false;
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

            if (!Methods.DisplayAnswer(lblLotNum.Text))
                trLotNum.Visible = false;
            if (!Methods.DisplayAnswer(lblOrderNum.Text))
                trOrderNum.Visible = false;
            if (!Methods.DisplayAnswer(lblExpDate.Text))
                trExpDate.Visible = false;
        }
        else
        {
            if (Document.Product == "Dermagraft")
                divFollowedDirectionsForUse.Visible = true;
        }
    }
}
