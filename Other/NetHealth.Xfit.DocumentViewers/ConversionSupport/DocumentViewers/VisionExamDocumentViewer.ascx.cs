using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Business;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_VisionExamDocumentViewer : DocumentViewer<VisionExamDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        if (Document.TestDate.HasValue)
        {
            lblTestDate.Text = Document.TestDate.ToShortDateString();
        }
        lblPatientAge.Text = Formatting.NullableIntToString(Document.PatientAge);
        if (Document.Examiner.HasValue)
        {
            int examinerId = Document.Examiner.Value;
            var clinician = Clinician.GetClinician(examinerId);
            if (clinician != null)
            {
                lblExaminer.Text = clinician.FormalName;
            }
        }
        lblChangeRx.Text = Document.ChangeRx ? "Yes" : "No";
        lblPatientReferred.Text = Document.PatientReferred ? "Yes" : "No"; ;
        lblBaselineTest.Text = Document.BaselineTest ? "Yes" : "No";
        lblFarPointUncorrectedBothEyes.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedBothEyes);
        lblFarPointUncorrectedLeft.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedLeft);
        lblFarPointUncorrectedRight.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedRight);
        lblFarPointUncorrectedDepth.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedDepth);
        lblFarPointUncorrectedVertical.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedVertical);
        lblFarPointUncorrectedLateral.Text = Formatting.NullableIntToString(Document.FarPointUncorrectedLateral);

        lblNearPointUncorrectedBothEyes.Text = Formatting.NullableIntToString(Document.NearPointUncorrectedBothEyes);
        lblNearPointUncorrectedLeft.Text = Formatting.NullableIntToString(Document.NearPointUncorrectedLeft);
        lblNearPointUncorrectedRight.Text = Formatting.NullableIntToString(Document.NearPointUncorrectedRight);
        lblNearPointUncorrectedLateral.Text = Formatting.NullableIntToString(Document.NearPointUncorrectedLateral);

        lblPeripheralUncorrectedLeft.Text = Formatting.NullableIntToString(Document.PeripheralUncorrectedLeft);
        lblPeripheralUncorrectedNasalLeft.Text = Formatting.NullableIntToString(Document.PeripheralUncorrectedNasalLeft);
        lblPeripheralUncorrectedRight.Text = Formatting.NullableIntToString(Document.PeripheralUncorrectedRight);
        lblPeripheralUncorrectedNasalRight.Text = Formatting.NullableIntToString(Document.PeripheralUncorrectedNasalRight);


        if (Document.ColorTestUsedText.HasValue())
        {
            lblColorTestUsed.Text = Document.ColorTestUsedText;
        }
        lblColorPlatesMissedA.Text = Document.ColorPlatesMissedA ? "Yes" : "No";
        lblColorPlatesMissedB.Text = Document.ColorPlatesMissedB ? "Yes" : "No";
        lblColorPlatesMissedC.Text = Document.ColorPlatesMissedC ? "Yes" : "No";
        lblColorPlatesMissedD.Text = Document.ColorPlatesMissedD ? "Yes" : "No";
        lblColorPlatesMissedE.Text = Document.ColorPlatesMissedE ? "Yes" : "No";
        lblColorPlatesMissedF.Text = Document.ColorPlatesMissedF ? "Yes" : "No";
        if (Document.ColorTestUsedText == "Unspecified")
        {
            trColorPlatesMissed.Visible = true;
        }
        if (Document.ColorTestUsedText == "Ishihara Color Test")
        {
            trIshiharaColorTest.Visible = true;
            lblIshiharaColorTestNumerator.Text = Formatting.NullableIntToString(Document.IshiharaColorTestNumerator);
            lblIshiharaColorTestDenominator.Text = Formatting.NullableIntToString(Document.IshiharaColorTestDenominator);
        }
        if (Document.ColorTestUsedText == "Famsworth Munsell 100 Hue Test")
        {
            trFamsworthMunsell100HueTestTotalErrorScore.Visible = true;
            lblFamsworthMunsell100HueTestTotalErrorScore.Text = Formatting.NullableIntToString(Document.FamsworthMunsell100HueTestTotalErrorScore);
        }
        if (Document.ColorTestUsedText == "Famsworth Munsell Dichotomous D-15 Test")
        {
            trFamsworthMunsellDichotomousD15TestTotalErrorScore.Visible = true;
            lblFamsworthMunsellDichotomousD15TestTotalErrorScore.Text = Formatting.NullableIntToString(Document.FamsworthMunsellDichotomousD15TestTotalErrorScore);
        }
        lblWearingGlasses.Text = Document.WearingGlasses ? "Yes" : "No";
        lblWearingContacts.Text = Document.WearingContacts ? "Yes" : "No";

        if (Document.TypeText.HasValue())
        {
            lblType.Text = Document.TypeText;
        }
        lblFarPointCorrectedBothEyes.Text = Formatting.NullableIntToString(Document.FarPointCorrectedBothEyes);
        lblFarPointCorrectedLeft.Text = Formatting.NullableIntToString(Document.FarPointCorrectedLeft);
        lblFarPointCorrectedRight.Text = Formatting.NullableIntToString(Document.FarPointCorrectedRight);
        lblFarPointCorrectedDepth.Text = Formatting.NullableIntToString(Document.FarPointCorrectedDepth);
        lblFarPointCorrectedVertical.Text = Formatting.NullableIntToString(Document.FarPointCorrectedVertical);
        lblFarPointCorrectedLateral.Text = Formatting.NullableIntToString(Document.FarPointCorrectedLateral);

        lblNearPointCorrectedBothEyes.Text = Formatting.NullableIntToString(Document.NearPointCorrectedBothEyes);
        lblNearPointCorrectedLeft.Text = Formatting.NullableIntToString(Document.NearPointCorrectedLeft);
        lblNearPointCorrectedRight.Text = Formatting.NullableIntToString(Document.NearPointCorrectedRight);
        lblNearPointCorrectedLateral.Text = Formatting.NullableIntToString(Document.NearPointCorrectedLateral);

        lblPeripheralCorrectedLeft.Text = Formatting.NullableIntToString(Document.PeripheralCorrectedLeft);
        lblPeripheralCorrectedNasalLeft.Text = Formatting.NullableIntToString(Document.PeripheralCorrectedNasalLeft);
        lblPeripheralCorrectedRight.Text = Formatting.NullableIntToString(Document.PeripheralCorrectedRight);
        lblPeripheralCorrectedNasalRight.Text = Formatting.NullableIntToString(Document.PeripheralCorrectedNasalRight);

        if (Document.ResultsText.HasValue())
        {
            lblResults.Text = Document.ResultsText;
        }
        if (Document.NextDue.HasValue)
        {
            lblNextDue.Text = Document.NextDue.ToShortDateString();
        }

        this.lblVisualAcuityCorrectedBothEyes.Text = Document.VisualAcuityDistanceUsed.ToString();
        this.lblVisualAcuityCorrectedLeft.Text = Document.VisualAcuityDistanceUsed.ToString();
        this.lblVisualAcuityCorrectedRight.Text = Document.VisualAcuityDistanceUsed.ToString();
        this.lblVisualAcuityUncorrectedBothEyes.Text = Document.VisualAcuityDistanceUsed.ToString();
        this.lblVisualAcuityUncorrectedLeft.Text = Document.VisualAcuityDistanceUsed.ToString();
        this.lblVisualAcuityUncorrectedRight.Text = Document.VisualAcuityDistanceUsed.ToString();
    }

    #endregion
}