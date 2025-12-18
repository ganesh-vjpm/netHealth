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


public partial class UserControls_CompressionSpectrumOrderingSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";

  public void BuildOrderingSection(CompressionMasterEditorProperties vendorProperties, CompressionVendorOrderDocument document)
  {
    CompressionProductOrderingSection productOrdering = vendorProperties.ProductOrdering;
    lblProductOrderingText.Text = "Product Ordering";

    propertiesHelper(trDevice, lblDeviceText, lblDevice, productOrdering.Device, document.Order.Device);
    if (document.Order.HCPCS == "Unsure")
      propertiesHelper(trHCPCS, lblHCPCSText, lblHCPCS, productOrdering.HCPCS, "");
    else
      propertiesHelper(trHCPCS, lblHCPCSText, lblHCPCS, productOrdering.HCPCS, "");

    switch (document.Order.HCPCS)
    {
      case "E0650":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0650.Label;
        break;
      case "E0651":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0651.Label;
        break;
      case "E0652":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0652.Label;
        break;
      case "E0675":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0675.Label;
        break;
      case "E0676":
        lblHCPCS.Text = vendorProperties.ProductOrdering.HCPCS_E0676.Label;
        break;
      default:
        lblHCPCS.Text = document.Order.HCPCS;
        break;
    }

    propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
    lblDurationUnits.Text = productOrdering.DurationUnits.Label;

    if (document.Order.LengthOfNecessity.HasValue())
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
    else
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, "&nbsp;&nbsp;&nbsp;&nbsp;");

    propertiesHelper(tblApplianceSelection, lblApplianceSelectionText, null, productOrdering.ApplianceSelection, null);

    lblE0667Text.Text = productOrdering.Appliance_E0667.Label;
    if (document.Order.ApplianceSelection_E0667)
    {
      imgE0667.ImageUrl = checkbox_checked;
      divE0667Details.Style["display"] = "";
      tblPatientSizeDetails_E0667.Style["display"] = "";
      if (document.Order.UnilateralAppliance_E0667)
        imgUnilateral_E0667.ImageUrl = checkbox_checked;
      if (document.Order.BilateralAppliance_E0667)
        imgBilateral_E0667.ImageUrl = checkbox_checked;
    }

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

    propertiesHelper(trCalfCircumference, lblCalfCircumferenceText, lblCalfCircumference, productOrdering.CalfCircumference, document.Order.CalfCircumference);
    propertiesHelper(trThighCircumference, lblThighCircumferenceText, lblThighCircumference, productOrdering.ThighCircumference, document.Order.ThighCircumference);
    propertiesHelper(trInseam, lblInseamText, lblInseam, productOrdering.Inseam, document.Order.Inseam);
    propertiesHelper(trPatientHeight, lblPatientHeightText, lblPatientHeight, productOrdering.PatientHeight, document.Order.PatientHeight);
    propertiesHelper(trPatientWeight, lblPatientWeightText, lblPatientWeight, productOrdering.PatientWeight, document.Order.PatientWeight);

    propertiesHelper(trCalfCircumference_E0667, lblCalfCircumferenceText_E0667, lblCalfCircumference_E0667, productOrdering.CalfCircumference_E0667, document.Order.CalfCircumference_E0667);
    propertiesHelper(trThighCircumference_E0667, lblThighCircumferenceText_E0667, lblThighCircumference_E0667, productOrdering.ThighCircumference_E0667, document.Order.ThighCircumference_E0667);
    propertiesHelper(trInseam_E0667, lblInseamText_E0667, lblInseam_E0667, productOrdering.Inseam_E0667, document.Order.Inseam_E0667);
    propertiesHelper(trPatientHeight_E0667, lblPatientHeightText_E0667, lblPatientHeight_E0667, productOrdering.PatientHeight_E0667, document.Order.PatientHeight_E0667);
    propertiesHelper(trPatientWeight_E0667, lblPatientWeightText_E0667, lblPatientWeight_E0667, productOrdering.PatientWeight_E0667, document.Order.PatientWeight_E0667);

    if (document.Order.JuxtaLite)
    {
      imgJuxtaLite.ImageUrl = checkbox_checked;
      tblCompressionWrapSystemMeasurements.Style["display"] = "";
    }
    else if (document.Order.CompreFitBK)
    {
      imgCompreFitBK.ImageUrl = checkbox_checked;
      tblCompressionWrapSystemMeasurements.Style["display"] = "";
    }
    else if (document.Order.FarrowWrap)
    {
      imgFarrowWrap.ImageUrl = checkbox_checked;
      tblCompressionWrapSystemMeasurements.Style["display"] = "";
    }
    else
    {
      imgNone.ImageUrl = checkbox_checked;
    }

    propertiesHelper(trMidCalfCircumference, lblMidCalfCircumferenceText, lblMidCalfCircumference, productOrdering.MidCalfCircumference, document.Order.MidCalfCircumference);
    propertiesHelper(trFootLength, lblFootLengthText, lblFootLength, productOrdering.LengthOfFoot, document.Order.LengthOfFoot);
    propertiesHelper(trAnkleCircumference, lblAnkleCircumferenceText, lblAnkleCircumference, productOrdering.AnkleCircumference, document.Order.AnkleCircumference);
    propertiesHelper(trKneeToFloorLength, lblKneeToFloorLengthText, lblKneeToFloorLength, productOrdering.LengthFromBackOfKneeToFloor, document.Order.LengthFromBackOfKneeToFloor);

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