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
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System.Text;
using NetHealth.WoundExpert.Collections;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.TransferObjects;


public partial class UserControls_CompressionWrightTherapyOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder(); 
  protected readonly int AdditionalProductsCharacterCount = 150;

  protected void GenerateClientScript()
  {
    string wrightTherapyScript =   "ToggleItemFromDDL($('#" + ddlTreatmentPressure.ClientID + "'), $('#" + tbxTreatmentPressure1.ClientID + "')); ToggleItemFromDDL($('#" + ddlTreatmentPressure.ClientID + "'), $('#" + spnTreatmentPressureRange.ClientID + "'), $('#" + rblHCPCS_E0651.ClientID + "')); " +
                                   "ToggleItemFromDDL($('#" + ddlTreatmentPressure.ClientID + "'), $('#" + spnTreatment1Label.ClientID + "')); " +
                                   "EnableDDLs($('#" + rblHCPCS_E0651.ClientID + "')); EnableDDLs($('#" + rblHCPCS_E0652.ClientID + "')); " +
                                   "WrightTherapy_Populate_TreatmentPressureDDL($('#" + rblHCPCS_E0651.ClientID + "'), $('#" + rblHCPCS_E0652.ClientID + "'));";
    Page.ClientScript.RegisterStartupScript(this.GetType(), "WrightTherapyOrderStartup", wrightTherapyScript, true);
  }

  protected void PrePopulateDocument(CompressionVendorOrderDocument document)
  {
    document.Order.PumpWithoutSupervision = true;
  }

  public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
  {
    GenerateClientScript();
    if (!document.Properties.DocumentID.HasValue)
      PrePopulateDocument(document);

    CompressionProductOrderingSection productOrdering = vendor.ProductOrdering;

    divLifetimeMessage.InnerText = "99 months = lifetime";

    propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);
    rblHCPCS_E0651.Text = productOrdering.HCPCS_E0651.Label;
    rblHCPCS_E0652.Text = productOrdering.HCPCS_E0652.Label;

    rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this), false); EnableDDLs($(this)); WrightTherapy_HCPCS_Changed($(this));";
    rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this), false); EnableDDLs($(this)); WrightTherapy_HCPCS_Changed($(this));";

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
      }
    }

    brTreatmentPressure.Visible = true;
    ddlFrequency.Visible = true;
    ddlDuration.Visible = true;

    if (document.Order.HCPCS == "E0652" && (document.Order.TreatmentPressure2.HasValue() || document.Order.TreatmentPressure1 == "Other" || (document.Order.TreatmentPressure1 != "Medium - 60-20" && document.Order.TreatmentPressure1 != "Low - 40-20")))
    {
      propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, ddlTreatmentPressure, productOrdering.TreatmentPressure1, "Other");
      propertiesHelper(trTreatmentPressure, null, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
      propertiesHelper(trTreatmentPressure, null, tbxTreatmentPressure2, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);
    }
    else if (document.Order.HCPCS == "E0651" && (document.Order.TreatmentPressure1 != "Medium - 60" && document.Order.TreatmentPressure1 != "Low - 40"))
    {
      propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, ddlTreatmentPressure, productOrdering.TreatmentPressure1, "Other");
      propertiesHelper(trTreatmentPressure, null, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    }
    else
    {
      propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, ddlTreatmentPressure, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
      tbxTreatmentPressure1.Style["display"] = "none";
      spnTreatment1Label.Style["display"] = "none";
      spnTreatmentPressureRange.Style["display"] = "none";
    }
    ddlTreatmentPressure.Attributes["onchange"] = "ToggleItemFromDDL($(this), $('#" + tbxTreatmentPressure1.ClientID + "')); ToggleItemFromDDL($(this), $('#" + spnTreatmentPressureRange.ClientID + "'), $('#" + rblHCPCS_E0651.ClientID + "')); ToggleItemFromDDL($(this), $('#" + spnTreatment1Label.ClientID + "'));";

    propertiesHelper(trQuantity, lblQuantityText, tbxQuantity, productOrdering.Quantity, document.Order.Quantity);
    propertiesHelper(trFrequency, lblFrequencyText, ddlFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, ddlDuration, productOrdering.Duration, document.Order.Duration);
    ddlTreatmentPressure.Enabled = false;
    ddlFrequency.Enabled = false;
    ddlDuration.Enabled = false;

    propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, tbxLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);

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

    propertiesHelper(tblApplianceSelection, lblApplianceSelectionText, null, productOrdering.ApplianceSelection, null);
    chkE0667.Text = productOrdering.Appliance_E0667.Label;

    if (document.Order.ApplianceSelection_E0667)
    {
      chkE0667.Checked = true;
      tblLeftRightDetails_E0667.Style["display"] = "";
    }
    chkLeft_E0667.Checked = document.Order.Left_E0667;
    chkRight_E0667.Checked = document.Order.Right_E0667;
    propertiesHelper(trQuantity_E0667, lblQuantityText_E0667, tbxQuantity_E0667, productOrdering.Quantity_E0667, document.Order.Quantity_E0667);
    if (document.Order.LimbsTreatedSimultaneously_E0667.HasValue)
      propertiesHelper(trTreatedSimultaneously_E0667, lblTreatedSimultaneouslyText_E0667, ddlTreatedSimultaneously_E0667, productOrdering.TreatedSimultaneously_E0667, document.Order.LimbsTreatedSimultaneously_E0667.Value ? "Yes" : "No");
    else
      propertiesHelper(trTreatedSimultaneously_E0667, lblTreatedSimultaneouslyText_E0667, ddlTreatedSimultaneously_E0667, productOrdering.TreatedSimultaneously_E0667, "");

    if(chkLeft_E0667.Checked && chkRight_E0667.Checked)
      trTreatedSimultaneously_E0667.Style["display"] = "";

    chkE0667.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblLeftRightDetails_E0667.ClientID + "'));";
    chkLeft_E0667.Attributes["onclick"] = "ToggleSimultaneous($(this), $('#" + chkRight_E0667.ClientID + "'), $('#" + trTreatedSimultaneously_E0667.ClientID + "'), $('#" + tbxQuantity_E0667.ClientID + "'));";
    chkRight_E0667.Attributes["onclick"] = "ToggleSimultaneous($(this), $('#" + chkLeft_E0667.ClientID + "'), $('#" + trTreatedSimultaneously_E0667.ClientID + "'), $('#" + tbxQuantity_E0667.ClientID + "'));";
  
    chkE0668.Text = productOrdering.Appliance_E0668.Label;

    if (document.Order.ApplianceSelection_E0668)
    {
      chkE0668.Checked = true;
      tblLeftRightDetails_E0668.Style["display"] = "";
    }
    chkLeft_E0668.Checked = document.Order.Left_E0668;
    chkRight_E0668.Checked = document.Order.Right_E0668;
    propertiesHelper(trQuantity_E0668, lblQuantityText_E0668, tbxQuantity_E0668, productOrdering.Quantity_E0668, document.Order.Quantity_E0668);
    if (document.Order.LimbsTreatedSimultaneously_E0668.HasValue)
      propertiesHelper(trTreatedSimultaneously_E0668, lblTreatedSimultaneouslyText_E0668, ddlTreatedSimultaneously_E0668, productOrdering.TreatedSimultaneously_E0668, document.Order.LimbsTreatedSimultaneously_E0668.Value ? "Yes" : "No");
    else
      propertiesHelper(trTreatedSimultaneously_E0668, lblTreatedSimultaneouslyText_E0668, ddlTreatedSimultaneously_E0668, productOrdering.TreatedSimultaneously_E0668, "");

    if (chkLeft_E0668.Checked && chkRight_E0668.Checked)
      trTreatedSimultaneously_E0668.Style["display"] = "";

    chkE0668.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblLeftRightDetails_E0668.ClientID + "'));";
    chkLeft_E0668.Attributes["onclick"] = "ToggleSimultaneous($(this), $('#" + chkRight_E0668.ClientID + "'), $('#" + trTreatedSimultaneously_E0668.ClientID + "'), $('#" + tbxQuantity_E0668.ClientID + "'));";
    chkRight_E0668.Attributes["onclick"] = "ToggleSimultaneous($(this), $('#" + chkLeft_E0668.ClientID + "'), $('#" + trTreatedSimultaneously_E0668.ClientID + "'), $('#" + tbxQuantity_E0668.ClientID + "'));";

    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
    {
      tbxAdditionalProductsDetails.Text = document.Order.AdditionalProducts;
      trAdditionalProductsDetails.Style["display"] = "";
    }

    chkPumpWithoutSupervision.Checked = document.Order.PumpWithoutSupervision;
    chkPumpWithoutSupervision.Attributes["onclick"] = "ToggleItemFromNoneCheckbox($(this), $('#" + spnPumpWithoutSupervisionWarning.ClientID + "'));";
    if (!document.Order.PumpWithoutSupervision)
      spnPumpWithoutSupervisionWarning.Style["display"] = "";
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    if (rblHCPCS_E0651.Checked)
      document.Order.HCPCS = "E0651";
    else if (rblHCPCS_E0652.Checked)
      document.Order.HCPCS = "E0652";

    document.Order.Frequency = ddlFrequency.SelectedValue;
    document.Order.Duration = ddlDuration.SelectedValue;
    if (ddlTreatmentPressure.SelectedValue == "Other" && document.Order.HCPCS == "E0652")
    {
      document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
      document.Order.TreatmentPressure2 = tbxTreatmentPressure2.Text;
    }
    else if (ddlTreatmentPressure.SelectedValue == "Other" && document.Order.HCPCS == "E0651")
    {
      document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
    }
    else
    {
      document.Order.TreatmentPressure1 = ddlTreatmentPressure.SelectedValue;
    }

    document.Order.Quantity = tbxQuantity.Text;
    document.Order.LengthOfNecessity = tbxLengthOfNecessity.Text;

    if (chkE0667.Checked)
    {
      document.Order.ApplianceSelection_E0667 = true;

      document.Order.Left_E0667 = chkLeft_E0667.Checked;
      document.Order.Right_E0667 = chkRight_E0667.Checked;
      document.Order.Quantity_E0667 = tbxQuantity_E0667.Text;
      if (chkLeft_E0667.Checked && chkRight_E0667.Checked && ddlTreatedSimultaneously_E0667.SelectedItem != null && !String.IsNullOrEmpty(ddlTreatedSimultaneously_E0667.SelectedItem.Text))
        document.Order.LimbsTreatedSimultaneously_E0667 = ddlTreatedSimultaneously_E0667.SelectedItem.Text == "Yes";
    }
    if (chkE0668.Checked)
    {
      document.Order.ApplianceSelection_E0668 = true;

      document.Order.Left_E0668 = chkLeft_E0668.Checked;
      document.Order.Right_E0668 = chkRight_E0668.Checked;
      document.Order.Quantity_E0668 = tbxQuantity_E0668.Text;
      if (chkLeft_E0668.Checked && chkRight_E0668.Checked && ddlTreatedSimultaneously_E0668.SelectedItem != null && !String.IsNullOrEmpty(ddlTreatedSimultaneously_E0668.SelectedItem.Text))
        document.Order.LimbsTreatedSimultaneously_E0668 = ddlTreatedSimultaneously_E0668.SelectedItem.Text == "Yes";
    }

    if (ddlAdditionalProducts.SelectedItem != null && !String.IsNullOrEmpty(ddlAdditionalProducts.SelectedItem.Text))
      document.Order.HasAdditionalProducts = ddlAdditionalProducts.SelectedItem.Text == "Yes";
    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
      document.Order.AdditionalProducts = tbxAdditionalProductsDetails.Text;

    document.Order.PumpWithoutSupervision = chkPumpWithoutSupervision.Checked;

    return document;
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
}