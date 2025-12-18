using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;

namespace WebApplication.DocumentViewers
{
    public partial class SkinSubstituteLifeNetIVDocumentViewer : DocumentViewer<SkinSubstituteLifeNetIVDocument>
    {
        public override void RenderViewer()
        {
            var baseURL = "~/SkinSubstitute/SkinSubstituteIVMasterViewer.aspx";
            var encryptDocId = Document.DocumentID.EncryptForQueryString();
            var pdfQueueId = Request.QueryString["PDFQueueID"];
            Response.Redirect(((NetHealth.WoundExpert.BasePages.WoundExpertBasePage)this.Page)
                .ResolveApplicationURL(baseURL) + $"?ID={encryptDocId}&PDFQueueID={pdfQueueId}");
        }
    }
}