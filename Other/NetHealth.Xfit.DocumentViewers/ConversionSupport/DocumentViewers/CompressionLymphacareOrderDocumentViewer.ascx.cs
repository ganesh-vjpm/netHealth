using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_CompressionLymphacareOrderDocumentViewer : DocumentViewer<CompressionLymphacareOrderDocument>
    {
        public override void RenderViewer()
        {
            Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/Compression/CompressionMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
        }
    }
