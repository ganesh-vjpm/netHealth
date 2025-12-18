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


public partial class UserControls_CompressionBioHorizonOrderingSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";
  protected string MeasurementUnit = "";

  public void BuildOrderingSection(CompressionMasterEditorProperties vendorProperties, CompressionVendorOrderDocument document)
  {
    if (!String.IsNullOrEmpty(document.Order.MeasurementUnit))
    {
      MeasurementUnit = document.Order.MeasurementUnit;
    }
    else
    {
      MeasurementUnit = "(cm/inch)";
    }

    CompressionProductOrderingSection productOrdering = vendorProperties.ProductOrdering;
    lblProductOrderingText.Text = "Product Ordering";
    lblHCPCSText.CssClass = "ProductOrderSubHeading";

    propertiesHelper(trHCPCS, lblHCPCSText, lblHCPCS, productOrdering.HCPCS, "");

    switch (document.Order.HCPCS)
    {
      case "E0651":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0651.Label;
        break;
      case "E0652":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0652.Label;
        break;
      case "E0675":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0675.Label;
        break;
      default:
        lblHCPCS.Text = document.Order.HCPCS;
        break;
    }

    propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    if (document.Order.HCPCS == "E0675")
      trTreatmentPressureMax.Visible = false;
    else
      propertiesHelper(trTreatmentPressureMax, lblTreatmentPressureText, lblTreatmentPressureMax, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
    lblDurationUnits.Text = productOrdering.DurationUnits.Label;
    if (document.Order.LengthOfNecessity.HasValue())
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
    else
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, "&nbsp;&nbsp;&nbsp;&nbsp;");

    if (document.Order.HCPCS == "E0651" || document.Order.HCPCS == "E0652")
    {
      lblE0667Text.Text = productOrdering.Appliance_E0667.Label;
      if (document.Order.ApplianceSelection_E0667)
      {
        imgE0667.ImageUrl = checkbox_checked;
        divE0667Details.Style["display"] = "";
        tblPatientSizeDetails.Style["display"] = "";

        if (document.Order.UnilateralAppliance_E0667)
          imgUnilateral_E0667.ImageUrl = checkbox_checked;
        if (document.Order.BilateralAppliance_E0667)
          imgBilateral_E0667.ImageUrl = checkbox_checked;
      }
    }
    else
    {
      divE0667.Visible = false;
      divE0667Details.Visible = false;
    }

    if (document.Order.HCPCS == "E0675")
    {
      lblE0669Text.Text = productOrdering.Appliance_E0669.Label;
      if (document.Order.ApplianceSelection_E0669)
      {
        imgE0669.ImageUrl = checkbox_checked;
        divE0669Details.Style["display"] = "";
        tblPatientSizeDetails.Style["display"] = "";

        if (document.Order.UnilateralAppliance_E0669)
          imgUnilateral_E0669.ImageUrl = checkbox_checked;
        if (document.Order.BilateralAppliance_E0669)
          imgBilateral_E0669.ImageUrl = checkbox_checked;
      }
    }
    else
    {
      divE0669.Visible = false;
      divE0669Details.Visible = false;
    }

    propertiesHelper(trCalfCircumference, lblCalfCircumferenceText, lblCalfCircumference, productOrdering.CalfCircumference, document.Order.CalfCircumference);
    propertiesHelper(trThighCircumference, lblThighCircumferenceText, lblThighCircumference, productOrdering.ThighCircumference, document.Order.ThighCircumference);
    propertiesHelper(trInseam, lblInseamText, lblInseam, productOrdering.Inseam, document.Order.Inseam);
    propertiesHelper(trPatientHeight, lblPatientHeightText, lblPatientHeight, productOrdering.PatientHeight, document.Order.PatientHeight);
    propertiesHelper(trPatientWeight, lblPatientWeightText, lblPatientWeight, productOrdering.PatientWeight, document.Order.PatientWeight);

    bool showMeasurements = false;

    if (vendorProperties.ProductOrdering.CompressionGarment_A6545.Enabled)
    {
      lblA6545Text.Text = vendorProperties.ProductOrdering.CompressionGarment_A6545.Label;
      if (document.Order.CompressionGarment_A6545)
      {
        imgGarmentA6545.ImageUrl = checkbox_checked;

        if (document.Order.CompressionGarment_CircAidMediJuxtaLite)
        {
          imgCircAidMediJuxtaLite.ImageUrl = checkbox_checked;
          showMeasurements = true;
        }
      }
    }
    else
      imgGarmentA6545.Visible = false;

    if (vendorProperties.ProductOrdering.CompressionGarment_A6531.Enabled)
    {
      lblA6531Text.Text = vendorProperties.ProductOrdering.CompressionGarment_A6531.Label;
      if (document.Order.CompressionGarment_A6531)
      {
        imgGarmentA6531.ImageUrl = checkbox_checked;

        if (document.Order.CompressionGarment_MediUlcerKit)
        {
          imgMediUlcerKit.ImageUrl = checkbox_checked;
          showMeasurements = true;
        }
      }
    }
    else
      imgGarmentA6531.Visible = false;

    if (vendorProperties.ProductOrdering.CompressionGarment_None.Enabled)
    {
      lblGarmentNoneText.Text = vendorProperties.ProductOrdering.CompressionGarment_None.Label;
      if (document.Order.CompressionGarment_None)
        imgGarmentNone.ImageUrl = checkbox_checked;
    }
    else
      imgGarmentNone.Visible = false;


    if (vendorProperties.ProductOrdering.CompressionGarment_CircAidMediJuxtaLite.Enabled && document.Order.CompressionGarment_A6545)
      lblCircAidMediJuxtaLiteText.Text = vendorProperties.ProductOrdering.CompressionGarment_CircAidMediJuxtaLite.Label;
    else
      trCircAidMediJuxtaLite.Visible = false;

    if (vendorProperties.ProductOrdering.CompressionGarment_MediUlcerKit.Enabled && document.Order.CompressionGarment_A6531)
      lblMediUlcerKitText.Text = vendorProperties.ProductOrdering.CompressionGarment_MediUlcerKit.Label;
    else
      trMediUlcerKit.Visible = false;

    if (showMeasurements)
    {
      tdCompressionMeasurementsLeft.Style["padding-left"] = "75px";

      lblGarmentLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftAnkleMeasurement);
      lblGarmentLeftCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftCalfMeasurement);
      lblGarmentLeftLengthOfHeelToKnee.Text = Formatting.NullableFloatToString(document.Order.LeftHeelToKneeMeasurement);

      lblGarmentRightAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightAnkleMeasurement);
      lblGarmentRightCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightCalfMeasurement);
      lblGarmentRightLengthOfHeelToKnee.Text = Formatting.NullableFloatToString(document.Order.RightHeelToKneeMeasurement);
    }
    else
    {
      trCompressionMeasurements.Visible = false;
    }

    if (document.Order.HasAdditionalProducts.HasValue)
      propertiesHelper(tblAdditionalProducts, lblAdditionalProductsText, lblAdditionalProducts, productOrdering.AdditionalProducts, document.Order.HasAdditionalProducts.Value ? "Yes" : "No");
    else
      propertiesHelper(tblAdditionalProducts, lblAdditionalProductsText, lblAdditionalProducts, productOrdering.AdditionalProducts, "");

    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
    {
      lblAdditionalProductsDetails.Text = document.Order.AdditionalProducts;
      trAdditionalProductsDetails.Style["display"] = "";
    }
  }

  private void propertiesHelper(HtmlContainerControl hcc, WebControl labelctrl, WebControl datactrl, CompressionField field, string data, bool imgchecked = false)
  {
    hcc.Visible = field.Enabled;
    if (!field.Enabled)
      return;
    if (labelctrl is ITextControl && field.Label.HasValue())
      ((ITextControl)labelctrl).Text = field.Label;
    if (datactrl is ITextControl)
    {
      if (data.HasValue())
        ((ITextControl)datactrl).Text = data;
      else
        ((ITextControl)datactrl).Text = field.DefaultValue;
    }
    else if (datactrl is Image)
    {
      if (imgchecked)
        (datactrl as Image).ImageUrl = checkbox_checked;
    }
  }
}