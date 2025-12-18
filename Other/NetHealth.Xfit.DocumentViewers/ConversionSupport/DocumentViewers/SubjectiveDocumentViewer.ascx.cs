using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using NetHealth.WoundExpert.Common;
using System.Linq;
using WebUtils = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;

public partial class DocumentViewers_SubjectiveDocumentViewer : DocumentViewer<SubjectiveDocument>
{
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
        lblNatureOfComplaint.Text = Formatting.ReplaceLineBreaksForHTML(Document.NatureOfComplaint).Sanitize();
        lblObservations.Text = Formatting.ReplaceLineBreaksForHTML(Document.Observations).Sanitize();
        lblBehaviorComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.BehaviorComments).Sanitize();
        lblPainLevel.Text =  WebUtils.GetPainValue(Document.PainLevelIn);
        lblMoodAffect.Text = string.Join(", ", Document.BehaviorMoodAffect.Select(f => f.Text.Sanitize()).ToList());
        lblReceptiveness.Text = string.Join(", ", Document.BehaviorReceptivenessToTreatment.Select(f => f.Text.Sanitize()).ToList());
        lblActivityLevel.Text = string.Join(", ", Document.BehaviorActivityLevel.Select(f => f.Text.Sanitize()).ToList());
    }

    private void HideAnswers()
    {
        divNatureOfComplaint.Visible = Document.NatureOfComplaint.HasValue();
        divObservations.Visible = Document.Observations.HasValue();
        divBehaviorComments.Visible = Document.BehaviorComments.HasValue();
        divPainLevel.Visible = Document.PainLevelIn.HasValue;
        divMoodAffect.Visible = Document.BehaviorMoodAffect.Any();
        divReceptiveness.Visible = Document.BehaviorReceptivenessToTreatment.Any();
        divActivityLevel.Visible = Document.BehaviorActivityLevel.Any();
        divBehavior.Visible = divMoodAffect.Visible || divReceptiveness.Visible || divActivityLevel.Visible || divBehaviorComments.Visible;
    }

    #endregion
}