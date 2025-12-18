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


public partial class UserControls_WPSPrestonCompressionSection : NetHealthUserControl
{
  private StringBuilder warningItems = new StringBuilder();
  protected string MeasurementUnit = "";
  protected string CompressionMeasurementUnit = "";


  private WPSVendorOrderDocument PrePopulateDocument(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
  {
    if (CurrentFacility.Settings.UseCentimeters)
      document.CompressionMeasurements.CompressionMeasurementUnit = "(cm)";
    else
      document.CompressionMeasurements.CompressionMeasurementUnit = "(mm)";

    document.CompressionWrap.None = true;

    hdnCompressionMeasurementUnit.Value = document.CompressionMeasurements.CompressionMeasurementUnit;

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "initialLoad", "initial= true;", true);

    return document;
  }

  public void BuildForm(WPSMasterEditorProperties vendor, WPSVendorOrderDocument document)
  {
    if (!document.Properties.DocumentID.HasValue)
    { 
        PrePopulateDocument(vendor, document);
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

    cgCompressionMeasurements.Title = vendor.Compression.Section.Label;

    WPSCompressionMeasurementsSection cm = vendor.Compression.CompressionMeasurements;

    trCompressionMeasurementsRightLegSection.Visible = cm.CompressionMeasurementRightLegSection.Enabled;
    lblCompressionMeasurementsRightLegSection.Text = cm.CompressionMeasurementRightLegSection.Label;

    rbJuxtaLite.Text = vendor.Compression.CompressionWrap.JuxtaLite.Label;
    rbFarrowWrap.Text = vendor.Compression.CompressionWrap.FarrowWrap.Label;
    rbSingleLayerStocking.Text = vendor.Compression.CompressionWrap.SingleLayerStocking.Label;
    rbDualLayerStocking.Text = vendor.Compression.CompressionWrap.DualLayerStocking.Label;
    rbCompreFlexLITE.Text = vendor.Compression.CompressionWrap.CompreFlexLITE.Label;
    rbOther.Text = vendor.Compression.CompressionWrap.Other.Label;
    rbNone.Text = vendor.Compression.CompressionWrap.None.Label;
    lblDualLayerJuxaLite.Text = vendor.Compression.CompressionWrap.JuxtaLiteDualLayer.Label;
    lblFarrowWrap.Text = vendor.Compression.CompressionWrap.CompreFlexLITEDualLayer.Label;
    lblCompreFlexLITE.Text = vendor.Compression.CompressionWrap.CompreFlexLITEDualLayer.Label;
    lblDualLayerOther.Text = vendor.Compression.CompressionWrap.OtherDualLayer.Label;


    rbJuxtaLite.Checked = document.CompressionWrap.JuxtaLite;
    ddlDualLayerJuxaLite.SelectedValue = Formatting.NullableIntToString(document.CompressionWrap.JuxtaLiteDualLayer);
    rbFarrowWrap.Checked = document.CompressionWrap.FarrowWrap;
    ddlFarrowWrap.SelectedValue = Formatting.NullableIntToString(document.CompressionWrap.FarrowWrapDualLayer);
    rbSingleLayerStocking.Checked = document.CompressionWrap.SingleLayerStocking;
    rbDualLayerStocking.Checked = document.CompressionWrap.DualLayerStocking;
    rbCompreFlexLITE.Checked = document.CompressionWrap.CompreFlexLITE;
    ddlCompreFlexLITE.SelectedValue = Formatting.NullableIntToString(document.CompressionWrap.CompreFlexLITEDualLayer);
    rbOther.Checked = document.CompressionWrap.Other;
    txtOther.Text = document.CompressionWrap.OtherText;
    ddlDualLayerOther.SelectedValue = Formatting.NullableIntToString(document.CompressionWrap.OtherDualLayer);
    rbNone.Checked = document.CompressionWrap.None;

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

    document.CompressionMeasurements.UseCentimeters = CurrentFacility.Settings.UseCentimeters;

        document.CompressionWrap.JuxtaLite = rbJuxtaLite.Checked;
        document.CompressionWrap.JuxtaLiteDualLayer = Formatting.ToNullableInt(ddlDualLayerJuxaLite.SelectedValue);
        document.CompressionWrap.FarrowWrap = rbFarrowWrap.Checked;
        document.CompressionWrap.FarrowWrapDualLayer = Formatting.ToNullableInt(ddlFarrowWrap.SelectedValue);
        document.CompressionWrap.SingleLayerStocking = rbSingleLayerStocking.Checked;
        document.CompressionWrap.DualLayerStocking = rbDualLayerStocking.Checked;
        document.CompressionWrap.CompreFlexLITE = rbCompreFlexLITE.Checked;
        document.CompressionWrap.CompreFlexLITEDualLayer = Formatting.ToNullableInt(ddlCompreFlexLITE.SelectedValue);
        document.CompressionWrap.Other = rbOther.Checked;
        document.CompressionWrap.OtherText = txtOther.Text.Sanitize();
        document.CompressionWrap.OtherDualLayer = Formatting.ToNullableInt(ddlDualLayerOther.SelectedValue);
        document.CompressionWrap.None = rbNone.Checked;

        document.CompressionMeasurements.RightAnkleMeasurement = Formatting.ToNullableFloat(tbxRightAnkleMeasurement.Text);
    document.CompressionMeasurements.LeftAnkleMeasurement = Formatting.ToNullableFloat(tbxLeftAnkleMeasurement.Text);
    document.CompressionMeasurements.RightCalfMeasurement = Formatting.ToNullableFloat(tbxRightCalfMeasurement.Text);
    document.CompressionMeasurements.LeftCalfMeasurement = Formatting.ToNullableFloat(tbxLeftCalfMeasurement.Text);
    document.CompressionMeasurements.RightLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxRightLengthOfHeelToKnee.Text);
    document.CompressionMeasurements.LeftLengthOfHeelToKnee = Formatting.ToNullableFloat(tbxLeftLengthOfHeelToKnee.Text);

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