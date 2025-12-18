using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Settings;
using System.Text;
using NetHealth.WoundExpert.Collections;

public partial class UserControls_WPSMediMartCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    private LowerExtremityDocument lowerExtremity;

    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        lowerExtremity = DocumentLibrary.Find<LowerExtremityDocument>(document.Properties.Patient.ID.Value, ApplicationContext.AdmissionDate.Value, ApplicationContext.VisitDate.Value);

        if (lowerExtremity != null)
        {
            document.CompressionMeasurements.UseCentimeters = lowerExtremity.UseCentimeters;

            document.CompressionMeasurements.RightAnkleMeasurement = lowerExtremity.RightAnkleMeasurement;
            document.CompressionMeasurements.LeftAnkleMeasurement = lowerExtremity.LeftAnkleMeasurement;
            document.CompressionMeasurements.RightCalfMeasurement = lowerExtremity.RightCalfMeasurement;
            document.CompressionMeasurements.LeftCalfMeasurement = lowerExtremity.LeftCalfMeasurement;
        }
        return document;
    }

    public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        if (!document.Properties.DocumentID.HasValue)
            PrePopulateDocument(vendor, document);

        MeasurementUnit = GetMeasurementUnit(CurrentFacility.Settings);

        cgCompressionMeasurements.Title = vendor.Compression.Section.Label;

        WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

        trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

        lblIncludeCompressionOrder.Text = cm.IsOrderForCompressionGarment.Label;
        propertiesHelper(trCompressionMeasurementsUnitOfMeasureSection, lblIncludeCompressionOrder, ddlIncludeCompressionOrder, cm.IsOrderForCompressionGarment, intermediatePropertiesHelper(cm.IsOrderForCompressionGarment, YesNo(document.CompressionMeasurements.IsOrderForCompressionGarment)));
        if (document.CompressionMeasurements.IsOrderForCompressionGarment.HasValue)
        {
            ddlIncludeCompressionOrder.SelectedValue = document.CompressionMeasurements.IsOrderForCompressionGarment.Value.ToString();
        }
        else
        {
            switch (cm.IsOrderForCompressionGarment.DropDownDefault)
            {
                case "Yes":
                    ddlIncludeCompressionOrder.SelectedValue = "1";
                    break;
                case "No":
                    ddlIncludeCompressionOrder.SelectedValue = "0";
                    break;
                default:
                    ddlIncludeCompressionOrder.SelectedValue = "";
                    break;
            }
        }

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

        propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);

        if (!document.CompressionMeasurements.IsOrderForCompressionGarment.HasValue || YesNo(document.CompressionMeasurements.IsOrderForCompressionGarment) == "No")
        {
            tblCompressionMeasurements.Attributes["style"] = "display: none";
        }

        cbIsCustomGarmentCompression.Checked = document.CompressionMeasurements.IsCustomGarmentCompression;
        lblCustomGarmentNotification.Text = cm.CustomGarmentNotification.Label;
        propertiesHelper(trIsCustomGarmentCompression, lblIsCustomGarmentCompression, cbIsCustomGarmentCompression, cm.IsCustomGarmentCompression, document.CompressionMeasurements.IsCustomGarmentCompression.ToString());
    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;
        document.CompressionMeasurements.CompressionMeasurementUnit = GetMeasurementUnit(CurrentFacility.Settings);

        

        document.CompressionMeasurements.IsOrderForCompressionGarment = Formatting.ToNullableInt(ddlIncludeCompressionOrder.SelectedValue);

        if (YesNo(document.CompressionMeasurements.IsOrderForCompressionGarment) == "Yes")
        {
            document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
            document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
            document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
            document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
            document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
            document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;
            document.CompressionMeasurements.IsCustomGarmentCompression = cbIsCustomGarmentCompression.Checked;
        }
        return document;
    }

    #region Helper Methods

    private string GetMeasurementUnit(FacilitySettingsContainer settings)
    {
        return settings.UseCentimeters ? "(cm)" : "(mm)";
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
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is ITextControl && data.HasValue())
            ((ITextControl)datactrl).Text = data;
        else if (datactrl is ICheckBoxControl && data.HasValue())
            ((ICheckBoxControl)datactrl).Checked = (data.ToLower() == "true" ? true : false);

        datactrl.Attributes.Add("validate", field.Status.ToString());
        datactrl.Attributes.Add("statusmessage", field.Label + ": " + field.StatusMessage);
    }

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