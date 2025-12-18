
using System;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VisionExamDocumentModel : BaseDocumentModel
    {
        #region Properties

        [Display(Name = "Vision Exam ID")]
        [UIHint("Int")]
        public int? VisionExamId { get; set; }

        //General Section//
        [Display(Name = "Test Date")]
        public DateTime? TestDate { get; set; }
        
        [Display(Name = "Patient Age")]
        [UIHint("Int")]
        public int? PatientAge { get; set; }
        
        [Display(Name = "Examiner")]
        [UIHint("Int")]
        public int? Examiner { get; set; }
        
        [Display(Name = "Change Rx")]
        public bool ChangeRx { get; set; }
        
        [Display(Name = "Patient Referred")]
        public bool PatientReferred { get; set; }
        
        [Display(Name = "Baseline Test")]
        public bool BaselineTest { get; set; }

        //Vision Test Results ( Uncorrected ) Section//
        [Display(Name = "Both Eyes")]
        [UIHint("Int")]
        public int? FarPointUncorrectedBothEyes { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? FarPointUncorrectedLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? FarPointUncorrectedRight { get; set; }
        
        [Display(Name = "Depth")]
        [UIHint("Int")]
        public int? FarPointUncorrectedDepth { get; set; }
        
        [Display(Name = "Vertical")]
        [UIHint("Int")]
        public int? FarPointUncorrectedVertical { get; set; }
        
        [Display(Name = "Lateral")]
        [UIHint("Int")]
        public int? FarPointUncorrectedLateral { get; set; }

        [Display(Name = "Both Eyes")]
        [UIHint("Int")]
        public int? NearPointUncorrectedBothEyes { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? NearPointUncorrectedLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? NearPointUncorrectedRight { get; set; }
        
        [Display(Name = "Lateral")]
        [UIHint("Int")]
        public int? NearPointUncorrectedLateral { get; set; }

        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? PeripheralUncorrectedLeft { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? PeripheralUncorrectedNasalLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? PeripheralUncorrectedRight { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? PeripheralUncorrectedNasalRight { get; set; }

        //Color Blindness Section//
        [UIHint("Int")]
        public int? ColorTestUsedId { get; set; }
        
        [Display(Name = "Color Test Used")]
        public string ColorTestUsedText { get; set; }
        
        [Display(Name = "A")]
        public bool ColorPlatesMissedA { get; set; }
        
        [Display(Name = "B")]
        public bool ColorPlatesMissedB { get; set; }
        
        [Display(Name = "C")]
        public bool ColorPlatesMissedC { get; set; }
        
        [Display(Name = "D")]
        public bool ColorPlatesMissedD { get; set; }
        
        [Display(Name = "E")]
        public bool ColorPlatesMissedE { get; set; }
        
        [Display(Name = "F")]
        public bool ColorPlatesMissedF { get; set; }
        
        [UIHint("Int")]
        public int? IshiharaColorTestNumerator { get; set; }
        [UIHint("Int")]
        public int? IshiharaColorTestDenominator { get; set; }
        [UIHint("Int")]
        public int? FamsworthMunsell100HueTestTotalErrorScore { get; set; }
        [UIHint("Int")]
        public int? FamsworthMunsellDichotomousD15TestTotalErrorScore { get; set; }

        //Glasses Section//
        [Display(Name = "Wearing Glasses")]
        public bool WearingGlasses { get; set; }
        
        [Display(Name = "Wearing Contacts")]
        public bool WearingContacts { get; set; }
        
        [UIHint("Int")]
        public int? TypeId { get; set; }
        
        [Display(Name = "Type")]
        public string TypeText { get; set; }

        //Vision Test Results ( Corrected )//
        [Display(Name = "Both Eyes")]
        [UIHint("Int")]
        public int? FarPointCorrectedBothEyes { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? FarPointCorrectedLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? FarPointCorrectedRight { get; set; }
        
        [Display(Name = "Depth")]
        [UIHint("Int")]
        public int? FarPointCorrectedDepth { get; set; }
        
        [Display(Name = "Vertical")]
        [UIHint("Int")]
        public int? FarPointCorrectedVertical { get; set; }
        
        [Display(Name = "Lateral")]
        [UIHint("Int")]
        public int? FarPointCorrectedLateral { get; set; }

        [Display(Name = "Both Eyes")]
        [UIHint("Int")]
        public int? NearPointCorrectedBothEyes { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? NearPointCorrectedLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? NearPointCorrectedRight { get; set; }
        
        [Display(Name = "Lateral")]
        [UIHint("Int")]
        public int? NearPointCorrectedLateral { get; set; }

        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? PeripheralCorrectedLeft { get; set; }
        
        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? PeripheralCorrectedNasalLeft { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? PeripheralCorrectedRight { get; set; }
        
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? PeripheralCorrectedNasalRight { get; set; }

        //Results//
        [UIHint("Int")]
        public int? ResultsId { get; set; }
        
        [Display(Name = "Results")]
        public string ResultsText { get; set; }
        
        [Display(Name = "Next Due")]
        public DateTime? NextDue { get; set; }

        [Display(Name = "Visual Acuity Distance Used")]
        [UIHint("Int")]
        public int VisualAcuityDistanceUsed { get; set; }

        #endregion

        #region Computed Properties

        // Far Point Uncorrected display with 20/ prefix
        [Display(Name = "Both Eyes")]
        public string FarPointUncorrectedBothEyesText => 
            FarPointUncorrectedBothEyes.HasValue ? $"20 / {FarPointUncorrectedBothEyes.Value}" : "20 /";

        [Display(Name = "Left")]
        public string FarPointUncorrectedLeftText => 
            FarPointUncorrectedLeft.HasValue ? $"20 / {FarPointUncorrectedLeft.Value}" : "20 /";

        [Display(Name = "Right")]
        public string FarPointUncorrectedRightText => 
            FarPointUncorrectedRight.HasValue ? $"20 / {FarPointUncorrectedRight.Value}" : "20 /";

        // Near Point Uncorrected display with visual acuity distance
        [Display(Name = "Both Eyes")]
        public string NearPointUncorrectedBothEyesText => 
            NearPointUncorrectedBothEyes.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointUncorrectedBothEyes.Value}" : "20 /";

        [Display(Name = "Left")]
        public string NearPointUncorrectedLeftText => 
            NearPointUncorrectedLeft.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointUncorrectedLeft.Value}" : "20 /";

        [Display(Name = "Right")]
        public string NearPointUncorrectedRightText => 
            NearPointUncorrectedRight.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointUncorrectedRight.Value}" : "20 /";

        // Far Point Corrected display with 20/ prefix
        [Display(Name = "Both Eyes")]
        public string FarPointCorrectedBothEyesText => 
            FarPointCorrectedBothEyes.HasValue ? $"20 / {FarPointCorrectedBothEyes.Value}" : "20 /";

        [Display(Name = "Left")]
        public string FarPointCorrectedLeftText => 
            FarPointCorrectedLeft.HasValue ? $"20 / {FarPointCorrectedLeft.Value}" : "20 /";

        [Display(Name = "Right")]
        public string FarPointCorrectedRightText => 
            FarPointCorrectedRight.HasValue ? $"20 / {FarPointCorrectedRight.Value}" : "20 /";

        // Near Point Corrected display with visual acuity distance
        [Display(Name = "Both Eyes")]
        public string NearPointCorrectedBothEyesText => 
            NearPointCorrectedBothEyes.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointCorrectedBothEyes.Value}" : "20 /";

        [Display(Name = "Left")]
        public string NearPointCorrectedLeftText => 
            NearPointCorrectedLeft.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointCorrectedLeft.Value}" : "20 /";

        [Display(Name = "Right")]
        public string NearPointCorrectedRightText => 
            NearPointCorrectedRight.HasValue ? $"{VisualAcuityDistanceUsed} / {NearPointCorrectedRight.Value}" : "20 /";

        // Ishihara Color Test display
        [Display(Name = "Ishihara Color Test")]
        public string IshiharaColorTestText => 
            IshiharaColorTestNumerator.HasValue && IshiharaColorTestDenominator.HasValue 
                ? $"Passed {IshiharaColorTestNumerator.Value} out of {IshiharaColorTestDenominator.Value} plates tested"
                : "";

        [Display(Name = "Total Error Score")]
        public string FamsworthMunsell100HueTestText => 
            FamsworthMunsell100HueTestTotalErrorScore.HasValue 
                ? $"{FamsworthMunsell100HueTestTotalErrorScore.Value}"
                : "";

        [Display(Name = "Total Error Score")]
        public string FamsworthMunsellDichotomousD15TestText => 
            FamsworthMunsellDichotomousD15TestTotalErrorScore.HasValue 
                ? $"{FamsworthMunsellDichotomousD15TestTotalErrorScore.Value}"
                : "";

        #endregion

        #region Visibility Properties

        // Color test section visibility based on color test used
        public bool ShowColorPlatesMissed => ColorTestUsedText == "Unspecified";
        public bool ShowIshiharaColorTest => ColorTestUsedText == "Ishihara Color Test";
        public bool ShowFamsworthMunsell100HueTest => ColorTestUsedText == "Famsworth Munsell 100 Hue Test";
        public bool ShowFamsworthMunsellDichotomousD15Test => ColorTestUsedText == "Famsworth Munsell Dichotomous D-15 Test";

        #endregion

        #region Constructor

        public VisionExamDocumentModel()
        {
            //General Section//
            ChangeRx = false;
            PatientReferred = false;
            BaselineTest = false;

            //Color Blindness Section//
            ColorPlatesMissedA = false;
            ColorPlatesMissedB = false;
            ColorPlatesMissedC = false;
            ColorPlatesMissedD = false;
            ColorPlatesMissedE = false;
            ColorPlatesMissedF = false;

            //Glasses Section//
            WearingGlasses = false;
            WearingContacts = false;
        }

        #endregion
    }
}
