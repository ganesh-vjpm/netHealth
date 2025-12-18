using System;
using AutoMapper.Internal;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_HarrisHipDocumentViewer : DocumentViewer<HarrisHipDocument>
{
    string radio_checked = "~/images/radio_checked.gif";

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
        lblHarrisHipScore.Text = Document.HarrisHipManualScore.ToString();
        lblTotalScore.Text = Document.TotalHarrisHipScore.ToString();
        lblHarrisHipScaleComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.HarrisHipScaleComments).Sanitize();

        if (Document.Pain == 44) lblPain.Text = FormatAnswer(Document.Pain, "None or ignore it");
        else if (Document.Pain == 40) lblPain.Text = FormatAnswer(Document.Pain, "Slight, occasional, no compromise in activities");
        else if (Document.Pain == 30) lblPain.Text = FormatAnswer(Document.Pain, "Mild pain, no effect on average activities, rarely moderate pain with unusual activity; may take aspirin");
        else if (Document.Pain == 20) lblPain.Text = FormatAnswer(Document.Pain, "Moderate pain, tolerable but makes concession to pain. Some limitation of ordinary activity or work. May require occasional pain medication stronger than aspirin");
        else if (Document.Pain == 10) lblPain.Text = FormatAnswer(Document.Pain, "Marked pain, serious limitations of activities");
        else if (Document.Pain == 0) lblPain.Text = FormatAnswer(Document.Pain, "Totally disabled, crippled, pain in bed, bedridden");

        if (Document.LimpFunction == 11) lblLimpFunction.Text = FormatAnswer(Document.LimpFunction, "None");
        else if (Document.LimpFunction == 8) lblLimpFunction.Text = FormatAnswer(Document.LimpFunction, "Slight");
        else if (Document.LimpFunction == 5) lblLimpFunction.Text = FormatAnswer(Document.LimpFunction, "Moderate");
        else if (Document.LimpFunction == 0) lblLimpFunction.Text = FormatAnswer(Document.LimpFunction, "Severe");

        if (Document.SupportFunction == 11) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "None");
        else if (Document.SupportFunction == 7) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "Cane for long walks");
        else if (Document.SupportFunction == 5) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "Cane most of the time");
        else if (Document.SupportFunction == 3) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "One crutch");
        else if (Document.SupportFunction == 2) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "Two canes");
        else if (Document.SupportFunction == 0) lblSupportFunction.Text = FormatAnswer(Document.SupportFunction, "Two crutches or not able to walk");

        if (Document.DistanceWalked == 11) lblDistanceWalked.Text = FormatAnswer(Document.DistanceWalked, "None");
        else if (Document.DistanceWalked == 8) lblDistanceWalked.Text = FormatAnswer(Document.DistanceWalked, "Six blocks");
        else if (Document.DistanceWalked == 5) lblDistanceWalked.Text = FormatAnswer(Document.DistanceWalked, "Two or three blocks");
        else if (Document.DistanceWalked == 2) lblDistanceWalked.Text = FormatAnswer(Document.DistanceWalked, "Indoors only");
        else if (Document.DistanceWalked == 0) lblDistanceWalked.Text = FormatAnswer(Document.DistanceWalked, "Bed and chair only");

        if (Document.Sitting == 5) lblSitting.Text = FormatAnswer(Document.Sitting, "Comfortably in ordinary chair for one hour");
        else if (Document.Sitting == 3) lblSitting.Text = FormatAnswer(Document.Sitting, "On a high chair for 30 minutes");
        else if (Document.Sitting == 0) lblSitting.Text = FormatAnswer(Document.Sitting, "Unable to sit comfortably in any chair");

        if (Document.EnterPublicTransport == 1) lblEnterPublicTransport.Text = FormatAnswer(Document.EnterPublicTransport, "Yes");
        else if (Document.EnterPublicTransport == 0) lblEnterPublicTransport.Text = FormatAnswer(Document.EnterPublicTransport, "No");

        if (Document.Stairs == 4) lblStairs.Text = FormatAnswer(Document.Stairs, "Normally without using a railing");
        else if (Document.Stairs == 2) lblStairs.Text = FormatAnswer(Document.Stairs, "Normally using a railing");
        else if (Document.Stairs == 1) lblStairs.Text = FormatAnswer(Document.Stairs, "In any manner");
        else if (Document.Stairs == 0) lblStairs.Text = FormatAnswer(Document.Stairs, "Unable to do stairs");

        if (Document.PutonShoes == 4) lblPutonShoes.Text = FormatAnswer(Document.PutonShoes, "With ease");
        else if (Document.PutonShoes == 2) lblPutonShoes.Text = FormatAnswer(Document.PutonShoes, "With difficulty");
        else if (Document.PutonShoes == 0) lblPutonShoes.Text = FormatAnswer(Document.PutonShoes, "Unable");

        if (Document.AbsenceOfDeformity == 4) lblAbsenceOfDeformity.Text = FormatAnswer(Document.AbsenceOfDeformity, "All Yes's");
        else if (Document.AbsenceOfDeformity == 0) lblAbsenceOfDeformity.Text = FormatAnswer(Document.AbsenceOfDeformity, "Less than 4 Yes's");

        if (Document.LessThan30FlexionContracture == 1) lblLessThan30FlexionContracture.Text = "Yes";
        else if (Document.LessThan30FlexionContracture == 0) lblLessThan30FlexionContracture.Text = "No";

        if (Document.LessThan10Adduction == 1) lblLessThan10Adduction.Text = "Yes";
        else if (Document.LessThan10Adduction == 0) lblLessThan10Adduction.Text = "No";

        if (Document.LessThan10InternalRotation == 1) lblLessThan10InternalRotation.Text = "Yes";
        else if (Document.LessThan10InternalRotation == 0) lblLessThan10InternalRotation.Text = "No";

        if (Document.LimbLengthDescrepancy == 1) lblLimbLengthDescrepancy.Text = "Yes";
        else if (Document.LimbLengthDescrepancy == 0) lblLimbLengthDescrepancy.Text = "No";

        if (Document.RangeOfMotionScale.HasValue())
        {
            var rangeOfMotionScale = Int32.Parse(Document.RangeOfMotionScale);
            if (rangeOfMotionScale == 5) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "211&deg; - 300&deg;");
            else if (rangeOfMotionScale == 4) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "161&deg; - 210&deg;");
            else if (rangeOfMotionScale == 3) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "101&deg; - 160&deg;");
            else if (rangeOfMotionScale == 2) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "61&deg; - 100&deg;");
            else if (rangeOfMotionScale == 1) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "31&deg; - 60&deg;");
            else if (rangeOfMotionScale == 0) lblRangeOfMotionScale.Text = FormatAnswer(rangeOfMotionScale, "0&deg; - 30&deg;");
        }
        
        lblFlexion.Text = FormatDegrees(Document.Flexion);
        lblAbduction.Text = FormatDegrees(Document.Abduction);
        lblAdduction.Text = FormatDegrees(Document.Adduction);
        lblExternalRotation.Text = FormatDegrees(Document.ExternalRotation);
        lblInternalRotation.Text = FormatDegrees(Document.InternalRotation);
        lblRangeOfMotionScore.Text = FormatDegrees((int?)Document.RangeOfMotionScore);
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.TotalHarrisHipScore.HasValue;
        tblComments.Visible = Document.HarrisHipScaleComments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    private string FormatDegrees(int? value)
    {
        return value.HasValue ? string.Format("{0}&deg;", value) : string.Empty;
    }

    #endregion
}