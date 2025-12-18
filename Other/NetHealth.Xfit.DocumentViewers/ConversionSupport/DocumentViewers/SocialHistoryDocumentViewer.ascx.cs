using System;
using System.Collections.Generic;
using System.Web.UI;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Common;
using FacilitySettings = NetHealth.AccessControl.FacilitySettings;

public partial class DocumentViewers_SocialHistoryDocumentViewer : DocumentViewer<SocialHistoryDocument>
{
    private List<Medication> _patientMeds = new List<Medication>();
    protected IMedicationsViewer medicationsViewer = null;

    protected override void OnLoad(EventArgs e)
    {
        if (Document.DocumentID.HasValue && Document.UnableToObtainSmokingStatus)
        {
            Document.SmokingStatus = 1;
            Document.SmokingStatusValue = "Unable to Obtain Smoking Status due to Medical Reason(s)";
        }
        base.OnLoad(e);
    }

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
        SocialHistoryDocument patientRecord = Document;
        SetPQRSMeasure47Questions(patientRecord);
        BuildDepressionScreeningSection(patientRecord);
        BuildHrsnScreeningSection(patientRecord);

        if (Document.InformationObtainedFrom.HasValue())
        {
            lblInformationObtained.Text = Document.InformationObtainedFrom;
            if (Document.UnableToObtainDetail.HasValue())
                lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
        }
        else if (Document.InformationObtainedFromPatient || Document.InformationObtainedFromCareGiver || Document.InformationObtainedFromChart || Document.UnableToObtainInformation)
        {
            if (Document.UnableToObtainInformation)
            {
                lblInformationObtained.Text = "Unable To Obtain";
                if (Document.UnableToObtainDetail.HasValue())
                    lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
            }
            else
            {
                if (Document.InformationObtainedFromPatient && Document.InformationObtainedFromCareGiver && Document.InformationObtainedFromChart)
                    lblInformationObtained.Text = "Patient, caregiver and chart";
                else
                {
                    if (Document.InformationObtainedFromPatient)
                        lblInformationObtained.Text = "Patient";
                    if (Document.InformationObtainedFromCareGiver)
                    {
                        if (Document.InformationObtainedFromPatient && lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", caregiver";
                        else
                            lblInformationObtained.Text = "Caregiver";
                    }
                    if (Document.InformationObtainedFromChart)
                    {
                        if (lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", chart";
                        else
                            lblInformationObtained.Text = "Chart";
                    }
                }
            }
        }
        else
            cgInfoObtained.Visible = false;

        if (patientRecord.SocialHistoryItems.Count > 0 || patientRecord.SmokingStatus.HasValue)
            BuildPastSocialHistorySection(patientRecord);
        else
            cgPastFamilyHistory.Visible = false;

    }

    #region Methods

    protected void SetPQRSMeasure47Questions(SocialHistoryDocument document)
    {
        if (DocumentSettings.HasSetting("PQRSMeasure47"))
        {
            if (document.PQRSMeasure47UnableToDiscussPlan == true)
            {
                divUnableToDiscuss.Visible = true;
                lblUnableToDiscussPlanAnswer.Text = document.PQRSMeasure47UnableToDiscussPlanAnswer;
            }
            else if (document.PQRSMeasure47PlanDiscussed == true)
            {
                divPlanDiscussed.Visible = true;
                lblDiscussPlanAnswer.Text = document.PQRSMeasure47PlanDiscussedAnswer;
            }
        }
    }

    protected void BuildDepressionScreeningSection(SocialHistoryDocument document)
    {
        if (document.Version >= 1 && DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS))
        {
            if(document.UnableToObtainDepressionScreening)
            {
                cgDepressionScreening.Visible = true;
                if (document.UnableToObtainDepressionScreeningReason.HasValue())
                {
                    lblDepressionUnableToObtain.Text = "Unable to Obtain - " + document.UnableToObtainDepressionScreeningReason;
                }
                else
                {
                    lblDepressionUnableToObtain.Text = "Unable to Obtain";
                }
                trHomeCare.Visible = false;
                trDepressionScreeningTool.Visible = false;
                trDateOfScreening.Visible = false;
                trDepressionDiagnosis.Visible = false;
                trFollowUpPlan.Visible = false;
            }
            else
            {
                var showHeader = false;
                trUnableToObtainDepressionScreening.Visible = false;
                if (document.HomeCare)
                {
                    tdHomeCareYes.Visible = true;
                    showHeader = true;
                }
                else
                {
                    trHomeCare.Visible = false;
                }
                if (document.DepressionScreeningTool.HasValue())
                {
                    lblDepressionScreeningTool.Text = document.DepressionScreeningTool;
                    showHeader = true;
                }
                else
                {
                    trDepressionScreeningTool.Visible = false;
                }
                if (document.DateOfScreening.HasValue)
                {
                    lblDateOfScreening.Text = Formatting.NullableDateTimeToString(document.DateOfScreening);
                    showHeader = true;
                }
                else
                {
                    trDateOfScreening.Visible = false;
                }
                if(!document.DepressionDiagnosis.HasValue)
                {
                    trDepressionDiagnosis.Visible = false;
                }
                else
                {
                    lblDepressionDiagnosis.Text = document.DepressionDiagnosis.Value == 1 ?
                        "Patient is positive for depression" : "Patient is negative for depression, no follow-up is required";
                    showHeader = true;
                }
                if (document.DepressionFollowUpPlan.HasValue())
                {
                    lblFollowUpPlan.Text = document.DepressionFollowUpPlan;
                    showHeader = true;
                }
                else
                {
                    trFollowUpPlan.Visible = false;
                }

                cgDepressionScreening.Visible = showHeader;
            }

        }
    }

