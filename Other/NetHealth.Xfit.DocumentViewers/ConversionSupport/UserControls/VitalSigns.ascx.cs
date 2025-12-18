using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class UserControls_VitalSigns : NetHealthUserControl
{
  public DocumentProperties documentProperties { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
      if (this.documentProperties != null)
        RenderVitalSigns(this.documentProperties);
      else
        cgVitals.Visible = false;
    }

    private void RenderVitalSigns(DocumentProperties Properties)
    {
      if (CurrentFacility.Settings.HasSetting("Vitalsigns"))
      {
        VitalSignsDocument vsDocument = DocumentLibrary.Find<VitalSignsDocument>(Properties.Patient.ID.Value, Properties.VisitID.Value);
        trPulseOximetry.Visible = false;
        if (CurrentFacility.Settings.HasSetting("PulseOximetry"))
        {
            trPulseOximetry.Visible = true;
        }

        if (vsDocument != null)
        {
          lblPulse.Text = vsDocument.VSPulse;
          lblBloodPressure.Text = vsDocument.BloodPressure;
          lblUnableToObtainBP.Text = vsDocument.UnableToObtainBPText;
          lblRespiratoryRate.Text = vsDocument.RespRate;
          lblTemp.Text = vsDocument.VSTemperature;
          lblBloodGlucose.Text = vsDocument.Glucose;
          lblHeight.Text = vsDocument.Height;
          lblWeight.Text = Formatting.NullableFloatToString(vsDocument.Weight);
          lblPulseOximetry.Text = Formatting.NullableFloatToString(vsDocument.PulseOximetry);

          if (vsDocument.BMI.HasValue)
            lblBMI.Text = vsDocument.BMI.Value.ToString();
          else
            lblBMI.Text = "";

          if (vsDocument.HeightMetric.HasValue)
              lblMetricHeightConverted.Text = vsDocument.HeightMetric.Value.ToString();
          else
              lblMetricHeightConverted.Text = "";
          if (vsDocument.WeightMetric.HasValue)
              lblMetricWeightConverted.Text = vsDocument.WeightMetric.Value.ToString();
          else
              lblMetricWeightConverted.Text = "";
          if (vsDocument.VSTemperatureMetric.HasValue)
              lblMetricTempConverted.Text = vsDocument.VSTemperatureMetric.Value.ToString();
          else
              lblMetricTempConverted.Text = "";

          if (CurrentFacility.Settings.HasSetting("VitalSignsInhaledOxygenConcentration"))
          {
            trInhaledOxygenConcentrationFiO2.Visible = true;
            lblInhaledOxygenConcentrationFiO2.Text = Formatting.NullableFloatToString(vsDocument.InhaledOxygenConcentrationFractionInspiredPercent);
            trInhaledOxygenConcentrationLMin.Visible = true;
            lblInhaledOxygenConcentrationLMin.Text = Formatting.NullableFloatToString(vsDocument.InhaledOxygenConcentrationLitersPerMinute);
          }
        }
      }
      else
      {
        cgVitals.Visible = false;
      }
    }
}