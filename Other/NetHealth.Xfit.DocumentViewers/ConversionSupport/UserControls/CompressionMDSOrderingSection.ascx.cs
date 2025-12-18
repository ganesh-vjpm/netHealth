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
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System.Text;
using NetHealth.WoundExpert.Collections;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.TransferObjects;


public partial class UserControls_CompressionMDSOrderingSection : NetHealthUserControl
{
    private StringBuilder warningItems = new StringBuilder();
    protected string MeasurementUnit = "";

    protected CompressionVendorOrderDocument PrePopulateDocument(CompressionVendorOrderDocument document)
    {
        document.Order.LifetimePurchase = true;
        document.Order.DistalPressure = "Normal";

        #region Pressure, Frequency, Duration, Quantity, etc

        var vitals = DocumentLibrary.Find<VitalSignsDocument>(ApplicationContext.PatientID.Value);

        if (vitals != null)
        {
            document.Order.PatientHeight = vitals.Height.ToString();
            document.Order.PatientWeight = vitals.Weight.ToString();
        }

        #endregion

        //#region Compression Garments


        //LowerExtremityDocument leaDocument = DocumentLibrary.Find<LowerExtremityDocument>(ApplicationContext.PatientID.Value, ApplicationContext.AdmissionDate.Value, ApplicationContext.VisitDate.Value);

        //if (leaDocument != null)
        //{
        //    document.Order.UseCentimeters = leaDocument.UseCentimeters;

        //    document.Order.LeftCalfMeasurement = leaDocument.LeftCalfMeasurement;
        //    document.Order.RightCalfMeasurement = leaDocument.RightCalfMeasurement;

        //    document.Order.LeftAnkleMeasurement = leaDocument.LeftAnkleMeasurement;
        //    document.Order.RightAnkleMeasurement = leaDocument.RightAnkleMeasurement;
        //}

        //#endregion

        return document;
    }

