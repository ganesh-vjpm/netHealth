using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class UserControls_CompressionLymphacareOrderingSectionViewer : NetHealthUserControl
{
    private string checkbox_checked = "~/images/checkbox_checked.gif";
    protected string MeasurementUnit = "";

    public void BuildOrderingSection(CompressionMasterEditorProperties vendorProperties, CompressionVendorOrderDocument document)
    {
        if (!String.IsNullOrEmpty(document.Order.MeasurementUnit))
        {
            MeasurementUnit = document.Order.MeasurementUnit;
        }
        else
        {
            MeasurementUnit = "(cm/inch)";
        }

        CompressionProductOrderingSection productOrdering = vendorProperties.ProductOrdering;
        lblProductOrderingText.Text = "Product Ordering";
        lblHCPCSText.CssClass = "ProductOrderSubHeading";

        lblHCPCS.Text = document.Order.HCPCS;

        if (document.Order.MFGPreferenceOther == true)
            lblMFGPrefernce.Text = "Other:  " + document.Order.MFGPreference;
        else
            lblMFGPrefernce.Text = document.Order.MFGPreference;

        propertiesHelper(trTreatmentPressureMin, lblTreatmentPressureText, lblTreatmentPressureMin, productOrdering.TreatmentPressure1, document.Order.TreatmentPressure1);
        propertiesHelper(trFrequency, lblFrequencyText, lblFrequency, productOrdering.Frequency, document.Order.Frequency);
        propertiesHelper(trDuration, lblDurationText, lblDuration, productOrdering.Duration, document.Order.Duration);
        lblDurationUnits.Text = productOrdering.DurationUnits.Label;
        if (document.Order.LengthOfNecessity.HasValue())
            propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, document.Order.LengthOfNecessity);
        else
            propertiesHelper(trLengthOfNecessity, lblLengthOfNecessityText, lblLengthOfNecessity, productOrdering.LengthOfNecessity, "&nbsp;&nbsp;&nbsp;&nbsp;");

        propertiesHelper(tblSegmentalAppliances, lblSegmentalAppliancesText, null, productOrdering.SegmentalAppliances, null);
        if (document.Order.LegsLeft)
        {
            imgLegs.ImageUrl = checkbox_checked;
            imgLegsLeft.ImageUrl = checkbox_checked;
        }
        if (document.Order.LegsRight)
        {
            imgLegs.ImageUrl = checkbox_checked;
            imgLegsRight.ImageUrl = checkbox_checked;
        }
        if (document.Order.Bilateral)
        {
            imgLegs.ImageUrl = checkbox_checked;
            imgBilateral.ImageUrl = checkbox_checked;
        }
        if (document.Order.ArmsLeft)
        {
            imgArms.ImageUrl = checkbox_checked;
            imgArmsLeft.ImageUrl = checkbox_checked;
        }
        if (document.Order.ArmsRight)
        {
            imgArms.ImageUrl = checkbox_checked;
            imgArmsRight.ImageUrl = checkbox_checked;
        }
        if (document.Order.Shoulder)
        {
            imgArms.ImageUrl = checkbox_checked;
            imgShoulder.ImageUrl = checkbox_checked;
        }
    }

    private void propertiesHelper(HtmlContainerControl hcc, WebControl labelctrl, WebControl datactrl, CompressionField field, string data, bool imgchecked = false)
    {
        hcc.Visible = field.Enabled;
        if (!field.Enabled)
            return;
        if (labelctrl is ITextControl && field.Label.HasValue())
            ((ITextControl)labelctrl).Text = field.Label;
        if (datactrl is ITextControl)
        {
            if (data.HasValue())
                ((ITextControl)datactrl).Text = data;
            else
                ((ITextControl)datactrl).Text = field.DefaultValue;
        }
        else if (datactrl is Image)
        {
            if (imgchecked)
                (datactrl as Image).ImageUrl = checkbox_checked;
        }
    }
}
