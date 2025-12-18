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


public partial class UserControls_WPSBioHorizonCompressionSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";
  protected string CompressionMeasurementUnit = "";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    if (String.IsNullOrEmpty(Document.CompressionMeasurements.CompressionMeasurementUnit))
      CompressionMeasurementUnit = "(cm/inch)";
    else
      CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

    // Compression
    if (vendorProperties.Compression.Section.Enabled)
    {
      bool showMeasurements = false;
      // Compression Wrap
      WPSCompressionWrapSection cw = vendorProperties.Compression.CompressionWrap;
     
      lblA6545Text.Text = vendorProperties.Compression.CompressionWrap.A6545.Label;
      if (Document.CompressionWrap.A6545)
      {
        imgA6545.ImageUrl = checkbox_checked;

        if (Document.CompressionWrap.CircAidMediJuxtaLite)
        {
          imgCircAidMediJuxtaLite.ImageUrl = checkbox_checked;
          showMeasurements = true;
        }
      }

       
      lblA6531Text.Text = vendorProperties.Compression.CompressionWrap.A6531.Label;
      if (Document.CompressionWrap.A6531)
      {
        imgA6531.ImageUrl = checkbox_checked;

        if (Document.CompressionWrap.MediUlcerKit)
        {
          imgMediUlcerKit.ImageUrl = checkbox_checked;
          showMeasurements = true;
        }
      }

       
      lblNoneText.Text = vendorProperties.Compression.CompressionWrap.None.Label;
      if (Document.CompressionWrap.None)
        imgNone.ImageUrl = checkbox_checked;


      if (Document.CompressionWrap.A6545)
        lblCircAidMediJuxtaLiteText.Text = vendorProperties.Compression.CompressionWrap.CircAidMediJuxtaLite.Label;
      else
        trCircAidMediJuxtaLite.Visible = false;

      if (Document.CompressionWrap.A6531)
        lblMediUlcerKitText.Text = vendorProperties.Compression.CompressionWrap.MediUlcerKit.Label;
      else
        trMediUlcerKit.Visible = false;

      // Compression Measurements
      WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;
      
      lblCompressionDetailsText.Text = "Compression Garments: Details";
      if (showMeasurements)
      {
        tdCompressionMeasurementsLeft.Style["padding-left"] = "75px";

        propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
        propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
        propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

        propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
        propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
        propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());
      }
      else
      {
        trCompressionMeasurements.Visible = false;
      }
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

}