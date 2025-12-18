using NetHealth.AccessControl;
using NetHealth.AccessControl.Interfaces;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using StructureMap.Attributes;
using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WebUtilities = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;

public partial class DocumentViewers_BarriersToGoalsDocumentViewer : DocumentViewer<BarriersToGoalsDocument>
{
    private int count = 1;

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
        // SLP tx Cycle
        System.Collections.Generic.List<Barrier> functionalProblemsImpairments = new System.Collections.Generic.List<Barrier>();

        Document.FunctionalProblems.Where(f => f.Print.HasValue && f.Print.Value).ToList().ForEach(fp =>
        {
            functionalProblemsImpairments.Add(fp);
        });
        Document.Impairments.Where(i => i.Print.HasValue && i.Print.Value).ToList().ForEach(im =>
        {
            functionalProblemsImpairments.Add(im);
        });

        Document.BarriersToIndependence.Where(q => q.Print.HasValue && q.Print.Value).ToList().ForEach(bi =>
        {
            functionalProblemsImpairments.Add(bi);
        });

        if (functionalProblemsImpairments.Any())
        {
            rptFunctionalProblemsImpairments.DataSource = functionalProblemsImpairments;
            rptFunctionalProblemsImpairments.DataBind();
        }

        rptOutcomeInfluencingFactors.DataSource = Document.OutcomeInfluencingFactors.Where(o => o.Print.HasValue && o.Print.Value).ToList();
        rptOutcomeInfluencingFactors.DataBind();

        rptStrengthPositiveExpectations.DataSource = Document.StrengthPositiveExpectations.Where(s => s.Print.HasValue && s.Print.Value).ToList();
        rptStrengthPositiveExpectations.DataBind();

        count = 1;

        rptPatientCaregiverGoals.DataSource = Document.PatientCaregiverGoals;
        rptPatientCaregiverGoals.DataBind();

        count = 1;

        rptClinicianLongTermGoals.DataSource = Document.ClinicianLongTermGoals;
        rptClinicianLongTermGoals.DataBind();

        count = 1;

        rptClinicianShortTermGoals.DataSource = Document.ClinicianShortTermGoals;
        rptClinicianShortTermGoals.DataBind();

        count = 1;

        rptCompletedPatientCaregiverGoals.DataSource = Document.CompletedPatientCaregiverGoals;
        rptCompletedPatientCaregiverGoals.DataBind();

        count = 1;

        rptCompletedClinicianLongTermGoals.DataSource = Document.CompletedClinicianLongTermGoals;
        rptCompletedClinicianLongTermGoals.DataBind();

        count = 1;

        rptCompletedClinicianShortTermGoals.DataSource = Document.CompletedClinicianShortTermGoals;
        rptCompletedClinicianShortTermGoals.DataBind();

        count = 1;

        rptArchivedPatientCaregiverGoals.DataSource = Document.ArchivedPatientCaregiverGoals;
        rptArchivedPatientCaregiverGoals.DataBind();

        count = 1;

        rptArchivedClinicianLongTermGoals.DataSource = Document.ArchivedClinicianLongTermGoals;
        rptArchivedClinicianLongTermGoals.DataBind();

        count = 1;

        rptArchivedClinicianShortTermGoals.DataSource = Document.ArchivedClinicianShortTermGoals;
        rptArchivedClinicianShortTermGoals.DataBind();

        lblGoalComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.GoalComments).Sanitize();
    }

    private void HideAnswers()
    {

        if (!Document.FunctionalProblems.Any(fp => fp.Print.HasValue && fp.Print.Value)
            && !Document.Impairments.Any(i => i.Print.HasValue && i.Print.Value)
            && !Document.BarriersToIndependence.Any(i => i.Print.HasValue && i.Print.Value)
            )
        {
            tdFpi.Visible = false;
            tdFunctionalProblemsImpairments.Visible = false;
        }

        if (!Document.OutcomeInfluencingFactors.Any(o => o.Print.HasValue && o.Print.Value))
        {
            tdOutcome.Visible = false;
            tdOutcomeInfluencingFactors.Visible = false;
        }

        if (!Document.StrengthPositiveExpectations.Any(s => s.Print.HasValue && s.Print.Value))
        {
            tdPos.Visible = false;
            tdStrengthPositiveExpectations.Visible = false;
        }

        if (!Document.PatientCaregiverGoals.Any(g => (g.Print.HasValue && g.Print.Value) ||
                                                (g.IsGoalModified.HasValue && g.IsGoalModified.Value && g.PrintUnmodified.HasValue && g.PrintUnmodified.Value)))
        {
            spnPatientCaregiverGoals.Visible = false;
            divPatientCaregiverGoals.Visible = false;
        }
        if (!Document.ClinicianLongTermGoals.Any(g => (g.Print.HasValue && g.Print.Value) ||
                                                (g.IsGoalModified.HasValue && g.IsGoalModified.Value && g.PrintUnmodified.HasValue && g.PrintUnmodified.Value)))
        {
            divClinicianLongTermGoals.Visible = false;
        }
        if (!Document.ClinicianShortTermGoals.Any(g => (g.Print.HasValue && g.Print.Value) ||
                                                (g.IsGoalModified.HasValue && g.IsGoalModified.Value && g.PrintUnmodified.HasValue && g.PrintUnmodified.Value)))
        {
            divClinicianShortTermGoals.Visible = false;
        }
        if (!Document.ClinicianLongTermGoals.Any(g => (g.Print.HasValue && g.Print.Value) ||
                                                (g.IsGoalModified.HasValue && g.IsGoalModified.Value && g.PrintUnmodified.HasValue && g.PrintUnmodified.Value)) &&
            !Document.ClinicianShortTermGoals.Any(g => (g.Print.HasValue && g.Print.Value) ||
                                                (g.IsGoalModified.HasValue && g.IsGoalModified.Value && g.PrintUnmodified.HasValue && g.PrintUnmodified.Value)))
        {
            spnClinicianEstablishedGoals.Visible = false;
        }

        if (!Document.CompletedPatientCaregiverGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            spnCompletedPatientCaregiverGoals.Visible = false;
            divCompletedPatientCaregiverGoals.Visible = false;
        }
        if (!Document.CompletedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            divCompletedClinicianLongTermGoals.Visible = false;
        }
        if (!Document.CompletedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            divCompletedClinicianShortTermGoals.Visible = false;
        }
        if (!Document.CompletedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value) &&
            !Document.CompletedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            spnCompletedClinicianEstablishedGoals.Visible = false;
        }
        if (!Document.CompletedPatientCaregiverGoals.Any(g => g.Print.HasValue && g.Print.Value) &&
            !Document.CompletedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value) &&
            !Document.CompletedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            hdrCompletedGoals.Visible = false;
        }

        if (!Document.ArchivedPatientCaregiverGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            spnArchivedPatientCaregiverGoals.Visible = false;
            divArchivedPatientCaregiverGoals.Visible = false;
        }
        if (!Document.ArchivedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            divArchivedClinicianLongTermGoals.Visible = false;
        }
        if (!Document.ArchivedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            divArchivedClinicianShortTermGoals.Visible = false;
        }
        if (!Document.ArchivedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value) && !Document.ArchivedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            spnArchivedClinicianEstablishedGoals.Visible = false;
        }
        if (!Document.ArchivedPatientCaregiverGoals.Any(g => g.Print.HasValue && g.Print.Value) && !Document.ArchivedClinicianLongTermGoals.Any(g => g.Print.HasValue && g.Print.Value) && !Document.ArchivedClinicianShortTermGoals.Any(g => g.Print.HasValue && g.Print.Value))
        {
            hdrArchivedGoals.Visible = false;
        }


        if (!Document.GoalComments.HasValue())
            divGoalComments.Visible = false;
    }


    private void SetGoalDescription(RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (GoalsContent)e.Item.DataItem;

            if ((item.IsGoalModified.HasValue && item.IsGoalModified.Value && item.PrintUnmodified.HasValue && item.PrintUnmodified.Value)
                || (item.GoalDescription.HasValue() && item.Print.HasValue && item.Print.Value))
            {
                var lblCount = ((Label)e.Item.FindControl("lblCount"));
                if (lblCount != null)
                {
                    if (Document.Version >= 3)
                    {
                        lblCount.Text = item.GoalNumber + ".";
                        lblCount.Style["white-space"] = "nowrap";
                    }
                    else
                    {
                        lblCount.Text = count.ToString() + ".";
                    }
                }
                count++;

                if (item.IsGoalModified.HasValue && item.IsGoalModified.Value && item.PrintUnmodified.HasValue && item.PrintUnmodified.Value)
                {
                    var description = new StringBuilder();
                    description.Append(
                        GetWillText(
                            item.UnmodifiedPatientWill.HasValue && item.UnmodifiedPatientWill.Value,
                            item.UnmodifiedCaregiverWill.HasValue && item.UnmodifiedCaregiverWill.Value,
                            item.UnmodifiedClinicianWill.HasValue && item.UnmodifiedClinicianWill.Value));
                    description.Append(Document.Version >= 3
                        ? FormatGoalDescription(item.UnmodifiedName)
                        : item.UnmodifiedName.TrimEnd('.').Sanitize()
                    );

                    if (item.UnmodifiedGoalDate.HasValue && item.UnmodifiedGoalDate.Value != DateTime.MinValue)
                    {
                        description.Append(" by " + item.UnmodifiedGoalDate.ToShortDateString() + " - Modified");
                    }

                    var lblUnmodifiedGoalDescription = ((Label)e.Item.FindControl("lblUnmodifiedGoalDescription"));
                    if (lblUnmodifiedGoalDescription != null) lblUnmodifiedGoalDescription.Text = description.ToString() + ".";

                }

                if (item.GoalDescription.HasValue() && item.Print.HasValue && item.Print.Value)
                {
                    var description = new StringBuilder();

                    description.Append(GetWillText(item.PatientWill, item.CaregiverWill, item.ClinicianWill));
                    description.Append(Document.Version >= 2
                        ? FormatGoalDescription(item.GoalDescription)
                        : Formatting.ReplaceLineBreaksForHTML(item.GoalDescription.TrimEnd('.')).Sanitize()
                    );

                    if (item.GoalDate.HasValue && item.GoalDate != DateTime.MinValue)
                    {
                        description.Append(" by " + item.GoalDate.ToShortDateString());
                    }

                    if (item.IsGoalModified.HasValue && item.IsGoalModified.Value && item.PrintUnmodified.HasValue && item.PrintUnmodified.Value) description.Append(" - Revised");

                    if (!string.IsNullOrEmpty(description.ToString())) ((Label)e.Item.FindControl("lblGoalDescription")).Text = description.ToString() + ".";

                    if (item.GoalComment.HasValue()) ((Label)e.Item.FindControl("lblGoalComment")).Text = item.GoalComment.Sanitize();
                    else ((HtmlTableRow)e.Item.FindControl("trGoalComment")).Visible = false;

                    var statusDescription = item.StatusDate == DateTime.MinValue ? "" : " (" + item.StatusDate.ToShortDateString() + ")";
                    ((Label)e.Item.FindControl("lblGoalStatus")).Text = item.MetStatus + statusDescription;
                }
            }
            else
            {
                e.Item.Visible = false;
            }


        }
    }

    private string GetWillText(bool patientWill, bool caregiverWill, bool clinicianWill)
    {
        if (caregiverWill && clinicianWill && patientWill) return "Patient, caregiver and clinician ";
        if (caregiverWill && clinicianWill) return "Caregiver and clinician ";
        if (caregiverWill && patientWill) return "Patient and caregiver ";
        if (clinicianWill && patientWill) return "Patient and clinician ";
        if (patientWill) return "Patient ";
        if (caregiverWill) return "Caregiver ";
        if (clinicianWill) return "Clinician ";

        return "";
    }

    private string FormatGoalDescription(string goalDescription)
    {
        goalDescription = Formatting.ReplaceLineBreaksForHTML(goalDescription.TrimEnd('.')).Sanitize();

        goalDescription = WebUtilities.SetFirstLetterToLower(goalDescription);
        if (goalDescription.StartsWith("will "))
        {
            return goalDescription;
        }
        return "will " + goalDescription;
    }

    protected void rptBarriers_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Barrier)e.Item.DataItem;

            if (item.BarrierDescription.HasValue())
            {
                ((Label)e.Item.FindControl("lblBarrierDescription")).Text = Formatting.ReplaceLineBreaksForHTML(item.BarrierDescription).Sanitize() + ".";

                if (item.BarrierComment.HasValue())
                    ((Label)e.Item.FindControl("lblBarrierComment")).Text = item.BarrierComment.Sanitize();
                else
                    ((HtmlTableRow)e.Item.FindControl("trBarrierComment")).Visible = false;

                ((Label)e.Item.FindControl("lblCount")).Text = count.ToString();
                count++;
            }
        }
    }

    protected void rptFunctionalProblemsImpairments_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Barrier)e.Item.DataItem;

            if (item.BarrierDescription.HasValue())
            {
                ((Label)e.Item.FindControl("lblFunctionalProblemsImpairments")).Text = Formatting.ReplaceLineBreaksForHTML(item.BarrierDescription).Sanitize() + ".";

                if (item.BarrierComment.HasValue())
                    ((Label)e.Item.FindControl("lblFunctionalProblemsImpairmentsComment")).Text = "(" + item.BarrierComment.Sanitize() + ")";
            }
            else
                ((HtmlTableRow)e.Item.FindControl("trFunctionalProblemsImpairments")).Visible = false;
        }
    }

    protected void rptOutcomeInfluencingFactors_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Barrier)e.Item.DataItem;

            if (item.BarrierDescription.HasValue())
            {
                ((Label)e.Item.FindControl("lblOutcomeInfluencingFactors")).Text = Formatting.ReplaceLineBreaksForHTML(item.BarrierDescription).Sanitize() + ".";

                if (item.BarrierComment.HasValue())
                    ((Label)e.Item.FindControl("lblOutcomeInfluencingFactorsComment")).Text = "(" + item.BarrierComment.Sanitize() + ")";
            }
            else
                ((HtmlTableRow)e.Item.FindControl("trOutcomeInfluencingFactors")).Visible = false;
        }
    }

    protected void rptStrengthPositiveExpectations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Barrier)e.Item.DataItem;

            if (item.BarrierDescription.HasValue())
            {
                ((Label)e.Item.FindControl("lblStrengthPositiveExpectations")).Text = Formatting.ReplaceLineBreaksForHTML(item.BarrierDescription).Sanitize() + ".";

                if (item.BarrierComment.HasValue())
                    ((Label)e.Item.FindControl("lblStrengthPositiveExpectationsComment")).Text = "(" + item.BarrierComment.Sanitize() + ")";
            }
            else
                ((HtmlTableRow)e.Item.FindControl("trStrengthPositiveExpectations")).Visible = false;
        }
    }

    protected void rptPatientCaregiverGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptClinicianLongTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptClinicianShortTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptCompletedPatientCaregiverGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptCompletedClinicianLongTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptCompletedClinicianShortTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptArchivedPatientCaregiverGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptArchivedClinicianLongTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    protected void rptArchivedClinicianShortTermGoals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        SetGoalDescription(e);
    }

    #endregion
}