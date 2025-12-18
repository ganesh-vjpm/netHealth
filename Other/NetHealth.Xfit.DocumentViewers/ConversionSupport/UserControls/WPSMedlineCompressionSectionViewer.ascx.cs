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


public partial class UserControls_WPSMedlineCompressionSectionViewer : NetHealthUserControl
{
    private string checkbox_checked = "~/images/checkbox_checked.gif";
    protected string CompressionMeasurementUnit = "";

    public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
    {
        CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;
        
        // Compression Wrap
        WPSCompressionWrapSection cw = vendorProperties.Compression.CompressionWrap;
        lblOther.Text = cw.Other.Label;
        lblComprecares.Text = cw.Comprecares.Label;

        if (Document.CompressionWrap.None)
        {
            divWPSCompressionMeasurementsDetails.Visible = false;
            trCompressionWrapOptions.Visible = false;
            lblIncludesCompression.Text = "No";
        }
        else if (Document.CompressionWrap.Comprecares)
        {
            imgComprecares.ImageUrl = checkbox_checked;
            lblIncludesCompression.Text = "Yes";
        }
        else if(Document.CompressionWrap.Other)
        {
            imgOther.ImageUrl = checkbox_checked;
            lblIncludesCompression.Text = "Yes";
        }

        WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;
        lblCompressionDetailsText.Text = "Compression Measurements";

        if (Document.CompressionWrap.Other)
        {
            tblComprecaresCompressionMeasurementsDetails.Visible = false;
            tdCompressionMeasurementsLeft.Style["padding-left"] = "75px";

            propertiesHelper(trCompressionMmHg, lblCompressionMmHgText, lblCompressionMmHg, cm.CompressionMmHg, intermediatePropertiesHelper(cm.CompressionMmHg, Document.CompressionMeasurements.CompressionMmHg.ToString()));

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

            if (Document.CompressionMeasurements.StyleAbove)
            {
                imgStyleAbove.ImageUrl = checkbox_checked;
            }
            else if (Document.CompressionMeasurements.StyleBelow)
            {
                imgStyleBelow.ImageUrl = checkbox_checked;
            }

            if (Document.CompressionMeasurements.StyleOpen)
            {
                imgStyleOpen.ImageUrl = checkbox_checked;
            }
            else if (Document.CompressionMeasurements.StyleClosed)
            {
                imgStyleClosed.ImageUrl = checkbox_checked;
            }

            if (Document.CompressionMeasurements.StyleAnkle)
            {
                imgStyleAnkle.ImageUrl = checkbox_checked;
            }
            else if (Document.CompressionMeasurements.StyleCalf)
            {
                imgStyleCalf.ImageUrl = checkbox_checked;
            }
        }
        else if(Document.CompressionWrap.Comprecares)
        {
            tblCompressionMeasurementsDetails.Visible = false;

            lblComprecaresLeft.Text = cm.CompressionMeasurementLeftLegSection.Label;

            propertiesHelper(null, null, lblComprecaresLeftA, cm.LeftAMeasurement, intermediatePropertiesHelper(cm.LeftAMeasurement, Document.CompressionMeasurements.LeftAMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresLeftB, cm.LeftBMeasurement, intermediatePropertiesHelper(cm.LeftBMeasurement, Document.CompressionMeasurements.LeftBMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresLeftC, cm.LeftCMeasurement, intermediatePropertiesHelper(cm.LeftCMeasurement, Document.CompressionMeasurements.LeftCMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresLeftC1, cm.LeftC1Measurement, intermediatePropertiesHelper(cm.LeftC1Measurement, Document.CompressionMeasurements.LeftC1Measurement.ToString()));
            propertiesHelper(null, null, lblComprecaresLeftG, cm.LeftGMeasurement, intermediatePropertiesHelper(cm.LeftGMeasurement, Document.CompressionMeasurements.LeftGMeasurement.ToString()));

            lblComprecaresRight.Text = cm.CompressionMeasurementRightLegSection.Label;

            propertiesHelper(null, null, lblComprecaresRightA, cm.RightAMeasurement, intermediatePropertiesHelper(cm.RightAMeasurement, Document.CompressionMeasurements.RightAMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresRightB, cm.RightBMeasurement, intermediatePropertiesHelper(cm.RightBMeasurement, Document.CompressionMeasurements.RightBMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresRightC, cm.RightCMeasurement, intermediatePropertiesHelper(cm.RightCMeasurement, Document.CompressionMeasurements.RightCMeasurement.ToString()));
            propertiesHelper(null, null, lblComprecaresRightC1, cm.RightC1Measurement, intermediatePropertiesHelper(cm.RightC1Measurement, Document.CompressionMeasurements.RightC1Measurement.ToString()));
            propertiesHelper(null, null, lblComprecaresRightG, cm.RightGMeasurement, intermediatePropertiesHelper(cm.RightGMeasurement, Document.CompressionMeasurements.RightGMeasurement.ToString()));
        }
        else
        {
            tblCompressionMeasurementsDetails.Visible = false;
        }
    }

    private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
    {
        if(tr != null)
            tr.Visible = field.Enabled;
        if (labelctrl != null && labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        if (datactrl is ITextControl && data.HasValue())
            ((ITextControl)datactrl).Text = data;
    }

    private string intermediatePropertiesHelper(WPSField field, string data)
    {
        return data.HasValue() ? data : field.DropDownDefault;
    }

}