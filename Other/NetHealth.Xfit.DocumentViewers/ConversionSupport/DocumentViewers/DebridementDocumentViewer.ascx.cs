using System;
using System.Collections.Generic;
using System.Text;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Collections;

public partial class DocumentViewers_WebUserControl : DocumentViewer<DebridementDocument>, IPhotoViewer
{
  protected string AreaUnit;
  protected string LengthUnit;
  protected string VolumeUnit;

    #region Overrides

    public override bool UsePhotos
  {
      get
      {
          return !DocumentSettings.HasSetting("DisallowDebridementPhoto");
      }
  }


  public override void  RenderViewer()
  {
        if (Document.IsThisBurn.HasValue && Document.IsThisBurn.Value == (int)YesNoValue.Yes)
        {
            divBurnDebridement.Visible = Document.BurnSizeDescription.HasValue();
            lblBurnDebridementDescription.Text = Document.BurnSizeDescription;
            lblDebridement.Text = "Burn";
            divDescription.Visible = false;
        }
        else
            lblDebridement.Text = Document.Method;

        if (lblDebridement.Text == "")
    {
      divTimeOutTaken.Visible = false;
      divPainControl.Visible = false;
      divDebLevel.Visible = false;
      divTissueDebrided.Visible = false;
      divTissueDebridedDevitalized.Visible = false;
      divDebridementInstrument.Visible = false;
      divBleeding.Visible = false;
      divHemostasisAchieved.Visible = false;
      divProcPain.Visible = false;
      divPostProcPain.Visible = false;
      divTreatmentResponseReason.Visible = false;
      divTreatmentResponse.Visible = false;
    }

    if (Document.Method.ToLower() != "selective")
      lblDescription.Text = Document.Description;
    if (!lblDescription.Text.HasValue())
      divDescription.Visible = false;

    lblPerformedOnWound.Text = Document.EntityLocation;
    
    lblTimeOutTaken.Text = Document.TimeOutTaken;
    lblPainControl.Text = Document.PainControl;
    lblDebLevel.Text = Document.DebridementLevel;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);
    
    lblPerformedBy.Text = strPerformedBy;


    StringBuilder sbTissueDebrided = new StringBuilder();
    StringBuilder sbTissueDebridedDevitalized = new StringBuilder();

    // Tissue and other material debrided
    if (Document.TissueDebridedAdipose)
      sbTissueDebrided.Append(", Adipose");

    if (Document.TissueDebridedBone)
      sbTissueDebrided.Append(", Bone");

    if (Document.TissueDebridedCartilage)
      sbTissueDebrided.Append(", Cartilage");

    if (Document.TissueDebridedDermis)
      sbTissueDebrided.Append(", Dermis");

    if (Document.TissueDebridedEpidermis)
      sbTissueDebrided.Append(", Epidermis");

    if (Document.TissueDebridedFascia)
      sbTissueDebrided.Append(", Fascia");

    //Note: Fat Was Removed from data entry screen so all new records will come back null.
    if (Document.TissueDebridedFat)
      sbTissueDebrided.Append(", Fat");

    if (Document.TissueDebridedHypergranulation)
      sbTissueDebrided.Append(", Hypergranulation");

    if (Document.TissueDebridedJointCapsule)
      sbTissueDebrided.Append(", Joint Capsule");

    if (Document.TissueDebridedLigament)
      sbTissueDebrided.Append(", Ligament");

    if (Document.TissueDebridedMuscle)
      sbTissueDebrided.Append(", Muscle");

    //Note: Skin Was Removed from data entry screen so all new records will come back null.
    if (Document.TissueDebridedSkin)
      sbTissueDebrided.Append(", Skin");

    if (Document.TissueDebridedSubcutaneous)
      sbTissueDebrided.Append(", Subcutaneous");

    if (Document.TissueDebridedTendon)
      sbTissueDebrided.Append(", Tendon");

    if (Document.TissueDebridedOther)
      sbTissueDebrided.Append(", " + Document.TissueDebridedOtherText);


