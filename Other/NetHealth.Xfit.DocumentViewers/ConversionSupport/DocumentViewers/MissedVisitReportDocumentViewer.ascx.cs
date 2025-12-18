using System;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;

public partial class DocumentViewers_MissedVisitReportDocumentViewer : DocumentViewer<MissedVisitReportDocument>
{
    public override bool ShowLicenseNumber => true;

    public override void RenderViewer()
    {
       
        BindLabels();
        HideAnswers();
    }

    private void BindLabels()
    {
        rptDiagnoses.DataSource = Document.Diagnoses;
        rptDiagnoses.DataBind();

        lblReasonForTreatment.Text = Document.ReasonForTreatment;
        lblCancelledReason.Text = Document.ReasonCancelledOther.HasValue()
            ? Formatting.ReplaceLineBreaksForHTML(Document.ReasonCancelledOther).Sanitize()
            : Document.ReasonCancelledValue;
        lblCancelledPlan.Text = Document.CancelledPlanValue;
        lblCancelledComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.CancelledComment).Sanitize();
    }

    private void HideAnswers()
    {
        divDiagnosis.Visible = Document.Diagnoses.Count > 0;
        divReasonForTreatment.Visible = lblReasonForTreatment.Text.HasValue();
        divMissedVisitDocumentation.Visible = lblCancelledReason.Text.HasValue() || lblCancelledPlan.Text.HasValue() || lblCancelledComment.Text.HasValue();
        divCancelledReason.Visible = lblCancelledReason.Text.HasValue();
        divCancelledPlan.Visible = lblCancelledPlan.Text.HasValue();
        divCancelledComment.Visible = lblCancelledComment.Text.HasValue();
    }

    protected void rptDiagnoses_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

        var item = (DiagnosisTO) e.Item.DataItem;

        ((Label) e.Item.FindControl("lblDiagnosisCode")).Text = item.Code;
        ((Label) e.Item.FindControl("lblDiagnosisDescription")).Text = item.Description;

        if (item.OnsetDate.HasValue && item.OnsetDate != DateTime.MinValue)
        {
            ((Label)e.Item.FindControl("lblDiagnosisOnsetDate")).Text = item.OnsetDate.ToShortDateString();            
        }
    }
}
