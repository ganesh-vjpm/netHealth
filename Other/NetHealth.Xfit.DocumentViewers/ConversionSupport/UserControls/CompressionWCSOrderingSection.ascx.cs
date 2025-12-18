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


public partial class UserControls_CompressionWCSOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();

  public void BuildForm(CompressionMasterEditorProperties vendor, CompressionVendorOrderDocument document)
  {
    CompressionProductOrderingSection productOrdering = vendor.ProductOrdering;

    divLifetimeMessage.InnerText = "99 months = lifetime purchase";

    propertiesHelper(trDevice, lblDeviceText, tbxDevice, productOrdering.Device, document.Order.Device);
    propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);
    rblHCPCS_Unsure.Text = productOrdering.HCPCS_Unsure.Label;
    lblHCPCS_Message.Text = productOrdering.HCPCS_Message.Label;
    rblHCPCS_E0650.Text = productOrdering.HCPCS_E0650.Label;
    rblHCPCS_E0651.Text = productOrdering.HCPCS_E0651.Label;
    rblHCPCS_E0652.Text = productOrdering.HCPCS_E0652.Label;

    rblHCPCS_Unsure.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0650.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0651.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblHCPCS_E0652.Attributes["onclick"] = "ToggleHCPCS($(this), false);";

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
      }
    }
    else
    {
      rblHCPCS_Unsure.Checked = true;
    }

    propertiesHelper(trTreatmentPressure, lblTreatmentPressureText, tbxTreatmentPressure1, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
    propertiesHelper(trTreatmentPressure, null, tbxTreatmentPressure2, productOrdering.TreatmentPressure2, document.Order.TreatmentPressure2);

    propertiesHelper(trFrequency, lblFrequencyText, tbxFrequency, productOrdering.Frequency, document.Order.Frequency);
    propertiesHelper(trDuration, lblDurationText, tbxDuration, productOrdering.Duration, document.Order.Duration);

    lblDurationUnits.Text = productOrdering.DurationUnits.Label;

    propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, tbxLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
    propertiesHelper(tblSegmentalAppliances, lblSegmentalAppliancesText, null, productOrdering.SegmentalAppliances, null);
    chkLegs.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divLegs.ClientID + "'));";
    if (document.Order.LegsLeft || document.Order.LegsRight)
    {
      chkLegs.Checked = true;
      divLegs.Style["display"] = "";
    }
    chkLegsLeft.Checked = document.Order.LegsLeft;
    chkLegsRight.Checked = document.Order.LegsRight;
    chkArms.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + divArms.ClientID + "'));";
    if (document.Order.ArmsLeft || document.Order.ArmsRight)
    {
      chkArms.Checked = true;
      divArms.Style["display"] = "";
    }
    chkArmsLeft.Checked = document.Order.ArmsLeft;
    chkArmsRight.Checked = document.Order.ArmsRight;

    propertiesHelper(tblShoulderAttachment, lblShoulderAttachmentText, ddlShoulderAttachment, productOrdering.ShoulderAttachment, document.Order.ShoulderAttachment);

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


    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
    {
      tbxAdditionalProductsDetails.Text = document.Order.AdditionalProducts;
      trAdditionalProductsDetails.Style["display"] = "";
    }
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    document.Order.Device = tbxDevice.Text;
    if (rblHCPCS_Unsure.Visible && rblHCPCS_Unsure.Checked)
      document.Order.HCPCS = "Unsure";
    else if (rblHCPCS_E0650.Checked)
      document.Order.HCPCS = "E0650";
    else if (rblHCPCS_E0651.Checked)
      document.Order.HCPCS = "E0651";
    else if (rblHCPCS_E0652.Checked)
      document.Order.HCPCS = "E0652";
    document.Order.TreatmentPressure1 = tbxTreatmentPressure1.Text;
    document.Order.TreatmentPressure2 = tbxTreatmentPressure2.Text;
    document.Order.Frequency = tbxFrequency.Text;
    document.Order.Duration = tbxDuration.Text;
    document.Order.LengthOfNecessity = tbxLengthOfNecessity.Text;
    if (chkLegs.Checked)
    {
      document.Order.LegsLeft = chkLegsLeft.Checked;
      document.Order.LegsRight = chkLegsRight.Checked;
    }
    if (chkArms.Checked)
    {
      document.Order.ArmsLeft = chkArmsLeft.Checked;
      document.Order.ArmsRight = chkArmsRight.Checked;
    }

    document.Order.ShoulderAttachment = ddlShoulderAttachment.SelectedValue;
    if (ddlAdditionalProducts.SelectedItem != null && !String.IsNullOrEmpty(ddlAdditionalProducts.SelectedItem.Text))
      document.Order.HasAdditionalProducts = ddlAdditionalProducts.SelectedItem.Text == "Yes";
    if (document.Order.HasAdditionalProducts.HasValue && document.Order.HasAdditionalProducts.Value)
      document.Order.AdditionalProducts = tbxAdditionalProductsDetails.Text;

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