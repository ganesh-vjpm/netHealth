using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;


public partial class UserControls_WPSByramCompressionSectionViewer : NetHealthUserControl
{
  protected string CompressionMeasurementUnit = String.Empty;
  private string checkbox_checked = "~/images/checkbox_checked.gif";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    CompressionMeasurementUnit = "(cm)";

    // Compression Measurements
    WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;

    lblCompressionDetailsText.Text = "Compression Measurements Details";

    lblCompressionMmHgText.Text = cm.CompressionMmHg.Label;
    lblCompressionMmHg.Text = Document.CompressionMeasurements.CompressionMmHg;

    propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
    propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
    propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

    propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
    propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
    propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());

    lblStyleAboveText.Text = vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label;
    lblStyleAnkleText.Text = vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label;
    lblStyleBelowText.Text = vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label;
    lblStyleCalfText.Text = vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label;
    lblStyleClosedText.Text = vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label;
    lblStyleOpenText.Text = vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label;

    lblBrandCarolonText.Text = vendorProperties.Compression.CompressionMeasurements.BrandCarolon.Label;
    lblBrandJobstText.Text = vendorProperties.Compression.CompressionMeasurements.BrandJobst.Label;
    lblBrandJuxtaLiteText.Text = vendorProperties.Compression.CompressionMeasurements.BrandJuxtaLite.Label;
    lblBrandMediText.Text = vendorProperties.Compression.CompressionMeasurements.BrandMedi.Label;
    lblBrandSigvarisText.Text = vendorProperties.Compression.CompressionMeasurements.BrandSigvaris.Label;
    lblBrandCompreFlexLiteText.Text = vendorProperties.Compression.CompressionMeasurements.BrandCompreFlexLite.Label;

    if (Document.CompressionMeasurements.StyleAbove)
    {
        imgStyleAbove.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.StyleBelow)
    {
        imgStyleBelow.ImageUrl = checkbox_checked;
    }

    if (Document.CompressionMeasurements.StyleAnkle)
    {
        imgStyleAnkle.ImageUrl = checkbox_checked;
    }    
    else if (Document.CompressionMeasurements.StyleCalf)
    {
        imgStyleCalf.ImageUrl = checkbox_checked;
    }

    if (Document.CompressionMeasurements.StyleOpen)
    {
        imgStyleOpen.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.StyleClosed)
    {
        imgStyleClosed.ImageUrl = checkbox_checked;
    }
    
    if (Document.CompressionMeasurements.BrandCarolon)
    {
        imgBrandCarolon.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.BrandJobst)
    {
        imgBrandJobst.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.BrandJuxtaLite)
    {
        imgBrandJuxtaLite.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.BrandMedi)
    {
        imgBrandMedi.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.BrandSigvaris)
    {
        imgBrandSigvaris.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionMeasurements.BrandCompreFlexLite)
    {
        imgBrandCompreFlexLite.ImageUrl = checkbox_checked;
    }
    }

  private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
  {
    tr.Visible = field.Enabled;
    if (labelctrl is ITextControl && field.Label.HasValue())
      ((ITextControl)labelctrl).Text = field.Label;
    if (datactrl is ITextControl && data.HasValue())
      ((ITextControl)datactrl).Text = data.Sanitize();
  }

  private string intermediatePropertiesHelper(WPSField field, string data)
  {
    return data.HasValue() ? data : field.DropDownDefault;
  }

}