    // Devitalized Tissue
    if (Document.TissueDebridedBiofilm)
      sbTissueDebridedDevitalized.Append(", Biofilm");

    //Note: Callous/Skin Was Removed from data entry screen so all new records will come back null.
    if (Document.TissueDebridedSkinCallous)
      sbTissueDebrided.Append(", Callous/Skin");

    if (Document.TissueDebridedCallus)
      sbTissueDebridedDevitalized.Append(", Callus");

    if (Document.TissueDebridedClots)
      sbTissueDebridedDevitalized.Append(", Clots");

    //Note: Eschar Was Removed from data entry screen so all new records will come back null.
    if (Document.TissueDebridedEscharReadOnly)
      sbTissueDebridedDevitalized.Append(", Eschar");

    if (Document.TissueDebridedExudate)
      sbTissueDebridedDevitalized.Append(", Exudate");

    if (Document.TissueDebridedFibrin)
      sbTissueDebridedDevitalized.Append(", Fibrin");

    if (Document.TissueDebridedNecroticEschar)
      sbTissueDebridedDevitalized.Append(", Necrotic/Eschar");

    if (Document.TissueDebridedSlough)
      sbTissueDebridedDevitalized.Append(", Slough");

    if (Document.TissueDebridedDevitalizedOther)
      sbTissueDebridedDevitalized.Append(", " + Document.TissueDebridedDevitalizedOtherText);

    lblTissueDebridedList.Text = sbTissueDebrided.ToString().Trim().Trim(',').Trim();
    lblTissueDebridedDevitalizedList.Text = sbTissueDebridedDevitalized.ToString().Trim().Trim(',').Trim();


	if (CurrentFacility.Settings.HasSetting("AccelecareClient") && CurrentFacility.Settings.HasSetting("MedicalNecessity"))
	{
		List<String> _medicalNecessityValues = new List<String>();
		
		foreach (MedicalNecessityItem medNecessityItem in Document.MedicalNecessityItems)
		{
			_medicalNecessityValues.Add((medNecessityItem.ItemText.ToLower() == "other") ? Document.MedicalNecessityItemOther : medNecessityItem.ItemText);
		}
		
		lblMedicalNecessityList.Text = String.Join(", ", _medicalNecessityValues.ToArray());
	}

    if (Document.AreaCode.HasValue)
      lblArea.Text = lblBleeding.Text = Document.Area;
    else
      lblArea.Text = Formatting.NullableFloatToString(Document.AreaMeasurement);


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
    if (Document.TreatmentResponseCode.HasValue && Document.TreatmentResponseCode == 2)
    {
      divTreatmentResponseReason.Visible = true;
      lblNegativeTreatmentResponseReason.Text = Document.NegativeTreatmentResponseReason;
    }
    else
    {
      divTreatmentResponseReason.Visible = false;
    }

    if (Document.Version.HasValue && Document.Version.Value >= 2)
    {
      lblWoundExpertPostAreaTA.Text = "Tissue Analytics Area: (sq cm)";
    }
    else { 
      lblWoundExpertPostAreaTA.Text = "Tissue Analytics Measured Area: (sq cm)"; 
    }

