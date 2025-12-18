using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_WPSPeaceOfMindSupplyCoOrderDocumentViewer : DocumentViewer<WPSPeaceOfMindSupplyCoOrderDocument>
{
    public override void RenderViewer()
    {
        Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/DME/WPSMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
    }
}