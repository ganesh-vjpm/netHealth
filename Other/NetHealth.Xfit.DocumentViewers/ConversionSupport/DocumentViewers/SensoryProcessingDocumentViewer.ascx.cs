using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_SensoryProcessingDocumentViewer : DocumentViewer<SensoryProcessingDocument>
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
        #region Treatment PTAOTA Modifer CPT4 Code
        rptSensoryProcessingCpt4CodeGroupAssistant.DataSource = Document.SensoryProcessingCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptSensoryProcessingCpt4CodeGroupAssistant.DataBind();
        divPTAOTASensoryProcessingAssitant.Visible = Document.SensoryProcessingCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptSensoryProcessingCpt4CodeGroup.DataSource = Document.SensoryProcessingCpt4CodeGroup.Cpt4CodeModels;
        rptSensoryProcessingCpt4CodeGroup.DataBind();
        divPTAOTASensoryProcessing.Visible = Document.SensoryProcessingCpt4CodeGroup.Cpt4CodeModels.Any(); 
        #endregion

        #region Sensory Tolerance
        rptSensoryTolerance.DataSource = Document.SensoryTolerance;
        rptSensoryTolerance.DataBind();
        lblSensoryToleranceComments.Text = Document.SensoryToleranceComments;
        #endregion

        #region Praxis/Motor Planning
        rptPraxisMotorPlanning.DataSource = Document.PraxisMotorPlanning;
        rptPraxisMotorPlanning.DataBind();
        lblPraxisMotorPlanningComments.Text = Document.PraxisMotorPlanningComments;
        #endregion

        #region Vestibular Function
        rptVestibularFunction.DataSource = Document.VestibularFunction;
        rptVestibularFunction.DataBind();
        lblVestibularFunctionComments.Text = Document.VestibularFunctionComments;
        #endregion

        #region Kinesthesia/Body Awareness
        rptKinesthesiaBodyAwareness.DataSource = Document.KinesthesiaBodyAwareness;
        rptKinesthesiaBodyAwareness.DataBind();
        lblKinesthesiaBodyAwarenessComments.Text = Document.KinesthesiaBodyAwarenessComments;
        #endregion

        #region Bilateral Integration
        rptBilateralIntegration.DataSource = Document.BilateralIntegration;
        rptBilateralIntegration.DataBind();
        lblBilateralIntegrationComments.Text = Document.BilateralIntegrationComments;
        #endregion

        #region Registration of Sensory Input
        rptRegistrationofSensoryInput.DataSource = Document.RegistrationofSensoryInput;
        rptRegistrationofSensoryInput.DataBind();
        lblRegistrationofSensoryInputComments.Text = Document.RegistrationofSensoryInputComments;
        #endregion

        #region Auditory Processing
        rptAuditoryProcessing.DataSource = Document.AuditoryProcessing;
        rptAuditoryProcessing.DataBind();
        lblAuditoryProcessingComments.Text = Document.AuditoryProcessingComments;
        #endregion

        #region Proprioception
        rptProprioception.DataSource = Document.Proprioception;
        rptProprioception.DataBind();
        lblProprioceptionComments.Text = Document.ProprioceptionComments;
        #endregion

        #region Self-Regulation/Arousal
        rptSelfRegulationArousal.DataSource = Document.SelfRegulationArousal;
        rptSelfRegulationArousal.DataBind();
        lblSelfRegulationArousalComments.Text = Document.SelfRegulationArousalComments;
        #endregion

        #region Self-Stimulatory Behaviors
        rptSelfStimulatoryBehaviors.DataSource = Document.SelfStimulatoryBehaviors;
        rptSelfStimulatoryBehaviors.DataBind();
        lblSelfStimulatoryBehaviorsComments.Text = Document.SelfStimulatoryBehaviorsComments;
        #endregion

        #region Sensory Processing Comments
        lblSensoryProcessingComments.Text = Document.SensoryProcessingComments;
        #endregion
    }

    private void HideAnswers()
    {
        #region Sensory Tolerance
        if (Document.SensoryTolerance.Count <= 0)
            divSensoryToleranceList.Visible = false;
        else
            divSensoryToleranceList.Visible = true;
        if (Document.SensoryToleranceComments != null && Document.SensoryToleranceComments != string.Empty)
            divSensoryToleranceComments.Visible = true;
        else
            divSensoryToleranceComments.Visible = false;
        #endregion

        #region Praxis/Motor Planning
        if (Document.PraxisMotorPlanning.Count <= 0)
            divPraxisMotorPlanningList.Visible = false;
        else
            divPraxisMotorPlanningList.Visible = true;
        if (Document.PraxisMotorPlanningComments != null && Document.PraxisMotorPlanningComments != string.Empty)
            divPraxisMotorPlanningComments.Visible = true;
        else
            divPraxisMotorPlanningComments.Visible = false;
        #endregion

        #region Vestibular Function
        if (Document.VestibularFunction.Count <= 0)
            divVestibularFunctionList.Visible = false;
        else
            divVestibularFunctionList.Visible = true;
        if (Document.VestibularFunctionComments != null && Document.VestibularFunctionComments != string.Empty)
            divVestibularFunctionComments.Visible = true;
        else
            divVestibularFunctionComments.Visible = false;
        #endregion

        #region Kinesthesia/Body Awareness
        if (Document.KinesthesiaBodyAwareness.Count <= 0)
            divKinesthesiaBodyAwarenessList.Visible = false;
        else
            divKinesthesiaBodyAwarenessList.Visible = true;
        if (Document.KinesthesiaBodyAwarenessComments != null && Document.KinesthesiaBodyAwarenessComments != string.Empty)
            divKinesthesiaBodyAwarenessComments.Visible = true;
        else
            divKinesthesiaBodyAwarenessComments.Visible = false;
        #endregion

        #region Bilateral Integration
        if (Document.BilateralIntegration.Count <= 0)
            divBilateralIntegrationList.Visible = false;
        else
            divBilateralIntegrationList.Visible = true;
        if (Document.BilateralIntegrationComments != null && Document.BilateralIntegrationComments != string.Empty)
            divBilateralIntegrationComments.Visible = true;
        else
            divBilateralIntegrationComments.Visible = false;
        #endregion

        #region Registration of Sensory Input
        if (Document.RegistrationofSensoryInput.Count <= 0)
            divRegistrationofSensoryInputList.Visible = false;
        else
            divRegistrationofSensoryInputList.Visible = true;
        if (Document.RegistrationofSensoryInputComments != null && Document.RegistrationofSensoryInputComments != string.Empty)
            divRegistrationofSensoryInputComments.Visible = true;
        else
            divRegistrationofSensoryInputComments.Visible = false;
        #endregion

        #region Auditory Processing
        if (Document.AuditoryProcessing.Count <= 0)
            divAuditoryProcessingList.Visible = false;
        else
            divAuditoryProcessingList.Visible = true;
        if (Document.AuditoryProcessingComments != null && Document.AuditoryProcessingComments != string.Empty)
            divAuditoryProcessingComments.Visible = true;
        else
            divAuditoryProcessingComments.Visible = false;
        #endregion

        #region Proprioception
        if (Document.Proprioception.Count <= 0)
            divProprioceptionList.Visible = false;
        else
            divProprioceptionList.Visible = true;
        if (Document.ProprioceptionComments != null && Document.ProprioceptionComments != string.Empty)
            divProprioceptionComments.Visible = true;
        else
            divProprioceptionComments.Visible = false;
        #endregion

        #region Self-Regulation/Arousal
        if (Document.SelfRegulationArousal.Count <= 0)
            divSelfRegulationArousalList.Visible = false;
        else
            divSelfRegulationArousalList.Visible = true;
        if (Document.SelfRegulationArousalComments != null && Document.SelfRegulationArousalComments != string.Empty)
            divSelfRegulationArousalComments.Visible = true;
        else
            divSelfRegulationArousalComments.Visible = false;
        #endregion

        #region Self-Stimulatory Behaviors
        if (Document.SelfStimulatoryBehaviors.Count <= 0)
            divSelfStimulatoryBehaviorsList.Visible = false;
        else
            divSelfStimulatoryBehaviorsList.Visible = true;
        if (Document.SelfStimulatoryBehaviorsComments != null && Document.SelfStimulatoryBehaviorsComments != string.Empty)
            divSelfStimulatoryBehaviorsComments.Visible = true;
        else
            divSelfStimulatoryBehaviorsComments.Visible = false;
        #endregion

        #region Sensory Processing Comments
        if (Document.SensoryProcessingComments != null && Document.SensoryProcessingComments != string.Empty)
            divSensoryProcessingComments.Visible = true;
        else
            divSensoryProcessingComments.Visible = false;
        #endregion

    }


    protected void rptSensoryTolerance_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblSensoryTolerance = (Label)e.Item.FindControl("lblSensoryTolerance");
            lblSensoryTolerance.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptPraxisMotorPlanning_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblPraxisMotorPlanning = (Label)e.Item.FindControl("lblPraxisMotorPlanning");
            lblPraxisMotorPlanning.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptVestibularFunction_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblVestibularFunction = (Label)e.Item.FindControl("lblVestibularFunction");
            lblVestibularFunction.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptKinesthesiaBodyAwareness_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblKinesthesiaBodyAwareness = (Label)e.Item.FindControl("lblKinesthesiaBodyAwareness");
            lblKinesthesiaBodyAwareness.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptBilateralIntegration_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblBilateralIntegration = (Label)e.Item.FindControl("lblBilateralIntegration");
            lblBilateralIntegration.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptRegistrationofSensoryInput_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblRegistrationofSensoryInput = (Label)e.Item.FindControl("lblRegistrationofSensoryInput");
            lblRegistrationofSensoryInput.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptAuditoryProcessing_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblAuditoryProcessing = (Label)e.Item.FindControl("lblAuditoryProcessing");
            lblAuditoryProcessing.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptProprioception_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblProprioception = (Label)e.Item.FindControl("lblProprioception");
            lblProprioception.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptSelfRegulationArousal_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblSelfRegulationArousal = (Label)e.Item.FindControl("lblSelfRegulationArousal");
            lblSelfRegulationArousal.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptSelfStimulatoryBehaviors_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblSelfStimulatoryBehaviors = (Label)e.Item.FindControl("lblSelfStimulatoryBehaviors");
            lblSelfStimulatoryBehaviors.Text = item.OptionText.Sanitize();
        }
    }

    #endregion

    protected void rptSensoryProcessingCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblSensoryProcessingCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblSensoryProcessingCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptSensoryProcessingCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblSensoryProcessingCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblSensoryProcessingCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }
}