using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Text;

public partial class UserControls_WPSAHWCSCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    protected string CompressionMeasurementUnit = "";

    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        if (CurrentFacility.Settings.UseCentimeters)
            document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
        else
            document.CompressionMeasurements.CompressionMeasurementUnit = "(mm)";
        hdnCompressionMeasurementUnit.Value = document.CompressionMeasurements.CompressionMeasurementUnit;

        return document;
    }

    public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {

        if (!document.Properties.DocumentID.HasValue)
            PrePopulateDocument(vendor, document);

        cgCompressionMeasurements.Title = vendor.Compression.Section.Label;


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

        cgCompressionMeasurements.Title = vendor.Compression.Section.Label;
        WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

        //tblCompressionMeasurements.Visible = cm.CompressionMeasurementsSection.Enabled;
        tblCompressionMeasurements.Visible = true;

        tdCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

        propertiesHelper(trCompressionOrder, lblCompressionOrder, ddlCompressionOrder, cm.CompressionOrder, document.CompressionMeasurements.CompressionOrder);
        propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);
        ddlCompressionMmHg.Attributes["onchange"] = "ToggleCompressionMmHgOtherText()";

        string rightAnkleMeasurement = "";
        string rightCalfMeasurement = "";
        string rightLengthOfHeelToKnee = "";

        rightAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurement, tbxRightAnkleMeasurement, cm.RightAnkleMeasurement, rightAnkleMeasurement);
        propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurement, tbxRightCalfMeasurement, cm.RightCalfMeasurement, rightCalfMeasurement);
        propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKnee, tbxRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, rightLengthOfHeelToKnee);

        tdCompressionMeasurementsLeftSection.Visible = cm.CompressionMeasurementLeftLegSection.Enabled;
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

        if (document.CompressionMeasurements.CompressionMmHg != "Other")
            txtCompressionMmHgOtherText.Style["display"] = "none";
        else
            txtCompressionMmHgOtherText.Text = document.CompressionMeasurements.CompressionMmHgOtherText;

        LoadRadioButtons(vendor);
        SetRadioButtonListItem(rblAboveBelow, vendor.Compression.CompressionMeasurements.StyleAbove.Label, document.CompressionMeasurements.StyleAbove);
        SetRadioButtonListItem(rblAboveBelow, vendor.Compression.CompressionMeasurements.StyleBelow.Label, document.CompressionMeasurements.StyleBelow);
        SetRadioButtonListItem(rblAnkeCalf, vendor.Compression.CompressionMeasurements.StyleAnkle.Label, document.CompressionMeasurements.StyleAnkle);
        SetRadioButtonListItem(rblAnkeCalf, vendor.Compression.CompressionMeasurements.StyleCalf.Label, document.CompressionMeasurements.StyleCalf);
        SetRadioButtonListItem(rblOpenClosed, vendor.Compression.CompressionMeasurements.StyleOpen.Label, document.CompressionMeasurements.StyleOpen);
        SetRadioButtonListItem(rblOpenClosed, vendor.Compression.CompressionMeasurements.StyleClosed.Label, document.CompressionMeasurements.StyleClosed);

        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandJuxtaLite.Label, document.CompressionMeasurements.BrandJuxtaLite);
        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandMedi.Label, document.CompressionMeasurements.BrandMedi);
        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandSigvaris.Label, document.CompressionMeasurements.BrandSigvaris);
        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandJobst.Label, document.CompressionMeasurements.BrandJobst);
        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandCarolon.Label, document.CompressionMeasurements.BrandCarolon);
        SetRadioButtonListItem(rbBrand, vendor.Compression.CompressionMeasurements.BrandCompreFlexLite.Label, document.CompressionMeasurements.BrandCompreFlexLite);
    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        if (hdnCompressionMeasurementUnit.Value.HasValue())
        {
            document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;
        }
        document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;
        document.CompressionMeasurements.CompressionOrder = ddlCompressionOrder.SelectedValue;
        if (document.CompressionMeasurements.CompressionOrder == "Yes")
        {
            document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;
            document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
            document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
            document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
            document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
            document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);

            if (ddlCompressionMmHg.SelectedValue == "Other")
                document.CompressionMeasurements.CompressionMmHgOtherText = txtCompressionMmHgOtherText.Text;

            if (IsRadioButtonChecked(rblAboveBelow, vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label))
            {
                document.CompressionMeasurements.StyleAbove = true;
            }
            else if (IsRadioButtonChecked(rblAboveBelow, vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label))
            {
                document.CompressionMeasurements.StyleBelow = true;
            }

            if (IsRadioButtonChecked(rblAnkeCalf, vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label))
            {
                document.CompressionMeasurements.StyleAnkle = true;
            }
            else if (IsRadioButtonChecked(rblAnkeCalf, vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label))
            {
                document.CompressionMeasurements.StyleCalf = true;
            }

            if (IsRadioButtonChecked(rblOpenClosed, vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label))
            {
                document.CompressionMeasurements.StyleOpen = true;
            }
            else if (IsRadioButtonChecked(rblOpenClosed, vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label))
            {
                document.CompressionMeasurements.StyleClosed = true;
            }

            //Brand
            if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandJuxtaLite.Label))
            {
                document.CompressionMeasurements.BrandJuxtaLite = true;
            }
            else if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandMedi.Label))
            {
                document.CompressionMeasurements.BrandMedi = true;
            }
            else if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandSigvaris.Label))
            {
                document.CompressionMeasurements.BrandSigvaris = true;
            }
            else if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandJobst.Label))
            {
                document.CompressionMeasurements.BrandJobst = true;
            }
            else if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandCarolon.Label))
            {
                document.CompressionMeasurements.BrandCarolon = true;
            }
            else if (IsRadioButtonChecked(rbBrand, vendorProperties.Compression.CompressionMeasurements.BrandCompreFlexLite.Label))
            {
                document.CompressionMeasurements.BrandCompreFlexLite = true;
            }
        }
        return document;
    }

