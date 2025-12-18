using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_MotionSensitivityScoreDocumentViewer : DocumentViewer<MotionSensitivityScoreDocument>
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
        lblManualQuotient.Text = Formatting.NullableFloatToString(Document.MotionSensitivityManualScore);
        lblBaseline.Text = SymptomIntensity(Document.BaselineSymptomIntensity);
        lblSymptomIntensityQuestion1.Text = SymptomIntensity(Document.SittingtoSupineSI);
        lblSymptomIntensityQuestion2.Text = SymptomIntensity(Document.SupinetoLeftSideSI);
        lblSymptomIntensityQuestion3.Text = SymptomIntensity(Document.SupinetoRightSideSI);
        lblSymptomIntensityQuestion4.Text = SymptomIntensity(Document.SupinetoSittingSI);
        lblSymptomIntensityQuestion5.Text = SymptomIntensity(Document.LeftDixHallpikeSI);
        lblSymptomIntensityQuestion6.Text = SymptomIntensity(Document.UpfromLeftSI);
        lblSymptomIntensityQuestion7.Text = SymptomIntensity(Document.RightDixHallpikeSI);
        lblSymptomIntensityQuestion8.Text = SymptomIntensity(Document.UpfromRightSI);
        lblSymptomIntensityQuestion9.Text = SymptomIntensity(Document.SittingNosetoLeftKneeSI);
        lblSymptomIntensityQuestion10.Text = SymptomIntensity(Document.HeadUpfromLeftKneeSI);
        lblSymptomIntensityQuestion11.Text = SymptomIntensity(Document.SittingNosetoRightKneeSI);
        lblSymptomIntensityQuestion12.Text = SymptomIntensity(Document.HeadUpfromRightKneeSI);
        lblSymptomIntensityQuestion13.Text = SymptomIntensity(Document.SittingHeadTurnsSI);
        lblSymptomIntensityQuestion14.Text = SymptomIntensity(Document.SittingNeckFlexionEextensionSI);
        lblSymptomIntensityQuestion15.Text = SymptomIntensity(Document.TurnToRight180SI);
        lblSymptomIntensityQuestion16.Text = SymptomIntensity(Document.TurnToLeft180SI);
        lblSymptomDurationQuestion1.Text = SymptomDuration(Document.SittingtoSupineSD);
        lblSymptomDurationQuestion2.Text = SymptomDuration(Document.SupinetoLeftSideSD);
        lblSymptomDurationQuestion3.Text = SymptomDuration(Document.SupinetoRightSideSD);
        lblSymptomDurationQuestion4.Text = SymptomDuration(Document.SupinetoSittingSD);
        lblSymptomDurationQuestion5.Text = SymptomDuration(Document.LeftDixHallpikeSD);
        lblSymptomDurationQuestion6.Text = SymptomDuration(Document.UpfromLeftSD);
        lblSymptomDurationQuestion7.Text = SymptomDuration(Document.RightDixHallpikeSD);
        lblSymptomDurationQuestion8.Text = SymptomDuration(Document.UpfromRightSD);
        lblSymptomDurationQuestion9.Text = SymptomDuration(Document.SittingNosetoLeftKneeSD);
        lblSymptomDurationQuestion10.Text = SymptomDuration(Document.HeadUpfromLeftKneeSD);
        lblSymptomDurationQuestion11.Text = SymptomDuration(Document.SittingNosetoRightKneeSD);
        lblSymptomDurationQuestion12.Text = SymptomDuration(Document.HeadUpfromRightKneeSD);
        lblSymptomDurationQuestion13.Text = SymptomDuration(Document.SittingHeadTurnsSD);
        lblSymptomDurationQuestion14.Text = SymptomDuration(Document.SittingNeckFlexionEextensionSD);
        lblSymptomDurationQuestion15.Text = SymptomDuration(Document.TurnToRight180SD);
        lblSymptomDurationQuestion16.Text = SymptomDuration(Document.TurnToLeft180SD);
        lblScore1.Text = Formatting.NullableIntToString(Document.SittingtoSupineScore);
        lblScore2.Text = Formatting.NullableIntToString(Document.SupinetoLeftSideScore);
        lblScore3.Text = Formatting.NullableIntToString(Document.SupinetoRightSideScore);
        lblScore4.Text = Formatting.NullableIntToString(Document.SupinetoSittingScore);
        lblScore5.Text = Formatting.NullableIntToString(Document.LeftDixHallpikeScore);
        lblScore6.Text = Formatting.NullableIntToString(Document.UpfromLeftScore);
        lblScore7.Text = Formatting.NullableIntToString(Document.RightDixHallpikeScore);
        lblScore8.Text = Formatting.NullableIntToString(Document.UpfromRightScore);
        lblScore9.Text = Formatting.NullableIntToString(Document.SittingNosetoLeftKneeScore);
        lblScore10.Text = Formatting.NullableIntToString(Document.HeadUpfromLeftKneeScore);
        lblScore11.Text = Formatting.NullableIntToString(Document.SittingNosetoRightKneeScore);
        lblScore12.Text = Formatting.NullableIntToString(Document.HeadUpfromRightKneeScore);
        lblScore13.Text = Formatting.NullableIntToString(Document.SittingHeadTurnsScore);
        lblScore14.Text = Formatting.NullableIntToString(Document.SittingNeckFlexionEextensionScore);
        lblScore15.Text = Formatting.NullableIntToString(Document.TurnToRight180Score);
        lblScore16.Text = Formatting.NullableIntToString(Document.TurnToLeft180Score);
        lblMotionSensitivityTotalScore.Text = Formatting.NullableFloatToString(Document.TotalScore);
        lblMotionQuotientTotal.Text = Formatting.NullableFloatToString(Document.MotionSensitivityQuotient);
        lblMotionSensitivityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MotionSensitivityComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.TotalScore.HasValue;
        tblComments.Visible = Document.MotionSensitivityComments.HasValue();
        tdBaseline.Visible = Document.BaselineSymptomIntensity.HasValue;
    }

    private string SymptomIntensity(int? value)
    {
        if (value != null)
                return value.Value.ToString();

        return string.Empty;
    }
    private string SymptomDuration(int? value)
    {
        if(value != null)
        {
            if (value.Value == 0)
                return value + " (0 - 4)";
            if (value.Value == 1)
                return value + " (5 - 10)";
            if (value.Value == 2)
                return value + " (11 - 30)";
            if (value.Value == 3)
                return value + " (>30)";

            return value.Value.ToString();
        }

        return string.Empty;
    }

    #endregion
}