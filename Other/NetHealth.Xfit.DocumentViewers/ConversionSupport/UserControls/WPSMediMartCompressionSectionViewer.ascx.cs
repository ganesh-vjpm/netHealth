using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;


namespace WebApplication.UserControls
{
    public partial class WPSMediMartCompressionSectionViewer : NetHealthUserControl
    {
        protected string CompressionMeasurementUnit = "";

        public void BuildCompressionSection(WPSMasterEditorProperties vendorProperties, WPSVendorOrderDocument Document)
        {
            CompressionMeasurementUnit = "(cm)";

            // Compression Measurements
            WPSCompressionMeasurementsSection cm = vendorProperties.Compression.CompressionMeasurements;
            tblCompressionMeasurementsUnitOfMeasure.Visible = false;
            lblCustomGarmentNotification.Visible = true;
            cbIsCustomGarmentCompression.Visible = false;
            cbIsCustomGarmentCompression.Enabled = false;
            lblCompressionDetailsText.Text = "Compression Measurements: Details";
            if (Document.CompressionMeasurements.IsOrderForCompressionGarment != null)
            {

                tblCompressionMeasurementsUnitOfMeasure.Visible = true;
                propertiesHelper(trCompressionMeasurementsUnitOfMeasureSection, lblIncludeCompressionOrderText, lblIncludeCompressionOrder, cm.IsOrderForCompressionGarment, intermediatePropertiesHelper(vendorProperties.Compression.CompressionMeasurements.IsOrderForCompressionGarment, YesNo(Document.CompressionMeasurements.IsOrderForCompressionGarment)));
            }

           
            propertiesHelper(trIsCustomGarmentCompression, lblIsCustomGarmentCompression, cbIsCustomGarmentCompression, cm.IsCustomGarmentCompression, vendorProperties.Compression.CompressionMeasurements.IsCustomGarmentCompression.ToString());
            if (Document.CompressionMeasurements.IsCustomGarmentCompression)
            {
                cbIsCustomGarmentCompression.Checked = true;
                cbIsCustomGarmentCompression.Visible = true;
                lblCustomGarmentNotification.Visible = false;
                
            }


            if (lblIncludeCompressionOrder.Text == "Yes")
                {
                    propertiesHelper(trRightAnkleMeasurement, lblRightAnkleMeasurementText, lblRightAnkleMeasurement, cm.RightAnkleMeasurement, intermediatePropertiesHelper(cm.RightAnkleMeasurement, Document.CompressionMeasurements.RightAnkleMeasurement.ToString()));
                    propertiesHelper(trRightCalfMeasurement, lblRightCalfMeasurementText, lblRightCalfMeasurement, cm.RightCalfMeasurement, intermediatePropertiesHelper(cm.RightCalfMeasurement, Document.CompressionMeasurements.RightCalfMeasurement.ToString()));
                    propertiesHelper(trRightLengthOfHeelToKnee, lblRightLengthOfHeelToKneeText, lblRightLengthOfHeelToKnee, cm.RightLengthOfHeelToKnee, Document.CompressionMeasurements.RightLengthOfHeelToKnee.ToString());

                    propertiesHelper(trLeftAnkleMeasurement, lblLeftAnkleMeasurementText, lblLeftAnkleMeasurement, cm.LeftAnkleMeasurement, intermediatePropertiesHelper(cm.LeftAnkleMeasurement, Document.CompressionMeasurements.LeftAnkleMeasurement.ToString()));
                    propertiesHelper(trLeftCalfMeasurement, lblLeftCalfMeasurementText, lblLeftCalfMeasurement, cm.LeftCalfMeasurement, intermediatePropertiesHelper(cm.LeftCalfMeasurement, Document.CompressionMeasurements.LeftCalfMeasurement.ToString()));
                    propertiesHelper(trLeftLengthOfHeelToKnee, lblLeftLengthOfHeelToKneeText, lblLeftLengthOfHeelToKnee, cm.LeftLengthOfHeelToKnee, Document.CompressionMeasurements.LeftLengthOfHeelToKnee.ToString());
                    propertiesHelper(trCompressionMmHg, lblCompressionMmHgText, lblCompressionMmHg, cm.CompressionMmHg,
                    intermediatePropertiesHelper(cm.CompressionMmHg, Document.CompressionMeasurements.CompressionMmHg));
                }
                else
                    tblCompressionMeasurements.Visible = false;
        }

        private void propertiesHelper(HtmlTableRow tr, WebControl labelctrl, WebControl datactrl, WPSField field, string data)
        {
            tr.Visible = field.Enabled;
            if (labelctrl is ITextControl && field.Label.HasValue())
                ((ITextControl)labelctrl).Text = field.Label;
            if (datactrl is ITextControl && data.HasValue())
                ((ITextControl)datactrl).Text = data;
        }

        private string intermediatePropertiesHelper(WPSField field, string data)
        {
            return data.HasValue() ? data : field.DropDownDefault;
        }

        private string YesNo(int? x)
        {
            if (x == null) return string.Empty;
            return (x == 1) ? "Yes" : "No";
        }
    }
}