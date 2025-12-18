using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;

namespace WebApplication.DocumentViewers
{
    public partial class AdvancedLabVendorOrderDocumentViewer : DocumentViewer<AdvancedLabVendorOrderDocument>
    {
        #region Overrides

        public override void RenderViewer()
        {
            Response.Redirect(((WoundExpertBasePage)this.Page)
                   .ResolveApplicationURL("~/AdvancedLab/AdvancedLabDocumentViewer.aspx") +
                   "?DocumentID=" + Document.DocumentID.EncryptForQueryString() +
                   "&VendorID=" + Document.VendorID.EncryptForQueryString() +
                   "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);

        }

        #endregion
    }
}