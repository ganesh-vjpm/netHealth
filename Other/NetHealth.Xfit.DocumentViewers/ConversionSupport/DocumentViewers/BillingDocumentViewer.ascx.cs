using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Legacy.SessionManagement;


public partial class DocumentViewers_BillingDocumentViewer : DocumentViewer<BillingDocument>
{
    bool showMedicalNecessityColumn = true;
    public bool OnlyShowInverventionsAndTotalMinutesUnits { get; set; }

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
        if (!OnlyShowInverventionsAndTotalMinutesUnits)
        {
            rptDiagnoses.DataSource = Document.Diagnoses;
            rptDiagnoses.DataBind();
            if (Document.Diagnoses.Count == 0)
            {
                divDiagnosesBreak.Visible = false;
            }

            lblPQRS128Text.Text = Document.PQRS128Text;
            lblPQRS130Text.Text = Document.PQRS130Text;
            lblPQRS131Text.Text = Document.PQRS131Text;
            lblPQRS154Text.Text = Document.PQRS154Text;
            lblPQRS155Text.Text = Document.PQRS155Text;
            lblPQRS182Text.Text = Document.PQRS182Text;

            var activeCategories =
                Document.FLRGCodeCategories.Where(
                    cat => (cat.ForReferenceOnEditor == null || (cat.ForReferenceOnEditor != null && !cat.ForReferenceOnEditor.Value)) && !cat.CategoryComplete).ToList();
            if (activeCategories.Count == 0)
            {
                rptFLRGCodeActiveCategories.Visible = false;
            }
            else
            {
                rptFLRGCodeActiveCategories.DataSource = activeCategories;
                rptFLRGCodeActiveCategories.DataBind();
            }

            rptFLRGCodeCategories.DataSource =
                Document.FLRGCodeCategories.Where(
                    cat =>
                    (cat.ForReferenceOnEditor == null || (cat.ForReferenceOnEditor != null && !cat.ForReferenceOnEditor.Value)) && cat.CategoryComplete
                    && cat.DischargeDate.ToShortDateString() == Document.Properties.DocumentDate).ToList();
            rptFLRGCodeCategories.DataBind();

            if (Document.FLRGCodeCategories.Count == 0)
            {
                divFLR.Visible = false;
                divFLRCategoriesBreak.Visible = false;
            }
        }

        int timeDifference = Document.IgnoreTimeOffset.HasValue && Document.IgnoreTimeOffset.Value ? 0 : SessionFactory.GetSessionManager().HourDifferenceBetweenPittsburgh;

        if (Document.VisitStartTime.HasValue)
        {
            lblVisitStartTime.Text = Document.VisitStartTime.Value.AddHours(timeDifference).ToShortTimeString();
        }
        else
            lblVisitStartTime.Visible = false;

        if(Document.VisitEndTime.HasValue)
            lblVisitEndTime.Text = Document.VisitEndTime.Value.AddHours(timeDifference).ToShortTimeString();
        else
            lblVisitEndTime.Visible = false;

        if ((lblVisitStartTime.Visible || lblVisitEndTime.Visible) && !string.IsNullOrWhiteSpace(Document.VisitTimeZone))
            lblVisitTimeZone.Text = Document.VisitTimeZone;
        else
            lblVisitTimeZone.Visible = false;

        
        if (Document.VisitStartTime.HasValue && Document.VisitEndTime.HasValue)
        {
            var duration = Document.VisitEndTime.Value - Document.VisitStartTime.Value;
            lblVisitDuration.Text = duration.TotalMinutes.ToString() + " minutes";
        }
        else if (!Document.VisitStartTime.HasValue && !Document.VisitEndTime.HasValue)
        {
            divTimeBreak.Visible = false;
        }

        rptProcedures.DataSource = Document.Interventions.Where(i => i.Minutes.HasValue || i.Units.HasValue);
        rptProcedures.DataBind();

        if (Document.Interventions.Count == 0)
            divProceduresBreak.Visible = false;

