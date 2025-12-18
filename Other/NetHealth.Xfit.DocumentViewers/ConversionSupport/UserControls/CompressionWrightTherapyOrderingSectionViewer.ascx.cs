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


public partial class UserControls_CompressionWrightTherapyOrderingSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";

  public void BuildOrderingSection(CompressionMasterEditorProperties vendorProperties, CompressionVendorOrderDocument document)
  {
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
      default:
        lblHCPCS.Text = document.Order.HCPCS;
        break;
    }

    if (document.Order.HCPCS == "E0652" && (document.Order.TreatmentPressure2.HasValue() || document.Order.TreatmentPressure1 == "Other" || (!document.Order.TreatmentPressure1.Contains("Medium") && !document.Order.TreatmentPressure1.Contains("Low"))))
    {
      spnWrightTreatmentPressureMinLabel.Visible = true;
      spnTreatmentPressureMinLabel.Visible = false;
      propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, "Other");
      propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblWrightTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
      propertiesHelper(trTreatmentPressureMax, lblTreatmentPressureText, lblTreatmentPressureMax, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    }
    else if (document.Order.HCPCS == "E0651" && (!document.Order.TreatmentPressure1.Contains("Medium") && !document.Order.TreatmentPressure1.Contains("Low")))
    {
      spnWrightTreatmentPressureMinLabel.Visible = true;
      spnTreatmentPressureMaxLabel.Visible = false;
      spnTreatmentPressureMinLabel.Visible = false;
      propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, "Other");
      propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblWrightTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    }
    else
    {
      spnTreatmentPressureMaxLabel.Visible = false;
      propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
      propertiesHelper(trTreatmentPressureMax, lblTreatmentPressureText, lblTreatmentPressureMax, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    }

    propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
    propertiesHelper(trQuantity, lblQuantityText, lblQuantity, productOrdering.Quantity, document.Order.Quantity);
    if (document.Order.LengthOfNecessity.HasValue())
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
    else
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, "&nbsp;&nbsp;&nbsp;&nbsp;");

    propertiesHelper(tblApplianceSelection, lblApplianceSelectionText, null, productOrdering.ApplianceSelection, null);

    lblE0667Text.Text = productOrdering.Appliance_E0667.Label;
    if (document.Order.ApplianceSelection_E0667)
    {
      imgE0667.ImageUrl = checkbox_checked;

      divE0667Details.Style["display"] = "none";
      tblLeftRightDetails_E0667.Style["display"] = "";
      if (document.Order.Left_E0667)
        chkLeft_E0667.ImageUrl = checkbox_checked;
      if (document.Order.Right_E0667)
        chkRight_E0667.ImageUrl = checkbox_checked;

      propertiesHelper(trQuantity_E0667, lblQuantityText_E0667, lblQuantity_E0667, productOrdering.Quantity_E0667, document.Order.Quantity_E0667);
      if (document.Order.Left_E0667 && document.Order.Right_E0667)
      {
        if (document.Order.LimbsTreatedSimultaneously_E0667.HasValue)
          propertiesHelper(trTreatedSimultaneously_E0667, lblTreatedSimultaneouslyText_E0667, lblTreatedSimultaneously_E0667, productOrdering.TreatedSimultaneously_E0667, document.Order.LimbsTreatedSimultaneously_E0667.Value ? "Yes" : "No");
        else
          propertiesHelper(trTreatedSimultaneously_E0667, lblTreatedSimultaneouslyText_E0667, lblTreatedSimultaneously_E0667, productOrdering.TreatedSimultaneously_E0667, "");
      }
    }

    lblE0668Text.Text = productOrdering.Appliance_E0668.Label;
    if (document.Order.ApplianceSelection_E0668)
    {
      imgE0668.ImageUrl = checkbox_checked;
      divE0668Details.Style["display"] = "none";
      tblLeftRightDetails_E0668.Style["display"] = "";
      if (document.Order.Left_E0668)
        chkLeft_E0668.ImageUrl = checkbox_checked;
      if (document.Order.Right_E0668)
        chkRight_E0668.ImageUrl = checkbox_checked;

      propertiesHelper(trQuantity_E0668, lblQuantityText_E0668, lblQuantity_E0668, productOrdering.Quantity_E0668, document.Order.Quantity_E0668);
      if (document.Order.Left_E0668 && document.Order.Right_E0668)
      {
        if (document.Order.LimbsTreatedSimultaneously_E0668.HasValue)
          propertiesHelper(trTreatedSimultaneously_E0668, lblTreatedSimultaneouslyText_E0668, lblTreatedSimultaneously_E0668, productOrdering.TreatedSimultaneously_E0668, document.Order.LimbsTreatedSimultaneously_E0668.Value ? "Yes" : "No");
        else
          propertiesHelper(trTreatedSimultaneously_E0668, lblTreatedSimultaneouslyText_E0668, lblTreatedSimultaneously_E0668, productOrdering.TreatedSimultaneously_E0668, "");
      }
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

    tblPumpWithoutSupervision.Style["display"] = "";
    if (document.Order.PumpWithoutSupervision)
      imgPumpWithoutSupervision.ImageUrl = checkbox_checked;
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