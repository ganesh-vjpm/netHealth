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

public partial class DocumentViewers_KCIVACTherapyInsuranceAuthorizationV3DocumentViewer : DocumentViewer<KCIVACTherapyInsuranceAuthorizationV3Document>
{
  public override void RenderViewer()
  { 
    if(Document.Version.HasValue)
    {
      string url = "~/KCI/KCIVACTherapyInsuranceAuthorizationV"+ Document.Version.Value + "Details.aspx" + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"];
      if(Request.QueryString["ShowSupportingDocs"].HasValue())
        url += "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"];
      Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL(url));      
    }
    else
    {
      string url = "~/KCI/KCIVACTherapyInsuranceAuthorizationV3Details.aspx" + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"];
      if(Request.QueryString["ShowSupportingDocs"].HasValue())
        url += "&ShowSupportingDocs=" + Request.QueryString["ShowSupportingDocs"];
      Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL(url));      
    }
  }
}
