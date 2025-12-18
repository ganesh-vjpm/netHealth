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


public partial class UserControls_WPSPrestonCompressionSectionViewer : NetHealthUserControl
{
  protected string CompressionMeasurementUnit = "";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

    // Compression Measurements
    WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;

    lblCompressionDetailsText.Text = "Compression Measurements: Details";

        lblBrandJuxtaLiteText.Text = vendorProperties.Compression.CompressionWrap.JuxtaLite.Label;
        SetImageURL(imgBrandJuxtaLite, Document.CompressionWrap.JuxtaLite);
        ToggleSubSectionForProduct(trDualLayerJuxaLite, Document.CompressionWrap.JuxtaLite, lblDualLayerJuxaLite, Document.CompressionWrap.JuxtaLiteDualLayer);
        lblFarrowWrap.Text = vendorProperties.Compression.CompressionWrap.FarrowWrap.Label;
        SetImageURL(imgFarrowWrap, Document.CompressionWrap.FarrowWrap);
        ToggleSubSectionForProduct(trFarrowWrap, Document.CompressionWrap.FarrowWrap, lblDualLayerFarrowWrap, Document.CompressionWrap.FarrowWrapDualLayer);
        lblSingleLayerStocking.Text = vendorProperties.Compression.CompressionWrap.SingleLayerStocking.Label;
        SetImageURL(imgSingleLayerStocking, Document.CompressionWrap.SingleLayerStocking);
        lblDualLayerStocking.Text = vendorProperties.Compression.CompressionWrap.DualLayerStocking.Label;
        SetImageURL(imgDualLayerStocking, Document.CompressionWrap.DualLayerStocking);
        lblCompreFlexLITE.Text = vendorProperties.Compression.CompressionWrap.CompreFlexLITE.Label;
        SetImageURL(imgCompreFlexLITE, Document.CompressionWrap.CompreFlexLITE);
        ToggleSubSectionForProduct(trCompreFlexLITE, Document.CompressionWrap.CompreFlexLITE, lblDualLayerCompreFlexLITE, Document.CompressionWrap.CompreFlexLITEDualLayer);
        lblOther.Text = vendorProperties.Compression.CompressionWrap.Other.Label;
        SetImageURL(imgOther, Document.CompressionWrap.Other);
        if (Document.CompressionWrap.Other)
        {
            lblOtherText.Visible = true;
            lblOtherText.Text = Document.CompressionWrap.OtherText.HasValue() ? " - " + Document.CompressionWrap.OtherText : "";
        }
        ToggleSubSectionForProduct(trOther, Document.CompressionWrap.Other, lblDualLayerOther, Document.CompressionWrap.OtherDualLayer);
        lblNone.Text = vendorProperties.Compression.CompressionWrap.None.Label;
        SetImageURL(imgNone, Document.CompressionWrap.None);

        lblDualLayerJuxaLiteText.Text = vendorProperties.Compression.CompressionWrap.JuxtaLiteDualLayer.Label;
        lblDualLayerFarrowWrapText.Text = vendorProperties.Compression.CompressionWrap.FarrowWrapDualLayer.Label;
        lblDualLayerCompreFlexLITEText.Text = vendorProperties.Compression.CompressionWrap.CompreFlexLITEDualLayer.Label;
        lblDualLayerOtherText.Text = vendorProperties.Compression.CompressionWrap.OtherDualLayer.Label;


        if (!Document.CompressionWrap.None)
        {
            tblCompressionMeasurementsDetails.Visible = true;
            propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
            propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
            propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

            propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
            propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
            propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());
        }
    }

  private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
  {
    tr.Visible = field.Enabled;
    if (labelctrl is ITextControl && field.Label.HasValue())
      ((ITextControl)labelctrl).Text = field.Label;
    if (datactrl is ITextControl && data.HasValue())
      ((ITextControl)datactrl).Text = data;
  }

  private string intermediatePropertiesHelper(WPSField field, string data)
  {
    return data.HasValue() ? data : field.DropDownDefault;
  }

    private void SetImageURL(Image image, bool productChecked)
    {
        if (productChecked)
        {
            image.ImageUrl = "~/images/radio_checked.gif";
        }
    }

    private  void ToggleSubSectionForProduct(HtmlTableRow subRow,bool productChecked, Label label, int? data)
    {
        if (productChecked)
        {
            subRow.Visible = true;
            label.Text = GetSelectedText(data);
        }
    }

    public string GetSelectedText(int? value)
    {
        switch (Formatting.NullableIntToString(value))
        {
            case "1":
                return "Yes";
            case "0":
                return "No";
            default:
                return "";
        }
    }

}