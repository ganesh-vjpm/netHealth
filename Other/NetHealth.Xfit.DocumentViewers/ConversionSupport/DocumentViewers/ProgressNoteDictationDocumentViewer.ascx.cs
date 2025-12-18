using System.Collections.Generic;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_PhysicianDictationDocumentViewer : DocumentViewer<ProgressNoteDictationDocument>, IElectronicSignatureViewer, INotesViewer
{
    #region IElectronicSignatureViewer Members

    public List<ElectronicSignature> Signatures
    {
        get { return new List<ElectronicSignature>(); }
        set { }
    }

    public string ElectronicSignatureViewerHeader { get; set; }
    public bool ShowLicenseNumber { get; set; }
    #endregion

    public override void RenderViewer()
    {
        cgDictation.Title = "Dictated Progress Note";

        BindLabels();
    }

    private void BindLabels()
    {
        lblSubjective.Text = Document.SubjectiveSection;
        lblObjective.Text = Document.ObjectiveSection;
        lblAssessment.Text = Document.AssessmentSection;
        lblPlan.Text = Document.PlanSection;
        lblProcedures.Text = Document.ProcedureSection;
    }

    #region INotesViewer Members

    public void SetNotes(string notes)
    {
        //dont display notes
    }

    #endregion
}
