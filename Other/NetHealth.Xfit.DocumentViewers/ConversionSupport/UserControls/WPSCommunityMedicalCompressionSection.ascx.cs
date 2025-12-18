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


public partial class UserControls_WPSCommunityMedicalCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    protected string CompressionMeasurementUnit = "";
    private LowerExtremityDocument lowerExtremity;


    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
        hdnCompressionMeasurementUnit.Value = document.CompressionMeasurements.CompressionMeasurementUnit;

        document.CompressionWrap.None = true;
        return document;
    }

    public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        if (!document.Properties.DocumentID.HasValue)
            PrePopulateDocument(vendor, document);

        if (CurrentFacility.Settings.UseCentimeters)
        {
            CompressionMeasurementUnit = "(cm)";
            hdnCompressionMeasurementUnit.Value = CompressionMeasurementUnit;
        }
        else
        {
            CompressionMeasurementUnit = "(mm)";
            hdnCompressionMeasurementUnit.Value = CompressionMeasurementUnit;
        }

        WPSCompressionWrapSection cw = vendor.Compression.CompressionWrap;

        cgCompressionMeasurements.Title = vendor.Compression.Section.Label;

        rbJobst.Text = vendor.Compression.CompressionWrap.Jobst.Label;
        rbJobst.Checked = document.CompressionWrap.Jobst;
        rbJobst.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbSigvaris.Text = vendor.Compression.CompressionWrap.Sigvaris.Label;
        rbSigvaris.Checked = document.CompressionWrap.Sigvaris;
        rbSigvaris.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbJuxtalite.Text = vendor.Compression.CompressionWrap.JuxtaLite.Label;
        rbJuxtalite.Checked = document.CompressionWrap.JuxtaLite;
        rbJuxtalite.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbSolaris.Text = vendor.Compression.CompressionWrap.Solaris.Label;
        rbSolaris.Checked = document.CompressionWrap.Solaris;
        rbSolaris.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbUlcercare.Text = vendor.Compression.CompressionWrap.Ulcercare.Label;
        rbUlcercare.Checked = document.CompressionWrap.Ulcercare;
        rbUlcercare.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbDrComfort.Text = vendor.Compression.CompressionWrap.DrComfort.Label;
        rbDrComfort.Checked = document.CompressionWrap.DrComfort;
        rbDrComfort.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbJuzo.Text = vendor.Compression.CompressionWrap.Juzo.Label;
        rbJuzo.Checked = document.CompressionWrap.Juzo;
        rbJuzo.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbNone.Text = vendor.Compression.CompressionWrap.None.Label;
        rbNone.Checked = document.CompressionWrap.None;
        rbNone.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        if (rbNone.Checked)
            tblCompressionMeasurements.Style["display"] = "none";

        WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

        tdCompressionMeasurementsLeft.Style["padding-left"] = "75px;";

        trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

        string rightAnkleMeasurement = "";
        string rightCalfMeasurement = "";
        string rightLengthOfHeelToKnee = "";


        rightAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurement, tbxRightAnkleMeasurement, cm.RightAnkleMeasurement, rightAnkleMeasurement);
        propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurement, tbxRightCalfMeasurement, cm.RightCalfMeasurement, rightCalfMeasurement);
        propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKnee, tbxRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, rightLengthOfHeelToKnee);

        trCompressionMeasurementsLeftLegSection.Visible = cm.CompressionMeasurementLeftLegSection.Enabled;
        lblCompressionMeasurementsLeftLegSection.Text = cm.CompressionMeasurementLeftLegSection.Label;

        string leftAnkleMeasurement = "";
        string leftCalfMeasurement = "";
        string leftLengthOfHeelToKnee = "";


        leftAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        leftCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        leftLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
        propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
        propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);
    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        if (hdnCompressionMeasurementUnit.Value.HasValue())
            document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;

        document.CompressionWrap.Jobst = rbJobst.Checked;
        document.CompressionWrap.Sigvaris = rbSigvaris.Checked;
        document.CompressionWrap.JuxtaLite = rbJuxtalite.Checked;
        document.CompressionWrap.Solaris = rbSolaris.Checked;
        document.CompressionWrap.Ulcercare = rbUlcercare.Checked;
        document.CompressionWrap.DrComfort = rbDrComfort.Checked;
        document.CompressionWrap.Juzo = rbJuzo.Checked;
        document.CompressionWrap.None = rbNone.Checked;

        document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

        if (!document.CompressionWrap.None)
        {
            document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
            document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
            document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
            document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
            document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
        }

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
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DropDownDefault;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is ITextControl && data.HasValue())
            ((ITextControl)datactrl).Text = data;

        datactrl.Attributes.Add("validate", field.Status.ToString());
        datactrl.Attributes.Add("statusmessage", field.Label + ": " + field.StatusMessage);
    }

    #endregion
}