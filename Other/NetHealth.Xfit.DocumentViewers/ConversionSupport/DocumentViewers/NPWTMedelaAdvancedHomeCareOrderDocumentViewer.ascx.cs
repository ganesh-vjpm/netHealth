using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_NPWTMedelaAdvancedHomeCareOrderDocumentViewer : DocumentViewer<NPWTMedelaAdvancedHomeCareOrderDocument>
{
  public override void RenderViewer()
  {
    Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/Medela/NPWTMedelaOrderDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"] + "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"]);
  }
}
