using System;
using System.Collections.Generic;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_BurnTreatmentNotesDocumentViewer : DocumentViewer<BurnTreatmentNotesDocument>, INotesViewer, ICustomQuestionsViewer
{
  #region Overrides

  public override void RenderViewer()
  {
    ucBurnTreatmentNotes.TreatmentNoteDocumentInstance = Document;
  }

  #endregion

  #region INotesViewer Members

  public void SetNotes(string notes)
  {
        //doesn't need to do anything with notes
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
    //do nothing treatment notes control takes care of it
  }

  #endregion
}
