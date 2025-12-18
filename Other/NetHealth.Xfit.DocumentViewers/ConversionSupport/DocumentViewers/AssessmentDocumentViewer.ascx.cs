using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;
using WebUtils = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;

public partial class DocumentViewers_AssessmentDocumentViewer : DocumentViewer<AssessmentDocument>
{
    public bool HideDiagnoses { get; set; }
    
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        if (!HideDiagnoses)
        {
            rptDiagnoses.DataSource = Document.Diagnoses;
            rptDiagnoses.DataBind();
            if (!Document.Diagnoses.Any(diagnosis => diagnosis.OnsetDate.HasValue && diagnosis.OnsetDate.Value != DateTime.MinValue))
                thOnsetDate.InnerText = "";
        }
        
        lblAssessmentAnalysis.Text = Formatting.ReplaceLineBreaksForHTML(Document.AssessmentAnalysis).Sanitize();

        if(Document.ProgressReportStartDate.HasValue && Document.ProgressReportEndDate.HasValue)
        {
            divProgressReportingDates.Visible = true;
            lblProgressReportingStartDate.Text = Document.ProgressReportStartDate?.ToShortDateString();
            lblProgressReportingEndDate.Text = Document.ProgressReportEndDate?.ToShortDateString();
        }

        var docTxid = Document.TreatmentCycleID;

        var activeCategories = Document.FLRGCodeCategories.Where(cat => cat.TreatmentCycleId == docTxid.Value && (cat.ForReferenceOnEditor == null || (cat.ForReferenceOnEditor != null && !cat.ForReferenceOnEditor.Value)) && (!cat.CategoryComplete || (cat.CategoryComplete && cat.DischargeDate.ToShortDateString() == Document.Properties.DocumentDate))).ToList();
        if (activeCategories.Count == 0)
        {
            rptFLRGCodeActiveCategories.Visible = false;
        }
        else
        {
            rptFLRGCodeActiveCategories.DataSource = activeCategories;
            rptFLRGCodeActiveCategories.DataBind();
        }

        
        lblFLRComments.Text = Document.FLRComments;

        lblPrognosis.Text = Document.Prognosis;
        lblSafetyConcerns.Text = Formatting.ReplaceLineBreaksForHTML(Document.SafetyConcerns).Sanitize();
        
        lblPatientAdherence.Text = Document.PatientAdherence == "Other"
            ? Document.PatientAdherenceOther.Sanitize()
            : Document.PatientAdherence;

        if (ViewRenderMode == ViewRenderMode.DocumentationView && DocumentLibrary.Exists<ArrivalInfoDocument>(Document.PatientID.Value, Document.VisitID.Value))
        {
             lblPainLevel.Text = "";
        }
        else
        {
            if(Document.PainLevel.HasValue)
                lblPainLevel.Text = WebUtils.GetPainValue(Document.PainLevel, false);
        }

