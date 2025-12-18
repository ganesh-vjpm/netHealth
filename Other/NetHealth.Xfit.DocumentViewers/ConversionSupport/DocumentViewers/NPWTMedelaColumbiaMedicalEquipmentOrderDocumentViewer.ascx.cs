using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Documents;

public partial class DocumentViewers_NPWTMedeleColumbiaMedicalEquipmentDocumentViewer : DocumentViewer<NPWTMedelaColumbiaMedicalEquipmentOrderDocument>
{
  public override void RenderViewer()
  {
      Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/Medela/NPWTMedelaOrderDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
  }
}
