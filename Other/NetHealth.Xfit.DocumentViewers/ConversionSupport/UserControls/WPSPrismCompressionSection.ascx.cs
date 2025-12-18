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


public partial class UserControls_WPSPrismCompressionSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected string MeasurementUnit = "";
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

    document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";    

    return document;
  }

  public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
  {
    if (!document.Properties.DocumentID.HasValue)
      PrePopulateDocument(vendor, document);

    cgCompressionMeasurements.Title = vendor.Compression.Section.Label;

    WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

    lblCompressionMeasurementsNotification.Visible = cm.CompressionMeasurementsNotification.Enabled;
    lblCompressionMeasurementsNotification.Text = cm.CompressionMeasurementsNotification.Label;

    trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
    lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

    string rightAnkleMeasurement = ""; 
    string rightCalfMeasurement = "";
    string rightLengthOfHeelToKnee = "";
         
    rightAnkleMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightAnkleMeasurement);
    rightCalfMeasurement = Formatting.NullableFloatToString(document.CompressionMeasurements.RightCalfMeasurement);
    rightLengthOfHeelToKnee = Formatting.NullableFloatToString(document.CompressionMeasurements.RightLengthOfHeelToKnee);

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
         
    propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurement, tbxLeftAnkleMeasurement, cm.LeftAnkleMeasurement, leftAnkleMeasurement);
    propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurement, tbxLeftCalfMeasurement, cm.LeftCalfMeasurement, leftCalfMeasurement);
    propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKnee, tbxLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, leftLengthOfHeelToKnee);

    lblCompressionMeasurementsUnitOfMeasure.Text = vendor.Compression.CompressionMeasurements.UnitOfMeasure.Label;
    propertiesHelper(trCompressionMmHg, lblCompressionMmHg, ddlCompressionMmHg, cm.CompressionMmHg, document.CompressionMeasurements.CompressionMmHg);
    propertiesHelper(trProductTypeOrBrandName, lblProductTypeOrBrandName, tbxProductTypeOrBrandName, cm.ProductTypeOrBrandName, document.CompressionMeasurements.ProductTypeOrBrandName);
    if (document.CompressionMeasurements.CompressionMeasurementUnit.Equals("(cm)") || document.CompressionMeasurements.CompressionMeasurementUnit.Equals("(centimeters)"))
    {
        rbCentimeters.Checked = true;
    }
    else
    {
        rbInches.Checked = true;
    }       
  }

  public WPSVendorOrderDocument SaveProductCompressionGarmentsSection(WPSVendorOrderDocument document, WPSMasterEditorProperties vendorProperties)
  {
    document.CompressionMeasurements.CompressionMeasurementUnit = rbCentimeters.Checked ? "(cm)" : "(in)";

    document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

    document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
    document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
    document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
    document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
    document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
    document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);
    document.CompressionMeasurements.CompressionMmHg = ddlCompressionMmHg.SelectedValue;
    document.CompressionMeasurements.ProductTypeOrBrandName = tbxProductTypeOrBrandName.Text;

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