using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;
using System;

public partial class DocumentViewers_NeuropathyDocumentViewer : DocumentViewer<NeuropathyDocument>
{
    private string checkbox_checked = "~/images/checkbox_checked.gif";

    #region Overrides

    public override void RenderViewer()
    {
        SetupDetailsView();
    }

    #endregion

    /// <summary>
    /// Map the labels on the viewer to the fields loaded with the document.
    /// </summary>
    private void SetupDetailsView()
    {
        NeuropathyDocument NADocument = Document;

        if (!String.IsNullOrEmpty(NADocument.AssessmentCGHeaderLabel))
            ContentGroup3.Title = NADocument.AssessmentCGHeaderLabel;

        if (!String.IsNullOrEmpty(NADocument.FootwearHeaderLabel))
            lblFootAssessmentHeader.Text = NADocument.FootwearHeaderLabel;

        imgFootLocations.Src = ResolveUrl("~/Misc/ImageHandler.aspx?ID=" + Document.DocumentID.EncryptForQueryString() + "&Type=NeuropathyDiagram&FootLocations=" + Server.UrlEncode(NADocument.SWLocations));
        lblCalculatedRiskLevel.Text = "Risk Level: " + NADocument.RiskLevel;

        lblLossProtectiveSensation.Text = Formatting.ReturnYesNoValueForDDL(NADocument.ProtectiveSensation);
        lblAbsentPedalPulse.Text = Formatting.ReturnYesNoValueForDDL(NADocument.PedalPulsesPresent);
        if (!NADocument.AbsentPosteriorTibialPulses.HasValue)
        {
            trAbsentPosteriorTibialPulses.Visible = false;
            trAbsentPosteriorTibialPulsesDetails.Visible = false;
        }
        else
        {
            lblAbsentPosteriorTibialPulses.Text = Formatting.ReturnYesNoValueForDDL(NADocument.AbsentPosteriorTibialPulses);
            if (NADocument.AbsentPosteriorTibialPulses == -1)
                lblAbsentPosteriorTibialPulsesDetails.Text = NADocument.AbsentPosteriorTibialPulsesText;
            else
                trAbsentPosteriorTibialPulsesDetails.Visible = false;
        }
        lblSevereDeformity.Text = Formatting.ReturnYesNoValueForDDL(NADocument.SevereDeformity);
        lblPriorFootUlcer.Text = Formatting.ReturnYesNoValueForDDL(NADocument.PriorFootUlcer);
        lblPriorAmputation.Text = Formatting.ReturnYesNoValueForDDL(NADocument.PriorAmputation);
        lblAppropriateShoes.Text = Formatting.ReturnYesNoValueForDDL(NADocument.AppropriateShoes);
        lblNeedInserts.Text = Formatting.ReturnYesNoValueForDDL(NADocument.NeedInserts);
        lblTherapeuticFootwearPrescribed.Text = Formatting.ReturnYesNoValueForDDL(NADocument.TherapeuticFootwearPrescribed);

        if (NADocument.ProtectiveSensation == -1)
            lblLossProtectiveSensationDetails.Text = NADocument.ProtectiveSensationText;
        else
            trLossProtectiveSensationDetails.Visible = false;

        if (NADocument.PedalPulsesPresent == -1)
            lblAbsentPedalPulseDetails.Text = NADocument.PedalPulsesPresentText;
        else
            trAbsentPedalPulseDetails.Visible = false;


        if (NADocument.SevereDeformity == -1)
            lblSevereDeformityDetails.Text = NADocument.SevereDeformityText;
        else
            trSevereDeformityDetails.Visible = false;

        if (NADocument.PriorFootUlcer == -1)
            lblPriorFootUlcerDetails.Text = NADocument.PriorFootUlcerText;
        else
            trPriorFootUlcerDetails.Visible = false;

        if (NADocument.PriorAmputation == -1)
            lblPriorAmputationDetails.Text = NADocument.PriorAmputationText;
        else
            trPriorAmputationDetails.Visible = false;

        if (NADocument.AppropriateShoes == -1)
            lblAppropriateShoesDetails.Text = NADocument.AppropriateShoesText;
        else
            trAppropriateShoesDetails.Visible = false;

        if (NADocument.NeedInserts == -1)
            lblNeedInsertsDetails.Text = NADocument.NeedInsertsText;
        else
            trNeedInsertsDetails.Visible = false;

        if (NADocument.TherapeuticFootwearPrescribed == -1)
            lblTherapeuticFootwearPrescribedDetails.Text = NADocument.TherapeuticFootwearPrescribedText;
        else
            trTherapeuticFootwearPrescribedDetails.Visible = false;

        //Depricated data
        if (NADocument.PriorFootCareEducation.HasValue)
        {
            lblPriorFootCareEducation.Text = Formatting.ReturnYesNoValue(NADocument.PriorFootCareEducation);
            this.trEductaion1.Visible = true;
            this.trEductaion2.Visible = true;
            this.trEductaion2.Visible = true;
        }

        if (NADocument.AppropriateSelfCare.HasValue)
        {
            lblAppropriateSelfCare.Text = Formatting.ReturnYesNoValue(NADocument.AppropriateSelfCare);
            this.trEductaion1.Visible = true;
            this.trEductaion2.Visible = true;
            this.trEductaion3.Visible = true;
        }

        if (DocumentSettings.HasSetting("SiteLocationFreeTextField"))
        {
            divSiteLocationText.InnerHtml = Formatting.ReplaceLineBreaksForHTML(NADocument.SiteLocationFreeTextField);
        }

        //Applet
        this.cgDiagram.Title = DocumentFacilityOptions.DocumentName + " Items";

        BuildManagementPlanRepeater();

        if (DocumentSettings.HasSetting("PQRSMeasure127and163"))
        {
            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            {
                if (!NADocument.NotPerformedForMedicalReason.HasValue || !NADocument.NotPerformedForMedicalReason.Value)
                    trNotPerformedMedicalReason.Visible = false;
                else
                    imgNotPerformedMedicalReason.ImageUrl = checkbox_checked;
                if (!NADocument.NotPerformedForDocumentedReasons.HasValue || !NADocument.NotPerformedForDocumentedReasons.Value)
                {
                    trNotPerformedDocumentedReasons.Visible = false;
                    trNotPerformedReasonCode.Visible = false;
                }
                else
                {
                    imgNotPerformedDocumentedReasons.ImageUrl = checkbox_checked;
                    lblNotPerformedReasonCodeText.Text = GetNotReasonText(NADocument.NotPerformedForDocumentedReasonCode);
                }
            }
            else
            {
                if (!NADocument.NotPerformedForMedicalReason.HasValue || !NADocument.NotPerformedForMedicalReason.Value)
                    trNotPerformedMedicalReason.Visible = false;
                if (NADocument.NotPerformedForMedicalReason.HasValue && NADocument.NotPerformedForMedicalReason.Value)
                    imgNotPerformedMedicalReason.ImageUrl = checkbox_checked;
                if (NADocument.NotPerformedForDocumentedReasons.HasValue && NADocument.NotPerformedForDocumentedReasons.Value)
                {
                    imgNotPerformedDocumentedReasons.ImageUrl = checkbox_checked;
                    lblNotPerformedReasonCodeText.Text = GetNotReasonText(NADocument.NotPerformedForDocumentedReasonCode);
                }
            }
            lblLeftHeelToToeLength.Text = NADocument.LeftHeelToToeLength;
            lblRightHeelToToeLength.Text = NADocument.RightHeelToToeLength;

            lblLeftWidth.Text = NADocument.LeftWidth;
            lblRightWidth.Text = NADocument.RightWidth;

            lblLeftHeelToBallArchLength.Text = NADocument.LeftHeelToBallArchLength;
            lblRightHeelToBallArchLength.Text = NADocument.RightHeelToBallArchLength;

            lblRecommendedShoeSize.Text = NADocument.RecommendedShoeSize;
        }
        else
        {
            tblNotPerformed.Visible = false;
            cgFootMeasurements.Visible = false;
        }
    }

