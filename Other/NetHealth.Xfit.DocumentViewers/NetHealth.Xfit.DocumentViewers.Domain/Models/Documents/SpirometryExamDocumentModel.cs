using System;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SpirometryExamDocumentModel : BaseDocumentModel
    {
        public int? SpirometryExamId { get; set; }
        public DateTime? TestDate { get; set; }
        public string TestTime { get; set; }
        public int? PatientAge { get; set; }
        public int? SpirometerId { get; set; }
        public string SpirometerName { get; set; }
        public string Examiner { get; set; }
        public string ExaminerName { get; set; }
        public bool? BaselineTest { get; set; }

        //Current 
        public float? FVC { get; set; }
        public float? FEV1 { get; set; }
        public float? FEV1FVC { get; set; }
        public float? FEF2575 { get; set; }
        public float? PEFR { get; set; }
        public float? PredictedFVC { get; set; }
        public float? PredictedFEV1 { get; set; }
        public float? PredictedFEV1FVC { get; set; }
        public float? PredictedFEF2575 { get; set; }
        public float? PredictedPEFR { get; set; }
        public bool? PostTest { get; set; }
        public bool? BestTestEver { get; set; }

        //Best Test Trial (Current Test in General IS BEST TRIAL)
        public string BestTestTrialNumber { get; set; }
        public bool? BestTestAcceptableTest { get; set; }

        //Second Best Trial
        public string SecondBestFVC { get; set; }
        public string SecondBestFEV1 { get; set; }
        public string SecondBestFEV1FVC { get; set; }
        public string SecondBestFEF2575 { get; set; }
        public string SecondBestPEFR { get; set; }
        public string SecondBestTrialNumber { get; set; }
        public bool? SecondBestAcceptableTest { get; set; }

        //Third Best Trial
        public string ThirdBestFVC { get; set; }
        public string ThirdBestFEV1 { get; set; }
        public string ThirdBestFEV1FVC { get; set; }
        public string ThirdBestFEF2575 { get; set; }
        public string ThirdBestPEFR { get; set; }
        public string ThirdBestTrialNumber { get; set; }
        public bool? ThirdBestAcceptableTest { get; set; }

        //Baseline Test and Predicteds
        public string BaselineDateofTest { get; set; }
        public string BaselineAgeOfPatientDuringTest { get; set; }
        public float? BaselineFVC { get; set; }
        public float? BaselineFEV1 { get; set; }
        public float? BaselineFEV1FVC { get; set; }
        public float? BaselineFEF2575 { get; set; }
        public float? BaselinePEFR { get; set; }
        public float? BaselinePredictedFVC { get; set; }
        public float? BaselinePredictedFEV1 { get; set; }
        public float? BaselinePredictedFEV1FVC { get; set; }
        public float? BaselinePredictedFEF2575 { get; set; }
        public float? BaselinePredictedPEFR { get; set; }

        //Classifications
        public string FVCRestrictiveClassification { get; set; }
        public string FEV1ObstructiveClassification { get; set; }
        public string NIOSHRespiratorClassification { get; set; }

        //Demographics & Environment
        public string Sex { get; set; }
        public string Race { get; set; }
        public float? CorrectionPercent { get; set; }
        public float? HeightInches { get; set; }
        public float? HeightCM { get; set; }
        public float? WeightPounds { get; set; }
        public float? WeightKG { get; set; }
        public float? Bmi { get; set; }
        public float? RoomTempCelsius { get; set; }
        public float? RoomtTempFahrenheit { get; set; }
        public float? BarometricmmHg { get; set; }
        public float? Btps { get; set; }
        public int? Ethnicity { get; set; }
        public string PredictedValuesMethod { get; set; }

        //Equipment
        public DateTime? CalibrationDate { get; set; }
        public string CalibrationTime { get; set; }
        public string CalibrationBy { get; set; }

        //Misc
        public string Result { get; set; }
        public DateTime? NextDue { get; set; }
    }
}
