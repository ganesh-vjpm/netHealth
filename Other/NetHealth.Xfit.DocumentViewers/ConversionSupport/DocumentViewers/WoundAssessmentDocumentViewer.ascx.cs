using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class DocumentViewers_WoundAssessmentDocumentViewer : DocumentViewer<WoundAssessmentDocument>, IPhotoViewer, IElectronicSignatureViewer, INotesViewer, ICustomQuestionsViewer
{
  public IDateTimeService DateTimeService { get; set; }
  public IFeatureToggleService FeatureToggleService { get; set; }
  protected string AreaUnit;
  protected string LengthUnit;
  protected string StageTitle;
  protected string VolumeUnit;
  protected string checkbox_unchecked = "~/images/checkbox_unchecked.gif";
  protected string checkbox_checked = "~/images/checkbox_checked.gif";

  [SetterProperty]
  public ICodeTableService _codeTableService { get; set; }

  #region Overrides

  public override void RenderViewer()
  {
    if (Document.UseCentimeters)
    {
      LengthUnit = " (cm)";
      AreaUnit = " (sq cm) based on " + (DocumentSettings.HasSetting("UseRectangleForArea") ? "L*W" : "&pi;*(L*W)/4");
      VolumeUnit = " (cm&#179;) based on Area*D";
    }
    else
    {
      LengthUnit = " (mm)";
      AreaUnit = " (sq mm) based on " + (DocumentSettings.HasSetting("UseRectangleForArea") ? "L*W" : "&pi;*(L*W)/4");
      VolumeUnit = " (mm&#179;) based on Area*D";
    }
    #region Wound Summary

    //Wound Summary
    lblWoundNumber.Text = Document.WoundNumber;
    lblWoundLocation.Text = Document.WoundLocation.Replace(",", ", ").Trim();

    lblWoundType.Text = Document.WoundType;
    //WE-1988
    lblPrimaryWoundEtiologyType.Text = Document.PrimaryWoundEtiologyType.Sanitize();

    if (Document.BurnType.HasValue())
    {
      lblAdditionalWoundTypeLabel.Text = "Burn Type:";
      lblAdditionalWoundType.Text = Document.BurnType;
    }
    else if (Document.BiteType.HasValue())
    {
      lblAdditionalWoundTypeLabel.Text = "Bite Type:";
      lblAdditionalWoundType.Text = Document.BiteType;
    }
    else if (Document.InflammatoryUlcerType.HasValue())
    {
      lblAdditionalWoundTypeLabel.Text = "Inflammatory Ulcer Type:";
      lblAdditionalWoundType.Text = Document.InflammatoryUlcerType;
    }
    else
      trAdditionalWoundType.Visible = false;

    lblWoundDateAquired.Text = Document.DateAcquired?.ToString("MM/dd/yyyy");
    lblWoundCondition.Text = Document.WoundCondition;
    lblWoundStatus.Text = Document.WoundStatus;

    if (Document.Properties.ParentDocumentID.HasValue)
    {

      var woundDocuments = DocumentLibrary.Load<WoundDocument>(Document.Properties.ParentDocumentID.Value);

      lblAcquiredAtFacility.Text = woundDocuments.AcquiredAtFacility.Sanitize();
      lblAcquiredUnit.Text = woundDocuments.UnitAcquired.Sanitize();
      lblRecurrence.Text = _codeTableService.GetCodeValue("YesNo", woundDocuments.ResolvedRecurrence, CurrentFacility.FacilityID).Sanitize();
      lblOriginalWound.Text = woundDocuments.OriginalResolvedWoundDescription.Sanitize();
      lblWoundNotes.Text = woundDocuments.Notes.Sanitize();
      lblAccidentResult.Text = _codeTableService.GetCodeValue("YesNo", woundDocuments.ResultOfAccidentCode, CurrentFacility.FacilityID).Sanitize();
      lblAccidentDate.Text = Formatting.NullableDateTimeToString(woundDocuments.DateOfAccident).Sanitize();
      lblResponsibleParty.Text = woundDocuments.ResponsibleParty.Sanitize();
      lblAvoidableWound.Text = woundDocuments.AvoidableWound.Sanitize();
      lblResolutionDate1.Text = Formatting.NullableDateTimeToString(woundDocuments.DateWoundHealed).Sanitize();
    }
    #endregion

    switch (Document.WoundType)
    {
      case "Pressure Ulcer":
        StageTitle = "Stage:";
        break;
      case "Diabetic Ulcer":
      case "DWLE (above ankle)":
      case "Diabetic Ulcer of Foot":
        StageTitle = "Wagner Scale:";
        break;
      case "No wound":
        if (this.CurrentFacility.Settings.HasSetting("DiversifiedClinicalServicesClient"))
          divNoWoundTypeWarning.Visible = true;
        break;
      case "DWLE/DFU":
        StageTitle = "Grade:";
        break;
      default:
        StageTitle = "Thickness:";
        break;
    }

    lblTreatmentDuration.Text = Formatting.NullableIntToString(Document.TreatmentDuration);

    #region Wound Status

    lblWoundStatus.Text = Document.WoundStatus;

    if (DocumentSettings.HasSetting("AccelecareClient"))
    {
      divNurseOnlyVisitWarning.Visible = Document.NurseOnlyVisit == true;
      litWeeksInTreatment.Text = " " + Document.WeeksTreated;
    }

    #endregion

    #region Wound Measurements

    //left column    

    lblLength.Text = Formatting.NullableFloatToString(Document.Length);
    lblWidth.Text = Formatting.NullableFloatToString(Document.Width);
    lblDepth.Text = Formatting.NullableFloatToString(Document.Depth);
    if (Document.NoMeasurableDepth && DocumentSettings.HasSetting("NoMeasurableDepthIndication"))
    {
      imgNoMeasurableDepth.ImageUrl = checkbox_checked;
      trDepth.Visible = false;
    }
    else if (!DocumentSettings.HasSetting("NoMeasurableDepthIndication"))
    {
      trNoMeasurableDepth.Visible = false;
    }

    lblHypergranulated.Text = Document.Hypergranulated;
    lblGranHyperGranulated.Text = Document.GranulationHypergranulated;

    lblArea.Text = Formatting.NullableFloatToString(Document.Area);

    if (DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_SHOW_TISSUE_ANALYTICS_AREA))
    {
      trAreaTA.Visible = true;
      if (Document.Version.HasValue && Document.Version.Value >= 2)
      {
        lblAreaTA.Text = "Tissue Analytics Area: (sq cm)";
      }
      else
      {
        lblAreaTA.Text = "Tissue Analytics Measured Area: (sq cm)";
      }
      txtAreaTA.Text = Formatting.NullableFloatToString(Document.TAMeasuredArea);
    }

    lblVolume.Text = Formatting.NullableFloatToString(Document.Volume);

    if (DocumentSettings.HasSetting("AccelecareClient") && DocumentSettings.HasSetting("AWP"))
    {
      lblPerNursingAssessment.Text = (Document.PerNursingAssessment) ? "Yes" : "No";
    }
    else
      trPerNursingAssessment.Visible = false;

    //right column
    lblTunnelingOrUndermining.Text = Document.TunnelingOrUndermining;
    if (lblTunnelingOrUndermining.Text == "" || lblTunnelingOrUndermining.Text == "No")
    {
      divTunnelingOrUnderminingDescription1.Visible = false;
      divTunnelingOrUnderminingDescription2.Visible = false;
    }
    else
    {
      lblTunnelingUnderminingPosition.Text = Document.TunnelingOrUnderminingPosition;
      lblTunnelingUnderminingDistance.Text = Formatting.NullableFloatToString(Document.TunnelingUnderminingDistance);
    }

    lblTunneling.Text = Document.Tunneling;
    lblUndermining.Text = Document.Undermining;
    lblSinusTract.Text = Document.SinusTract;

    #endregion

    #region Wound Details

    //Left Column
    lblWoundEncounter.Text = Document.WoundEncounter;
    lblWoundProgress.Text = Document.WoundProgress;

    //TODO : maybe some more error checking on this line.  Wounddata may come back null???
    lblStage.Text = Document.Stage;
    if (lblStage.Text == "")
      if (!Document.MeasurementOnlyAssessment)
        lblStage.Text = "N/A";

    if (DocumentSettings.HasSetting("PushTool") && (Document.WoundTypeCode == 1))
    {
      lblPushScore.Text = Formatting.NullableIntToString(Document.PushScore);
      lblPushTissueType.Text = Document.PushTissueType;
      lblExudateAmmount.Text = Document.PushExudateAmount;
    }
    else
    {
      lblExudateAmmount.Text = Document.ExudateAmount;
    }
    lblExudateType.Text = Document.Exudate;
    lblColor.Text = Document.Color;
    lblSurroundingSkinColor.Text = Document.SurroundingSkinColor;
    lblSurroundingSkin.Text = Document.SurroundingSkin;
    lblCultureSent.Text = Document.CultureSent;
    lblDateCultureSent.Text = Formatting.NullableDateTimeToString(Document.DateSent);
    lblLocalPulse.Text = Document.Pulse;
    lblOdor.Text = Document.Odor;
    lblPain.Text = PainAssessment.GetViewerPainScale(Document.Pain);

    lblWoundMargin.Text = Document.WoundMargin;
    lblSloughLessThan20.Text = Document.SloughLessThan20;

    //Right Column
    lblDateNotifiedDietary.Text = Formatting.NullableDateTimeToString(Document.DateNotifiedDietary);
    lblDateNotifiedFamily.Text = Formatting.NullableDateTimeToString(Document.DateNotifiedFamily);
    lblDateNotifiedPhysician.Text = Formatting.NullableDateTimeToString(Document.DateNotifiedPhysician);

    lblPlanOfCareUpdated.Text = Document.PlanofCareUpdated;
    lblTreatmentResponse.Text = Document.TreatmentResponse;
    lblTreatment.Text = Document.Treatment;

    //All old assessments will have null for this new field.
    if (Document.HyperGranTreatedCode.HasValue)
      lblHyperGranulationTreatment.Text = Document.HyperGranTreated;

    lblParing.Text = Document.Paring;

    //Right Column
    if (!DocumentSettings.HasSetting("Tunneling"))
    {
      divTunneling.Visible = false;
    }
    if (!DocumentSettings.HasSetting("Undermining"))
    {
      divUndermining.Visible = false;
    }
    if (!DocumentSettings.HasSetting("SinusTract"))
    {
      divSinusTract.Visible = false;
    }

    #endregion

    #region Perephiral Skin Appearance

    lblTemperature.Text = Document.Temperature;

    lblBrawnyInduration.Text = Document.BrawnyInduration;
    lblCellulitis.Text = Document.Cellulitis; //Show old data only.
    lblEdema.Text = Document.Edema;
    lblEdemaNumericExtent.Text = Document.EdemaNumericExtent;
    lblExcoriation.Text = Document.Excoriation;
    lblInduration.Text = Document.Induration;
    lblNecrotic.Text = Document.NecroticTissue;
    lblRubor.Text = Document.Rubor;

    lblCallus.Text = Document.Callus;
    lblCrepitus.Text = Document.Crepitus;
    lblDryScaly.Text = Document.DryScaly;
    lblFluctuance.Text = Document.Fluctuance;
    lblFriable.Text = Document.Friable;
    lblMaceration.Text = Document.Maceration;
    lblMoist.Text = Document.Moist;
    lblRash.Text = Document.Rash;

    lblScarTissue.Text = Document.Scarring;
    lblShiny.Text = Document.Shiny;
    lblDenuded.Text = Document.Denuded;

    lblAtropheBlanche.Text = Document.AtrophieBlanche;
    lblCyanosis.Text = Document.Cyanosis;
    lblEcchymosis.Text = Document.Ecchymosis;
    lblErythema.Text = Document.Erythema;
    lblHemosiderosis.Text = Document.Hemosiderosis;
    lblPallor.Text = Document.Pallor;

    if (DocumentSettings.HasSetting("PeriGroupTexture"))
    {
      if (Document.NormalTexture.HasValue && Document.NormalTexture.Value)
      {
        lblNormalTextureForPatient.Text = "Yes";
        //Hide subItems
        divBrawnyInduration.Visible = false;
        divCellulitis.Visible = false;
        divEdema.Visible = false;
        divExcoriation.Visible = false;
        divInduration.Visible = false;
        divNecrotic.Visible = false;
        divCallus.Visible = false;
        divCrepitus.Visible = false;
        divFluctuance.Visible = false;
        divFriable.Visible = false;
        divRash.Visible = false;
        divScarTissue.Visible = false;
        divShiny.Visible = false;
        divDenuded.Visible = false;
      }
      else
      {
        trTextureNormal.Visible = false;
      }
    }
    else
    {
      lblNormalTextureForPatient.Text = "";
    }

    if (DocumentSettings.HasSetting("PeriGroupMoisture"))
    {
      if (Document.NormalMoisture.HasValue && Document.NormalMoisture.Value)
      {
        lblNormalMoistureForPatient.Text = "Yes";
        //Hide subItems
        divMoist.Visible = false;
        divDryScaly.Visible = false;
        divMaceration.Visible = false;
      }
      else
      {
        trMoistureNormal.Visible = false;
      }
    }
    else
    {
      lblNormalMoistureForPatient.Text = "";
    }

    if (DocumentSettings.HasSetting("PeriGroupColorsPresent"))
    {
      if (Document.NormalColor.HasValue && Document.NormalColor.Value)
      {
        lblNormalColorForPatient.Text = "Yes";
        //Hide subItems
        divAtropheBlanche.Visible = false;
        divCyanosis.Visible = false;
        divEcchymosis.Visible = false;
        divErythema.Visible = false;
        divHemosiderosis.Visible = false;
        divPallor.Visible = false;
        divRubor.Visible = false;
      }
      else
      {
        trColorNormal.Visible = false;
      }
    }
    else
    {
      lblNormalColorForPatient.Text = "";
    }

    lblSSOfInfection.Text = Document.SystematicInfection;

    if (!Methods.DisplayAnswer(lblSSOfInfection.Text) || lblSSOfInfection.Text == "No")
    {
      trSS1.Visible = false;
    }
    else
    {
      trSS1.Visible = true;

      string strSSConf = "";

      if (Document.SSSignsAndSymptoms == true)
      {
        strSSConf += "Signs & Symptoms Present ";

        string signsSymptomsDetails = "";
        if (Document.SSAbscess == true)
          signsSymptomsDetails += "Abscess, ";
        if (Document.SSInflammationExtendingToBone == true)
          signsSymptomsDetails += "Inflammation Extending to Bone, ";
        if (Document.SSPoorlyDefinedErythemalBorder == true)
          signsSymptomsDetails += "Poorly defined erythemal border, erythema disproportionate to wound size, red streaks extending from wound, ";
        if (Document.SSWarmthExtendingBeyondLocalPeriWound == true)
          signsSymptomsDetails += "Warmth extending beyond local peri-wound, ";
        if (Document.SSFever == true)
          signsSymptomsDetails += "Fever, ";
        if (Document.SSIncreasedEdema == true)
          signsSymptomsDetails += "Increased edema, swelling disproportionate to wound size or induration, ";
        if (Document.SSNewOnset == true)
          signsSymptomsDetails += "New onset or increase in pain, ";
        if (Document.SSMalaise == true)
          signsSymptomsDetails += "Malaise or general feeling or being unwell, ";
        if (Document.SSDrainageDisproportionate == true)
          signsSymptomsDetails += "Drainage disproportionate to wound size or increase in drainage, ";
        if (Document.SSDrainageThick == true)
          signsSymptomsDetails += "Drainage thick, purulent, or cream consistency, ";
        if (Document.SSFoulWoundOdor == true)
          signsSymptomsDetails += "Foul wound odor that persists after wound cleansing, ";
        if (Document.SSWoundStalling == true)
          signsSymptomsDetails += "Wound stalling or increase in size, ";
        if (Document.SSPocketing == true)
          signsSymptomsDetails += "Pocketing of wound base, ";
        if (Document.SSChangesInGranulationTissue == true)
          signsSymptomsDetails += "Changes in granulation tissue: decreased amount, friable, hypergranulation (cobblestone appearance), color change, ";
        if (Document.SSInfectionSeverity.HasValue())
          signsSymptomsDetails += ("Infection Severity:  " + Document.SSInfectionSeverity + ", ");
        if (Document.SSOther == true)
        {
          signsSymptomsDetails += "Other";
          if (Document.SSOtherDescription.HasValue())
            signsSymptomsDetails += ("(" + Document.SSOtherDescription + ")");
          signsSymptomsDetails += ", ";
        }
        signsSymptomsDetails = signsSymptomsDetails.Trim().Trim(',');

        if (signsSymptomsDetails.Trim() != "")
          strSSConf += ("(" + signsSymptomsDetails + ")");

        strSSConf += ", ";
      }

      if (Document.SSCAndSPending == true)
        strSSConf += "C&amp;S Pending, ";

      if (Document.SSXRay == true)
        strSSConf += "X-ray / Scan, ";

      if (Document.SSConfirmedLocal == true)
        strSSConf += "Confirmed Local, ";

      if (Document.SSConfirmedSystemic == true)
        strSSConf += "Confirmed Systemic, ";

      if (Document.SSSystemicAntibiotics == true)
        strSSConf += "Systemic Antibiotics Prescribed, ";

      if (Document.SSTopicalAntibiotics == true)
        strSSConf += "Topical Antibiotics Prescribed, ";

      lblSSList.Text = strSSConf.Trim().Trim(',');
    }

    #endregion

    #region Wound Base

    lblAdherentYellowSlough.Text = Document.AdherentYellowSlough;
    lblMoistYellowSlough.Text = Document.MoistYellowSlough;
    lblSlough.Text = Document.Slough;
    lblDryBlackEschar.Text = Document.DryBlackEschar;
    lblDryBlackEscharBogginess.Text = Document.Bogginess;
    lblDryBlackEscharFluctuance.Text = Document.DryEscharFluctuance;
    lblMoistBlackEschar.Text = Document.MoistBlackEschar;
    lblEschar.Text = Document.Eschar;
    lblRedGranulation.Text = Document.RedGranulation;

    if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
    {
      lblNonGranulation.Text = Document.NonGranulation;
      lblNonGranulationBiofilm.Text = Document.NonGranulationBiofilm;
      lblNonGranulationDessicated.Text = Document.NonGranulationDessicated;
      divNonGranulation.Visible = true;
    }
    else
      divNonGranulation.Visible = false;

    if (lblRedGranulation.Text == "" || lblRedGranulation.Text == "None")
    {
      divGranulationColor1.Visible = false;
      divGranulationColor2.Visible = false;
      divGranulationColor3.Visible = false;
      divGranulationTexture.Visible = false;
    }
    if (!lblNonGranulation.Text.HasValue() || lblNonGranulation.Text == "None" || divNonGranulation.Visible == false)
    {
      divNonGranulationBiofilm.Visible = false;
      divNonGranulationDessicated.Visible = false;
    }

    if (DocumentSettings.HasSetting("WoundLocationAndEtiologyDefaults"))
    {
      if (DocumentSettings.HasSetting("AWP"))
      {
        lblPrimaryWoundEtiologyTypeText.Text = "Primary Etiology:";
      }
      trPrimaryWoundEtiologyType.Visible = true;
    }

    lblGranulationColorGrey.Text = Document.GranulationColorGrey;
    lblGranulationColorPink.Text = Document.GranulationColorPink;
    lblGranulationColorRed.Text = Document.GranulationColorRed;

    lblGranulationTexture.Text = Document.GranulationTexture;
    lblEpithelialization.Text = Document.Epithialization;

    #endregion

    #region Exposure

    lblTendonExposed.Text = Document.ExposedTendon;
    lblExposedTendonNecrosis.Text = Document.ExposedTendonNecrosis;
    lblLigamentExposed.Text = Document.ExposedLigament;
    lblExposedLigamentNecrosis.Text = Document.ExposedLigamentNecrosis;
    lblMuscleExposed.Text = Document.ExposedMuscle;
    lblExposedMuscleNecrosis.Text = Document.ExposedMuscleNecrosis;
    lblJointExposed.Text = Document.ExposedJoint;
    lblExposedJointNecrosis.Text = Document.ExposedJointNecrosis;
    lblBoneExposed.Text = Document.ExposedBone;
    lblExposedBoneNecrosis.Text = Document.ExposedBoneNecrosis;
    lblCapsuleExposed.Text = Document.CapsuleExposed;
    lblExposedCapsuleNecrosis.Text = Document.CapsuleExposedNecrosis;
    lblAdiposeExposed.Text = Document.ExposedAdipose;
    lblExposedAdiposeNecrosis.Text = Document.ExposedAdiposeNecrosis;
    lblLimitedBreakdownOfSkin.Text = Document.LimitedBreakdownOfSkin;
    if (Document.Version == 4)
    {
      tdLimitedToBreakdownOfSkin.Visible = false;
      tdLimitedByBreakdownOfSkin.Visible = true;
    }

    if (DocumentSettings.HasSetting("SuspectedOsteomyelitis"))
    {
      lblSuspectedOsteomyelitis.Text = Document.SuspectedOsteomyelitis;
    }
    else
    {
      trSuspectedOsteomyelitis.Visible = false;
    }
    lblLowerExtremityEdema.Text = Document.LowerExtremityEdema;
    lblImmobility.Text = Document.Immobility;

    lblProtectiveSensation.Text = Document.ProtectiveSensation;
    lblInadequateNutrition.Text = Document.InadequateNutrition;
    lbldecreasedPerfusion.Text = Document.DecreasedPerfusion;

    #endregion

    #region Patient Compliance

    if (DocumentSettings.HasSetting("GeneralCompliance"))
    {
      lblGeneralCompliance.Text = Document.GeneralCompliance;
    }
    else
      trGeneralCompliance.Visible = false;

    if (DocumentSettings.HasSetting("Compression"))
    {
      lblCompression.Text = Document.ComplianceCompression;
    }
    else
      trCompression.Visible = false;

    lblDiet.Text = Document.ComplianceDiet;
    lblDressingChanges.Text = Document.ComplianceDressing;
    lblExercise.Text = Document.ComplianceExercise;
    lblLimbElevation.Text = Document.ComplianceLimb;
    lblMedication.Text = Document.ComplianceMedication;
    lblOffLoadingProtection.Text = Document.ComplianceOffload;
    lblSmokingCessation.Text = Document.ComplianceSmoking;
    lblWoundVisits.Text = Document.ComplianceWoundVisits;
    lblHBOVisits.Text = Document.ComplianceHBOVisits;

    lblOther.Text = Document.ComplianceOther;

    #endregion

    #region advanced products

    StringBuilder sbProducts = new StringBuilder("");
    bool firstProduct = true;
    foreach (WoundAssessmentDocument.AdvancedProduct product in Document.ProductsUsed)
    {
      try
      {
        if (firstProduct)
        {
          sbProducts.Append(product.AdvancedProductName);
          firstProduct = false;
        }
        else
          sbProducts.Append(", " + product.AdvancedProductName);
      }
      catch (Exception e)
      {
        Response.Write(e.ToString());
      }
    }
    lblAdvancedProducts.Text = sbProducts.ToString();

    #endregion

    #region PQRS Measure 131

    if (CurrentFacility.Settings.HasSetting("PQRSMeasure131"))
    {
      imgPainPatientIsNotEligible.Visible = true;
      lblPainPatientIsNotEligibleText.Visible = true;

      if (Document.PainPatientIsNotEligible.HasValue && Document.PainPatientIsNotEligible.Value)
      {
        imgPainPatientIsNotEligible.ImageUrl = checkbox_checked;
        trPainPatientIsNotEligible.Visible = true;
        lblPainPatientIsNotEligibleReason.Text = Document.PainPatientIsNotEligibleReason.Sanitize();
        if (Document.PainPatientIsNotEligibleReason == "Other")
        {
          trPainPatientIsNotEligibleOther.Visible = true;
          lblPainPatientIsNotEligibleReasonOther.Text = Document.PainPatientIsNotEligibleReasonOther.Sanitize();
        }
      }
    }
    #endregion

    //Handle signatures
    if (Document.GetSignatures().Count > 0)
    {
      rptESigsWoundAssessment.DataSource = Document.GetSignatures();
      rptESigsWoundAssessment.DataBind();
    }
    else
    {
      divESigsWoundAssessment.Visible = false;
    }

    if (Document.Properties.ParentDocumentID.HasValue)
    {
      var treatmentNotesDocument = DocumentLibrary.Find<WoundTreatmentNotesDocument>(Document.PatientID.Value, Document.VisitID.Value, Document.Properties.ParentDocumentID.Value);
      if (treatmentNotesDocument != null)
      {
        ucTreatmentNotes.TreatmentNoteDocumentInstance = treatmentNotesDocument;
        lblEnteredByTreatmentNotes.Text = "<b>Treatment Notes Entered By:</b> " + treatmentNotesDocument.Properties.User.NameWithCredentials + " on " +
          treatmentNotesDocument.Properties.DateAdded.AddHours(this.CurrentFacility.HourDifferenceBetweenPittsburgh).ToString(SessionManager.TwentyFourHourTime ? "MM/dd/yyyy HH:mm:ss" : "MM/dd/yyyy hh:mm:ss tt");

        if (treatmentNotesDocument.GetSignatures().Count > 0)
        {
          rptESigsTreatmentNotes.DataSource = treatmentNotesDocument.GetSignatures();
          rptESigsTreatmentNotes.DataBind();
        }
        else
        {
          divESigsTreatmentNotes.Visible = false;
        }
      }
      else
      {
        ucTreatmentNotes.Visible = false;
        divTreatmentNotes.Visible = false;
        divESigsTreatmentNotes.Visible = false;
      }
    }

    //Hides stuff based on facility settings
    CustomizeFormForFacilityPreferences();



    //divHyperGranulationTreated is not shown for Accelecare or when Hypergranulated setting is off in editor, so hide in viewer also
    if (CurrentFacility.Settings.HasSetting("AccelecareClient") || !CurrentFacility.Settings.HasSetting("Hypergranulated"))
      divHyperGranulationTreated.Visible = false;

    #region Set divWoundDetails Visibility
    // Only show the Wound Procedures content group if the table has rows visible - row visibility controlled by logic above in Wound Details region above.
    // Will set content group visibility variable to true and break out of foreach after it finds the first visible table row.
    bool _showDivWoundDetails = false;
    foreach (HtmlTableRow row in tableWoundDetails.Rows)
    {
      if (row.Visible)
      {
        _showDivWoundDetails = true;
        break;
      }
    }

    if (!CurrentFacility.Settings.HasSetting("AccelecareClient"))
      divWoundDetails.Visible = _showDivWoundDetails;
    else
      divWoundDetails.Visible = false;
    #endregion

    divDryBlackEscharBogginess.Visible = this.CurrentFacility.Settings.HasSetting("WTNClient") && lblDryBlackEscharBogginess.Text.HasValue();
    divDryBlackEscharFluctuance.Visible = this.CurrentFacility.Settings.HasSetting("WTNClient") && lblDryBlackEscharFluctuance.Text.HasValue();
    trEdemaNumericExtent.Visible = this.CurrentFacility.Settings.HasSetting("WTNClient");

    //BWAT Fields
    if (CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment") && Document.BWATScore.HasValue)
    {
      //Set visibility of items that should/or shouldnt be displayed
      if (CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      {
        divBWATScore.Visible = true;
        divDepthDescription.Visible = true;
        divEdges.Visible = true;
        divEpithelialization.Visible = true;
        divExudateType.Visible = true;
        trExudateAmount.Visible = true;
        divNecroticTissueType.Visible = true;
        divNecroticTissueAmount.Visible = true;
        divSkinColorSurroundingWound.Visible = true;
        divPeripheralTissueEdema.Visible = true;
        divPeripheralTissueInduration.Visible = true;
        divGranulationTissueType.Visible = true;
      }

      divGranulation.Visible = false;
      divEschar.Visible = false;
      divWoundMargin.Visible = false;
      divDryBlackEschar.Visible = false;
      divMoistBlackEschar.Visible = false;
      divGranulationColor1.Visible = false;
      divGranulationColor2.Visible = false;
      divGranulationColor3.Visible = false;
      divGranulationColor4.Visible = false;

      lblBWATScore.Text = (Document.BWATScore.HasValue ? String.Format("BWAT Score: {0}", Document.BWATScore.ToString()) : String.Empty);
      lblDepthDescription.Text = Document.DepthDescription;
      lblEdges.Text = Document.Edges;
      lblNecroticTissueType.Text = Document.NecroticTissueType;
      lblNecroticTissueAmount.Text = Document.NecroticTissueAmount;
      lblSkinColorSurroundingWound.Text = Document.SkinColorSurroundingWound;
      lblPeripheralTissueEdema.Text = Document.PeripheralTissueEdema;
      lblPeripheralTissueInduration.Text = Document.PeripheralTissueInduration;
      lblGranulationTissueType.Text = Document.GranulationTissueType;
      lblExudateAmmount.Text = Document.ExudateAmountBWAT;
      lblExudateType.Text = Document.ExudateType;
      lblEpithelialization.Text = Document.EpithelializationBWAT;

      if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      {
        if (Document.BWATScore.HasValue)
          divBWATScore.Visible = true;
        if (Document.DepthDescription.HasValue())
          divDepthDescription.Visible = true;
        if (Document.Edges.HasValue())
          divEdges.Visible = true;
        if (Document.NecroticTissueType.HasValue())
          divNecroticTissueType.Visible = true;
        if (Document.NecroticTissueAmount.HasValue())
          divNecroticTissueAmount.Visible = true;
        if (Document.SkinColorSurroundingWound.HasValue())
          divSkinColorSurroundingWound.Visible = true;
        if (Document.PeripheralTissueEdema.HasValue())
          divPeripheralTissueEdema.Visible = true;
        if (Document.PeripheralTissueInduration.HasValue())
          divPeripheralTissueInduration.Visible = true;
        if (Document.GranulationTissueType.HasValue())
          divGranulationTissueType.Visible = true;
      }
      ProcessPrintAllQuestions();
    }
  }

  public override bool UsePhotos
  {
    get
    {
      return DocumentSettings.HasSetting("Photo");
    }
  }

  #endregion

  #region Methods

  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      #region Wound Status

      if (!Methods.DisplayAnswer(lblTreatmentDuration.Text))
        divTreatmentDuration.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundDateAquired.Text))
        trDateWoundAcquired.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundCondition.Text))
        trWoundCondition.Visible = false;
      if (!Methods.DisplayAnswer(lblAcquiredAtFacility.Text))
        trAcquiredAtFacility.Visible = false;
      if (!Methods.DisplayAnswer(lblAcquiredUnit.Text))
        trAcquiredUnit.Visible = false;
      if (!Methods.DisplayAnswer(lblRecurrence.Text))
        trRecurrence.Visible = false;
      if (!Methods.DisplayAnswer(lblOriginalWound.Text))
        trOriginalWound.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundNotes.Text))
        trWoundNotes.Visible = false;
      if (!Methods.DisplayAnswer(lblAccidentResult.Text))
        trAccidentResult.Visible = false;
      if (!Methods.DisplayAnswer(lblAccidentDate.Text))
        trAccidentDate.Visible = false;
      if (!Methods.DisplayAnswer(lblResponsibleParty.Text))
        trResponsibleParty.Visible = false;
      if (!Methods.DisplayAnswer(lblAvoidableWound.Text))
        trAvoidableWound.Visible = false;
      if (!Methods.DisplayAnswer(lblResolutionDate1.Text))
        trResolutionDate1.Visible = false;

      #endregion

      #region Wound Measurements

      if (!Methods.DisplayAnswer(lblLength.Text))
        trLength.Visible = false;
      if (!Methods.DisplayAnswer(lblWidth.Text))
        trWidth.Visible = false;
      if (!Methods.DisplayAnswer(lblDepth.Text))
        trDepth.Visible = false;
      if (imgNoMeasurableDepth.ImageUrl == checkbox_unchecked)
        trNoMeasurableDepth.Visible = false;
      if (!Methods.DisplayAnswer(lblHypergranulated.Text))
        divHypergranulated.Visible = false;
      if (!Methods.DisplayAnswer(lblArea.Text))
        trArea.Visible = false;
      if (!Methods.DisplayAnswer(lblAreaTA.Text) && !DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_PROVIDER_INTEGRATION))
      {
        trAreaTA.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblVolume.Text))
        trVolume.Visible = false;
      if (!Methods.DisplayAnswer(lblTunnelingOrUndermining.Text))
        divTunnelingorUndermining.Visible = false;
      if (!Methods.DisplayAnswer(lblTunnelingUnderminingPosition.Text))
        divTunnelingOrUnderminingDescription1.Visible = false;
      if (!Methods.DisplayAnswer(lblTunnelingUnderminingDistance.Text))
        divTunnelingOrUnderminingDescription2.Visible = false;
      if (!Methods.DisplayAnswer(lblTunneling.Text))
        divTunneling.Visible = false;
      if (!Methods.DisplayAnswer(lblUndermining.Text))
        divUndermining.Visible = false;
      if (!Methods.DisplayAnswer(lblSinusTract.Text))
        divSinusTract.Visible = false;

      if (Methods.ControlIsEmpty(divWoundMeasurements))
        divWoundMeasurements.Visible = false;

      #endregion

      #region Wound Description

      if (!Methods.DisplayAnswer(lblWoundEncounter.Text))
        divWoundEncounter.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundProgress.Text))
        divWoundProgress.Visible = false;
      if (!Methods.DisplayAnswer(lblStage.Text))
        trWoundStage.Visible = false;
      if (!Methods.DisplayAnswer(lblExudateAmmount.Text))
        trExudateAmount.Visible = false;
      if (!Methods.DisplayAnswer(lblExudateType.Text))
        divExudateType.Visible = false;
      if (!Methods.DisplayAnswer(lblColor.Text))
        divColor.Visible = false;
      if (!Methods.DisplayAnswer(lblSurroundingSkinColor.Text))
        divSurroundingSkinColor.Visible = false;
      if (!Methods.DisplayAnswer(lblSurroundingSkin.Text))
        divSurroundingSkin.Visible = false;
      if (!Methods.DisplayAnswer(lblCultureSent.Text))
        divCultureSent.Visible = false;
      if (!Methods.DisplayAnswer(lblDateCultureSent.Text))
        divdateCultureSent.Visible = false;
      if (!Methods.DisplayAnswer(lblOdor.Text))
        divOdor.Visible = false;
      if (!Methods.DisplayAnswer(lblPain.Text))
        divPain.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundMargin.Text))
        divWoundMargin.Visible = false;
      if (!Methods.DisplayAnswer(lblSloughLessThan20.Text))
        divSloughLessThan20.Visible = false;
      if (!Methods.DisplayAnswer(lblPushTissueType.Text))
        divPushTissueType.Visible = false;
      if (!Methods.DisplayAnswer(lblPushScore.Text))
        divPushScore.Visible = false;

      if (!CheckIfTableContainsVisibleRows(tblWoundDescriptionDetails))
        tblWoundDescriptionDetails.Visible = false;


      if (CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment"))
      {
        if (!Methods.DisplayAnswer(lblBWATScore.Text))
          divBWATScore.Visible = false;
        if (!Methods.DisplayAnswer(lblDepthDescription.Text))
          divDepthDescription.Visible = false;
        if (!Methods.DisplayAnswer(lblEdges.Text))
          divEdges.Visible = false;
        if (!Methods.DisplayAnswer(lblNecroticTissueType.Text))
          divNecroticTissueType.Visible = false;
        if (!Methods.DisplayAnswer(lblNecroticTissueAmount.Text))
          divNecroticTissueAmount.Visible = false;
        if (!Methods.DisplayAnswer(lblSkinColorSurroundingWound.Text))
          divSkinColorSurroundingWound.Visible = false;
        if (!Methods.DisplayAnswer(lblPeripheralTissueEdema.Text))
          divPeripheralTissueEdema.Visible = false;
        if (!Methods.DisplayAnswer(lblPeripheralTissueInduration.Text))
          divPeripheralTissueInduration.Visible = false;
        if (!Methods.DisplayAnswer(lblGranulationTissueType.Text))
          divGranulationTissueType.Visible = false;
      }

      #region divWoundBase

      if (!Methods.DisplayAnswer(lblAdherentYellowSlough.Text))
        divAdherentYellowSlough.Visible = false;
      if (!Methods.DisplayAnswer(lblMoistYellowSlough.Text))
        divMoistYellowSlough.Visible = false;
      if (!Methods.DisplayAnswer(lblSlough.Text))
        divSlough.Visible = false;
      if (!Methods.DisplayAnswer(lblDryBlackEschar.Text))
        divDryBlackEschar.Visible = false;
      if (!Methods.DisplayAnswer(lblDryBlackEscharBogginess.Text))
        divDryBlackEscharBogginess.Visible = false;
      if (!Methods.DisplayAnswer(lblDryBlackEscharFluctuance.Text) || !(this.CurrentFacility.Settings.HasSetting("WTNClient")))
        divDryBlackEscharFluctuance.Visible = false;
      if (!Methods.DisplayAnswer(lblMoistBlackEschar.Text))
        divMoistBlackEschar.Visible = false;
      if (!Methods.DisplayAnswer(lblEschar.Text))
        divEschar.Visible = false;
      if (!Methods.DisplayAnswer(lblEpithelialization.Text))
        divEpithelialization.Visible = false;
      if (!Methods.DisplayAnswer(lblRedGranulation.Text))
        divGranulation.Visible = false;
      if (!Methods.DisplayAnswer(lblGranulationTexture.Text))
        divGranulationTexture.Visible = false;
      if (!Methods.DisplayAnswer(lblGranulationColorGrey.Text))
        divGranulationColor1.Visible = false;
      if (!Methods.DisplayAnswer(lblGranulationColorRed.Text))
        divGranulationColor2.Visible = false;
      if (!Methods.DisplayAnswer(lblGranulationColorPink.Text))
        divGranulationColor3.Visible = false;
      if (!Methods.DisplayAnswer(lblNonGranulation.Text))
        divNonGranulation.Visible = false;
      if (!Methods.DisplayAnswer(lblNonGranulationBiofilm.Text))
        divNonGranulationBiofilm.Visible = false;
      if (!Methods.DisplayAnswer(lblNonGranulationDessicated.Text))
        divNonGranulationDessicated.Visible = false;

      #endregion

      #region Exposed Structure

      if (!Methods.DisplayAnswer(lblTendonExposed.Text))
        trTendonExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedTendonNecrosis.Text))
        trExposedTendonNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblLigamentExposed.Text))
        divLigamentExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedLigamentNecrosis.Text))
        divExposedLigamentNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblMuscleExposed.Text))
        trMuscleExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedMuscleNecrosis.Text))
        divExposedMuscleNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblJointExposed.Text))
        trJointExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedJointNecrosis.Text))
        divExposedJointNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblBoneExposed.Text))
        trBoneExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedBoneNecrosis.Text))
        divExposedBoneNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblCapsuleExposed.Text))
        trCapsuleExposded.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedCapsuleNecrosis.Text))
        divExposedCapsuleNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblAdiposeExposed.Text))
        divAdiposeExposed.Visible = false;
      if (!Methods.DisplayAnswer(lblExposedAdiposeNecrosis.Text))
        divExposedAdiposeNecrosis.Visible = false;
      if (!Methods.DisplayAnswer(lblLimitedBreakdownOfSkin.Text))
        divLimitedBreakdownOfSkin.Visible = false;
      if (DocumentSettings.HasSetting("SuspectedOsteomyelitis"))
      {
        if (!Methods.DisplayAnswer(lblSuspectedOsteomyelitis.Text))
          trSuspectedOsteomyelitis.Visible = false;
      }
      else
      {
        trSuspectedOsteomyelitis.Visible = false;
      }
      if (!Methods.DisplayAnswer(lblLowerExtremityEdema.Text))
        divLowerExtremityEdema.Visible = false;
      if (!Methods.DisplayAnswer(lblImmobility.Text))
        divImmobility.Visible = false;
      if (!Methods.DisplayAnswer(lblProtectiveSensation.Text))
        divProtectiveSensation.Visible = false;
      if (!Methods.DisplayAnswer(lblInadequateNutrition.Text))
        divInadequateNutrition.Visible = false;
      if (!Methods.DisplayAnswer(lbldecreasedPerfusion.Text))
        divdecreasedPerfusion.Visible = false;

      if ((!Methods.DisplayAnswer(lblLowerExtremityEdema.Text)) && (!Methods.DisplayAnswer(lblImmobility.Text)) && (!Methods.DisplayAnswer(lblProtectiveSensation.Text)) && (!Methods.DisplayAnswer(lblInadequateNutrition.Text)) && (!Methods.DisplayAnswer(lbldecreasedPerfusion.Text)))
        divMisc.Visible = false;

      #endregion

      #endregion

      #region divWoundDetails

      if (!Methods.DisplayAnswer(lblDateNotifiedDietary.Text))
        divNotificationDietary.Visible = false;
      if (!Methods.DisplayAnswer(lblDateNotifiedFamily.Text))
        divNotificationFamily.Visible = false;
      if (!Methods.DisplayAnswer(lblDateNotifiedPhysician.Text))
        divNotificationPhysician.Visible = false;
      if (!Methods.DisplayAnswer(lblPlanOfCareUpdated.Text))
        divPlanOfCareUpdated.Visible = false;
      if (!Methods.DisplayAnswer(lblTreatmentResponse.Text))
        divTreatmentResponse.Visible = false;
      if (!Methods.DisplayAnswer(lblTreatment.Text))
        divTreatment.Visible = false;
      if (!Methods.DisplayAnswer(lblParing.Text))
        divParing.Visible = false;
      if (!Methods.DisplayAnswer(lblHyperGranulationTreatment.Text))
        divHyperGranulationTreated.Visible = false;
      if (Methods.ControlIsEmpty(divWoundDetails))
        divWoundDetails.Visible = false;

      #endregion

      #region NonCompliance

      if (!Methods.DisplayAnswer(lblGeneralCompliance.Text))
        trGeneralCompliance.Visible = false;
      if (!Methods.DisplayAnswer(lblCompression.Text))
        trCompression.Visible = false;
      if (!Methods.DisplayAnswer(lblDiet.Text))
        trNonCompDiet.Visible = false;
      if (!Methods.DisplayAnswer(lblDressingChanges.Text))
        trNonCompDressingChanges.Visible = false;
      if (!Methods.DisplayAnswer(lblExercise.Text))
        trNonCompExercise.Visible = false;
      if (!Methods.DisplayAnswer(lblLimbElevation.Text))
        trNonCompLimElevation.Visible = false;
      if (!Methods.DisplayAnswer(lblMedication.Text))
        trNonCompMedication.Visible = false;
      if (!Methods.DisplayAnswer(lblOffLoadingProtection.Text))
        trNonCompOffloading.Visible = false;
      if (!Methods.DisplayAnswer(lblSmokingCessation.Text))
        trNonCompSmoking.Visible = false;
      if (!Methods.DisplayAnswer(lblWoundVisits.Text))
        trNonCompWoundVisits.Visible = false;
      if (!Methods.DisplayAnswer(lblHBOVisits.Text))
        trNonCompHBOVisits.Visible = false;
      if (!Methods.DisplayAnswer(lblOther.Text))
        trNonCompOther.Visible = false;

      if (Methods.ControlIsEmpty(divPatientAdherence))
        divPatientAdherence.Visible = false;

      #endregion

      #region Peripheral Skin Appearance

      #region Texture
      if (!Methods.DisplayAnswer(lblBrawnyInduration.Text)
          && !Methods.DisplayAnswer(lblCellulitis.Text)
          && !Methods.DisplayAnswer(lblEdema.Text)
          && !Methods.DisplayAnswer(lblEdemaNumericExtent.Text)
          && !Methods.DisplayAnswer(lblExcoriation.Text)
          && !Methods.DisplayAnswer(lblInduration.Text)
          && !Methods.DisplayAnswer(lblNecrotic.Text)
          && !Methods.DisplayAnswer(lblRubor.Text)
          && !Methods.DisplayAnswer(lblCallus.Text)
          && !Methods.DisplayAnswer(lblCrepitus.Text)
          && !Methods.DisplayAnswer(lblFluctuance.Text)
          && !Methods.DisplayAnswer(lblFriable.Text)
          && !Methods.DisplayAnswer(lblRash.Text)
          && !Methods.DisplayAnswer(lblScarTissue.Text)
          && !Methods.DisplayAnswer(lblShiny.Text)
          && !Methods.DisplayAnswer(lblDenuded.Text))
      {
        divBrawnyInduration.Visible = false;
        divCellulitis.Visible = false;
        divEdema.Visible = false;
        trEdemaNumericExtent.Visible = false;
        divExcoriation.Visible = false;
        divInduration.Visible = false;
        divNecrotic.Visible = false;
        divRubor.Visible = false;
        divCallus.Visible = false;
        divCrepitus.Visible = false;
        divFluctuance.Visible = false;
        divFriable.Visible = false;
        divRash.Visible = false;
        divScarTissue.Visible = false;
        divShiny.Visible = false;
        divDenuded.Visible = false;
        if (Document.NormalTexture.HasValue && Document.NormalTexture.Value && CurrentFacility.Settings.HasSetting("PeriGroupTexture"))
        {
          trTextureNormal.Visible = true;
          tblTexture.Visible = true;
        }
        else
        {
          trTextureNormal.Visible = false;
          tblTexture.Visible = false;
        }
      }
      else if (CurrentFacility.Settings.HasSetting("PeriGroupTexture"))
      {
        tblTexture.Visible = true;
        trTextureNormal.Visible = false;
        if (!Methods.DisplayAnswer(lblBrawnyInduration.Text))
          divBrawnyInduration.Visible = false;
        if (!Methods.DisplayAnswer(lblCellulitis.Text))
          divCellulitis.Visible = false;
        if (!Methods.DisplayAnswer(lblEdema.Text))
          divEdema.Visible = false;
        if (!Methods.DisplayAnswer(lblEdemaNumericExtent.Text))
          trEdemaNumericExtent.Visible = false;
        if (!Methods.DisplayAnswer(lblExcoriation.Text))
          divExcoriation.Visible = false;
        if (!Methods.DisplayAnswer(lblInduration.Text))
          divInduration.Visible = false;
        if (!Methods.DisplayAnswer(lblNecrotic.Text))
          divNecrotic.Visible = false;
        if (!Methods.DisplayAnswer(lblCallus.Text))
          divCallus.Visible = false;
        if (!Methods.DisplayAnswer(lblCrepitus.Text))
          divCrepitus.Visible = false;
        if (!Methods.DisplayAnswer(lblFluctuance.Text))
          divFluctuance.Visible = false;
        if (!Methods.DisplayAnswer(lblFriable.Text))
          divFriable.Visible = false;
        if (!Methods.DisplayAnswer(lblRash.Text))
          divRash.Visible = false;
        if (!Methods.DisplayAnswer(lblScarTissue.Text))
          divScarTissue.Visible = false;
        if (!Methods.DisplayAnswer(lblShiny.Text))
          divShiny.Visible = false;
        if (!Methods.DisplayAnswer(lblDenuded.Text))
          divDenuded.Visible = false;
      }
      else
      {
        trTextureNormal.Visible = false;
        tblTexture.Visible = false;
      }

      #endregion

      #region Moisture

      if (!Methods.DisplayAnswer(lblDryScaly.Text)
          && !Methods.DisplayAnswer(lblMoist.Text)
          && !Methods.DisplayAnswer(lblMaceration.Text))
      {
        divDryScaly.Visible = false;
        divMoist.Visible = false;
        divMaceration.Visible = false;
        if (Document.NormalMoisture.HasValue && Document.NormalMoisture.Value && CurrentFacility.Settings.HasSetting("PeriGroupMoisture"))
        {
          trMoistureNormal.Visible = true;
          tblMoisture.Visible = true;
        }
        else
        {
          trMoistureNormal.Visible = false;
          tblMoisture.Visible = false;
        }
      }
      else if (CurrentFacility.Settings.HasSetting("PeriGroupMoisture"))
      {
        tblMoisture.Visible = true;
        trMoistureNormal.Visible = false;
        if (!Methods.DisplayAnswer(lblDryScaly.Text))
          divDryScaly.Visible = false;
        if (!Methods.DisplayAnswer(lblMoist.Text))
          divMoist.Visible = false;
        if (!Methods.DisplayAnswer(lblMaceration.Text))
          divMaceration.Visible = false;

      }
      else
      {
        trMoistureNormal.Visible = false;
        tblMoisture.Visible = false;
      }

      #endregion

      #region Color
      if (!Methods.DisplayAnswer(lblAtropheBlanche.Text)
          && !Methods.DisplayAnswer(lblCyanosis.Text)
          && !Methods.DisplayAnswer(lblEcchymosis.Text)
          && !Methods.DisplayAnswer(lblErythema.Text)
          && !Methods.DisplayAnswer(lblHemosiderosis.Text)
          && !Methods.DisplayAnswer(lblPallor.Text)
          && !Methods.DisplayAnswer(lblRubor.Text)
       )
      {
        divAtropheBlanche.Visible = false;
        divCyanosis.Visible = false;
        divEcchymosis.Visible = false;
        divErythema.Visible = false;
        divHemosiderosis.Visible = false;
        divPallor.Visible = false;
        divRubor.Visible = false;
        if (Document.NormalColor.HasValue && Document.NormalColor.Value && CurrentFacility.Settings.HasSetting("PeriGroupColorsPresent"))
        {
          trColorNormal.Visible = true;
          tblColorsPresent.Visible = true;
        }
        else
        {
          trColorNormal.Visible = false;
          tblColorsPresent.Visible = false;
        }
      }
      else if (CurrentFacility.Settings.HasSetting("PeriGroupColorsPresent"))
      {
        tblColorsPresent.Visible = true;
        trColorNormal.Visible = false;
        if (!Methods.DisplayAnswer(lblAtropheBlanche.Text))
          divAtropheBlanche.Visible = false;
        if (!Methods.DisplayAnswer(lblCyanosis.Text))
          divCyanosis.Visible = false;
        if (!Methods.DisplayAnswer(lblEcchymosis.Text))
          divEcchymosis.Visible = false;
        if (!Methods.DisplayAnswer(lblErythema.Text))
          divErythema.Visible = false;
        if (!Methods.DisplayAnswer(lblHemosiderosis.Text))
          divHemosiderosis.Visible = false;
        if (!Methods.DisplayAnswer(lblPallor.Text))
          divPallor.Visible = false;
        if (!Methods.DisplayAnswer(lblRubor.Text))
          divRubor.Visible = false;

      }
      else
      {
        trColorNormal.Visible = false;
        tblColorsPresent.Visible = false;
      }

      #endregion


      if (!Methods.DisplayAnswer(lblTemperature.Text))
        divPeriTemperature.Visible = false;
      if (!Methods.DisplayAnswer(lblTemperature.Text))
        divPeriTemperatureHeader.Visible = false;
      if (!Methods.DisplayAnswer(lblSSOfInfection.Text))
      {
        divSystemicInfection.Visible = false;
        divPeriSystemicInfectionHeader.Visible = false;
        trSS1.Visible = false;
      }
      else
      {
        if (!Methods.DisplayAnswer(lblSSList.Text))
          trSS1.Visible = false;
      }

      if (!Methods.DisplayAnswer(lblLocalPulse.Text))
      {
        divLocalPulseHeader.Visible = false;
        divLocalPulse.Visible = false;
      }

      #endregion

      if (!Methods.DisplayAnswer(lblAdvancedProducts.Text))
        divAdvancedProduct.Visible = false;
    }

    if (this.CurrentFacility.Settings.HasSetting("PrintAllQuestions") && this.CurrentFacility.Settings.HasSetting("EnableBWATScoringInWoundAssessment") && !lblBWATScore.Text.HasValue())
    {
      divBWATScore.Visible = false;
      divDepthDescription.Visible = false;
      divEdges.Visible = false;
      divNecroticTissueType.Visible = false;
      divNecroticTissueAmount.Visible = false;
      divSkinColorSurroundingWound.Visible = false;
      divPeripheralTissueEdema.Visible = false;
      divPeripheralTissueInduration.Visible = false;
      divGranulationTissueType.Visible = false;
    }

    bool _showWoundBase = CheckIfTableContainsVisibleRows(divWoundBase);
    divWoundBase.Visible = _showWoundBase;
    woundBaseHeader.Visible = _showWoundBase;

    bool _showExposedStructures = CheckIfTableContainsVisibleRows(divExposedStructure);
    exposedStructureHeader.Visible = _showExposedStructures;
    divExposedStructure.Visible = _showExposedStructures;

    if (!tblWoundDescriptionDetails.Visible && !divWoundBase.Visible && !divExposedStructure.Visible)
    {
      divWoundDescription.Visible = false;
    }
  }

  private bool CheckIfTableContainsVisibleRows(HtmlTable table)
  {
    bool _hasVisibleRows = false;
    foreach (HtmlTableRow _row in table.Rows)
    {
      if (_row.Visible && !_hasVisibleRows)
      {
        _hasVisibleRows = _row.Visible;
      }
    }

    return _hasVisibleRows;
  }

  private void CustomizeFormForFacilityPreferences()
  {
    if (DocumentSettings.HasSetting("AccelecareClient"))
    {
      litPeripheralTitle.Text = "Periwound Skin Appearance";
      lblAdherentYellowSloughTitle.Text = "Adherent Fibrinous Slough:";
      lblMoistYellowSloughTitle.Text = "Non Adherent Slough:";
      divGranulationColor4.Visible = true;
      divHypergranulated.Visible = false;
    }
    else
    {
      litPeripheralTitle.Text = "Periwound Skin Appearance";
      lblAdherentYellowSloughTitle.Text = "Adherent Yellow Slough:";
      lblMoistYellowSloughTitle.Text = "Moist Yellow Slough:";
      divGranulationColor4.Visible = false;
      divWeeksInTreatment.Visible = false;
      divHypergranulated.Visible = true;
    }

    if (DocumentSettings.HasSetting("Compression"))
      trCompression.Visible = true;
    else
      trCompression.Visible = false;

    if (!DocumentSettings.HasSetting("TreatmentDuration"))
      divTreatmentDuration.Visible = false;
    if (!DocumentSettings.HasSetting("Hypergranulated"))
      divHypergranulated.Visible = false;
    divPushScore.Visible = (DocumentSettings.HasSetting("PushTool") && (Document.WoundTypeCode == 1));
    divPushTissueType.Visible = (DocumentSettings.HasSetting("PushTool") && (Document.WoundTypeCode == 1));

    #region Wound Measurements

    //Tunneling Or Undermining
    if (DocumentSettings.HasSetting("Tunneling") || DocumentSettings.HasSetting("Undermining"))
    {
      divTunnelingorUndermining.Visible = false;
      divTunnelingOrUnderminingDescription1.Visible = false;
      divTunnelingOrUnderminingDescription2.Visible = false;
    }
    else if (!DocumentSettings.HasSetting("TunnelingUnderminingDescription"))
    {
      divTunnelingOrUnderminingDescription1.Visible = false;
      divTunnelingOrUnderminingDescription2.Visible = false;
    }

    #endregion

    #region Wound Details

    if (!DocumentSettings.HasSetting("WoundProgress"))
      divWoundProgress.Visible = false;

    if (!DocumentSettings.HasSetting("ExudateType"))
      divExudateType.Visible = false;

    if (!DocumentSettings.HasSetting("Color"))
      divColor.Visible = false;

    if (!DocumentSettings.HasSetting("SurroundingSkinColor") || Document.WoundTypeCode != 1)
      divSurroundingSkinColor.Visible = false;

    if (!DocumentSettings.HasSetting("SurroundingSkin") || Document.WoundTypeCode != 1)
      divSurroundingSkin.Visible = false;

    if (!DocumentSettings.HasSetting("CultureSent"))
      divCultureSent.Visible = false;
    if (!DocumentSettings.HasSetting("DateSent"))
      divdateCultureSent.Visible = false;
    if (!DocumentSettings.HasSetting("SystematicInfection"))
    {
      divSystemicInfection.Visible = false;
      divPeriSystemicInfectionHeader.Visible = false;
      trSS1.Visible = false;
    }
    if (!DocumentSettings.HasSetting("LocalPulse"))
    {
      divLocalPulse.Visible = false;
      divLocalPulseHeader.Visible = false;
    }
    if (!DocumentSettings.HasSetting("Odor"))
      divOdor.Visible = false;
    if (!DocumentSettings.HasSetting("Pain"))
      divPain.Visible = false;
    if (!DocumentSettings.HasSetting("WoundMargin"))
      divWoundMargin.Visible = false;

    if (!DocumentSettings.HasSetting("Notifications"))
    {
      divNotificationDietary.Visible = false;
      divNotificationFamily.Visible = false;
      divNotificationPhysician.Visible = false;
    }
    else if (Document.WoundTypeCode != 1)
      divNotificationDietary.Visible = false;

    if (!DocumentSettings.HasSetting("PlanofCareUpdated") || Document.WoundTypeCode != 1)
      divPlanOfCareUpdated.Visible = false;

    if (!DocumentSettings.HasSetting("TreatmentResponse"))
      divTreatmentResponse.Visible = false;

    if (!DocumentSettings.HasSetting("Treatment") || Document.WoundTypeCode == 1)
      divTreatment.Visible = false;

    if (!DocumentSettings.HasSetting("Paring"))
      divParing.Visible = false;

    if (!DocumentSettings.HasSetting("KCIModule"))
    {
      divSloughLessThan20.Visible = false;
    }
    else if (Document.Version >= 3 && !DocumentSettings.HasSetting(NetHealth.AccessControl.FacilitySettings.LESS_THAN_20_PERCENT_SLOUGH))
    {
      divSloughLessThan20.Visible = false;
    }

    #endregion

    #region Peripheral Skin Appearance

    if (!DocumentSettings.HasSetting("Periwoundskin"))
    {
      DivPeriWoundSkin.Visible = false;
    }
    else
    {
      //Temperature DDL
      if (!DocumentSettings.HasSetting("PeriTemperature"))
      {
        divPeriTemperatureHeader.Visible = false;
        divPeriTemperature.Visible = false;
      }

      //Moisture
      if (!DocumentSettings.HasSetting("PeriGroupMoisture"))
      {
        tblMoisture.Visible = false;
      }
      else
      {
        if (!DocumentSettings.HasSetting("PeriMoist"))
          divMoist.Visible = false;
        if (!DocumentSettings.HasSetting("PeriDryScaly"))
          divDryScaly.Visible = false;
        if (!DocumentSettings.HasSetting("PeriMaceration"))
          divMaceration.Visible = false;
      }

      //Texture
      if (!DocumentSettings.HasSetting("PeriGroupTexture"))
      {
        tblTexture.Visible = false;
      }
      else
      {
        if (!DocumentSettings.HasSetting("PeriBrawnyInduration"))
          divBrawnyInduration.Visible = false;
        if (!DocumentSettings.HasSetting("PeriCellulitis"))
          divCellulitis.Visible = false;
        if (!DocumentSettings.HasSetting("PeriEdema"))
          divEdema.Visible = false;
        if (!DocumentSettings.HasSetting("PeriExcoriation"))
          divExcoriation.Visible = false;
        if (!DocumentSettings.HasSetting("PeriInduration"))
          divInduration.Visible = false;
        if (!DocumentSettings.HasSetting("PeriNecroticTissue"))
          divNecrotic.Visible = false;
        if (!DocumentSettings.HasSetting("PeriCallus"))
          divCallus.Visible = false;
        if (!DocumentSettings.HasSetting("PeriCrepitus"))
          divCrepitus.Visible = false;
        if (!DocumentSettings.HasSetting("PeriFluctuance"))
          divFluctuance.Visible = false;
        if (!DocumentSettings.HasSetting("PeriFriable"))
          divFriable.Visible = false;
        if (!DocumentSettings.HasSetting("PeriRash"))
          divRash.Visible = false;
        if (!DocumentSettings.HasSetting("PeriScarTissue"))
          divScarTissue.Visible = false;
        if (!DocumentSettings.HasSetting("PeriShiny"))
          divShiny.Visible = false;
        if (!DocumentSettings.HasSetting("PeriDenuded"))
          divDenuded.Visible = false;
      }

      //Colors Present
      if (!DocumentSettings.HasSetting("PeriGroupColorsPresent"))
      {
        tblColorsPresent.Visible = false;
      }
      else
      {
        if (!DocumentSettings.HasSetting("PeriAtropheBlanche"))
          divAtropheBlanche.Visible = false;
        if (!DocumentSettings.HasSetting("PeriCyanosis"))
          divCyanosis.Visible = false;
        if (!DocumentSettings.HasSetting("PeriEcchymosis"))
          divEcchymosis.Visible = false;
        if (!DocumentSettings.HasSetting("PeriErythema"))
          divErythema.Visible = false;
        if (!DocumentSettings.HasSetting("PeriHemosiderosis"))
          divHemosiderosis.Visible = false;
        if (!DocumentSettings.HasSetting("PeriPallor"))
          divPallor.Visible = false;
        if (!DocumentSettings.HasSetting("PeriRubor"))
          divRubor.Visible = false;
      }
    }

    #endregion

    #region Wound Base

    if (!DocumentSettings.HasSetting("WoundBase"))
    {
      divWoundBase.Visible = false;
    }
    else
    {
      if (!DocumentSettings.HasSetting("Slough"))
      {
        divAdherentYellowSlough.Visible = false;
        divMoistYellowSlough.Visible = false;
      }
      else
      {
        divSlough.Visible = false;
      }

      if (!DocumentSettings.HasSetting("Eschar"))
      {
        divDryBlackEschar.Visible = false;
        divMoistBlackEschar.Visible = false;
      }
      else
      {
        divEschar.Visible = false;
      }

      if (!DocumentSettings.HasSetting("GranulationColor"))
      {
        divGranulationColor1.Visible = false;
        divGranulationColor2.Visible = false;
        divGranulationColor3.Visible = false;
      }

      if (!DocumentSettings.HasSetting("GranulationTexture"))
        divGranulationTexture.Visible = false;
      if (!DocumentSettings.HasSetting("Epithialization"))
        divEpithelialization.Visible = false;
    }

    #endregion

    #region Exposed Structure

    //Exposure
    if (!DocumentSettings.HasSetting("ExposedStructure"))
    {
      divExposedStructure.Visible = false;
    }
    else
    {
      if (!DocumentSettings.HasSetting("ExposedLigament"))
      {
        divLigamentExposed.Visible = false;
        divExposedLigamentNecrosis.Visible = false;
      }
      if (!DocumentSettings.HasSetting("CapsuleExposed"))
      {
        trCapsuleExposded.Visible = false;
        divExposedCapsuleNecrosis.Visible = false;
      }

      //Toggle Header off if there's no subitems
      if (!DocumentSettings.HasSetting("Edema")
            && !DocumentSettings.HasSetting("Immobility")
            && !DocumentSettings.HasSetting("ProtectiveSensation")
            && !DocumentSettings.HasSetting("InadequateNutrition")
            && !DocumentSettings.HasSetting("DecreasedPerfusion"))
        divMisc.Visible = false;
      else
        divMisc.Visible = true;


      divLowerExtremityEdema.Visible = false;
      if (!DocumentSettings.HasSetting("Immobility"))
        divImmobility.Visible = false;
      if (!DocumentSettings.HasSetting("ProtectiveSensation"))
        divProtectiveSensation.Visible = false;
      if (!DocumentSettings.HasSetting("InadequateNutrition"))
        divInadequateNutrition.Visible = false;
      if (!DocumentSettings.HasSetting("DecreasedPerfusion"))
        divdecreasedPerfusion.Visible = false;
    }

    #endregion

    #region Non Compliance

    if (!DocumentSettings.HasSetting("Compliance"))
    {
      divPatientAdherence.Visible = false;
    }
    else
    {
      if (!DocumentSettings.HasSetting("GeneralCompliance"))
        trGeneralCompliance.Visible = false;
      if (!DocumentSettings.HasSetting("Compression"))
        trCompression.Visible = false;
    }

    #endregion

    #region Advanced Products

    if (!DocumentSettings.HasSetting("AdvancedProduct"))
      divAdvancedProduct.Visible = false;

    #endregion

    #region Photos

    if (!DocumentSettings.HasSetting("Photo"))
      WoundAssessmentPhotoViewer.Visible = false;

    #endregion
  }

  #region Tunneling, Undermining, Sinus Tract methods
  private string CreateLocationRow(string startingPosition, string startingPositionLabel, string endingPosition, string endingPositionLabel, string distance, string distanceLabel, int locationNumber, bool showLocationLabel, string underminingWoundMargin)
  {
    StringBuilder row = new StringBuilder();
    string margin = "&nbsp;&nbsp;&nbsp;&nbsp;"; // this is a little cheap trick to push the row titles further to the left.

    if (showLocationLabel)
    {
      row.Append("<tr>");
      row.Append("<td colspan=\"2\" class=\"subItem\">Location " + locationNumber.ToString() + "</td>");
      row.Append("</tr>");
    }
    else
    {
      margin = ""; // this is to make sure the row titles line up and don't have too large of a left margin
    }


    // Set the position information
    if (Methods.DisplayAnswer(startingPosition))
    {
      row.Append("<tr>");
      row.Append("<td class=\"subItem\">" + margin + startingPositionLabel + "</td>");
      row.Append("<td>" + startingPosition + "</td>");
      row.Append("</tr>");
    }

    // Set the ending position information - since this sometime won't be shown (i.e. only undermining has it) we need two checks.
    if (Methods.DisplayAnswer(endingPosition) && endingPositionLabel != "")
    {
      row.Append("<tr>");
      row.Append("<td class=\"subItem\">" + margin + endingPositionLabel + "</td>");
      row.Append("<td>" + endingPosition + "</td>");
      row.Append("</tr>");
    }

    // Set the tunneling distance information
    if (Methods.DisplayAnswer(distance))
    {
      row.Append("<tr>");
      row.Append("<td class=\"subItem\">" + margin + distanceLabel + " " + LengthUnit + "</td>");
      row.Append("<td>" + distance + "</td>");
      row.Append("</tr>");
      row.Append("</tr>");
    }

    // Set the tunneling distance information
    if (Methods.DisplayAnswer(underminingWoundMargin))
    {
      if (underminingWoundMargin.Contains(">"))
      {
        row.Append("<tr>");
        row.Append("<td class=\"subItem\">" + margin + ">50% wound margins: " + "</td>");
        row.Append("<td>" + (underminingWoundMargin.Contains(">") ? "Yes" : "No") + "</td>");
        row.Append("</tr>");
        row.Append("</tr>");
      }

      if (underminingWoundMargin.Contains("<"))
      {
        row.Append("<tr>");
        row.Append("<td class=\"subItem\">" + margin + "<50% wound margins: " + "</td>");
        row.Append("<td>" + (underminingWoundMargin.Contains("<") ? "Yes" : "No") + "</td>");
        row.Append("</tr>");
        row.Append("</tr>");
      }

    }

    return row.ToString();
  }

  /// <summary>
  /// Creates a string representation of the entered tunneling locations for this wound assessment.
  /// </summary>
  /// <returns>A valid HTML table with all location descriptions or emptry string if there are no tunneling descriptions.</returns>
  protected string WriteTunnelingLocationDescriptions()
  {
    if (!DocumentSettings.HasSetting("Tunneling"))
    {
      return "";
    }
    else if (!DocumentSettings.HasSetting("TunnelingDescription"))
    {
      return "";
    }


    if (Document.TunnelingLocations.Count == 0)
    {
      return "";
    }

    if (lblTunneling.Text == "" || lblTunneling.Text == "No")
    {
      return "";
    }

    // We know we have to show at least something so set up a stringbuilder for contructing the HTML

    StringBuilder rows = new StringBuilder();

    int locationCount = Document.TunnelingLocations.Count;
    for (int i = 0; i < locationCount; i++)
    {
      rows.Append(CreateLocationRow(Document.TunnelingLocations[i].Position, "Position (o'clock):", "", "", Formatting.NullableFloatToString(Document.TunnelingLocations[i].Distance), "Maximum Distance:", i + 1, (locationCount != 1), String.Empty));
    }

    rows.Append("<tr><td><br /></td></tr>"); // a spacer row to help break things up visually a little.

    return rows.ToString();
  }

  /// <summary>
  /// Creates a string representation of the entered underming locations for this wound assessment.
  /// </summary>
  /// <returns>A valid HTML table with all location descriptions or emptry string if there are no underming descriptions or if the
  /// descriptions should not be shown.</returns>
  protected string WriteUnderminingLocationDescriptions()
  {
    if (!DocumentSettings.HasSetting("Undermining"))
    {
      return "";
    }
    else if (!DocumentSettings.HasSetting("UnderminingDescription"))
    {
      return "";
    }

    if (ReferenceEquals(Document.UnderminingLocations, null))
    {
      return "";
    }

    if (Document.UnderminingLocations.Count == 0)
    {
      return "";
    }

    if (lblUndermining.Text == "" || lblUndermining.Text == "No")
    {
      return "";
    }


    StringBuilder rows = new StringBuilder();

    int locationCount = Document.UnderminingLocations.Count;
    for (int i = 0; i < locationCount; i++)
    {
      rows.Append(CreateLocationRow(Document.UnderminingLocations[i].StartingPosition, "Starting Position (o'clock):", Document.UnderminingLocations[i].EndingPosition, "Ending Position (o'clock):", Formatting.NullableFloatToString(Document.UnderminingLocations[i].Distance), "Maximum Distance:", i + 1, (locationCount != 1), Document.UnderminingLocations[i].UnderminingWoundMargin));
    }

    rows.Append("<tr><td><br /></td></tr>"); // a spacer row to help break things up visually a little.

    return rows.ToString();
  }

  /// <summary>
  /// Creates a string representation of the entered sinus tract locations for this wound assessment.
  /// </summary>
  /// <returns>A valid HTML table with all location descriptions or emptry string if there are no sinus tract descriptions.</returns>
  protected string WriteSinusTractLocationDescriptions()
  {
    if (!DocumentSettings.HasSetting("SinusTract"))
    {
      return "";
    }
    else if (!DocumentSettings.HasSetting("SinusTractDescription"))
    {
      return "";
    }

    if (ReferenceEquals(Document.SinusTractLocations, null))
    {
      return "";
    }

    if (Document.SinusTractLocations.Count == 0)
    {
      return "";
    }

    if (lblSinusTract.Text == "" || lblSinusTract.Text == "No")
    {
      return "";
    }

    // We know we have to show at least something so set up a stringbuilder for contructing the HTML

    StringBuilder rows = new StringBuilder();

    int locationCount = Document.SinusTractLocations.Count;
    for (int i = 0; i < locationCount; i++)
    {
      rows.Append(CreateLocationRow(Document.SinusTractLocations[i].Position, "Position (o'clock):", "", "", Formatting.NullableFloatToString(Document.SinusTractLocations[i].Distance), "Maximum Distance:", i + 1, (locationCount != 1), String.Empty));
    }

    rows.Append("<tr><td><br /></td></tr>"); // a spacer row to help break things up visually a little.

    return rows.ToString();
  }

  #endregion

  #endregion

  #region IPhotoViewer Members

  public void RenderPhotos(NetHealth.WoundExpert.DocumentUtilities.Interfaces.IPhotoDocument document)
  {
    WoundAssessmentPhotoViewer.RenderPhotos(Document);
  }

  #endregion

  protected void rptESigs_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    {
      ElectronicSignature sig = (ElectronicSignature)e.Item.DataItem;
      DateTime? dateSigned = ((ElectronicSignature)e.Item.DataItem).SignatureDateLocal;

      if (dateSigned.HasValue)
        ((HtmlTableCell)e.Item.FindControl("tdDateSigned")).InnerHtml = DateTimeService.GetFormattedDateString(dateSigned, SessionManager.TwentyFourHourTime, sig.TimeZoneId);

      ((HtmlTableCell)e.Item.FindControl("tdSignedBy")).InnerHtml = sig.Signee.LastName + ", " + sig.Signee.FirstName + " " + sig.Signee.Credentials;
    }

    bool _showWoundBase = CheckIfTableContainsVisibleRows(divWoundBase);
    divWoundBase.Visible = _showWoundBase;
    woundBaseHeader.Visible = _showWoundBase;

    bool _showExposedStructures = CheckIfTableContainsVisibleRows(divExposedStructure);
    exposedStructureHeader.Visible = _showExposedStructures;
    divExposedStructure.Visible = _showExposedStructures;

    if (!tblWoundDescriptionDetails.Visible && !divWoundBase.Visible && !divExposedStructure.Visible)
    {
      divWoundDescription.Visible = false;
    }
  }

  public List<ElectronicSignature> Signatures
  {
    get { return new List<ElectronicSignature>(); }
    set { }
  }

  public string ElectronicSignatureViewerHeader { get; set; }
  public bool ShowLicenseNumber { get; set; }
  #region INotesViewer Members

  public void SetNotes(string notes)
  {
    divNotes.Visible = Methods.DisplayAnswer(notes);
    lblAssessmentNotes.Text = Formatting.ReplaceLineBreaksForHTML(notes);
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
    customQuestionsViewer.Render(documentCustomQuestions);
  }

  #endregion
}
