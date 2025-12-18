using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Settings;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_WoundTreatmentNotesDocumentViewer : DocumentViewer<WoundTreatmentNotesDocument>, INotesViewer, ICustomQuestionsViewer
{
  #region Overrides

  public override void RenderViewer()
  {
    ucTreatmentNotes.TreatmentNoteDocumentInstance = Document;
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
