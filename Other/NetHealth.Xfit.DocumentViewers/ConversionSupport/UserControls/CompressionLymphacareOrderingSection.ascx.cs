using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Text;
using static UserControls_CompressionLymphacareOrderingSection;

public partial class UserControls_CompressionLymphacareOrderingSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
    {

        if (CurrentFacility.Settings.UseCentimeters)
            MeasurementUnit = "(cm)";
        else
            MeasurementUnit = "(mm)";

        CompressionProductOrderingSection productOrdering = vendor.ProductOrdering;

        divLifetimeMessage.InnerText = "99 months = lifetime purchase";
        BuildMfgPreferenceForm(document);
        #region Pneumatic Pump Information

        propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);
        if (productOrdering.SegmentalNonGradient.Enabled)
            this.rblSegmentalNonGradient.Text = productOrdering.SegmentalNonGradient.Label;
        else
            this.divSegmentalNonGradient.Visible = false;
        if (productOrdering.SegmentalGradient.Enabled)
            this.rblSegmentalGradient.Text = productOrdering.SegmentalGradient.Label;
        else
            this.divSegmentalGradient.Visible = false;

        rblSegmentalNonGradient.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
        rblSegmentalGradient.Attributes["onclick"] = "ToggleHCPCS($(this), false);";

        rblSegmentalNonGradient.Attributes["onclick"] += "PumpInformation_Changed($(this));";
        rblSegmentalGradient.Attributes["onclick"] += "PumpInformation_Changed($(this));";

        if (document.Order.HCPCS.HasValue())
        {
            switch (document.Order.HCPCS)
            {
                case "Segmental Non-Gradient":
                    rblSegmentalNonGradient.Checked = true;
                    break;
                case "Gradient Segmental":
                    rblSegmentalGradient.Checked = true;
                    break;
            }
        }
        else
        {
            rblSegmentalNonGradient.Checked = true;
        }
        #endregion

        #region Pressure, Frequency, Duration, Quantity, etc

        propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
        propertiesHelper(trFrequency, lblFrequencyText, tbxFrequency, productOrdering.Frequency, document.Order.Frequency);
        propertiesHelper(trDuration, lblDurationText, tbxDuration, productOrdering.Duration, document.Order.Duration);
        lblDurationUnits.Text = productOrdering.DurationUnits.Label;
        propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, tbxLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);

        #endregion

        #region Additional Product Information

        propertiesHelper(tblSegmentalAppliances, lblSegmentalAppliancesText, null, productOrdering.SegmentalAppliances, null);
        chkLegs.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divLegs.ClientID + "'));";
        if (document.Order.LegsLeft || document.Order.LegsRight || document.Order.Bilateral)
        {
            chkLegs.Checked = true;
            divLegs.Style["display"] = "";
        }
        chkLegsLeft.Checked = document.Order.LegsLeft;
        chkLegsRight.Checked = document.Order.LegsRight;
        chkBilateral.Checked = document.Order.Bilateral;
        chkArms.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divArms.ClientID + "'));";
        if (document.Order.ArmsLeft || document.Order.ArmsRight || document.Order.Shoulder)
        {
            chkArms.Checked = true;
            divArms.Style["display"] = "";
        }
        chkArmsLeft.Checked = document.Order.ArmsLeft;
        chkArmsRight.Checked = document.Order.ArmsRight;
        chkShoulder.Checked = document.Order.Shoulder;
        #endregion
    }

    private void BuildMfgPreferenceForm(CompressionVendorOrderDocument document)
    {

        foreach(string mfgPreferenceValue in Enum.GetNames(typeof(MFGPreference)))
        {
            rbMFGPreference.Items.Add(mfgPreferenceValue);
        }

        if (document.Order.MFGPreference.HasValue())
        {
            if(document.Order.MFGPreferenceOther == true)
            {
                rbMFGPreference.SelectedValue = "Other";
                tbxOtherMFGPreference.Text = document.Order.MFGPreference;
                tbxOtherMFGPreference.Style["display"] = "";
            }
            else
            {
                rbMFGPreference.SelectedValue = document.Order.MFGPreference;
            }
        }
    }

    public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
    {
        SaveMfgPreferenceForm(document);

        #region Pneumatic Pump Information

        if (rblSegmentalNonGradient.Visible && rblSegmentalNonGradient.Checked)
        {
            document.Order.HCPCS = "Segmental Non-Gradient";
        }
        else if (rblSegmentalGradient.Visible && rblSegmentalGradient.Checked)
        {
            document.Order.HCPCS = "Gradient Segmental";
        }

        #endregion

        #region Pressure, Frequency, Duration, Quantity, etc

        document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
        document.Order.Frequency = tbxFrequency.Text;
        document.Order.Duration = tbxDuration.Text;
        document.Order.LengthOfNecessity = tbxLengthOfNecessity.Text;

        #endregion

        #region Addtional Product Information

        if (chkLegs.Checked)
        {
            document.Order.LegsLeft = chkLegsLeft.Checked;
            document.Order.LegsRight = chkLegsRight.Checked;
            document.Order.Bilateral = chkBilateral.Checked;
        }
        if (chkArms.Checked)
        {
            document.Order.ArmsLeft = chkArmsLeft.Checked;
            document.Order.ArmsRight = chkArmsRight.Checked;
            document.Order.Shoulder = chkShoulder.Checked;
        }

        #endregion

        return document;
    }

    private void SaveMfgPreferenceForm(CompressionVendorOrderDocument document)
    {
        if (rbMFGPreference.SelectedValue == "Other")
        {
            document.Order.MFGPreferenceOther = true;
            document.Order.MFGPreference = tbxOtherMFGPreference.Text;
        }
        else
        {
            document.Order.MFGPreferenceOther = false;
            document.Order.MFGPreference = rbMFGPreference.SelectedValue;
        }

    }

    private void propertiesHelper(HtmlContainerControl container, WebControl labelctrl, WebControl datactrl, CompressionField field, string data, bool datactrlEnabled = true, CustomValidator customvalctrl = null, Label lblwarning = null)
    {
        if (field.Enabled)
            container.Visible = true;
        else
        {
            container.Visible = false;
            return;
        }

        if (labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        else if (labelctrl is CheckBox && field.Label.HasValue())
            ((CheckBox)labelctrl).Text = field.Label;
        if (datactrl is NetHealth.WoundExpert.Controls.DropDownList)
        {
            var ddlctrl = ((NetHealth.WoundExpert.Controls.DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is DropDownList)
        {
            var ddlctrl = ((DropDownList)datactrl);
            if (field.DefaultValue == string.Empty)
            {
                ddlctrl.Items.Insert(0, new ListItem("", ""));
            }
            foreach (string s in field.DropDownValues)
            {
                ddlctrl.Items.Add(new ListItem(s, s));
            }
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                ddlctrl.SelectedIndex = ddlctrl.Items.IndexOf(ddlctrl.Items.FindByValue(defaultValue));
            }
            catch
            {
                // do nothing
            }
        }
        else if (datactrl is RadioButtonList)
        {
            var rbctrl = (RadioButtonList)datactrl;
            if (field.DefaultValue == string.Empty)
            { // do nothing
            }
            int i = 0;
            foreach (string s in field.DropDownValues)
                rbctrl.Items.Add(new ListItem(s, i++.ToString()));
            var defaultValue = data != "" ? data : field.DefaultValue;
            try
            {
                rbctrl.SelectedIndex = rbctrl.Items.IndexOf(rbctrl.Items.FindByText(defaultValue));
            }
            catch
            {  //do nothing 
            }
        }
        else if (datactrl is ITextControl)
        {
            if (data.HasValue())
                ((ITextControl)datactrl).Text = data;
            else if (field.DefaultValue.HasValue())
                ((ITextControl)datactrl).Text = field.DefaultValue;
        }

        if (datactrl != null)
        {
            datactrl.Attributes.Add("validate", field.Status.ToString());
            datactrl.Attributes.Add("statusmessage", field.StatusMessage);

            switch (field.Status)
            {
                case CompressionStatus.Required:
                    datactrl.Style["background-color"] = "rgb(255, 153, 153)";
                    break;
                case CompressionStatus.Recommended:
                    datactrl.Style["background-color"] = "rgb(255, 204, 153)";
                    break;
            }

            datactrl.Enabled = datactrlEnabled;
        }

        if (customvalctrl != null && field.CustomValidator.ClientValidationFunction.HasValue())
        {
            customvalctrl.ClientValidationFunction = field.CustomValidator.ClientValidationFunction;
            customvalctrl.ErrorMessage = field.CustomValidator.ErrorMessage;
            customvalctrl.ValidateEmptyText = field.CustomValidator.ValidateEmptyText;
        }

        if (lblwarning != null && field.WarningMessage.HasValue())
        {
            lblwarning.Style["display"] = "none";
            lblwarning.Text = field.WarningMessage;
            datactrl.Attributes.Add("warningMsg", lblwarning.ClientID);
            warningItems = warningItems.Append("'" + lblwarning.ClientID + "',");
        }
    }
    public enum MFGPreference
    {
        BioCompression,
        MediUSA,
        Other
    }

}
