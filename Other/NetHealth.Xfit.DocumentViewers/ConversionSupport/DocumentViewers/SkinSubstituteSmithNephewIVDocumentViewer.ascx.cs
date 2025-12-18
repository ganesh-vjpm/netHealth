using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;

namespace WebApplication.DocumentViewers
{
    public partial class SkinSubstituteSmithNephewIVDocumentViewer : DocumentViewer<SkinSubstituteSmithNephewIVDocument>
    {
        public override void RenderViewer()
        {
            Response.Redirect(((NetHealth.WoundExpert.BasePages.WoundExpertBasePage)this.Page).ResolveApplicationURL("~/SkinSubstitute/SkinSubstituteIVMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
        }
    }
}