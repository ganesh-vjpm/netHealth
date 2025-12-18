using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.BasePages;

public partial class DocumentViewers_AdvancedDirectivesDocumentViewer : DocumentViewer<AdvancedDirectivesDocument>
{

    protected override void OnLoad(EventArgs e)
    {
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
        AdvancedDirectivesDocument patientRecord = Document;

        SetPQRSMeasure47Questions(patientRecord);

        if (patientRecord.AdvancedDirectiveItems.Count > 0)
            BuildPastFamilyAndSocialHistorySection(patientRecord);
        else
            cgPastFamilyHistory.Visible = false;

    }

    #region Methods

    protected void SetPQRSMeasure47Questions(AdvancedDirectivesDocument document)
    {
        if (DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.MU_REPORTS))
        {
            if (document.PQRSMeasure47UnableToDiscussPlan)
            {
                divUnableToDiscuss.Visible = true;
                lblUnableToDiscussPlanAnswer.Text = document.PQRSMeasure47UnableToDiscussPlanAnswer;
            }
            if (!string.IsNullOrWhiteSpace(document.PQRSMeasure47PlanDiscussedAnswer))
            {
                divPlanDiscussedWith.Visible = true;
                lblDiscussPlanWithAnswer.Text = document.PQRSMeasure47PlanDiscussedAnswer;
            }
            if(document.PQRSMeasure47PlanDiscussed.HasValue)
            {
                divPlanDiscussed.Visible = true;
                lblDiscussPlanAnswer.Text = document.PQRSMeasure47PlanDiscussed.Value ? "Yes" : "No";
            }
            if (!string.IsNullOrWhiteSpace(document.SurrogateName))
            {
                divSurrogateDecisionMaker.Visible = true;
                lblSurrogateDecisionMaker.Text = document.SurrogateName.Sanitize();
            }
            if (!string.IsNullOrWhiteSpace(document.AdvancedCarePlanDeclined))
            {
                divAdvancedCarePlanDeclined.Visible = true;
                lblAdvancedCarePlanDeclined.Text = document.AdvancedCarePlanDeclined;
            }
        }
    }

    protected void BuildPastFamilyAndSocialHistorySection(AdvancedDirectivesDocument record)
    {
        StringBuilder sbFamSoc = new StringBuilder();

        foreach (FamilySocialHistoryDirectiveItem facSocItem in record.AdvancedDirectiveItems)
        {
            sbFamSoc.Append(facSocItem.ItemTypeName);

            if (!String.IsNullOrEmpty(facSocItem.Answer))
                sbFamSoc.Append(" - " + facSocItem.Answer);

            sbFamSoc.Append(", ");
        }

        sbFamSoc.Remove(sbFamSoc.Length - 2, 2);

        tdMainPastFamilyHistory.Controls.Add(new LiteralControl(sbFamSoc.ToString()));
    }

    #endregion

}