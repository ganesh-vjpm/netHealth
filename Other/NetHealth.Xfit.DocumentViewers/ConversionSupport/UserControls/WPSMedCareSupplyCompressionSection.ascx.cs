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
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System.Text;
using NetHealth.WoundExpert.Collections;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.TransferObjects;

public partial class UserControls_WPSMedCareSupplyCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    protected string CompressionMeasurementUnit = "";

    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
        hdnCompressionMeasurementUnit.Value = document.CompressionMeasurements.CompressionMeasurementUnit;
        return document;
    }

    public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        if (!document.Properties.DocumentID.HasValue)
            PrePopulateDocument(vendor, document);

        CompressionMeasurementUnit = "(cm)";

        cgCompressionMeasurements.Title = vendor.Compression.Section.Label;

        WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

        propertiesHelper(trIsOrderForCompressionGarment, lblIsOrderForCompressionGarment, ddlIsOrderForCompressionGarment, cm.IsOrderForCompressionGarment, intermediatePropertiesHelper(cm.IsOrderForCompressionGarment, YesNo(document.CompressionMeasurements.IsOrderForCompressionGarment)));

        trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

        string rightAnkleMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightAnkleMeasurement);
        string rightCalfMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightCalfMeasurement);
        string rightLengthOfHeelToKnee = Formatting.NullableFloatToString(document.CompressionMeasurements.RightLengthOfHeelToKnee);

        propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurement, tbxRightAnkleMeasurement, cm.RightAnkleMeasurement, rightAnkleMeasurement);
        propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurement, tbxRightCalfMeasurement, cm.RightCalfMeasurement, rightCalfMeasurement);
        propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKnee, tbxRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, rightLengthOfHeelToKnee);

        trCompressionMeasurementsLeftLegSection.Visible = cm.CompressionMeasurementLeftLegSection.Enabled;
        lblCompressionMeasurementsLeftLegSection.Text = cm.CompressionMeasurementLeftLegSection.Label;

        string leftAnkleMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftAnkleMeasurement);
        string leftCalfMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftCalfMeasurement);
        string leftLengthOfHeelToKnee = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftLengthOfHeelToKnee);

        propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
        propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
        propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);
        propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);

    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        if (!String.IsNullOrEmpty(hdnCompressionMeasurementUnit.Value))
            document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;

        document.CompressionMeasurements.IsOrderForCompressionGarment = Formatting.ToNullableInt(ddlIsOrderForCompressionGarment.SelectedValue);
        document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

        document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
        document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
        document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
        document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
        document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
        document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
        document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;

        return document;
    }

    #region Helper Methods

    private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
    {
        tr.Visible = field.Enabled;
        if (labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        else if (labelctrl is RadioButton && field.Label.HasValue())
            ((RadioButton)labelctrl).Text = field.Label;
        else if (labelctrl is System.Web.UI.WebControls.CheckBox && field.Label.HasValue())
            ((System.Web.UI.WebControls.CheckBox)labelctrl).Text = field.Label;

        if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
        {
            var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
            if (field.DropDownDefault == string.Empty)
            {
                ddlctrl.Items.Add(new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                if (s.ToLower() == "yes")
                    ddlctrl.Items.Add(new ListItem(s, "1"));
                else if (s.ToLower() == "no")
                    ddlctrl.Items.Add(new ListItem(s, "0"));
                else
                    ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DropDownDefault;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByText(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is System.Web.UI.WebControls.DropDownList)
        {
            var ddlctrl = ((System.Web.UI.WebControls.DropDownList)datactrl);
            if (field.DropDownDefault == string.Empty)
            {
                ddlctrl.Items.Add(new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DropDownDefault;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByText(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is ITextControl && data.HasValue())
            ((ITextControl)datactrl).Text = data;

        datactrl.Attributes.Add("validate", field.Status.ToString());
        datactrl.Attributes.Add("statusmessage", field.StatusMessage);

        switch (field.Status)
        {
            case WPSStatus.HardRequired:
            case WPSStatus.SoftRequired:
                datactrl.Style["background-color"] = "rgb(255, 153, 153)";
                break;
            case WPSStatus.Recommended:
                datactrl.Style["background-color"] = "rgb(255, 204, 153)";
                break;
        }
    }

    private string intermediatePropertiesHelper(WPSField field, string data)
    {
        return data.HasValue() ? data : field.DropDownDefault;
    }

    private string YesNo(int? x)
    {
        if (x == null) return string.Empty;
        return (x == 1) ? "Yes" : "No";
    }

    #endregion
}