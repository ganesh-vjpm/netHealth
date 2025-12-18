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


public partial class UserControls_CompressionMedSolOrderingSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected readonly int AdditionalProductsCharacterCount = 150;
  protected string MeasurementUnit = "";

  private CompressionVendorOrderDocument PrePopulateDocument(CompressionVendorOrderDocument document)
  {
    #region Lower Extremity Assessment
    
    LowerExtremityDocument leaDocument = DocumentLibrary.Select<LowerExtremityDocument>(ApplicationContext.PatientID.Value, ApplicationContext.AdmissionDate.Value, ApplicationContext.VisitDate.Value)
                                                        .Where(lea => lea.CalfMeasurementFrom.HasValue() || lea.CalfPointOfMeasurement.HasValue || lea.LeftCalfMeasurement.HasValue || lea.RightCalfMeasurement.HasValue ||
                                                                      lea.AnkleMeasurementFrom.HasValue() || lea.AnklePointOfMeasurement.HasValue || lea.LeftAnkleMeasurement.HasValue || lea.RightAnkleMeasurement.HasValue ||
                                                                      lea.FootMeasurementFrom.HasValue() || lea.FootPointOfMeasurement.HasValue || lea.LeftFootMeasurement.HasValue || lea.RightFootMeasurement.HasValue)
                                                        .FirstOrDefault();
    if (leaDocument != null)
    {
      document.Order.HasLEA = true;
      document.Order.UseCentimeters = leaDocument.UseCentimeters;

      document.Order.CalfMeasurementFrom = leaDocument.CalfMeasurementFrom;
      document.Order.CalfPointOfMeasurement = leaDocument.CalfPointOfMeasurement;
      document.Order.LeftCalfMeasurement = leaDocument.LeftCalfMeasurement;
      document.Order.RightCalfMeasurement = leaDocument.RightCalfMeasurement;

      document.Order.AnkleMeasurementFrom = leaDocument.AnkleMeasurementFrom;
      document.Order.AnklePointOfMeasurement = leaDocument.AnklePointOfMeasurement;
      document.Order.LeftAnkleMeasurement = leaDocument.LeftAnkleMeasurement;
      document.Order.RightAnkleMeasurement = leaDocument.RightAnkleMeasurement;

      document.Order.FootMeasurementFrom = leaDocument.FootMeasurementFrom;
      document.Order.FootPointOfMeasurement = leaDocument.FootPointOfMeasurement;
      document.Order.LeftFootMeasurement = leaDocument.LeftFootMeasurement;
      document.Order.RightFootMeasurement = leaDocument.RightFootMeasurement;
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

    #region Pneumatic Pump Information
    
    propertiesHelper(trHCPCS, lblHCPCSText, null, productOrdering.HCPCS, null);
    if (productOrdering.VenousLymphaticPump.Enabled)
      this.rblVenousLymphatic.Text = productOrdering.VenousLymphaticPump.Label;
    else
      this.divVenousLymphatic.Visible = false;
    if (productOrdering.ArtAssistPump.Enabled)
      this.rblArtAssist.Text = productOrdering.ArtAssistPump.Label;
    else
      this.divArtAssist.Visible = false;

    rblArtAssist.Attributes["onclick"] = "ToggleHCPCS($(this), false);";
    rblVenousLymphatic.Attributes["onclick"] = "ToggleHCPCS($(this), false);";

    rblArtAssist.Attributes["onclick"] += "MedSol_PumpInformation_Changed($(this));";
    rblVenousLymphatic.Attributes["onclick"] += "MedSol_PumpInformation_Changed($(this));";

    if (document.Order.HCPCS.HasValue())
    {
      switch (document.Order.HCPCS)
      {
        case "VenousLymphatic":
          rblVenousLymphatic.Checked = true;
          tblShoulderAttachment.Style["display"] = "";
          tblNeedsAmputeeCuff.Style["display"] = "none";
          break;
        case "ArtAssist":
          rblArtAssist.Checked = true;
          tblShoulderAttachment.Style["display"] = "none";
          tblNeedsAmputeeCuff.Style["display"] = "";
          break;
      }
    }
    else
    {
      rblVenousLymphatic.Checked = true;
      tblShoulderAttachment.Style["display"] = "";
      tblNeedsAmputeeCuff.Style["display"] = "none";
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

    chkAbdominal.Checked = document.Order.Abdominal;
    chkChest.Checked = document.Order.Chest;

    propertiesHelper(tblShoulderAttachment, lblShoulderAttachmentText, ddlShoulderAttachment, productOrdering.ShoulderAttachment, document.Order.ShoulderAttachment);
    propertiesHelper(tblNeedsAmputeeCuff, lblNeedsAmputeeCuffText, ddlNeedsAmputeeCuff, productOrdering.NeedsAmputeeCuff, document.Order.NeedsAmputeeCuff);

    #endregion

    #region Lower Extremity Measurements
    
    if (document.Order.HasLEA)
    {
      tblLEA.Visible = true;
      hdnHasLEA.Visible = true;
      hdnHasLEA.Value = "true";

      txtCalfPointOfMeasurementReference.Text = document.Order.CalfMeasurementFrom;
      txtCalfPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.CalfPointOfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtLeftCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtRightCalfMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightCalfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

      txtAnklePointOfMeasurementReference.Text = document.Order.AnkleMeasurementFrom;
      txtAnklePointOfMeasurementDistance.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.AnklePointOfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtRightAnkleMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightAnkleMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

      txtFootPointOfMeasurementReference.Text = document.Order.FootMeasurementFrom;
      txtFootPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.FootPointOfMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtLeftFootMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.LeftFootMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
      txtRightFootMeasurement.Text = Formatting.NullableFloatToString(CalculateMeasurementFromHistoricSettings(document.Order.RightFootMeasurement, document.Order.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    }
    else
    {
      propertiesHelper(tblSeverityOfPitting, lblSeverityOfPittingText, ddlSeverityOfPitting, vendor.ProductOrdering.SeverityOfPitting, document.Order.SeverityOfPitting);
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
  }

  public CompressionVendorOrderDocument SaveProductOrderingSection(CompressionVendorOrderDocument document)
  {
    #region Pneumatic Pump Information
    
    if (rblArtAssist.Visible && rblArtAssist.Checked)
    {
      document.Order.HCPCS = "ArtAssist";
      document.Order.NeedsAmputeeCuff = ddlNeedsAmputeeCuff.SelectedValue;
    }
    else if (rblVenousLymphatic.Visible && rblVenousLymphatic.Checked)
    {
      document.Order.HCPCS = "VenousLymphatic";
      document.Order.ShoulderAttachment = ddlShoulderAttachment.SelectedValue;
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
    }
    if (chkArms.Checked)
    {
      document.Order.ArmsLeft = chkArmsLeft.Checked;
      document.Order.ArmsRight = chkArmsRight.Checked;
    }

    document.Order.Abdominal = chkAbdominal.Checked;
    document.Order.Chest = chkChest.Checked;

    #endregion

    #region Lower Extremity Measurements
    
    if (CurrentFacility.Settings.UseCentimeters)
      document.Order.MeasurementUnit = "(cm)";
    else
      document.Order.MeasurementUnit = "(mm)";

    if (hdnHasLEA.Value == "true")
    {
      document.Order.HasLEA = true;
      document.Order.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

      document.Order.CalfMeasurementFrom = txtCalfPointOfMeasurementReference.Text;
      document.Order.CalfPointOfMeasurement = Formatting.ToNullableFloat(txtCalfPointOfMeasurementDistance.Text);
      document.Order.LeftCalfMeasurement = Formatting.ToNullableFloat(txtLeftCalfMeasurement.Text);
      document.Order.RightCalfMeasurement = Formatting.ToNullableFloat(txtRightCalfMeasurement.Text);

      document.Order.AnkleMeasurementFrom = txtAnklePointOfMeasurementReference.Text;
      document.Order.AnklePointOfMeasurement = Formatting.ToNullableFloat(txtAnklePointOfMeasurementDistance.Text);
      document.Order.LeftAnkleMeasurement = Formatting.ToNullableFloat(txtLeftAnkleMeasurement.Text);
      document.Order.RightAnkleMeasurement = Formatting.ToNullableFloat(txtRightAnkleMeasurement.Text);

      document.Order.FootMeasurementFrom = txtFootPointOfMeasurementReference.Text;
      document.Order.FootPointOfMeasurement = Formatting.ToNullableFloat(txtFootPointOfMeasurementDistance.Text);
      document.Order.LeftFootMeasurement = Formatting.ToNullableFloat(txtLeftFootMeasurement.Text);
      document.Order.RightFootMeasurement = Formatting.ToNullableFloat(txtRightFootMeasurement.Text);
    }
    else
      document.Order.SeverityOfPitting = ddlSeverityOfPitting.SelectedValue;

    #endregion

    #region Addtional Products
    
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