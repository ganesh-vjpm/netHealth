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


public partial class UserControls_CompressionTactileOrderingSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";
  protected string MeasurementUnit = "";

  public void BuildOrderingSection(CompressionMasterEditorProperties vendorProperties, CompressionVendorOrderDocument document)
  {
    if (!String.IsNullOrEmpty(document.Order.MeasurementUnit))
    {
      MeasurementUnit = document.Order.MeasurementUnit;
    }

    lblProductOrderingText.Text = "Product Ordering";
    lblHCPCSText.CssClass = "ProductOrderSubHeading";

    lblHCPCSText.Text = "HCPCS Code Selection:";

    if (document.Order.PatientHasContraindications.HasValue)
      lblPatientHasContraindications.Text = document.Order.PatientHasContraindications.Value ? "Yes" : "No";
    else
      lblPatientHasContraindications.Text = "";

    if (document.Order.PatientHasContraindications.HasValue && document.Order.PatientHasContraindications.Value)
    {
      lblPhysicianWishesToProceedText.Text = "Physician Acknowledges and wishes to proceed?";
      if (document.Order.PhysicianWishesToProceed)
        imgPhysicianWishesToProceed.ImageUrl = checkbox_checked;
    }
    else
      trPhysicianWishesToProceed.Visible = false;

    if (document.Order.LegsLeft)
      imgLowerLeft.ImageUrl = checkbox_checked;
    if (document.Order.LegsRight)
      imgLowerRight.ImageUrl = checkbox_checked;

    if (document.Order.HCPCS == "E0651")
    {
      tblBasicPump.Visible = false;
      divE0652Programs.Visible = false;
      divE0652Measurements.Visible = false;
      tblPumpNotAppropriate.Visible = false;

      lblPatientHasContraindicationsWarningText.Text = "Contraindications: An ankle brachial pressure index <0.8, Decompensated/congestive cardiac failure, Severe arteriosclerosis or other ischemic vascular disease," +
                                      " Diabetes in association with peripheral disease, Acute infection of the skin such as cellulitis, Diagnosis of suspected acute deep vein thrombosis (DVT) or" +
                                      " pulmonary embolism, Pulmonary edema, Acute thrombophlebitis, Leg gangrene, Any lower limb malignancy.";

      lblHCPCS.Text = "E0651 \"ACTitouch\" – Pneumatic Compressor, Segmental Home Model without Calibrated Gradient Pressure, Half Leg";
      if(document.Order.IntermittentDurationOther)
        lblIntermittentDuration.Text = "Other:  " + document.Order.IntermittentDuration;
      else
        lblIntermittentDuration.Text = document.Order.IntermittentDuration;

      if (document.Order.SustainedDurationOther)
        lblSustainedDuration.Text = "Other:  " + document.Order.SustainedDuration;
      else
        lblSustainedDuration.Text = document.Order.SustainedDuration;

      lblLifetimePurchase.Text = document.Order.LifetimePurchase ? "Yes" : "No";
      lblShoeSize.Text = Formatting.NullableFloatToString(document.Order.ShoeSize);
      lblFloorToKneeMeasurement.Text = Formatting.NullableFloatToString(document.Order.FloorToPoplitealTendon);
      lblLeftCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftCalfMeasurement);
      lblRightCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightCalfMeasurement);
    }
    else
    {
      tblE0651LowerExtremityMeasurements.Visible = false;
      tblE0651OrderDetails.Visible = false;

      lblPatientHasContraindicationsWarningText.Text = "Contraindications: Infections/Inflammation, Deep Vein Thrombosis (DVT), Increased Lymphatic Return is undesirable, Acute Cancer, Thrombophlebitis," +
                                      " Episodes of Pulmonary Embolism, Congestive Heart Failure (CHF), Pulmonary Edema.";
      lblHCPCS.Text = "E0652 \"Flexitouch\" – Pneumatic Compressor, Segmental Home Model with Calibrated Gradient Pressure";

      if (document.Order.TriedBasicPump.HasValue)
        lblTriedBasicPump.Text = document.Order.TriedBasicPump.Value ? "Yes" : "No";
      else
        lblTriedBasicPump.Text = "";

      if (document.Order.UnableToTolerate)
        imgUnableToTolerate.ImageUrl = checkbox_checked;
      if (document.Order.GenitalEdema)
        imgGenitalEdema.ImageUrl = checkbox_checked;
      if (document.Order.ExacerbatedSymptoms)
        imgExacerbatedSymptoms.ImageUrl = checkbox_checked;
      if (document.Order.CompromisedSkinIntegrity)
        imgCompromisedSkinIntegrity.ImageUrl = checkbox_checked;
      if (document.Order.DevelopedFibroticCuff)
        imgDevelopedFibroticCuff.ImageUrl = checkbox_checked;
      if (document.Order.TruncalEdema)
        imgTruncalEdema.ImageUrl = checkbox_checked;
      if (document.Order.UnableToAccomodateSize)
        imgUnableToAccomodateSize.ImageUrl = checkbox_checked;
      if (document.Order.NoClinicalImprovement)
        imgNoClinicalImprovement.ImageUrl = checkbox_checked;

      if (document.Order.LegsLeft || document.Order.LegsRight)
      {
        if (document.Order.L1Program)
          lblLowerExtremityProgram.Text = "Full Leg and Core, L1, 60 minutes";
        else if (document.Order.L4Program)
          lblLowerExtremityProgram.Text = "Full Leg Plus, L4, 45 minutes";
        else if (document.Order.L5Program)
          lblLowerExtremityProgram.Text = "Half Leg, L5, 30 minutes";
        else if (document.Order.L7Program)
          lblLowerExtremityProgram.Text = "Half Leg Plus, L7, 30 minutes";
        else if (document.Order.L8Program)
          lblLowerExtremityProgram.Text = "Full Leg, L8, 45 minutes";
        else
          lblLowerExtremityProgram.Text = "No Lower Extremity Program Selected";

        lblE0652LegInseamMeasurement.Text = Formatting.NullableFloatToString(document.Order.LegInseamMeasurement);
        lblE0652LeftThighMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftThighMeasurement);
        lblE0652LeftCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftCalfMeasurement);
        lblE0652HipsMeasurement.Text = Formatting.NullableFloatToString(document.Order.HipsMeasurement);
        lblE0652RightThighMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightThighMeasurement);
        lblE0652RightCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightCalfMeasurement);

        if (document.Order.RequiresSupplementalProgram.HasValue)
          lblRequiresSupplementalProgram.Text = document.Order.RequiresSupplementalProgram.Value ? "Yes" : "No";
        else
          lblRequiresSupplementalProgram.Text = "";

        if (document.Order.RequiresSupplementalProgram.HasValue && document.Order.RequiresSupplementalProgram.Value)
        {
          StringBuilder sb = new StringBuilder();
          if (document.Order.L2SupplementalProgram)
            sb.AppendLine("Trunk, L2, 15 minutes<br/>");
          if (document.Order.L3SupplementalProgram)
            sb.AppendLine("Trunk and Thigh, L3, 30 minutes<br/>");
          if (document.Order.L6SupplementalProgram)
            sb.AppendLine("Foot Only, L6, 15 minutes<br/>");
          if (document.Order.L7SupplementalProgram)
            sb.AppendLine("Calf/Foot, L7, 30 minutes");

          if (sb.Length == 0)
            sb.Append("No Supplemental Lower Extremity Program Selected");

          lblSupplementalLowerExtremityProgram.Text = sb.ToString();
        }
        else
        {
          tblSupplementalLowerExtremityPrograms.Visible = false;
          tblSupplementalProgramDetails.Visible = false;
        }
      }
      else
      {
        tblLowerExtremityPrograms.Visible = false;
        tblSupplementalLowerExtremityPrograms.Visible = false;
        tblE0652LowerExtremityMeasurements.Visible = false;
      }

      if (!document.Order.LegsLeft && !document.Order.LegsRight && !document.Order.ArmsLeft && !document.Order.ArmsRight)
      {
        tblProgramDetails.Visible = false;
        tblSupplementalProgramDetails.Visible = false;
      }
      else
      {
        if (document.Order.ProgramFrequency.Contains("1x daily thereafter"))
          lblProgramFrequency.Text = document.Order.ProgramTreatments.ToString() + " treatment(s) for " + document.Order.ProgramWeeks.ToString() + " weeks, 1x daily thereafter";
        else
          lblProgramFrequency.Text = document.Order.ProgramFrequency;

        lblDistalPressure.Text = document.Order.DistalPressure;
        lblProgramLifetimePurchase.Text = document.Order.LifetimePurchase ? "Yes" : "No";
        lblSupplementalProgramFrequency.Text = document.Order.SupplementalProgramFrequency;
      }
    }
  }
}