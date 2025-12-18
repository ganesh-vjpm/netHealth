using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_SensationDocumentViewer : DocumentViewer<SensationDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        var sensationLabel = "";

        if (Document.NoReportSensoryAlteration)
            sensationLabel = "No report of sensory alteration.";
        else if (Document.StockingDistribution || Document.GloveDistribution)
        {
            if (Document.StockingDistribution)
            {
                if (Document.StockingRightLowerExtremity.HasValue && Document.StockingLeftLowerExtremity.HasValue)
                {
                    if (Document.StockingRightLowerExtremity.Value == 1 && Document.StockingLeftLowerExtremity.Value == 1)
                        sensationLabel += "Diminished sensation for both lower extremities in stocking distribution.<br />";
                    else if (Document.StockingRightLowerExtremity.Value == 2 && Document.StockingLeftLowerExtremity.Value == 2)
                        sensationLabel += "Absent sensation for both lower extremities in stocking distribution.<br />";
                    else
                    {
                        if (Document.StockingRightLowerExtremity.HasValue)
                            sensationLabel += (Document.StockingRightLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right lower extremity in stocking distribution.<br />";
                        if (Document.StockingLeftLowerExtremity.HasValue)
                            sensationLabel += (Document.StockingLeftLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left lower extremity in stocking distribution.<br/>";
                    }
                }
                else
                {
                    if (Document.StockingRightLowerExtremity.HasValue)
                        sensationLabel += (Document.StockingRightLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right lower extremity in stocking distribution.<br />";
                    if (Document.StockingLeftLowerExtremity.HasValue)
                        sensationLabel += (Document.StockingLeftLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left lower extremity in stocking distribution.<br/>";
                }
            }
            if (Document.GloveDistribution)
            {
                if (Document.GloveRightUpperExtremity.HasValue && Document.GloveLeftUpperExtremity.HasValue)
                {
                    if (Document.GloveRightUpperExtremity.Value == 1 && Document.GloveLeftUpperExtremity.Value == 1)
                        sensationLabel += "Diminished sensation for both upper extremities in glove distribution.<br />";
                    else if (Document.GloveRightUpperExtremity.Value == 2 && Document.GloveLeftUpperExtremity.Value == 2)
                        sensationLabel += "Absent sensation for both upper extremities in glove distribution.<br />";
                    else
                    {
                        if (Document.GloveRightUpperExtremity.HasValue)
                            sensationLabel += (Document.GloveRightUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right upper extremity in glove distribution.<br />";
                        if (Document.GloveLeftUpperExtremity.HasValue)
                            sensationLabel += (Document.GloveLeftUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left upper extremity in glove distribution.<br />";
                    }
                }
                else
                {
                    if (Document.GloveRightUpperExtremity.HasValue)
                        sensationLabel += (Document.GloveRightUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right upper extremity in glove distribution.<br />";
                    if (Document.GloveLeftUpperExtremity.HasValue)
                        sensationLabel += (Document.GloveLeftUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left upper extremity in glove distribution.<br />";
                }
            }
        }

        if (Document.ComplexRegionalPainSyndrome)
            sensationLabel += "Signs and symptoms suggestive of Complex Regional Pain Syndrome.";

        lblSensationDescription.Text = sensationLabel;

        lblSpinalLevelC2LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC2LightTouchRight);
        lblSpinalLevelC2LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC2LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC2LightTouch, lblSpinalLevelC2LightTouchRight, lblSpinalLevelC2LightTouchLeft);
        lblSpinalLevelC2DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC2DeepPressureRight);
        lblSpinalLevelC2DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC2DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC2DeepPressure, lblSpinalLevelC2DeepPressureRight, lblSpinalLevelC2DeepPressureLeft);
        lblSpinalLevelC2PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC2PinPrickRight);
        lblSpinalLevelC2PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC2PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC2PinPrick, lblSpinalLevelC2PinPrickRight, lblSpinalLevelC2PinPrickLeft);
        lblSpinalLevelC2TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC2TemperatureRight);
        lblSpinalLevelC2TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC2TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC2Temperature, lblSpinalLevelC2TemperatureRight, lblSpinalLevelC2TemperatureLeft);

        lblSpinalLevelC3LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC3LightTouchRight);
        lblSpinalLevelC3LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC3LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC3LightTouch, lblSpinalLevelC3LightTouchRight, lblSpinalLevelC3LightTouchLeft);
        lblSpinalLevelC3DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC3DeepPressureRight);
        lblSpinalLevelC3DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC3DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC3DeepPressure, lblSpinalLevelC3DeepPressureRight, lblSpinalLevelC3DeepPressureLeft);
        lblSpinalLevelC3PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC3PinPrickRight);
        lblSpinalLevelC3PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC3PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC3PinPrick, lblSpinalLevelC3PinPrickRight, lblSpinalLevelC3PinPrickLeft);
        lblSpinalLevelC3TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC3TemperatureRight);
        lblSpinalLevelC3TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC3TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC3Temperature, lblSpinalLevelC3TemperatureRight, lblSpinalLevelC3TemperatureLeft);

        lblSpinalLevelC4LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC4LightTouchRight);
        lblSpinalLevelC4LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC4LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC4LightTouch, lblSpinalLevelC4LightTouchRight, lblSpinalLevelC4LightTouchLeft);
        lblSpinalLevelC4DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC4DeepPressureRight);
        lblSpinalLevelC4DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC4DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC4DeepPressure, lblSpinalLevelC4DeepPressureRight, lblSpinalLevelC4DeepPressureLeft);
        lblSpinalLevelC4PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC4PinPrickRight);
        lblSpinalLevelC4PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC4PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC4PinPrick, lblSpinalLevelC4PinPrickRight, lblSpinalLevelC4PinPrickLeft);
        lblSpinalLevelC4TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC4TemperatureRight);
        lblSpinalLevelC4TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC4TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC4Temperature, lblSpinalLevelC4TemperatureRight, lblSpinalLevelC4TemperatureLeft);

        lblSpinalLevelC5LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC5LightTouchRight);
        lblSpinalLevelC5LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC5LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC5LightTouch, lblSpinalLevelC5LightTouchRight, lblSpinalLevelC5LightTouchLeft);
        lblSpinalLevelC5DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC5DeepPressureRight);
        lblSpinalLevelC5DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC5DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC5DeepPressure, lblSpinalLevelC5DeepPressureRight, lblSpinalLevelC5DeepPressureLeft);
        lblSpinalLevelC5PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC5PinPrickRight);
        lblSpinalLevelC5PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC5PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC5PinPrick, lblSpinalLevelC5PinPrickRight, lblSpinalLevelC5PinPrickLeft);
        lblSpinalLevelC5TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC5TemperatureRight);
        lblSpinalLevelC5TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC5TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC5Temperature, lblSpinalLevelC5TemperatureRight, lblSpinalLevelC5TemperatureLeft);

        lblSpinalLevelC6LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC6LightTouchRight);
        lblSpinalLevelC6LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC6LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC6LightTouch, lblSpinalLevelC6LightTouchRight, lblSpinalLevelC6LightTouchLeft);
        lblSpinalLevelC6DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC6DeepPressureRight);
        lblSpinalLevelC6DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC6DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC6DeepPressure, lblSpinalLevelC6DeepPressureRight, lblSpinalLevelC6DeepPressureLeft);
        lblSpinalLevelC6PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC6PinPrickRight);
        lblSpinalLevelC6PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC6PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC6PinPrick, lblSpinalLevelC6PinPrickRight, lblSpinalLevelC6PinPrickLeft);
        lblSpinalLevelC6TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC6TemperatureRight);
        lblSpinalLevelC6TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC6TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC6Temperature, lblSpinalLevelC6TemperatureRight, lblSpinalLevelC6TemperatureLeft);

        lblSpinalLevelC7LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC7LightTouchRight);
        lblSpinalLevelC7LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC7LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC7LightTouch, lblSpinalLevelC7LightTouchRight, lblSpinalLevelC7LightTouchLeft);
        lblSpinalLevelC7DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC7DeepPressureRight);
        lblSpinalLevelC7DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC7DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC7DeepPressure, lblSpinalLevelC7DeepPressureRight, lblSpinalLevelC7DeepPressureLeft);
        lblSpinalLevelC7PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC7PinPrickRight);
        lblSpinalLevelC7PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC7PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC7PinPrick, lblSpinalLevelC7PinPrickRight, lblSpinalLevelC7PinPrickLeft);
        lblSpinalLevelC7TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC7TemperatureRight);
        lblSpinalLevelC7TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC7TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC7Temperature, lblSpinalLevelC7TemperatureRight, lblSpinalLevelC7TemperatureLeft);

        lblSpinalLevelC8LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelC8LightTouchRight);
        lblSpinalLevelC8LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC8LightTouchLeft);
        SetSpinalLevelTextAlignment(tdC8LightTouch, lblSpinalLevelC8LightTouchRight, lblSpinalLevelC8LightTouchLeft);
        lblSpinalLevelC8DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC8DeepPressureRight);
        lblSpinalLevelC8DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC8DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdC8DeepPressure, lblSpinalLevelC8DeepPressureRight, lblSpinalLevelC8DeepPressureLeft);
        lblSpinalLevelC8PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelC8PinPrickRight);
        lblSpinalLevelC8PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC8PinPrickLeft);
        SetSpinalLevelTextAlignment(tdC8PinPrick, lblSpinalLevelC8PinPrickRight, lblSpinalLevelC8PinPrickLeft);
        lblSpinalLevelC8TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelC8TemperatureRight);
        lblSpinalLevelC8TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelC8TemperatureLeft);
        SetSpinalLevelTextAlignment(tdC8Temperature, lblSpinalLevelC8TemperatureRight, lblSpinalLevelC8TemperatureLeft);

        lblSpinalLevelT1LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT1LightTouchRight);
        lblSpinalLevelT1LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT1LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT1LightTouch, lblSpinalLevelT1LightTouchRight, lblSpinalLevelT1LightTouchLeft);
        lblSpinalLevelT1DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT1DeepPressureRight);
        lblSpinalLevelT1DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT1DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT1DeepPressure, lblSpinalLevelT1DeepPressureRight, lblSpinalLevelT1DeepPressureLeft);
        lblSpinalLevelT1PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT1PinPrickRight);
        lblSpinalLevelT1PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT1PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT1PinPrick, lblSpinalLevelT1PinPrickRight, lblSpinalLevelT1PinPrickLeft);
        lblSpinalLevelT1TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT1TemperatureRight);
        lblSpinalLevelT1TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT1TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT1Temperature, lblSpinalLevelT1TemperatureRight, lblSpinalLevelT1TemperatureLeft);

        lblSpinalLevelT2LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT2LightTouchRight);
        lblSpinalLevelT2LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT2LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT2LightTouch, lblSpinalLevelT2LightTouchRight, lblSpinalLevelT2LightTouchLeft);
        lblSpinalLevelT2DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT2DeepPressureRight);
        lblSpinalLevelT2DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT2DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT2DeepPressure, lblSpinalLevelT2DeepPressureRight, lblSpinalLevelT2DeepPressureLeft);
        lblSpinalLevelT2PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT2PinPrickRight);
        lblSpinalLevelT2PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT2PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT2PinPrick, lblSpinalLevelT2PinPrickRight, lblSpinalLevelT2PinPrickLeft);
        lblSpinalLevelT2TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT2TemperatureRight);
        lblSpinalLevelT2TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT2TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT2Temperature, lblSpinalLevelT2TemperatureRight, lblSpinalLevelT2TemperatureLeft);

        lblSpinalLevelT3LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT3LightTouchRight);
        lblSpinalLevelT3LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT3LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT3LightTouch, lblSpinalLevelT3LightTouchRight, lblSpinalLevelT3LightTouchLeft);
        lblSpinalLevelT3DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT3DeepPressureRight);
        lblSpinalLevelT3DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT3DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT3DeepPressure, lblSpinalLevelT3DeepPressureRight, lblSpinalLevelT3DeepPressureLeft);
        lblSpinalLevelT3PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT3PinPrickRight);
        lblSpinalLevelT3PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT3PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT3PinPrick, lblSpinalLevelT3PinPrickRight, lblSpinalLevelT3PinPrickLeft);
        lblSpinalLevelT3TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT3TemperatureRight);
        lblSpinalLevelT3TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT3TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT3Temperature, lblSpinalLevelT3TemperatureRight, lblSpinalLevelT3TemperatureLeft);

        lblSpinalLevelT4LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT4LightTouchRight);
        lblSpinalLevelT4LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT4LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT4LightTouch, lblSpinalLevelT4LightTouchRight, lblSpinalLevelT4LightTouchLeft);
        lblSpinalLevelT4DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT4DeepPressureRight);
        lblSpinalLevelT4DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT4DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT4DeepPressure, lblSpinalLevelT4DeepPressureRight, lblSpinalLevelT4DeepPressureLeft);
        lblSpinalLevelT4PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT4PinPrickRight);
        lblSpinalLevelT4PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT4PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT4PinPrick, lblSpinalLevelT4PinPrickRight, lblSpinalLevelT4PinPrickLeft);
        lblSpinalLevelT4TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT4TemperatureRight);
        lblSpinalLevelT4TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT4TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT4Temperature, lblSpinalLevelT4TemperatureRight, lblSpinalLevelT4TemperatureLeft);

        lblSpinalLevelT5LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT5LightTouchRight);
        lblSpinalLevelT5LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT5LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT5LightTouch, lblSpinalLevelT5LightTouchRight, lblSpinalLevelT5LightTouchLeft);
        lblSpinalLevelT5DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT5DeepPressureRight);
        lblSpinalLevelT5DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT5DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT5DeepPressure, lblSpinalLevelT5DeepPressureRight, lblSpinalLevelT5DeepPressureLeft);
        lblSpinalLevelT5PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT5PinPrickRight);
        lblSpinalLevelT5PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT5PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT5PinPrick, lblSpinalLevelT5PinPrickRight, lblSpinalLevelT5PinPrickLeft);
        lblSpinalLevelT5TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT5TemperatureRight);
        lblSpinalLevelT5TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT5TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT5Temperature, lblSpinalLevelT5TemperatureRight, lblSpinalLevelT5TemperatureLeft);

        lblSpinalLevelT6LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT6LightTouchRight);
        lblSpinalLevelT6LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT6LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT6LightTouch, lblSpinalLevelT6LightTouchRight, lblSpinalLevelT6LightTouchLeft);
        lblSpinalLevelT6DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT6DeepPressureRight);
        lblSpinalLevelT6DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT6DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT6DeepPressure, lblSpinalLevelT6DeepPressureRight, lblSpinalLevelT6DeepPressureLeft);
        lblSpinalLevelT6PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT6PinPrickRight);
        lblSpinalLevelT6PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT6PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT6PinPrick, lblSpinalLevelT6PinPrickRight, lblSpinalLevelT6PinPrickLeft);
        lblSpinalLevelT6TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT6TemperatureRight);
        lblSpinalLevelT6TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT6TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT6Temperature, lblSpinalLevelT6TemperatureRight, lblSpinalLevelT6TemperatureLeft);

        lblSpinalLevelT7LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT7LightTouchRight);
        lblSpinalLevelT7LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT7LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT7LightTouch, lblSpinalLevelT7LightTouchRight, lblSpinalLevelT7LightTouchLeft);
        lblSpinalLevelT7DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT7DeepPressureRight);
        lblSpinalLevelT7DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT7DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT7DeepPressure, lblSpinalLevelT7DeepPressureRight, lblSpinalLevelT7DeepPressureLeft);
        lblSpinalLevelT7PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT7PinPrickRight);
        lblSpinalLevelT7PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT7PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT7PinPrick, lblSpinalLevelT7PinPrickRight, lblSpinalLevelT7PinPrickLeft);
        lblSpinalLevelT7TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT7TemperatureRight);
        lblSpinalLevelT7TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT7TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT7Temperature, lblSpinalLevelT7TemperatureRight, lblSpinalLevelT7TemperatureLeft);

        lblSpinalLevelT8LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT8LightTouchRight);
        lblSpinalLevelT8LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT8LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT8LightTouch, lblSpinalLevelT8LightTouchRight, lblSpinalLevelT8LightTouchLeft);
        lblSpinalLevelT8DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT8DeepPressureRight);
        lblSpinalLevelT8DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT8DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT8DeepPressure, lblSpinalLevelT8DeepPressureRight, lblSpinalLevelT8DeepPressureLeft);
        lblSpinalLevelT8PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT8PinPrickRight);
        lblSpinalLevelT8PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT8PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT8PinPrick, lblSpinalLevelT8PinPrickRight, lblSpinalLevelT8PinPrickLeft);
        lblSpinalLevelT8TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT8TemperatureRight);
        lblSpinalLevelT8TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT8TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT8Temperature, lblSpinalLevelT8TemperatureRight, lblSpinalLevelT8TemperatureLeft);

        lblSpinalLevelT9LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT9LightTouchRight);
        lblSpinalLevelT9LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT9LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT9LightTouch, lblSpinalLevelT9LightTouchRight, lblSpinalLevelT9LightTouchLeft);
        lblSpinalLevelT9DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT9DeepPressureRight);
        lblSpinalLevelT9DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT9DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT9DeepPressure, lblSpinalLevelT9DeepPressureRight, lblSpinalLevelT9DeepPressureLeft);
        lblSpinalLevelT9PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT9PinPrickRight);
        lblSpinalLevelT9PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT9PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT9PinPrick, lblSpinalLevelT9PinPrickRight, lblSpinalLevelT9PinPrickLeft);
        lblSpinalLevelT9TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT9TemperatureRight);
        lblSpinalLevelT9TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT9TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT9Temperature, lblSpinalLevelT9TemperatureRight, lblSpinalLevelT9TemperatureLeft);

        lblSpinalLevelT10LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT10LightTouchRight);
        lblSpinalLevelT10LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT10LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT10LightTouch, lblSpinalLevelT10LightTouchRight, lblSpinalLevelT10LightTouchLeft);
        lblSpinalLevelT10DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT10DeepPressureRight);
        lblSpinalLevelT10DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT10DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT10DeepPressure, lblSpinalLevelT10DeepPressureRight, lblSpinalLevelT10DeepPressureLeft);
        lblSpinalLevelT10PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT10PinPrickRight);
        lblSpinalLevelT10PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT10PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT10PinPrick, lblSpinalLevelT10PinPrickRight, lblSpinalLevelT10PinPrickLeft);
        lblSpinalLevelT10TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT10TemperatureRight);
        lblSpinalLevelT10TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT10TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT10Temperature, lblSpinalLevelT10TemperatureRight, lblSpinalLevelT10TemperatureLeft);

        lblSpinalLevelT11LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT11LightTouchRight);
        lblSpinalLevelT11LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT11LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT11LightTouch, lblSpinalLevelT11LightTouchRight, lblSpinalLevelT11LightTouchLeft);
        lblSpinalLevelT11DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT11DeepPressureRight);
        lblSpinalLevelT11DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT11DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT11DeepPressure, lblSpinalLevelT11DeepPressureRight, lblSpinalLevelT11DeepPressureLeft);
        lblSpinalLevelT11PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT11PinPrickRight);
        lblSpinalLevelT11PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT11PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT11PinPrick, lblSpinalLevelT11PinPrickRight, lblSpinalLevelT11PinPrickLeft);
        lblSpinalLevelT11TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT11TemperatureRight);
        lblSpinalLevelT11TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT11TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT11Temperature, lblSpinalLevelT11TemperatureRight, lblSpinalLevelT11TemperatureLeft);

        lblSpinalLevelT12LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelT12LightTouchRight);
        lblSpinalLevelT12LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT12LightTouchLeft);
        SetSpinalLevelTextAlignment(tdT12LightTouch, lblSpinalLevelT12LightTouchRight, lblSpinalLevelT12LightTouchLeft);
        lblSpinalLevelT12DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT12DeepPressureRight);
        lblSpinalLevelT12DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT12DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdT12DeepPressure, lblSpinalLevelT12DeepPressureRight, lblSpinalLevelT12DeepPressureLeft);
        lblSpinalLevelT12PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelT12PinPrickRight);
        lblSpinalLevelT12PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT12PinPrickLeft);
        SetSpinalLevelTextAlignment(tdT12PinPrick, lblSpinalLevelT12PinPrickRight, lblSpinalLevelT12PinPrickLeft);
        lblSpinalLevelT12TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelT12TemperatureRight);
        lblSpinalLevelT12TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelT12TemperatureLeft);
        SetSpinalLevelTextAlignment(tdT12Temperature, lblSpinalLevelT12TemperatureRight, lblSpinalLevelT12TemperatureLeft);

        lblSpinalLevelL1LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelL1LightTouchRight);
        lblSpinalLevelL1LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL1LightTouchLeft);
        SetSpinalLevelTextAlignment(tdL1LightTouch, lblSpinalLevelL1LightTouchRight, lblSpinalLevelL1LightTouchLeft);
        lblSpinalLevelL1DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL1DeepPressureRight);
        lblSpinalLevelL1DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL1DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdL1DeepPressure, lblSpinalLevelL1DeepPressureRight, lblSpinalLevelL1DeepPressureLeft);
        lblSpinalLevelL1PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelL1PinPrickRight);
        lblSpinalLevelL1PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL1PinPrickLeft);
        SetSpinalLevelTextAlignment(tdL1PinPrick, lblSpinalLevelL1PinPrickRight, lblSpinalLevelL1PinPrickLeft);
        lblSpinalLevelL1TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL1TemperatureRight);
        lblSpinalLevelL1TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL1TemperatureLeft);
        SetSpinalLevelTextAlignment(tdL1Temperature, lblSpinalLevelL1TemperatureRight, lblSpinalLevelL1TemperatureLeft);

        lblSpinalLevelL2LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelL2LightTouchRight);
        lblSpinalLevelL2LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL2LightTouchLeft);
        SetSpinalLevelTextAlignment(tdL2LightTouch, lblSpinalLevelL2LightTouchRight, lblSpinalLevelL2LightTouchLeft);
        lblSpinalLevelL2DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL2DeepPressureRight);
        lblSpinalLevelL2DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL2DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdL2DeepPressure, lblSpinalLevelL2DeepPressureRight, lblSpinalLevelL2DeepPressureLeft);
        lblSpinalLevelL2PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelL2PinPrickRight);
        lblSpinalLevelL2PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL2PinPrickLeft);
        SetSpinalLevelTextAlignment(tdL2PinPrick, lblSpinalLevelL2PinPrickRight, lblSpinalLevelL2PinPrickLeft);
        lblSpinalLevelL2TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL2TemperatureRight);
        lblSpinalLevelL2TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL2TemperatureLeft);
        SetSpinalLevelTextAlignment(tdL2Temperature, lblSpinalLevelL2TemperatureRight, lblSpinalLevelL2TemperatureLeft);

        lblSpinalLevelL3LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelL3LightTouchRight);
        lblSpinalLevelL3LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL3LightTouchLeft);
        SetSpinalLevelTextAlignment(tdL3LightTouch, lblSpinalLevelL3LightTouchRight, lblSpinalLevelL3LightTouchLeft);
        lblSpinalLevelL3DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL3DeepPressureRight);
        lblSpinalLevelL3DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL3DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdL3DeepPressure, lblSpinalLevelL3DeepPressureRight, lblSpinalLevelL3DeepPressureLeft);
        lblSpinalLevelL3PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelL3PinPrickRight);
        lblSpinalLevelL3PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL3PinPrickLeft);
        SetSpinalLevelTextAlignment(tdL3PinPrick, lblSpinalLevelL3PinPrickRight, lblSpinalLevelL3PinPrickLeft);
        lblSpinalLevelL3TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL3TemperatureRight);
        lblSpinalLevelL3TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL3TemperatureLeft);
        SetSpinalLevelTextAlignment(tdL3Temperature, lblSpinalLevelL3TemperatureRight, lblSpinalLevelL3TemperatureLeft);

        lblSpinalLevelL4LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelL4LightTouchRight);
        lblSpinalLevelL4LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL4LightTouchLeft);
        SetSpinalLevelTextAlignment(tdL4LightTouch, lblSpinalLevelL4LightTouchRight, lblSpinalLevelL4LightTouchLeft);
        lblSpinalLevelL4DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL4DeepPressureRight);
        lblSpinalLevelL4DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL4DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdL4DeepPressure, lblSpinalLevelL4DeepPressureRight, lblSpinalLevelL4DeepPressureLeft);
        lblSpinalLevelL4PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelL4PinPrickRight);
        lblSpinalLevelL4PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL4PinPrickLeft);
        SetSpinalLevelTextAlignment(tdL4PinPrick, lblSpinalLevelL4PinPrickRight, lblSpinalLevelL4PinPrickLeft);
        lblSpinalLevelL4TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL4TemperatureRight);
        lblSpinalLevelL4TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL4TemperatureLeft);
        SetSpinalLevelTextAlignment(tdL4Temperature, lblSpinalLevelL4TemperatureRight, lblSpinalLevelL4TemperatureLeft);

        lblSpinalLevelL5LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelL5LightTouchRight);
        lblSpinalLevelL5LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL5LightTouchLeft);
        SetSpinalLevelTextAlignment(tdL5LightTouch, lblSpinalLevelL5LightTouchRight, lblSpinalLevelL5LightTouchLeft);
        lblSpinalLevelL5DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL5DeepPressureRight);
        lblSpinalLevelL5DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL5DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdL5DeepPressure, lblSpinalLevelL5DeepPressureRight, lblSpinalLevelL5DeepPressureLeft);
        lblSpinalLevelL5PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelL5PinPrickRight);
        lblSpinalLevelL5PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL5PinPrickLeft);
        SetSpinalLevelTextAlignment(tdL5PinPrick, lblSpinalLevelL5PinPrickRight, lblSpinalLevelL5PinPrickLeft);
        lblSpinalLevelL5TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelL5TemperatureRight);
        lblSpinalLevelL5TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelL5TemperatureLeft);
        SetSpinalLevelTextAlignment(tdL5Temperature, lblSpinalLevelL5TemperatureRight, lblSpinalLevelL5TemperatureLeft);

        lblSpinalLevelS1LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelS1LightTouchRight);
        lblSpinalLevelS1LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS1LightTouchLeft);
        SetSpinalLevelTextAlignment(tdS1LightTouch, lblSpinalLevelS1LightTouchRight, lblSpinalLevelS1LightTouchLeft);
        lblSpinalLevelS1DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelS1DeepPressureRight);
        lblSpinalLevelS1DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS1DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdS1DeepPressure, lblSpinalLevelS1DeepPressureRight, lblSpinalLevelS1DeepPressureLeft);
        lblSpinalLevelS1PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelS1PinPrickRight);
        lblSpinalLevelS1PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS1PinPrickLeft);
        SetSpinalLevelTextAlignment(tdS1PinPrick, lblSpinalLevelS1PinPrickRight, lblSpinalLevelS1PinPrickLeft);
        lblSpinalLevelS1TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelS1TemperatureRight);
        lblSpinalLevelS1TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS1TemperatureLeft);
        SetSpinalLevelTextAlignment(tdS1Temperature, lblSpinalLevelS1TemperatureRight, lblSpinalLevelS1TemperatureLeft);

        lblSpinalLevelS2LightTouchRight.Text = ConvertSpinalLevel(Document.SpinalLevelS2LightTouchRight);
        lblSpinalLevelS2LightTouchLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS2LightTouchLeft);
        SetSpinalLevelTextAlignment(tdS2LightTouch, lblSpinalLevelS2LightTouchRight, lblSpinalLevelS2LightTouchLeft);
        lblSpinalLevelS2DeepPressureRight.Text = ConvertSpinalLevel(Document.SpinalLevelS2DeepPressureRight);
        lblSpinalLevelS2DeepPressureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS2DeepPressureLeft);
        SetSpinalLevelTextAlignment(tdS2DeepPressure, lblSpinalLevelS2DeepPressureRight, lblSpinalLevelS2DeepPressureLeft);
        lblSpinalLevelS2PinPrickRight.Text = ConvertSpinalLevel(Document.SpinalLevelS2PinPrickRight);
        lblSpinalLevelS2PinPrickLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS2PinPrickLeft);
        SetSpinalLevelTextAlignment(tdS2PinPrick, lblSpinalLevelS2PinPrickRight, lblSpinalLevelS2PinPrickLeft);
        lblSpinalLevelS2TemperatureRight.Text = ConvertSpinalLevel(Document.SpinalLevelS2TemperatureRight);
        lblSpinalLevelS2TemperatureLeft.Text = ConvertSpinalLevel(Document.SpinalLevelS2TemperatureLeft);
        SetSpinalLevelTextAlignment(tdS2Temperature, lblSpinalLevelS2TemperatureRight, lblSpinalLevelS2TemperatureLeft);

        lblStereognosisRightHand.Text = Document.StereognosisRightHandText;
        lblStereognosisLeftHand.Text = Document.StereognosisLeftHandText;

        lblJointPositionRightUpperExtremity.Text = Document.JointPositionRightUpperExtremityText;
        lblJointPositionLeftUpperExtremity.Text = Document.JointPositionLeftUpperExtremityText;
        lblJointPositionRightLowerExtremity.Text = Document.JointPositionRightLowerExtremityText;
        lblJointPositionLeftLowerExtremity.Text = Document.JointPositionLeftLowerExtremityText;

        lblKinesthesiaRightUpperExtremity.Text = Document.KinesthesiaRightUpperExtremityText;
        lblKinesthesiaLeftUpperExtremity.Text = Document.KinesthesiaLeftUpperExtremityText;

        lblSensoryComments.Text = Document.SensoryComments.Sanitize();

    }

    private void HideAnswers()
    {
        tblSensationDescription.Visible = lblSensationDescription.Text.HasValue();

        trC2.Visible = (lblSpinalLevelC2LightTouchRight.Text.HasValue() || lblSpinalLevelC2LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC2DeepPressureRight.Text.HasValue() || lblSpinalLevelC2DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC2PinPrickRight.Text.HasValue() || lblSpinalLevelC2PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC2TemperatureRight.Text.HasValue() || lblSpinalLevelC2TemperatureLeft.Text.HasValue());

        trC3.Visible = (lblSpinalLevelC3LightTouchRight.Text.HasValue() || lblSpinalLevelC3LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC3DeepPressureRight.Text.HasValue() || lblSpinalLevelC3DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC3PinPrickRight.Text.HasValue() || lblSpinalLevelC3PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC3TemperatureRight.Text.HasValue() || lblSpinalLevelC3TemperatureLeft.Text.HasValue());

        trC4.Visible = (lblSpinalLevelC4LightTouchRight.Text.HasValue() || lblSpinalLevelC4LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC4DeepPressureRight.Text.HasValue() || lblSpinalLevelC4DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC4PinPrickRight.Text.HasValue() || lblSpinalLevelC4PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC4TemperatureRight.Text.HasValue() || lblSpinalLevelC4TemperatureLeft.Text.HasValue());

        trC5.Visible = (lblSpinalLevelC5LightTouchRight.Text.HasValue() || lblSpinalLevelC5LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC5DeepPressureRight.Text.HasValue() || lblSpinalLevelC5DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC5PinPrickRight.Text.HasValue() || lblSpinalLevelC5PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC5TemperatureRight.Text.HasValue() || lblSpinalLevelC5TemperatureLeft.Text.HasValue());

        trC6.Visible = (lblSpinalLevelC6LightTouchRight.Text.HasValue() || lblSpinalLevelC6LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC6DeepPressureRight.Text.HasValue() || lblSpinalLevelC6DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC6PinPrickRight.Text.HasValue() || lblSpinalLevelC6PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC6TemperatureRight.Text.HasValue() || lblSpinalLevelC6TemperatureLeft.Text.HasValue());

        trC7.Visible = (lblSpinalLevelC7LightTouchRight.Text.HasValue() || lblSpinalLevelC7LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC7DeepPressureRight.Text.HasValue() || lblSpinalLevelC7DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC7PinPrickRight.Text.HasValue() || lblSpinalLevelC7PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC7TemperatureRight.Text.HasValue() || lblSpinalLevelC7TemperatureLeft.Text.HasValue());

        trC8.Visible = (lblSpinalLevelC8LightTouchRight.Text.HasValue() || lblSpinalLevelC8LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelC8DeepPressureRight.Text.HasValue() || lblSpinalLevelC8DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelC8PinPrickRight.Text.HasValue() || lblSpinalLevelC8PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelC8TemperatureRight.Text.HasValue() || lblSpinalLevelC8TemperatureLeft.Text.HasValue());

        trT1.Visible = (lblSpinalLevelT1LightTouchRight.Text.HasValue() || lblSpinalLevelT1LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT1DeepPressureRight.Text.HasValue() || lblSpinalLevelT1DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT1PinPrickRight.Text.HasValue() || lblSpinalLevelT1PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT1TemperatureRight.Text.HasValue() || lblSpinalLevelT1TemperatureLeft.Text.HasValue());

        trT2.Visible = (lblSpinalLevelT2LightTouchRight.Text.HasValue() || lblSpinalLevelT2LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT2DeepPressureRight.Text.HasValue() || lblSpinalLevelT2DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT2PinPrickRight.Text.HasValue() || lblSpinalLevelT2PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT2TemperatureRight.Text.HasValue() || lblSpinalLevelT2TemperatureLeft.Text.HasValue());

        trT3.Visible = (lblSpinalLevelT3LightTouchRight.Text.HasValue() || lblSpinalLevelT3LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT3DeepPressureRight.Text.HasValue() || lblSpinalLevelT3DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT3PinPrickRight.Text.HasValue() || lblSpinalLevelT3PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT3TemperatureRight.Text.HasValue() || lblSpinalLevelT3TemperatureLeft.Text.HasValue());

        trT4.Visible = (lblSpinalLevelT4LightTouchRight.Text.HasValue() || lblSpinalLevelT4LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT4DeepPressureRight.Text.HasValue() || lblSpinalLevelT4DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT4PinPrickRight.Text.HasValue() || lblSpinalLevelT4PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT4TemperatureRight.Text.HasValue() || lblSpinalLevelT4TemperatureLeft.Text.HasValue());

        trT5.Visible = (lblSpinalLevelT5LightTouchRight.Text.HasValue() || lblSpinalLevelT5LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT5DeepPressureRight.Text.HasValue() || lblSpinalLevelT5DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT5PinPrickRight.Text.HasValue() || lblSpinalLevelT5PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT5TemperatureRight.Text.HasValue() || lblSpinalLevelT5TemperatureLeft.Text.HasValue());

        trT6.Visible = (lblSpinalLevelT6LightTouchRight.Text.HasValue() || lblSpinalLevelT6LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT6DeepPressureRight.Text.HasValue() || lblSpinalLevelT6DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT6PinPrickRight.Text.HasValue() || lblSpinalLevelT6PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT6TemperatureRight.Text.HasValue() || lblSpinalLevelT6TemperatureLeft.Text.HasValue());

        trT7.Visible = (lblSpinalLevelT7LightTouchRight.Text.HasValue() || lblSpinalLevelT7LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT7DeepPressureRight.Text.HasValue() || lblSpinalLevelT7DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT7PinPrickRight.Text.HasValue() || lblSpinalLevelT7PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT7TemperatureRight.Text.HasValue() || lblSpinalLevelT7TemperatureLeft.Text.HasValue());

        trT8.Visible = (lblSpinalLevelT8LightTouchRight.Text.HasValue() || lblSpinalLevelT8LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT8DeepPressureRight.Text.HasValue() || lblSpinalLevelT8DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT8PinPrickRight.Text.HasValue() || lblSpinalLevelT8PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT8TemperatureRight.Text.HasValue() || lblSpinalLevelT8TemperatureLeft.Text.HasValue());

        trT9.Visible = (lblSpinalLevelT9LightTouchRight.Text.HasValue() || lblSpinalLevelT9LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT9DeepPressureRight.Text.HasValue() || lblSpinalLevelT9DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT9PinPrickRight.Text.HasValue() || lblSpinalLevelT9PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT9TemperatureRight.Text.HasValue() || lblSpinalLevelT9TemperatureLeft.Text.HasValue());

        trT10.Visible = (lblSpinalLevelT10LightTouchRight.Text.HasValue() || lblSpinalLevelT10LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT10DeepPressureRight.Text.HasValue() || lblSpinalLevelT10DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT10PinPrickRight.Text.HasValue() || lblSpinalLevelT10PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT10TemperatureRight.Text.HasValue() || lblSpinalLevelT10TemperatureLeft.Text.HasValue());

        trT11.Visible = (lblSpinalLevelT11LightTouchRight.Text.HasValue() || lblSpinalLevelT11LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT11DeepPressureRight.Text.HasValue() || lblSpinalLevelT11DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT11PinPrickRight.Text.HasValue() || lblSpinalLevelT11PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT11TemperatureRight.Text.HasValue() || lblSpinalLevelT11TemperatureLeft.Text.HasValue());

        trT12.Visible = (lblSpinalLevelT12LightTouchRight.Text.HasValue() || lblSpinalLevelT12LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelT12DeepPressureRight.Text.HasValue() || lblSpinalLevelT12DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelT12PinPrickRight.Text.HasValue() || lblSpinalLevelT12PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelT12TemperatureRight.Text.HasValue() || lblSpinalLevelT12TemperatureLeft.Text.HasValue());

        trL1.Visible = (lblSpinalLevelL1LightTouchRight.Text.HasValue() || lblSpinalLevelL1LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelL1DeepPressureRight.Text.HasValue() || lblSpinalLevelL1DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelL1PinPrickRight.Text.HasValue() || lblSpinalLevelL1PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelL1TemperatureRight.Text.HasValue() || lblSpinalLevelL1TemperatureLeft.Text.HasValue());

        trL2.Visible = (lblSpinalLevelL2LightTouchRight.Text.HasValue() || lblSpinalLevelL2LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelL2DeepPressureRight.Text.HasValue() || lblSpinalLevelL2DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelL2PinPrickRight.Text.HasValue() || lblSpinalLevelL2PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelL2TemperatureRight.Text.HasValue() || lblSpinalLevelL2TemperatureLeft.Text.HasValue());

        trL3.Visible = (lblSpinalLevelL3LightTouchRight.Text.HasValue() || lblSpinalLevelL3LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelL3DeepPressureRight.Text.HasValue() || lblSpinalLevelL3DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelL3PinPrickRight.Text.HasValue() || lblSpinalLevelL3PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelL3TemperatureRight.Text.HasValue() || lblSpinalLevelL3TemperatureLeft.Text.HasValue());

        trL4.Visible = (lblSpinalLevelL4LightTouchRight.Text.HasValue() || lblSpinalLevelL4LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelL4DeepPressureRight.Text.HasValue() || lblSpinalLevelL4DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelL4PinPrickRight.Text.HasValue() || lblSpinalLevelL4PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelL4TemperatureRight.Text.HasValue() || lblSpinalLevelL4TemperatureLeft.Text.HasValue());

        trL5.Visible = (lblSpinalLevelL5LightTouchRight.Text.HasValue() || lblSpinalLevelL5LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelL5DeepPressureRight.Text.HasValue() || lblSpinalLevelL5DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelL5PinPrickRight.Text.HasValue() || lblSpinalLevelL5PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelL5TemperatureRight.Text.HasValue() || lblSpinalLevelL5TemperatureLeft.Text.HasValue());

        trS1.Visible = (lblSpinalLevelS1LightTouchRight.Text.HasValue() || lblSpinalLevelS1LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelS1DeepPressureRight.Text.HasValue() || lblSpinalLevelS1DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelS1PinPrickRight.Text.HasValue() || lblSpinalLevelS1PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelS1TemperatureRight.Text.HasValue() || lblSpinalLevelS1TemperatureLeft.Text.HasValue());

        trS2.Visible = (lblSpinalLevelS2LightTouchRight.Text.HasValue() || lblSpinalLevelS2LightTouchLeft.Text.HasValue() ||
                        lblSpinalLevelS2DeepPressureRight.Text.HasValue() || lblSpinalLevelS2DeepPressureLeft.Text.HasValue() ||
                        lblSpinalLevelS2PinPrickRight.Text.HasValue() || lblSpinalLevelS2PinPrickLeft.Text.HasValue() ||
                        lblSpinalLevelS2TemperatureRight.Text.HasValue() || lblSpinalLevelS2TemperatureLeft.Text.HasValue());

        var lightTouchHidden = false;
        var deepPressureHidden = false;
        var pinPrickHidden = false;
        var temperatureHidden = false;

        if (!(lblSpinalLevelC2LightTouchRight.Text.HasValue() || lblSpinalLevelC2LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC3LightTouchRight.Text.HasValue() || lblSpinalLevelC3LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC4LightTouchRight.Text.HasValue() || lblSpinalLevelC4LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC5LightTouchRight.Text.HasValue() || lblSpinalLevelC5LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC6LightTouchRight.Text.HasValue() || lblSpinalLevelC6LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC7LightTouchRight.Text.HasValue() || lblSpinalLevelC7LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelC8LightTouchRight.Text.HasValue() || lblSpinalLevelC8LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT1LightTouchRight.Text.HasValue() || lblSpinalLevelT1LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT2LightTouchRight.Text.HasValue() || lblSpinalLevelT2LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT3LightTouchRight.Text.HasValue() || lblSpinalLevelT3LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT4LightTouchRight.Text.HasValue() || lblSpinalLevelT4LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT5LightTouchRight.Text.HasValue() || lblSpinalLevelT5LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT6LightTouchRight.Text.HasValue() || lblSpinalLevelT6LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT7LightTouchRight.Text.HasValue() || lblSpinalLevelT7LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT8LightTouchRight.Text.HasValue() || lblSpinalLevelT8LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT9LightTouchRight.Text.HasValue() || lblSpinalLevelT9LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT10LightTouchRight.Text.HasValue() || lblSpinalLevelT10LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT11LightTouchRight.Text.HasValue() || lblSpinalLevelT11LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelT12LightTouchRight.Text.HasValue() || lblSpinalLevelT12LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelL1LightTouchRight.Text.HasValue() || lblSpinalLevelL1LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelL2LightTouchRight.Text.HasValue() || lblSpinalLevelL2LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelL3LightTouchRight.Text.HasValue() || lblSpinalLevelL3LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelL4LightTouchRight.Text.HasValue() || lblSpinalLevelL4LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelL5LightTouchRight.Text.HasValue() || lblSpinalLevelL5LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelS1LightTouchRight.Text.HasValue() || lblSpinalLevelS1LightTouchLeft.Text.HasValue() ||
                lblSpinalLevelS2LightTouchRight.Text.HasValue() || lblSpinalLevelS2LightTouchLeft.Text.HasValue()))
        {
            for (var i = 0; i < tblSpinalLevelTesting.Rows.Count; i++)
            {
                tblSpinalLevelTesting.Rows[i].Cells[1].Visible = false;
            }
            lightTouchHidden = true;
        }

        if (!(lblSpinalLevelC2DeepPressureRight.Text.HasValue() || lblSpinalLevelC2DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC3DeepPressureRight.Text.HasValue() || lblSpinalLevelC3DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC4DeepPressureRight.Text.HasValue() || lblSpinalLevelC4DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC5DeepPressureRight.Text.HasValue() || lblSpinalLevelC5DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC6DeepPressureRight.Text.HasValue() || lblSpinalLevelC6DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC7DeepPressureRight.Text.HasValue() || lblSpinalLevelC7DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelC8DeepPressureRight.Text.HasValue() || lblSpinalLevelC8DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT1DeepPressureRight.Text.HasValue() || lblSpinalLevelT1DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT2DeepPressureRight.Text.HasValue() || lblSpinalLevelT2DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT3DeepPressureRight.Text.HasValue() || lblSpinalLevelT3DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT4DeepPressureRight.Text.HasValue() || lblSpinalLevelT4DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT5DeepPressureRight.Text.HasValue() || lblSpinalLevelT5DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT6DeepPressureRight.Text.HasValue() || lblSpinalLevelT6DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT7DeepPressureRight.Text.HasValue() || lblSpinalLevelT7DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT8DeepPressureRight.Text.HasValue() || lblSpinalLevelT8DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT9DeepPressureRight.Text.HasValue() || lblSpinalLevelT9DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT10DeepPressureRight.Text.HasValue() || lblSpinalLevelT10DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT11DeepPressureRight.Text.HasValue() || lblSpinalLevelT11DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelT12DeepPressureRight.Text.HasValue() || lblSpinalLevelT12DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelL1DeepPressureRight.Text.HasValue() || lblSpinalLevelL1DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelL2DeepPressureRight.Text.HasValue() || lblSpinalLevelL2DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelL3DeepPressureRight.Text.HasValue() || lblSpinalLevelL3DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelL4DeepPressureRight.Text.HasValue() || lblSpinalLevelL4DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelL5DeepPressureRight.Text.HasValue() || lblSpinalLevelL5DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelS1DeepPressureRight.Text.HasValue() || lblSpinalLevelS1DeepPressureLeft.Text.HasValue() ||
                lblSpinalLevelS2DeepPressureRight.Text.HasValue() || lblSpinalLevelS2DeepPressureLeft.Text.HasValue()))
        {
            for (var i = 0; i < tblSpinalLevelTesting.Rows.Count; i++)
            {
                tblSpinalLevelTesting.Rows[i].Cells[2].Visible = false;
            }
            deepPressureHidden = true;
        }

        if (!(lblSpinalLevelC2PinPrickRight.Text.HasValue() || lblSpinalLevelC2PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC3PinPrickRight.Text.HasValue() || lblSpinalLevelC3PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC4PinPrickRight.Text.HasValue() || lblSpinalLevelC4PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC5PinPrickRight.Text.HasValue() || lblSpinalLevelC5PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC6PinPrickRight.Text.HasValue() || lblSpinalLevelC6PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC7PinPrickRight.Text.HasValue() || lblSpinalLevelC7PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelC8PinPrickRight.Text.HasValue() || lblSpinalLevelC8PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT1PinPrickRight.Text.HasValue() || lblSpinalLevelT1PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT2PinPrickRight.Text.HasValue() || lblSpinalLevelT2PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT3PinPrickRight.Text.HasValue() || lblSpinalLevelT3PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT4PinPrickRight.Text.HasValue() || lblSpinalLevelT4PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT5PinPrickRight.Text.HasValue() || lblSpinalLevelT5PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT6PinPrickRight.Text.HasValue() || lblSpinalLevelT6PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT7PinPrickRight.Text.HasValue() || lblSpinalLevelT7PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT8PinPrickRight.Text.HasValue() || lblSpinalLevelT8PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT9PinPrickRight.Text.HasValue() || lblSpinalLevelT9PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT10PinPrickRight.Text.HasValue() || lblSpinalLevelT10PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT11PinPrickRight.Text.HasValue() || lblSpinalLevelT11PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelT12PinPrickRight.Text.HasValue() || lblSpinalLevelT12PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelL1PinPrickRight.Text.HasValue() || lblSpinalLevelL1PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelL2PinPrickRight.Text.HasValue() || lblSpinalLevelL2PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelL3PinPrickRight.Text.HasValue() || lblSpinalLevelL3PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelL4PinPrickRight.Text.HasValue() || lblSpinalLevelL4PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelL5PinPrickRight.Text.HasValue() || lblSpinalLevelL5PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelS1PinPrickRight.Text.HasValue() || lblSpinalLevelS1PinPrickLeft.Text.HasValue() ||
		lblSpinalLevelS2PinPrickRight.Text.HasValue() || lblSpinalLevelS2PinPrickLeft.Text.HasValue()))
        {
            for (var i = 0; i < tblSpinalLevelTesting.Rows.Count; i++)
            {
	            tblSpinalLevelTesting.Rows[i].Cells[3].Visible = false;
            }
            pinPrickHidden = true;
        }

        if (!(lblSpinalLevelC2TemperatureRight.Text.HasValue() || lblSpinalLevelC2TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC3TemperatureRight.Text.HasValue() || lblSpinalLevelC3TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC4TemperatureRight.Text.HasValue() || lblSpinalLevelC4TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC5TemperatureRight.Text.HasValue() || lblSpinalLevelC5TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC6TemperatureRight.Text.HasValue() || lblSpinalLevelC6TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC7TemperatureRight.Text.HasValue() || lblSpinalLevelC7TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelC8TemperatureRight.Text.HasValue() || lblSpinalLevelC8TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT1TemperatureRight.Text.HasValue() || lblSpinalLevelT1TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT2TemperatureRight.Text.HasValue() || lblSpinalLevelT2TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT3TemperatureRight.Text.HasValue() || lblSpinalLevelT3TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT4TemperatureRight.Text.HasValue() || lblSpinalLevelT4TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT5TemperatureRight.Text.HasValue() || lblSpinalLevelT5TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT6TemperatureRight.Text.HasValue() || lblSpinalLevelT6TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT7TemperatureRight.Text.HasValue() || lblSpinalLevelT7TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT8TemperatureRight.Text.HasValue() || lblSpinalLevelT8TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT9TemperatureRight.Text.HasValue() || lblSpinalLevelT9TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT10TemperatureRight.Text.HasValue() || lblSpinalLevelT10TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT11TemperatureRight.Text.HasValue() || lblSpinalLevelT11TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelT12TemperatureRight.Text.HasValue() || lblSpinalLevelT12TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelL1TemperatureRight.Text.HasValue() || lblSpinalLevelL1TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelL2TemperatureRight.Text.HasValue() || lblSpinalLevelL2TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelL3TemperatureRight.Text.HasValue() || lblSpinalLevelL3TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelL4TemperatureRight.Text.HasValue() || lblSpinalLevelL4TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelL5TemperatureRight.Text.HasValue() || lblSpinalLevelL5TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelS1TemperatureRight.Text.HasValue() || lblSpinalLevelS1TemperatureLeft.Text.HasValue() ||
		lblSpinalLevelS2TemperatureRight.Text.HasValue() || lblSpinalLevelS2TemperatureLeft.Text.HasValue()))
        {
            for (var i = 0; i < tblSpinalLevelTesting.Rows.Count; i++)
	        {
		        tblSpinalLevelTesting.Rows[i].Cells[4].Visible = false;
	        }
            temperatureHidden = true;
        }

        if (lightTouchHidden && deepPressureHidden && pinPrickHidden && temperatureHidden)
        {
            tblSpinalLevelTesting.Visible = false;
            spnSpinalLevelHeader.Visible = false;
        }

        trStereognosisRight.Visible = lblStereognosisRightHand.Text.HasValue();
        trStereognosisLeft.Visible = lblStereognosisLeftHand.Text.HasValue();

        trStereognosisHeader.Visible = trStereognosisRight.Visible || trStereognosisLeft.Visible;
        
        trJointPositionRightUpperExtremity.Visible = lblJointPositionRightUpperExtremity.Text.HasValue();
        trJointPositionLeftUpperExtremity.Visible = lblJointPositionLeftUpperExtremity.Text.HasValue();
        trJointPositionRightLowerExtremity.Visible = lblJointPositionRightLowerExtremity.Text.HasValue();
        trJointPositionLeftLowerExtremity.Visible = lblJointPositionLeftLowerExtremity.Text.HasValue();

        trJointPositionHeader.Visible = trJointPositionRightUpperExtremity.Visible || trJointPositionLeftUpperExtremity.Visible || trJointPositionRightLowerExtremity.Visible || trJointPositionLeftLowerExtremity.Visible;
        
        trKinesthesiaLeftUpperExtremity.Visible = lblKinesthesiaLeftUpperExtremity.Text.HasValue();
        trKinesthesiaRightUpperExtremity.Visible = lblKinesthesiaRightUpperExtremity.Text.HasValue();
        trKinesthesiaHeader.Visible = trKinesthesiaLeftUpperExtremity.Visible || trKinesthesiaRightUpperExtremity.Visible;
        
        divSensoryComments.Visible = lblSensoryComments.Text.HasValue();
    }

    private string ConvertSpinalLevel(string value)
    {
        var retVal = "";

        if (value.HasValue())
        {
            switch (value.ToUpper())
            {
                case "I":
                    retVal = "Intact";
                    break;
                case "D":
                    retVal = "Diminished";
                    break;
                case "A":
                    retVal = "Absent";
                    break;
            }
        }

        return retVal;
    }

    private void SetSpinalLevelTextAlignment(HtmlTableCell cell, Label rightLabel, Label leftLabel)
    {
        if (!rightLabel.Text.HasValue() && leftLabel.Text.HasValue())
        {
            cell.Attributes.Add("class", "alignR");
        }

        if (rightLabel.Text.HasValue() && leftLabel.Text.HasValue())
        {
            rightLabel.Text += " / ";
        }
    }

    #endregion
}