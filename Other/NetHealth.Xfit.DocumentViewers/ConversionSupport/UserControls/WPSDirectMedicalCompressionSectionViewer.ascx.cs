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


public partial class UserControls_WPSDirectMedicalCompressionSectionViewer : NetHealthUserControl
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";
  protected string CompressionMeasurementUnit = "";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;
   
    bool showMeasurements = false;
    // Compression Wrap
    WPSCompressionWrapSection cw = vendorProperties.Compression.CompressionWrap;

    lblCaralonText.Text = vendorProperties.Compression.CompressionWrap.Caralon.Label;
    lblJobstText.Text = vendorProperties.Compression.CompressionWrap.Jobst.Label;
    lblFarrowMedText.Text = vendorProperties.Compression.CompressionWrap.FarrowMed.Label;
    lblJuxtaLiteText.Text = vendorProperties.Compression.CompressionWrap.JuxtaLite.Label;
    lblOther.Text = vendorProperties.Compression.CompressionWrap.Other.Label;
    lblNoneText.Text = vendorProperties.Compression.CompressionWrap.None.Label;
    if (Document.CompressionWrap.Caralon)
    {
      imgCaralon.ImageUrl = checkbox_checked;
      showMeasurements = true;
    }
    else if (Document.CompressionWrap.Jobst)
    {
      imgJobst.ImageUrl = checkbox_checked;
      showMeasurements = true;
    }
    else if (Document.CompressionWrap.FarrowMed)
    {
      imgFarrowMed.ImageUrl = checkbox_checked;
      showMeasurements = true;
    }
    else if (Document.CompressionWrap.JuxtaLite)
    {
      imgJuxtaLite.ImageUrl = checkbox_checked;
      showMeasurements = true;
    }
    else if (Document.CompressionWrap.Other)
    {
        imgOther.ImageUrl = checkbox_checked;
        lblOtherText.Text = Document.CompressionWrap.OtherText;
        showMeasurements = true;
    }
    else if (Document.CompressionWrap.None)
    {
      imgNone.ImageUrl = checkbox_checked;
    }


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
      tblCompressionMeasurementsDetails.Visible = false;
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