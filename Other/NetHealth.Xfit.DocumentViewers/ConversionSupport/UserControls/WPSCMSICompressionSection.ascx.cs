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


public partial class UserControls_WPSCMSICompressionSection : NetHealthUserControl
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

    document.CompressionWrap.None = true;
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

    rblOpenVenousUlcer.Text = cw.OpenVenousUlcer.Label;

    foreach (var rblValue in cw.OpenVenousUlcer.DropDownValues)
        rblOpenVenousUlcer.Items.Add(new ListItem(rblValue, rblValue));

    if (document.CompressionWrap.OpenVenousUlcer.HasValue())
        rblOpenVenousUlcer.SelectedValue = document.CompressionWrap.OpenVenousUlcer;
    else
      rblOpenVenousUlcer.SelectedValue = "No";

    rbJuxtaLite.Text = cw.JuxtaLite.Label;
    rbJuxtaLite.Checked = document.CompressionWrap.JuxtaLite;
    rbJuxtaLite.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "') );";

    rbMediUlcerKit.Text = cw.MediUlcerKit.Label;
    rbMediUlcerKit.Checked = document.CompressionWrap.MediUlcerKit;
    rbMediUlcerKit.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "') );";

    rbCaralon.Text = cw.Caralon.Label;
    rbCaralon.Checked = document.CompressionWrap.Caralon;
    rbCaralon.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "') );";

    rbFarrowMed.Text = cw.FarrowMed.Label;
    rbFarrowMed.Checked = document.CompressionWrap.FarrowMed;
    rbFarrowMed.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "') );";

    rbJobstUlcerCare.Text = cw.JobstUlcerCare.Label;
    rbJobstUlcerCare.Checked = document.CompressionWrap.JobstUlcerCare;
    rbJobstUlcerCare.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "') );";

    rbAnkletS.Text = cw.AnkletS.Label;
    rbAnkletL.Text = cw.AnkletL.Label;

    if (rbJuxtaLite.Checked)
    {
        divAnklet.Style["display"] = "";
        rbAnkletS.Checked = document.CompressionWrap.AnkletS;
        rbAnkletL.Checked = document.CompressionWrap.AnkletL;
    }
    else
        divAnklet.Style["display"] = "none";
    
    ddlZipper.Items.Add(new ListItem("", ""));
    foreach (var ddValue in cw.Zipper.DropDownValues)
        ddlZipper.Items.Add(new ListItem(ddValue, ddValue));


    if (rbJobstUlcerCare.Checked)
    {
        divZipper.Style["display"] = "";
        ddlZipper.SelectedValue = document.CompressionWrap.Zipper;
    }
    else
        divZipper.Style["display"] = "none";

    rbOther.Text = cw.Other.Label;
    rbOther.Checked = document.CompressionWrap.Other;
    rbOther.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromCheckbox($(this), $('#" + tbxOtherText.ClientID + "'));";
    
    rbNone.Text = cw.None.Label;
    rbNone.Checked = document.CompressionWrap.None;
    rbNone.Attributes["onclick"] = "ToggleCompressionWrap($(this)); ToggleItemFromNoneCheckbox($(this), $('#" + tbxOtherText.ClientID + "'));";

    if (rbOther.Checked)
    {
      tbxOtherText.Style["display"] = "";
      tbxOtherText.Text = document.CompressionWrap.OtherText;
    }
    else
      tbxOtherText.Style["display"] = "none";

    if (rbNone.Checked)
      tblCompressionMeasurements.Style["display"] = "none";

    WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;
     
    tdCompressionMeasurementsLeft.Style["padding-left"] = "75px;";

    trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
    lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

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
       
  }

  public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
  {
    if (!String.IsNullOrEmpty(hdnCompressionMeasurementUnit.Value))
      document.CompressionMeasurements.CompressionMeasurementUnit = hdnCompressionMeasurementUnit.Value;

    bool showMeasurements = false;

    document.CompressionWrap.OpenVenousUlcer = rblOpenVenousUlcer.SelectedValue;
      
    document.CompressionWrap.JuxtaLite = rbJuxtaLite.Checked;
    if (document.CompressionWrap.JuxtaLite)
    {
        document.CompressionWrap.AnkletS = rbAnkletS.Checked;
        document.CompressionWrap.AnkletL = rbAnkletL.Checked;
    }

    document.CompressionWrap.MediUlcerKit = rbMediUlcerKit.Checked;
    document.CompressionWrap.Caralon = rbCaralon.Checked;
    document.CompressionWrap.FarrowMed = rbFarrowMed.Checked;
    document.CompressionWrap.JobstUlcerCare = rbJobstUlcerCare.Checked;
    if (document.CompressionWrap.JobstUlcerCare)
    {
        document.CompressionWrap.Zipper = ddlZipper.SelectedValue;
    }

    document.CompressionWrap.Other = rbOther.Checked;
    if (document.CompressionWrap.Other)
      document.CompressionWrap.OtherText = tbxOtherText.Text;
    document.CompressionWrap.None = rbNone.Checked;

    if (document.CompressionWrap.JuxtaLite || document.CompressionWrap.Other || document.CompressionWrap.FarrowMed || document.CompressionWrap.MediUlcerKit ||
            document.CompressionWrap.Caralon || document.CompressionWrap.JobstUlcerCare)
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