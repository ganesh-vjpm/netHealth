using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;


public partial class DocumentViewers_CoordinationTestDocumentViewer : DocumentViewer<CoordinationTestDocument>
{
    public string Discipline { get; set; }
    public const string PTAOTADescriptionHeader = "Description";
    public const string PTAOTAMinutesHeader = "Minutes";
    public string PTAOTAAssitantLabel { get; set; } = "";
    public string PTAOTALabel { get; set; } = "";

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

    #region Private Methods

    
    private void BindLabels()
    {
        rptCoordinationCpt4CodeGroupAssistant.DataSource = Document.CoordinationCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptCoordinationCpt4CodeGroupAssistant.DataBind();
        divPTAOTACoordinationAssitant.Visible = Document.CoordinationCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptCoordinationCpt4CodeGroup.DataSource = Document.CoordinationCpt4CodeGroup.Cpt4CodeModels;
        rptCoordinationCpt4CodeGroup.DataBind();
        divPTAOTACoordination.Visible = Document.CoordinationCpt4CodeGroup.Cpt4CodeModels.Any();

        var fingerNoseRightAnswers = new List<string>();
        if (Document.FingerToNosePointingRightSmoothMovement.HasValue && Document.FingerToNosePointingRightSmoothMovement.Value)
            fingerNoseRightAnswers.Add("smooth movement");
        if (Document.FingerToNosePointingRightDysmetria.HasValue && Document.FingerToNosePointingRightDysmetria.Value)
            fingerNoseRightAnswers.Add("dysmetria");
        if (Document.FingerToNosePointingRightActionTremor.HasValue && Document.FingerToNosePointingRightActionTremor.Value)
            fingerNoseRightAnswers.Add("action tremor");
        if (Document.FingerToNosePointingRightIntensionTremor.HasValue && Document.FingerToNosePointingRightIntensionTremor.Value)
            fingerNoseRightAnswers.Add("intention tremor");
        lblFingerNoseRight.Text = FormatCheckboxAnswsers("Right upper extremity movement characterized by", fingerNoseRightAnswers);


        var fingerNoseLeftAnswers = new List<string>();
        if (Document.FingerToNosePointingLeftSmoothMovement.HasValue && Document.FingerToNosePointingLeftSmoothMovement.Value)
            fingerNoseLeftAnswers.Add("smooth movement");
        if (Document.FingerToNosePointingLeftDysmetria.HasValue && Document.FingerToNosePointingLeftDysmetria.Value)
            fingerNoseLeftAnswers.Add("dysmetria");
        if (Document.FingerToNosePointingLeftActionTremor.HasValue && Document.FingerToNosePointingLeftActionTremor.Value)
            fingerNoseLeftAnswers.Add("action tremor");
        if (Document.FingerToNosePointingLeftIntensionTremor.HasValue && Document.FingerToNosePointingLeftIntensionTremor.Value)
            fingerNoseLeftAnswers.Add("intention tremor");
        lblFingerNoseLeft.Text = FormatCheckboxAnswsers("Left upper extremity movement characterized by", fingerNoseLeftAnswers);

        
        if (Document.ReachOverheadRight.HasValue)
        {
            if (Document.ReachOverheadRight == 1)
                lblReachOverheadRight.Text = "Right upper extremity movement characterized by ability to move rapidly and stop abruptly.";
            else if (Document.ReachOverheadRight == 2)
                lblReachOverheadRight.Text = "Right upper extremity movement characterized by mild rebound.";
            else if (Document.ReachOverheadRight == 3)
                lblReachOverheadRight.Text = "Right upper extremity movement characterized by significant rebound.";
        }
        if (Document.ReachOverheadLeft.HasValue)
        {
            if (Document.ReachOverheadLeft == 1)
                lblReachOverheadLeft.Text = "Left upper extremity movement characterized by ability to move rapidly and stop abruptly.";
            else if (Document.ReachOverheadLeft == 2)
                lblReachOverheadLeft.Text = "Left upper extremity movement characterized by mild rebound.";
            else if (Document.ReachOverheadLeft == 3)
                lblReachOverheadLeft.Text = "Left upper extremity movement characterized by significant rebound.";
        }

        if (Document.RapidAlternatingMovementRightForearm.HasValue)
        {
            if (Document.RapidAlternatingMovementRightForearm == 1)
                lblRapidRightForearm.Text = "Right forearm pronation/supination characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementRightForearm == 2)
                lblRapidRightForearm.Text = "Right forearm pronation/supination characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementRightForearm == 3)
                lblRapidRightForearm.Text = "Right forearm pronation/supination characterized by significant dysdiadochokinesia.";
        }
        if (Document.RapidAlternatingMovementLeftForearm.HasValue)
        {
            if (Document.RapidAlternatingMovementLeftForearm == 1)
                lblRapidLeftForearm.Text = "Left forearm pronation/supination characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementLeftForearm == 2)
                lblRapidLeftForearm.Text = "Left forearm pronation/supination characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementLeftForearm == 3)
                lblRapidLeftForearm.Text = "Left forearm pronation/supination characterized by significant dysdiadochokinesia.";
        }
        if (Document.RapidAlternatingMovementRightIndex.HasValue)
        {
            if (Document.RapidAlternatingMovementRightIndex == 1)
                lblRapidRightindex.Text = "Right index to thumb movement characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementRightIndex == 2)
                lblRapidRightindex.Text = "Right index to thumb movement characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementRightIndex == 3)
                lblRapidRightindex.Text = "Right index to thumb movement characterized by significant dysdiadochokinesia.";
        }
        if (Document.RapidAlternatingMovementLeftIndex.HasValue)
        {
            if (Document.RapidAlternatingMovementLeftIndex == 1)
                lblRapidLeftindex.Text = "Left index to thumb movement characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementLeftIndex == 2)
                lblRapidLeftindex.Text = "Left index to thumb movement characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementLeftIndex == 3)
                lblRapidLeftindex.Text = "Left index to thumb movement characterized by significant dysdiadochokinesia.";
        }
        if (Document.RapidAlternatingMovementRightToe.HasValue)
        {
            if (Document.RapidAlternatingMovementRightToe == 1)
                lblRapidRightToe.Text = "Right toe tapping characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementRightToe == 2)
                lblRapidRightToe.Text = "Right toe tapping characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementRightToe == 3)
                lblRapidRightToe.Text = "Right toe tapping characterized by significant dysdiadochokinesia.";
        }
        if (Document.RapidAlternatingMovementLeftToe.HasValue)
        {
            if (Document.RapidAlternatingMovementLeftToe == 1)
                lblRapidLeftToe.Text = "Left toe tapping characterized by smooth rapid movement.";
            else if (Document.RapidAlternatingMovementLeftToe == 2)
                lblRapidLeftToe.Text = "Left toe tapping characterized by mild dysdiadochokinesia.";
            else if (Document.RapidAlternatingMovementLeftToe == 3)
                lblRapidLeftToe.Text = "Left toe tapping characterized by significant dysdiadochokinesia.";
        }
        if (Document.Figure8TracingSupineRightLeg.HasValue)
        {
            if (Document.Figure8TracingSupineRightLeg == 1)
                lblFigure8SupineRight.Text = "Right leg movement characterized by smooth movement.";
            else if (Document.Figure8TracingSupineRightLeg == 2)
                lblFigure8SupineRight.Text = "Right leg movement characterized by slow ataxic movement.";
            else if (Document.Figure8TracingSupineRightLeg == 3)
                lblFigure8SupineRight.Text = "Right leg movement characterized by inability to perform movement.";
        }
        if (Document.Figure8TracingSupineLeftLeg.HasValue)
        {
            if (Document.Figure8TracingSupineLeftLeg == 1)
                lblFigure8SupineLeft.Text = "Left leg movement characterized by smooth movement.";
            else if (Document.Figure8TracingSupineLeftLeg == 2)
                lblFigure8SupineLeft.Text = "Left leg movement characterized by slow ataxic movement.";
            else if (Document.Figure8TracingSupineLeftLeg == 3)
                lblFigure8SupineLeft.Text = "Left leg movement characterized by inability to perform movement.";
        }
        if (Document.HeelShinSlidingRightLeg.HasValue)
        {
            if (Document.HeelShinSlidingRightLeg == 1)
                lblHeelShinSlidingRight.Text = "Right leg movement characterized by smooth straight movement.";
            else if (Document.HeelShinSlidingRightLeg == 2)
                lblHeelShinSlidingRight.Text = "Right leg movement characterized by mild dysmetria.";
            else if (Document.HeelShinSlidingRightLeg == 3)
                lblHeelShinSlidingRight.Text = "Right leg movement characterized by significant dysmetria.";
        }
        if (Document.HeelShinSlidingLeftLeg.HasValue)
        {
            if (Document.HeelShinSlidingLeftLeg == 1)
                lblHeelShinSlidingLeft.Text = "Left leg movement characterized by smooth straight movement.";
            else if (Document.HeelShinSlidingLeftLeg == 2)
                lblHeelShinSlidingLeft.Text = "Left leg movement characterized by mild dysmetria.";
            else if (Document.HeelShinSlidingLeftLeg == 3)
                lblHeelShinSlidingLeft.Text = "Left leg movement characterized by significant dysmetria.";
        }
        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.CoordinationComments).Sanitize();
    }

    /// <summary>
    /// Show/Hide answers based in conditions
    /// </summary>
    private void HideAnswers()
    {
        //Add Within Functinoal Limit Option    --CLIN-2069
        if(Document.WithinFunctionalLimit.HasValue && Document.WithinFunctionalLimit.Value)
        {
            tblWithinFunctionalLimit.Visible = Document.WithinFunctionalLimit.Value;
        }
        else { tblWithinFunctionalLimit.Visible = false; }

        if (!Document.ReachOverheadRight.HasValue && !Document.ReachOverheadLeft.HasValue)
            tblReach.Visible = false;
        if (!Document.RapidAlternatingMovementLeftForearm.HasValue && !Document.RapidAlternatingMovementLeftIndex.HasValue &&
            !Document.RapidAlternatingMovementLeftToe.HasValue && !Document.RapidAlternatingMovementRightForearm.HasValue &&
            !Document.RapidAlternatingMovementRightIndex.HasValue && !Document.RapidAlternatingMovementRightToe.HasValue)
            tblRapid.Visible = false;
        if (!Document.Figure8TracingSupineRightLeg.HasValue && !Document.Figure8TracingSupineLeftLeg.HasValue)
            tblFigure8.Visible = false;
        if (!Document.HeelShinSlidingRightLeg.HasValue && !Document.HeelShinSlidingLeftLeg.HasValue)
            tblHeel.Visible = false;
        if (!Document.CoordinationComments.HasValue())
            tblComments.Visible = false;
        trFingerNoseRight.Visible = (Document.FingerToNosePointingRightSmoothMovement.HasValue && Document.FingerToNosePointingRightSmoothMovement.Value) || (Document.FingerToNosePointingRightActionTremor.HasValue && Document.FingerToNosePointingRightActionTremor.Value) ||
            (Document.FingerToNosePointingRightDysmetria.HasValue && Document.FingerToNosePointingRightDysmetria.Value) || (Document.FingerToNosePointingRightIntensionTremor.HasValue && Document.FingerToNosePointingRightIntensionTremor.Value);
        trFingerNoseLeft.Visible = (Document.FingerToNosePointingLeftActionTremor.HasValue && Document.FingerToNosePointingLeftActionTremor.Value) || (Document.FingerToNosePointingLeftDysmetria.HasValue && Document.FingerToNosePointingLeftDysmetria.Value) ||
            (Document.FingerToNosePointingLeftIntensionTremor.HasValue && Document.FingerToNosePointingLeftIntensionTremor.Value) || (Document.FingerToNosePointingLeftSmoothMovement.HasValue && Document.FingerToNosePointingLeftSmoothMovement.Value);
        trReachOverheadRight.Visible = Document.ReachOverheadRight.HasValue;
        trReachOverheadLeft.Visible = Document.ReachOverheadLeft.HasValue;
        tblFinger.Visible = trFingerNoseRight.Visible || trFingerNoseLeft.Visible;

        trRapidRightForearm.Visible = Document.RapidAlternatingMovementRightForearm.HasValue;
        trRapidLeftForearm.Visible = Document.RapidAlternatingMovementLeftForearm.HasValue;
        trRapidRightIndex.Visible = Document.RapidAlternatingMovementRightIndex.HasValue;
        trRapidLeftIndex.Visible = Document.RapidAlternatingMovementLeftIndex.HasValue;
        trRapidRightToe.Visible = Document.RapidAlternatingMovementRightToe.HasValue;
        trRapidLeftToe.Visible = Document.RapidAlternatingMovementLeftToe.HasValue;
        trFigure8SupineRight.Visible = Document.Figure8TracingSupineRightLeg.HasValue;
        trFigure8SupineLeft.Visible = Document.Figure8TracingSupineLeftLeg.HasValue;
        trHeelShinSlidingRight.Visible = Document.HeelShinSlidingRightLeg.HasValue;
        trHeelShinSlidingLeft.Visible = Document.HeelShinSlidingLeftLeg.HasValue;
    }

    private string FormatCheckboxAnswsers(string question, List<string> answers)
    {
        if (answers.Count == 0) return string.Empty;
        string result = string.Format("{0} {1}", question, answers[0]);

        for (int i = 1; i < answers.Count - 1; i++)
            result += string.Format(", {0}", answers[i]);

        if (answers.Count > 1)
            result += string.Format(" and {0}", answers[answers.Count - 1]);

        return result + ".";
    }

    protected void rptCoordinationCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblCoordinationCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblCoordinationCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptCoordinationCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblCoordinationCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblCoordinationCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    #endregion
}