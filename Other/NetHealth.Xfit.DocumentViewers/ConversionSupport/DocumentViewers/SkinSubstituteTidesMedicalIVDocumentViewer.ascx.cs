using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication.DocumentViewers
{
    public partial class SkinSubstituteTidesMedicalIVDocumentViewer : DocumentViewer<SkinSubstituteTidesMedicalIVDocument>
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