    public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
    {
        if (!document.Properties.DocumentID.HasValue)
            PrePopulateDocument(document);

        if (CurrentFacility.Settings.UseCentimeters)
            MeasurementUnit = "(cm)";
        else
            MeasurementUnit = "(mm)";

        CompressionProductOrderingSection productOrdering = vendor.ProductOrdering;

        //#region HCPCS

        //propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);

        //if (productOrdering.HCPCS_E0651.Enabled)
        //    rblHCPCS_E0651.Text = productOrdering.HCPCS_E0651.Label;
        //else
        //    divHCPCS_E0651.Visible = false;
        //if (productOrdering.HCPCS_E0652.Enabled)
        //    rblHCPCS_E0652.Text = productOrdering.HCPCS_E0652.Label;
        //else
        //    divHCPCS_E0652.Visible = false;

        //rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this));";
        //rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this));";

        //rblHCPCS_E0651.Attributes["onclick"] += "MDS_HCPCS_Changed($(this));";
        //rblHCPCS_E0652.Attributes["onclick"] += "MDS_HCPCS_Changed($(this));";

        //if (document.Order.HCPCS.HasValue())
        //{
        //    switch (document.Order.HCPCS)
        //    {
        //        case "E0651":
        //            rblHCPCS_E0651.Checked = true;
        //            break;
        //        case "E0652":
        //            rblHCPCS_E0652.Checked = true;
        //            break;
        //        default:
        //            rblHCPCS_E0651.Checked = true;
        //            break;
        //    }
        //}
        //else
        //{
        //    rblHCPCS_E0651.Checked = true;
        //}

        //chkLowerLeft.Attributes["onclick"] = String.Format("EnableDisableItemFromCheckbox($(this), $('#{0}'), $('#{1}'), 'Required');  " +
        //                                                       "EnableDisableItemFromCheckbox($(this), $('#{2}'), $('#{3}'), 'Recommended'); " +
        //                                                       "EnableDisableItemFromCheckbox($(this), $('#{4}'), $('#{5}'), 'Recommended'); " +
        //                                                       "ToggleProgramList($(this)); " +
        //                                                       "ClearInvalidFields(); " +
        //                                                       //"ToggleFrequencyRBs(); " +
        //                                                       "if(!$(this).is(':checked')) {{ $('#{6}').hide(); }}"
        //                                                       , tbxLeftCalfMeasurement.ClientID
        //                                                       , valLeftCalfMeasurement.ClientID
        //                                                       , tbxE0652LeftCalfMeasurement.ClientID
        //                                                       , valE0652LeftCalfMeasurement.ClientID
        //                                                       , tbxE0652LeftThighMeasurement.ClientID
        //                                                       , valE0652LeftThighMeasurement.ClientID
        //                                                       , lblLeftCalfWarningText.ClientID);

        //chkLowerRight.Attributes["onclick"] = String.Format("EnableDisableItemFromCheckbox($(this), $('#{0}'), $('#{1}'), 'Required'); " +
        //                                                    "EnableDisableItemFromCheckbox($(this), $('#{2}'), $('#{3}'), 'Recommended'); " +
        //                                                    "EnableDisableItemFromCheckbox($(this), $('#{4}'), $('#{5}'), 'Recommended'); " +
        //                                                    "ToggleProgramList($(this)); " +
        //                                                    "ClearInvalidFields(); " +
        //                                                    //"ToggleFrequencyRBs(); " +
        //                                                    "if(!$(this).is(':checked')) {{ $('#{6}').hide(); }}"
        //                                                    , tbxRightCalfMeasurement.ClientID
        //                                                    , valRightCalfMeasurement.ClientID
        //                                                    , tbxE0652RightCalfMeasurement.ClientID
        //                                                    , valE0652RightCalfMeasurement.ClientID
        //                                                    , tbxE0652RightThighMeasurement.ClientID
        //                                                    , valE0652RightThighMeasurement.ClientID
        //                                                    , lblRightCalfWarningText.ClientID);

        //chkL1Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
        //chkL4Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
        //chkL5Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
        //chkL7Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";
        //chkL8Program.Attributes["onclick"] = "ToggleLowerExtremityPrograms($(this));";

        //#endregion

        chkVenaPro.Attributes["onclick"] = "toggleSerialNumbers($('#" + chkVenaPro.ClientID + "'), $('#" + tblVenaProSerialNumber.ClientID + "'));";
        chkAeroWrap.Attributes["onclick"] = "toggleSerialNumbers($('#" + chkAeroWrap.ClientID + "'), $('#" + tblAeroWrap.ClientID + "'));";
        chkOtherIPCDevice.Attributes["onclick"] = "toggleSerialNumbers($('#" + chkOtherIPCDevice.ClientID + "'), $('#" + tblOtherIPCDeviceSerialNumber.ClientID + "'));";
        chkOtherMDS.Attributes["onclick"] = "toggleSerialNumbers($('#" + chkOtherMDS.ClientID + "'), $('#" + tblOtherMDSSerialNumber.ClientID + "')); toggleSerialNumbers($('#" + chkOtherMDS.ClientID + "'), $('#" + tbxOtherMDSSpecify.ClientID + "')); ";

        if (!document.Properties.DocumentID.HasValue)
        {
            chkDoNotSubstitute.Checked = true;
        }
        else
        {
            chkDoNotSubstitute.Checked = document.Order.DoNotSubstitute;
        }
        chkVenaPro.Checked = document.Order.VenaPro;
        if (chkVenaPro.Checked)
        {
            tblVenaProSerialNumber.Style["display"] = "";
            tbxVenaProSerialNumber.Text = document.Order.VenaProSerialNumber.Sanitize();
        }

        chkOtherIPCDevice.Checked = document.Order.OtherIPCDevice;
        if (chkOtherIPCDevice.Checked)
        {
            tblOtherIPCDeviceSerialNumber.Style["display"] = "";
            tbxOtherIPCDeviceSerialNumber.Text = document.Order.OtherIPCDeviceSerialNumber.Sanitize();
        }

        chkOtherMDS.Checked = document.Order.OtherMDS;
        if (chkOtherMDS.Checked)
        {
            tbxOtherMDSSpecify.Style["display"] = "";
            tbxOtherMDSSpecify.Text = document.Order.OtherMDSSpecify.Sanitize();
            tblOtherMDSSerialNumber.Style["display"] = "";
            tbxOtherMDSSerialNumber.Text = document.Order.OtherMDSSerialNumber.Sanitize();
        }

        chkAeroWrap.Checked = document.Order.AeroWrap;
        tbxLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        tbxLeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        tbxLeftFootMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftFootMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        tbxRightAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        tbxRightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        tbxRightFootMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightFootMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

        if (chkAeroWrap.Checked)
        {
            tblAeroWrap.Style["display"] = "";
            ddlAaeroWrapQuantity.SelectedValue = document.Order.AeroWrapQuantity.HasValue ? document.Order.AeroWrapQuantity.ToString() : "1";
            
            if (document.Order.AeroWrapQuantity == 1)
                tblCompressionMeasurementsRight.Style["display"] = "none";
        }
        //if (rblHCPCS_E0651.Checked)
        //{
        //    tblLowerExtremityPrograms.Style["display"] = "none";
        //    tblE0652LowerExtremityMeasurements.Style["display"] = "none";

        //    tbxShoeSize.Text = document.Order.ShoeSize.ToString();
        //    tbxFloorToKneeMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.FloorToPoplitealTendon, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxRightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxLeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //}
        //else if (rblHCPCS_E0652.Checked)
        //{
        //    trE0651Warning.Style["display"] = "none";
        //    tblE0651LowerExtremityMeasurements.Style["display"] = "none";

        //    if (!document.Order.LegsLeft && !document.Order.LegsRight)
        //    {
        //        tblLowerExtremityPrograms.Style["display"] = "none";
        //        tblE0652LowerExtremityMeasurements.Style["display"] = "none";
        //    }

        //    chkL1Program.Checked = document.Order.L1Program;
        //    chkL4Program.Checked = document.Order.L4Program;
        //    chkL5Program.Checked = document.Order.L5Program;
        //    chkL7Program.Checked = document.Order.L7Program;
        //    chkL8Program.Checked = document.Order.L8Program;

        //    tbxE0652LegInseamMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LegInseamMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxE0652LeftThighMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftThighMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxE0652RightThighMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightThighMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxE0652LeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxE0652RightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //    tbxE0652HipsMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.HipsMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
        //}

        //if (document.Order.LegsLeft)
        //{
        //    chkLowerLeft.Checked = true;
        //}
        //else
        //{
        //    chkLowerLeft.Checked = false;
        //    tbxLeftCalfMeasurement.Enabled = false;
        //    tbxE0652LeftCalfMeasurement.Enabled = false;
        //    tbxE0652LeftThighMeasurement.Enabled = false;
        //}

        //if (document.Order.LegsRight)
        //{
        //    chkLowerRight.Checked = true;
        //}
        //else
        //{
        //    chkLowerRight.Checked = false;
        //    tbxRightCalfMeasurement.Enabled = false;
        //    tbxE0652RightCalfMeasurement.Enabled = false;
        //    tbxE0652RightThighMeasurement.Enabled = false;
        //}

    }