        lblTotalTimedMinutes.Text = Document.TotalTimedMinutes.ToString();
        lblTotalTreatmentMinutes.Text = Document.TotalTreatmentMinutes.ToString();
    }

    private void HideAnswers()
    {
        divDiagnosisHeader.Visible = Document.Diagnoses.Any() && !OnlyShowInverventionsAndTotalMinutesUnits;

        hdrFLRCategories.Visible = (rptFLRGCodeActiveCategories.Visible || rptFLRGCodeCategories.Visible) && !OnlyShowInverventionsAndTotalMinutesUnits;
        rptFLRGCodeCategories.Visible = Document.FLRGCodeCategories.Exists(cat => (cat.ForReferenceOnEditor == null || (cat.ForReferenceOnEditor != null && !cat.ForReferenceOnEditor.Value)) && cat.CategoryComplete && cat.DischargeDate.ToShortDateString() == Document.Properties.DocumentDate) && !OnlyShowInverventionsAndTotalMinutesUnits;

        trVisitStartTime.Visible = lblVisitStartTime.Text.HasValue();
        trVisitEndTime.Visible = lblVisitEndTime.Text.HasValue();
        trVisitTimeZone.Visible = lblVisitTimeZone.Text.HasValue();
        trVisitDuration.Visible = lblVisitDuration.Text.HasValue();

        hdrProcedures.Visible = Document.Interventions.Any();
        rptProcedures.Visible = hdrProcedures.Visible;

        tblTimedValues.Visible = hdrProcedures.Visible;

        trPQRS128.Visible = lblPQRS128Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        trPQRS130.Visible = lblPQRS130Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        trPQRS131.Visible = lblPQRS131Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        trPQRS154.Visible = lblPQRS154Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        trPQRS155.Visible = lblPQRS155Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        trPQRS182.Visible = lblPQRS182Text.Text.HasValue() && !OnlyShowInverventionsAndTotalMinutesUnits;
        tblPQRS.Visible = (trPQRS128.Visible ||
                            trPQRS130.Visible ||
                            trPQRS131.Visible ||
                            trPQRS154.Visible ||
                            trPQRS155.Visible ||
                            trPQRS182.Visible) && !OnlyShowInverventionsAndTotalMinutesUnits;

        hdrPQRS.Visible = tblPQRS.Visible;

    }

    protected void rptDiagnoses_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingDiagnosis)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblCode")).Text = item.Code.ToString();
            ((Label)e.Item.FindControl("lblDescription")).Text = item.Description.ToString();
            if (item.OnsetDate != null && item.OnsetDate != DateTime.MinValue)
                ((Label)e.Item.FindControl("lblOnsetDate")).Text = item.OnsetDate.ToShortDateString();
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

    protected void rptProcedures_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingIntervention)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblIntervention")).Text = item.FacilityDescription;
            ((Label)e.Item.FindControl("lblCPT4Code")).Text = item.Cpt4Code;
			((Label)e.Item.FindControl("lblFacilityCPT4Code")).Text = item.FacilityCPT4Code;
            ((Label)e.Item.FindControl("lblTimedProcedure")).Visible = item.IsTimedProcedure;
            ((Label)e.Item.FindControl("lblModifier")).Text = item.Modifier;
            ((Label)e.Item.FindControl("lblMinutes")).Text = item.Minutes.ToString();
            ((Label)e.Item.FindControl("lblUnits")).Text = item.Units.ToString();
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
                ((Label)e.Item.FindControl("lblActiveCategoryCurrentGCode")).Text = item.CurrentCode;
                ((Label)e.Item.FindControl("lblActiveCategoryCurrentGCodeFacilityCode")).Text = item.CurrentCodeFacilityCode;
                ((Label)e.Item.FindControl("lblActiveCategoryCurrentModifier")).Text = GenerateGCodeModifierText(item.CurrentCodeModifier);
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trActiveCodeCurrent")).Visible = false;
            }

            ((Label)e.Item.FindControl("lblActiveCategoryGoalGCode")).Text = item.GoalCode;
			((Label)e.Item.FindControl("lblActiveCategoryGoalGCodeFacilityCode")).Text = item.GoalCodeFacilityCode;
            ((Label)e.Item.FindControl("lblActiveCategoryGoalModifier")).Text = GenerateGCodeModifierText(item.GoalCodeModifier);
            if (item.DischargeCodeModifier.HasValue)
            {
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeCode")).Text = item.DischargeCode;
				((Label)e.Item.FindControl("lblActiveCategoryDischargeCodeFacilityCode")).Text = item.DischargeCodeFacilityCode;
                ((Label)e.Item.FindControl("lblActiveCategoryDischargeModifier")).Text = GenerateGCodeModifierText(item.DischargeCodeModifier) + " (" + item.DischargeDate.ToShortDateString() + ")";
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trActiveCodeDischarge")).Visible = false;
            }
            var determinedBy = "";
            if (item.DeterminedByTool)
                determinedBy = item.DeterminedByToolDescription;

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
        }
    }

    protected void rptFLRGCodeCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (BillingFLRGCodeCategory)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblCompleteCategoryText")).Text = item.GCodeCategoryText;

            if (item.CurrentCodeModifier.HasValue)
            {
                ((Label)e.Item.FindControl("lblCompleteCategoryCurrentGCode")).Text = item.CurrentCode;
                ((Label)e.Item.FindControl("lblCompleteCategoryCurrentGCodeFacilityCode")).Text = item.CurrentCodeFacilityCode;
                ((Label)e.Item.FindControl("lblCompleteCategoryCurrentModifier")).Text = GenerateGCodeModifierText(item.CurrentCodeModifier);
            }
            else
            {
                ((HtmlTableRow)e.Item.FindControl("trCompleteCodeCurrent")).Visible = false;
            }

            ((Label)e.Item.FindControl("lblCompleteCategoryGoalGCode")).Text = item.GoalCode;
			((Label)e.Item.FindControl("lblCompleteCategoryGoalGCodeFacilityCode")).Text = item.GoalCodeFacilityCode;
            ((Label)e.Item.FindControl("lblCompleteCategoryGoalModifier")).Text = GenerateGCodeModifierText(item.GoalCodeModifier);
            ((Label)e.Item.FindControl("lblCompleteCategoryDischargeCode")).Text = item.DischargeCode;
			((Label)e.Item.FindControl("lblCompleteCategoryDischargeCodeFacilityCode")).Text = item.DischargeCodeFacilityCode;
            ((Label)e.Item.FindControl("lblCompleteCategoryDischargeModifier")).Text = GenerateGCodeModifierText(item.DischargeCodeModifier) + " (" + item.DischargeDate.ToShortDateString() + ")";
        }
    }
}