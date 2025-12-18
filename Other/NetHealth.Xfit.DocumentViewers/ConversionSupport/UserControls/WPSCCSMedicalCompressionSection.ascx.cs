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


public partial class UserControls_WPSCCSMedicalCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    protected string CompressionMeasurementUnit = "";
    private LowerExtremityDocument lowerExtremity;


    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        if (CurrentFacility.Settings.UseCentimeters)
            document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
        else
            document.CompressionMeasurements.CompressionMeasurementUnit = "(mm)";

        document.CompressionWrap.None = true;
        hdnCompressionMeasurementUnit.Value = document.CompressionMeasurements.CompressionMeasurementUnit;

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

        rbMedivenDualLayerStockingSystem.Text = vendor.Compression.CompressionWrap.MedivenDualLayerStockingSystem.Label;
        rbMedivenDualLayerStockingSystem.Checked = document.CompressionWrap.MedivenDualLayerStockingSystem;
        rbMedivenDualLayerStockingSystem.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbMedivenPlus.Text = vendor.Compression.CompressionWrap.MedivenPlus.Label;
        rbMedivenPlus.Checked = document.CompressionWrap.MedivenPlus;
        rbMedivenPlus.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbCircaidJuxtaLite.Text = vendor.Compression.CompressionWrap.CircAidJuxtaLite.Label;
        rbCircaidJuxtaLite.Checked = document.CompressionWrap.CircAidJuxtaLite;
        rbCircaidJuxtaLite.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbCaralon.Text = vendor.Compression.CompressionWrap.Caralon.Label;
        rbCaralon.Checked = document.CompressionWrap.Caralon;
        rbCaralon.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbNone.Text = vendor.Compression.CompressionWrap.None.Label;
        rbNone.Checked = document.CompressionWrap.None;
        rbNone.Attributes["onclick"] = "ToggleCompressionWrap($(this));";

        rbOther.Text = vendor.Compression.CompressionWrap.Other.Label;
        rbOther.Checked = document.CompressionWrap.Other;
        rbOther.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleOtherBrandTypes();";

        chkMaySubstitute.Text = vendor.Compression.CompressionWrap.MaySubstitute.Label;
        chkMaySubstitute.Checked = document.CompressionWrap.MaySubstitute;
        if(rbOther.Checked)
        {
            tblOtherBrandType.Style["display"] = "";
            tbxOtherBrandText.Text = document.CompressionWrap.OtherBrand;
            tbxOtherTypeText.Text = document.CompressionWrap.OtherType;
        }
        else
        {
            tblOtherBrandType.Style["display"] = "none";
        }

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

        propertiesHelper(trOtherBrand, lblOtherBrandText, tbxOtherBrandText, cw.OtherBrand, document.CompressionWrap.OtherBrand);
        propertiesHelper(trOtherType, lblOtherTypeText, tbxOtherTypeText, cw.OtherType, document.CompressionWrap.OtherType);


        propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
        propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
        propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);
        propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);
        ddlCompressionMmHg.Attributes["onchange"] = "ToggleCompressionMmHgOtherText()";

        if (document.CompressionMeasurements.CompressionMmHg != "Other")
            txtCompressionMmHgOtherText.Style["display"] = "none";
        else
            txtCompressionMmHgOtherText.Text = document.CompressionMeasurements.CompressionMmHgOtherText;

    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        if (!String.IsNullOrEmpty(hdnCompressionMeasurementUnit.Value))
            document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;

        bool showMeasurements = false;
        document.CompressionWrap.MedivenDualLayerStockingSystem = rbMedivenDualLayerStockingSystem.Checked;
        document.CompressionWrap.MedivenPlus = rbMedivenPlus.Checked;
        document.CompressionWrap.CircAidJuxtaLite = rbCircaidJuxtaLite.Checked;
        document.CompressionWrap.Caralon = rbCaralon.Checked;
        document.CompressionWrap.None = rbNone.Checked;
        document.CompressionWrap.Other = rbOther.Checked;
        if(rbOther.Checked)
        {
            document.CompressionWrap.OtherBrand = tbxOtherBrandText.Text.Trim();
            document.CompressionWrap.OtherType = tbxOtherTypeText.Text.Trim();
            document.CompressionWrap.MaySubstitute = chkMaySubstitute.Checked;
        }

        if (!document.CompressionWrap.None)
            showMeasurements = true;

        if (showMeasurements)
        {
            document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

            document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
            document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
            document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
            document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
            document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;
            if (ddlCompressionMmHg.SelectedValue == "Other")
                document.CompressionMeasurements.CompressionMmHgOtherText = txtCompressionMmHgOtherText.Text;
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