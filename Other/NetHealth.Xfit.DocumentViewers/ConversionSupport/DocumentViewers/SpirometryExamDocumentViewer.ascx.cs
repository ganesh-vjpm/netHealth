using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.Standards.CDAR2.ClinicalDocument.Models;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class DocumentViewers_SpirometryExamDocumentViewer : DocumentViewer<SpirometryExamDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        float? fvcPercent = 0;
        float? fev1Percent = 0;
        float? fev1fvcPercent = 0;
        float? fef2575Percent = 0;
        float? pefrPercent = 0;

        ///========================================
        ///General Section
        ///========================================
        lblTestDate.Text = Document.TestDate.HasValue ? Document.TestDate.Value.ToShortDateString() : string.Empty;
        lbTestTime.Text = Document.TestTime != "" ? Document.TestTime : string.Empty;
        lblPatientAge.Text = Document.PatientAge.GetValueOrDefault(0).ToString();
        lblPostTest.Text = Document.PostTest == true ? "Yes" : Document.PostTest == false ? "No" : "";
        lblSpirometerName.Text = Document.SpirometerName != null ? Document.SpirometerName.ToString() : "";
        lblExaminer.Text = Document.ExaminerName != "" ? Document.ExaminerName : string.Empty;
        lblBaselineTest.Text = Document.BaselineTest == true ? "Yes" : Document.BaselineTest == false ? "No" : "";
        
        lblFVC.Text = Document.FVC != null ? Document.FVC.ToString() : "";
        lblFVCPred.Text = Document.PredictedFVC != null ? Document.PredictedFVC.ToString() : "";
        if (Document.FVC != null && Document.FVC > 0 && Document.PredictedFVC != null && Document.PredictedFVC > 0)
        {
            fvcPercent = (Document.FVC / Document.PredictedFVC) * 100;
            lblFVCPercent.Text = String.Format("{0:0.0}%", fvcPercent);
        }

        lblFEV1.Text = Document.FEV1 != null ? Document.FEV1.ToString() : "";
        lblFEV1Pred.Text = Document.PredictedFEV1 != null ? Document.PredictedFEV1.ToString() : "";
        if (Document.FEV1 != null && Document.FEV1 > 0 && Document.PredictedFEV1 != null && Document.PredictedFEV1 > 0)
        {
            fev1Percent = (Document.FEV1 / Document.PredictedFEV1) * 100;
            lblFEV1Percent.Text = String.Format("{0:0.0}%", fev1Percent);
        }

        lblFEV1FVC.Text = Document.FEV1FVC != null ? Document.FEV1FVC.ToString() : "";
        lblFEV1FVCPred.Text = Document.PredictedFEV1FVC != null ? Document.PredictedFEV1FVC.ToString() : "";
        if (Document.FEV1FVC != null && Document.FEV1FVC > 0 && Document.PredictedFEV1FVC != null && Document.PredictedFEV1FVC > 0)
        {
            fev1fvcPercent = (Document.FEV1FVC / Document.PredictedFEV1FVC) * 100;
            lblFEV1FVCPercent.Text = String.Format("{0:0.0}%", fev1fvcPercent);
        }

        lblFEF2575.Text = Document.FEF2575 != null ? Document.FEF2575.ToString() : "";
        lblFEF2575Pred.Text = Document.PredictedFEF2575 != null ? Document.PredictedFEF2575.ToString() : "";
        if (Document.FEF2575 != null && Document.FEF2575 > 0 && Document.PredictedFEF2575 != null && Document.PredictedFEF2575 > 0)
        {
            fef2575Percent = (Document.FEF2575 / Document.PredictedFEF2575) * 100;
            lblFEF2575Percent.Text = String.Format("{0:0.0}%", fef2575Percent);
        }
        lblPEFR.Text = Document.PEFR != null ? Document.PEFR.ToString() : "";
        lblPEFRPred.Text = Document.PredictedPEFR != null ? Document.PredictedPEFR.ToString() : "";
        if (Document.PEFR != null && Document.PEFR > 0 && Document.PredictedPEFR != null && Document.PredictedPEFR > 0)
        {
            pefrPercent = (Document.PEFR / Document.PredictedPEFR) * 100;
            lblPEFRPercent.Text = String.Format("{0:0.0}%", pefrPercent);
        }

        lblBestTestEver.Text = Document.BestTestEver == true ? "Yes" : Document.BestTestEver == false ? "No" : "";


        
        //Trials Section
        lblBestFVC.Text = Document.FVC != null ? Document.FVC.ToString() : "";
        lblBestFev1.Text = Document.FEV1 != null ? Document.FEV1.ToString() : "";
        lblBestFEV1FVC.Text = Document.FEV1FVC != null ? Document.FEV1FVC.ToString() : "";
        lblBestFEF2575.Text = Document.FEF2575 != null ? Document.FEF2575.ToString() : "";
        lblBestPEFR.Text = Document.PEFR != null ? Document.PEFR.ToString() : "";

        lblBestTrialNumber.Text = Document.BestTestTrialNumber != null ? Document.BestTestTrialNumber.ToString() : "";
        lblBestAcceptableTest.Text = Document.BestTestAcceptableTest == true ? "Yes" : Document.BestTestAcceptableTest == false ? "No" : "";  

        lbl2BestFVC.Text = Document.SecondBestFVC != null ? Document.SecondBestFVC.ToString() : "";
        lbl3BestFVC.Text = Document.ThirdBestFVC != null ? Document.ThirdBestFVC.ToString() : "";

        lbl2BestFEV1.Text = Document.SecondBestFEV1 != null ? Document.SecondBestFEV1.ToString() : "";
        lbl3BestFEV1.Text = Document.ThirdBestFEV1 != null ? Document.ThirdBestFEV1.ToString() : "";

        lbl2BestFEV1FVC.Text = Document.SecondBestFEV1FVC != null ? Document.SecondBestFEV1FVC.ToString() : "";
        lbl3BestFEV1FVC.Text = Document.ThirdBestFEV1FVC != null ? Document.ThirdBestFEV1FVC.ToString() : "";

        lbl2BestFEF2575.Text = Document.SecondBestFEF2575 != null ? Document.SecondBestFEF2575.ToString() : "";
        lbl3BestFEF2575.Text = Document.ThirdBestFEF2575 != null ? Document.ThirdBestFEF2575.ToString() : "";

        lbl2BestPEFR.Text = Document.SecondBestPEFR != null ? Document.SecondBestPEFR.ToString() : "";
        lbl3BestPEFR.Text = Document.ThirdBestPEFR != null ? Document.ThirdBestPEFR.ToString() : "";

        lbl2BestTrialNumber.Text = Document.SecondBestTrialNumber != null ? Document.SecondBestTrialNumber.ToString() : "";
        lbl3BestTrialNumber.Text = Document.ThirdBestTrialNumber != null ? Document.ThirdBestTrialNumber.ToString() : "";

        lbl2BestAcceptableTest.Text = Document.SecondBestAcceptableTest == true ? "Yes" : Document.SecondBestAcceptableTest == false ? "No" : "";
        lbl3BestAcceptableTest.Text = Document.ThirdBestAcceptableTest == true ? "Yes" : Document.SecondBestAcceptableTest == false ? "No" : "";

        lbl2BestFEV1FVC.Text = Document.SecondBestFEV1FVC != null ? Document.SecondBestFEV1FVC.ToString() : "";
        lbl3BestFEV1FVC.Text = Document.ThirdBestFEV1FVC != null ? Document.ThirdBestFEV1FVC.ToString() : "";
        
        //Analysis
        float? fvcPercentBaseline = 0;
        float? fev1PercentBaseline = 0;
        float? fev1fvcPercentBaseline = 0;
        float? fef2575PercentBaseline = 0;
        float? pefrPercentBaseline = 0;

        lblBaselineDateofTest.Text = Document.BaselineDateofTest != null ? Document.BaselineDateofTest : string.Empty;
        lblBaselineAge.Text = Document.BaselineAgeOfPatientDuringTest != null ? Document.BaselineAgeOfPatientDuringTest.ToString() : "";
        lblBaselineFVC.Text = Document.BaselineFVC != null ? Document.BaselineFVC.ToString() : "";
        lblBaselineFEV1.Text = Document.BaselineFEV1 != null ? Document.BaselineFEV1.ToString() : "";
        lblBaselineFEV1FVC.Text = Document.BaselineFEV1FVC != null ? Document.BaselineFEV1FVC.ToString() : "";
        lblBaselineFEF2575.Text = Document.BaselineFEF2575 != null ? Document.BaselineFEF2575.ToString() : "";
        lblBaselinePEFR.Text = Document.BaselinePEFR != null ? Document.BaselinePEFR.ToString() : "";

        lblBaselineFVCPred.Text = Document.BaselinePredictedFVC != null ? Document.BaselinePredictedFVC.ToString() : "";
        lblBaselineFEV1Pred.Text = Document.BaselinePredictedFEV1 != null ? Document.BaselinePredictedFEV1.ToString() : "";
        lblBaselineFEV1FVCPred.Text = Document.BaselinePredictedFEV1FVC != null ? Document.BaselinePredictedFEV1FVC.ToString() : "";
        lblBaselineFEF2575Pred.Text = Document.BaselinePredictedFEF2575 != null ? Document.BaselinePredictedFEF2575.ToString() : "";
        lblBaselinePEFRPred.Text = Document.BaselinePredictedPEFR != null ? Document.BaselinePredictedPEFR.ToString() : "";

        if (Document.BaselineFVC != null && Document.BaselineFVC > 0 && Document.BaselinePredictedFVC != null && Document.BaselinePredictedFVC > 0)
        {
            fvcPercentBaseline = (Document.BaselineFVC / Document.BaselinePredictedFVC) * 100;
            lblBaselineFVCPercent.Text = String.Format("{0:0.0}%", fvcPercentBaseline);
        }

        if (Document.BaselineFEV1 != null && Document.BaselineFEV1 > 0 && Document.BaselinePredictedFEV1 != null && Document.BaselinePredictedFEV1 > 0)
        {
            fev1PercentBaseline = (Document.BaselineFEV1 / Document.BaselinePredictedFEV1) * 100;
            lblBaselineFEV1Percent.Text = String.Format("{0:0.0}%", fev1PercentBaseline);
        }

        if (Document.BaselineFEV1FVC != null && Document.BaselineFEV1FVC > 0 && Document.BaselinePredictedFEV1FVC != null && Document.BaselinePredictedFEV1FVC > 0)
        {
            fev1fvcPercentBaseline = (Document.BaselineFEV1FVC / Document.BaselinePredictedFEV1FVC) * 100;
            lblBaselineFEV1FVCPercent.Text = String.Format("{0:0.0}%", fev1fvcPercentBaseline);
        }

        if (Document.BaselineFEF2575 != null && Document.BaselineFEF2575 > 0 && Document.BaselinePredictedFEF2575 != null && Document.BaselinePredictedFEF2575 > 0)
        {
            fef2575PercentBaseline = (Document.BaselineFEF2575 / Document.BaselinePredictedFEF2575) * 100;
            lblBaselineFEF2575Percent.Text = String.Format("{0:0.0}%", fef2575PercentBaseline);
        }

        if (Document.BaselinePEFR != null && Document.BaselinePEFR > 0 && Document.BaselinePredictedPEFR != null && Document.BaselinePredictedPEFR > 0)
        {
            pefrPercentBaseline =  (Document.BaselinePEFR / Document.BaselinePredictedPEFR) * 100;
            lblBaselinePEFRPercent.Text = String.Format("{0:0.0}%", pefrPercentBaseline);
        }
       
        lblCurrentDateofTest.Text = Document.TestDate.HasValue ? Document.TestDate.Value.ToShortDateString() : string.Empty;
        lblCurrentAge.Text = Document.PatientAge != null ? Document.PatientAge.ToString() : "";
        lblCurrentFVC.Text = Document.FVC != null ? Document.FVC.ToString() : "";
        lblCurrentFev1.Text = Document.FEV1 != null ? Document.FEV1.ToString() : "";
        lblCurrentFEV1FVC.Text = Document.FEV1FVC != null ? Document.FEV1FVC.ToString() : "";
        lblCurrentFEF2575.Text = Document.FEF2575 != null ? Document.FEF2575.ToString() : "";
        lblCurrentPEFR.Text = Document.PEFR != null ? Document.PEFR.ToString() : "";

        lblCurrentFVCPred.Text = Document.PredictedFVC != null ? Document.PredictedFVC.ToString() : "";
        lblCurrentFEV1Pred.Text = Document.PredictedFEV1 != null ? Document.PredictedFEV1.ToString() : "";
        lblCurrentFEV1FVCPred.Text = Document.PredictedFEV1FVC != null ? Document.PredictedFEV1FVC.ToString() : "";
        lblCurrentFEF2575Pred.Text = Document.PredictedFEF2575 != null ? Document.PredictedFEF2575.ToString() : "";
        lblCurrentPEFRPred.Text = Document.PredictedPEFR != null ? Document.PredictedPEFR.ToString() : "";
        
        lblCurrentFVCPercent.Text = lblFVCPercent.Text;
        lblCurrentFEV1Percent.Text = lblFEV1Percent.Text;
        lblCurrentFEV1FVCPercent.Text = lblFEV1FVCPercent.Text;
        lblCurrentFEF2575Percent.Text = lblFEF2575Percent.Text;
        lblCurrentPEFRPercent.Text = lblPEFRPercent.Text;

        
        if (fvcPercent > 0 && fvcPercentBaseline > 0)
        {
            lblFVCChange.Text = String.Format("{0:0.0}%", (fvcPercent / fvcPercentBaseline) * 100);
        }

        if (fev1Percent > 0 && fev1PercentBaseline > 0)
        {
            lblFEV1Change.Text = String.Format("{0:0.0}%", (fev1Percent / fev1PercentBaseline) * 100);
        }

        if (fev1fvcPercent > 0 && fev1fvcPercentBaseline > 0)
        {
            lblFEV1FVCChange.Text = String.Format("{0:0.0}%", (fev1fvcPercent / fev1fvcPercentBaseline) * 100);
        }
        

        //Classification
        lblFVCRestrictiveClassification.Text = Document.FVCRestrictiveClassification != null ? Document.FVCRestrictiveClassification.ToString() : "";
        lblFEV1ObstructiveClassification.Text = Document.FEV1ObstructiveClassification != null ? Document.FEV1ObstructiveClassification.ToString() : "";
        lblNIOSHRespiratorClassification.Text = Document.NIOSHRespiratorClassification != null ? Document.NIOSHRespiratorClassification.ToString() : "";

        //Demographics
        lblSex.Text = Document.Sex != null ? Document.Sex.ToString() : "";
        lblRace.Text = Document.Race != null ? Document.Race.ToString() : "";
        lblCorrectionPercent.Text = Document.CorrectionPercent != null ? Document.CorrectionPercent.ToString() + " <b>%</b>" : "";
        lblHeightIn.Text = Document.HeightInches != null ? Document.HeightInches.ToString() + "<b> In</b>" : "";
        lblHeightCM.Text = Document.HeightCM != null ? Document.HeightCM.ToString() + "<b> CM</b>" : "";
        lblWeightLB.Text = Document.WeightPounds != null ? Document.WeightPounds.ToString() + "<b> Lb</b>" : "";
        lblWeightKG.Text = Document.WeightKG != null ? Document.WeightKG.ToString() + "<b> KG</b>" : "";
        lblBMI.Text = Document.Bmi != null ? Document.Bmi.ToString() : "";
        lblBarometric.Text = Document.BarometricmmHg != null ? Document.BarometricmmHg.ToString() + " <b>mm Hg</b>" : "";
        lblTempF.Text = Document.RoomtTempFahrenheit != null ? Document.RoomtTempFahrenheit.ToString() + "<b> F</b>" : "";
        lblTempC.Text = Document.RoomTempCelsius != null ? Document.RoomTempCelsius.ToString() + " <b>C</b>" : "";
        lblBTPS.Text = Document.Btps != null ? Document.Btps.ToString() : "";

        //Reference
        lblPredictedValuesMethod.Text = Document.PredictedValuesMethod != null ? Document.PredictedValuesMethod.ToString() : "";
        if (Document.PredictedValuesMethod!= null )
        {
            if (Document.PredictedValuesMethod == "0")
                lblPredictedValuesMethod.Text = "Knudson (1987)/IMTS";
            else if (Document.PredictedValuesMethod == "1")
                lblPredictedValuesMethod.Text = "J Morris";
            else if (Document.PredictedValuesMethod == "2")
                lblPredictedValuesMethod.Text = "ECCS";
            else if (Document.PredictedValuesMethod == "3")
                lblPredictedValuesMethod.Text = "Knudson (1976)";
            else if (Document.PredictedValuesMethod == "4")
                lblPredictedValuesMethod.Text = "Knudson (1983)";
            else if (Document.PredictedValuesMethod == "5")
                lblPredictedValuesMethod.Text = "NHANES (1999)";

        }
        
        //NetHealth.WoundExpert.Services.

        lblCalibrationDate.Text = Document.CalibrationDate != null ? Document.CalibrationDate.Value.ToShortDateString() : "";
        lblCalibrationTime.Text = Document.CalibrationTime != null ? Document.CalibrationTime.ToString() : "";
        lblCalibrationBy.Text = Document.CalibrationBy != null ? Document.CalibrationBy.ToString() : "";

        

        //Result
        lblResults.Text = Document.Result != null ? Document.Result.ToString() : "";
        lblNextDue.Text = Document.NextDue != null ? Document.NextDue.Value.ToShortDateString() : "";
    }

    private void HideAnswers()
    {
        //hide logic in here

        #region  General
        if (Document.FVC == null)
            trFVC.Visible = false;
        else
            trFVC.Visible = true;

        if (Document.FEV1 == null)
            trFEV1.Visible = false;
        else
            trFEV1.Visible = true;

        if (Document.FEV1FVC == null)
            trFEV1FVC.Visible = false;
        else
            trFEV1FVC.Visible = true;

        if (Document.PEFR== null)
            trFEF2575.Visible = false;
        else
            trFEF2575.Visible = true;

        if (Document.PEFR == null)
            trPEFR.Visible = false;
        else
            trPEFR.Visible = true;

        if (Document.PostTest == null)
            trPostTest.Visible = false;
        else
            trPostTest.Visible = true;

        if (Document.BestTestEver == null)
            trBestTestEver.Visible = false;
        else
            trBestTestEver.Visible = true;


        if (Document.FVC == null && Document.FEV1 == null && Document.FEV1FVC == null && Document.PEFR == null && Document.PEFR == null && Document.PostTest == null && Document.BestTestEver == null )
            divSpirometryExamGeneralVales.Visible = false;
        else
            divSpirometryExamGeneralVales.Visible = true;
        
        #endregion 

        #region Demographics
        if (Document.Sex == null || Document.Sex.ToString() == "" )
            trSex.Visible = false;
        else
            trSex.Visible = true;

        if (Document.Race == null || Document.Race.ToString() == "")
            trRace.Visible = false;
        else
            trRace.Visible = true;

        if (Document.CorrectionPercent == null)
            trCorrectionPercent.Visible = false;
        else
            trCorrectionPercent.Visible = true;

        if (Document.HeightInches == null)
            trHeight.Visible = false;
        else
            trHeight.Visible = true;

        if (Document.WeightPounds == null)
            trWeight.Visible = false;
        else
            trWeight.Visible = true;

        if (Document.Bmi == null)
            trBMI.Visible = false;
        else
            trBMI.Visible = true;

        if (Document.RoomtTempFahrenheit == null)
            trRoomTemp.Visible = false;
        else
            trRoomTemp.Visible = true;

        if (Document.BarometricmmHg == null)
            trBarometric.Visible = false;
        else
            trBarometric.Visible = true;

        if (Document.Btps == null)
            trBTPS.Visible = false;
        else
            trBTPS.Visible = true;

        if ((Document.Sex == null || Document.Sex.ToString() == "") && 
            (Document.Race == null || Document.Race.ToString() == "" ) && 
            Document.CorrectionPercent == null && 
            Document.HeightInches == null && 
            Document.WeightPounds == null && 
            Document.Bmi == null && 
            Document.RoomtTempFahrenheit == null && 
            Document.BarometricmmHg == null && 
            Document.Btps == null)
            divDemographics.Visible = false;
        else
            divDemographics.Visible = true;
#endregion

        #region Reference
        if (Document.PredictedValuesMethod == null || Document.PredictedValuesMethod == string.Empty)
            trPredictedValuesMethod.Visible = false;
        else
            trPredictedValuesMethod.Visible = true;

        if (Document.CalibrationDate == null)
            trCalibrationDate.Visible = false;
        else
            trCalibrationDate.Visible = true;

        if (Document.CalibrationTime == null || Document.CalibrationTime == string.Empty)
            trCalibrationTime.Visible = false;
        else
            trCalibrationTime.Visible = true;

        if (Document.CalibrationBy == null || Document.CalibrationBy == string.Empty)
            trCalibrationBy.Visible = false;
        else
            trCalibrationBy.Visible = true;

        if ((Document.PredictedValuesMethod == null || Document.PredictedValuesMethod == string.Empty) && 
            Document.CalibrationDate == null &&
            (Document.CalibrationTime == null || Document.CalibrationTime == string.Empty) &&
            (Document.CalibrationBy == null || Document.CalibrationBy == string.Empty))
            divReference.Visible = false;
        else
            divReference.Visible = true;
        #endregion 

        #region  Results
        if (Document.NextDue == null)
            trNextDue.Visible = false;
        else
            trNextDue.Visible = true;
        #endregion 

    }

    #endregion

}