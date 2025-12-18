using System;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using System.Collections.Generic;

public partial class DocumentViewers_StomaTreatmentNotesDocumentViewer : DocumentViewer<StomaTreatmentNotesDocument>, INotesViewer, ICustomQuestionsViewer
{
  #region Overrides

  public override void RenderViewer()
  {
    ucStomaTreatmentNotes.TreatmentNoteDocumentInstance = Document;
  }

  #endregion

  #region INotesViewer Members

  void INotesViewer.SetNotes(string notes)
  {
      //do nothing treatment notes control takes care of it.
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
      //do nothing treatment notes control takes care of it
  }

  #endregion
}
