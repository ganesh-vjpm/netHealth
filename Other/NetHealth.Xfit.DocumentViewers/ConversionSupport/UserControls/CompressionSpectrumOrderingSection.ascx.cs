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


public partial class UserControls_CompressionSpectrumOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected readonly int AdditionalProductsCharacterCount = 150;

  private CompressionVendorOrderDocument PrePopulateDocument(CompressionVendorOrderDocument document)
  {
    var vitals = DocumentLibrary.Find<VitalSignsDocument>(ApplicationContext.PatientID.Value);
    if (vitals != null)
    {
      document.Order.PatientHeight = vitals.Height.ToString();
      document.Order.PatientWeight = vitals.Weight.ToString();
      document.Order.PatientHeight_E0667 = vitals.Height.ToString();
      document.Order.PatientWeight_E0667 = vitals.Weight.ToString();
    }

    return document;
  }

  public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
  {
    if (!document.Properties.DocumentID.HasValue)
      PrePopulateDocument(document);

    CompressionProductOrderingSection productOrdering = vendor.ProductOrdering;

    divLifetimeMessage.InnerText = "99 months = lifetime rental";

    propertiesHelper(trDevice, lblDeviceText, tbxDevice, productOrdering.Device, document.Order.Device);
    propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);
    rblHCPCS_Unsure.Text = productOrdering.HCPCS_Unsure.Label;
    rblHCPCS_E0650.Text = productOrdering.HCPCS_E0650.Label;
    rblHCPCS_E0651.Text = productOrdering.HCPCS_E0651.Label;
    rblHCPCS_E0652.Text = productOrdering.HCPCS_E0652.Label;
    rblHCPCS_E0675.Text = productOrdering.HCPCS_E0675.Label;
    rblHCPCS_E0676.Text = productOrdering.HCPCS_E0676.Label;

    rblHCPCS_Unsure.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0650.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0675.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0676.Attributes["onclick"] = "ToggleHCPCS($(this), false);";

    if (document.Order.HCPCS.HasValue())
    {
      switch (document.Order.HCPCS)
      {
        case "Unsure":
          rblHCPCS_Unsure.Checked = true;
          break;
        case "E0650":
          rblHCPCS_E0650.Checked = true;
          rblHCPCS_Unsure.Checked = false;
          break;
        case "E0651":
          rblHCPCS_E0651.Checked = true;
          rblHCPCS_Unsure.Checked = false;
          break;
        case "E0652":
          rblHCPCS_E0652.Checked = true;
          rblHCPCS_Unsure.Checked = false;
          break;
        case "E0675":
          rblHCPCS_E0675.Checked = true;
          rblHCPCS_Unsure.Checked = false;
          break;
        case "E0676":
          rblHCPCS_E0676.Checked = true;
          rblHCPCS_Unsure.Checked = false;
          break;
      }
    }
    else
    {
      rblHCPCS_Unsure.Checked = true;
    }

    propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    propertiesHelper(trFrequency, lblFrequencyText, tbxFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, tbxDuration, productOrdering.Duration, document.Order.Duration);
    lblDurationUnits.Text = productOrdering.DurationUnits.Label;
    propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, tbxLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);


    propertiesHelper(tblApplianceSelection, lblApplianceSelectionText, null, productOrdering.ApplianceSelection, null);
    if (productOrdering.Appliance_E0667.Enabled)
    {
      chkE0667.Text = productOrdering.Appliance_E0667.Label;

      if (document.Order.ApplianceSelection_E0667)
      {
        chkE0667.Checked = true;
        divE0667Details.Style["display"] = "";
        tblPatientSizeDetails_E0667.Style["display"] = "";
      }

      chkE0667.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divE0667Details.ClientID + "'));";
      chkE0667.Attributes["onclick"] += "ToggleItemFromCheckbox($(this), $('#" + tblPatientSizeDetails_E0667.ClientID + "')); ClearInvalidFields($(this));";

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
      chkE0669.Attributes["onclick"] += "ToggleItemFromCheckbox($(this), $('#" + tblPatientSizeDetails.ClientID + "')); ClearInvalidFields($(this));";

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

    tbxPatientHeight_E0667.MaxLength = 3;
    tbxPatientWeight_E0667.MaxLength = 4;
    tbxPatientHeight.MaxLength = 3;
    tbxPatientWeight.MaxLength = 4;

   
    propertiesHelper(trCalfCircumference, lblCalfCircumferenceText, tbxCalfCircumference, productOrdering.CalfCircumference, document.Order.CalfCircumference);
    propertiesHelper(trThighCircumference, lblThighCircumferenceText, tbxThighCircumference, productOrdering.ThighCircumference, document.Order.ThighCircumference);
    propertiesHelper(trInseam, lblInseamText, tbxInseam, productOrdering.Inseam, document.Order.Inseam);
    propertiesHelper(trPatientHeight, lblPatientHeightText, tbxPatientHeight, productOrdering.PatientHeight, document.Order.PatientHeight);
    propertiesHelper(trPatientWeight, lblPatientWeightText, tbxPatientWeight, productOrdering.PatientWeight, document.Order.PatientWeight);

    propertiesHelper(trCalfCircumference_E0667, lblCalfCircumferenceText_E0667, tbxCalfCircumference_E0667, productOrdering.CalfCircumference_E0667, document.Order.CalfCircumference_E0667);
    propertiesHelper(trThighCircumference_E0667, lblThighCircumferenceText_E0667, tbxThighCircumference_E0667, productOrdering.ThighCircumference_E0667, document.Order.ThighCircumference_E0667);
    propertiesHelper(trInseam_E0667, lblInseamText_E0667, tbxInseam_E0667, productOrdering.Inseam_E0667, document.Order.Inseam_E0667);
    propertiesHelper(trPatientHeight_E0667, lblPatientHeightText_E0667, tbxPatientHeight_E0667, productOrdering.PatientHeight_E0667, document.Order.PatientHeight_E0667);
    propertiesHelper(trPatientWeight_E0667, lblPatientWeightText_E0667, tbxPatientWeight_E0667, productOrdering.PatientWeight_E0667, document.Order.PatientWeight_E0667);
    

    rbJuxtaLite.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tblCompressionWrapSystemMeasurements.ClientID + "'));";
    rbCompreFitBK.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tblCompressionWrapSystemMeasurements.ClientID + "'));";
    rbFarrowWrap.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tblCompressionWrapSystemMeasurements.ClientID + "'));";
    rbNone.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tblCompressionWrapSystemMeasurements.ClientID + "')); ClearInvalidFields($(this));";

    rbJuxtaLite.Checked = document.Order.JuxtaLite;
    rbCompreFitBK.Checked = document.Order.CompreFitBK;
    rbFarrowWrap.Checked = document.Order.FarrowWrap;
    if (!document.Order.JuxtaLite && !document.Order.CompreFitBK && !document.Order.FarrowWrap)
      rbNone.Checked = true;

    if (rbJuxtaLite.Checked || rbCompreFitBK.Checked || rbFarrowWrap.Checked)
      tblCompressionWrapSystemMeasurements.Style["display"] = "";

    propertiesHelper(trMidCalfCircumference, lblMidCalfCircumferenceText, tbxMidCalfCircumference, productOrdering.MidCalfCircumference, document.Order.MidCalfCircumference);
    propertiesHelper(trFootLength, lblFootLengthText, tbxFootLength, productOrdering.LengthOfFoot, document.Order.LengthOfFoot);
    propertiesHelper(trAnkleCircumference, lblAnkleCircumferenceText, tbxAnkleCircumference, productOrdering.AnkleCircumference, document.Order.AnkleCircumference);
    propertiesHelper(trKneeToFloorLength, lblKneeToFloorLengthText, tbxKneeToFloorLength, productOrdering.LengthFromBackOfKneeToFloor, document.Order.LengthFromBackOfKneeToFloor);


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
        tbxAdditionalProductsDetails.Text = document.Order.AdditionalProducts;
      trAdditionalProductsDetails.Style["display"] = "";
    }
  }

  private void GenerateClientScript(CompressionVendorOrderDocument document)
  {
    if(document.Properties.DocumentID.HasValue)
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "isModify", "isModify = true;", true);
    else
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "isModify", "isModify = false;", true);
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    document.Order.Device = tbxDevice.Text;
    if (rblHCPCS_Unsure.Visible && rblHCPCS_Unsure.Checked)
      document.Order.HCPCS = "Unsure";
    else if (rblHCPCS_E0650.Visible && rblHCPCS_E0650.Checked)
      document.Order.HCPCS = "E0650";
    else if (rblHCPCS_E0651.Visible && rblHCPCS_E0651.Checked)
      document.Order.HCPCS = "E0651";
    else if (rblHCPCS_E0652.Visible && rblHCPCS_E0652.Checked)
      document.Order.HCPCS = "E0652";
    else if (rblHCPCS_E0675.Visible && rblHCPCS_E0675.Checked)
      document.Order.HCPCS = "E0675";
    else if (rblHCPCS_E0676.Visible && rblHCPCS_E0676.Checked)
      document.Order.HCPCS = "E0676";

    document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
    document.Order.Frequency = tbxFrequency.Text;
    document.Order.Duration = tbxDuration.Text;
    document.Order.LengthOfNecessity = tbxLengthOfNecessity.Text;

    if (chkE0667.Checked)
    {
      document.Order.ApplianceSelection_E0667 = true;
      if (rbUnilateral_E0667.Checked)
        document.Order.UnilateralAppliance_E0667 = true;
      else if (rbBilateral_E0667.Checked)
        document.Order.BilateralAppliance_E0667 = true;

      document.Order.CalfCircumference_E0667 = tbxCalfCircumference_E0667.Text;
      document.Order.ThighCircumference_E0667 = tbxThighCircumference_E0667.Text;
      document.Order.Inseam_E0667 = tbxInseam_E0667.Text;
      document.Order.PatientHeight_E0667 = tbxPatientHeight_E0667.Text;
      document.Order.PatientWeight_E0667 = tbxPatientWeight_E0667.Text;
    }
    if (chkE0669.Checked)
    {
      document.Order.ApplianceSelection_E0669 = true;
      if (rbUnilateral_E0669.Checked)
        document.Order.UnilateralAppliance_E0669 = true;
      else if (rbBilateral_E0669.Checked)
        document.Order.BilateralAppliance_E0669 = true;

      document.Order.CalfCircumference = tbxCalfCircumference.Text;
      document.Order.ThighCircumference = tbxThighCircumference.Text;
      document.Order.Inseam = tbxInseam.Text;
      document.Order.PatientHeight = tbxPatientHeight.Text;
      document.Order.PatientWeight = tbxPatientWeight.Text;
    }

    if (rbJuxtaLite.Checked || rbCompreFitBK.Checked || rbFarrowWrap.Checked)
    {
      document.Order.JuxtaLite = rbJuxtaLite.Checked;
      document.Order.CompreFitBK = rbCompreFitBK.Checked;
      document.Order.FarrowWrap = rbFarrowWrap.Checked;

      document.Order.MidCalfCircumference = tbxMidCalfCircumference.Text;
      document.Order.LengthOfFoot = tbxFootLength.Text;
      document.Order.AnkleCircumference = tbxAnkleCircumference.Text;
      document.Order.LengthFromBackOfKneeToFloor = tbxKneeToFloorLength.Text;
    }

    if (ddlAdditionalProducts.SelectedItem != null && !String.IsNullOrEmpty(ddlAdditionalProducts.SelectedItem.Text))
      document.Order.HasAdditionalProducts = ddlAdditionalProducts.SelectedItem.Text == "Yes";
    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value && Int32.Parse(lblRemainingCounter.Text) < AdditionalProductsCharacterCount)
      document.Order.AdditionalProducts = tbxAdditionalProductsDetails.Text;

    return document;
  }

  #region Helper Methods
  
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