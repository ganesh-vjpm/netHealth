using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using StructureMap.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class DocumentViewers_MultiWoundChartNotesDocumentViewer : DocumentViewer<MultiWoundChartNotesDocument>
{
    [SetterProperty]
    public IFacilitySettingsService FacilitySettingsService { get; set; }

  private bool _additionalSinusTract = true;
  private bool _additionalTunneling = true;
  private bool _additionalUndermining = true;
  private int _multipleLocationsStartingRow = 19; // this is the starting row at which the multiple locaitons should be injected.
  private bool _showSinusTractLocations = true;
  private bool _showTunnelingLocations = true;
  private bool _showUnderminingLocations = true;
  protected int itemBoundCounter;
  protected string strAreaUnit;
  protected string strLengthUnit;
  protected string strVolumeUnit;
  protected string taAreaLabel;

  #region Private Properties to hide rows

  private bool ShowAdherentYellowSlough { get; set; }
  private bool ShowAdvancedProducts { get; set; }
  private bool ShowArea { get; set; }
  private bool ShowAssessmentNotes { get; set; }
  private bool ShowBleeding { get; set; }
  private bool ShowColor { get; set; }
  private bool ShowCompression { get; set; }
  private bool ShowCultureSent { get; set; }
  private bool ShowAquiredAtFacility { get; set; }
  private bool ShowDateAquired { get; set; }
  private bool ShowDateCultureSent { get; set; }
  private bool ShowDateNotifiedDietary { get; set; }
  private bool ShowDateNotifiedFamily { get; set; }
  private bool ShowDateNotifiedPhysician { get; set; }
  private bool ShowDebLevel { get; set; }
  private bool ShowDebridement { get; set; }
  private bool ShowDebridementArea { get; set; }
  private bool ShowDebridementInstrument { get; set; }
  private bool ShowDecreasedPerfusion { get; set; }
  private bool ShowDiet { get; set; }
  private bool ShowDressingChanges { get; set; }
  private bool ShowDryBlackEschar { get; set; }
  private bool ShowBogginess { get; set; }
  private bool ShowDryEscharFluctuance { get; set; }
  private bool ShowEpithelialization { get; set; }
  private bool ShowEschar { get; set; }
  private bool ShowExercise { get; set; }
  private bool ShowExposedStructure { get; set; }
    private bool ShowExposedStructureNecrosis { get; set; }
  private bool ShowExudateAmount { get; set; }
  private bool ShowPushScore { get; set; }
  private bool ShowPushTissueType { get; set; }
  private bool ShowExudateType { get; set; }
  private bool ShowGeneralCompliance { get; set; }
  private bool ShowGranulation { get; set; }
  private bool ShowNonGranulation { get; set; }
  private bool ShowHBOVisits { get; set; }
  private bool ShowHemostasisAchieved { get; set; }
  private bool ShowHypergranulated { get; set; }
  private bool ShowHyperGranulationTreatment { get; set; }
  private bool ShowImmobility { get; set; }
  private bool ShowInadequateNutrition { get; set; }
  private bool ShowLengthWidthDepth { get; set; }
  private bool ShowLimbElevation { get; set; }
  private bool ShowLocalPulse { get; set; }
  private bool ShowLocation { get; set; }
  private bool ShowLowerExtremityEdema { get; set; }
  private bool ShowMedication { get; set; }
  private bool ShowMoistBlackEschar { get; set; }
  private bool ShowMoistYellowSlough { get; set; }
  private bool ShowNormalColorForPatient { get; set; }
  private bool ShowNormalTextureForPatient { get; set; }
  private bool ShowOdor { get; set; }
  private bool ShowOffLoadingProtection { get; set; }
  private bool ShowOther { get; set; }
  private bool ShowPain { get; set; }
  private bool ShowPainControl { get; set; }
  private bool ShowParing { get; set; }
  private bool ShowPostProcPain { get; set; }
  private bool ShowProcPain { get; set; }
  private bool ShowProtectiveSensation { get; set; }
  private bool ShowShiny { get; set; }
  private bool ShowSinusTract { get; set; }
  private bool ShowSlough { get; set; }
  private bool ShowSmokingCessation { get; set; }
  private bool ShowSSOfInfection { get; set; }
  private bool ShowStatus { get; set; }
  private bool ShowTemperature { get; set; }
  private bool ShowTimeOutTaken { get; set; }
  private bool ShowMedicalNecessity { get; set; }
  private bool ShowTissueDebrided { get; set; }
  private bool ShowTissueDebridedDevitalized { get; set; }
  private bool ShowDebTreatmentResponse { get; set; }
  private bool ShowDebTreatmentResponseReason { get; set; }
  private bool ShowTreatment { get; set; }
  private bool ShowTreatmentDuration { get; set; }
  private bool ShowTreatmentResponse { get; set; }
  private bool ShowTunneling { get; set; }
  private bool ShowTunnelingOrUndermining { get; set; }
  private bool ShowTunnelingOrUnderminingDistance { get; set; }
  private bool ShowTunnelingOrUnderminingPosition { get; set; }
  private bool ShowUndermining { get; set; }
  private bool ShowVolume { get; set; }
  private bool ShowWoundMargin { get; set; }
  private bool ShowWoundNumbers { get; set; }
  private bool ShowWoundEncounter { get; set; }
  private bool ShowWoundProgress { get; set; }
  private bool ShowWoundingEvent { get; set; }
  private bool ShowWoundingEventText { get; set; }
  private bool ShowPrimaryEtiology { get; set; }
  private bool ShowAdditionalPrimaryEtiology { get; set; }
  private bool ShowSecondaryEtiology { get; set; }
  private bool ShowAdditionalSecondaryEtiology { get; set; }
  private bool ShowWeeksOfTreatment { get; set; }
  private bool ShowComorbidHistory { get; set; }
  private bool ShowHBOClassification { get; set; }
  private bool ShowWagnerVerification { get; set; }
  private bool ShowAnticipatedOdor { get; set; }
  private bool ShowClusteredQuantity { get; set; }
  private bool ShowGranulationAmount { get; set; }
  private bool ShowGranulationQuality { get; set; }
  private bool ShowNecroticAmount { get; set; }
  private bool ShowNecroticType { get; set; }
  private bool ShowErythemaLocation { get; set; }
  private bool ShowErythemaMeasurement { get; set; }
  private bool ShowErythemaChange { get; set; }
  private bool ShowWoundVisits { get; set; }
  private bool ShowWoundRecurrence { get; set; }
  private bool ShowPendingAmputation { get; set; }
  private bool ShowClusteredWound { get; set; }
  private bool ShowPostLengthWidthDepth { get; set; }
  private bool ShowPostArea { get; set; }
  private bool ShowPostVolume { get; set; }
  private bool ShowPostStage { get; set; }
  private bool ShowWoundCondition { get; set; }
  private bool ShowBWATScore { get; set; }
  private bool ShowDepthDescription { get; set; }
  private bool ShowEdges { get; set; }
  private bool ShowNecroticTissueType { get; set; }
  private bool ShowNecroticTissueAmount { get; set; }
  private bool ShowSkinColorSurroundingWound { get; set; }
  private bool ShowPeripheralTissueEdema { get; set; }
  private bool ShowPeripheralTissueInduration { get; set; }
  private bool ShowGranulationTissueType { get; set; }

 [SetterProperty]
  public IImageUrlService _imageUrlService { get; set; }

  #endregion

  public override void RenderViewer()
  {
    if (!Document.UseCentimeters.HasValue)
      Document.UseCentimeters = this.CurrentFacility.Settings.UseCentimeters;
    RenderVitalSigns();
    BuildTreatmentNotes();
    itemBoundCounter = 0;
    _multipleLocationsStartingRow = (CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment") ? 20 : 19);

    var wcWoundAssessments = Document.WoundChartInfo
                             .Select(wc => new WoundChartWoundAssessments { WoundAssessment = wc.WoundAssessment, WoundDebridement = wc.WoundDebridement })
                             .ToList();
    wcWoundAssessments = wcWoundAssessments.OrderBy(wa => wa.WoundAssessment.WoundNumber, new AlphanumComparator()).ToList();
    
    var MultiWoundChart = new MultiWoundChartNotesDocument();
    var ChartNotes = new List<MultiWoundChartNotesDocument>();
    foreach (var assessment in wcWoundAssessments)
    {
        MultiWoundChart.WoundChartInfo.Add(assessment);
        if (MultiWoundChart.WoundChartInfo.Count == 3)
        {
            ChartNotes.Add(MultiWoundChart);
            MultiWoundChart = new MultiWoundChartNotesDocument();
        }
    }

    if (MultiWoundChart.WoundChartInfo.Count > 0)
    {
        ChartNotes.Add(MultiWoundChart);
    }

    rptWounds.DataSource = ChartNotes;
    rptWounds.DataBind();

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
        foreach (RepeaterItem item in rptWounds.Items)
        {
            WoundTableRowVisibility(item);
        }
    }
  }


  private void RenderVitalSigns()
  {
    if (CurrentFacility.Settings.HasSetting("Vitalsigns"))
    {
        //VitalSignsDocument vitalSigns = new VitalSignsDocument();
        //vitalSigns = this.Document.WoundVitalSigns.VitalSigns;
        VitalSignsDocument vitalSigns = DocumentLibrary.Find<VitalSignsDocument>(Document.PatientID.Value, Document.VisitID.Value);
        lblPulseTxt.Visible = false;
        if (CurrentFacility.Settings.HasSetting("PulseOximetry"))
        {
          lblPulseTxt.Visible = true;
        }
        if (vitalSigns != null)
      {
        lblPulse.Text = vitalSigns.VSPulse;
        lblBloodPressure.Text = vitalSigns.BloodPressure;
        lblUnableToObtainBP.Text = vitalSigns.UnableToObtainBPText;
        lblRespiratoryRate.Text = vitalSigns.RespRate;
        lblTemp.Text = vitalSigns.VSTemperature;
        lblBloodGlucose.Text = vitalSigns.Glucose;
        lblHeight.Text = vitalSigns.Height;
        lblWeight.Text = Formatting.NullableFloatToString(vitalSigns.Weight);
        lblMetricHeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.HeightMetric);
        lblMetricWeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.WeightMetric);
        lblMetricTempConverted.Text = Formatting.NullableDoubleToString(vitalSigns.VSTemperatureMetric);

        if (vitalSigns.PulseOximetry.HasValue && CurrentFacility.Settings.HasSetting("PulseOximetry"))
        {
          lblPulseOximetry.Text = vitalSigns.PulseOximetry.Value.ToString();
        }
        
        if (vitalSigns.BMI.HasValue)
          lblBMI.Text = vitalSigns.BMI.Value.ToString();
        else
          lblBMI.Text = "";
      }
      else
        lblBMI.Text = "";
    }
    else
    {
      cgVitals.Visible = false;
    }
  }
	private void WoundTableRowVisibility(RepeaterItem item)
	{
		item.FindControl("trAdherentYellowSlough").Visible = ShowAdherentYellowSlough;
		item.FindControl("trAdvancedProducts").Visible = ShowAdvancedProducts;
		item.FindControl("trArea").Visible = ShowArea;
        item.FindControl("trTaArea").Visible = CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_SHOW_TISSUE_ANALYTICS_AREA);
		item.FindControl("trAssessmentNotes").Visible = ShowAssessmentNotes;
		item.FindControl("trBleeding").Visible = ShowBleeding;
		item.FindControl("trColor").Visible = ShowColor;
		item.FindControl("trCompression").Visible = ShowCompression;
		item.FindControl("trCultureSent").Visible = ShowCultureSent;
		item.FindControl("trAquiredAtFacility").Visible = ShowAquiredAtFacility;
		item.FindControl("trDateAquired").Visible = ShowDateAquired;
		item.FindControl("trDateCultureSent").Visible = ShowDateCultureSent;
		item.FindControl("trDateNotifiedDietary").Visible = ShowDateNotifiedDietary;
		item.FindControl("trDateNotifiedFamily").Visible = ShowDateNotifiedFamily;
		item.FindControl("trDateNotifiedPhysician").Visible = ShowDateNotifiedPhysician;
		item.FindControl("trDebLevel").Visible = ShowDebLevel;
		item.FindControl("trDebridement").Visible = ShowDebridement;
		item.FindControl("trAreaMeasurement").Visible = ShowDebridementArea;
		item.FindControl("trDebridementInstrument").Visible = ShowDebridementInstrument;
		item.FindControl("trDecreasedPerfusion").Visible = ShowDecreasedPerfusion;
		item.FindControl("trDiet").Visible = ShowDiet;
		item.FindControl("trDressingChanges").Visible = ShowDressingChanges;
        item.FindControl("trDryBlackEschar").Visible = ShowDryBlackEschar;
        item.FindControl("trBogginess").Visible = ShowBogginess;
        item.FindControl("trDryEscharFluctuance").Visible = ShowDryEscharFluctuance;
		item.FindControl("trEpithelialization").Visible = ShowEpithelialization;
		item.FindControl("trEschar").Visible = ShowEschar;
		item.FindControl("trExercise").Visible = ShowExercise;
		item.FindControl("trExposedStructure").Visible = ShowExposedStructure;
	    item.FindControl("trExposedStructuresNecrosis").Visible = ShowExposedStructureNecrosis;
		item.FindControl("trExudateAmount").Visible = ShowExudateAmount;
		item.FindControl("trPushScore").Visible = ShowPushScore;
		item.FindControl("trPushTissueType").Visible = ShowPushTissueType;
		item.FindControl("trExudateType").Visible = ShowExudateType;
		item.FindControl("trGeneralCompliance").Visible = ShowGeneralCompliance;
		item.FindControl("trGranulation").Visible = ShowGranulation;
		item.FindControl("trHBOVisits").Visible = ShowHBOVisits;
		item.FindControl("trHemostasisAchieved").Visible = ShowHemostasisAchieved;
		item.FindControl("trHypergranulated").Visible = ShowHypergranulated;
		item.FindControl("trHyperGranulationTreatment").Visible = ShowHyperGranulationTreatment;
		item.FindControl("trImmobility").Visible = ShowImmobility;
		item.FindControl("trInadequateNutrition").Visible = ShowInadequateNutrition;
		item.FindControl("trLengthWidthDepth").Visible = ShowLengthWidthDepth;
		item.FindControl("trLimbElevation").Visible = ShowLimbElevation;
		item.FindControl("trLocalPulse").Visible = ShowLocalPulse;
		item.FindControl("trLocation").Visible = ShowLocation;
		item.FindControl("trLowerExtremityEdema").Visible = ShowLowerExtremityEdema;
		item.FindControl("trMedication").Visible = ShowMedication;
		item.FindControl("trMoistBlackEschar").Visible = ShowMoistBlackEschar;
		item.FindControl("trMoistYellowSlough").Visible = ShowMoistYellowSlough;
		item.FindControl("trNormalColorForPatient").Visible = ShowNormalColorForPatient;
		item.FindControl("trNormalTextureForPatient").Visible = ShowNormalTextureForPatient;
		item.FindControl("trOdor").Visible = ShowOdor;
		item.FindControl("trOffLoadingProtection").Visible = ShowOffLoadingProtection;
		item.FindControl("trOther").Visible = ShowOther;
		item.FindControl("trPain").Visible = ShowPain;
		item.FindControl("trPainControl").Visible = ShowPainControl;
		item.FindControl("trParing").Visible = ShowParing;
		item.FindControl("trPostProcPain").Visible = ShowPostProcPain;
		item.FindControl("trProcPain").Visible = ShowProcPain;
		item.FindControl("trProtectiveSensation").Visible = ShowProtectiveSensation;
		item.FindControl("trShiny").Visible = ShowShiny;
		item.FindControl("trSinusTract").Visible = ShowSinusTract;
		item.FindControl("trSlough").Visible = ShowSlough;
		item.FindControl("trSmokingCessation").Visible = ShowSmokingCessation;
		item.FindControl("trSSOfInfection").Visible = ShowSSOfInfection;
		item.FindControl("trStatus").Visible = ShowStatus;
		item.FindControl("trTemperature").Visible = ShowTemperature;
		item.FindControl("trTimeOutTaken").Visible = ShowTimeOutTaken;
		item.FindControl("trTissueDebrided").Visible = ShowTissueDebrided;
    item.FindControl("trTissueDebridedDevitalized").Visible = ShowTissueDebridedDevitalized;
		item.FindControl("trDebTreatmentResponse").Visible = ShowDebTreatmentResponse;
		item.FindControl("trTreatment").Visible = ShowTreatment;
		item.FindControl("trTreatmentDuration").Visible = ShowTreatmentDuration;
		item.FindControl("trTreatmentResponse").Visible = ShowTreatmentResponse;
		item.FindControl("trTunneling").Visible = ShowTunneling;
		item.FindControl("trTunnelingOrUndermining").Visible = ShowTunnelingOrUndermining;
		item.FindControl("trTunnelingOrUnderminingDistance").Visible = ShowTunnelingOrUnderminingDistance;
		item.FindControl("trTunnelingOrUnderminingDistance").Visible = ShowTunnelingOrUnderminingDistance;
		item.FindControl("trTunnelingOrUnderminingPosition").Visible = ShowTunnelingOrUnderminingPosition;
		item.FindControl("trUndermining").Visible = ShowUndermining;
		item.FindControl("trVolume").Visible = ShowVolume;
		item.FindControl("trWoundMargin").Visible = ShowWoundMargin;
		item.FindControl("trWoundNumbers").Visible = ShowWoundNumbers;
        item.FindControl("trWoundEncounter").Visible = ShowWoundEncounter;
		item.FindControl("trWoundProgress").Visible = ShowWoundProgress;
		item.FindControl("trWoundVisits").Visible = ShowWoundVisits;
		item.FindControl("trPostLengthWidthDepth").Visible = ShowPostLengthWidthDepth;
		item.FindControl("trPostArea").Visible = ShowPostArea && !CurrentFacility.Settings.HasSetting("AccelecareClient");
		item.FindControl("trPostVolume").Visible = ShowPostVolume && !CurrentFacility.Settings.HasSetting("AccelecareClient");
		item.FindControl("trPostVolume").Visible = ShowPostVolume && !CurrentFacility.Settings.HasSetting("AccelecareClient");
		item.FindControl("trPostStage").Visible = ShowPostStage;
        item.FindControl("trWoundCondition").Visible = ShowWoundCondition;
        item.FindControl("divBWATScore").Visible = ShowBWATScore;
        item.FindControl("divDepthDescription").Visible = ShowDepthDescription;
        item.FindControl("divEdges").Visible = ShowEdges;
        item.FindControl("divNecroticTissueType").Visible = ShowNecroticTissueType;
        item.FindControl("divNecroticTissueAmount").Visible = ShowNecroticTissueAmount;
        item.FindControl("divSkinColorSurroundingWound").Visible = ShowSkinColorSurroundingWound;
        item.FindControl("divPeripheralTissueEdema").Visible = ShowPeripheralTissueEdema;
        item.FindControl("divPeripheralTissueInduration").Visible = ShowPeripheralTissueInduration;
        item.FindControl("divGranulationTissueType").Visible = ShowGranulationTissueType;

	}

  protected void rptTreatmentNotes_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    {
      var ucTreatmentNotes = (UserControls_TreatmentNotes)e.Item.FindControl("ucTreatmentNotes");
      var TreatmentNote = (WoundTreatmentNotesDocument)e.Item.DataItem;
      ucTreatmentNotes.TreatmentNoteDocumentInstance = TreatmentNote;
    }
  }

  protected void rptWounds_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    int? Measurement;
    if (CurrentFacility.Settings.HasSetting("Measurement"))
      Measurement = 1;
    else
      Measurement = 0;
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      CustomizeFormForFacilityPreferences(e);

      MultiWoundChartNotesDocument rowData = (MultiWoundChartNotesDocument)e.Item.DataItem;

            var settings = FacilitySettingsService.GetSettingsForInstance(rowData.Properties.FacilityID, rowData.Properties.FacilitySettingsInstanceID);

            #region labels

            int i = -1;
      foreach (WoundChartWoundAssessments waData in rowData.WoundChartInfo)
      {
        itemBoundCounter++;
        i++;

                var assessmentsettings = FacilitySettingsService.GetSettingsForInstance(waData.WoundAssessment.Properties.FacilityID, waData.WoundAssessment.Properties.FacilitySettingsInstanceID);

                //WoundDocument wound = DocumentLibrary.Load<WoundDocument>(waData.WoundAssessment.Properties.ParentDocumentID.Value);
                //Wound Summary
                ((Label)(e.Item.FindControl("lblWoundNumber" + i))).Text = waData.WoundAssessment.WoundNumber;

        string loc = waData.WoundAssessment.WoundLocation;
        if (loc != string.Empty)
        {
          if (waData.WoundAssessment.WoundLocation != string.Empty)
          {
            ((Label)(e.Item.FindControl("lblWoundLocation" + i))).Text = waData.WoundAssessment.WoundLocation.Replace(",", ", ");
          }
          else
          {
            ((Label)(e.Item.FindControl("lblWoundLocation" + i))).Text = loc;
          }
        }
        else
        {
          ((Label)(e.Item.FindControl("lblWoundLocation" + i))).Text = waData.WoundAssessment.WoundLocation.Replace(",", ", ");
        }

        ((Label)(e.Item.FindControl("lblWoundType" + i))).Text = waData.WoundAssessment.WoundType;
        ((Label)(e.Item.FindControl("lblPrimaryWoundEtiologyType" + i))).Text = waData.WoundAssessment.PrimaryWoundEtiologyType;
        //if (waData.WoundAssessment.DateAcquired.HasValue)
        //    ((Label)(e.Item.FindControl("lblWoundAquiredAtFacility" + i))).Text = "Yes";
        //else
        ((Label)(e.Item.FindControl("lblWoundAquiredAtFacility" + i))).Text = waData.WoundInformation.AcquiredAtFacility;
        ((Label)(e.Item.FindControl("lblWoundDateAquired" + i))).Text = Formatting.NullableDateTimeToString(waData.WoundAssessment.DateAcquired);
        ((Label)(e.Item.FindControl("lblWoundStatus" + i))).Text = waData.WoundAssessment.WoundStatus;
        ((Label)(e.Item.FindControl("lblWoundCondition" + i))).Text = waData.WoundAssessment.WoundCondition;
        if (waData.WoundAssessment.BurnType != String.Empty)
          ((Label)(e.Item.FindControl("lblAdditionalWoundType" + i))).Text = waData.WoundAssessment.BurnType;
        else if (waData.WoundAssessment.BiteType != String.Empty)
          ((Label)(e.Item.FindControl("lblAdditionalWoundType" + i))).Text = waData.WoundAssessment.BiteType;
        else if (waData.WoundAssessment.InflammatoryUlcerType != String.Empty)
          ((Label)(e.Item.FindControl("lblAdditionalWoundType" + i))).Text = waData.WoundAssessment.InflammatoryUlcerType;
        else
          ((Label)(e.Item.FindControl("lblAdditionalWoundType" + i))).Text = "N/A";

        // Use default one header for three possible Titles. ????
        if (waData.WoundAssessment.WoundTypeCode != null)
        {
          Label _lblStageTitle = (Label)e.Item.FindControl("lblStageTitle");
          switch (waData.WoundAssessment.WoundTypeCode)
          {
            case 1:
              _lblStageTitle.Text = "Stage:";
              break;
            case 2:
              _lblStageTitle.Text = "Wagner Scale:";
              break;
            case 50:
              _lblStageTitle.Text = "Wagner Scale:";
              break;
            case 51:
              _lblStageTitle.Text = "Wagner Scale:";
              break;
            default:
              _lblStageTitle.Text = "Thickness:";
              break;
          }
        }

        ((Label)(e.Item.FindControl("lblTreatmentDuration" + i))).Text = Formatting.NullableIntToString(waData.WoundAssessment.TreatmentDuration);
        ((Label)(e.Item.FindControl("lblWoundStatus" + i))).Text = waData.WoundAssessment.WoundStatus;


		((Label)(e.Item.FindControl("lblLWD" + i))).Text = (Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(waData.WoundAssessment.Length, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)) + "x" + Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(waData.WoundAssessment.Width, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)) + "x" + Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(waData.WoundAssessment.Depth, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)) + (waData.WoundAssessment.PerNursingAssessment ? ", Per Nursing Assessment" : String.Empty));

        if (((Label)(e.Item.FindControl("lblLWD" + i))).Text == "xx")
          ((Label)(e.Item.FindControl("lblLWD" + i))).Text = "";


        ((Label)(e.Item.FindControl("lblHypergranulated" + i))).Text = waData.WoundAssessment.Hypergranulated;

        ((Label)(e.Item.FindControl("lblArea" + i))).Text = (Formatting.NullableFloatToString(DocumentEditor.CalculateAreaMeasurementFromHistoricSettings(waData.WoundAssessment.Area, waData.WoundAssessment.Length, waData.WoundAssessment.Width, assessmentsettings, this.CurrentFacility.Settings)));
        ((Label)(e.Item.FindControl("lblTaArea" + i))).Text = Formatting.NullableFloatToString(waData.WoundAssessment.TAMeasuredArea);
        ((Label)(e.Item.FindControl("lblVolume" + i))).Text = (Formatting.NullableFloatToString(DocumentEditor.CalculateVolumeMeasurementFromHistoricSettings(waData.WoundAssessment.Volume, waData.WoundAssessment.Area, waData.WoundAssessment.Length, waData.WoundAssessment.Width, waData.WoundAssessment.Depth, assessmentsettings, this.CurrentFacility.Settings)));

        ((Label)(e.Item.FindControl("lblTunnelingOrUndermining" + i))).Text = waData.WoundAssessment.TunnelingOrUndermining;

        ((Label)(e.Item.FindControl("lblTunnelingUnderminingPosition" + i))).Text = waData.WoundAssessment.TunnelingOrUndermining;

        ((Label)(e.Item.FindControl("lblTunnelingUnderminingDistance" + i))).Text = (Formatting.NullableFloatToString(CalculateCubicMeasurementFromHistoricSettings(waData.WoundAssessment.TunnelingUnderminingDistance, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)));


        ((Label)(e.Item.FindControl("lblTunneling" + i))).Text = waData.WoundAssessment.Tunneling;

        ((Label)(e.Item.FindControl("lblUndermining" + i))).Text = waData.WoundAssessment.Undermining;

        ((Label)(e.Item.FindControl("lblSinusTract" + i))).Text = waData.WoundAssessment.SinusTract;

        ((Label)(e.Item.FindControl("lblWoundEncounter" + i))).Text = waData.WoundAssessment.WoundEncounter;
        ((Label)(e.Item.FindControl("lblWoundProgress" + i))).Text = waData.WoundAssessment.WoundProgress;

        //TODO : maybe some more error checking on this line.  WoundData may come back null???
        if (waData.WoundAssessment.WoundTypeCode != null)
          ((Label)(e.Item.FindControl("lblStage" + i))).Text = waData.WoundAssessment.Stage;


        if (waData.WoundAssessment.WoundTypeCode == 1)
          ((Label)(e.Item.FindControl("lblExudateAmmount" + i))).Text = waData.WoundAssessment.PushExudateAmountCode.HasValue ? waData.WoundAssessment.PushExudateAmount : waData.WoundAssessment.ExudateAmount;
        else
          ((Label)(e.Item.FindControl("lblExudateAmmount" + i))).Text = waData.WoundAssessment.ExudateAmount;

        ((Label)(e.Item.FindControl("lblPushScore" + i))).Text = Formatting.NullableIntToString(waData.WoundAssessment.PushScore);

        ((Label)(e.Item.FindControl("lblPushTissueType" + i))).Text = waData.WoundAssessment.PushTissueType;
        if (e.Item.FindControl("trExudateType").Visible)
          ((Label)(e.Item.FindControl("lblExudateType" + i))).Text = waData.WoundAssessment.Exudate;


        ((Label)(e.Item.FindControl("lblCultureSent" + i))).Text = waData.WoundAssessment.CultureSent;

        ((Label)(e.Item.FindControl("lblDateCultureSent" + i))).Text = Formatting.NullableDateTimeToString(waData.WoundAssessment.DateSent);


        StringBuilder sbSsOfInfection = new StringBuilder();
        sbSsOfInfection.Append(waData.WoundAssessment.SystematicInfection + ", ");

        if (waData.WoundAssessment.SSSignsAndSymptoms == true)
        {
            sbSsOfInfection.Append("Signs & Symptoms Present");

            string wtnSignsSymptoms = GetWTNSignsSymptoms(waData.WoundAssessment);

            if (wtnSignsSymptoms.ToString().HasValue())
                sbSsOfInfection.Append("(" + wtnSignsSymptoms + ")");
            sbSsOfInfection.Append(", ");
        }

        if (waData.WoundAssessment.SSCAndSPending == true)
          sbSsOfInfection.Append("C&S Pending, ");

        if (waData.WoundAssessment.SSConfirmedLocal == true)
          sbSsOfInfection.Append("Confirmed Local, ");

        if (waData.WoundAssessment.SSConfirmedSystemic == true)
          sbSsOfInfection.Append("Confirmed Systemic, ");

        if (waData.WoundAssessment.SSSystemicAntibiotics == true)
          sbSsOfInfection.Append("Systemic Antibiotics Prescribed, ");

        if (waData.WoundAssessment.SSTopicalAntibiotics == true)
          sbSsOfInfection.Append("Topical Antibiotics Prescribed ,  ");

        ((Label)(e.Item.FindControl("lblSSOfInfection" + i))).Text = sbSsOfInfection.ToString().Trim(new char[] { ',', ' ' });

        ((Label)(e.Item.FindControl("lblLocalPulse" + i))).Text = waData.WoundAssessment.Pulse;

        ((Label)(e.Item.FindControl("lblOdor" + i))).Text = waData.WoundAssessment.Odor;

        ((Label)(e.Item.FindControl("lblPain" + i))).Text = waData.WoundAssessment.Pain;

        ((Label)(e.Item.FindControl("lblWoundMargin" + i))).Text = waData.WoundAssessment.WoundMargin;


        ((Label)(e.Item.FindControl("lblDateNotifiedDietary" + i))).Text = Formatting.NullableDateTimeToString(waData.WoundAssessment.DateNotifiedDietary);

        ((Label)(e.Item.FindControl("lblDateNotifiedFamily" + i))).Text = Formatting.NullableDateTimeToString(waData.WoundAssessment.DateNotifiedFamily);

        ((Label)(e.Item.FindControl("lblDateNotifiedPhysician" + i))).Text = Formatting.NullableDateTimeToString(waData.WoundAssessment.DateNotifiedPhysician);

        ((Label)(e.Item.FindControl("lblTreatmentResponse" + i))).Text = waData.WoundAssessment.TreatmentResponse;

        ((Label)(e.Item.FindControl("lblTreatment" + i))).Text = waData.WoundAssessment.Treatment;

        if (CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment") && waData.WoundAssessment.BWATScore.ToString().HasValue())
        {
            ((Label)(e.Item.FindControl("lblBWATScore" + i))).Text = Formatting.NullableIntToString(waData.WoundAssessment.BWATScore);
            e.Item.FindControl("divBwatScore").Visible = true;

            if (waData.WoundAssessment.DepthDescription.HasValue())
            {
                ((Label)(e.Item.FindControl("lblDepthDescription" + i))).Text = waData.WoundAssessment.DepthDescription;
                e.Item.FindControl("divDepthDescription").Visible = true;
            }

            if (waData.WoundAssessment.Edges.HasValue())
            {
                ((Label)(e.Item.FindControl("lblEdges" + i))).Text = waData.WoundAssessment.Edges;
                e.Item.FindControl("divEdges").Visible = true;
            }

            if (waData.WoundAssessment.NecroticTissueType.HasValue())
            {
                ((Label)(e.Item.FindControl("lblNecroticTissueType" + i))).Text = waData.WoundAssessment.NecroticTissueType;
                e.Item.FindControl("divNecroticTissueType").Visible = true;
            }

            if (waData.WoundAssessment.NecroticTissueAmount.HasValue())
            {
                ((Label)(e.Item.FindControl("lblNecroticTissueAmount" + i))).Text = waData.WoundAssessment.NecroticTissueAmount;
                e.Item.FindControl("divNecroticTissueAmount").Visible = true;
            }

            if (waData.WoundAssessment.SkinColorSurroundingWound.HasValue())
            {
                ((Label)(e.Item.FindControl("lblSkinColorSurroundingWound" + i))).Text = waData.WoundAssessment.SkinColorSurroundingWound;
                e.Item.FindControl("divSkinColorSurroundingWound").Visible = true;
            }

            if (waData.WoundAssessment.PeripheralTissueEdema.HasValue())
            {
                ((Label)(e.Item.FindControl("lblPeripheralTissueEdema" + i))).Text = waData.WoundAssessment.PeripheralTissueEdema;
                e.Item.FindControl("divPeripheralTissueEdema").Visible = true;
            }

            if (waData.WoundAssessment.PeripheralTissueInduration.HasValue())
            {
                ((Label)(e.Item.FindControl("lblPeripheralTissueInduration" + i))).Text = waData.WoundAssessment.PeripheralTissueInduration;
                e.Item.FindControl("divPeripheralTissueInduration").Visible = true;
            }

            if (waData.WoundAssessment.GranulationTissueType.HasValue())
            {
                ((Label)(e.Item.FindControl("lblGranulationTissueType" + i))).Text = waData.WoundAssessment.GranulationTissueType;
                e.Item.FindControl("divGranulationTissueType").Visible = true;
            }

            if (waData.WoundAssessment.EpithelializationBWAT.HasValue())
            {
                ((Label)(e.Item.FindControl("lblEpithelialization" + i))).Text = waData.WoundAssessment.EpithelializationBWAT;
                e.Item.FindControl("trEpithelialization").Visible = true;
            }

            if (waData.WoundAssessment.ExudateAmountBWAT.HasValue())
            {
                ((Label)(e.Item.FindControl("lblExudateAmmount" + i))).Text = waData.WoundAssessment.ExudateAmountBWAT;
                e.Item.FindControl("trExudateAmount").Visible = true;
            }

           if (waData.WoundAssessment.ExudateType.HasValue())
            {
                ((Label)(e.Item.FindControl("lblExudateType" + i))).Text = waData.WoundAssessment.ExudateType;
                e.Item.FindControl("trExudateType").Visible = true;
            }

           if(CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
           {
               if (CurrentFacility.Settings.HasSetting("GranulationColor"))
                    e.Item.FindControl("trGranulation").Visible = true;

               if (!CurrentFacility.Settings.HasSetting("Eschar"))
               {
                   e.Item.FindControl("trEschar").Visible = true;
               }
               else
               {
                   e.Item.FindControl("trDryBlackEschar").Visible = true;
                   e.Item.FindControl("trMoistBlackEschar").Visible = true;
               }

               e.Item.FindControl("trWoundMargin").Visible = true;

               e.Item.FindControl("trExudateType").Visible = true;
               e.Item.FindControl("trExudateAmount").Visible = true;
               e.Item.FindControl("trEpithelialization").Visible = true;
               e.Item.FindControl("divGranulationTissueType").Visible = true;
               e.Item.FindControl("divPeripheralTissueInduration").Visible = true;
               e.Item.FindControl("divPeripheralTissueEdema").Visible = true;
               e.Item.FindControl("divSkinColorSurroundingWound").Visible = true;
               e.Item.FindControl("divNecroticTissueAmount").Visible = true;
               e.Item.FindControl("divNecroticTissueType").Visible = true;
               e.Item.FindControl("divEdges").Visible = true;
               e.Item.FindControl("divDepthDescription").Visible = true;

           }
        }
        else if(CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
           if (CurrentFacility.Settings.HasSetting("GranulationColor"))
                e.Item.FindControl("trGranulation").Visible = true;
           if (!CurrentFacility.Settings.HasSetting("Eschar"))
           {
               e.Item.FindControl("trEschar").Visible = true;
           }
           else
           {
               e.Item.FindControl("trDryBlackEschar").Visible = true;
               e.Item.FindControl("trMoistBlackEschar").Visible = true;
           }
                  
           e.Item.FindControl("trWoundMargin").Visible = true;
        }

        DebridementDocument Debridement = new DebridementDocument();
        Debridement = waData.WoundDebridement.Debridement;
        //if (waData.WoundDebridement.Debridement.DocumentID.HasValue)
        //    Debridement = waData.WoundDebridement.Debridement;
        //else
        //    Debridement = DocumentLibrary.Find<DebridementDocument>(this.Document.PatientID.Value, this.Document.VisitID.Value, waData.WoundAssessment.Properties.ParentDocumentID.Value);


        if (Debridement != null)
        {
          if (Debridement.Description.HasValue() && Debridement.Method.ToLower() != "selective")
            ((Label)(e.Item.FindControl("lblDebridement" + i))).Text = Debridement.Method + " - " + Debridement.Description;
          else
            ((Label)(e.Item.FindControl("lblDebridement" + i))).Text = Debridement.Method;

          if (Debridement.AreaMeasurement.HasValue)
            ((Label)(e.Item.FindControl("lblAreaMeasurement" + i))).Text = Debridement.AreaMeasurement.ToString();

          ((Label)(e.Item.FindControl("lblTimeOutTaken" + i))).Text = Debridement.TimeOutTaken;
          ((Label)(e.Item.FindControl("lblPainControl" + i))).Text = Debridement.PainControl;
          ((Label)(e.Item.FindControl("lblDebLevel" + i))).Text = Debridement.DebridementLevel;

			List<String> _medicalNecessityValues = new List<String>();

			if (Debridement != null)
			{
				foreach (MedicalNecessityItem medNecessityItem in Debridement.MedicalNecessityItems)
				{
					_medicalNecessityValues.Add((medNecessityItem.ItemText.ToLower() == "other") ? Debridement.MedicalNecessityItemOther : medNecessityItem.ItemText);
				}
			}

			((Label)(e.Item.FindControl("lblMedicalNecessity" + i))).Text = String.Join(", ", _medicalNecessityValues.ToArray());

          // Debridement Group                                
          StringBuilder sbDebridement = new StringBuilder();

          if (Debridement.TissueDebridedAdipose == true)
            sbDebridement.Append("Adipose, ");
          if (Debridement.TissueDebridedBone == true)
            sbDebridement.Append("Bone, ");
          if (Debridement.TissueDebridedCartilage == true)
            sbDebridement.Append("Cartilage, ");
          if (Debridement.TissueDebridedDermis == true)
            sbDebridement.Append("Dermis, ");
          if (Debridement.TissueDebridedEpidermis == true)
            sbDebridement.Append("Epidermis, ");
          if (Debridement.TissueDebridedFascia == true)
            sbDebridement.Append("Fascia, ");
          if (Debridement.TissueDebridedFat == true)
            sbDebridement.Append("Fat, ");
          if (Debridement.TissueDebridedHypergranulation == true)
            sbDebridement.Append("Hypergranulation, ");
          if (Debridement.TissueDebridedJointCapsule == true)
            sbDebridement.Append("Joint Capsule,");
          if (Debridement.TissueDebridedLigament == true)
            sbDebridement.Append("Ligament, ");
          if (Debridement.TissueDebridedMuscle == true)
            sbDebridement.Append("Muscle, ");
          if (Debridement.TissueDebridedSkin == true)
            sbDebridement.Append("Skin, ");
          if (Debridement.TissueDebridedSubcutaneous == true)
            sbDebridement.Append("Subcutaneous, ");
          if (Debridement.TissueDebridedTendon == true)
            sbDebridement.Append("Tendon, ");
          if (Debridement.TissueDebridedOther == true && Debridement.TissueDebridedOtherText.Length > 0)
            sbDebridement.Append(Debridement.TissueDebridedOtherText + ", ");

          ((Label)(e.Item.FindControl("lblDebrided" + i))).Text = sbDebridement.ToString().Trim(new char[] { ',', ' ' });


          // Debridement Devitalized Group
          sbDebridement = new StringBuilder();

          if (Debridement.TissueDebridedBiofilm == true)
            sbDebridement.Append("Biofilm, ");
          if (Debridement.TissueDebridedSkin == true)
            sbDebridement.Append("Callous/Skin, ");
          if (Debridement.TissueDebridedCallus == true)
            sbDebridement.Append("Callus, ");
          if (Debridement.TissueDebridedClots == true)
            sbDebridement.Append("Clots, ");
          if (Debridement.TissueDebridedEscharReadOnly == true)
            sbDebridement.Append("Eschar, ");
          if (Debridement.TissueDebridedExudate == true)
            sbDebridement.Append("Exudates, ");
          if (Debridement.TissueDebridedFibrin == true)
            sbDebridement.Append("Fibrin, ");
          if (Debridement.TissueDebridedNecroticEschar == true)
            sbDebridement.Append("Necrotic/Eschar, ");
          if (Debridement.TissueDebridedSlough == true)
            sbDebridement.Append("Slough, ");
          if (Debridement.TissueDebridedDevitalizedOther == true && Debridement.TissueDebridedDevitalizedOtherText.Length > 0)
            sbDebridement.Append(Debridement.TissueDebridedDevitalizedOtherText + ", ");

          ((Label)(e.Item.FindControl("lblDebridedDevitalized" + i))).Text = sbDebridement.ToString().Trim(new char[] { ',', ' ' });

          //Post debridement stuff.
          ((Label)(e.Item.FindControl("lblPLWD" + i))).Text = (Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(Debridement.PostDebridementLength, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)) + "x" + Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(Debridement.PostDebridementWidth, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)) + "x" + Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(Debridement.PostDebridementDepth, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)));

          if (((Label)(e.Item.FindControl("lblPLWD" + i))).Text == "xx")
            ((Label)(e.Item.FindControl("lblPLWD" + i))).Text = "";
          ((Label)(e.Item.FindControl("lblPostArea" + i))).Text = (Formatting.NullableFloatToString(CalculateSquareMeasurementFromHistoricSettings(Debridement.PostDebridementArea, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)));
          ((Label)(e.Item.FindControl("lblPercentDebrided" + i))).Text = (Formatting.NullableIntToString(Debridement.PercentageDebrided));
          ((Label)(e.Item.FindControl("lblPostVolume" + i))).Text = (Formatting.NullableFloatToString(CalculateCubicMeasurementFromHistoricSettings(Debridement.PostDebridementVolume, waData.WoundAssessment.UseCentimeters, Document.UseCentimeters.Value)));
          if (waData.WoundAssessment.WoundTypeCode == 1)
            ((Label)(e.Item.FindControl("lblPostStage" + i))).Text = Debridement.PostDebridementStage;

          var Instruments = new List<String>();
          Debridement.Instruments.ForEach(instrument => Instruments.Add(
            instrument.Instrument.ToLower() == "other" && Debridement.InstrumentOther.HasValue()
            ? String.Format("{0}({1})", instrument.Instrument, Debridement.InstrumentOther)
            : instrument.Instrument));
          ((Label)(e.Item.FindControl("lblInstrument" + i))).Text = String.Join(", ", Instruments.ToArray());

          ((Label)(e.Item.FindControl("lblBleeding" + i))).Text = Debridement.Bleeding;
          ((Label)(e.Item.FindControl("lblHemostasisAchieved" + i))).Text = Debridement.HemostasisAchieved;
          ((Label)(e.Item.FindControl("lblProceduralPain" + i))).Text = Debridement.ProceduralPain;
          ((Label)(e.Item.FindControl("lblPostProceduralPain" + i))).Text = Debridement.PostProceduralPain;
          ((Label)(e.Item.FindControl("lblDebTreatmentResponse" + i))).Text = Debridement.TreatmentResponse;
          ((Label)(e.Item.FindControl("lblDebTreatmentResponseReason" + i))).Text = Debridement.NegativeTreatmentResponseReason;
        }


        //All old assessments will have null for this new field.

        if (waData.WoundAssessment.HyperGranTreated != null)
          ((Label)(e.Item.FindControl("lblHyperGranulationTreatment" + i))).Text = waData.WoundAssessment.HyperGranTreated;

        ((Label)(e.Item.FindControl("lblParing" + i))).Text = waData.WoundAssessment.Paring;


        ((Label)(e.Item.FindControl("lblTemperature" + i))).Text = waData.WoundAssessment.Temperature;

        //Fix for DF 3652
        if (waData.WoundAssessment.Shiny.HasValue() && !assessmentsettings.HasSetting("WTNClient"))
          ((Label)(e.Item.FindControl("lblShiny" + i))).Text = waData.WoundAssessment.Shiny;
        else
          e.Item.FindControl("trShiny").Visible = false;

        if (this.CurrentFacility.Settings.HasSetting("PeriGroupTexture"))
        {
          if (waData.WoundAssessment.NormalTexture ?? false)
          {
            ((Label)(e.Item.FindControl("lblNormalTextureForPatient" + i))).Text = "Normal For Patient";
          }
          else
          {
            StringBuilder sbPeriTexture = new StringBuilder();

            if (waData.WoundAssessment.BrawnyIndurationCode == -1)
              sbPeriTexture.Append("Brawny Induration, ");
            if (waData.WoundAssessment.CellulitisCode == -1)
              sbPeriTexture.Append("Cellulitis, ");
            if (waData.WoundAssessment.EdemaCode == -1)
            {
                sbPeriTexture.Append("Edema");
                if (waData.WoundAssessment.EdemaNumericExtent.HasValue())
                    sbPeriTexture.Append(" (Numeric Extent: " + waData.WoundAssessment.EdemaNumericExtent + ")");
                sbPeriTexture.Append(",  ");
            }
            if (waData.WoundAssessment.ExcoriationCode == -1)
              sbPeriTexture.Append("Excoriation, ");
            if (waData.WoundAssessment.IndurationCode == -1)
              sbPeriTexture.Append("Induration, ");
            if (waData.WoundAssessment.NecroticTissueCode == -1)
              sbPeriTexture.Append("Necrotic Tissue, ");
            if (waData.WoundAssessment.CallusCode == -1)
              sbPeriTexture.Append("Callus, ");
            if (waData.WoundAssessment.CrepitusCode == -1)
              sbPeriTexture.Append("Crepitus, ");
            if (waData.WoundAssessment.FluctuanceCode == -1)
              sbPeriTexture.Append("Fluctuance, ");
            if (waData.WoundAssessment.FriableCode == -1)
              sbPeriTexture.Append("Friable, ");
            if (waData.WoundAssessment.RashCode == -1)
                sbPeriTexture.Append("Rash, ");
            if (waData.WoundAssessment.ShinyCode == -1)
                sbPeriTexture.Append("Shiny, ");
            if (waData.WoundAssessment.DenudedCode == -1)
                sbPeriTexture.Append("Denuded, ");
            if (waData.WoundAssessment.ScarringCode == -1)
                sbPeriTexture.Append("Scar Tissue, ");

            ((Label)(e.Item.FindControl("lblNormalTextureForPatient" + i))).Text = sbPeriTexture.ToString().Trim(new char[] { ',', ' ' });
          }
        }
        else
        {
          ((Label)(e.Item.FindControl("lblNormalTextureForPatient" + i))).Text = "";
        }

        if (this.CurrentFacility.Settings.HasSetting("PeriGroupMoisture"))
        {
          if (waData.WoundAssessment.NormalMoisture ?? false)
          {
            ((Label)(e.Item.FindControl("lblNormalMoistureForPatient" + i))).Text = "Normal For Patient";
          }
          else
          {
            StringBuilder sbPeriMoisture = new StringBuilder();

            if (waData.WoundAssessment.MacerationCode == -1)
              sbPeriMoisture.Append("Maceration, ");
            if (waData.WoundAssessment.MoistCode == -1)
              sbPeriMoisture.Append("Moist, ");
            if (waData.WoundAssessment.DryScalyCode == -1)
              sbPeriMoisture.Append("Dry/Scaly");
            string strMoistureString = sbPeriMoisture.ToString().Trim(new char[] { ',', ' ' });
            ((Label)(e.Item.FindControl("lblNormalMoistureForPatient" + i))).Text = strMoistureString;
          }
        }
        else
        {
          ((Label)(e.Item.FindControl("lblNormalMoistureForPatient" + i))).Text = "";
        }

        if (this.CurrentFacility.Settings.HasSetting("PeriGroupColorsPresent"))
        {
          if (waData.WoundAssessment.NormalColor ?? false)
          {
            ((Label)(e.Item.FindControl("lblNormalColorForPatient" + i))).Text = "Normal For Patient";
          }
          else
          {
            var PeriColor = new List<String>();

            if (waData.WoundAssessment.AtrophieBlancheCode == -1)
              PeriColor.Add("Atrophie Blanche");
            if (waData.WoundAssessment.CyanosisCode == -1)
              PeriColor.Add("Cyanosis");
            if (waData.WoundAssessment.EcchymosisCode == -1)
              PeriColor.Add("Ecchymosis");
            if (waData.WoundAssessment.ErythemaCode == -1)
              PeriColor.Add("Erythema");
            if (waData.WoundAssessment.HemosiderosisCode == -1)
              PeriColor.Add("Hemosiderin Staining");
            if (waData.WoundAssessment.MottledCode == -1)
              PeriColor.Add("Mottled");
            if (waData.WoundAssessment.PallorCode == -1)
              PeriColor.Add("Pallor");
            if (waData.WoundAssessment.RuborCode == -1)
              PeriColor.Add("Rubor");
            ((Label)(e.Item.FindControl("lblNormalColorForPatient" + i))).Text = String.Join(", ", PeriColor.ToArray());
          }
        }
        else
        {
          ((Label)(e.Item.FindControl("lblNormalColorForPatient" + i))).Text = "";
        }



        ((Label)(e.Item.FindControl("lblAdherentYellowSlough" + i))).Text = waData.WoundAssessment.AdherentYellowSlough;

        ((Label)(e.Item.FindControl("lblMoistYellowSlough" + i))).Text = waData.WoundAssessment.MoistYellowSlough;

        ((Label)(e.Item.FindControl("lblSlough" + i))).Text = waData.WoundAssessment.Slough;

        ((Label)(e.Item.FindControl("lblDryBlackEschar" + i))).Text = waData.WoundAssessment.DryBlackEschar;

        ((Label)(e.Item.FindControl("lblBogginess" + i))).Text = waData.WoundAssessment.Bogginess;

        ((Label)(e.Item.FindControl("lblDryEscharFluctuance" + i))).Text = waData.WoundAssessment.DryEscharFluctuance;

        ((Label)(e.Item.FindControl("lblMoistBlackEschar" + i))).Text = waData.WoundAssessment.MoistBlackEschar;

        ((Label)(e.Item.FindControl("lblEschar" + i))).Text = waData.WoundAssessment.Eschar;

        // Granulation Group Items

        StringBuilder sbGranulation = new StringBuilder();

        string temp = waData.WoundAssessment.RedGranulation;
        if (temp != "")
          sbGranulation.Append(temp + ", ");
        temp = waData.WoundAssessment.GranulationTexture;
        if (temp != "")
          sbGranulation.Append(temp + ", ");
        temp = waData.WoundAssessment.GranulationColorGrey;
        if (temp == "Yes")
          sbGranulation.Append("Grey, ");
        temp = waData.WoundAssessment.GranulationColorPink;
        if (temp == "Yes")
          sbGranulation.Append("Pink, ");
        temp = waData.WoundAssessment.GranulationColorRed;
        if (temp == "Yes")
          sbGranulation.Append("Red");
        ((Label)(e.Item.FindControl("lblGranulation" + i))).Text = sbGranulation.ToString().Trim(new char[] { ',', ' ' });

		StringBuilder sbNonGranulation = new StringBuilder();
		List<string> listNonGranulation = new List<string>();

		if (waData.WoundAssessment.NonGranulation.HasValue())
		{
			sbNonGranulation.Append(waData.WoundAssessment.NonGranulation + ", ");
		}

		if (waData.WoundAssessment.NonGranulationBiofilm.HasValue() && (YesNoValue)waData.WoundAssessment.NonGranulationBiofilmCode == YesNoValue.Yes)
		{
			sbNonGranulation.Append("Biofilm, ");
		}

		if (waData.WoundAssessment.NonGranulationDessicated.HasValue() && (YesNoValue)waData.WoundAssessment.NonGranulationDessicatedCode == YesNoValue.Yes)
		{
			sbNonGranulation.Append("Desiccated");
		}

		((Label)(e.Item.FindControl("lblNonGranulation" + i))).Text = sbNonGranulation.ToString().TrimEnd(',', ' ');

        if (waData.WoundAssessment.EpithializationCode != null)
          ((Label)(e.Item.FindControl("lblEpithelialization" + i))).Text = waData.WoundAssessment.Epithialization;

        // Exposed structure group

        StringBuilder sbExposedStructure = new StringBuilder();

        if (waData.WoundAssessment.ExposedTendonCode == -1)
          sbExposedStructure.Append("Tendon, ");
        if (waData.WoundAssessment.ExposedLigamentCode == -1)
          sbExposedStructure.Append("Ligament, ");
        if (waData.WoundAssessment.ExposedMuscleCode == -1)
          sbExposedStructure.Append("Muscle, ");
        if (waData.WoundAssessment.ExposedJointCode == -1)
          sbExposedStructure.Append("Joint, ");
        if (waData.WoundAssessment.ExposedBoneCode == -1)
        {
            sbExposedStructure.Append("Bone");
            if (waData.WoundAssessment.SuspectedOsteomyelitis.HasValue())
                sbExposedStructure.Append( " - Suspected Osteomyelitis: " + waData.WoundAssessment.SuspectedOsteomyelitis + ", " );
            else
                sbExposedStructure.Append(", ");
        }
        if (waData.WoundAssessment.CapsuleExposedCode == -1)
            sbExposedStructure.Append("Capsule, ");
        if (waData.WoundAssessment.ExposedAdiposeCode == -1)
            sbExposedStructure.Append("Adipose, ");

        if (waData.WoundAssessment.LimitedBreakdownOfSkinCode == -1)
        {
            if (rowData.Version < 3)
                sbExposedStructure.Append("Limited by Breakdown of Skin, ");
            else
                sbExposedStructure.Append("Limited to Breakdown of Skin, ");
        }

        ((Label)(e.Item.FindControl("lblExposed" + i))).Text = sbExposedStructure.ToString().Trim(new char[] { ',', ' ' });

            StringBuilder sbExposedStructuresNecrosis = new StringBuilder();

            if (waData.WoundAssessment.ExposedTendonNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Tendon, ");
            if (waData.WoundAssessment.ExposedLigamentNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Ligament, ");
            if (waData.WoundAssessment.ExposedMuscleNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Muscle, ");
            if (waData.WoundAssessment.ExposedJointNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Joint, ");
            if (waData.WoundAssessment.ExposedBoneNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Bone, ");
            if (waData.WoundAssessment.CapsuleExposedNecrosisCode == -1 && CurrentFacility.Settings.HasSetting("CapsuleExposed"))
              sbExposedStructuresNecrosis.Append("Capsule, ");
            if (waData.WoundAssessment.ExposedAdiposeNecrosisCode == -1)
              sbExposedStructuresNecrosis.Append("Adipose, ");

            ((Label)(e.Item.FindControl("lblExposedNecrosis" + i))).Text = sbExposedStructuresNecrosis.ToString().Trim(new char[] { ',', ' ' });

        ((Label)(e.Item.FindControl("lblLowerExtremityEdema" + i))).Text = waData.WoundAssessment.LowerExtremityEdema;
        ((Label)(e.Item.FindControl("lblImmobility" + i))).Text = waData.WoundAssessment.Immobility;
        ((Label)(e.Item.FindControl("lblProtectiveSensation" + i))).Text = waData.WoundAssessment.ProtectiveSensation;
        ((Label)(e.Item.FindControl("lblInadequateNutrition" + i))).Text = waData.WoundAssessment.InadequateNutrition;
        ((Label)(e.Item.FindControl("lbldecreasedPerfusion" + i))).Text = waData.WoundAssessment.DecreasedPerfusion;
        ((Label)(e.Item.FindControl("lblAssessmentNotes" + i))).Text = waData.WoundAssessment.Notes;
        ((Label)(e.Item.FindControl("lblGeneralCompliance" + i))).Text = waData.WoundAssessment.GeneralCompliance;
        ((Label)(e.Item.FindControl("lblCompression" + i))).Text = waData.WoundAssessment.ComplianceCompression;
        ((Label)(e.Item.FindControl("lblDiet" + i))).Text = waData.WoundAssessment.ComplianceDiet;
        ((Label)(e.Item.FindControl("lblDressingChanges" + i))).Text = waData.WoundAssessment.ComplianceDressing;
        ((Label)(e.Item.FindControl("lblExercise" + i))).Text = waData.WoundAssessment.ComplianceExercise;
        ((Label)(e.Item.FindControl("lblLimbElevation" + i))).Text = waData.WoundAssessment.ComplianceLimb;
        ((Label)(e.Item.FindControl("lblMedication" + i))).Text = waData.WoundAssessment.ComplianceMedication;
        ((Label)(e.Item.FindControl("lblOffLoadingProtection" + i))).Text = waData.WoundAssessment.ComplianceOffload;
        ((Label)(e.Item.FindControl("lblSmokingCessation" + i))).Text = waData.WoundAssessment.ComplianceSmoking;
        ((Label)(e.Item.FindControl("lblWoundVisits" + i))).Text = waData.WoundAssessment.ComplianceWoundVisits;
        ((Label)(e.Item.FindControl("lblHBOVisits" + i))).Text = waData.WoundAssessment.ComplianceHBOVisits;
        ((Label)(e.Item.FindControl("lblOther" + i))).Text = waData.WoundAssessment.ComplianceOther;

        StringBuilder sbAdvancedProducts = new StringBuilder();
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.AdvancedProduct li in waData.WoundAssessment.ProductsUsed)
        {
          if (!String.IsNullOrEmpty(li.AdvancedProductName))
            sbAdvancedProducts.Append(li.AdvancedProductName + ", ");
        }
        ((Label)(e.Item.FindControl("lblAdvancedProducts" + i))).Text = sbAdvancedProducts.ToString().Trim(new char[] { ',', ' ' });

        BuildWoundPhotos(waData.WoundAssessment, i, e);
      }

      #endregion

      int insertOffset = this._multipleLocationsStartingRow;
      //MultiWoundChartLocationMaker maker = new MultiWoundChartLocationMaker(CurrentFacilitySettings.Measurement,
      //                                                                      this.strLengthUnit,
      //                                                                      (HtmlTable)e.Item.FindControl("tblWounds"),
      //                                                                      new MultiWoundChartLocationMaker.GetCodeValue(Facility.GetCodeValue));

      if (this._showTunnelingLocations)
      {
        insertOffset += AddTunnelingLocationDescriptions(insertOffset, rowData.WoundChartInfo, this._additionalTunneling, (HtmlTable)e.Item.FindControl("tblWounds"), Measurement, this.strLengthUnit);
      }

      insertOffset++;  //offset fo the undermining label
      if (this._showUnderminingLocations)
      {
        insertOffset += AddUndermingLocationDescriptions(insertOffset, rowData.WoundChartInfo, this._additionalUndermining, (HtmlTable)e.Item.FindControl("tblWounds"), Measurement, this.strLengthUnit);
      }

      insertOffset++;
      if (this._showSinusTractLocations)
      {
        insertOffset += AddSinusTractLocationDescriptions(insertOffset, rowData.WoundChartInfo, this._additionalSinusTract, (HtmlTable)e.Item.FindControl("tblWounds"), Measurement, this.strLengthUnit);
      }

      if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        ProcessPrintAllQuestions(e);
	  else
	  {
		  if (!settings.HasSetting("AccelecareClient"))
		  {
			  ((HtmlTableRow)e.Item.FindControl("trNonGranulation")).Visible = false;
			  ((HtmlTableRow)e.Item.FindControl("trMedicalNecessity")).Visible = false;
		  }
		  else
		  {
			  if (!settings.HasSetting("MedicalNecessity"))
				  ((HtmlTableRow)e.Item.FindControl("trMedicalNecessity")).Visible = false;
		  }
	  }
    }
  }


  private static string GetWTNSignsSymptoms(WoundAssessmentDocument waData)
  {
      StringBuilder sbWTNSignsSymptoms = new StringBuilder();
      if (waData.SSAbscess == true)
          sbWTNSignsSymptoms.Append("Abcess, ");
      if (waData.SSInflammationExtendingToBone == true)
          sbWTNSignsSymptoms.Append("Inflammation extending to bone, ");
      if (waData.SSPoorlyDefinedErythemalBorder == true)
          sbWTNSignsSymptoms.Append("Poorly defined erythemal border - erythema disproportionate to wound size - red streaks extending from wound, ");
      if (waData.SSWarmthExtendingBeyondLocalPeriWound == true)
          sbWTNSignsSymptoms.Append("Warmth extending beyond local peri-wound, ");
      if (waData.SSFever == true)
          sbWTNSignsSymptoms.Append("Fever, ");
      if (waData.SSIncreasedEdema == true)
          sbWTNSignsSymptoms.Append("Increased edema, swelling disproportionate to wound size or induration, ");
      if (waData.SSNewOnset == true)
          sbWTNSignsSymptoms.Append("New onset or increase in pain, ");
      if (waData.SSMalaise == true)
          sbWTNSignsSymptoms.Append("Malaise or general feeling or being unwell, ");
      if (waData.SSDrainageDisproportionate == true)
          sbWTNSignsSymptoms.Append("Drainage disproportionate to wound size or increase in drainage, ");
      if (waData.SSDrainageThick == true)
          sbWTNSignsSymptoms.Append("Drainage thick, purulent or cream consistency, ");
      if (waData.SSFoulWoundOdor == true)
          sbWTNSignsSymptoms.Append("Foul wound odor that persists after wound cleansing, ");
      if (waData.SSWoundStalling == true)
          sbWTNSignsSymptoms.Append("Wound stalling or increase in size, ");
      if (waData.SSPocketing == true)
          sbWTNSignsSymptoms.Append("Pocketing of wound base, ");
      if (waData.SSChangesInGranulationTissue == true)
          sbWTNSignsSymptoms.Append("Changes in granulation tissue: decreased amount, friable, hypergranulation (cobblestone appearance), color change, ");
      if (waData.SSInfectionSeverity.HasValue())
          sbWTNSignsSymptoms.Append("Infection Severity: " + waData.SSInfectionSeverity + ", ");
      if (waData.SSOther == true)
      {
          sbWTNSignsSymptoms.Append("Other");
          if (waData.SSOtherDescription.HasValue())
              sbWTNSignsSymptoms.Append(": " + waData.SSOtherDescription + ", ");
      }

      return sbWTNSignsSymptoms.ToString().Trim(new char[] { ',', ' ' });
  }

  private void ProcessPrintAllQuestions(RepeaterItemEventArgs e)
  {

    if (!ShowAdherentYellowSlough)
    {
      ShowAdherentYellowSlough = !Methods.ControlIsEmpty(e.Item.FindControl("trAdherentYellowSlough"));
    }
    if (!ShowAdvancedProducts)
    {
      ShowAdvancedProducts = !Methods.ControlIsEmpty(e.Item.FindControl("trAdvancedProducts"));
    }
    if (!ShowArea)
    {
      ShowArea = !Methods.ControlIsEmpty(e.Item.FindControl("trArea"));
    }
    if (CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_SHOW_TISSUE_ANALYTICS_AREA));
    {
        e.Item.FindControl("trTaArea").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trTaArea"));
    }
    if (!ShowAssessmentNotes)
    {
      ShowAssessmentNotes = !Methods.ControlIsEmpty(e.Item.FindControl("trAssessmentNotes"));
    }
    if (!ShowBleeding)
    {
      ShowBleeding = !Methods.ControlIsEmpty(e.Item.FindControl("trBleeding"));
    }
    if (!ShowColor)
    {
      ShowColor = !Methods.ControlIsEmpty(e.Item.FindControl("trColor"));
    }
    if (!ShowCompression)
    {
      ShowCompression = !Methods.ControlIsEmpty(e.Item.FindControl("trCompression"));
    }
    if (!ShowCultureSent)
    {
      ShowCultureSent = !Methods.ControlIsEmpty(e.Item.FindControl("trCultureSent"));
    }
    if (!ShowAquiredAtFacility)
    {
      ShowAquiredAtFacility = !Methods.ControlIsEmpty(e.Item.FindControl("trAquiredAtFacility"));
    }
    if (!ShowDateAquired)
    {
      ShowDateAquired = !Methods.ControlIsEmpty(e.Item.FindControl("trDateAquired"));
    }
    if (!ShowDateCultureSent)
    {
      ShowDateCultureSent = !Methods.ControlIsEmpty(e.Item.FindControl("trDateCultureSent"));
    }
    if (!ShowDateNotifiedDietary)
    {
      ShowDateNotifiedDietary = !Methods.ControlIsEmpty(e.Item.FindControl("trDateNotifiedDietary"));
    }
    if (!ShowDateNotifiedFamily)
    {
      ShowDateNotifiedFamily = !Methods.ControlIsEmpty(e.Item.FindControl("trDateNotifiedFamily"));
    }
    if (!ShowDateNotifiedPhysician)
    {
      ShowDateNotifiedPhysician = !Methods.ControlIsEmpty(e.Item.FindControl("trDateNotifiedPhysician"));
    }
    if (!ShowDebLevel)
    {
      ShowDebLevel = !Methods.ControlIsEmpty(e.Item.FindControl("trDebLevel"));
    }
    if (!ShowDebridement)
    {
      ShowDebridement = !Methods.ControlIsEmpty(e.Item.FindControl("trDebridement"));
    }
    if (!ShowDebridementArea)
    {
      ShowDebridementArea = !Methods.ControlIsEmpty(e.Item.FindControl("trAreaMeasurement"));
    }
    if (!ShowDebridementInstrument)
    {
      ShowDebridementInstrument = !Methods.ControlIsEmpty(e.Item.FindControl("trDebridementInstrument"));
    }
    if (!ShowDecreasedPerfusion)
    {
      ShowDecreasedPerfusion = !Methods.ControlIsEmpty(e.Item.FindControl("trDecreasedPerfusion"));
    }
    if (!ShowDiet)
    {
      ShowDiet = !Methods.ControlIsEmpty(e.Item.FindControl("trDiet"));
    }
    if (!ShowDressingChanges)
    {
      ShowDressingChanges = !Methods.ControlIsEmpty(e.Item.FindControl("trDressingChanges"));
    }
    if (!ShowDryBlackEschar)
    {
      ShowDryBlackEschar = !Methods.ControlIsEmpty(e.Item.FindControl("trDryBlackEschar"));
    }
    if (!ShowBogginess)
    {
        ShowBogginess = !Methods.ControlIsEmpty(e.Item.FindControl("trBogginess"));
    }
    if (!ShowDryEscharFluctuance)
    {
        ShowDryEscharFluctuance = !Methods.ControlIsEmpty(e.Item.FindControl("trDryEscharFluctuance"));
    }
    if (!ShowEpithelialization)
    {
      ShowEpithelialization = !Methods.ControlIsEmpty(e.Item.FindControl("trEpithelialization"));
    }
    if (!ShowEschar)
    {
      ShowEschar = !Methods.ControlIsEmpty(e.Item.FindControl("trEschar"));
    }
    if (!ShowExercise)
    {
      ShowExercise = !Methods.ControlIsEmpty(e.Item.FindControl("trExercise"));
    }
    if (!ShowExposedStructure)
    {
      ShowExposedStructure = !Methods.ControlIsEmpty(e.Item.FindControl("trExposedStructure"));
    }
    if (!ShowExposedStructureNecrosis)
    {
      ShowExposedStructureNecrosis = !Methods.ControlIsEmpty(e.Item.FindControl("trExposedStructuresNecrosis"));
    }
    if (!ShowExudateAmount)
    {
      ShowExudateAmount = !Methods.ControlIsEmpty(e.Item.FindControl("trExudateAmount"));
    }
    if (!ShowPushScore)
    {
      ShowPushScore = !Methods.ControlIsEmpty(e.Item.FindControl("trPushScore"));
    }
    if (!ShowPushTissueType)
    {
      ShowPushTissueType = !Methods.ControlIsEmpty(e.Item.FindControl("trPushTissueType"));
    }
    if (!ShowExudateType)
    {
      ShowExudateType = !Methods.ControlIsEmpty(e.Item.FindControl("trExudateType"));
    }
    if (!ShowGeneralCompliance)
    {
      ShowGeneralCompliance = !Methods.ControlIsEmpty(e.Item.FindControl("trGeneralCompliance"));
    }
    if (!ShowGranulation)
    {
      ShowGranulation = !Methods.ControlIsEmpty(e.Item.FindControl("trGranulation"));
    }
	if (!ShowNonGranulation)
	{
		ShowNonGranulation = !Methods.ControlIsEmpty(e.Item.FindControl("trNonGranulation"));
		e.Item.FindControl("trNonGranulation").Visible = ShowNonGranulation;  
	}
    if (!ShowHBOVisits)
    {
      ShowHBOVisits = !Methods.ControlIsEmpty(e.Item.FindControl("trHBOVisits"));
    }
    if (!ShowHemostasisAchieved)
    {
      ShowHemostasisAchieved = !Methods.ControlIsEmpty(e.Item.FindControl("trHemostasisAchieved"));
    }
    if (!ShowHypergranulated)
    {
      ShowHypergranulated = !Methods.ControlIsEmpty(e.Item.FindControl("trHypergranulated"));
    }
    if (!ShowHyperGranulationTreatment)
    {
      ShowHyperGranulationTreatment = !Methods.ControlIsEmpty(e.Item.FindControl("trHyperGranulationTreatment"));
    }
    if (!ShowImmobility)
    {
      ShowImmobility = !Methods.ControlIsEmpty(e.Item.FindControl("trImmobility"));
    }
    if (!ShowInadequateNutrition)
    {
      ShowInadequateNutrition = !Methods.ControlIsEmpty(e.Item.FindControl("trInadequateNutrition"));
    }
    if (!ShowLengthWidthDepth)
    {
      ShowLengthWidthDepth = !Methods.ControlIsEmpty(e.Item.FindControl("trLengthWidthDepth"));
    }
    if (!ShowLimbElevation)
    {
      ShowLimbElevation = !Methods.ControlIsEmpty(e.Item.FindControl("trLimbElevation"));
    }
    if (!ShowLocalPulse)
    {
      ShowLocalPulse = !Methods.ControlIsEmpty(e.Item.FindControl("trLocalPulse"));
    }
    if (!ShowLocation)
    {
      ShowLocation = !Methods.ControlIsEmpty(e.Item.FindControl("trLocation"));
    }
    if (!ShowLowerExtremityEdema)
    {
      ShowLowerExtremityEdema = !Methods.ControlIsEmpty(e.Item.FindControl("trLowerExtremityEdema"));
    }
    if (!ShowMedication)
    {
      ShowMedication = !Methods.ControlIsEmpty(e.Item.FindControl("trMedication"));
    }
    if (!ShowMoistBlackEschar)
    {
      ShowMoistBlackEschar = !Methods.ControlIsEmpty(e.Item.FindControl("trMoistBlackEschar"));
    }
    if (!ShowMoistYellowSlough)
    {
      ShowMoistYellowSlough = !Methods.ControlIsEmpty(e.Item.FindControl("trMoistYellowSlough"));
    }
    if (!ShowNormalColorForPatient)
    {
      ShowNormalColorForPatient = !Methods.ControlIsEmpty(e.Item.FindControl("trNormalColorForPatient"));
    }
    if (!ShowNormalTextureForPatient)
    {
      ShowNormalTextureForPatient = !Methods.ControlIsEmpty(e.Item.FindControl("trNormalTextureForPatient"));
    }
    if (!ShowOdor)
    {
      ShowOdor = !Methods.ControlIsEmpty(e.Item.FindControl("trOdor"));
    }
    if (!ShowOffLoadingProtection)
    {
      ShowOffLoadingProtection = !Methods.ControlIsEmpty(e.Item.FindControl("trOffLoadingProtection"));
    }
    if (!ShowOther)
    {
      ShowOther = !Methods.ControlIsEmpty(e.Item.FindControl("trOther"));
    }
    if (!ShowPain)
    {
      ShowPain = !Methods.ControlIsEmpty(e.Item.FindControl("trPain"));
    }
    if (!ShowPainControl)
    {
      ShowPainControl = !Methods.ControlIsEmpty(e.Item.FindControl("trPainControl"));
    }
    if (!ShowParing)
    {
      ShowParing = !Methods.ControlIsEmpty(e.Item.FindControl("trParing"));
    }
    if (!ShowPostProcPain)
    {
      ShowPostProcPain = !Methods.ControlIsEmpty(e.Item.FindControl("trPostProcPain"));
    }
    if (!ShowProcPain)
    {
      ShowProcPain = !Methods.ControlIsEmpty(e.Item.FindControl("trProcPain"));
    }
    if (!ShowProtectiveSensation)
    {
      ShowProtectiveSensation = !Methods.ControlIsEmpty(e.Item.FindControl("trProtectiveSensation"));
    }
    if (!ShowShiny)
    {
      ShowShiny = !Methods.ControlIsEmpty(e.Item.FindControl("trShiny"));
    }
    if (!ShowSinusTract)
    {
      ShowSinusTract = !Methods.ControlIsEmpty(e.Item.FindControl("trSinusTract"));
    }
    if (!ShowSlough)
    {
      ShowSlough = !Methods.ControlIsEmpty(e.Item.FindControl("trSlough"));
    }
    if (!ShowSmokingCessation)
    {
      ShowSmokingCessation = !Methods.ControlIsEmpty(e.Item.FindControl("trSmokingCessation"));
    }
    if (!ShowSSOfInfection)
    {
      ShowSSOfInfection = !Methods.ControlIsEmpty(e.Item.FindControl("trSSOfInfection"));
    }
    if (!ShowStatus)
    {
      ShowStatus = !Methods.ControlIsEmpty(e.Item.FindControl("trStatus"));
    }
    if (!ShowTemperature)
    {
      ShowTemperature = !Methods.ControlIsEmpty(e.Item.FindControl("trTemperature"));
    }
    if (!ShowTimeOutTaken)
    {
      ShowTimeOutTaken = !Methods.ControlIsEmpty(e.Item.FindControl("trTimeOutTaken"));
    }
	  if (!ShowMedicalNecessity)
	  {
		  ShowMedicalNecessity = !Methods.ControlIsEmpty(e.Item.FindControl("trMedicalNecessity"));
		  e.Item.FindControl("trMedicalNecessity").Visible = ShowMedicalNecessity;
	  }
    if (!ShowTissueDebrided)
    {
      ShowTissueDebrided = !Methods.ControlIsEmpty(e.Item.FindControl("trTissueDebrided"));
    }
    if (!ShowTissueDebridedDevitalized)
    {
      ShowTissueDebridedDevitalized = !Methods.ControlIsEmpty(e.Item.FindControl("trTissueDebridedDevitalized"));
    }
    if (!ShowDebTreatmentResponse)
    {
      ShowDebTreatmentResponse = !Methods.ControlIsEmpty(e.Item.FindControl("trDebTreatmentResponse"));
    }
    if (!ShowDebTreatmentResponseReason)
    {
      ShowDebTreatmentResponseReason = !Methods.ControlIsEmpty(e.Item.FindControl("trDebTreatmentResponseReason"));
    }
    if (!ShowTreatment)
    {
      ShowTreatment = !Methods.ControlIsEmpty(e.Item.FindControl("trTreatment"));
    }
    if (!ShowTreatmentDuration)
    {
      ShowTreatmentDuration = !Methods.ControlIsEmpty(e.Item.FindControl("trTreatmentDuration"));
    }
    if (!ShowTreatmentResponse)
    {
      ShowTreatmentResponse = !Methods.ControlIsEmpty(e.Item.FindControl("trTreatmentResponse"));
    }
    if (!ShowTunneling)
    {
      ShowTunneling = !Methods.ControlIsEmpty(e.Item.FindControl("trTunneling"));
    }
    if (!ShowTunnelingOrUndermining)
    {
      ShowTunnelingOrUndermining = !Methods.ControlIsEmpty(e.Item.FindControl("trTunnelingOrUndermining"));
    }
    if (!ShowTunnelingOrUnderminingDistance)
    {
      ShowTunnelingOrUnderminingDistance = !Methods.ControlIsEmpty(e.Item.FindControl("trTunnelingOrUnderminingDistance"));
    }
    if (!ShowTunnelingOrUnderminingPosition)
    {
      ShowTunnelingOrUnderminingPosition = !Methods.ControlIsEmpty(e.Item.FindControl("trTunnelingOrUnderminingPosition"));
    }
    if (!ShowUndermining)
    {
      ShowUndermining = !Methods.ControlIsEmpty(e.Item.FindControl("trUndermining"));
    }
    if (!ShowVolume)
    {
      ShowVolume = !Methods.ControlIsEmpty(e.Item.FindControl("trVolume"));
    }
    if (!ShowWoundMargin)
    {
      ShowWoundMargin = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundMargin"));
    }
    if (!ShowWoundNumbers)
    {
      ShowWoundNumbers = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundNumbers"));
    }
    if (!ShowWoundEncounter)
    {
        ShowWoundEncounter = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundEncounter"));
    }
    if (!ShowWoundProgress)
    {
      ShowWoundProgress = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundProgress"));
    }
    if (!ShowWoundVisits)
    {
      ShowWoundVisits = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundVisits"));
    }
    if (!ShowPostLengthWidthDepth)
    {
      ShowPostLengthWidthDepth = !Methods.ControlIsEmpty(e.Item.FindControl("trPostLengthWidthDepth"));
    }
    if (!ShowPostArea)
    {
      ShowPostArea = !Methods.ControlIsEmpty(e.Item.FindControl("trPostArea"));
    }
    if (!ShowPostVolume)
    {
      ShowPostVolume = !Methods.ControlIsEmpty(e.Item.FindControl("trPostVolume"));
    }
    if (!ShowPostStage)
    {
      ShowPostStage = !Methods.ControlIsEmpty(e.Item.FindControl("trPostStage"));
    }
    if(!ShowWoundCondition)
    {
        ShowWoundCondition = !Methods.ControlIsEmpty(e.Item.FindControl("trWoundCondition"));
    }
    if(!ShowBWATScore)
        ShowBWATScore = !Methods.ControlIsEmpty(e.Item.FindControl("divBWATScore"));
    if(!ShowDepthDescription)
        ShowDepthDescription = !Methods.ControlIsEmpty(e.Item.FindControl("divDepthDescription"));
    if(!ShowEdges)
        ShowEdges = !Methods.ControlIsEmpty(e.Item.FindControl("divEdges"));
    if(!ShowNecroticTissueType)
        ShowNecroticTissueType = !Methods.ControlIsEmpty(e.Item.FindControl("divNecroticTissueType"));
    if(!ShowNecroticTissueAmount)
        ShowNecroticTissueAmount = !Methods.ControlIsEmpty(e.Item.FindControl("divNecroticTissueAmount"));
    if(!ShowSkinColorSurroundingWound)
        ShowSkinColorSurroundingWound = !Methods.ControlIsEmpty(e.Item.FindControl("divSkinColorSurroundingWound"));
    if(!ShowPeripheralTissueEdema)
        ShowPeripheralTissueEdema = !Methods.ControlIsEmpty(e.Item.FindControl("divPeripheralTissueEdema"));
    if(!ShowPeripheralTissueInduration)
        ShowPeripheralTissueInduration = !Methods.ControlIsEmpty(e.Item.FindControl("divPeripheralTissueInduration"));
    if(!ShowGranulationTissueType)
        ShowGranulationTissueType = !Methods.ControlIsEmpty(e.Item.FindControl("divGranulationTissueType"));
  }

  private void BuildWoundPhotos(WoundAssessmentDocument WoundAssessmentData, int columnNumber, RepeaterItemEventArgs e)
  {
    bool hasPhotos = false;
    PlaceHolder phPhotos = (PlaceHolder)e.Item.FindControl("Photos" + columnNumber);

    if (WoundAssessmentData.Photos.Count > 0)
    {
      foreach (string Photo in WoundAssessmentData.Photos)
      {
        //Single photo, for a record inherited from the legacy asp system.
        hasPhotos = true;
        HtmlImage photo = new HtmlImage();
        phPhotos.Controls.Add(photo);
      
        photo.Src = _imageUrlService.GetImageHandlerUrl(Photo, WoundAssessmentData.PhotoType, CurrentFacility.FacilityID, true);
        photo.Style["width"] = "160px";
      }
    }
    
    if (!hasPhotos)
    {
      HtmlGenericControl noPhotosText = new HtmlGenericControl("div");
      noPhotosText.Attributes["style"] = "margin: 5px auto 0 auto;";
      noPhotosText.InnerText = "No Photos";
      phPhotos.Controls.Add(noPhotosText);
    }
  }

  private void CustomizeFormForFacilityPreferences(RepeaterItemEventArgs e)
  {
    // Get the facility settings that were in place on the date the visit form was added.         

    string measurementUnit =  Document.UseCentimeters.Value ? "cm" : "mm";
    strLengthUnit = " (" + measurementUnit + ")";
    strAreaUnit = " (sq " + measurementUnit + ") based on " + ((CurrentFacility.Settings.HasSetting("UseRectangleForArea")) ? "L*W" : "&pi;*(L*W)/4");
    strVolumeUnit = " (" + measurementUnit + "&#179;) based on Area*D";
    if(Document.Version.HasValue && Document.Version.Value >= 2)
    {
      taAreaLabel = "Tissue Analytics Area: (sq cm)";
    } 
    else
    {
      taAreaLabel = "Tissue Analytics Measured Area: (sq cm)";
    }

    e.Item.FindControl("trCompression").Visible = CurrentFacility.Settings.HasSetting("Compression");


    if (!CurrentFacility.Settings.HasSetting("TreatmentDuration"))
      e.Item.FindControl("trTreatmentDuration").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("Hypergranulated"))
    {
      e.Item.FindControl("trHypergranulated").Visible = false;
      //e.Item.FindControl("trHyperGranulationTreated").Visible = false;
    }

    if (!CurrentFacility.Settings.HasSetting("WTNClient"))
    {
        e.Item.FindControl("trBogginess").Visible = false;
        e.Item.FindControl("trDryEscharFluctuance").Visible = false;
    }

    if (CurrentFacility.Settings.HasSetting("WoundLocationAndEtiologyDefaults"))
    {
        e.Item.FindControl("trPrimaryWoundEtiologyType").Visible = true;
        if (CurrentFacility.Settings.HasSetting("AWP"))
        {
            ((Label)e.Item.FindControl("lblPrimaryWoundEtiologyTypeText")).Text = "Primary Etiology:";
        }
    }

    #region Wound Measurements

    //Tunneling Or Undermining
    if (!CurrentFacility.Settings.HasSetting("Tunneling") || !CurrentFacility.Settings.HasSetting("Undermining"))
    {
      e.Item.FindControl("trTunnelingOrUndermining").Visible = false;
      e.Item.FindControl("trTunnelingOrUnderminingPosition").Visible = false;
      e.Item.FindControl("trTunnelingOrUnderminingDistance").Visible = false;
    }
    else if (!CurrentFacility.Settings.HasSetting("TunnelingUnderminingDescription"))
    {
      e.Item.FindControl("trTunnelingOrUnderminingPosition").Visible = false;
      e.Item.FindControl("trTunnelingOrUnderminingDistance").Visible = false;
    }

    //Tunneling
    if (!CurrentFacility.Settings.HasSetting("Tunneling"))
    {
      e.Item.FindControl("trTunneling").Visible = false;
      _showTunnelingLocations = false;
    }
    else if (!CurrentFacility.Settings.HasSetting("TunnelingDescription"))
    {
      _showTunnelingLocations = false;
    }

    if (!CurrentFacility.Settings.HasSetting("AdditionalTunnelingLocations"))
    {
      _additionalTunneling = false;
    }

    //Undermining
    if (!CurrentFacility.Settings.HasSetting("Undermining"))
    {
      e.Item.FindControl("trUndermining").Visible = false;
      _showUnderminingLocations = false;
    }
    else if (!CurrentFacility.Settings.HasSetting("UnderminingDescription"))
    {
      _showUnderminingLocations = false;
    }

    if (!CurrentFacility.Settings.HasSetting("AdditionalUnderminingLocations"))
    {
      _additionalUndermining = false;
    }

    //Sinus Tract
    if (!CurrentFacility.Settings.HasSetting("SinusTract"))
    {
      e.Item.FindControl("trSinusTract").Visible = false;
      _showSinusTractLocations = false;
    }
    else if (!CurrentFacility.Settings.HasSetting("SinusTractDescription"))
    {
      _showSinusTractLocations = false;
    }

    if (!CurrentFacility.Settings.HasSetting("AdditionalSinusTractLocations"))
    {
      _additionalSinusTract = false;
    }

    #endregion

    #region Wound Details

    if (!CurrentFacility.Settings.HasSetting("WoundProgress"))
      e.Item.FindControl("trWoundProgress").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("ExudateType") && !CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment"))
      e.Item.FindControl("trExudateType").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("PushTool"))
      e.Item.FindControl("trPushScore").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("PushTool"))
      e.Item.FindControl("trPushTissueType").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("Color"))
      e.Item.FindControl("trColor").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("CultureSent"))
      e.Item.FindControl("trCultureSent").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("DateSent"))
      e.Item.FindControl("trDateCultureSent").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("SystematicInfection"))
      e.Item.FindControl("trSSOfInfection").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("LocalPulse"))
      e.Item.FindControl("trLocalPulse").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("Odor"))
      e.Item.FindControl("trOdor").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("Pain"))
      e.Item.FindControl("trPain").Visible = false;
    if (!CurrentFacility.Settings.HasSetting("WoundMargin"))
      e.Item.FindControl("trWoundMargin").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("Notifications"))
    {
      e.Item.FindControl("trDateNotifiedDietary").Visible = false;
      e.Item.FindControl("trDateNotifiedFamily").Visible = false;
      e.Item.FindControl("trDateNotifiedPhysician").Visible = false;
    }


    if (!CurrentFacility.Settings.HasSetting("TreatmentResponse"))
      e.Item.FindControl("trTreatmentResponse").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("Treatment"))
      e.Item.FindControl("trTreatment").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("Debridement"))
      e.Item.FindControl("trDebridement").Visible = false;


    if (!CurrentFacility.Settings.HasSetting("ExpandedDebridement"))
    {
      e.Item.FindControl("trTimeOutTaken").Visible = false;
      e.Item.FindControl("trPainControl").Visible = false;
      e.Item.FindControl("trDebLevel").Visible = false;
	    e.Item.FindControl("trMedicalNecessity").Visible = false;
      e.Item.FindControl("trTissueDebrided").Visible = false;
      e.Item.FindControl("trTissueDebridedDevitalized").Visible = false;
      e.Item.FindControl("trDebridementInstrument").Visible = false;
      e.Item.FindControl("trBleeding").Visible = false;
      e.Item.FindControl("trHemostasisAchieved").Visible = false;
      e.Item.FindControl("trProcPain").Visible = false;
      e.Item.FindControl("trPostProcPain").Visible = false;
    }
    else if (!CurrentFacility.Settings.HasSetting("TissueDebrided"))
    {
      e.Item.FindControl("trTissueDebrided").Visible = false;
      e.Item.FindControl("trTissueDebridedDevitalized").Visible = false;
    }

    if (!CurrentFacility.Settings.HasSetting("Paring"))
      e.Item.FindControl("trParing").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("DiversifiedClinicalServices"))
      e.Item.FindControl("trAdditionalWoundType").Visible = false;

    if (!CurrentFacility.Settings.HasSetting("AccelecareClient"))
        e.Item.FindControl("trPercentDebrided").Visible = false;

    //Post debridement stuff.
    e.Item.FindControl("trPostLengthWidthDepth").Visible = CurrentFacility.Settings.HasSetting("PostDebridementMeasurements");
    e.Item.FindControl("trPostArea").Visible = CurrentFacility.Settings.HasSetting("PostDebridementMeasurements") && !CurrentFacility.Settings.HasSetting("AccelecareClient");
    e.Item.FindControl("trPostVolume").Visible = CurrentFacility.Settings.HasSetting("PostDebridementMeasurements") && !CurrentFacility.Settings.HasSetting("AccelecareClient");
    e.Item.FindControl("trPostStage").Visible = (CurrentFacility.Settings.HasSetting("PostDebridementMeasurements") && CurrentFacility.Settings.HasSetting("PostDebridementStageChanges"));

    #endregion

    #region Peripheral Skin Appearance

    if (!CurrentFacility.Settings.HasSetting("Periwoundskin"))
    {
      e.Item.FindControl("trNormalTextureForPatient").Visible = false;
      e.Item.FindControl("trShiny").Visible = false;
      e.Item.FindControl("trMoistureForPatient").Visible = false;
      e.Item.FindControl("trNormalColorForPatient").Visible = false;
      e.Item.FindControl("trTemperature").Visible = false;
      e.Item.FindControl("trSSOfInfection").Visible = false;
      e.Item.FindControl("trLocalPulse").Visible = false;
    }
    else
    {
      //Set skin appearance group visibility.
      e.Item.FindControl("trNormalColorForPatient").Visible = (CurrentFacility.Settings.HasSetting("PeriGroupColorsPresent"));
      e.Item.FindControl("trMoistureForPatient").Visible = (CurrentFacility.Settings.HasSetting("PeriGroupMoisture"));
      e.Item.FindControl("trNormalTextureForPatient").Visible = (CurrentFacility.Settings.HasSetting("PeriGroupTexture"));
    }

    //if ((facilitySettings.PeriShiny == 0) e.Item.FindControl("trShiny").Visible = false;      
    //e.Item.FindControl("trShiny").Visible = false;   // Only show if they have data.
    //Skin can't be shiny without an underlying edema... field removed from data entry per maryanne's instruction - wil.

    #endregion

    #region Wound Base

    if (!CurrentFacility.Settings.HasSetting("WoundBase")) // all no display
    {
      e.Item.FindControl("trAdherentYellowSlough").Visible = false;
      e.Item.FindControl("trMoistYellowSlough").Visible = false;
      e.Item.FindControl("trSlough").Visible = false;
      e.Item.FindControl("trDryBlackEschar").Visible = false;
      e.Item.FindControl("trBogginess").Visible = false;
      e.Item.FindControl("trDryEscharFluctuance").Visible = false;
      e.Item.FindControl("trMoistBlackEschar").Visible = false;
      e.Item.FindControl("trEschar").Visible = false;
      e.Item.FindControl("trEpithelialization").Visible = false;
      e.Item.FindControl("trGranulation").Visible = false;
	  e.Item.FindControl("trNonGranulation").Visible = false;
    }
    else
    {
      if (!CurrentFacility.Settings.HasSetting("Slough"))
      {
        e.Item.FindControl("trAdherentYellowSlough").Visible = false;
        e.Item.FindControl("trMoistYellowSlough").Visible = false;
      }
      else
      {
        e.Item.FindControl("trSlough").Visible = false;
      }


      if (!CurrentFacility.Settings.HasSetting("Eschar"))
      {
        e.Item.FindControl("trDryBlackEschar").Visible = false;
        e.Item.FindControl("trMoistBlackEschar").Visible = false;
        e.Item.FindControl("trBogginess").Visible = false;
        e.Item.FindControl("trDryEscharFluctuance").Visible = false;
      }
      else
      {
        e.Item.FindControl("trEschar").Visible = false;
      }

      if (!CurrentFacility.Settings.HasSetting("GranulationColor"))
      {
        e.Item.FindControl("trGranulation").Visible = false;
      }

      //if (facilitySettings.GranulationTexture == 0) e.Item.FindControl("trGranulationTexture").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("Epithialization") && !CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment"))
        e.Item.FindControl("trEpithelialization").Visible = false;
    }


    //  if (facilitySettings.PeriCellulitis == 0) e.Item.FindControl("trCellulitis").Visible = false;

    #endregion

    #region Exposed Structure

    //Exposure
    if (!CurrentFacility.Settings.HasSetting("ExposedStructure"))
    {
      e.Item.FindControl("trExposedStructure").Visible = false;
    }
    else
    {
      //if (facilitySettings.ExposedLigament == 0) e.Item.FindControl("trLigamentExposed").Visible = false;

      //Toggle Header off if there's no subitems
      // if (facilitySettings.Edema == 0)

      if (!CurrentFacility.Settings.HasSetting("Immobility"))
        e.Item.FindControl("trImmobility").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("ProtectiveSensation"))
        e.Item.FindControl("trProtectiveSensation").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("InadequateNutrition"))
        e.Item.FindControl("trInadequateNutrition").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("DecreasedPerfusion"))
        e.Item.FindControl("trDecreasedPerfusion").Visible = false;
      //if (facilitySettings.Edema == 0) e.Item.FindControl("trLowerExtremityEdema").Visible = false;
      e.Item.FindControl("trLowerExtremityEdema").Visible = false; //Removed from data entry page.
      if (!CurrentFacility.Settings.HasSetting("Immobility"))
        e.Item.FindControl("trImmobility").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("ProtectiveSensation"))
        e.Item.FindControl("trProtectiveSensation").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("InadequateNutrition"))
        e.Item.FindControl("trInadequateNutrition").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("DecreasedPerfusion"))
        e.Item.FindControl("trDecreasedPerfusion").Visible = false;
    }

    #endregion

    #region Non Compliance

    if (!CurrentFacility.Settings.HasSetting("Compliance"))
    {
      e.Item.FindControl("trGeneralCompliance").Visible = false;
      e.Item.FindControl("trCompression").Visible = false;
      e.Item.FindControl("trDiet").Visible = false;
      e.Item.FindControl("trDressingChanges").Visible = false;
      e.Item.FindControl("trExercise").Visible = false;
      e.Item.FindControl("trLimbElevation").Visible = false;
      e.Item.FindControl("trMedication").Visible = false;
      e.Item.FindControl("trOffLoadingProtection").Visible = false;
      e.Item.FindControl("trSmokingCessation").Visible = false;
      e.Item.FindControl("trWoundVisits").Visible = false;
      e.Item.FindControl("trHBOVisits").Visible = false;
      e.Item.FindControl("trOther").Visible = false;
    }
    else
    {
      if (!CurrentFacility.Settings.HasSetting("GeneralCompliance"))
        e.Item.FindControl("trGeneralCompliance").Visible = false;
      if (!CurrentFacility.Settings.HasSetting("Compression"))
        e.Item.FindControl("trCompression").Visible = false;
    }

    #endregion

    #region Advanced Products

    if (!CurrentFacility.Settings.HasSetting("AdvancedProducts"))
      e.Item.FindControl("trAdvancedProducts").Visible = false;

    #endregion

    #region Photos

    //TODO : if (facilitySettings.Photo == 0) e.Item.FindControl("trPhotos").Visible = false;

    #endregion
  }

  /// <summary>
  /// Creates HtmlRows for all Sinus Tract locations for the set of wound assessments in this report and inserts them into the
  /// big table.
  /// </summary>
  /// <param name="startingPosition">The starting row index at which the information should be inserted.</param>
  /// <param name="showAdditional">True if more than one location should be shown, false otherwise.</param>
  /// <param name="woundAssessmentData">The set of wound assessment data containing the list of sinus tract locations to be packed into rows.</param>
  /// <returns>The number of rows inserted into the big table.  This is intended to be used for offset purposes.</returns>
  public int AddSinusTractLocationDescriptions(int startingPosition, List<WoundChartWoundAssessments> woundAssessmentData, bool showAdditional, HtmlTable targetTable, int? measurement, string measurementUnit)
  {
    int locationCount = GetLocationCount<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation>(woundAssessmentData, showAdditional);
    if (locationCount == 0)
    {
      return locationCount;
    }

    List<List<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation>> descriptionsByWoundByLocation = LoadLocationDescriptionLookupTable<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation>(locationCount);

    int woundCount = woundAssessmentData.Count;
    for (int i = 0; i < woundCount; i++)
    {
      for (int j = 0; j < locationCount; j++)
      {
        //if wound i has a jth location, add it, otherwise add a null
        if (j < woundAssessmentData[i].WoundAssessment.SinusTractLocations.Count)
        {
          descriptionsByWoundByLocation[j].Add(woundAssessmentData[i].WoundAssessment.SinusTractLocations[j]);
        }
        else
        {
          descriptionsByWoundByLocation[j].Add(null);
        }
      }
    }

    // now that the data is a format that's easy to deal with, write out the table 
    int insertOffset = 0;
    for (int i = 0; i < locationCount; i++)
    {
      bool locationHasPosition = false;
      bool locationHasDistance = false;
      foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation currentAssessment in descriptionsByWoundByLocation[i])
      {
        if (currentAssessment != null)
        {
          if (currentAssessment.Position != null)
          {
            locationHasPosition = true;
          }

          if (currentAssessment.Distance != null)
          {
            locationHasDistance = true;
          }
        }
      }

      if (locationHasPosition)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Position (o'clock): </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Position " + (i + 1).ToString() + " (o'clock): </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 1;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.Position != null)
            {
              row.Cells[currentCell].InnerHtml = currentAssessment.Position;
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }

      if (locationHasDistance)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + measurementUnit + ": </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + (i + 1).ToString() + " " + measurementUnit + ": </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 0;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.Distance != null)
            {
              row.Cells[currentCell + 1].InnerHtml = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(currentAssessment.Distance, woundAssessmentData[currentCell].WoundAssessment.UseCentimeters, Document.UseCentimeters.Value));
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }
    }

    return insertOffset;
  }

  /// <summary>
  /// Creates HtmlRows for all Tunneling locations for the set of wound assessments in this report and inserts them into the
  /// big table.
  /// </summary>
  /// <param name="startingPosition">The starting row index at which the information should be inserted.</param>
  /// <param name="showAdditional">True if more than one location should be show, false otherwise.</param>
  /// <param name="woundAssessmentData">The data set containing the list of TunnelingLocations to be inserted into the table.</param>
  /// <returns>The number of rows inserted into the big table.  This is intended to be used for offset purposes.</returns>
  public int AddTunnelingLocationDescriptions(int startingPosition, List<WoundChartWoundAssessments> woundAssessmentData, bool showAdditional, HtmlTable targetTable, int? measurement, string measurementUnit)
  {
    int locationCount = GetLocationCount<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation>(woundAssessmentData, showAdditional);
    if (locationCount == 0)
    {
      return locationCount;
    }

    List<List<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation>> descriptionsByWoundByLocation = LoadLocationDescriptionLookupTable<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation>(locationCount);

    int woundCount = woundAssessmentData.Count;
    for (int i = 0; i < woundCount; i++)
    {
      for (int j = 0; j < locationCount; j++)
      {
        //if wound i has a jth location, add it, otherwise add a null
        if (j < woundAssessmentData[i].WoundAssessment.TunnelingLocations.Count)
        {
          descriptionsByWoundByLocation[j].Add(woundAssessmentData[i].WoundAssessment.TunnelingLocations[j]);
        }
        else
        {
          descriptionsByWoundByLocation[j].Add(null);
        }
      }
    }

    // now that the data is a format that's easy to deal with, write out the table 
    int insertOffset = 0;
    for (int i = 0; i < locationCount; i++)
    {
      bool locationHasPosition = false;
      bool locationHasDistance = false;
      foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation currentAssessment in descriptionsByWoundByLocation[i])
      {
        if (currentAssessment != null)
        {
          if (currentAssessment.Position != null)
          {
            locationHasPosition = true;
          }

          if (currentAssessment.Distance != null)
          {
            locationHasDistance = true;
          }
        }
      }

      if (locationHasPosition)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Position (o'clock): </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Position " + (i + 1).ToString() + " (o'clock): </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 1;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.Position != null)
            {
              row.Cells[currentCell].InnerHtml = currentAssessment.Position; //Facility.GetCodeValue("Clock", Convert.ToInt32(currentAssessment.Position));
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }

      if (locationHasDistance)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + measurementUnit + ": </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + (i + 1).ToString() + " " + measurementUnit + ": </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 0;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.Distance != null)
            {
              row.Cells[currentCell + 1].InnerHtml = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(currentAssessment.Distance, woundAssessmentData[currentCell].WoundAssessment.UseCentimeters, Document.UseCentimeters.Value));
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }
    }

    return insertOffset;
  }

  /// <summary>
  /// Creates HtmlRows for all undermining locations for the set of wound assessments in this report and inserts them into the
  /// big table.
  /// </summary>
  /// <param name="startingPosition">The starting row index at which the information should be inserted.</param>
  /// <param name="showAdditional">True if additional locatoins should be show, false otherwise.</param>
  /// <param name="woundAssessmentData">A list of the data which should be packed into rows and displayed.</param>
  /// <returns>The number of rows inserted into the big table.  This is intended to be used for offset purposes.</returns>
  public int AddUndermingLocationDescriptions(int startingPosition, List<WoundChartWoundAssessments> woundAssessmentData, bool showAdditional, HtmlTable targetTable, int? measurement, string measurementUnit)
  {
    int locationCount = GetLocationCount<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation>(woundAssessmentData, showAdditional);
    if (locationCount == 0)
    {
      return locationCount;
    }
    List<List<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation>> descriptionsByWoundByLocation = LoadLocationDescriptionLookupTable<NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation>(locationCount);

    int woundCount = woundAssessmentData.Count;
    for (int i = 0; i < woundCount; i++)
    {
      for (int j = 0; j < locationCount; j++)
      {
        //if wound i has a jth location, add it, otherwise add a null
        if (j < woundAssessmentData[i].WoundAssessment.UnderminingLocations.Count)
        {
          descriptionsByWoundByLocation[j].Add(woundAssessmentData[i].WoundAssessment.UnderminingLocations[j]);
        }
        else
        {
          descriptionsByWoundByLocation[j].Add(null);
        }
      }
    }

    // now that the data is a format that's easy to deal with, write out the table 
    int insertOffset = 0;
    for (int i = 0; i < locationCount; i++)
    {
      bool locationHasStartingPosition = false;
      bool locationHasEndingPosition = false;
      bool locationHasDistance = false;
      bool locationHasWoundMarginGreater = false;
      bool locationHasWoundMarginLess = false;
      foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
      {
        if (currentAssessment != null)
        {
          if (currentAssessment.StartingPosition != null)
          {
            locationHasStartingPosition = true;
          }

          if (currentAssessment.EndingPosition != null)
          {
            locationHasEndingPosition = true;
          }

          if (currentAssessment.Distance != null)
          {
            locationHasDistance = true;
          }
          if (currentAssessment.UnderminingWoundMargin != null && currentAssessment.UnderminingWoundMargin.Contains(">"))
          {
              locationHasWoundMarginGreater = true;
          }

          if (currentAssessment.UnderminingWoundMargin != null && currentAssessment.UnderminingWoundMargin.Contains("<"))
          {
              locationHasWoundMarginLess = true;
          }
        }
      }

      if (locationHasStartingPosition)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Starting Position (o'clock): </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Starting Position " + (i + 1).ToString() + " (o'clock): </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 1;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.StartingPosition != null)
            {
              row.Cells[currentCell].InnerHtml = currentAssessment.StartingPosition;
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }

      if (locationHasEndingPosition)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Ending Position (o'clock): </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Ending Position " + (i + 1).ToString() + " (o'clock): </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 1;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.StartingPosition != null)
            {
              row.Cells[currentCell].InnerHtml = currentAssessment.EndingPosition;
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }

      if (locationHasDistance)
      {
        string title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + measurementUnit + ": </b>";
        if (showAdditional)
        {
          title = "&nbsp;&nbsp;&nbsp;<b>Maximum Distance " + (i + 1).ToString() + " " + measurementUnit + ": </b>";
        }

        HtmlTableRow row = CreateRow(title);

        int currentCell = 0;
        foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
        {
          if (currentAssessment != null)
          {
            if (currentAssessment.Distance != null)
            {
              row.Cells[currentCell + 1].InnerHtml = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(currentAssessment.Distance, woundAssessmentData[currentCell].WoundAssessment.UseCentimeters, Document.UseCentimeters.Value));
            }
          }
          currentCell++;
        }

        targetTable.Rows.Insert(insertOffset + startingPosition, row);
        insertOffset++;
      }
      if (locationHasWoundMarginGreater)
      {
          string title = "&nbsp;&nbsp;&nbsp;<b>>50% wound margins: </b>";
          if (showAdditional)
          {
              title = "&nbsp;&nbsp;&nbsp;<b>>50% wound margins " + (i + 1).ToString() + ": </b>";
          }

          HtmlTableRow row = CreateRow(title);

          int currentCell = 1;
          foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
          {
              if (currentAssessment != null)
              {
                  if (currentAssessment.UnderminingWoundMargin != null)
                  {
                      row.Cells[currentCell].InnerHtml = (currentAssessment.UnderminingWoundMargin.Contains(">") ? "Yes" : "No");
                  }
              }
              else
                  row.Cells[currentCell].InnerHtml = "No";

              currentCell++;
          }

          targetTable.Rows.Insert(insertOffset + startingPosition, row);
          insertOffset++;
      }

      if (locationHasWoundMarginLess)
      {
          string title = "&nbsp;&nbsp;&nbsp;<b><50% wound margins: </b>";
          if (showAdditional)
          {
              title = "&nbsp;&nbsp;&nbsp;<b><50% wound margins " + (i + 1).ToString() + ": </b>";
          }

          HtmlTableRow row = CreateRow(title);

          int currentCell = 1;
          foreach (NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation currentAssessment in descriptionsByWoundByLocation[i])
          {
              if (currentAssessment != null)
              {
                  if (currentAssessment.UnderminingWoundMargin != null)
                  {
                      row.Cells[currentCell].InnerHtml = (currentAssessment.UnderminingWoundMargin.Contains("<") ? "Yes" : "No");
                  }
              }
              else
                  row.Cells[currentCell].InnerHtml = "No";

              currentCell++;
          }

          targetTable.Rows.Insert(insertOffset + startingPosition, row);
          insertOffset++;
      }
    }

    return insertOffset;
  }

  private int GetLocationCount<T>(List<WoundChartWoundAssessments> woundAssessmentData, bool showAdditional)
  {
    int locationCount = 0;
    foreach (WoundChartWoundAssessments assessemnt in woundAssessmentData)
    {
      if (typeof(T) == typeof(NetHealth.WoundExpert.Documents.WoundAssessmentDocument.TunnelingLocation))
      {
        locationCount = Math.Max(locationCount, assessemnt.WoundAssessment.TunnelingLocations.Count);
      }
      else if (typeof(T) == typeof(NetHealth.WoundExpert.Documents.WoundAssessmentDocument.UnderminingLocation))
      {
        locationCount = Math.Max(locationCount, assessemnt.WoundAssessment.UnderminingLocations.Count);
      }
      else if (typeof(T) == typeof(NetHealth.WoundExpert.Documents.WoundAssessmentDocument.SinusTractLocation))
      {
        locationCount = Math.Max(locationCount, assessemnt.WoundAssessment.SinusTractLocations.Count);
      }
      else
      {
        return -1;
      }
    }

    if (!showAdditional && locationCount > 0)
    {
      return 1;  //only show the first
    }

    return locationCount;
  }

  private List<List<T>> LoadLocationDescriptionLookupTable<T>(int locationCount)
  {
    List<List<T>> descriptionsByWoundByLocation = new List<List<T>>();

    // prep for all the locations that are going to be needed.
    for (int i = 0; i < locationCount; i++)
    {
      descriptionsByWoundByLocation.Add(new List<T>());
    }

    return descriptionsByWoundByLocation;
  }

  private HtmlTableRow CreateRow(string title)
  {
    HtmlTableRow row = new HtmlTableRow();
    row.Attributes.Add("class", "dynamicLocation");

    HtmlTableCell titleColumn = new HtmlTableCell();
    titleColumn.InnerHtml = title;
    row.Cells.Add(titleColumn);

    // we know there will always be only three columns at a time.
    HtmlTableCell[] distances = { new HtmlTableCell(), new HtmlTableCell(), new HtmlTableCell() };
    row.Cells.Add(distances[0]);
    row.Cells.Add(distances[1]);
    row.Cells.Add(distances[2]);

    return row;
  }

  /// <summary>
  /// Function to recalculate a length measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new float? CalculateMeasurementFromHistoricSettings(float? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from milimeters to centimeters
        return measurement / 10.0F;
      }
      else
      {
        //If the facility currently uses milimeters and the code ran to here, then the facility must have used centimeters at the time the
        //document was saved.
        //Convert from cm to mm
        return measurement * 10.0F;
      }
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Function to recalculate a length measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new double? CalculateMeasurementFromHistoricSettings(double? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from milimeters to centimeters
        return measurement / 10.0;
      }
      else
      {
        //If the facility currently uses milimeters and the code ran to here, then the facility must have used centimeters at the time the
        //document was saved.
        //Convert from cm to mm
        return measurement * 10.0;
      }
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Function to recalculate a area measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new float? CalculateSquareMeasurementFromHistoricSettings(float? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from square milimeters to square centimeters
        return measurement / 100.0F;
      }
      else
      {
        //If the facility currently uses square milimeters and the code ran to here, then the facility must have used square centimeters at the time the
        //document was saved.
        //Convert from cm2 to mm2
        return measurement * 100.0F;
      }
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Function to recalculate a area measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new double? CalculateSquareMeasurementFromHistoricSettings(double? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from square milimeters to square centimeters
        return measurement / 100.0;
      }
      else
      {
        //If the facility currently uses square milimeters and the code ran to here, then the facility must have used square centimeters at the time the
        //document was saved.
        //Convert from cm2 to mm2
        return measurement * 100.0;
      }
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Function to recalculate a volume measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new float? CalculateCubicMeasurementFromHistoricSettings(float? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from cubic milimeters to cubic centimeters
        return measurement / 1000.0F;
      }
      else
      {
        //If the facility currently uses cubic milimeters and the code ran to here, then the facility must have used cubic centimeters at the time the
        //document was saved.
        //Convert from cm3 to mm3
        return measurement * 1000.0F;
      }
    }
    else
    {
      return null;
    }
  }

  /// <summary>
  /// Function to recalculate a volume measurement based on differences between the historic facility settings at the time the document was saved
  /// and the current facility settings regarding measurements.
  /// </summary>
  /// <param name="measurement">The measurement to modify</param>
  /// <param name="previousUseCentimeters">The value for UseCentimeters at the time the document was saved</param>
  /// <param name="currentUseCentimeters">The current facility setting value for use centimeters</param>
  /// <returns>Recalculated measurement based on differences between current and historic facility settings</returns>
  public static new double? CalculateCubicMeasurementFromHistoricSettings(double? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
  {
    if (measurement.HasValue)
    {
      if (previousUseCentimeters == currentUseCentimeters)
      {
        //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
        return measurement;
      }
      else if (currentUseCentimeters)
      {
        //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
        // Convert the measurement from cubic milimeters to cubic centimeters
        return measurement / 1000.0;
      }
      else
      {
        //If the facility currently uses cubic milimeters and the code ran to here, then the facility must have used cubic centimeters at the time the
        //document was saved.
        //Convert from cm3 to mm3
        return measurement * 1000.0;
      }
    }
    else
    {
      return null;
    }
  }

  private void BuildTreatmentNotes()
  {
    rptTreatmentNotes.DataSource = Document.TreatmentNotes.OrderBy(tn => tn.EntityNumber, new AlphanumComparator());
    rptTreatmentNotes.DataBind();
  }
}
