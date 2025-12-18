using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;

public partial class DocumentViewers_GaitAmbulationDocumentViewer : DocumentViewer<GaitAmbulationDocument>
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

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        rptAmbulationTreatmentCpt4CodeGroupAssistant.DataSource = Document.AmbulationTreatmentCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptAmbulationTreatmentCpt4CodeGroupAssistant.DataBind();
        divPTAOTAAmbulationTreatmentAssitant.Visible = Document.AmbulationTreatmentCpt4CodeGroupAssistant.Cpt4CodeModels.Any();
        rptAmbulationTreatmentCpt4CodeGroup.DataSource = Document.AmbulationTreatmentCpt4CodeGroup.Cpt4CodeModels;
        rptAmbulationTreatmentCpt4CodeGroup.DataBind();
        divPTAOTAAmbulationTreatment.Visible = Document.AmbulationTreatmentCpt4CodeGroup.Cpt4CodeModels.Any();

        lblDevicesUsed.Text = Formatting.CheckboxAnswers(
            Document.DeviceCane, "Cane",
            Document.DeviceStandardWalker,
            Document.Version >= DocumentVersion.Two ? "Standard Walker": "Standing Walker",
            Document.UsePlatform,
            string.Format("Platform Walker{0}",
                Document.UsePlatformSideText.HasValue() ? ": " + Document.UsePlatformSideText.Sanitize() : null),
            Document.DeviceTripodCane, "Tripod Cane",
            Document.DeviceRollingWalker, "Rolling Walker",
            Document.UsePlatformRollingWalker,
            string.Format("Platform Rolling Walker{0}",
                Document.UsePlatformRollingWalkerSideText.HasValue() ? ": " + Document.UsePlatformRollingWalkerSideText.Sanitize() : null),
            Document.DeviceSmallBasedQuadCane, "Small based Quad Cane",
            Document.DeviceRollator, "Rollator",
            Document.DeviceGaitTrainer, "Gait Trainer",
            Document.DeviceWideBasedQuadCane, "Wide based Quad Cane",
            Document.DeviceHemiWalker, "Hemi-Walker",
            Document.DeviceKneeScooter, "Knee Scooter",
            Document.DeviceParallelBars, "Parallel Bars",
            Document.DeviceWalkingPole, "Walking Pole",
            Document.DevicePediatricPosteriorWalker, "Pediatric Posterior Walker",
            Document.DeviceWallRailing, "Wall Railing",
            Document.DeviceAxillaryCrutches, "Axillary Crutches",
            Document.DevicePediatricAnteriorWalker, "Pediatric Anterior Walker",
            Document.DeviceForearmCrutches, "Forearm Crutches",
            Document.DeviceOther, Document.DeviceOtherText.Sanitize()
            );

        lblLevelSurfaces.Text = Document.LevelSurfaces.Sanitize();
        lblLevelSurfacesDistace.Text = Document.LevelSurfacesDistance.Sanitize();
        lblUnevenSurfaces.Text = Document.UnevenSurfaces.Sanitize();
        lblUnevenSurfacesDistace.Text = Document.UnevenSurfacesDistance.Sanitize();
        lblCurb.Text = Document.Curb.Sanitize();
        lblCurbDistace.Text = Document.CurbDistance.Sanitize();
        lblStairsWithoutRailing.Text = Document.StairsWithoutRailing.Sanitize();
        lblStairsWithoutRailingDistace.Text = Document.StairsWithoutRailingDistance.Sanitize();
        lblStairsWithRailing.Text = Document.StairsWithRailing.Sanitize();
        lblStairsWithRailingDistace.Text = Document.StairsWithRailingDistance.Sanitize();
        lblInclines.Text = Document.Inclines.Sanitize();
        lblInclinesDistace.Text = Document.InclinesDistance.Sanitize();

        lblAmbulationComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AmbulationComments).Sanitize();
        lblGaitAnalysis.Text = Formatting.ReplaceLineBreaksForHTML(Document.GaitAnalysis).Sanitize();

        lblGaitSpeed.Text = Document.GaitSpeed.Sanitize();
        lblAgenorm.Text = Document.AboveAgeReferencedNormsText.Sanitize();
        lblGaitSpeedComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.GaitSpeedComments).Sanitize();
    }

    private void HideAnswers()
    {
        tblGaitAmbulation.Visible = Methods.DisplayAnswer(lblDevicesUsed.Text);
        tdDistance.Visible = tdLevelSurfacesDistace.Visible = tdUnevenSurfacesDistace.Visible = tdCurbDistace.Visible = tdStairsWithoutRailingDistace.Visible = tdStairsWithRailingDistace.Visible = tdInclinesDistace.Visible = DistanceColumnVisible();
        trLevelSurfaces.Visible = Methods.DisplayAnswer(lblLevelSurfaces.Text) || Methods.DisplayAnswer(lblLevelSurfacesDistace.Text);
        trUnevenSurfaces.Visible = Methods.DisplayAnswer(lblUnevenSurfaces.Text) || Methods.DisplayAnswer(lblUnevenSurfaces.Text);
        trCurb.Visible = Methods.DisplayAnswer(lblCurb.Text) || Methods.DisplayAnswer(lblCurbDistace.Text);
        trStairsWithoutRailing.Visible = Methods.DisplayAnswer(lblStairsWithoutRailing.Text) || Methods.DisplayAnswer(lblStairsWithoutRailingDistace.Text);
        trStairsWithRailing.Visible = Methods.DisplayAnswer(lblStairsWithRailing.Text) || Methods.DisplayAnswer(lblStairsWithRailingDistace.Text);
        trInclines.Visible = Methods.DisplayAnswer(lblInclines.Text) || Methods.DisplayAnswer(lblInclinesDistace.Text);
        tblAmbulation.Visible = AmbulationTableVisible();
        tblAmbulationComments.Visible = Methods.DisplayAnswer(lblAmbulationComments.Text);
        tblGaieAnalysis.Visible = Methods.DisplayAnswer(lblGaitAnalysis.Text);
        tblGaitSpeed.Visible = Methods.DisplayAnswer(lblGaitSpeed.Text);
        tblGaitSpeedComments.Visible = Methods.DisplayAnswer(lblGaitSpeedComments.Text);
    }

    private bool DistanceColumnVisible()
    {
        return
            Methods.DisplayAnswer(lblLevelSurfacesDistace.Text)
            || Methods.DisplayAnswer(lblUnevenSurfacesDistace.Text)
            || Methods.DisplayAnswer(lblCurbDistace.Text)
            || Methods.DisplayAnswer(lblStairsWithoutRailingDistace.Text)
            || Methods.DisplayAnswer(lblStairsWithRailingDistace.Text)
            || Methods.DisplayAnswer(lblInclinesDistace.Text);
    }

    private bool AmbulationTableVisible()
    {
        return
            trLevelSurfaces.Visible
            || trUnevenSurfaces.Visible
            || trCurb.Visible
            || trStairsWithoutRailing.Visible
            || trStairsWithRailing.Visible
            || trInclines.Visible;
    }

    protected void rptAmbulationTreatmentCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;
            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblAmbulationTreatmentCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }
            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblAmbulationTreatmentCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }
    protected void rptAmbulationTreatmentCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;
            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblAmbulationTreatmentCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }
            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblAmbulationTreatmentCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }
    #endregion
}