    if (Document.HasPostDebridementMeasurementsFilledOut)
    {
      if (DocumentSettings.HasSetting("AccelecareClient"))
      {
        txtLength.Text = Formatting.NullableFloatToString(Document.PostDebridementLength);
        txtWidth.Text = Formatting.NullableFloatToString(Document.PostDebridementWidth);
        txtDepth.Text = Formatting.NullableFloatToString(Document.PostDebridementDepth);
        txtPercentageDebrided.Text = Formatting.NullableIntToString(Document.PercentageDebrided);
        trPostArea.Visible = false;
        txtVolume.Text = Formatting.NullableFloatToString(Document.PostDebridementVolume);

        var wound = DocumentLibrary.Load<WoundDocument>(Document.Properties.ParentDocumentID.Value);
        if (wound.TypeCode == 1 && (Document.PostDebridementStageCode.HasValue))
          ddlStage.Text = Document.PostDebridementStage;
        else
          trPostDebridementStage.Visible = false; //This doesn't show up on the data entry page if the wound type isn't staged, so we can hide it outside printallquestions.
      }
      else
      {
        txtWoundExpertLength.Text = Formatting.NullableFloatToString(Document.PostDebridementLength);
        txtWoundExpertWidth.Text = Formatting.NullableFloatToString(Document.PostDebridementWidth);
        txtWoundExpertDepth.Text = Formatting.NullableFloatToString(Document.PostDebridementDepth);
        txtWoundExpertPercentageDebrided.Text = Formatting.NullableIntToString(Document.PercentageDebrided);
        txtWoundExpertPostArea.Text = Formatting.NullableFloatToString(Document.PostDebridementArea);
        txtWoundExpertPostAreaTA.Text = Formatting.NullableFloatToString(Document.PostDebridementAreaTA);
        txtWoundExpertVolume.Text = Formatting.NullableFloatToString(Document.PostDebridementVolume);
        txtWoundExpertTotalAreaDebrided.Text = Formatting.NullableFloatToString(Document.PostDebridementTotalAreaDebrided);

        var wound = DocumentLibrary.Load<WoundDocument>(Document.Properties.ParentDocumentID.Value);
        if (wound.TypeCode == 1 && (Document.PostDebridementStageCode.HasValue))
          ddlWoundExpertStage.Text = Document.PostDebridementStage;
        else
          trWoundExpertPostDebridementStage.Visible = false; //This doesn't show up on the data entry page if the wound type isn't staged, so we can hide it outside printallquestions.
      }
    }

