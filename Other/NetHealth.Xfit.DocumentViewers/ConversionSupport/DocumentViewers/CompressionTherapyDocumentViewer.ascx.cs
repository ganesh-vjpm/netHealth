using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_CompressionTherapyDocumentViewer : DocumentViewer<CompressionTherapyDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

    lblPerformedBy.Text = strPerformedBy;

    lblCompressionType.Text = Document.CompressionType;
    lblPreTreatmentABI.Text = Formatting.NullableFloatToString(Document.PreTreatmentABI);

    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      trPreTreatmentABI.Visible = (Methods.DisplayAnswer(lblPreTreatmentABI.Text));
      trCompressionType.Visible = (Methods.DisplayAnswer(lblCompressionType.Text));
    }
  }
}
