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


public partial class UserControls_WPSPrismCompressionSectionViewer : NetHealthUserControl
{
  protected string CompressionMeasurementUnit = "";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

    // Compression Measurements
    WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;

    lblCompressionDetailsText.Text = "Compression Measurements: Details";

    propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
    propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
    propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

    propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
    propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
    propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());
    propertiesHelper(trProductTypeOrBrandName, lblProductTypeOrBrandNameText, lblProductTypeOrBrandName, cm.ProductTypeOrBrandName, Document.CompressionMeasurements.ProductTypeOrBrandName);

    lblCompressionMmHgText.Text = cm.CompressionMmHg.Label;
    lblCompressionMmHg.Text = Document.CompressionMeasurements.CompressionMmHg;
    lblCompressionMeasurementsUnitOfMeasure.Text = cm.UnitOfMeasure.Label;
    if (CompressionMeasurementUnit.Equals("(cm)"))
    {
        imgCentimeters.ImageUrl = "~/images/radio_checked.gif";
    }
    else
    {
        imgInches.ImageUrl = "~/images/radio_checked.gif";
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