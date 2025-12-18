using System;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;


public partial class DocumentViewers_LymphedemaTreatmentDocumentViewer : DocumentViewer<LymphedemaTreatmentDocument>, IPhotoViewer
{
    #region Measurement Units

    public string LengthMeasurementUnit
    {
      get
      {
        if (DocumentSettings.UseCentimeters)
          return " (cm)";
        else
          return " (mm)";
      }
    }

    public string AreaMeasurementUnit
    {
      get
      {
        if (DocumentSettings.UseCentimeters)
          return " (cm&#178;)";
        else
          return " (mm&#178;)";
      }
    }

    public string VolumeMeasurementUnit
    {
      get
      {
        if (DocumentSettings.UseCentimeters)
          return " (cm&#179;)";
        else
          return " (mm&#179;)";
      }
    }

    #endregion

    #region Overrides
    
    public override void RenderViewer()
    {
      BuildForm();
      ProcessPrintAllQuestions();
      CustomizeFormForFacilityPreferences();
    }

    public override bool UsePhotos
    {
        get { return DocumentSettings.HasSetting("Photo"); }
    }

    #endregion    

    private void BuildForm()
    {
      if (DocumentSettings.HasSetting("LymphedemaInterval"))
        txtMeasurementInterval.Text = DocumentSettings["LymphedemaInterval"] + LengthMeasurementUnit;      

      ddlLocation.Text = Document.LymphedemaLocation;
      txtOtherLocation.Text = Document.OtherLocation;
      txtRefLocation.Text = Document.ReferenceLocation;

      if (ddlLocation.Text == "Other")
        trOtherLocation.Visible = true;

      if (Document.SavedMeasurementInterval != null)
        txtMeasurementInterval.Text = Document.SavedMeasurementInterval.ToString() + LengthMeasurementUnit;
      if (Document.Volume.HasValue)
        txtVolume.Text = Math.Round(Document.Volume.Value, 2).ToString();
      else
        txtVolume.Text = "&nbsp;";
      ddlTemperature.Text = Document.Temperature;
      ddlSSOfInfection.Text = Document.SSofInfection;
      ddlLocalPulse.Text = Document.LocalPulse;              

      if (Document.SkinTextureIsNormal)
      {
        lblNormalTexture.Text = "Yes";
        divHyperkeratosis.Visible = false;
        divLipodermatosclerosis.Visible = false;
        divWoodyFibrosis.Visible = false;
        divVerrucous.Visible = false;
        divPapules.Visible = false;
        divPustules.Visible = false;
        divPapillomas.Visible = false;
        divSkinFolds.Visible = false;
        divLossOfArchitecture.Visible = false;
        divFissures.Visible = false;
      }
      else
      {
        lblNormalTexture.Text = "No";
      }

      lblHyperkeratosis.Text = Document.Hyperkeratosis;
      lblLipodermatosclerosis.Text = Document.Lipodermatosclerosis;
      lblWoodyFibrosis.Text = Document.WoodyFibrosis;
      lblVerrucous.Text = Document.Verrucous;
      lblPapules.Text = Document.Papules;
      lblPustules.Text = Document.Pustules;
      lblPapillomas.Text = Document.Papillomas;
      lblSkinFolds.Text = Document.SkinFolds;
      lblLossOfArchitecture.Text = Document.LossOfArchitecture;
      lblFissures.Text = Document.Fissures;     

      if (Document.SkinGeneralIsNormal)
      {
        lblNormalGeneral.Text = "Yes";
        divStemmersSign.Visible = false;
        divLymphorrhea.Visible = false;
        divOpenWounds.Visible = false;
        divQualityOfEdema.Visible = false;
        divDistributionOfEdema.Visible = false;
        divSuperficialLymphNodes.Visible = false;
      }
      else
      {
        lblNormalGeneral.Text = "No";
      }

      lblStemmersSign.Text = Document.StemmersSign;
      lblLymphorrhea.Text = Document.Lymphorrhea;
      lblOpenWounds.Text = Document.OpenWounds;      

      lblQualityofEdema.Text = Document.QualityOfEdema;
      lblDistributionOfEdema.Text = Document.DistributionOfEdema;
      lblSuperficialLymphNodes.Text = Document.SuperficialLymphNodes;      

      if (Document.SkinSensationIsNormal)
      {
        lblNormalSensation.Text = "Yes";
        divWithinNormalLimits.Visible = false;
        divNumbness.Visible = false;
        divPain.Visible = false;
        divPuritis.Visible = false;
        divBurning.Visible = false;
      }
      else
      {
        lblNormalSensation.Text = "No";
      }

      lblWithinNormalLimits.Text = Document.SensationWithinNormalLimits;
      lblNumbness.Text = Document.Numbness;
      lblPain.Text = Document.Pain;
      lblPuritis.Text = Document.Puritis;
      lblBurning.Text = Document.Burning;
      
      if (Document.Measurements.Count > 0)
      {
        int i = 1;
        Document.Measurements.ForEach(measurement => measurement.RowNumber = i++);
        rptMeasurements.DataSource = Document.Measurements;
        rptMeasurements.DataBind();
      }
      else
      {
        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            divMeasurements.Visible = false;
            trMeasurementInterval.Visible = false;
        }
      }            
    }

    private void ProcessPrintAllQuestions()
    {      
      if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      {
        if (!Methods.DisplayAnswer(txtOtherLocation.Text))
            trOtherLocation.Visible = false;
        if (!Methods.DisplayAnswer(txtRefLocation.Text))
            trReferenceLocation.Visible = false;
        if (!Methods.DisplayAnswer(txtVolume.Text))
            trCalculatedVolume.Visible = false;
        if (!Methods.DisplayAnswer(lblStemmersSign.Text))
            divStemmersSign.Visible = false;
        if (!Methods.DisplayAnswer(lblLymphorrhea.Text))
            divLymphorrhea.Visible = false;
        if (!Methods.DisplayAnswer(lblOpenWounds.Text))
            divOpenWounds.Visible = false;
        if (!Methods.DisplayAnswer(lblQualityofEdema.Text))
            divQualityOfEdema.Visible = false;
        if (!Methods.DisplayAnswer(lblDistributionOfEdema.Text))
            divDistributionOfEdema.Visible = false;
        if (!Methods.DisplayAnswer(lblSuperficialLymphNodes.Text))
            divSuperficialLymphNodes.Visible = false;
        if (!Methods.DisplayAnswer(lblHyperkeratosis.Text))
            divHyperkeratosis.Visible = false;
        if (!Methods.DisplayAnswer(lblLipodermatosclerosis.Text))
            divLipodermatosclerosis.Visible = false;
        if (!Methods.DisplayAnswer(lblWoodyFibrosis.Text))
            divWoodyFibrosis.Visible = false;
        if (!Methods.DisplayAnswer(lblVerrucous.Text))
            divVerrucous.Visible = false;
        if (!Methods.DisplayAnswer(lblPapules.Text))
            divPapules.Visible = false;
        if (!Methods.DisplayAnswer(lblPustules.Text))
            divPustules.Visible = false;
        if (!Methods.DisplayAnswer(lblPapillomas.Text))
            divPapillomas.Visible = false;
        if (!Methods.DisplayAnswer(lblSkinFolds.Text))
            divSkinFolds.Visible = false;
        if (!Methods.DisplayAnswer(lblLossOfArchitecture.Text))
            divLossOfArchitecture.Visible = false;
        if (!Methods.DisplayAnswer(lblFissures.Text))
            divFissures.Visible = false;
        if (!Methods.DisplayAnswer(lblWithinNormalLimits.Text))
            divWithinNormalLimits.Visible = false;
        if (!Methods.DisplayAnswer(lblNumbness.Text))
            divNumbness.Visible = false;
        if (!Methods.DisplayAnswer(lblPuritis.Text))
            divPuritis.Visible = false;
        if (!Methods.DisplayAnswer(lblBurning.Text))
            divBurning.Visible = false;
        if (!Methods.DisplayAnswer(lblPain.Text))
            divPain.Visible = false;
        if (!Methods.DisplayAnswer(ddlTemperature.Text))
            divPeriTemperatureHeader.Visible = false;
        if (!Methods.DisplayAnswer(ddlTemperature.Text))
            divPeriTemperature.Visible = false;
        if (!Methods.DisplayAnswer(ddlSSOfInfection.Text))
            divPeriSystemicInfectionHeader.Visible = false;
        if (!Methods.DisplayAnswer(ddlSSOfInfection.Text))
            divSystemicInfection.Visible = false;
        if (!Methods.DisplayAnswer(ddlLocalPulse.Text))
            divLocalPulseHeader.Visible = false;
        if (!Methods.DisplayAnswer(ddlLocalPulse.Text))
            divLocalPulse.Visible = false;
      }       
    }

    private void CustomizeFormForFacilityPreferences()
    {
      if (!DocumentSettings.HasSetting("SystematicInfection"))
          divSystemicInfection.Visible = false;
      if (!DocumentSettings.HasSetting("LocalPulse"))
          divLocalPulse.Visible = false;        
    }

    

    #region Events

    protected void rptMeasurements_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            LymphedemaMeasurement currentItemData = (LymphedemaMeasurement)e.Item.DataItem;
            if (currentItemData.CircumferentialMeasurement == null)
                e.Item.Visible = false;
        }
    }

    #endregion

    #region IPhotoViewer Methods

    public void RenderPhotos(IPhotoDocument document)
    {
        PhotoViewer.RenderPhotos(document);
    }

    #endregion
}
