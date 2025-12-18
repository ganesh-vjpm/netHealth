using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;


public partial class DocumentViewers_NPWTSmithNephewOrderDocumentViewer : DocumentViewer<NPWTSmithNephewOrderDocument>
{
    public override void RenderViewer()
    {
        Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/KCI/NPWTSmithNephewOrderDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + 
            Request.QueryString["PDFQueueID"] + "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"]);
    }
}
