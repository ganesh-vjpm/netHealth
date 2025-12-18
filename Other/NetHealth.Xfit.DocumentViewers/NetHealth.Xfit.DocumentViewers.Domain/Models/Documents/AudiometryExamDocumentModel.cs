using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AudiometryExamDocumentModel : BaseDocumentModel
    {
        public int? AudiometryExamDocumentId { get; set; }
        public DateTime? TestDate { get; set; }
        public int? PatientAge { get; set; }
        public int? AudiometerId { get; set; }
        public string AudiometerName { get; set; }
        public int? Examiner { get; set; }
        public string ExaminerName { get; set; }
        public int? CaohcNumber { get; set; }
        public string TestType { get; set; }
        public string EarBaselineRevisedFor { get; set; }
        public bool? ShiftOccurred { get; set; }
        public bool? OshaRecordableShift { get; set; }
        public bool? OshaRecordableShiftOverride { get; set; }
        public string OverrideReason { get; set; }
        public int? Left500 { get; set; }
        public int? Left1000 { get; set; }
        public int? Left2000 { get; set; }
        public int? Left3000 { get; set; }
        public int? Left4000 { get; set; }
        public int? Left6000 { get; set; }
        public int? Left8000 { get; set; }
        public int? Right500 { get; set; }
        public int? Right1000 { get; set; }
        public int? Right2000 { get; set; }
        public int? Right3000 { get; set; }
        public int? Right4000 { get; set; }
        public int? Right6000 { get; set; }
        public int? Right8000 { get; set; }
        public DateTime? AcousticCalibrationDate { get; set; }
        public DateTime? ExhaustCalibrationDate { get; set; }
        public DateTime? ReadingDate { get; set; }
        public string SoundReading { get; set; }
        public string CheckedBy { get; set; }
        public string Result { get; set; }
        public DateTime? NextDue { get; set; }

        // fields not saved to instance table
        public int? BaselineLeft500 { get; set; }
        public int? BaselineLeft1000 { get; set; }
        public int? BaselineLeft2000 { get; set; }
        public int? BaselineLeft3000 { get; set; }
        public int? BaselineLeft4000 { get; set; }
        public int? BaselineLeft6000 { get; set; }
        public int? BaselineLeft8000 { get; set; }
        public int? BaselineLeftAge { get; set; }
        public int? BaselineRight500 { get; set; }
        public int? BaselineRight1000 { get; set; }
        public int? BaselineRight2000 { get; set; }
        public int? BaselineRight3000 { get; set; }
        public int? BaselineRight4000 { get; set; }
        public int? BaselineRight6000 { get; set; }
        public int? BaselineRight8000 { get; set; }
        public int? BaselineRightAge { get; set; }

        public int? ShiftLeft500 { get; set; }
        public int? ShiftLeft1000 { get; set; }
        public int? ShiftLeft2000 { get; set; }
        public int? ShiftLeft3000 { get; set; }
        public int? ShiftLeft4000 { get; set; }
        public int? ShiftLeft6000 { get; set; }
        public int? ShiftLeft8000 { get; set; }
        public int? ShiftRight500 { get; set; }

        public int? ShiftRight1000 { get; set; }
        public int? ShiftRight2000 { get; set; }
        public int? ShiftRight3000 { get; set; }
        public int? ShiftRight4000 { get; set; }
        public int? ShiftRight6000 { get; set; }
        public int? ShiftRight8000 { get; set; }

        public decimal? SpeechLeft { get; set; }
        public decimal? SpeechBaselineLeft { get; set; }
        public decimal? SpeechShiftsLeft { get; set; }
        public decimal? SpeechRight { get; set; }
        public decimal? SpeechBaselineRight { get; set; }
        public decimal? SpeechShiftsRight { get; set; }

        public decimal? TwoKfourKLeft { get; set; }
        public decimal? TwoKfourKBaselineLeft { get; set; }
        public decimal? TwoKfourKShiftsLeft { get; set; }
        public decimal? TwoKfourKRight { get; set; }
        public decimal? TwoKfourKBaselineRight { get; set; }
        public decimal? TwoKfourKShiftsRight { get; set; }

        public decimal? HighFreqLeft { get; set; }
        public decimal? HighFreqBaselineLeft { get; set; }
        public decimal? HighFreqShiftsLeft { get; set; }
        public decimal? HighFreqRight { get; set; }
        public decimal? HighFreqBaselineRight { get; set; }
        public decimal? HighFreqShiftsRight { get; set; }

        public string SpeechClassificationLeft { get; set; }
        public string SpeechClassificationRight { get; set; }

        public string HighFreqClassificationLeft { get; set; }
        public string HighFreqClassificationRight { get; set; }

        public string Asymmetry { get; set; }
        public string Referral { get; set; }
        public decimal? Pbi { get; set; }

        public decimal? ShiftLeftActual { get; set; }
        public decimal? ShiftRightActual { get; set; }

        public decimal? ShiftAgeCorrectedLeft { get; set; }
        public decimal? ShiftAgeCorrectedRight { get; set; }

       

    }
}
