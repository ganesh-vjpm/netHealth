using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DataAccess.DAO;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_DMENationalRehabDocumentViewer : DocumentViewer<DMENationalRehabDocument>
{
    public override void RenderViewer()
    {
        Response.Redirect(((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/DME/DMENationalRehabDetails.aspx") + "?ID=" + Document.DocumentID.EncryptForQueryString() + "&PDFQueueID=" + Request.QueryString["PDFQueueID"]);
    }
}
