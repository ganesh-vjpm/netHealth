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


public partial class UserControls_WPSBioHorizonCompressionSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected string MeasurementUnit = "";
  protected string CompressionMeasurementUnit = "";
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

    lowerExtremity = DocumentLibrary.Find<LowerExtremityDocument>(document.Properties.Patient.ID.Value, ApplicationContext.AdmissionDate.Value, ApplicationContext.VisitDate.Value);
    
    if (lowerExtremity != null && document.CompressionWrap.None)
    {
      document.CompressionMeasurements.UseCentimeters = lowerExtremity.UseCentimeters;

      document.CompressionMeasurements.RightAnkleMeasurement = lowerExtremity.RightAnkleMeasurement;
      document.CompressionMeasurements.LeftAnkleMeasurement = lowerExtremity.LeftAnkleMeasurement;
      document.CompressionMeasurements.RightCalfMeasurement = lowerExtremity.RightCalfMeasurement;
      document.CompressionMeasurements.LeftCalfMeasurement = lowerExtremity.LeftCalfMeasurement;
    }

    if (String.IsNullOrEmpty(document.CompressionMeasurements.CompressionMeasurementUnit))
      CompressionMeasurementUnit = "(cm/inch)";
    else if (CurrentFacility.Settings.UseCentimeters)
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

   
    rbA6545.Text = vendor.Compression.CompressionWrap.A6545.Label;
    rbA6545.Checked = document.CompressionWrap.A6545;
    rbA6545.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tblCompressionWrapProducts.ClientID + "')); ToggleItemFromCheckbox($(this), $('#" + trCircAidMediJuxtaLite.ClientID + "'));" +
                                    "ToggleItemFromNoneCheckbox($(this), $('#" + trMediUlcerKit.ClientID + "')); $('#" + chkCircAidMediJuxtaLite.ClientID + "').attr('checked', 'checked');" +
                                    "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "'));";
    rbA6531.Text = vendor.Compression.CompressionWrap.A6531.Label;
    rbA6531.Checked = document.CompressionWrap.A6531;
    rbA6531.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tblCompressionWrapProducts.ClientID + "')); ToggleItemFromNoneCheckbox($(this), $('#" + trCircAidMediJuxtaLite.ClientID + "'));" +
                                    "ToggleItemFromCheckbox($(this), $('#" + trMediUlcerKit.ClientID + "')); $('#" + chkMediUlcerKit.ClientID + "').attr('checked', 'checked');" +
                                    "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "'));";
    rbNone.Text = vendor.Compression.CompressionWrap.None.Label;
    rbNone.Checked = document.CompressionWrap.None;
    rbNone.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tblCompressionWrapProducts.ClientID + "'));";


    
    chkCircAidMediJuxtaLite.Text = vendor.Compression.CompressionWrap.CircAidMediJuxtaLite.Label;
    chkCircAidMediJuxtaLite.Checked = document.CompressionWrap.CircAidMediJuxtaLite;
    chkCircAidMediJuxtaLite.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "')); ToggleCompressionWrapProducts($(this));";
   
    chkMediUlcerKit.Text = vendor.Compression.CompressionWrap.MediUlcerKit.Label;
    chkMediUlcerKit.Checked = document.CompressionWrap.MediUlcerKit;
    chkMediUlcerKit.Attributes["onclick"] = "ToggleItemFromCheckbox($(this), $('#" + tblCompressionMeasurements.ClientID + "')); ToggleCompressionWrapProducts($(this));";

    if (!rbA6545.Checked && !rbA6531.Checked)
    {
      rbNone.Checked = true;
      tblCompressionWrapProducts.Style["display"] = "none";
    }
    else if (rbA6545.Checked)
    {
      trMediUlcerKit.Style["display"] = "none";
    }
    else if (rbA6531.Checked)
    {
      trCircAidMediJuxtaLite.Style["display"] = "none";
    }

    if (!chkCircAidMediJuxtaLite.Checked && !chkMediUlcerKit.Checked)
      tblCompressionMeasurements.Style["display"] = "none";

    WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

     
    tdCompressionMeasurementsLeft.Style["padding-left"] = "75px;";

    trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
    lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

    string rightAnkleMeasurement = ""; 
    string rightCalfMeasurement = "";
    string rightLengthOfHeelToKnee = "";

    rightAnkleMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightAnkleMeasurement);
    rightCalfMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightCalfMeasurement);
    rightLengthOfHeelToKnee = Formatting.NullableFloatToString(document.CompressionMeasurements.RightLengthOfHeelToKnee);
         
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
         
    leftAnkleMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftAnkleMeasurement);
    leftCalfMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftCalfMeasurement);
    leftLengthOfHeelToKnee = Formatting.NullableFloatToString(document.CompressionMeasurements.LeftLengthOfHeelToKnee);
         
    leftAnkleMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftAnkleMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    leftCalfMeasurement = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftCalfMeasurement, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
    leftLengthOfHeelToKnee = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(document.CompressionMeasurements.LeftLengthOfHeelToKnee, document.CompressionMeasurements.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));

    propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
    propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
    propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);     
  }

  public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
  {
    if (!String.IsNullOrEmpty(hdnCompressionMeasurementUnit.Value))
      document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;

    bool showMeasurements = false;

   
    document.CompressionWrap.A6545 = rbA6545.Checked;
    document.CompressionWrap.A6531 = rbA6531.Checked;
    document.CompressionWrap.None = rbNone.Checked;

    document.CompressionWrap.CircAidMediJuxtaLite = chkCircAidMediJuxtaLite.Checked;
    document.CompressionWrap.MediUlcerKit = chkMediUlcerKit.Checked;

    if (document.CompressionWrap.CircAidMediJuxtaLite || document.CompressionWrap.MediUlcerKit)
      showMeasurements = true;

    if (showMeasurements)
    {
      document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

      document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
      document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
      document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
      document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
      document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
      document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
    }

    return document;
  }

  #region Helper Methods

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

  #endregion
}