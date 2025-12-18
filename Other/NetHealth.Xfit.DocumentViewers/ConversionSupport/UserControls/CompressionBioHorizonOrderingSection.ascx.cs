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


public partial class UserControls_CompressionBioHorizonOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected readonly int AdditionalProductsCharacterCount = 150;
  protected string MeasurementUnit = "";

  private CompressionVendorOrderDocument PrePopulateDocument(CompressionVendorOrderDocument document)
  {
    #region Pressure, Frequency, Duration, Quantity, etc

    var vitals = DocumentLibrary.Find<VitalSignsDocument>(ApplicationContext.PatientID.Value);

    if (vitals != null)
    {
      document.Order.PatientHeight = vitals.Height.ToString();
      document.Order.PatientWeight = vitals.Weight.ToString();
    }

    #endregion

    #region Compression Garments


    LowerExtremityDocument leaDocument = DocumentLibrary.Find<LowerExtremityDocument>(ApplicationContext.PatientID.Value, ApplicationContext.AdmissionDate.Value, ApplicationContext.VisitDate.Value);

    if (leaDocument != null)
    {
      document.Order.UseCentimeters = leaDocument.UseCentimeters;

      document.Order.LeftCalfMeasurement = leaDocument.LeftCalfMeasurement;
      document.Order.RightCalfMeasurement = leaDocument.RightCalfMeasurement;

      document.Order.LeftAnkleMeasurement = leaDocument.LeftAnkleMeasurement;
      document.Order.RightAnkleMeasurement = leaDocument.RightAnkleMeasurement;
    }

    #endregion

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

    divLifetimeMessage.InnerText = "99 months = lifetime purchase";

    #region HCPCS
    
    if (vendor.HCPCSRequired)
      lblHCPCSRequiredWarning.Visible = true;

    propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);

    if (productOrdering.HCPCS_E0651.Enabled)
      rblHCPCS_E0651.Text = productOrdering.HCPCS_E0651.Label;
    else
      divHCPCS_E0651.Visible = false;
    if (productOrdering.HCPCS_E0652.Enabled)
      rblHCPCS_E0652.Text = productOrdering.HCPCS_E0652.Label;
    else
      divHCPCS_E0652.Visible = false;
    if (productOrdering.HCPCS_E0675.Enabled)
      rblHCPCS_E0675.Text = productOrdering.HCPCS_E0675.Label;
    else
      divHCPCS_E0675.Visible = false;

    rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0675.Attributes["onclick"] = "ToggleHCPCS($(this), false);";

    rblHCPCS_E0651.Attributes["onclick"] += "BioHorizon_HCPCS_Changed($(this));";
    rblHCPCS_E0652.Attributes["onclick"] += "BioHorizon_HCPCS_Changed($(this));";
    rblHCPCS_E0675.Attributes["onclick"] += "BioHorizon_HCPCS_Changed($(this));";

    if (document.Order.HCPCS.HasValue())
    {
      switch (document.Order.HCPCS)
      {
        case "E0651":
          rblHCPCS_E0651.Checked = true;
          break;
        case "E0652":
          rblHCPCS_E0652.Checked = true;
          break;
        case "E0675":
          rblHCPCS_E0675.Checked = true;
          break;
        default:
          rblHCPCS_E0651.Checked = true;
          break;
      }
    }
    else
    {
      rblHCPCS_E0651.Checked = true;
    }

    #endregion

    #region Pressure, Frequency, Duration, Quantity, etc
    
    propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    if (productOrdering.TreatmentPressure2.Enabled)
      propertiesHelper(trTreatmentPressure, null, tbxTreatmentPressure2, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    else
      spnTreatmentPressureRange.Visible = false;

    propertiesHelper(trFrequency, lblFrequencyText, tbxFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, tbxDuration, productOrdering.Duration, document.Order.Duration);
    propertiesHelper(trQuantity, lblQuantityText, tbxQuantity, productOrdering.Quantity, document.Order.Quantity);
    propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, tbxLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);

    lblDurationUnits.Text = productOrdering.DurationUnits.Label;

    #endregion

    #region Appliance Selection

    propertiesHelper(tblApplianceSelection, lblApplianceSelectionText, null, productOrdering.ApplianceSelection, null);
    if (productOrdering.ApplianceSelection.Enabled)
    {
      if (productOrdering.Appliance_E0667.Enabled)
      {
        chkE0667.Text = productOrdering.Appliance_E0667.Label;

        if (document.Order.ApplianceSelection_E0667)
        {
          chkE0667.Checked = true;
          tblPatientSizeDetails.Style["display"] = "";
          divE0667Details.Style["display"] = "";
        }

        chkE0667.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divE0667Details.ClientID + "'));";
        chkE0667.Attributes["onclick"] += "ToggleItemFromCheckboxes([$(this), $('#" + chkE0669.ClientID + "')], $('#" + tblPatientSizeDetails.ClientID + "')); ClearInvalidFields();";

        rbUnilateral_E0667.Attributes["onclick"] = "$('#" + rbBilateral_E0667.ClientID + "').removeAttr('checked');";
        rbBilateral_E0667.Attributes["onclick"] = "$('#" + rbUnilateral_E0667.ClientID + "').removeAttr('checked');";
        if (document.Order.BilateralAppliance_E0667)
        {
          rbUnilateral_E0667.Checked = false;
          rbBilateral_E0667.Checked = true;
        }

      }
      else
      {
        chkE0667.Visible = false;
        divE0667Details.Visible = false;
      }

      if (productOrdering.Appliance_E0669.Enabled)
      {
        chkE0669.Text = productOrdering.Appliance_E0669.Label;

        if (document.Order.ApplianceSelection_E0669)
        {
          chkE0669.Checked = true;
          divE0669Details.Style["display"] = "";
          tblPatientSizeDetails.Style["display"] = "";
        }
        chkE0669.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divE0669Details.ClientID + "'));";
        chkE0669.Attributes["onclick"] += "ToggleItemFromCheckboxes([$(this), $('#" + chkE0667.ClientID + "')], $('#" + tblPatientSizeDetails.ClientID + "')); ClearInvalidFields();";

        rbUnilateral_E0669.Attributes["onclick"] = "$('#" + rbBilateral_E0669.ClientID + "').removeAttr('checked');";
        rbBilateral_E0669.Attributes["onclick"] = "$('#" + rbUnilateral_E0669.ClientID + "').removeAttr('checked');";
        if (document.Order.BilateralAppliance_E0669)
        {
          rbUnilateral_E0669.Checked = false;
          rbBilateral_E0669.Checked = true;
        }
      }
      else
      {
        chkE0669.Visible = false;
        divE0669Details.Visible = false;
      }
    }

    if (productOrdering.PatientSizeDetails)
    {
      propertiesHelper(trCalfCircumference, lblCalfCircumferenceText, tbxCalfCircumference, productOrdering.CalfCircumference, document.Order.CalfCircumference);
      propertiesHelper(trThighCircumference, lblThighCircumferenceText, tbxThighCircumference, productOrdering.ThighCircumference, document.Order.ThighCircumference);
      propertiesHelper(trInseam, lblInseamText, tbxInseam, productOrdering.Inseam, document.Order.Inseam);
      propertiesHelper(trPatientHeight, lblPatientHeightText, tbxPatientHeight, productOrdering.PatientHeight, document.Order.PatientHeight);
      propertiesHelper(trPatientWeight, lblPatientWeightText, tbxPatientWeight, productOrdering.PatientWeight, document.Order.PatientWeight);
    }
    else
      tblPatientSizeDetails.Visible = false;

    #endregion

    #region Compression Garments

    if (productOrdering.CompressionGarmentSelection.Enabled)
    {
      divCompressionGarment.Visible = true;
      tdCompressionMeasurementsLeft.Style["padding-left"] = "75px;";

      if (productOrdering.CompressionGarment_A6545.Enabled)
      {
        rbGarmentA6545.Text = productOrdering.CompressionGarment_A6545.Label;
        rbGarmentA6545.Checked = document.Order.CompressionGarment_A6545;
        rbGarmentA6545.Attributes["onclick"] = "ToggleCompressionGarment($(this));" +
                                               "ToggleItemFromCheckbox($(this), $('#" + tblCompressionGarmentProducts.ClientID + "'));" +
                                               "ToggleItemFromCheckbox($(this), $('#" + trCircAidMediJuxtaLite.ClientID + "'));" +
                                               "ToggleItemFromNoneCheckbox($(this), $('#" + trMediUlcerKit.ClientID + "'));" +
                                               "$('#" + chkCircAidMediJuxtaLite.ClientID + "').attr('checked', 'checked');" +
                                               "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "')); ClearInvalidFields();";
      }
      if (productOrdering.CompressionGarment_A6531.Enabled)
      {
        rbGarmentA6531.Text = productOrdering.CompressionGarment_A6531.Label;
        rbGarmentA6531.Checked = document.Order.CompressionGarment_A6531;
        rbGarmentA6531.Attributes["onclick"] = "ToggleCompressionGarment($(this));" +
                                               "ToggleItemFromCheckbox($(this), $('#" + tblCompressionGarmentProducts.ClientID + "'));" +
                                               "ToggleItemFromNoneCheckbox($(this), $('#" + trCircAidMediJuxtaLite.ClientID + "'));" +
                                               "ToggleItemFromCheckbox($(this), $('#" + trMediUlcerKit.ClientID + "'));" + 
                                               "$('#" + chkMediUlcerKit.ClientID + "').attr('checked', 'checked');" +
                                               "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "')); ClearInvalidFields();";
      }
      if (productOrdering.CompressionGarment_None.Enabled)
      {
        rbGarmentNone.Text = productOrdering.CompressionGarment_None.Label;
        rbGarmentNone.Checked = document.Order.CompressionGarment_None;
        rbGarmentNone.Attributes["onclick"] = "ToggleCompressionGarment($(this));" +
                                              "ToggleItemFromNoneCheckbox($(this), $('#" + tblCompressionGarmentProducts.ClientID + "')); ClearInvalidFields();";
      }

      if (productOrdering.CompressionGarment_CircAidMediJuxtaLite.Enabled)
      {
        chkCircAidMediJuxtaLite.Text = productOrdering.CompressionGarment_CircAidMediJuxtaLite.Label;
        chkCircAidMediJuxtaLite.Checked = document.Order.CompressionGarment_CircAidMediJuxtaLite;
        chkCircAidMediJuxtaLite.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "'));" +
                                                        "ToggleCompressionGarmentProducts($(this)); ClearInvalidFields();";
      }
      if (productOrdering.CompressionGarment_MediUlcerKit.Enabled)
      {
        chkMediUlcerKit.Text = productOrdering.CompressionGarment_MediUlcerKit.Label;
        chkMediUlcerKit.Checked = document.Order.CompressionGarment_MediUlcerKit;
        chkMediUlcerKit.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "'));" +
                                                        "ToggleCompressionGarmentProducts($(this)); ClearInvalidFields();";
      }

      if (!rbGarmentA6545.Checked && !rbGarmentA6531.Checked)
      {
        rbGarmentNone.Checked = true;
        tblCompressionGarmentProducts.Style["display"] = "none";
      }
      else if (rbGarmentA6545.Checked)
      {
        trMediUlcerKit.Style["display"] = "none";
      }
      else if (rbGarmentA6531.Checked)
      {
        trCircAidMediJuxtaLite.Style["display"] = "none";
      }

      if (!chkCircAidMediJuxtaLite.Checked && !chkMediUlcerKit.Checked)
        tblCompressionMeasurements.Style["display"] = "none";

      tbxRightAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxRightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxRightLengthOfHeelToKnee.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightHeelToKneeMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

      tbxLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxLeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      tbxLeftLengthOfHeelToKnee.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftHeelToKneeMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    }

    #endregion

    #region Additional Products
    
    if (document.Order.HasAdditionalProducts.HasValue)
      propertiesHelper(tblAdditionalProducts, lblAdditionalProductsText, ddlAdditionalProducts, productOrdering.AdditionalProducts, document.Order.HasAdditionalProducts.Value ? "Yes" : "No");
    else
      propertiesHelper(tblAdditionalProducts, lblAdditionalProductsText, ddlAdditionalProducts, productOrdering.AdditionalProducts, "");

    ddlAdditionalProducts.Attributes["onclick"] = "ToggleItemFromYesNoDDL($(this), $('#" + trAdditionalProductsDetails.ClientID + "'), $('#" + tbxAdditionalProductsDetails.ClientID + "'));";
    if (ddlAdditionalProducts.SelectedValue == "Yes")
    {
      trAdditionalProductsDetails.Style["display"] = "";
    }
    else
    {
      trAdditionalProductsDetails.Style["display"] = "none";
    }

    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
    {
      if (document.Order.AdditionalProducts.HasValue())
      {
        tbxAdditionalProductsDetails.Text = document.Order.AdditionalProducts;
        tbxAdditionalProductsDetails.Style["color"] = "black";
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "AdditionalProductsTextUpdated", "AdditionalProductsTextUpdated = true;", true);
      }
      trAdditionalProductsDetails.Style["display"] = "";
    }

    #endregion

    GenerateClientScript(document);
  }

  private void GenerateClientScript(CompressionVendorOrderDocument document)
  {
    string bioHorizonScript = "";
    
    if (document.Properties.DocumentID.HasValue)
      bioHorizonScript = "isModify = true;";
    else
      bioHorizonScript = "isModify = false;";

    bioHorizonScript += "BioHorizon_HCPCS_Changed($('input:checked', '#divHCPCS'));" +
                        "ToggleItemFromCheckboxes([$('#" + chkE0667.ClientID + "'), $('#" + chkE0669.ClientID + "')], $('#" + tblPatientSizeDetails.ClientID + "'));";
    Page.ClientScript.RegisterStartupScript(this.GetType(), "BioHorizonStartup", bioHorizonScript, true);
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    #region HCPCS

    if (rblHCPCS_E0651.Visible && rblHCPCS_E0651.Checked)
      document.Order.HCPCS = "E0651";
    else if (rblHCPCS_E0652.Visible && rblHCPCS_E0652.Checked)
      document.Order.HCPCS = "E0652";
    else if (rblHCPCS_E0675.Visible && rblHCPCS_E0675.Checked)
      document.Order.HCPCS = "E0675";

    #endregion

    #region Pressure, Frequency, Duration, Quantity, etc

    document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
    document.Order.TreatmentPressure2 = tbxTreatmentPressure2.Text;
    document.Order.Frequency = tbxFrequency.Text;
    document.Order.Duration = tbxDuration.Text;
    document.Order.Quantity = tbxQuantity.Text;
    document.Order.LengthOfNecessity = tbxLengthOfNecessity.Text;

    #endregion

    #region Appliance Selection

    if (chkE0667.Checked)
    {
      document.Order.ApplianceSelection_E0667 = true;
      if (rbUnilateral_E0667.Checked)
        document.Order.UnilateralAppliance_E0667 = true;
      else if (rbBilateral_E0667.Checked)
        document.Order.BilateralAppliance_E0667 = true;
    }

    if (chkE0669.Checked)
    {
      document.Order.ApplianceSelection_E0669 = true;
      if (rbUnilateral_E0669.Checked)
        document.Order.UnilateralAppliance_E0669 = true;
      else if (rbBilateral_E0669.Checked)
        document.Order.BilateralAppliance_E0669 = true;
    }

    if (chkE0667.Checked || chkE0669.Checked)
    {
      document.Order.CalfCircumference = tbxCalfCircumference.Text;
      document.Order.ThighCircumference = tbxThighCircumference.Text;
      document.Order.Inseam = tbxInseam.Text;
      document.Order.PatientHeight = tbxPatientHeight.Text;
      document.Order.PatientWeight = tbxPatientWeight.Text;
    }

    #endregion

    #region Compression Garments

    if (CurrentFacility.Settings.UseCentimeters)
      document.Order.MeasurementUnit = "(cm)";
    else
      document.Order.MeasurementUnit = "(mm)";

    document.Order.UseCentimeters = CurrentFacility.Settings.UseCentimeters;
    
    document.Order.CompressionGarment_A6545 = rbGarmentA6545.Checked;
    document.Order.CompressionGarment_A6531 = rbGarmentA6531.Checked;
    document.Order.CompressionGarment_None = rbGarmentNone.Checked;

    document.Order.CompressionGarment_CircAidMediJuxtaLite = chkCircAidMediJuxtaLite.Checked;
    document.Order.CompressionGarment_MediUlcerKit = chkMediUlcerKit.Checked;

    if (document.Order.CompressionGarment_CircAidMediJuxtaLite || document.Order.CompressionGarment_MediUlcerKit)
    {
      document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
      document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);

      document.Order.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
      document.Order.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);

      document.Order.LeftHeelToKneeMeasurement = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
      document.Order.RightHeelToKneeMeasurement = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
    }

    #endregion

    #region Additional Products

    if (ddlAdditionalProducts.SelectedItem != null && !String.IsNullOrEmpty(ddlAdditionalProducts.SelectedItem.Text))
      document.Order.HasAdditionalProducts = ddlAdditionalProducts.SelectedItem.Text == "Yes";
    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value && Int32.Parse(hdnRemainingCounter.Value) < AdditionalProductsCharacterCount)
      document.Order.AdditionalProducts = tbxAdditionalProductsDetails.Text;

    #endregion

    return document;
  }

  #region Helper Methods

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

  private void propertiesHelperForDDL(HtmlTableRow tr, WebControl labelctrl, NetHealth.WoundExpert.Controls.DropDownList ddl, CompressionField field, string value, List<OptionTO> options)
  {
    tr.Visible = field.Enabled;
    if (field.Enabled)
    {
      if (labelctrl is ITextControl && field.Label.HasValue())
        ((ITextControl)labelctrl).Text = field.Label;
      ddl.DataSource = options;
      ddl.DataValueField = "Value";
      ddl.DataTextField = "Description";
      ddl.Attributes.Add("validate", field.Status.ToString());
      ddl.Attributes.Add("statusmessage", GetStatusMessage(field));
      switch (field.Status)
      {
        case CompressionStatus.Required:
          ddl.Style["background-color"] = "rgb(255, 153, 153)";
          break;
        case CompressionStatus.Recommended:
          ddl.Style["background-color"] = "rgb(255, 204, 153)";
          break;
      }
      ddl.DataBind();

      ddl.SelectedIndex = ddl.Items.IndexOf(ddl.Items.FindByValue(value));
      if (ddl.SelectedIndex == 0)
        ddl.SelectedIndex = ddl.Items.IndexOf(ddl.Items.FindByText(value));
    }
  }

  private string GetStatusMessage(CompressionField field)
  {
    string statusMessage = field.Label;
    if (field.StatusMessage.HasValue())
    {
      if (!field.Label.EndsWith(":"))
        statusMessage += ":";

      statusMessage += field.StatusMessage;
    }
    return statusMessage;
  }

  #endregion
}