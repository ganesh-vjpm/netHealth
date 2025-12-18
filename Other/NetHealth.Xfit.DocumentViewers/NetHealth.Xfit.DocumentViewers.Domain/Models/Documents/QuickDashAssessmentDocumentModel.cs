
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class QuickDashOutcomeMeasureDocumentModel : BaseDocumentModel
    {
        public int? QuickDashOutcomeMeasureId { get; set; }
        public float? ManualQuickDASHScore { get; set; }
        public float? ManualWorkModuleScore { get; set; }
        public float? ManualSportArtModuleScore { get; set; }
        public float? QuickDASHScore { get; set; }
        public float? WorkModuleScore { get; set; }
        public float? SportArtModuleScore { get; set; }
        public int? OpenJar { get; set; }
        public int? HeavyHouseholdChores { get; set; }
        public int? CarryBagBriefcase { get; set; }
        public int? WashBack { get; set; }
        public int? UseKnife { get; set; }
        public int? RecreationalActivities { get; set; }
        public int? SocialActivities { get; set; }
        public int? RegularDailyActivities { get; set; }
        public int? ArmShoulderHandPain { get; set; }
        public int? Tingling { get; set; }
        public int? DifficultySleeping { get; set; }
        public bool WorkModuleSkipped { get; set; }
		[Display(Name = "Please indicate what your job/work is")]
		public string WorkActivity { get; set; }
        public int? WorkModuleUsualTechnique { get; set; }
        public int? WorkModuleArmShoulderHandPain { get; set; }
        public int? WorkModuleWorkWell { get; set; }
        public int? WorkModuleUsualTimeDoingWork { get; set; }
        public bool SportArtModuleSkipped { get; set; }
		[Display(Name = "Please indicate the sport or instrument which is most important to you")]
		public string SportInstrumentPerformed { get; set; }
        public int? SportArtUsualTechnique { get; set; }
        public int? SportArtArmShoulderHandPain { get; set; }
        public int? SportArtPlayingWell { get; set; }
        public int? SportArtUsualTimePracticing { get; set; }
		[Display(Name = "QuickDASH Outcome Measure Comments")]
		public string Comments { get; set; }

        public readonly string QUICK_DASH_SCORE_NAME = "QuickDASH Outcome Measure";
        public readonly string QUICK_DASH_WORK_SCORE_NAME = "QuickDASH-Work";
        public readonly string QUICK_DASH_SPORT_ART_SCORE_NAME = "QuickDASH-Sports/Performing Arts";

        // Visibility properties
        public bool HasScores => ManualQuickDASHScore.HasValue || ManualWorkModuleScore.HasValue || ManualSportArtModuleScore.HasValue;

        public bool HasAssessmentItems => QuickDASHScore.HasValue;

        public bool HasWorkModule => WorkModuleScore.HasValue;

        public bool HasSportArtModule => SportArtModuleScore.HasValue;

        // Helper method to format answers
        public string FormatAnswer(int? value)
        {
            switch (value)
            {
                case 1:
                    return "(1) No Difficulty";
                case 2:
                    return "(2) Mild Difficulty";
                case 3:
                    return "(3) Moderate Difficulty";
                case 4:
                    return "(4) Severe Difficulty";
                case 5:
                    return "(5) Unable";
                default:
                    return "";
            }
        }

        public string FormatSocialActivitiesAnswer(int? value)
        {
            switch (value)
            {
                case 1:
                    return "(1) Not At All";
                case 2:
                    return "(2) Slightly";
                case 3:
                    return "(3) Moderately";
                case 4:
                    return "(4) Quite a Bit";
                case 5:
                    return "(5) Extremely";
                default:
                    return "";
            }
        }

        public string FormatRegularDailyActivitiesAnswer(int? value)
        {
            switch (value)
            {
                case 1:
                    return "(1) Not Limited At All";
                case 2:
                    return "(2) Slightly Limited";
                case 3:
                    return "(3) Moderately Limited";
                case 4:
                    return "(4) Very Limited";
                case 5:
                    return "(5) Unable";
                default:
                    return "";
            }
        }

        public string FormatSeverityAnswer(int? value)
        {
            switch (value)
            {
                case 1:
                    return "(1) None";
                case 2:
                    return "(2) Mild";
                case 3:
                    return "(3) Moderate";
                case 4:
                    return "(4) Severe";
                case 5:
                    return "(5) Extreme";
                default:
                    return "";
            }
        }

        public QuickDashOutcomeMeasureDocumentModel()
        {
            Comments = string.Empty;
        }
    }
}