    public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
    {
        //CMN stuff

        if (CurrentFacility.Settings.UseCentimeters)
            document.Order.MeasurementUnit = "(cm)";
        else
            document.Order.MeasurementUnit = "(mm)";

        document.Order.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

        //document.Order.LegsLeft = chkLowerLeft.Checked;
        //document.Order.LegsRight = chkLowerRight.Checked;

        //if (rblHCPCS_E0651.Checked)
        //{
        //    document.Order.HCPCS = "E0651";

        //    if (document.Order.LegsLeft || document.Order.LegsRight)
        //    {
        //        document.Order.ShoeSize = Formatting.ToNullableFloat(tbxShoeSize.Text);
        //        document.Order.FloorToPoplitealTendon = Formatting.ToNullableFloat(tbxFloorToKneeMeasurement.Text);
        //        document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
        //        document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
        //    }
        //}
        //else if (rblHCPCS_E0652.Checked)
        //{
        //    document.Order.HCPCS = "E0652";

        //    if (document.Order.LegsLeft || document.Order.LegsRight)
        //    {
        //        document.Order.L1Program = chkL1Program.Checked;
        //        document.Order.L4Program = chkL4Program.Checked;
        //        document.Order.L5Program = chkL5Program.Checked;
        //        document.Order.L7Program = chkL7Program.Checked;
        //        document.Order.L8Program = chkL8Program.Checked;
        //    }

        //    if (document.Order.LegsLeft || document.Order.LegsRight)
        //    {
        //        document.Order.LegInseamMeasurement = Formatting.ToNullableFloat(tbxE0652LegInseamMeasurement.Text);
        //        document.Order.LeftThighMeasurement = Formatting.ToNullableFloat(tbxE0652LeftThighMeasurement.Text);
        //        document.Order.RightThighMeasurement = Formatting.ToNullableFloat(tbxE0652RightThighMeasurement.Text);
        //        document.Order.HipsMeasurement = Formatting.ToNullableFloat(tbxE0652HipsMeasurement.Text);
        //        document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxE0652LeftCalfMeasurement.Text);
        //        document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxE0652RightCalfMeasurement.Text);
        //    }
        //}

        //bottom of the page
        document.Order.DoNotSubstitute = chkDoNotSubstitute.Checked;
        document.Order.VenaPro = chkVenaPro.Checked;
        if (chkVenaPro.Checked)
            document.Order.VenaProSerialNumber = tbxVenaProSerialNumber.Text.Trim();
        document.Order.OtherIPCDevice = chkOtherIPCDevice.Checked;
        if (chkOtherIPCDevice.Checked)
            document.Order.OtherIPCDeviceSerialNumber = tbxOtherIPCDeviceSerialNumber.Text.Trim();
        document.Order.OtherMDS = chkOtherMDS.Checked;
        if (chkOtherMDS.Checked)
        {
            document.Order.OtherMDSSpecify = tbxOtherMDSSpecify.Text.Trim();
            document.Order.OtherMDSSerialNumber = tbxOtherMDSSerialNumber.Text.Trim();
        }

        if(chkAeroWrap.Checked)
        {
            document.Order.AeroWrap = true;
            document.Order.AeroWrapQuantity = Formatting.ToNullableInt(ddlAaeroWrapQuantity.SelectedValue);
            document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
            document.Order.LeftFootMeasurement = Formatting.ToNullableFloat(tbxLeftFootMeasurement.Text);
            document.Order.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);

            if (ddlAaeroWrapQuantity.SelectedValue == "2")
            {
                document.Order.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
                document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
                document.Order.RightFootMeasurement = Formatting.ToNullableFloat(tbxRightFootMeasurement.Text);
            }
        }
        return document;
    }

    #region Helper Methods

    private void SetStatus(WebControl datactrl, CompressionStatus status, string statusMessage = "")
    {
        datactrl.Attributes.Add("validate", status.ToString());
        datactrl.Attributes.Add("statusmessage", statusMessage);

        switch (status)
        {
            case CompressionStatus.Required:
                datactrl.CssClass = "Required";
                break;
            case CompressionStatus.Recommended:
                datactrl.CssClass = "Recommended";
                break;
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
                    datactrl.CssClass = "Required";
                    break;
                case CompressionStatus.Recommended:
                    datactrl.CssClass = "Recommended";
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

    private float? CalculateMeasurementFromHistoricSettings(float? measurement, bool previousUseCentimeters, bool currentUseCentimeters)
    {
        if (measurement.HasValue)
        {
            if (previousUseCentimeters == currentUseCentimeters)
            {
                //If the previous setting for using centimeters matches the current setting for using centimeters, return the measurement unaltered
                return measurement;
            }
            else if (currentUseCentimeters)
            {
                //If the facility currently uses centimeters, then it must have previously used milimeters when the document was saved.
                // Convert the measurement from milimeters to centimeters
                return measurement / 10.0F;
            }
            else
            {
                //If the facility currently uses milimeters and the code ran to here, then the facility must have used centimeters at the time the
                //document was saved.
                //Convert from cm to mm
                return measurement * 10.0F;
            }
        }
        else
        {
            return null;
        }
    }

    #endregion
}