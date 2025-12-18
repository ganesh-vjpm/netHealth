using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_SkinSubstituteTheraSkinOrderDocumentViewer : DocumentViewer<SkinSubstituteTheraSkinOrderDocument>
{
  public override void RenderViewer()
  {
    Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/SkinSubstitute/SkinSubstituteOrderMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
  }
}