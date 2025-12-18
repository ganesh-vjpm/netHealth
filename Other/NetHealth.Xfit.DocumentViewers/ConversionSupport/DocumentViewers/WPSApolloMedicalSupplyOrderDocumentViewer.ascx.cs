using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;

namespace WebApplication.DocumentViewers
{
    public partial class WPSApolloMedicalSupplyOrderDocumentViewer : DocumentViewer<WPSApolloMedicalSupplyOrderDocument>
    {
        public override void RenderViewer()
        {
            Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/DME/WPSMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
        }
    }
}