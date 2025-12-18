using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_PostureDocumentViewer : DocumentViewer<PostureDocument>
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
        lblSittingPosture.Text = Document.SittingPostureText.Sanitize();
        lblStandingPosture.Text = Document.StandingPostureText.Sanitize();
        lblLordosis.Text = Document.LordosisText.Sanitize();
        lblLateralShift.Text = Document.LateralShiftText.Sanitize();
        lblSymptoms.Text = Document.CorrectionSymptomsText.Sanitize();

        if (Document.PosturalDeviationSitting)
            lblChkSitting.Text = "Postural deviations appear unrelated to condition being treated. ";
        lblSittingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PosturalSittingObservations).Sanitize();
        if (Document.PosturalDeviationStanding)
            lblChkStanding.Text = "Postural deviations appear unrelated to condition being treated. ";
        lblStandingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PosturalStandingObservations).Sanitize();
        lblPostureComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PostureComments).Sanitize();
        lblErgonomicComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ErgonomicAssessmentComments).Sanitize();
    }

    private void HideAnswers()
    {
        if (!Document.SittingPosture.HasValue)
            trSitting.Visible = false;
        if (!Document.StandingPosture.HasValue)
            trStanding.Visible = false;
        if (!Document.Lordosis.HasValue)
            trLordosis.Visible = false;
        if (!Document.LateralShift.HasValue)
            trLateral.Visible = false;
        if (!Document.CorrectionSymptoms.HasValue)
            trSymptom.Visible = false;
        spnGeneral.Visible = trSitting.Visible || trStanding.Visible || trLordosis.Visible || trLateral.Visible || trSymptom.Visible;

        if (!Document.PosturalDeviationSitting && !Document.PosturalSittingObservations.HasValue())
            divSitting.Visible = false;
        if (!Document.PosturalDeviationStanding && !Document.PosturalStandingObservations.HasValue())
            divStanding.Visible = false;
        divPosturecomments.Visible = Document.PostureComments.HasValue();
        divErgonomic.Visible = Document.ErgonomicAssessmentComments.HasValue();
    }

    #endregion
}