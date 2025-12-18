using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using FacilitySettings = NetHealth.AccessControl.FacilitySettings;

public partial class DocumentViewers_VitalSignsDocumentViewer : DocumentViewer<VitalSignsDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!DocumentSettings.HasSetting("VitalsTimeTaken"))
        {
            trTimeTaken.Visible = false;
        }

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
        if (DocumentSettings["GlucloseReferenceRange"].HasValue() && !DocumentSettings.HasSetting(FacilitySettings.REDOC))
        {
            trReferenceRange.Visible = true;
            lblReferenceRange.Text = DocumentSettings["GlucloseReferenceRange"];
        }

        if (DocumentSettings.HasSetting(FacilitySettings.REDOC))
        {
            trTemperature.Visible = false;
            trTemperatureMetric.Visible = false;
            trCapillaryBloodGlucose.Visible = false;
        }
        if (DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS) && Document.HomeCare.HasValue)
        {
            if (Document.HomeCare.Value || CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            {
                trHomeCare.Visible = true;
            }
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblBloodPressure.Text = Document.BloodPressure.Sanitize();
        lblCapillaryBloodGlucose.Text = Document.Glucose.Sanitize();
        lblHeight.Text = Document.Height.Sanitize();
        lblPulse.Text = Document.VSPulse.Sanitize();
        lblRespiratoryRate.Text = Document.RespRate.Sanitize();
        lblTemperature.Text = Document.VSTemperature.Sanitize();
        if (Document.TimeTaken != null)
            lblTimeTaken.Text = Document.TimeTaken.Value.ToString(SessionManager.TimeDisplayFormat);
        if (Document.Weight != null)
            lblWeight.Text = Document.Weight.ToString();

        // Set BMI value
        if (Document.BMI.HasValue)
            lblBMI.Text = Document.BMI.Value.ToString();
        else
            lblBMI.Text = "";

        if (Document.UnableToObtain.HasValue)
            lblUnableToObtain.Text = Document.UnableToObtainText.Sanitize();

        if (Document.UnableToObtainBP.HasValue)
            lblUnableToObtainBP.Text = Document.UnableToObtainBPText.Sanitize();

        trPulseOximetry.Visible = false;
        if (CurrentFacility.Settings.HasSetting("PulseOximetry"))
        {
            trPulseOximetry.Visible = true;

            if (Document.PulseOximetry.HasValue)
            {
                lblPulseOximetry.Text = Document.PulseOximetry.ToString();
            }
        }

        trWeightForHeightAgePercentile.Visible = false;
        trHeadCircumference.Visible = false;
        trHeadCircumferencePercentile.Visible = false;
        if (Document.Properties.Patient.AgeAtDate(Document.Properties.DocumentDateTime) <= 3)
        {
            trWeightForHeightAgePercentile.Visible = true;
            trHeadCircumference.Visible = true;
            trHeadCircumferencePercentile.Visible = true;
            if (Document.WeightForHeightAgePercentile.HasValue)
            {
                lblWeightForHeightAgePercentile.Text = Document.WeightForHeightAgePercentile.ToString();
            }
            if (Document.HeadCircumference.HasValue)
            {
                lblHeadCircumference.Text = Document.HeadCircumference.ToString();
            }
            if (Document.HeadCircumferencePercentile.HasValue)
            {
                lblHeadCircumferencePercentile.Text = Document.HeadCircumferencePercentile.ToString();
            }
        }

        trBMIPercentile.Visible = false;
        if (Document.Properties.Patient.AgeAtDate(Document.Properties.DocumentDateTime) >= 2 && Document.Properties.Patient.AgeAtDate(Document.Properties.DocumentDateTime) <= 20)
        {
            trBMIPercentile.Visible = true;
            if (Document.BMIForAgePercentile.HasValue)
            {
                lblBMIPercentile.Text = Document.BMIForAgePercentile.ToString();
            }
        }

        if (CurrentFacility.Settings.HasSetting("VitalSignsInhaledOxygenConcentration"))
        {
            trInhaledOxygenConcentrationFiO2.Visible = true;
            lblInhaledOxygenConcentrationFiO2.Text = Formatting.NullableFloatToString(Document.InhaledOxygenConcentrationFractionInspiredPercent);
            trInhaledOxygenConcentrationLMin.Visible = true;
            lblInhaledOxygenConcentrationLMin.Text = Formatting.NullableFloatToString(Document.InhaledOxygenConcentrationLitersPerMinute);
        }

        //check for false because the property is the opposite of the actual text
        if (Document.EncounterForTestOrProcedure.HasValue && Document.EncounterForTestOrProcedure.Value == false)
            lblEncounterNotForTestOrProcedure.Text = "Yes";

        if (Document.HomeCare.HasValue && DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS))
        {
            lblHomeCare.Text = Document.HomeCare.Value ? "Yes" : "";
        }

        if (Document.HeightMetric.HasValue)
            lblMetricHeightConverted.Text = Document.HeightMetric.Value.ToString();
        else
            lblMetricHeightConverted.Text = "";
        if (Document.WeightMetric.HasValue)
            lblMetricWeightConverted.Text = Document.WeightMetric.Value.ToString();
        else
            lblMetricWeightConverted.Text = "";
        if (Document.VSTemperatureMetric.HasValue)
            lblMetricTempConverted.Text = Document.VSTemperatureMetric.Value.ToString();
        else
            lblMetricTempConverted.Text = "";

        if (DocumentSettings.HasSetting(FacilitySettings.REDOC))
        {
            trStatusWhenVitalsTaken.Visible = true;
            trPositionWhenVitalsTaken.Visible = true;
            lblStatusWhenVitalsTaken.Text = Document.StatusWhenVitalsTaken.Sanitize();
            lblPositionWhenVitalsTaken.Text = Document.PositionWhenVitalsTaken == "Other"
                ? Document.OtherPositionWhenVitalsTaken.Sanitize()
                : Document.PositionWhenVitalsTaken.Sanitize();
        }

        if (DocumentSettings.HasSetting("AdditionalVitals"))
        {
            rptAdditionalVitals.Visible = true;
            rptAdditionalVitals.DataSource = Document.AdditionalVitalSigns;
            rptAdditionalVitals.DataBind();
        }
    }

    private void HideAnswers()
    {
        // Set display based on printallquestions setting.
        trBloodPressure.Visible = Methods.DisplayAnswer(lblBloodPressure.Text);
        trCapillaryBloodGlucose.Visible = Methods.DisplayAnswer(lblCapillaryBloodGlucose.Text);
        trHeight.Visible = Methods.DisplayAnswer(lblHeight.Text);
        trPulse.Visible = Methods.DisplayAnswer(lblPulse.Text);
        trRespiratoryRate.Visible = Methods.DisplayAnswer(lblRespiratoryRate.Text);
        trTemperature.Visible = Methods.DisplayAnswer(lblTemperature.Text);
        trTimeTaken.Visible = DocumentSettings.HasSetting("VitalsTimeTaken") && Methods.DisplayAnswer(lblTimeTaken.Text);
        trWeight.Visible = Methods.DisplayAnswer(lblWeight.Text);
        trPulseOximetry.Visible = (DocumentSettings.HasSetting("PulseOximetry") && Methods.DisplayAnswer(lblPulseOximetry.Text));
        trEncounterNotForTestOrProcedure.Visible = Methods.DisplayAnswer(lblEncounterNotForTestOrProcedure.Text);
        trUnableToObtain.Visible = Methods.DisplayAnswer(lblUnableToObtain.Text);
        trUnableToObtainBP.Visible = (DocumentSettings.HasSetting("ReDoc") && Document.UnableToObtainBP.HasValue) 
                                        || Methods.DisplayAnswer(lblUnableToObtainBP.Text); //No option in Therapy to give reason
        trHeightMetric.Visible = Methods.DisplayAnswer(lblMetricHeightConverted.Text);
        trWeightMetric.Visible = Methods.DisplayAnswer(lblMetricWeightConverted.Text);
        trTemperatureMetric.Visible = Methods.DisplayAnswer(lblMetricTempConverted.Text);
        trStatusWhenVitalsTaken.Visible = DocumentSettings.HasSetting("ReDoc") && Methods.DisplayAnswer(lblStatusWhenVitalsTaken.Text);
        trPositionWhenVitalsTaken.Visible = DocumentSettings.HasSetting("ReDoc") && Methods.DisplayAnswer(lblPositionWhenVitalsTaken.Text);
    }

    private void HideAnswersRepeater(RepeaterItem item)
    {
        // Set display based on printallquestions setting.
        item.FindControl("trBloodPressure").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblBloodPressure")).Text);
        item.FindControl("trCapillaryBloodGlucose").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblCapillaryBloodGlucose")).Text);
        item.FindControl("trPulse").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblPulse")).Text);
        item.FindControl("trRespiratoryRate").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblRespiratoryRate")).Text);
        item.FindControl("trTemperature").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblTemperature")).Text);
        item.FindControl("trTimeTaken").Visible = DocumentSettings.HasSetting("VitalsTimeTaken") && Methods.DisplayAnswer(((Label)item.FindControl("lblTimeTaken")).Text);
        item.FindControl("trPulseOximetry").Visible = CurrentFacility.Settings.HasSetting("PulseOximetry") && Methods.DisplayAnswer(((Label)item.FindControl("lblPulseOximetry")).Text);
        item.FindControl("trUnableToObtainBP").Visible = (DocumentSettings.HasSetting("ReDoc") && Document.UnableToObtainBP.HasValue ) 
                                                            || Methods.DisplayAnswer(((Label)item.FindControl("lblUnableToObtainBP")).Text); //No option in Therapy to give reason
        item.FindControl("trTemperatureMetric").Visible = Methods.DisplayAnswer(((Label)item.FindControl("lblMetricTempConverted")).Text);
        item.FindControl("trStatusWhenVitalsTaken").Visible = DocumentSettings.HasSetting("ReDoc") && Methods.DisplayAnswer(((Label)item.FindControl("lblStatusWhenVitalsTaken")).Text);
        item.FindControl("trPositionWhenVitalsTaken").Visible = DocumentSettings.HasSetting("ReDoc") && Methods.DisplayAnswer(((Label)item.FindControl("lblPositionWhenVitalsTaken")).Text);
    }

    #endregion

    protected void rptAdditionalVitals_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.AlternatingItem && e.Item.ItemType != ListItemType.Item)
            return;

        var data = (AdditionalVitalSigns)e.Item.DataItem;

        ((Label)e.Item.FindControl("lblBloodPressure")).Text = data.BloodPressure.Sanitize();
        ((Label)e.Item.FindControl("lblPulse")).Text = data.VSPulse.Sanitize();
        ((Label)e.Item.FindControl("lblRespiratoryRate")).Text = data.RespRate.Sanitize();

        if (DocumentSettings.HasSetting("VitalsTimeTaken"))
        {
            if (data.TimeTaken.HasValue)
                ((Label)e.Item.FindControl("lblTimeTaken")).Text =
                    data.TimeTaken.Value.ToString(SessionManager.TimeDisplayFormat);
        }
        else
        {
            ((HtmlTableRow)e.Item.FindControl("trTimeTaken")).Visible = false;
        }

        if (data.UnableToObtainBP.HasValue)
            ((Label)e.Item.FindControl("lblUnableToObtainBP")).Text = data.UnableToObtainBPText.Sanitize();

        if (DocumentSettings.HasSetting("PulseOximetry"))
        {
            ((HtmlTableRow)e.Item.FindControl("trPulseOximetry")).Visible = true;
            if (data.PulseOximetry.HasValue)
                ((Label)e.Item.FindControl("lblPulseOximetry")).Text = data.PulseOximetry.ToString();
        }

        if (DocumentSettings.HasSetting("ReDoc"))
        {
            ((HtmlTableRow)e.Item.FindControl("trTemperature")).Visible = false;
            ((HtmlTableRow)e.Item.FindControl("trTemperatureMetric")).Visible = false;
            ((HtmlTableRow)e.Item.FindControl("trCapillaryBloodGlucose")).Visible = false;

            ((Label)e.Item.FindControl("lblStatusWhenVitalsTaken")).Text = data.StatusWhenVitalsTaken.Sanitize();
            ((Label) e.Item.FindControl("lblPositionWhenVitalsTaken")).Text = data.PositionWhenVitalsTaken == "Other"
                ? data.OtherPositionWhenVitalsTaken.Sanitize()
                : data.PositionWhenVitalsTaken.Sanitize();
        }
        else
        {
            ((HtmlTableRow)e.Item.FindControl("trStatusWhenVitalsTaken")).Visible = false;
            ((HtmlTableRow)e.Item.FindControl("trPositionWhenVitalsTaken")).Visible = false;
        }


        ((Label)e.Item.FindControl("lblCapillaryBloodGlucose")).Text = data.Glucose.Sanitize();
        ((Label)e.Item.FindControl("lblTemperature")).Text = data.VSTemperature.Sanitize();
        if (data.VSTemperatureMetric.HasValue)
            ((Label)e.Item.FindControl("lblMetricTempConverted")).Text = data.VSTemperatureMetric.ToString();


        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            HideAnswersRepeater(e.Item);
    }
}
