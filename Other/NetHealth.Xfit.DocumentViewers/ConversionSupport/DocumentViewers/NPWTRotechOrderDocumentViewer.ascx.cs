using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_NPWTRotechOrderDocumentViewer : DocumentViewer<NPWTRotechOrderDocument>
{
    public override void RenderViewer()
    {
        Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/KCI/NPWTRotechOrderDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" +
            Request.QueryString["PDFQueueID"] + "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"]);
    }
}