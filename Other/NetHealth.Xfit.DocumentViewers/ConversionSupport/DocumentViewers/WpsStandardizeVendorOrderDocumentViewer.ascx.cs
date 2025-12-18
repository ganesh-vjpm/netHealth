using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;

namespace WebApplication.DocumentViewers
{
    public partial class WpsStandardizeVendorOrderDocumentViewer : DocumentViewer<WpsStandardizeVendorOrderDocument>
    {
        public override void RenderViewer()
        {
            Response.Redirect(((WoundExpertBasePage)this.Page)
                .ResolveApplicationURL("~/DME/WPSStandardizeFormDocumentViewer.aspx") +
                "?DocumentID=" + Document.DocumentID.EncryptForQueryString() +
                "&VendorID=" + Document.VendorID.EncryptForQueryString() +
                "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
        }
    }
}