    CustomizeFormForFacilityPreferences();
    ProcessPrintAllQuestions();
  }

  #endregion

  #region Methods

  private void CustomizeFormForFacilityPreferences()
  {
    #region add measurement unit labels

    if (Document.UseCentimeters)
    {
      LengthUnit = " (cm)";
      AreaUnit = " (cm&#178;)";
      VolumeUnit = " (cm&#179;)";
    }
    else
    {
      LengthUnit = " (mm)";
      AreaUnit = " (mm&#178;)";
      VolumeUnit = " (mm&#179;)";
    }

    #endregion

    if (!DocumentSettings.HasSetting("ExpandedDebridement"))
    //These are subitems of debridement.
    {
      divTimeOutTaken.Visible = false;
      divPainControl.Visible = false;
      divDebLevel.Visible = false;
      divTissueDebrided.Visible = false;
      divTissueDebridedDevitalized.Visible = false;
      divDebridementInstrument.Visible = false;
      divBleeding.Visible = false;
      divHemostasisAchieved.Visible = false;
      divProcPain.Visible = false;
      divPostProcPain.Visible = false;
    }
    else if (!DocumentSettings.HasSetting("TissueDebrided"))
    {
      //This is a subitem of expanded debridement, so if its parent is off, its off and if its parent is on, it should be checked against its fac setting.
      divTissueDebrided.Visible = false;
      divTissueDebridedDevitalized.Visible = false;
    }

    if (this.CurrentFacility.Settings.HasSetting("AccelecareClient"))
    {
      if (lblDebridement.Text.Contains(lblDescription.Text))
        divDescription.Visible = false;
      trPostVolume.Visible = false;
      cgWoundExpertPostDebridementMeasurements.Visible = false;
    }
    else
    {
      cgPostDebridementMeasurements.Visible = false;
    }

    #region Photos

    if (DocumentSettings.HasSetting("DisallowDebridementPhoto"))
        DebridementPhotoViewer.Visible = false;

    #endregion

    ProcessPrintAllQuestions();
  }

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(lblDebridement.Text))
        divDebridement.Visible = false;
      if (!Methods.DisplayAnswer(lblTimeOutTaken.Text))
        divTimeOutTaken.Visible = false;
      if (!Methods.DisplayAnswer(lblPainControl.Text))
        divPainControl.Visible = false;
      if (!Methods.DisplayAnswer(lblDebLevel.Text))
        divDebLevel.Visible = false;
      if (!Methods.DisplayAnswer(lblTissueDebridedList.Text))
        divTissueDebrided.Visible = false;
      if (!Methods.DisplayAnswer(lblTissueDebridedDevitalizedList.Text))
        divTissueDebridedDevitalized.Visible = false;
      if (!Methods.DisplayAnswer(lblInstrument.Text))
        divDebridementInstrument.Visible = false;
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

      //Accelecare post debridement section
      if (!Methods.DisplayAnswer(txtLength.Text))
        trPostLength.Visible = false;
      if (!Methods.DisplayAnswer(txtWidth.Text))
        trPostWidth.Visible = false;
      if (!Methods.DisplayAnswer(txtDepth.Text))
        trPostDepth.Visible = false;
      if (!Methods.DisplayAnswer(txtPostArea.Text) || DocumentSettings.HasSetting("AccelecareClient"))
        trPostArea.Visible = false;
      if (!Methods.DisplayAnswer(txtVolume.Text))
        trPostVolume.Visible = false;
      if (!Methods.DisplayAnswer(ddlStage.Text))
        trPostDebridementStage.Visible = false;
      if (!Methods.DisplayAnswer(txtPercentageDebrided.Text) || !DocumentSettings.HasSetting("AccelecareClient"))
        trPostPercentage.Visible = false;
      cgPostDebridementMeasurements.Visible = !(Methods.ControlIsEmpty(cgPostDebridementMeasurements));
 
      //WoundExpert post debridement section
      if (!Methods.DisplayAnswer(txtWoundExpertLength.Text))
        trWoundExpertPostLength.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertWidth.Text))
        trWoundExpertPostWidth.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertDepth.Text))
        trWoundExpertPostDepth.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertPostArea.Text))
        trWoundExpertPostArea.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertPostAreaTA.Text) && !DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_PROVIDER_INTEGRATION))
        trWoundExpertPostAreaTA.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertVolume.Text))
        trWoundExpertPostVolume.Visible = false;
      if (!Methods.DisplayAnswer(ddlWoundExpertStage.Text))
        trWoundExpertPostDebridementStage.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertPercentageDebrided.Text))
        trWoundExpertPostPercentage.Visible = false;
      if (!Methods.DisplayAnswer(txtWoundExpertTotalAreaDebrided.Text))
        trWoundExpertTotalAreaDebrided.Visible = false;
      cgWoundExpertPostDebridementMeasurements.Visible = !(Methods.ControlIsEmpty(cgWoundExpertPostDebridementMeasurements));
    }    
    
    //if this is accelecare we want to abide by the print all questions fac setting
    if (this.CurrentFacility.Settings.HasSetting("AccelecareClient"))
    {
      if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      {
        if (!Methods.DisplayAnswer(lblArea.Text))
          divArea.Visible = false;
      }
    }
    else
    {
      //For WoundExpert even if print all question is true we want to hide this field  
      //if nothing is in it because it is no longer available on the document editor
      if (!Methods.DisplayAnswer(lblArea.Text))
        divArea.Visible = false;
    }

	// Display Medical Necessity only if Accelecare AWP
	if (CurrentFacility.Settings.HasSetting("AccelecareClient") && CurrentFacility.Settings.HasSetting("MedicalNecessity"))
	{
		if (!Methods.DisplayAnswer(lblMedicalNecessityList.Text))
			divMedicalNecessity.Visible = false;
	}
	else
		divMedicalNecessity.Visible = false;
  }

  #endregion

  #region IPhotoViewer Members

  public void RenderPhotos(NetHealth.WoundExpert.DocumentUtilities.Interfaces.IPhotoDocument document)
  {
      DebridementPhotoViewer.RenderPhotos(Document);
  }

  #endregion
}