        if (Document.SafetyConcernsTypes.Any())
        {
            divSafetyConcernsTypes.Visible = true;
            var concerns = Document.SafetyConcernsTypes.Where(c => c.ConcernType == "Cognitive").ToList();
            if (concerns.Count > 0)
            {
                foreach (SafetyConcernTypes concern in concerns)
                    lblCognitive.Text += concern.ConcernText + "<br />";
                divCognitive.Visible = true;
            }
            concerns = Document.SafetyConcernsTypes.Where(c => c.ConcernType == "Language").ToList();
            if (concerns.Count > 0)
            {
                foreach (SafetyConcernTypes concern in concerns)
                    lblLanguage.Text += concern.ConcernText + "<br />";
                divLanguage.Visible = true;
            }
            concerns = Document.SafetyConcernsTypes.Where(c => c.ConcernType == "Speech").ToList();
            if (concerns.Count > 0)
            {
                foreach (SafetyConcernTypes concern in concerns)
                    lblSpeech.Text += concern.ConcernText + "<br />";
                divSpeech.Visible = true;
            }
            concerns = Document.SafetyConcernsTypes.Where(c => c.ConcernType == "Swallowing").ToList();
            if (concerns.Count > 0)
            {
                foreach (SafetyConcernTypes concern in concerns)
                    lblSwallowing.Text += concern.ConcernText + "<br />";
                divSwallowing.Visible = true;
            }
            concerns = Document.SafetyConcernsTypes.Where(c => c.ConcernType == "Voice").ToList();
            if (concerns.Count > 0)
            {
                foreach (SafetyConcernTypes concern in concerns)
                    lblVoice.Text += concern.ConcernText + "<br />";
                divVoice.Visible = true;
            }
        }
    }

    private void HideAnswers()
    {
        divDiagnosisHeader.Visible = Document.Diagnoses.Any() && !HideDiagnoses;
        divAssessmentAnalysis.Visible = Document.AssessmentAnalysis.HasValue();

        hdrFLRCategories.Visible = rptFLRGCodeActiveCategories.Visible;

        tblFLRComments.Visible = lblFLRComments.Text.HasValue();

        divPrognosis.Visible = Document.Prognosis.HasValue();
        divSafetyConcerns.Visible = Document.SafetyConcerns.HasValue();
        divPatientAdherence.Visible = Document.PatientAdherence.HasValue();
        divPainLevel.Visible = ViewRenderMode == ViewRenderMode.DocumentationView ? lblPainLevel.Text.HasValue() : Document.PainLevel.HasValue;
        divProgressReportingDates.Visible = Document.ProgressReportStartDate.HasValue && Document.ProgressReportEndDate.HasValue;
    }

    protected void rptDiagnoses_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (AssessmentDiagnosis)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblDescription")).Text = string.Format("{0} {1}",item.Code, item.Description);

            if (item.OnsetDate.HasValue && item.OnsetDate != DateTime.MinValue)
                ((Label)e.Item.FindControl("lblOnsetDate")).Text = item.OnsetDate.ToShortDateString();

            if (item.Comment.HasValue())
                ((Label)e.Item.FindControl("lblComment")).Text = item.Comment.Sanitize();
        }
    }


    protected void rptFLRGCodeActiveCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingFLRGCodeCategory)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblActiveCategoryText")).Text = item.GCodeCategoryText;

            if (item.CurrentCodeModifier.HasValue)
            {
                ((Label)e.Item.FindControl("lblActiveCategoryCurrentGCode")).Text = item.CurrentCodeForDisplay;
                ((Label)e.Item.FindControl("lblActiveCategoryCurrentModifier")).Text = GenerateGCodeModifierText(item.CurrentCodeModifier);
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trActiveCodeCurrent")).Visible = false;
            }

            ((Label)e.Item.FindControl("lblActiveCategoryGoalGCode")).Text = item.GoalCodeForDisplay;
            ((Label)e.Item.FindControl("lblActiveCategoryGoalModifier")).Text = GenerateGCodeModifierText(item.GoalCodeModifier);
            if (item.DischargeCodeModifier.HasValue)
            {
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeCode")).Text = item.DischargeCodeForDisplay;
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeModifier")).Text = GenerateGCodeModifierText(item.DischargeCodeModifier) + " (" + item.DischargeDate.ToShortDateString() + ")";
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trActiveCodeDischarge")).Visible = false;
            }
            var determinedBy = "";
            if (item.DeterminedByTool)
                determinedBy = item.DeterminedByToolDescription.Sanitize();

            if (item.ImportedFromFOTO)
            {
                ((HtmlTableRow)e.Item.FindControl("trImportedFromFOTO")).Visible = true;
            }

            if (item.DeterminedByJudgement)
            {
                if (determinedBy.HasValue())
                    determinedBy += " and";
                determinedBy += " clinical judgement";
            }
            if (determinedBy.HasValue())
                determinedBy += ".";
            if (determinedBy.HasValue())
                ((Label)e.Item.FindControl("lblActiveCategoryDeterminedBy")).Text = determinedBy;
            if (!determinedBy.HasValue())
                ((HtmlTableRow)e.Item.FindControl("trDeterminedBy")).Visible = false;
        }
    }

    protected void rptFLRGCodeActiveCategoriesfromOtherTx_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingFLRGCodeCategory)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblActiveCategoryText")).Text = item.GCodeCategoryText;
            ((Label)e.Item.FindControl("lblActiveCategoryCurrentGCode")).Text = item.CurrentCodeForDisplay;
            ((Label)e.Item.FindControl("lblActiveCategoryCurrentModifier")).Text = GenerateGCodeModifierText(item.CurrentCodeModifier);
            ((Label)e.Item.FindControl("lblActiveCategoryGoalGCode")).Text = item.GoalCodeForDisplay;
            ((Label)e.Item.FindControl("lblActiveCategoryGoalModifier")).Text = GenerateGCodeModifierText(item.GoalCodeModifier);
            if (item.DischargeCodeModifier.HasValue)
            {
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeCode")).Text = item.DischargeCodeForDisplay;
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeModifier")).Text = GenerateGCodeModifierText(item.DischargeCodeModifier) + " (" + item.DischargeDate.ToShortDateString() + ")";
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trActiveCodeDischarge")).Visible = false;
            }
            var determinedBy = "";
            if (item.DeterminedByTool)
                determinedBy = item.DeterminedByToolDescription.Sanitize();

            if (item.DeterminedByJudgement)
            {
                if (determinedBy.HasValue())
                    determinedBy += " and";
                determinedBy += " clinical judgement";
            }
            if (determinedBy.HasValue())
                determinedBy += ".";
            if (determinedBy.HasValue())
                ((Label)e.Item.FindControl("lblActiveCategoryDeterminedBy")).Text = determinedBy;
            if (!determinedBy.HasValue())
                ((HtmlTableRow)e.Item.FindControl("trDeterminedBy")).Visible = false;
        }
    }

    protected void rptFLRGCodeCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingFLRGCodeCategory)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblCompleteCategoryText")).Text = item.GCodeCategoryText;
            ((Label)e.Item.FindControl("lblCompleteCategoryCurrentGCode")).Text = item.CurrentCodeForDisplay;
            ((Label)e.Item.FindControl("lblCompleteCategoryCurrentModifier")).Text = GenerateGCodeModifierText(item.CurrentCodeModifier);
            ((Label)e.Item.FindControl("lblCompleteCategoryGoalGCode")).Text = item.GoalCodeForDisplay;
            ((Label)e.Item.FindControl("lblCompleteCategoryGoalModifier")).Text = GenerateGCodeModifierText(item.GoalCodeModifier);
            ((Label)e.Item.FindControl("lblCompleteCategoryDischargeCode")).Text = item.DischargeCodeForDisplay;
            ((Label)e.Item.FindControl("lblCompleteCategoryDischargeModifier")).Text = GenerateGCodeModifierText(item.DischargeCodeModifier) + " (" + item.DischargeDate.ToShortDateString() + ")";

        }
    }

    private string GenerateGCodeModifierText(int? modifier)
    {
        var retval = "";
        if (modifier.HasValue)
        {
            switch (modifier)
            {
                case 1:
                    retval = "CH: 0%";
                    break;
                case 2:
                    retval = "CI: At least 1% but less than 20%";
                    break;
                case 3:
                    retval = "CJ: At least 20% but less than 40%";
                    break;
                case 4:
                    retval = "CK: At least 40% but less than 60%";
                    break;
                case 5:
                    retval = "CL: At least 60% but less than 80%";
                    break;
                case 6:
                    retval = "CM: At least 80% but less than 100%";
                    break;
                case 7:
                    retval = "CN: 100%";
                    break;
            }
        }

        return retval;
    }

    

    #endregion
}