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


public partial class UserControls_WPSCommunityMedicalCompressionSectionViewer : NetHealthUserControl
{
    private string checkbox_checked = "~/images/checkbox_checked.gif";
    protected string CompressionMeasurementUnit = "";

    public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
    {
        CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

        bool showMeasurements = true;
        // Compression Wrap
        WPSCompressionWrapSection cw = vendorProperties.Compression.CompressionWrap;
        lblJobst.Text = cw.Jobst.Label;
        lblSigvaris.Text = cw.Sigvaris.Label;
        lblJuxtalite.Text = cw.JuxtaLite.Label;
        lblSolaris.Text = cw.Solaris.Label;
        lblUlcercare.Text = cw.Ulcercare.Label;
        lblDrComfort.Text = cw.DrComfort.Label;
        lblJuzo.Text = cw.Juzo.Label;
        lblNone.Text = cw.None.Label;

        if (Document.CompressionWrap.None)
        {
            imgNone.ImageUrl = checkbox_checked;
            divWPSCompressionMeasurementsDetails.Visible = false;
        }
        else if (Document.CompressionWrap.Jobst)
        {
            imgJobst.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.Sigvaris)
        {
            imgSigvaris.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.JuxtaLite)
        {
            imgJuxtalite.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.Solaris)
        {
            imgSolaris.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.Ulcercare)
        {
            imgUlcercare.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.DrComfort)
        {
            imgDrComfort.ImageUrl = checkbox_checked;
        }
        else if (Document.CompressionWrap.Juzo)
        {
            imgJuzo.ImageUrl = checkbox_checked;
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