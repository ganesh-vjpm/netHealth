using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System.Text;
using NetHealth.WoundExpert.Collections;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.TransferObjects;


public partial class UserControls_CompressionTactileOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected string MeasurementUnit = "";

  protected void PrePopulateDocument(CompressionVendorOrderDocument document)
  {
    document.Order.LifetimePurchase = true;
    document.Order.DistalPressure = "Normal";
  }

  public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
  {
    if (CurrentFacility.Settings.UseCentimeters)
      MeasurementUnit = "(cm)";
    else
      MeasurementUnit = "(mm)";

    if (!document.Properties.DocumentID.HasValue)
      PrePopulateDocument(document);

    lblFloorToKneeWarningText.Text = "Special attention should be given to patients whose popliteal tendon length is less than 35cm/350mm. Healthcare professionals should assess any " +
                                     "potential interference between the peroneal nerve, the back of the knee, and the Compression Sleeve.";
    lblLeftCalfWarningText.Text = "The ACTitouch System should not be used for patients whose calf circumference is less than 22cm/220mm or greater than 60cm/600mm.";
    lblRightCalfWarningText.Text = "The ACTitouch System should not be used for patients whose calf circumference is less than 22cm/220mm or greater than 60cm/600mm.";

    lbl_1xDaily.Text = "1x Daily";
    lbl_2xDaily.Text = "2x Daily";
    lbl_2_Extremities_AlternateAMPM.Text = "One extremity A.M., alternative extremity P.M.";
    lbl_2_Extremities_AlternateDaily.Text = "One extremity per day, alternating extremities";
    lbl_Opposite_Extremities_AlternateAMPM.Text = "1 treatment every A.M. for the upper extremity; 1 treatment every P.M. for lower extremity";
    lbl_Opposite_Extremities_AlternateDaily.Text = "1 treatment one day for the upper extremity followed by 1 treatment next day for lower extremity; continue alternating daily";
    lbl_4_Limbs.Text = "Day 1: A.M. 1 treatment left lower extremity; P.M. 1 treatment right upper extremity<br /> Day 2: A.M. 1 treatment left upper extremity; P.M. 1 treatment right lower extremity";

    rbl_1xDaily.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_2xDaily.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_TreatmentsPerWeek.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_2_Extremities_AlternateAMPM.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_2_Extremities_AlternateDaily.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_Opposite_Extremities_AlternateAMPM.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_Opposite_Extremities_AlternateDaily.Attributes["onclick"] = "ToggleProgramFrequency($(this));";
    rbl_4_Limbs.Attributes["onclick"] = "ToggleProgramFrequency($(this));";

    tbxLeftCalfMeasurement.Attributes["onblur"] = String.Format("ToggleCalfWarning($(this), $('#{0}'));", lblLeftCalfWarningText.ClientID);
    tbxRightCalfMeasurement.Attributes["onblur"] = String.Format("ToggleCalfWarning($(this), $('#{0}'));", lblRightCalfWarningText.ClientID);
    tbxFloorToKneeMeasurement.Attributes["onblur"] = "ToggleFloorToKneeWarning();";

    lblHCPCSText.Text = "HCPCS Code Selection:";
    rblHCPCS_E0651.Text = "E0651 \"ACTitouch\" – Pneumatic Compressor, Segmental Home Model without Calibrated Gradient Pressure, Half Leg";
    rblHCPCS_E0652.Text = "E0652 \"Flexitouch\" – Pneumatic Compressor, Segmental Home Model with Calibrated Gradient Pressure";

    rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this));";
    rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this));";

    rblHCPCS_E0651.Attributes["onclick"] += "Tactile_HCPCS_Changed($(this));";
    rblHCPCS_E0652.Attributes["onclick"] += "Tactile_HCPCS_Changed($(this));";

    if (document.Order.HCPCS.HasValue())
    {
      switch (document.Order.HCPCS)
      {
        case "E0651":
          rblHCPCS_E0651.Checked = true;
          lblContraindications.Text = "Contraindications: An ankle brachial pressure index <0.8, Decompensated/congestive cardiac failure, Severe arteriosclerosis or other ischemic vascular disease," +
                                      " Diabetes in association with peripheral disease, Acute infection of the skin such as cellulitis, Diagnosis of suspected acute deep vein thrombosis (DVT) or" +
                                      " pulmonary embolism, Pulmonary edema, Acute thrombophlebitis, Leg gangrene, Any lower limb malignancy.";
          break;
        case "E0652":
          rblHCPCS_E0652.Checked = true;
          lblContraindications.Text = "Contraindications: Infections/Inflammation, Deep Vein Thrombosis (DVT), Increased Lymphatic Return is undesirable, Acute Cancer, Thrombophlebitis," +
                                      " Episodes of Pulmonary Embolism, Congestive Heart Failure (CHF), Pulmonary Edema.";
          break;
      }
    }
    else
    {
      rblHCPCS_E0651.Checked = true;
      lblContraindications.Text = "Contraindications: An ankle brachial pressure index <0.8, Decompensated/congestive cardiac failure, Severe arteriosclerosis or other ischemic vascular disease," +
                                  "Diabetes in association with peripheral disease, Acute infection of the skin such as cellulitis, Diagnosis of suspected acute deep vein thrombosis (DVT) or" +
                                  "pulmonary embolism, Pulmonary edema, Acute thrombophlebitis, Leg gangrene, Any lower limb malignancy.";
    }

    lblPatientHasContraindications.Text = "Does patient have any of the above contraindications?";
    if (document.Order.PatientHasContraindications.HasValue)
    {
      ddlHelper(ddlPatientHasContraindications, new List<string> { "", "Yes", "No" }, document.Order.PatientHasContraindications.Value ? "Yes" : "No", CompressionStatus.Required, "Does patient have any of the above contraindications?");
    }
    else
    {
      ddlHelper(ddlPatientHasContraindications, new List<string> { "", "Yes", "No" }, "", CompressionStatus.Required, "Does patient have any of the above contraindications?");
    }

    ddlPatientHasContraindications.Attributes["onchange"] = "ToggleItemFromYesNoDDL($(this), $('#" + trPhysicianWishesToProceed.ClientID + "'));";

    lblPhysicianWishesToProceed.Text = "Physician Acknowledges and wishes to proceed?";
    chkPhysicianWishesToProceed.Checked = document.Order.PhysicianWishesToProceed;

    if (document.Order.PatientHasContraindications.HasValue && document.Order.PatientHasContraindications.Value)
      trPhysicianWishesToProceed.Style["display"] = "";
    else
      trPhysicianWishesToProceed.Style["display"] = "none";

    rblIntermittentDuration2hours1day.Attributes["onclick"] = "ToggleDuration($('#" + trIntermittentDuration.ClientID + "'),$(this), false, $('#" + tbxOtherIntermittentDuration.ClientID + "'));";
    rblIntermittentDuration1hour2days.Attributes["onclick"] = "ToggleDuration($('#" + trIntermittentDuration.ClientID + "'),$(this), false, $('#" + tbxOtherIntermittentDuration.ClientID + "'));";
    rblIntermittentDurationOther.Attributes["onclick"] = "ToggleDuration($('#" + trIntermittentDuration.ClientID + "'),$(this), true, $('#" + tbxOtherIntermittentDuration.ClientID + "'));";

    rblSustainedDuration10.Attributes["onclick"] = "ToggleDuration($('#" + trSustainedDuration.ClientID + "'),$(this), false, $('#" + tbxOtherSustainedDuration.ClientID + "'));";
    rblSustainedDurationOther.Attributes["onclick"] = "ToggleDuration($('#" + trSustainedDuration.ClientID + "'),$(this), true, $('#" + tbxOtherSustainedDuration.ClientID + "'));";

    chkLowerLeft.Attributes["onclick"] = String.Format("EnableDisableItemFromCheckbox($(this), $('#{0}'), $('#{1}'), 'Required');  " +
                                                       "EnableDisableItemFromCheckbox($(this), $('#{2}'), $('#{3}'), 'Recommended'); " +
                                                       "EnableDisableItemFromCheckbox($(this), $('#{4}'), $('#{5}'), 'Recommended'); " +
                                                       "ToggleProgramList($(this)); " +
                                                       "ClearInvalidFields(); " +
                                                       "ToggleFrequencyRBs(); " +
                                                       "if(!$(this).is(':checked')) {{ $('#{6}').hide(); }}"
                                                       ,tbxLeftCalfMeasurement.ClientID
                                                       ,valLeftCalfMeasurement.ClientID
                                                       ,tbxE0652LeftCalfMeasurement.ClientID
                                                       ,valE0652LeftCalfMeasurement.ClientID
                                                       ,tbxE0652LeftThighMeasurement.ClientID
                                                       ,valE0652LeftThighMeasurement.ClientID
                                                       ,lblLeftCalfWarningText.ClientID);

    chkLowerRight.Attributes["onclick"] = String.Format("EnableDisableItemFromCheckbox($(this), $('#{0}'), $('#{1}'), 'Required'); " +
                                                        "EnableDisableItemFromCheckbox($(this), $('#{2}'), $('#{3}'), 'Recommended'); " +
                                                        "EnableDisableItemFromCheckbox($(this), $('#{4}'), $('#{5}'), 'Recommended'); " +
                                                        "ToggleProgramList($(this)); " +
                                                        "ClearInvalidFields(); " +
                                                        "ToggleFrequencyRBs(); " +
                                                        "if(!$(this).is(':checked')) {{ $('#{6}').hide(); }}"
                                                        ,tbxRightCalfMeasurement.ClientID
                                                        ,valRightCalfMeasurement.ClientID
                                                        ,tbxE0652RightCalfMeasurement.ClientID
                                                        ,valE0652RightCalfMeasurement.ClientID
                                                        ,tbxE0652RightThighMeasurement.ClientID
                                                        ,valE0652RightThighMeasurement.ClientID
                                                        ,lblRightCalfWarningText.ClientID);

    chkL1Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
    chkL4Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
    chkL5Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
    chkL7Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
    chkL8Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";

    ddlHelper(ddlLifetimePurchase, new List<string> { "Yes", "No" }, document.Order.LifetimePurchase ? "Yes" : "No", CompressionStatus.Recommended);
    ddlHelper(ddlProgramLifetimePurchase, new List<string> { "Yes", "No" }, document.Order.LifetimePurchase ? "Yes" : "No", CompressionStatus.Recommended);

    ddlHelper(ddlDistalPressure, new List<string> { "Normal", "Increased" }, document.Order.DistalPressure, CompressionStatus.None);

    rblDailyWithPrimaryProgram.Attributes["onclick"] = "ToggleSupplementalProgramFrequency($(this))";
    rblXPerWeek.Attributes["onclick"] = "ToggleSupplementalProgramFrequency($(this))";
    rblAsNeeded.Attributes["onclick"] = "ToggleSupplementalProgramFrequency($(this))";

    if(document.Order.RequiresSupplementalProgram.HasValue)
      ddlHelper(ddlRequiresSupplementalProgram, new List<string> { "", "Yes", "No" }, document.Order.RequiresSupplementalProgram.Value ? "Yes" : "No", CompressionStatus.None);
    else
      ddlHelper(ddlRequiresSupplementalProgram, new List<string> { "", "Yes", "No" }, "", CompressionStatus.None);

    ddlRequiresSupplementalProgram.Attributes["onchange"] = "ToggleSupplementalProgram($(this))";

    if (document.Order.TriedBasicPump.HasValue)
      ddlHelper(ddlTriedBasicPump, new List<string> { "", "Yes", "No" }, document.Order.TriedBasicPump.Value ? "Yes" : "No", CompressionStatus.None);
    else
      ddlHelper(ddlTriedBasicPump, new List<string> { "", "Yes", "No" }, "", CompressionStatus.None);

    SetStatus(tbxShoeSize, CompressionStatus.Required, "Shoe Size");
    SetStatus(tbxFloorToKneeMeasurement, CompressionStatus.Required, "Floor to popliteal tendon");
    SetStatus(tbxRightCalfMeasurement, CompressionStatus.Required, "Right Calf Widest Circumference");
    SetStatus(tbxLeftCalfMeasurement, CompressionStatus.Required, "Left Calf Widest Circumference");

    SetStatus(tbxE0652LegInseamMeasurement, CompressionStatus.Recommended, "Leg Inseam");
    SetStatus(tbxE0652LeftThighMeasurement, CompressionStatus.Recommended, "Left Thigh");
    SetStatus(tbxE0652RightThighMeasurement, CompressionStatus.Recommended, "Right Thigh");
    SetStatus(tbxE0652LeftCalfMeasurement, CompressionStatus.Recommended, "Left Calf");
    SetStatus(tbxE0652RightCalfMeasurement, CompressionStatus.Recommended, "Right Calf");
    SetStatus(tbxE0652HipsMeasurement, CompressionStatus.Recommended, "Hips");    

    if (rblHCPCS_E0651.Checked)
    {
      tblBasicPump.Style["display"] = "none";
      lblPumpNotAppropriate.Style["display"] = "none";
      tblPumpNotAppropriate.Style["display"] = "none";
      divRequiresSupplementalProgram.Style["display"] = "none";
      tblSupplementalLowerExtremityPrograms.Style["display"] = "none";
      tblProgramDetails.Style["display"] = "none";
      tblSupplementalProgramDetails.Style["display"] = "none";
      tblLowerExtremityPrograms.Style["display"] = "none";
      tblE0652LowerExtremityMeasurements.Style["display"] = "none";

      if (document.Order.IntermittentDurationOther)
      {
        rblIntermittentDurationOther.Checked = true;
        tbxOtherIntermittentDuration.Text = document.Order.IntermittentDuration;
        tbxOtherIntermittentDuration.Style["display"] = "";
      }
      else if (document.Order.IntermittentDuration == "2 hours, 1x per day")
      {
        rblIntermittentDuration2hours1day.Checked = true;
      }
      else if (document.Order.IntermittentDuration == "1 hour, 2x per day")
      {
        rblIntermittentDuration1hour2days.Checked = true;
      }

      if (document.Order.SustainedDurationOther)
      {
        rblSustainedDurationOther.Checked = true;
        tbxOtherSustainedDuration.Text = document.Order.SustainedDuration;
        tbxOtherSustainedDuration.Style["display"] = "";
      }
      else if (document.Order.SustainedDuration == "10 hours")
      {
        rblSustainedDuration10.Checked = true;
      }

      tbxShoeSize.Text = document.Order.ShoeSize.ToString();
      tbxFloorToKneeMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.FloorToPoplitealTendon, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxRightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxLeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    }
    else if (rblHCPCS_E0652.Checked)
    {
      tblE0651OrderDetails.Style["display"] = "none";
      trE0651Warning.Style["display"] = "none";
      tblE0651LowerExtremityMeasurements.Style["display"] = "none";

      if (!document.Order.LegsLeft && !document.Order.LegsRight)
      {
        tblLowerExtremityPrograms.Style["display"] = "none";
        tblE0652LowerExtremityMeasurements.Style["display"] = "none";
        tblSupplementalLowerExtremityPrograms.Style["display"] = "none";
      }

      if (!document.Order.LegsLeft && !document.Order.LegsRight && !document.Order.ArmsLeft && !document.Order.ArmsRight)
      {
        tblSupplementalProgramDetails.Style["display"] = "none";
        tblProgramDetails.Style["display"] = "none";
        divRequiresSupplementalProgram.Style["display"] = "none";
      }

      if ((document.Order.LegsLeft || document.Order.LegsRight) && (!document.Order.RequiresSupplementalProgram.HasValue || !document.Order.RequiresSupplementalProgram.Value))
      {
        tblSupplementalLowerExtremityPrograms.Style["display"] = "none";
        tblSupplementalProgramDetails.Style["display"] = "none";
      }

      chkUnableToTolerate.Checked = document.Order.UnableToTolerate;
      chkGenitalEdema.Checked = document.Order.GenitalEdema;
      chkExacerbatedSymptoms.Checked = document.Order.ExacerbatedSymptoms;
      chkCompromisedSkinIntegrity.Checked = document.Order.CompromisedSkinIntegrity;
      chkDevelopedFibroticCuff.Checked = document.Order.DevelopedFibroticCuff;
      chkTruncalEdema.Checked = document.Order.TruncalEdema;
      chkUnableToAccomodateSize.Checked = document.Order.UnableToAccomodateSize;
      chkNoClinicalImprovement.Checked = document.Order.NoClinicalImprovement;

      chkL1Program.Checked = document.Order.L1Program;
      chkL2SupplementalProgram.Checked = document.Order.L2SupplementalProgram;
      chkL3SupplementalProgram.Checked = document.Order.L3SupplementalProgram;
      chkL4Program.Checked = document.Order.L4Program;
      chkL5Program.Checked = document.Order.L5Program;
      chkL6SupplementalProgram.Checked = document.Order.L6SupplementalProgram;
      chkL7Program.Checked = document.Order.L7Program;
      chkL7SupplementalProgram.Checked = document.Order.L7SupplementalProgram;
      chkL8Program.Checked = document.Order.L8Program;

      if (document.Order.ProgramFrequency == lbl_1xDaily.Text)
        rbl_1xDaily.Checked = true;
      else if (document.Order.ProgramFrequency == lbl_2xDaily.Text)
        rbl_2xDaily.Checked = true;
      else if (document.Order.ProgramFrequency.Contains("1x daily thereafter"))
      {
        rbl_TreatmentsPerWeek.Checked = true;
        tbxTreatments.Text = document.Order.ProgramTreatments.ToString();
        tbxWeeks.Text = document.Order.ProgramWeeks.ToString();
      }
      else if (document.Order.ProgramFrequency == lbl_2_Extremities_AlternateAMPM.Text)
        rbl_2_Extremities_AlternateAMPM.Checked = true;
      else if (document.Order.ProgramFrequency == lbl_2_Extremities_AlternateDaily.Text)
        rbl_2_Extremities_AlternateDaily.Checked = true;
      else if (document.Order.ProgramFrequency == lbl_Opposite_Extremities_AlternateAMPM.Text)
        rbl_Opposite_Extremities_AlternateAMPM.Checked = true;
      else if (document.Order.ProgramFrequency == lbl_Opposite_Extremities_AlternateDaily.Text)
        rbl_Opposite_Extremities_AlternateDaily.Checked = true;
      else if (document.Order.ProgramFrequency == lbl_4_Limbs.Text)
        rbl_4_Limbs.Checked = true;

      if (document.Order.SupplementalProgramFrequency == lblDailyWithPrimaryProgram.Text)
        rblDailyWithPrimaryProgram.Checked = true;
      else if (document.Order.SupplementalProgramFrequency.Contains("/week"))
      {
        rblXPerWeek.Checked = true;
        tbxXPerWeek.Text = document.Order.SupplementalProgramTimesPerWeek.ToString();
      }
      else if (document.Order.SupplementalProgramFrequency == lblAsNeeded.Text)
        rblAsNeeded.Checked = true;

      tbxE0652LegInseamMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LegInseamMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxE0652LeftThighMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftThighMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxE0652RightThighMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightThighMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxE0652LeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxE0652RightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxE0652HipsMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.HipsMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    }

    if (document.Order.LegsLeft)
    {
      chkLowerLeft.Checked = true;
    }
    else
    {
      chkLowerLeft.Checked = false;
      tbxLeftCalfMeasurement.Enabled = false;
      tbxE0652LeftCalfMeasurement.Enabled = false;
      tbxE0652LeftThighMeasurement.Enabled = false;
    }

    if (document.Order.LegsRight)
    {
      chkLowerRight.Checked = true;
    }
    else
    {
      chkLowerRight.Checked = false;
      tbxRightCalfMeasurement.Enabled = false;
      tbxE0652RightCalfMeasurement.Enabled = false;
      tbxE0652RightThighMeasurement.Enabled = false;
    }
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    if (CurrentFacility.Settings.UseCentimeters)
      document.Order.MeasurementUnit = "(cm)";
    else
      document.Order.MeasurementUnit = "(mm)";

    document.Order.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

    if (ddlPatientHasContraindications.SelectedItem != null && !String.IsNullOrEmpty(ddlPatientHasContraindications.SelectedItem.Text))
      document.Order.PatientHasContraindications = ddlPatientHasContraindications.SelectedItem.Text == "Yes";

    if(document.Order.PatientHasContraindications.HasValue && document.Order.PatientHasContraindications.Value)
      document.Order.PhysicianWishesToProceed = chkPhysicianWishesToProceed.Checked;

    document.Order.LegsLeft = chkLowerLeft.Checked;
    document.Order.LegsRight = chkLowerRight.Checked;

    if (rblHCPCS_E0651.Checked)
    {
      document.Order.HCPCS = "E0651";
      document.Order.IntermittentTreatmentPressure = lblIntermittentTreatmentPressure.Text;
      if (rblIntermittentDuration2hours1day.Checked)
      {
        document.Order.IntermittentDuration = rblIntermittentDuration2hours1day.Text;
      }
      else if (rblIntermittentDuration1hour2days.Checked)
      {
        document.Order.IntermittentDuration = rblIntermittentDuration1hour2days.Text;
      }
      else if (rblIntermittentDurationOther.Checked)
      {
        document.Order.IntermittentDurationOther = true;
        document.Order.IntermittentDuration = tbxOtherIntermittentDuration.Text;
      }

      document.Order.SustainedTreatmentPressure = lblSustainedTreatmentPressure.Text;
      if (rblSustainedDuration10.Checked)
      {
        document.Order.SustainedDuration = rblSustainedDuration10.Text;
      }
      else if (rblSustainedDurationOther.Checked)
      {
        document.Order.SustainedDurationOther = true;
        document.Order.SustainedDuration = tbxOtherSustainedDuration.Text;
      }

      document.Order.LifetimePurchase = ddlLifetimePurchase.SelectedItem.Text == "Yes";

      if (document.Order.LegsLeft || document.Order.LegsRight)
      {
        document.Order.ShoeSize = Formatting.ToNullableFloat(tbxShoeSize.Text);
        document.Order.FloorToPoplitealTendon = Formatting.ToNullableFloat(tbxFloorToKneeMeasurement.Text);
        document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
        document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
      }
    }
    else if (rblHCPCS_E0652.Checked)
    {
      document.Order.HCPCS = "E0652";
      if (ddlTriedBasicPump.SelectedItem != null && !String.IsNullOrEmpty(ddlTriedBasicPump.SelectedItem.Text))
        document.Order.TriedBasicPump = ddlTriedBasicPump.SelectedItem.Text == "Yes";

      document.Order.UnableToTolerate = chkUnableToTolerate.Checked;
      document.Order.GenitalEdema = chkGenitalEdema.Checked;
      document.Order.ExacerbatedSymptoms = chkExacerbatedSymptoms.Checked;
      document.Order.CompromisedSkinIntegrity = chkCompromisedSkinIntegrity.Checked;
      document.Order.DevelopedFibroticCuff = chkDevelopedFibroticCuff.Checked;
      document.Order.TruncalEdema = chkTruncalEdema.Checked;
      document.Order.UnableToAccomodateSize = chkUnableToAccomodateSize.Checked;
      document.Order.NoClinicalImprovement = chkNoClinicalImprovement.Checked;

      if (document.Order.LegsLeft || document.Order.LegsRight)
      {
        document.Order.L1Program = chkL1Program.Checked;
        document.Order.L4Program = chkL4Program.Checked;
        document.Order.L5Program = chkL5Program.Checked;
        document.Order.L7Program = chkL7Program.Checked;
        document.Order.L8Program = chkL8Program.Checked;
      }

      if (document.Order.LegsLeft || document.Order.LegsRight)
      {
        if (rbl_1xDaily.Checked)
          document.Order.ProgramFrequency = lbl_1xDaily.Text;
        else if (rbl_2xDaily.Checked)
          document.Order.ProgramFrequency = lbl_2xDaily.Text;
        else if (rbl_TreatmentsPerWeek.Checked)
        {
          document.Order.ProgramFrequency = tbxTreatments.Text + " treatment(s) for " + tbxWeeks + " weeks, 1x daily thereafter";
          document.Order.ProgramTreatments = Formatting.ToNullableInt(tbxTreatments.Text);
          document.Order.ProgramWeeks = Formatting.ToNullableInt(tbxWeeks.Text);
        }
        else if (rbl_2_Extremities_AlternateAMPM.Checked)
          document.Order.ProgramFrequency = lbl_2_Extremities_AlternateAMPM.Text;
        else if (rbl_2_Extremities_AlternateDaily.Checked)
          document.Order.ProgramFrequency = lbl_2_Extremities_AlternateDaily.Text;
        else if (rbl_Opposite_Extremities_AlternateAMPM.Checked)
          document.Order.ProgramFrequency = lbl_Opposite_Extremities_AlternateAMPM.Text;
        else if (rbl_Opposite_Extremities_AlternateDaily.Checked)
          document.Order.ProgramFrequency = lbl_Opposite_Extremities_AlternateDaily.Text;
        else if (rbl_4_Limbs.Checked)
          document.Order.ProgramFrequency = lbl_4_Limbs.Text;

        document.Order.DistalPressure = ddlDistalPressure.SelectedItem.Text;
        document.Order.LifetimePurchase = ddlProgramLifetimePurchase.Text == "Yes";
      }

      
      if (ddlRequiresSupplementalProgram.SelectedItem != null && !String.IsNullOrEmpty(ddlRequiresSupplementalProgram.SelectedItem.Text))
        document.Order.RequiresSupplementalProgram = ddlRequiresSupplementalProgram.SelectedItem.Text == "Yes";

      if (document.Order.RequiresSupplementalProgram.HasValue && document.Order.RequiresSupplementalProgram.Value)
      {
        if (document.Order.LegsLeft || document.Order.LegsRight)
        {
          document.Order.L2SupplementalProgram = chkL2SupplementalProgram.Checked;
          document.Order.L3SupplementalProgram = chkL3SupplementalProgram.Checked;
          document.Order.L6SupplementalProgram = chkL6SupplementalProgram.Checked;
          document.Order.L7SupplementalProgram = chkL7SupplementalProgram.Checked;
        }

        if (document.Order.LegsLeft || document.Order.LegsRight)
        {
          if (rblDailyWithPrimaryProgram.Checked)
          {
            document.Order.SupplementalProgramFrequency = lblDailyWithPrimaryProgram.Text;
          }
          else if (rblXPerWeek.Checked)
          {
            document.Order.SupplementalProgramFrequency = tbxXPerWeek.Text + lblXPerWeek.Text;
            document.Order.SupplementalProgramTimesPerWeek = Formatting.ToNullableInt(tbxXPerWeek.Text);
          }
          else if (rblAsNeeded.Checked)
          {
            document.Order.SupplementalProgramFrequency = lblAsNeeded.Text;
          }
        }
      }

      if (document.Order.LegsLeft || document.Order.LegsRight)
      {
        document.Order.LegInseamMeasurement = Formatting.ToNullableFloat(tbxE0652LegInseamMeasurement.Text);
        document.Order.LeftThighMeasurement = Formatting.ToNullableFloat(tbxE0652LeftThighMeasurement.Text);
        document.Order.RightThighMeasurement = Formatting.ToNullableFloat(tbxE0652RightThighMeasurement.Text);
        document.Order.HipsMeasurement = Formatting.ToNullableFloat(tbxE0652HipsMeasurement.Text);
        document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxE0652LeftCalfMeasurement.Text);
        document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxE0652RightCalfMeasurement.Text);
      }
    }

    return document;
  }

  #region Helper Methods

  private float? CalculateMeasurementFromHistoricSettings(float? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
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

  private void ddlHelper(WebControl datactrl, List<string> values, string data, CompressionStatus status, string statusMessage="")
  {
    if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
    {
      var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
      foreach (string s in values)
      {
        ddlctrl.Items.Add(new ListItem(s, s));
      }
      try
      {
        ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(data));
      }
      catch
      {
        // do nothing
      }
    }
    else if (datactrl is DropDownList)
    {
      var ddlctrl = ((DropDownList)datactrl);
      foreach (string s in values)
      {
        ddlctrl.Items.Add(new ListItem(s, s));
      }
      try
      {
        ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(data));
      }
      catch
      {
        // do nothing
      }
    }

    datactrl.Attributes.Add("validate", status.ToString());
    datactrl.Attributes.Add("statusmessage", statusMessage);

    switch (status)
    {
      case CompressionStatus.Required:
        datactrl.CssClass = "Required";
        break;
      case CompressionStatus.Recommended:
        datactrl.CssClass = "Recommended";
        break;
    }
  }

  private void SetStatus(WebControl datactrl, CompressionStatus status, string statusMessage = "")
  {
    datactrl.Attributes.Add("validate", status.ToString());
    datactrl.Attributes.Add("statusmessage", statusMessage);

    switch (status)
    {
      case CompressionStatus.Required:
        datactrl.CssClass = "Required";
        break;
      case CompressionStatus.Recommended:
        datactrl.CssClass = "Recommended";
        break;
    }
  }

  private void propertiesHelper(HtmlContainerControl container, WebControl labelctrl, WebControl datactrl, CompressionField field, string data, bool datactrlEnabled = true, CustomValidator customvalctrl = null, Label lblwarning = null)
  {
    if (field.Enabled)
      container.Visible = true;
    else
    {
      container.Visible = false;
      return;
    }

    if (labelctrl is ITextControl && field.Label.HasValue())
      ((ITextControl)labelctrl).Text = field.Label;
    else if (labelctrl is CheckBox && field.Label.HasValue())
      ((CheckBox)labelctrl).Text = field.Label;
    if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
    {
      var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
      if (field.DefaultValue == string.Empty)
      {
        ddlctrl.Items.Insert(0, new ListItem("", ""));
      }
      foreach (string s in field.DropDownValues)
      {
        ddlctrl.Items.Add(new ListItem(s, s));
      }
      var defaultValue = data != "" ? data : field.DefaultValue;
      try
      {
        ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
      }
      catch
      {
        // do nothing
      }
    }
    else if (datactrl is DropDownList)
    {
      var ddlctrl = ((DropDownList)datactrl);
      if (field.DefaultValue == string.Empty)
      {
        ddlctrl.Items.Insert(0, new ListItem("", ""));
      }
      foreach (string s in field.DropDownValues)
      {
        ddlctrl.Items.Add(new ListItem(s, s));
      }
      var defaultValue = data != "" ? data : field.DefaultValue;
      try
      {
        ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
      }
      catch
      {
        // do nothing
      }
    }
    else if (datactrl is RadioButtonList)
    {
      var rbctrl = (RadioButtonList)datactrl;
      if (field.DefaultValue == string.Empty)
      { // do nothing
      }
      int i = 0;
      foreach (string s in field.DropDownValues)
        rbctrl.Items.Add(new ListItem(s, i++.ToString()));
      var defaultValue = data != "" ? data : field.DefaultValue;
      try
      {
        rbctrl.SelectedIndex = rbctrl.Items.IndexOf(rbctrl.Items.FindByText(defaultValue));
      }
      catch
      {  //do nothing 
      }
    }
    else if (datactrl is ITextControl)
    {
      if (data.HasValue())
        ((ITextControl)datactrl).Text = data;
      else if (field.DefaultValue.HasValue())
        ((ITextControl)datactrl).Text = field.DefaultValue;
    }

    if (datactrl != null)
    {
      datactrl.Attributes.Add("validate", field.Status.ToString());
      datactrl.Attributes.Add("statusmessage", field.StatusMessage);

      switch (field.Status)
      {
        case CompressionStatus.Required:
          datactrl.CssClass = "Required";
          break;
        case CompressionStatus.Recommended:
          datactrl.CssClass = "Recommended";
          break;
      }

      datactrl.Enabled = datactrlEnabled;
    }

    if (customvalctrl != null && field.CustomValidator.ClientValidationFunction.HasValue())
    {
      customvalctrl.ClientValidationFunction = field.CustomValidator.ClientValidationFunction;
      customvalctrl.ErrorMessage = field.CustomValidator.ErrorMessage;
      customvalctrl.ValidateEmptyText = field.CustomValidator.ValidateEmptyText;
    }

    if (lblwarning != null && field.WarningMessage.HasValue())
    {
      lblwarning.Style["display"] = "none";
      lblwarning.Text = field.WarningMessage;
      datactrl.Attributes.Add("warningMsg", lblwarning.ClientID);
      warningItems = warningItems.Append("'" + lblwarning.ClientID + "',");
    }
  }

  #endregion
}