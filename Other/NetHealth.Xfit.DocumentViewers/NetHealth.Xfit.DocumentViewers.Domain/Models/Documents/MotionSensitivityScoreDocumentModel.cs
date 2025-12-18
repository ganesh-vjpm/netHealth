
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MotionSensitivityScoreDocumentModel : BaseDocumentModel
    {
        public int? MotionSensitivityScoreId { get; set; }

        [Display(Name = "Motion Sensitivity Quotient")]
        public float? MotionSensitivityManualScore { get; set; }
        
        [Display(Name = "Baseline Symptom Intensity")]
        public int? BaselineSymptomIntensity { get; set; }
        
        // Symptom Intensity (SI) properties
        public int? SittingtoSupineSI { get; set; }
        public int? SupinetoLeftSideSI { get; set; }
        public int? SupinetoRightSideSI { get; set; }
        public int? SupinetoSittingSI { get; set; }
        public int? LeftDixHallpikeSI { get; set; }
        public int? UpfromLeftSI { get; set; }
        public int? RightDixHallpikeSI { get; set; }
        public int? UpfromRightSI { get; set; }
        public int? SittingNosetoLeftKneeSI { get; set; }
        public int? HeadUpfromLeftKneeSI { get; set; }
        public int? SittingNosetoRightKneeSI { get; set; }
        public int? HeadUpfromRightKneeSI { get; set; }
        public int? SittingHeadTurnsSI { get; set; }
        public int? SittingNeckFlexionEextensionSI { get; set; }
        public int? TurnToRight180SI { get; set; }
        public int? TurnToLeft180SI { get; set; }
        
        // Symptom Duration (SD) properties
        public int? SittingtoSupineSD { get; set; }
        public int? SupinetoLeftSideSD { get; set; }
        public int? SupinetoRightSideSD { get; set; }
        public int? SupinetoSittingSD { get; set; }
        public int? LeftDixHallpikeSD { get; set; }
        public int? UpfromLeftSD { get; set; }
        public int? RightDixHallpikeSD { get; set; }
        public int? UpfromRightSD { get; set; }
        public int? SittingNosetoLeftKneeSD { get; set; }
        public int? HeadUpfromLeftKneeSD { get; set; }
        public int? SittingNosetoRightKneeSD { get; set; }
        public int? HeadUpfromRightKneeSD { get; set; }
        public int? SittingHeadTurnsSD { get; set; }
        public int? SittingNeckFlexionEextensionSD { get; set; }
        public int? TurnToRight180SD { get; set; }
        public int? TurnToLeft180SD { get; set; }
        
        // Score properties
        public int? SittingtoSupineScore { get; set; }
        public int? SupinetoLeftSideScore { get; set; }
        public int? SupinetoRightSideScore { get; set; }
        public int? SupinetoSittingScore { get; set; }
        public int? LeftDixHallpikeScore { get; set; }
        public int? UpfromLeftScore { get; set; }
        public int? RightDixHallpikeScore { get; set; }
        public int? UpfromRightScore { get; set; }
        public int? SittingNosetoLeftKneeScore { get; set; }
        public int? HeadUpfromLeftKneeScore { get; set; }
        public int? SittingNosetoRightKneeScore { get; set; }
        public int? HeadUpfromRightKneeScore { get; set; }
        public int? SittingHeadTurnsScore { get; set; }
        public int? SittingNeckFlexionEextensionScore { get; set; }
        public int? TurnToRight180Score { get; set; }
        public int? TurnToLeft180Score { get; set; }
        
        [Display(Name = "Total Score")]
        public int? TotalScore { get; set; }
        
        [Display(Name = "Motion Sensitivity Quotient")]
        public float? MotionSensitivityQuotient { get; set; }
        
        [Display(Name = "Motion Sensitivity Comments")]
        public string MotionSensitivityComments { get; set; }

        // Computed properties for formatted symptom duration values
        public string SittingtoSupineSDFormatted => FormatSymptomDuration(SittingtoSupineSD);
        public string SupinetoLeftSideSDFormatted => FormatSymptomDuration(SupinetoLeftSideSD);
        public string SupinetoRightSideSDFormatted => FormatSymptomDuration(SupinetoRightSideSD);
        public string SupinetoSittingSDFormatted => FormatSymptomDuration(SupinetoSittingSD);
        public string LeftDixHallpikeSDFormatted => FormatSymptomDuration(LeftDixHallpikeSD);
        public string UpfromLeftSDFormatted => FormatSymptomDuration(UpfromLeftSD);
        public string RightDixHallpikeSDFormatted => FormatSymptomDuration(RightDixHallpikeSD);
        public string UpfromRightSDFormatted => FormatSymptomDuration(UpfromRightSD);
        public string SittingNosetoLeftKneeSDFormatted => FormatSymptomDuration(SittingNosetoLeftKneeSD);
        public string HeadUpfromLeftKneeSDFormatted => FormatSymptomDuration(HeadUpfromLeftKneeSD);
        public string SittingNosetoRightKneeSDFormatted => FormatSymptomDuration(SittingNosetoRightKneeSD);
        public string HeadUpfromRightKneeSDFormatted => FormatSymptomDuration(HeadUpfromRightKneeSD);
        public string SittingHeadTurnsSDFormatted => FormatSymptomDuration(SittingHeadTurnsSD);
        public string SittingNeckFlexionEextensionSDFormatted => FormatSymptomDuration(SittingNeckFlexionEextensionSD);
        public string TurnToRight180SDFormatted => FormatSymptomDuration(TurnToRight180SD);
        public string TurnToLeft180SDFormatted => FormatSymptomDuration(TurnToLeft180SD);

        public bool HasAnyData =>
            BaselineSymptomIntensity.HasValue ||
            SittingtoSupineSI.HasValue || SittingtoSupineSD.HasValue || SittingtoSupineScore.HasValue ||
            SupinetoLeftSideSI.HasValue || SupinetoLeftSideSD.HasValue || SupinetoLeftSideScore.HasValue ||
            SupinetoRightSideSI.HasValue || SupinetoRightSideSD.HasValue || SupinetoRightSideScore.HasValue ||
            SupinetoSittingSI.HasValue || SupinetoSittingSD.HasValue || SupinetoSittingScore.HasValue ||
            LeftDixHallpikeSI.HasValue || LeftDixHallpikeSD.HasValue || LeftDixHallpikeScore.HasValue ||
            UpfromLeftSI.HasValue || UpfromLeftSD.HasValue || UpfromLeftScore.HasValue ||
            RightDixHallpikeSI.HasValue || RightDixHallpikeSD.HasValue || RightDixHallpikeScore.HasValue ||
            UpfromRightSI.HasValue || UpfromRightSD.HasValue || UpfromRightScore.HasValue ||
            SittingNosetoLeftKneeSI.HasValue || SittingNosetoLeftKneeSD.HasValue || SittingNosetoLeftKneeScore.HasValue ||
            HeadUpfromLeftKneeSI.HasValue || HeadUpfromLeftKneeSD.HasValue || HeadUpfromLeftKneeScore.HasValue ||
            SittingNosetoRightKneeSI.HasValue || SittingNosetoRightKneeSD.HasValue || SittingNosetoRightKneeScore.HasValue ||
            HeadUpfromRightKneeSI.HasValue || HeadUpfromRightKneeSD.HasValue || HeadUpfromRightKneeScore.HasValue ||
            SittingHeadTurnsSI.HasValue || SittingHeadTurnsSD.HasValue || SittingHeadTurnsScore.HasValue ||
            SittingNeckFlexionEextensionSI.HasValue || SittingNeckFlexionEextensionSD.HasValue || SittingNeckFlexionEextensionScore.HasValue ||
            TurnToRight180SI.HasValue || TurnToRight180SD.HasValue || TurnToRight180Score.HasValue ||
            TurnToLeft180SI.HasValue || TurnToLeft180SD.HasValue || TurnToLeft180Score.HasValue ||
            TotalScore.HasValue ||
            MotionSensitivityQuotient.HasValue;

        private string FormatSymptomDuration(int? value)
        {
            if (!value.HasValue) return "";
            
            return value.Value switch
            {
                0 => "0 (0-4)",
                1 => "1 (5-10)",
                2 => "2 (11-30)",
                3 => "3 (>30)",
                _ => value.ToString()
            };
        }

        public MotionSensitivityScoreDocumentModel()
        {
            MotionSensitivityComments = string.Empty;
        }
    }
}
