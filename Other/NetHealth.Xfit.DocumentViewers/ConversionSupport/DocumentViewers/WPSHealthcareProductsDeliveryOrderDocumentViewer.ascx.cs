using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.Settings;

public partial class DocumentViewers_WPSHealthcareProductsDeliveryOrderDocumentViewer : DocumentViewer<WPSHealthcareProductsDeliveryOrderDocument>
{
   public override void RenderViewer()
  {
	  Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/DME/WPSMasterViewer.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
  }

}
