using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using NetHealth.WoundExpert.Security;

public partial class DocumentViewers_NPWTCardinalHealthSupplyOrderDocumentViewer : DocumentViewer<NPWTCardinalHealthSupplyOrderDocument>
{
  public override void RenderViewer()
  {
    Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/KCI/NPWTCardinalHealthSupplyOrderDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"] + "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"]);
  }
}
