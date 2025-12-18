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


public partial class UserControls_WPSMedlineCompressionSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";
    protected string CompressionMeasurementUnit = "";
    private LowerExtremityDocument lowerExtremity;


    private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
    {
        document.CompressionWrap.None = true;
        document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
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

        rbOther.Text = vendor.Compression.CompressionWrap.Other.Label;
        rbOther.Checked = document.CompressionWrap.Other;
        rbComprecares.Text = vendor.Compression.CompressionWrap.Comprecares.Label;
        rbComprecares.Checked = document.CompressionWrap.Comprecares;

        ddlContainsCompression.SelectedValue = document.CompressionWrap.None ? "No" : "Yes";
        if (document.CompressionWrap.None)
            compressionDetails.Style["display"] = "none";

        if(!rbOther.Checked && !rbComprecares.Checked)
        {
            rbOther.Checked = true;
        }

        if (rbOther.Checked)
            tblCompressionMeasurementsComprecares.Style["display"] = "none";
        else
            tblCompressionMeasurementsOther.Style["display"] = "none";

        WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

        tdCompressionMeasurementsLeft.Style["padding-left"] = "75px;";

        trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
        lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;
        lblComprecaresRight.Text = cm.CompressionMeasurementRightLegSection.Label;

        string rightAnkleMeasurement = "";
        string rightCalfMeasurement = "";
        string rightLengthOfHeelToKnee = "";


        rightAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        rightLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.RightLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);

        propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurement, tbxRightAnkleMeasurement, cm.RightAnkleMeasurement, rightAnkleMeasurement);
        propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurement, tbxRightCalfMeasurement, cm.RightCalfMeasurement, rightCalfMeasurement);
        propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKnee, tbxRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, rightLengthOfHeelToKnee);

        trCompressionMeasurementsLeftLegSection.Visible = cm.CompressionMeasurementLeftLegSection.Enabled;
        lblCompressionMeasurementsLeftLegSection.Text = cm.CompressionMeasurementLeftLegSection.Label;
        lblComprecaresLeft.Text = cm.CompressionMeasurementLeftLegSection.Label;

        string leftAnkleMeasurement = "";
        string leftCalfMeasurement = "";
        string leftLengthOfHeelToKnee = "";


        leftAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        leftCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        leftLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
        propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
        propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);

        propertiesHelper(null, lblComprecaresLeftA, txtComprecaresLeftA, cm.LeftAMeasurement, document.CompressionMeasurements.LeftAMeasurement.ToString());
        propertiesHelper(null, lblComprecaresLeftB, txtComprecaresLeftB, cm.LeftBMeasurement, document.CompressionMeasurements.LeftBMeasurement.ToString());
        propertiesHelper(null, lblComprecaresLeftC, txtComprecaresLeftC, cm.LeftCMeasurement, document.CompressionMeasurements.LeftCMeasurement.ToString());
        propertiesHelper(null, lblComprecaresLeftC1, txtComprecaresLeftC1, cm.LeftC1Measurement, document.CompressionMeasurements.LeftC1Measurement.ToString());
        propertiesHelper(null, lblComprecaresLeftG, txtComprecaresLeftG, cm.LeftGMeasurement, document.CompressionMeasurements.LeftGMeasurement.ToString());
        propertiesHelper(null, lblComprecaresRightA, txtComprecaresRightA, cm.RightAMeasurement, document.CompressionMeasurements.RightAMeasurement.ToString());
        propertiesHelper(null, lblComprecaresRightB, txtComprecaresRightB, cm.RightBMeasurement, document.CompressionMeasurements.RightBMeasurement.ToString());
        propertiesHelper(null, lblComprecaresRightC, txtComprecaresRightC, cm.RightCMeasurement, document.CompressionMeasurements.RightCMeasurement.ToString());
        propertiesHelper(null, lblComprecaresRightC1, txtComprecaresRightC1, cm.RightC1Measurement, document.CompressionMeasurements.RightC1Measurement.ToString());
        propertiesHelper(null, lblComprecaresRightG, txtComprecaresRightG, cm.RightGMeasurement, document.CompressionMeasurements.RightGMeasurement.ToString());

        LoadRadioButtons(vendor);

        SetRadioButtonListItem(rblAboveBelow, vendor.Compression.CompressionMeasurements.StyleAbove.Label, document.CompressionMeasurements.StyleAbove);
        SetRadioButtonListItem(rblAboveBelow, vendor.Compression.CompressionMeasurements.StyleBelow.Label, document.CompressionMeasurements.StyleBelow);
        SetRadioButtonListItem(rblAnkeCalf, vendor.Compression.CompressionMeasurements.StyleAnkle.Label, document.CompressionMeasurements.StyleAnkle);
        SetRadioButtonListItem(rblAnkeCalf, vendor.Compression.CompressionMeasurements.StyleCalf.Label, document.CompressionMeasurements.StyleCalf);
        SetRadioButtonListItem(rblOpenClosed, vendor.Compression.CompressionMeasurements.StyleOpen.Label, document.CompressionMeasurements.StyleOpen);
        SetRadioButtonListItem(rblOpenClosed, vendor.Compression.CompressionMeasurements.StyleClosed.Label, document.CompressionMeasurements.StyleClosed);

    }

    public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
    {
        if (hdnCompressionMeasurementUnit.Value.HasValue())
            document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;
        if (ddlContainsCompression.SelectedValue == "No")
        {
            document.CompressionWrap.None = true;
            document.CompressionWrap.Other = false;
            document.CompressionWrap.Comprecares = false;

            document.CompressionMeasurements.RightAnkleMeasurement = null;
            document.CompressionMeasurements.LeftAnkleMeasurement = null;
            document.CompressionMeasurements.RightCalfMeasurement = null;
            document.CompressionMeasurements.LeftCalfMeasurement = null;
            document.CompressionMeasurements.RightLengthOfHeelToKnee = null;
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = null;

            document.CompressionMeasurements.CompressionMmHg = null;

            document.CompressionMeasurements.LeftAMeasurement = null;
            document.CompressionMeasurements.LeftBMeasurement = null;
            document.CompressionMeasurements.LeftCMeasurement = null;
            document.CompressionMeasurements.LeftC1Measurement = null;
            document.CompressionMeasurements.LeftGMeasurement = null;
            document.CompressionMeasurements.RightAMeasurement = null;
            document.CompressionMeasurements.RightBMeasurement = null;
            document.CompressionMeasurements.RightCMeasurement = null;
            document.CompressionMeasurements.RightC1Measurement = null;
            document.CompressionMeasurements.RightGMeasurement = null;
            
            document.CompressionMeasurements.StyleAbove = false;
            document.CompressionMeasurements.StyleBelow = false;
            document.CompressionMeasurements.StyleAnkle = false;
            document.CompressionMeasurements.StyleCalf = false;
            document.CompressionMeasurements.StyleOpen = false;
            document.CompressionMeasurements.StyleClosed = false;
        }
        else
        {
            document.CompressionWrap.None = false;


            document.CompressionWrap.Other = rbOther.Checked;
            document.CompressionWrap.Comprecares = rbComprecares.Checked;

            document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

            document.CompressionMeasurements.RightAnkleMeasurement = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text) : null;
            document.CompressionMeasurements.LeftAnkleMeasurement = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text) : null;
            document.CompressionMeasurements.RightCalfMeasurement = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text) : null;
            document.CompressionMeasurements.LeftCalfMeasurement = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text) : null;
            document.CompressionMeasurements.RightLengthOfHeelToKnee = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text) : null;
            document.CompressionMeasurements.LeftLengthOfHeelToKnee = document.CompressionWrap.Other ? Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text) : null;

            document.CompressionMeasurements.LeftAMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresLeftA.Text) : null;
            document.CompressionMeasurements.LeftBMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresLeftB.Text) : null;
            document.CompressionMeasurements.LeftCMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresLeftC.Text) : null;
            document.CompressionMeasurements.LeftC1Measurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresLeftC1.Text) : null;
            document.CompressionMeasurements.LeftGMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresLeftG.Text) : null;
            document.CompressionMeasurements.RightAMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresRightA.Text) : null;
            document.CompressionMeasurements.RightBMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresRightB.Text) : null;
            document.CompressionMeasurements.RightCMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresRightC.Text) : null;
            document.CompressionMeasurements.RightC1Measurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresRightC1.Text) : null;
            document.CompressionMeasurements.RightGMeasurement = document.CompressionWrap.Comprecares ? Formatting.ToNullableFloat(txtComprecaresRightG.Text) : null;



            document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;

            //Style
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
        }

        return document;
    }

    #region Helper Methods

    private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
    {
        if(tr != null)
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

    private void LoadRadioButtons(WPSMasterEditorProperties vendorProperties)
    {
        rblAboveBelow.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label, vendorProperties.Compression.CompressionMeasurements.StyleAbove.Label));
        rblAboveBelow.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label, vendorProperties.Compression.CompressionMeasurements.StyleBelow.Label));
        rblAnkeCalf.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label, vendorProperties.Compression.CompressionMeasurements.StyleAnkle.Label));
        rblAnkeCalf.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label, vendorProperties.Compression.CompressionMeasurements.StyleCalf.Label));
        rblOpenClosed.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label, vendorProperties.Compression.CompressionMeasurements.StyleOpen.Label));
        rblOpenClosed.Items.Add(new ListItem(vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label, vendorProperties.Compression.CompressionMeasurements.StyleClosed.Label));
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

    #endregion
}