    private string GetNotReasonText(string selectedValue)
    {
        if (string.IsNullOrWhiteSpace(selectedValue))
        {
            return "";
        }
        switch (selectedValue)
        {
            case "G8416":
                return "For documented reasons";
            case "G2180":
                return "Bilateral amputee";
            default:
                return "";
        }

    }

    private void BuildManagementPlanRepeater()
    {
        if (Document.NeuropathyManagementPlan.Count == 0)
        {
            this.cgManagementPlan.Visible = false;
        }
        else
        {
            checkListRepeater.DataSource = Document.NeuropathyManagementPlan;
            checkListRepeater.DataBind();
        }
    }

    protected void checkListRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        string lastItemTitle = "";
        int groupNumber = 0;
        int itemCount = 0;

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            itemCount++;
            PatientNeuropathyManagementPlan patientCheckListData = (PatientNeuropathyManagementPlan)e.Item.DataItem;
            ((HiddenField)e.Item.FindControl("hdnGrpName")).Value = patientCheckListData.GroupName.ToString();
            ((HiddenField)e.Item.FindControl("hdnAnswered")).Value = patientCheckListData.Answered.ToString();

            // Toggle line Item titles on/off and set up group checkbox functionality.
            if (lastItemTitle == ((HiddenField)e.Item.FindControl("hdnGrpName")).Value)
            {
                e.Item.FindControl("trItem").Visible = true;
                e.Item.FindControl("trHeader").Visible = false;
                string answered = ((HiddenField)e.Item.FindControl("hdnAnswered")).Value;
                if (answered == "True")
                {
                    ((Image)e.Item.FindControl("imgCheckBox")).Visible = true;
                }
                else
                {
                    ((Image)e.Item.FindControl("imgUncheckedBox")).Visible = true;
                }

                System.Web.UI.Control trItem = e.Item.FindControl("trItem");

            }
            else   // on first item of new group
            {
                groupNumber += 1;
                e.Item.FindControl("trItem").Visible = true;
                e.Item.FindControl("trHeader").Visible = true;
                string answered = ((HiddenField)e.Item.FindControl("hdnAnswered")).Value;
                if (answered == "True")
                {
                    ((Image)e.Item.FindControl("imgCheckBox")).Visible = true;
                }
                else
                {
                    ((Image)e.Item.FindControl("imgUncheckedBox")).Visible = true;
                }
                System.Web.UI.Control trItem = e.Item.FindControl("trItem");
            }
            lastItemTitle = ((HiddenField)e.Item.FindControl("hdnGrpName")).Value;
        }
    }


}
