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

public partial class UserControls_CompressionMDSOrderingSectionViewer : NetHealthUserControl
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

        if (document.Order.DoNotSubstitute)
        {
            imgDoNotSubstitute.ImageUrl = checkbox_checked;
        }
        if(document.Order.VenaPro)
        {
            imgVenaPro.ImageUrl = checkbox_checked;
            tblVenaProSerialNumber.Style["display"] = "";
            lblVenaProSerialNumber.Text = document.Order.VenaProSerialNumber;
        }
        if (document.Order.OtherIPCDevice)
        {
            imgOtherIPCDevice.ImageUrl = checkbox_checked;
            tblOtherIPCDeviceSerialNumber.Style["display"] = "";
            lblOtherIPCDeviceSerialNumber.Text = document.Order.OtherIPCDeviceSerialNumber;
        }
        if (document.Order.OtherMDS)
        {
            imgOtherMDS.ImageUrl = checkbox_checked;
            lblOtherMDSSpecify.Style["display"] = "";
            lblOtherMDSSpecify.Text = document.Order.OtherMDSSpecify;
            tblOtherMDSSerialNumber.Style["display"] = "";
            lblOtherMDSSerialNumber.Text = document.Order.OtherMDSSerialNumber;
        }

        if (document.Order.AeroWrap)
        {
            tdCompressionMeasurementsLeft.Style["padding-left"] = "75px";
            imgAeroWrap.ImageUrl = checkbox_checked;
            lblAeroWrapQuantity.Text = document.Order.AeroWrapQuantity.ToString();

            lblGarmentLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftAnkleMeasurement);
            lblGarmentLeftCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftCalfMeasurement);
            lblGarmentLeftFootMeasurement.Text = Formatting.NullableFloatToString(document.Order.LeftFootMeasurement);
            tblCompressionMeasurementsRight.Visible = false;
            trAeroWrapQuantity.Visible = true;
            if (document.Order.AeroWrapQuantity == 2)
            {
                tblCompressionMeasurementsRight.Visible = true;
                lblGarmentRightAnkleMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightAnkleMeasurement);
                lblGarmentRightCalfMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightCalfMeasurement);
                lblGarmentRightFootMeasurement.Text = Formatting.NullableFloatToString(document.Order.RightFootMeasurement);
            }
                
        }
        else
        {
            trCompressionMeasurements.Visible = false;
            trAeroWrapQuantity.Visible = false;
        }

    }
}