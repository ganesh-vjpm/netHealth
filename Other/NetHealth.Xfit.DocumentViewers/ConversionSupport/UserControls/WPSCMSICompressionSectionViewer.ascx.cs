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


public partial class UserControls_WPSCMSICompressionSectionViewer : NetHealthUserControl
{
    private string checkbox_checked = "~/images/checkbox_checked.gif";
  protected string CompressionMeasurementUnit = "";

  public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
  {
    CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

    bool showMeasurements = true;
    // Compression Wrap
    WPSCompressionWrapSection cw = vendorProperties.Compression.CompressionWrap;
    lblOpenVenousUlcer.Text = Document.CompressionWrap.OpenVenousUlcer;
    lblJuxtaLite.Text = cw.JuxtaLite.Label;
    lblAnkletS.Text = cw.AnkletS.Label;
    lblAnkletL.Text = cw.AnkletL.Label;
    lblMediUlcerKit.Text = cw.MediUlcerKit.Label;
    lblCaralon.Text = cw.Caralon.Label;
    lblFarrowMed.Text = cw.FarrowMed.Label;
    lblJobstUlcerCare.Text = cw.JobstUlcerCare.Label;
    lblOther.Text = cw.Other.Label;
    lblZipperText.Text = cw.Zipper.Label;
    lblNone.Text = cw.None.Label;

    divAnklet.Visible = false;
    divZipper.Visible = false;

    if (Document.CompressionWrap.JuxtaLite)
    {
        imgJuxtaLite.ImageUrl = checkbox_checked;
        showMeasurements = true;

        divAnklet.Visible = true;
        if (Document.CompressionWrap.AnkletS)
            imgAnkletS.ImageUrl = checkbox_checked;
        else if (Document.CompressionWrap.AnkletL)
            imgAnkletL.ImageUrl = checkbox_checked;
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
    else if (Document.CompressionWrap.MediUlcerKit)
    {
        imgMediUlcerKit.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionWrap.FarrowMed)
    {
        imgFarrowMed.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionWrap.Caralon)
    {
        imgCaralon.ImageUrl = checkbox_checked;
    }
    else if (Document.CompressionWrap.JobstUlcerCare)
    {
        imgJobstUlcerCare.ImageUrl = checkbox_checked;
        divZipper.Visible = true;
        lblZipper.Text = Document.CompressionWrap.Zipper;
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