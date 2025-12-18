using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;

namespace WebApplication.DocumentViewers
{
    public partial class SkinSubstituteOrganogenesisIVDocumentViewer : DocumentViewer<SkinSubstituteOrganogenesisIVDocument>
    {
        public override void RenderViewer()
        {
            Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/SkinSubstitute/SkinSubstituteIVMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
        }
    }
}