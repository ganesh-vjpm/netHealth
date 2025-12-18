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


public partial class UserControls_CompressionMedSolOrderingSectionViewer : NetHealthUserControl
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

    lblHCPCS.Text = document.Order.HCPCS;

    propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
    lblDurationUnits.Text = productOrdering.DurationUnits.Label;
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
    if(document.Order.Abdominal)
        imgAbdominal.ImageUrl = checkbox_checked;
    if(document.Order.Chest)
        imgChest.ImageUrl = checkbox_checked;

    if (document.Order.HCPCS == "VenousLymphatic")
      propertiesHelper(tblShoulderAttachment, lblShoulderAttachmentText, lblShoulderAttachment, productOrdering.ShoulderAttachment, document.Order.ShoulderAttachment);
    else if (document.Order.HCPCS == "ArtAssist")
      propertiesHelper(tblNeedsAmputeeCuff, lblNeedsAmputeeCuffText, lblNeedsAmputeeCuff, productOrdering.NeedsAmputeeCuff, document.Order.NeedsAmputeeCuff);

    if (document.Order.HasLEA)
    {
      tblLEA.Visible = true;

      lblCalfPointOfMeasurementReference.Text = document.Order.CalfMeasurementFrom;
      lblCalfPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(document.Order.CalfPointOfMeasurement);
      lblLeftCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftCalfMeasurement);
      lblRightCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightCalfMeasurement);

      lblAnklePointOfMeasurementReference.Text = document.Order.AnkleMeasurementFrom;
      lblAnklePointOfMeasurementDistance.Text = Formatting.NullableFloatToString(document.Order.AnklePointOfMeasurement);
      lblLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftAnkleMeasurement);
      lblRightAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightAnkleMeasurement);

      lblFootPointOfMeasurementReference.Text = document.Order.FootMeasurementFrom;
      lblFootPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(document.Order.FootPointOfMeasurement);
      lblLeftFootMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftFootMeasurement);
      lblRightFootMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightFootMeasurement);
    }
    else
      propertiesHelper(tblSeverityOfPitting, lblSeverityOfPittingText, lblSeverityOfPitting, productOrdering.SeverityOfPitting, document.Order.SeverityOfPitting);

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