    protected void BuildHrsnScreeningSection(SocialHistoryDocument document)
    {
        if (document.Version >= 1 && DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS))
        {
            if (document.UnableToObtainHrsnStatus.HasValue && document.UnableToObtainHrsnStatus.Value)
            {
                cgHrsnScreening.Visible = true;
                if (document.UnableToObtainHrsnScreeningReason.HasValue())
                {
                    lblUnableToObtainHrsnScreeningReason.Text = "Unable to Obtain - " + document.UnableToObtainHrsnScreeningReason;
                }
                else
                {
                    lblUnableToObtainHrsnScreeningReason.Text = "Unable to Obtain";
                }

                trHrsnScreeningTool.Visible = false;
                trHrsnDateOfScreening.Visible = false;
                trHrsnPatientDiagnosis.Visible = false;
                trHrsnFollowUpPlan.Visible = false;
                trHrsnFollowUpDate.Visible = false;
            }
            else
            {
                var showHeader = false;
                trUnableToObtainHrsnScreening.Visible = false;

                if (document.HrsnScreeningTool.HasValue())
                {
                    lblHrsnScreeningTool.Text = document.HrsnScreeningTool;
                    showHeader = true;
                }
                else
                {
                    lblHrsnScreeningTool.Visible = false;
                }
                if (document.HrsnScreenDate.HasValue)
                {
                    lblHrsnScreenDate.Text = Formatting.NullableDateTimeToString(document.HrsnScreenDate);
                    showHeader = true;
                }
                else
                {
                    trHrsnDateOfScreening.Visible = false;
                }
                if (!document.HrsnPatientDiagnosis.HasValue)
                {
                    trHrsnPatientDiagnosis.Visible = false;
                }
                else
                {
                    lblHrsnPatientDiagnosis.Text = document.HrsnPatientDiagnosis.Value == 1 ?
                        "Patient is positive for health-related social need" : "Patient is negative for health-related social need, no follow-up required";
                    showHeader = true;
                }
                if (document.HrsnFollowUpPlan.HasValue())
                {
                    lblHrsnFollowUpPlan.Text = document.HrsnFollowUpPlan;
                    showHeader = true;
                }
                else
                {
                    trHrsnFollowUpPlan.Visible = false;
                }
                if (document.HrsnFollowUpDate.HasValue)
                {
                    lblHrsnFollowUpDate.Text = Formatting.NullableDateTimeToString(document.HrsnFollowUpDate);
                    showHeader = true;
                }
                else
                {
                    trHrsnFollowUpDate.Visible = false;
                }

                cgHrsnScreening.Visible = showHeader;
            }
        }
    }

    protected void BuildPastSocialHistorySection(SocialHistoryDocument record)
    {
        StringBuilder sbFamSoc = new StringBuilder();

        //smoking status
        if (record.SmokingStatus.HasValue)
        {
            sbFamSoc.Append(record.SmokingStatusValue);

            if (!String.IsNullOrEmpty(record.SmokingStatusText))
                sbFamSoc.Append(" - " + record.SmokingStatusText);

            sbFamSoc.Append(", ");
        }

        foreach (FamilySocialHistoryDirectiveItem facSocItem in record.SocialHistoryItems)
        {
            if (facSocItem.ItemType == FamilySocialHistoryItemTypes.SocialHistoryItem)
            {
                sbFamSoc.Append(facSocItem.ItemTypeName);

                if (!String.IsNullOrEmpty(facSocItem.Answer))
                    sbFamSoc.Append(" - " + facSocItem.Answer);

                sbFamSoc.Append(", ");
            }
        }

        sbFamSoc.Remove(sbFamSoc.Length - 2, 2);

        tdMainPastFamilyHistory.Controls.Add(new LiteralControl(sbFamSoc.ToString()));
    }

    #endregion
}
