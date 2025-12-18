using System;
using System.Text;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_BiopsyDocumentViewer : DocumentViewer<BiopsyDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);
    lblPerformedBy.Text = strPerformedBy;

    if(Document.Version.HasValue && Document.Version == NetHealth.WoundExpert.Collections.DocumentVersion.Three)
        lblProcedureType.Text = "Biopsy Type:";
    else 
        lblProcedureType.Text = "Procedure Type:";

    lblProcedureTypeValue.Text = Document.ProcedureType;
    lblTissuePunchUsed.Text = Document.TissuePunchUsed;
    lblTissuePunchSize.Text = Document.TissuePunchSize;
    lblSentToPathology.Text = Document.SentToPathology;
    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblPainControl.Text = Document.PainControl;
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
      if (!Methods.DisplayAnswer(lblTissuePunchUsed.Text))
        divTissuePunchUsed.Visible = false;
            if (!Methods.DisplayAnswer(lblTissuePunchSize.Text))
        divTissuePunchSize.Visible = false;
      if (!Methods.DisplayAnswer(lblProcedureTypeValue.Text))
        trProcedureType.Visible = false;
      if (!Methods.DisplayAnswer(lblTissuePunchSize.Text))
        divTissuePunchSize.Visible = false;
      if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
        divTimeOutTaken.Visible = false;
      if (!Methods.DisplayAnswer(lblSentToPathology.Text))
        divSentToPathology.Visible = false;
      if (!Methods.DisplayAnswer(lblPainControl.Text))
        divPainControl.Visible = false;
      if (!Methods.DisplayAnswer(lblInstrument.Text))
        divBiopsyInstrument.Visible = false;
      if (!Methods.DisplayAnswer(lblBleeding.Text))
        divBleeding.Visible = false;
      if (!Methods.DisplayAnswer(lblHemostasisAchieved.Text))
        divHemostasisAchieved.Visible = false;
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
        else
        {
            if (Document.Version.HasValue && Document.Version == NetHealth.WoundExpert.Collections.DocumentVersion.Two)
            {
                divTissuePunchUsed.Visible = false;
            }
            else if (!Methods.DisplayAnswer(lblTissuePunchUsed.Text))
            {
                divTissuePunchUsed.Visible = false;
            }
        }
  }
}
