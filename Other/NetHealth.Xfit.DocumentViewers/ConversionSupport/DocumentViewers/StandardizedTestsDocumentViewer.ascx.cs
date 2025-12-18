using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;


public partial class DocumentViewers_StandardizedTestsDocumentViewer : DocumentViewer<StandardizedTestsDocument>
{
  #region Overrides

  public override void RenderViewer()
  {
      standardizedTestsViewer.BindLabels(Document.Tests);
  }

  #endregion

}
