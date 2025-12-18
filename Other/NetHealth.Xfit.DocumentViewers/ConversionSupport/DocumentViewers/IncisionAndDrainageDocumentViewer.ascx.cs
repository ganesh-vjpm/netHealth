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


public partial class DocumentViewers_IncisionAndDrainageDocumentViewer : DocumentViewer<IncisionAndDrainageDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;


    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);
    lblPerformedBy.Text = strPerformedBy;

    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblPainControl.Text = Document.PainControl;
    lblIncisionAndDrainageType.Text = Document.IncisionAndDrainageType;
    lblLocation.Text = Document.LocationText;

    if (Document.DrainageItems.Count > 0)
    {
      StringBuilder drainageItems = new StringBuilder();
      foreach (DrainageItem drainageItem in Document.DrainageItems)
      {
        drainageItems.Append(drainageItem.Drainage + ", ");
      }
      lblDrainage.Text = drainageItems.ToString().Trim().Trim(',').Trim();
    }

    if (Document.Instruments.Count > 0)
    {
      StringBuilder sbInstruments = new StringBuilder();
      foreach (ProcedureInstrument instrument in Document.Instruments)
      {
        sbInstruments.Append(instrument.Instrument + ", ");
      }
      lblInstrument.Text = sbInstruments.ToString().Trim().Trim(',').Trim();
    }

    lblBleeding.Text = Document.Bleeding;
    lblHemostasisAchieved.Text = Document.HemostasisAchieved;
    lblCultureSent.Text = Document.CultureSent;

    lblProceduralPain.Text = Document.ProceduralPain;
    lblPostProceduralPain.Text = Document.PostProceduralPain;
    lblTreatmentResponse.Text = Document.TreatmentResponse;
    if (Document.TreatmentResponseCode == 2)
    {
      divTreatmentResponseReason.Visible = true;
      lblNegativeTreatmentResponseReason.Text = Document.NegativeTreatmentResponseReason;
    }
    else
    {
      divTreatmentResponseReason.Visible = false;
    }
    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
        trTimeOutTaken.Visible = false;
      if (!Methods.DisplayAnswer(lblPainControl.Text))
        trPainControl.Visible = false;
      if (!Methods.DisplayAnswer(lblLocation.Text))
        trLocation.Visible = false;
      if (!Methods.DisplayAnswer(lblIncisionAndDrainageType.Text))
        trIncisionAndDrainageType.Visible = false;
      if (!Methods.DisplayAnswer(lblDrainage.Text))
        trDrainage.Visible = false;
      if (!Methods.DisplayAnswer(lblInstrument.Text))
        trInstrument.Visible = false;
      if (!Methods.DisplayAnswer(lblBleeding.Text))
        trBleeding.Visible = false;
      if (!Methods.DisplayAnswer(lblHemostasisAchieved.Text))
        trHemostasisAchieved.Visible = false;
      if (!Methods.DisplayAnswer(lblCultureSent.Text))
        trCultureSent.Visible = false;
      if (!Methods.DisplayAnswer(lblProceduralPain.Text))
        divProcPain.Visible = false;
      if (!Methods.DisplayAnswer(lblPostProceduralPain.Text))
        divPostProcPain.Visible = false;
      if (!Methods.DisplayAnswer(lblTreatmentResponse.Text))
      {
        divTreatmentResponse.Visible = false;
        divTreatmentResponseReason.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblNegativeTreatmentResponseReason.Text))
        divTreatmentResponseReason.Visible = false;
    }
  }
}
