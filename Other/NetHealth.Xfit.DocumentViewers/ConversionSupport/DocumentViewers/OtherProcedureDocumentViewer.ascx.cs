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
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;

public partial class DocumentViewers_OtherProcedureDocumentViewer : DocumentViewer<OtherProcedureDocument>, IDocumentPropertiesViewer
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);
    lblPerformedBy.Text = strPerformedBy;
    lblPainControl.Text = Document.PainControlText;
    lblProceduralPain.Text = Document.ProceduralPainText;
    lblPostProceduralPain.Text = Document.PostProceduralPainText;
    lblTimeOutTaken.Text = Document.TimeOutTakenText;
    lblResponseToTreatment.Text = Document.ResponseToTreatmentText;
    lblResponseToTreatmentComments.Text = Document.ResponseToTreatmentComments;
    lblBandageType.Text = Document.BandageTypeText;
    lblBleeding.Text = Document.BleedingText;
    lblCompressionLayers.Text = Document.CompressionLayersText;
    lblCompressionProductType.Text = Document.CompressionProductTypeText;
    lblDressingApplied.Text = Document.DressingAppliedText;
    lblDressingAppliedTextField.Text = Document.DressingAppliedTextField;
    lblExtremityLocation.Text = Document.ExtremityLocationText;
    lblHemostasisAchieved.Text = Document.HemostasisAchievedText;
    if (Document.Instruments.Count > 0)
    {
        StringBuilder sbInstruments = new StringBuilder();
        foreach (ProcedureInstrument instrument in Document.Instruments)
        {
            sbInstruments.Append(instrument.Instrument + ", ");
        }
        lblInstrument.Text = sbInstruments.ToString().Trim().Trim(',').Trim();
    }

    lblWrapCompression.Text = Document.WrapCompressionText;
    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {

    OtherProcedureFacilityProcedureTO template = Procedures.GetOtherProceduresFacilityProcedure(Document.FacilityProcedureID);
    trPerformedBy.Visible = template.PerformedBy ?? false;
    trTimeOutTaken.Visible = template.TimeOutTaken ?? false;
    trPainControl.Visible = template.PainControl ?? false;
    trProceduralPain.Visible = template.ProceduralPain ?? false;
    trPostProceduralPain.Visible = template.PostProceduralPain ?? false;
    trResponseToTreatment.Visible = template.ResponseToTreatment ?? false;
    if (!(template.ResponseToTreatment ?? false) || Document.ResponseToTreatment == 1)
        trResponseToTreatmentComments.Visible = false;
    trBandageType.Visible = template.BandageType ?? false;
    trBleeding.Visible = template.Bleeding ?? false;
    trCompressionLayers.Visible = template.CompressionLayers ?? false;
    trCompressionProductType.Visible = template.CompressionProductType ?? false;
    trDressingApplied.Visible = template.DressingApplied ?? false;
    trDressingAppliedTextField.Visible = template.DressingApplied ?? false;
    trExtremityLocation.Visible = template.ExtremityLocation ?? false;
    trHemostasisAchieved.Visible = template.HemostasisAchieved ?? false;
    trInstrument.Visible = template.Instrument ?? false;
    trWrapCompression.Visible = template.WrapCompression ?? false;

    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
        if (!Methods.DisplayAnswer(lblPerformedOnWound.Text)) 
            trPerformedForWound.Visible = false;
        if (!Methods.DisplayAnswer(lblPerformedBy.Text)) 
            trPerformedForWound.Visible = false;
        if (!Methods.DisplayAnswer(lblTimeOutTaken.Text)) 
            trTimeOutTaken.Visible = false;
        if (!Methods.DisplayAnswer(lblPainControl.Text)) 
            trPainControl.Visible = false;
        if (!Methods.DisplayAnswer(lblProceduralPain.Text)) 
            trProceduralPain.Visible = false;
        if (!Methods.DisplayAnswer(lblPostProceduralPain.Text)) 
            trPostProceduralPain.Visible = false;
        if (!Methods.DisplayAnswer(lblResponseToTreatment.Text)) 
            trResponseToTreatment.Visible = false;
        if (!Methods.DisplayAnswer(lblBandageType.Text)) 
            trBandageType.Visible = false;
        if (!Methods.DisplayAnswer(lblBleeding.Text)) 
            trBleeding.Visible = false;
        if (!Methods.DisplayAnswer(lblCompressionLayers.Text)) 
            trCompressionLayers.Visible = false;
        if (!Methods.DisplayAnswer(lblCompressionProductType.Text)) 
            trCompressionProductType.Visible = false;
        if (!Methods.DisplayAnswer(lblDressingApplied.Text)) 
            trDressingApplied.Visible = false;
        if (!Methods.DisplayAnswer(lblDressingAppliedTextField.Text))
            trDressingAppliedTextField.Visible = false;
        if (!Methods.DisplayAnswer(lblExtremityLocation.Text)) 
            trExtremityLocation.Visible = false;
        if (!Methods.DisplayAnswer(lblHemostasisAchieved.Text)) 
            trHemostasisAchieved.Visible = false;
        if (!Methods.DisplayAnswer(lblInstrument.Text)) 
            trInstrument.Visible = false;
        if (!Methods.DisplayAnswer(lblWrapCompression.Text)) 
            trWrapCompression.Visible = false;
        if (!Methods.DisplayAnswer(lblResponseToTreatmentComments.Text))
            trResponseToTreatmentComments.Visible = false;

    }
  }

  #region IDocumentPropertiesViewer Members

  public DocumentProperties DocumentProperties
  {
    get 
    { 
      return prpPropertiesViewer.DocumentProperties; 
    }
    set 
    { 
      prpPropertiesViewer.DocumentProperties = value;
      prpPropertiesViewer.Title = Document.FacilityProcedureName + " Details";
    }
  }

  public void HideProperties()
  {
    prpPropertiesViewer.Visible = false;
  }

  #endregion
}