#region Helper Methods

private bool IsRadioButtonChecked(RadioButtonList control, string textToFind)
{
    bool rbChecked = false;
    if (control != null)
    {
        var listItem = control.Items.FindByText(textToFind);
        if (listItem != null && listItem.Selected)
        {
            rbChecked = true;
        }
    }
    return rbChecked;
}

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

    private void SetRadioButtonListItem(RadioButtonList control, string itemToFind, bool isSelected)
    {
        if (control != null)
        {
            var listItem = control.Items.FindByText(itemToFind);
            if (listItem != null)
            {
                listItem.Selected = isSelected;
            }
        }
    }

    private void LoadRadioButtons(WPSMasterEditorProperties vendorProperties)
    {
        rblAboveBelow.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label, vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label));
        rblAboveBelow.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label, vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label));
        rblAnkeCalf.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label, vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label));
        rblAnkeCalf.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label, vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label));
        rblOpenClosed.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label, vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label));
        rblOpenClosed.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label, vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label));

        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandJuxtaLite.Label, vendorProperties.Compression.CompressionMeasurements.BrandJuxtaLite.Label));
        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandMedi.Label, vendorProperties.Compression.CompressionMeasurements.BrandMedi.Label));
        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandCarolon.Label, vendorProperties.Compression.CompressionMeasurements.BrandCarolon.Label));
        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandJobst.Label, vendorProperties.Compression.CompressionMeasurements.BrandJobst.Label));
        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandSigvaris.Label, vendorProperties.Compression.CompressionMeasurements.BrandSigvaris.Label));
        rbBrand.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.BrandCompreFlexLite.Label, vendorProperties.Compression.CompressionMeasurements.BrandCompreFlexLite.Label));
    }

    #endregion
}