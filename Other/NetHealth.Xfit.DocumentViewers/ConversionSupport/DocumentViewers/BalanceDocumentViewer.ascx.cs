using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_BalanceDocumentViewer : DocumentViewer<BalanceDocument>
{
    public string Discipline { get; set; }
    public const string PTAOTADescriptionHeader = "Description";
    public const string PTAOTAMinutesHeader = "Minutes";
    public string PTAOTAAssitantLabel { get; set; } = "";
    public string PTAOTALabel { get; set; } = "";

    #region overrides

    public override void RenderViewer()
    {
        if (this.Document.TreatmentCycleID.HasValue)
        {
            var treatmentCycle = TreatmentCycle.GetTreatmentCycle(this.Document.TreatmentCycleID.Value);
            Discipline = treatmentCycle.Discipline;
            PTAOTAAssitantLabel = $"{Discipline}A provided treatment independent of {Discipline}"; 
            PTAOTALabel = $"{Discipline} treatment";
        }
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        rptBalanceCpt4CodeGroupAssistant.DataSource = Document.BalanceCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptBalanceCpt4CodeGroupAssistant.DataBind();
        divPTAOTABalanceAssitant.Visible = Document.BalanceCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptBalanceCpt4CodeGroup.DataSource = Document.BalanceCpt4CodeGroup.Cpt4CodeModels;
        rptBalanceCpt4CodeGroup.DataBind();
        divPTAOTABalance.Visible = Document.BalanceCpt4CodeGroup.Cpt4CodeModels.Any();

        lblSitting.Text = Formatting.CheckboxAnswers(
            Document.SittingFunctionalBalance, "Functional sitting balance",
            Document.SittingUnsupportedMidline, "Able to sit unsupported on midline",
            Document.SittingUnsupportedMinimalPerturbations, "Able to sit unsupported with minimal perturbations",
            Document.SittingUpperExtremitiesBalance, "Requires use of upper extremities to maintain balance",
            Document.SittingExternalBalance, "Requires use of external support to maintain balance");

        lblStanding.Text = Formatting.CheckboxAnswers(
            Document.StandingFunctionalBalance, "Functional standing balance",
            Document.StandingUnsupportedMidline, "Able to stand unsupported on midline",
            Document.StandingUnsupportedMinimalPerturbations, "Able to stand unsupported with minimal perturbations",
            Document.StandingUpperExtremitiesBalance, "Requires use of upper extremities to maintain balance",
            Document.StandingExternalBalance, "Requires use of external support to maintain balance");

        lblBalanceComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.BalanceComments).Sanitize();
        lblSingleLimbStanceLeft.Text = Document.SingleLimbStanceLeft.ToString();
        lblSingleLimbStanceRight.Text = Document.SingleLimbStanceRight.ToString();
        lblSingleLimbStanceComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SingleLimbStanceComments).Sanitize();
        lblRombergEyesOpen.Text = Document.RombergEyesOpen.ToString();
        lblRombergEyesClosed.Text = Document.RombergEyesClosed.ToString();
        lblRombergComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RombergComments).Sanitize();
        lblSharpenedRombergEyesOpenRight.Text = Document.SharpenedRombergEyesOpenRight.ToString();
        lblSharpenedRombergEyesClosedRight.Text = Document.SharpenedRombergEyesClosedRight.ToString();
        lblSharpenedRombergEyesOpenLeft.Text = Document.SharpenedRombergEyesOpenLeft.ToString();
        lblSharpenedRombergEyesClosedLeft.Text = Document.SharpenedRombergEyesClosedLeft.ToString();
        lblSharpenedRombergComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SharpenedRombergComments).Sanitize();
        lblReactiveBalanceStrategyComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ReactiveBalanceStrategyComments).Sanitize();
        lblTimedUpAndGo.Text = Document.TimedUpAndGo.ToString();
        lblTimedUpAndGoAssistiveDeviceUsed.Text = Document.TimedUpAndGoAssistiveDeviceUsed.Sanitize();
        lblTimedUpAndGoComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TimedUpAndGoComments).Sanitize();
        lblModifiedCTSIBEyesOpenFirmSurface.Text = Document.ModifiedCTSIBEyesOpenFirmSurface.ToString();
        lblModifiedCTSIBEyesOpenFoamSurface.Text = Document.ModifiedCTSIBEyesOpenFoamSurface.ToString();
        lblModifiedCTSIBEyesClosedFirmSurface.Text = Document.ModifiedCTSIBEyesClosedFirmSurface.ToString();
        lblModifiedCTSIBEyesClosedFoamSurface.Text = Document.ModifiedCTSIBEyesClosedFoamSurface.ToString();
        lblComputerPlatformPosturographyComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ComputerPlatformPosturographyComments).Sanitize();
    }
    private void HideAnswers()
    {

        if (!Document.SittingFunctionalBalance && !Document.SittingUnsupportedMidline &&
            !Document.SittingUnsupportedMinimalPerturbations && !Document.SittingUpperExtremitiesBalance &&
            !Document.SittingExternalBalance)
        {
            thSittingBalance.Style["visibility"] = "hidden";
        }

        if (!Document.StandingFunctionalBalance && !Document.StandingUnsupportedMidline &&
            !Document.StandingUnsupportedMinimalPerturbations && !Document.StandingUpperExtremitiesBalance &&
            !Document.StandingExternalBalance)
        {
            thStandingBalance.Style["visibility"] = "hidden";
        }

        if (!Document.SittingFunctionalBalance && !Document.SittingUnsupportedMidline &&
            !Document.SittingUnsupportedMinimalPerturbations && !Document.SittingUpperExtremitiesBalance &&
            !Document.SittingExternalBalance && !Document.StandingFunctionalBalance &&
            !Document.StandingUnsupportedMidline && !Document.StandingUnsupportedMinimalPerturbations &&
            !Document.StandingUpperExtremitiesBalance && !Document.StandingExternalBalance)
        {
            tblBalance.Visible = false;
        }

        if (!Document.BalanceComments.HasValue())
            tblBalanceComments.Visible = false;

        if (!Document.SingleLimbStanceLeft.HasValue)
        {
            tdSingleLimbStanceLeft1.Style["visibility"] = "hidden";
            tdSingleLimbStanceLeft2.Style["visibility"] = "hidden";
        }
        if (!Document.SingleLimbStanceRight.HasValue)
        {
            tdSingleLimbStanceRight1.Style["visibility"] = "hidden";
            tdSingleLimbStanceRight2.Style["visibility"] = "hidden";
        }

        if (!Document.SingleLimbStanceLeft.HasValue && !Document.SingleLimbStanceRight.HasValue)
        {
            tblSingleLimbStance.Visible = false;
        }

        if (!Document.SingleLimbStanceComments.HasValue())
            tblSingleLimbStanceComments.Visible = false;

        if (!Document.SingleLimbStanceLeft.HasValue && !Document.SingleLimbStanceRight.HasValue &&
            !Document.SingleLimbStanceComments.HasValue())
        {
            hdrSingleLimbStance.Visible = false;
        }


        if (!Document.RombergEyesOpen.HasValue)
        {
            tdRombergEyesOpen1.Style["visibility"] = "hidden";
            tdRombergEyesOpen2.Style["visibility"] = "hidden";
        }
        if (!Document.RombergEyesClosed.HasValue)
        {
            tdRombergEyesClosed1.Style["visibility"] = "hidden";
            tdRombergEyesClosed2.Style["visibility"] = "hidden";
        }

        if (!Document.RombergEyesOpen.HasValue && !Document.RombergEyesClosed.HasValue)
        {
            tblRomberg.Visible = false;
        }

        if (!Document.RombergComments.HasValue())
            tblRombergComments.Visible = false;

        if (!Document.RombergEyesOpen.HasValue && !Document.RombergEyesClosed.HasValue &&
            !Document.RombergComments.HasValue())
        {
            hdrRomberg.Visible = false;
        }

        if (!Document.SharpenedRombergEyesOpenRight.HasValue)
        {
            tdSharpenedRombergEyesOpenRight1.Style["visibility"] = "hidden";
            tdSharpenedRombergEyesOpenRight2.Style["visibility"] = "hidden";
        }
        if (!Document.SharpenedRombergEyesClosedRight.HasValue)
        {
            tdSharpenedRombergEyesClosedRight1.Style["visibility"] = "hidden";
            tdSharpenedRombergEyesClosedRight2.Style["visibility"] = "hidden";
        }

        if (!Document.SharpenedRombergEyesOpenRight.HasValue && !Document.SharpenedRombergEyesClosedRight.HasValue)
        {
            trSharpenedRombergRight.Visible = false;
        }

        if (!Document.SharpenedRombergEyesOpenLeft.HasValue)
        {
            tdSharpenedRombergEyesOpenLeft1.Style["visibility"] = "hidden";
            tdSharpenedRombergEyesOpenLeft2.Style["visibility"] = "hidden";
        }
        if (!Document.SharpenedRombergEyesClosedLeft.HasValue)
        {
            tdSharpenedRombergEyesClosedLeft1.Style["visibility"] = "hidden";
            tdSharpenedRombergEyesClosedLeft2.Style["visibility"] = "hidden";
        }

        if (!Document.SharpenedRombergEyesOpenLeft.HasValue && !Document.SharpenedRombergEyesClosedLeft.HasValue)
        {
            trSharpenedRombergLeft.Visible = false;
        }

        if (!trSharpenedRombergRight.Visible && !trSharpenedRombergLeft.Visible)
        {
            tblSharpenedRomberg.Visible = false;
        }

        if (!Document.SharpenedRombergComments.HasValue())
            tblSharpenedRombergComments.Visible = false;

        if (!tblSharpenedRomberg.Visible && !tblSharpenedRombergComments.Visible)
        {
            hdrSharpenedRomberg.Visible = false;
        }

        if (!Document.ReactiveBalanceStrategyComments.HasValue())
        {
            tblReactiveBalanceStrategyComments.Visible = false;
        }

        if (!Document.TimedUpAndGo.HasValue)
            trTimedUpAndGo.Visible = false;
        if (!Document.TimedUpAndGoAssistiveDeviceUsed.HasValue())
            trAssistiveDevice.Visible = false;

        if (!Document.TimedUpAndGo.HasValue && !Document.TimedUpAndGoAssistiveDeviceUsed.HasValue())
        {
            tblTimedUpAndGo.Visible = false;
        }

        if (!Document.TimedUpAndGoComments.HasValue())
            tblTimedUpAndGoComments.Visible = false;


        if (!Document.ModifiedCTSIBEyesOpenFirmSurface.HasValue)
        {
            tdModifiedCTSIBEyesOpenFirmSurface1.Style["visibility"] = "hidden";
            tdModifiedCTSIBEyesOpenFirmSurface2.Style["visibility"] = "hidden";
        }
        if (!Document.ModifiedCTSIBEyesOpenFoamSurface.HasValue)
        {
            tdModifiedCTSIBEyesOpenFoamSurface1.Style["visibility"] = "hidden";
            tdModifiedCTSIBEyesOpenFoamSurface2.Style["visibility"] = "hidden";
        }

        if (!Document.ModifiedCTSIBEyesOpenFirmSurface.HasValue && !Document.ModifiedCTSIBEyesOpenFoamSurface.HasValue)
        {
            trModifiedCTSIBEyesOpen.Visible = false;
        }

        if (!Document.ModifiedCTSIBEyesClosedFirmSurface.HasValue)
        {
            tdModifiedCTSIBEyesClosedFirmSurface1.Style["visibility"] = "hidden";
            tdModifiedCTSIBEyesClosedFirmSurface2.Style["visibility"] = "hidden";
        }
        if (!Document.ModifiedCTSIBEyesClosedFoamSurface.HasValue)
        {
            tdModifiedCTSIBEyesClosedFoamSurface1.Style["visibility"] = "hidden";
            tdModifiedCTSIBEyesClosedFoamSurface2.Style["visibility"] = "hidden";
        }

        if (!Document.ModifiedCTSIBEyesClosedFirmSurface.HasValue && !Document.ModifiedCTSIBEyesClosedFoamSurface.HasValue)
        {
            trModifiedCTSIBEyesClosed.Visible = false;
        }

        if (!trModifiedCTSIBEyesOpen.Visible && !trModifiedCTSIBEyesClosed.Visible)
        {
            tblModifiedCTSIB.Visible = false;
        }

        if (!Document.ComputerPlatformPosturographyComments.HasValue())
            tblComputerPlatformPosturographyComments.Visible = false;

        if (!tblModifiedCTSIB.Visible && !tblComputerPlatformPosturographyComments.Visible)
            hdrModifiedCTSIB.Visible = false;

    }

     protected void rptBalanceCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblBalanceCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblBalanceCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptBalanceCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblBalanceCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblBalanceCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    #endregion

}