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


public partial class UserControls_CompressionWCSOrderingSectionViewer : NetHealthUserControl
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
      default:
        lblHCPCS.Text = document.Order.HCPCS;
        break;
    }

    propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    propertiesHelper(trTreatmentPressureMax, lblTreatmentPressureText, lblTreatmentPressureMax, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
    lblDurationUnits.Text = productOrdering.DurationUnits.Label;
    propertiesHelper(tblShoulderAttachment, lblShoulderAttachmentText, lblShoulderAttachment, productOrdering.ShoulderAttachment, document.Order.ShoulderAttachment);

    if (document.Order.LengthOfNecessity.HasValue())
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
    else
      propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, "&nbsp;&nbsp;&nbsp;&nbsp;");

    propertiesHelper(tblSegmentalAppliances, lblSegmentalAppliancesText, null, productOrdering.SegmentalAppliances, null);
    if (document.Order.LegsLeft)
    {
      imgLegs.ImageUrl = checkbox_checked;
      imgLegsLeft.ImageUrl = checkbox_checked;
    }
    if (document.Order.LegsRight)
    {
      imgLegs.ImageUrl = checkbox_checked;
      imgLegsRight.ImageUrl = checkbox_checked;
    }
    if (document.Order.ArmsLeft)
    {
      imgArms.ImageUrl = checkbox_checked;
      imgArmsLeft.ImageUrl = checkbox_checked;
    }
    if (document.Order.ArmsRight)
    {
      imgArms.ImageUrl = checkbox_checked;
      imgArmsRight.ImageUrl = checkbox_checked;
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