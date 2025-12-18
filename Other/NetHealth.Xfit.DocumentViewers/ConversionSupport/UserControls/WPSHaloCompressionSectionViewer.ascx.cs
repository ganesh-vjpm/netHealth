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

public partial class UserControls_WPSHaloCompressionSectionViewer : NetHealthUserControl
{
    protected string CompressionMeasurementUnit = "";

    public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
    {
        CompressionMeasurementUnit = Document.CompressionMeasurements.CompressionMeasurementUnit;

        // Compression Measurements
        WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;

        lblCompressionDetailsText.Text = "Compression Measurements Details";

        lblIsOrderForCompressionGarment.Text = vendorProperties.Compression.CompressionMeasurements.IsOrderForCompressionGarment.Label + ": " + GetSelectedText(Document.CompressionMeasurements.IsOrderForCompressionGarment);

        lblBrandJuxtaLiteText.Text = vendorProperties.Compression.CompressionWrap.JuxtaLite.Label;
        SetImageURL(imgBrandJuxtaLite, Document.CompressionWrap.JuxtaLite);
        lblFarrowMed.Text = vendorProperties.Compression.CompressionWrap.FarrowMed.Label;
        SetImageURL(imgFarrowMed, Document.CompressionWrap.FarrowMed);
        lblMedivenDualLayerWrap.Text = vendorProperties.Compression.CompressionWrap.MedivenDualLayerStockingSystem.Label;
        SetImageURL(imgMedivenDualLayerWrap, Document.CompressionWrap.MedivenDualLayerStockingSystem);
        lblJobstUlcerCare.Text = vendorProperties.Compression.CompressionWrap.JobstUlcerCare.Label;
        SetImageURL(imgJobstUlcerCare, Document.CompressionWrap.JobstUlcerCare);
        lblReadyWrap.Text = vendorProperties.Compression.CompressionWrap.ReadyWrap.Label;
        SetImageURL(imgReadyWrap, Document.CompressionWrap.ReadyWrap);

        lblOther.Text = vendorProperties.Compression.CompressionWrap.Other.Label;
        SetImageURL(imgOther, Document.CompressionWrap.Other);
        if (Document.CompressionWrap.Other)
        {
            lblOtherText.Visible = true;
            lblOtherText.Text = Document.CompressionWrap.OtherText.HasValue() ? " - " + Document.CompressionWrap.OtherText : "";
        }
        
        if (GetSelectedText(Document.CompressionMeasurements.IsOrderForCompressionGarment) == "Yes")
        {

            divWPSCompressionMeasurementsDetails.Visible = true;
            propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
            propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
            propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

            propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
            propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
            propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());
            propertiesHelper(trCompressionmmHg, lblCompressionmmHgText, lblCompressionmmHg, cm.CompressionMmHg, Document.CompressionMeasurements.CompressionMmHg);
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

    private void ToggleSubSectionForProduct(HtmlTableRow subRow, bool productChecked, Label label, int? data)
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