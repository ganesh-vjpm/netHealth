using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FunctionalGaitAssessmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Functional Gait Assessment ID")]
        public int? FunctionalGaitAssessmentId { get; set; }
        
        [Display(Name = "Manual Score")]
        public int? FunctionalGaitAssessmentManualScore { get; set; }
        
        [Display(Name = "Assessment Score")]
        public int? FunctionalGaitAssessmentScore { get; set; }
        
        [Display(Name = "1. Gait Level Surface")]
        public int? GaitLevelSurface { get; set; }
        
        [Display(Name = "2. Change in Gait Speed")]
        public int? ChangeInGaitSpeed { get; set; }
        
        [Display(Name = "3. Gait with Horizontal Head Turns")]
        public int? GaitWithHorizontalHeadTurns { get; set; }
        
        [Display(Name = "4. Gait with Vertical Head Turns")]
        public int? GaitWithVerticalHeadTurns { get; set; }
        
        [Display(Name = "5. Gait and Pivot Turn")]
        public int? GaitAndPivotTurn { get; set; }
        
        [Display(Name = "6. Step over Obstacle")]
        public int? StepOverObstacle { get; set; }
        
        [Display(Name = "7. Gait with Narrow Base of Support")]
        public int? GaitWithNarrowBaseOfSupport { get; set; }
        
        [Display(Name = "8. Gait with Eyes Closed")]
        public int? GaitWithEyesClosed { get; set; }
        
        [Display(Name = "9. Ambulating Backwards")]
        public int? AmbulatingBackwards { get; set; }
        
        [Display(Name = "10. Steps")]
        public int? Steps { get; set; }
        
        [Display(Name = "Assistive Device Used During Test")]
        public string AssistiveDeviceUsedDuringTest { get; set; }
        
        [Display(Name = "Functional Gait Assessment Comments")]
        public string FunctionalGaitAssessmentComments { get; set; }

        // Computed properties for score descriptions (matching WebForms FormatAnswer logic)
        public string GaitLevelSurfaceDescription => GetGaitLevelSurfaceDescription();
        public string ChangeInGaitSpeedDescription => GetChangeInGaitSpeedDescription();
        public string GaitWithHorizontalHeadTurnsDescription => GetGaitWithHorizontalHeadTurnsDescription();
        public string GaitWithVerticalHeadTurnsDescription => GetGaitWithVerticalHeadTurnsDescription();
        public string GaitAndPivotTurnDescription => GetGaitAndPivotTurnDescription();
        public string StepOverObstacleDescription => GetStepOverObstacleDescription();
        public string GaitWithNarrowBaseOfSupportDescription => GetGaitWithNarrowBaseOfSupportDescription();
        public string GaitWithEyesClosedDescription => GetGaitWithEyesClosedDescription();
        public string AmbulatingBackwardsDescription => GetAmbulatingBackwardsDescription();
        public string StepsDescription => GetStepsDescription();

        // Visibility properties (matching WebForms HideAnswers logic)
        public bool ShouldShowAssistiveDevice => !string.IsNullOrWhiteSpace(AssistiveDeviceUsedDuringTest);
        public bool ShouldShowComments => !string.IsNullOrWhiteSpace(FunctionalGaitAssessmentComments);
        public bool ShouldShowAssessmentWorksheet => 
            GaitLevelSurface.HasValue || 
            ChangeInGaitSpeed.HasValue || 
            GaitWithHorizontalHeadTurns.HasValue || 
            GaitWithVerticalHeadTurns.HasValue || 
            GaitAndPivotTurn.HasValue || 
            StepOverObstacle.HasValue || 
            GaitWithNarrowBaseOfSupport.HasValue || 
            GaitWithEyesClosed.HasValue || 
            AmbulatingBackwards.HasValue || 
            Steps.HasValue;

        public FunctionalGaitAssessmentDocumentModel()
        {
            AssistiveDeviceUsedDuringTest = string.Empty;
            FunctionalGaitAssessmentComments = string.Empty;
        }

        // Private methods for score descriptions (matching WebForms FormatAnswer logic)
        private string GetGaitLevelSurfaceDescription()
        {
            return GaitLevelSurface switch
            {
                3 => FormatAnswer(GaitLevelSurface, "Normal: Walks 6 m (20 ft) in less than 5.5 seconds, no assistive devices, good speed, no evidence for imbalance, normal gait pattern, deviates no more than 15.24 cm, (6 in), outside of the 30.48 cm (12 in) walkway width."),
                2 => FormatAnswer(GaitLevelSurface, "Mild impairment: Walks 6 m (20 ft) in less than 7 seconds but greater than 5.5 seconds, uses assistive device, slower speed, mild gait deviations, deviates 15.24-25.4 cm (6-10 in) outside the 30.48 cm (12 in) walkway width."),
                1 => FormatAnswer(GaitLevelSurface, "Moderate impairment: Walks 6 m (20 ft), slow speed, abnormal gait pattern, evidence for imbalance, or deviates 25.4-38.1 cm (10-15 in) outside of the 30.48 cm (12 in) walkway width. Requires more than 7 seconds to ambulate 6 m (20 ft)."),
                0 => FormatAnswer(GaitLevelSurface, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations, deviates greater than 38.1 cm (15 in)outside of the 30.48 cm (12 in) walkway width or reaches and touches the wall."),
                _ => string.Empty
            };
        }

        private string GetChangeInGaitSpeedDescription()
        {
            return ChangeInGaitSpeed switch
            {
                3 => FormatAnswer(ChangeInGaitSpeed, "Normal: Able to smoothly change walking speed without loss of balance or gait deviation. Shows a significant difference in walking speeds between normal, fast, and slow speeds. Deviates no more than 15.24 cm (6 in) outside of the 30.48 cm (12 in) walkway width."),
                2 => FormatAnswer(ChangeInGaitSpeed, "Mild impairment: Is able to change speed but demonstrates mild gait deviations, 15.24-25.4 cm (6 in) outside of the 30.48 cm (12 in) walkway width, or changes speed or loses balance but is able to recover and resume walking."),
                1 => FormatAnswer(ChangeInGaitSpeed, "Moderate impairment: Makes only minor adjustments to walking speed, or accomplishes a change in speed with significant gait deviations, deviates 25.4–38.1 cm (10–15 in) outside the 30.48 cm (12-in) walkway width, or changes speed but loses balance but is able to recover and continue walking."),
                0 => FormatAnswer(ChangeInGaitSpeed, "Severe impairment: Cannot change speeds, deviates greater than 38.1 cm (15 in) outside 30.48 (12 in) walkway width, or loses balance and has to reach for wall or be caught."),
                _ => string.Empty
            };
        }

        private string GetGaitWithHorizontalHeadTurnsDescription()
        {
            return GaitWithHorizontalHeadTurns switch
            {
                3 => FormatAnswer(GaitWithHorizontalHeadTurns, "Normal: Performs head turns smoothly with no change in gait. Deviates no more than 15.24 cm (6 in) outside 30.48 cm (12 in) walkway width."),
                2 => FormatAnswer(GaitWithHorizontalHeadTurns, "Mild impairment: Performs head turns smoothly with slight change in gait velocity [e.g. minor disruption to smooth gait path]. Deviates 15.24-25.4 cm (6-10 in) outside 30.48 cm (12 in) walkway width, or uses an assistive device."),
                1 => FormatAnswer(GaitWithHorizontalHeadTurns, "Moderate impairment: Performs head turns with moderate change in gait velocity, slows down, deviates 25.4-38.1 cm (10-15 in) outside 30.48 cm (12 in) walkway width but recovers, but can continue to walk."),
                0 => FormatAnswer(GaitWithHorizontalHeadTurns, "Severe impairment: Performs tasks with severe disruption of gait, [eg. staggers 38.1 cm (15 in) outside 30.48 cm (12 in) walkway width, loses balance, stops, or reaches for wall]."),
                _ => string.Empty
            };
        }

        private string GetGaitWithVerticalHeadTurnsDescription()
        {
            return GaitWithVerticalHeadTurns switch
            {
                3 => FormatAnswer(GaitWithVerticalHeadTurns, "Normal: Performs head turns with no change in gait. Deviates no more than 15..24 cm (6 in) outside 30.48 cm (12 in) walkway width."),
                2 => FormatAnswer(GaitWithVerticalHeadTurns, "Mild impairment: Performs tasks with slight change in gait velocity, [eg. minor disruption to smooth gait path], deviates 15.24-25.4 cm (6-10 in)outside 30.48 cm (12 in) walkway width, or uses assistive device."),
                1 => FormatAnswer(GaitWithVerticalHeadTurns, "Moderate impairment: Performs task with moderate change in gait velocity, slows down, deviates 25.4-38.1 cm (12 in) outside 30.48 cm (12 in) walkway width but recovers, can continue to walk."),
                0 => FormatAnswer(GaitWithVerticalHeadTurns, "Severe impairment: Performs task with severe disruption or gait [eg. staggers outside 15 degree path, loses balance, stops reaches for wall]."),
                _ => string.Empty
            };
        }

        private string GetGaitAndPivotTurnDescription()
        {
            return GaitAndPivotTurn switch
            {
                3 => FormatAnswer(GaitAndPivotTurn, "Normal: Pivot turns safely within 3 seconds and stops quickly with no loss of balance."),
                2 => FormatAnswer(GaitAndPivotTurn, "Mild impairment: Pivot turns safely in 3 seconds and stops with no loss of balance, or pivot turns safely within 3 seconds and stops with mild imbalance. requires small steps to catch balance."),
                1 => FormatAnswer(GaitAndPivotTurn, "Moderate impairment: Turn slowly, requires verbal cueing, requires several small steps to catch balance following turn and stop."),
                0 => FormatAnswer(GaitAndPivotTurn, "Severe impairment: Cannot turn safely, requires assistance to turn and stop."),
                _ => string.Empty
            };
        }

        private string GetStepOverObstacleDescription()
        {
            return StepOverObstacle switch
            {
                3 => FormatAnswer(StepOverObstacle, "Normal: Is able to step over 2 stacked shoe boxes taped together 22.86 cm ( 9 in) total height without changing gait speed, no evidence of imbalance."),
                2 => FormatAnswer(StepOverObstacle, "Mild impairment: Is able to step over 1 shoe box 11.43 cm (4.5 in) total height without changing gait speed, no evidence of imbalance."),
                1 => FormatAnswer(StepOverObstacle, "Moderate impairment: Is able to step over one shoe box 11.43 cm (4.5 in) in total height but must slow down and adjust steps to clear box safely. May require verbal cueing."),
                0 => FormatAnswer(StepOverObstacle, "Severe impairment: Cannot perform without assistance."),
                _ => string.Empty
            };
        }

        private string GetGaitWithNarrowBaseOfSupportDescription()
        {
            return GaitWithNarrowBaseOfSupport switch
            {
                3 => FormatAnswer(GaitWithNarrowBaseOfSupport, "Normal: Is able to ambulate for 10 steps heel to toe with no staggering."),
                2 => FormatAnswer(GaitWithNarrowBaseOfSupport, "Mild impairment: Ambulates 7-9 steps."),
                1 => FormatAnswer(GaitWithNarrowBaseOfSupport, "Moderate impairment: Ambulates 4-7 steps."),
                0 => FormatAnswer(GaitWithNarrowBaseOfSupport, "Severe impairment: Ambulates less than 4 steps heel to toe or cannot perform without assistance."),
                _ => string.Empty
            };
        }

        private string GetGaitWithEyesClosedDescription()
        {
            return GaitWithEyesClosed switch
            {
                3 => FormatAnswer(GaitWithEyesClosed, "Normal: Walks 6 m (20 ft), no assistive devices, good speed, no evidence of imbalance, normal gait pattern, deviates no more than 15.24 (6 in) outside 30.48 cm (12 in) walkway width. Ambulates 6 m (20 ft) in less than 7 seconds."),
                2 => FormatAnswer(GaitWithEyesClosed, "Mild impairment: Walks 6 m (20 ft), uses assistive device, slower speed, mild gait deviations, deviates 15.25-25.4 cm (6-10 in) outside 30.48 cm (12 in) walkway width. Ambulates 6 m (20 ft) in less than 9 seconds, but greater than 7 seconds."),
                1 => FormatAnswer(GaitWithEyesClosed, "Moderate impairment: Walks 6 m (20 ft) slow speed, abnormal gait pattern, evidence for imbalance, deviates 25.4-38.1 cm (10-15 in) outside 30.48 cm (12 in) walkway width. Require more than 9 seconds to ambulate 6 m (20 ft)."),
                0 => FormatAnswer(GaitWithEyesClosed, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations or imbalance, deviates more than 38.1 cm (15 in) outside 30.48 cm (12 in)walkway width or will not attempt task."),
                _ => string.Empty
            };
        }

        private string GetAmbulatingBackwardsDescription()
        {
            return AmbulatingBackwards switch
            {
                3 => FormatAnswer(AmbulatingBackwards, "Normal: Walks 6 m (20 ft), no assistive devices, good speed, no evidence for imbalance, normal gait pattern, deviates no more than 15.24 m (6 in) outside 30.48 cm (12 in) walkway width."),
                2 => FormatAnswer(AmbulatingBackwards, "Mild impairment: Walks 6 m (20 ft), uses assistive device, slower speed, mild gait deviations, deviates 15.24-25.4 cm (6-10 in), outside 30.48 cm (12 in) walkway width."),
                1 => FormatAnswer(AmbulatingBackwards, "Moderate impairment: Walks 6 m (20 ft) slow speed, mild gait deviations, deviates 15.4-25.4 cm (6-10 in)outside 30.48 cm (12 in) walkway width."),
                0 => FormatAnswer(AmbulatingBackwards, "Severe impairment: Cannot walk 6 m (20 ft) without assistance, severe gait deviations or imbalance, deviates more than 38.1 cm (15 in) outside 30.48 cm (12 in) walkway width or will not attempt task."),
                _ => string.Empty
            };
        }

        private string GetStepsDescription()
        {
            return Steps switch
            {
                3 => FormatAnswer(Steps, "Normal: Able to step up onto 8 inch curb cutout without holding rail, uses reciprocal pattern, good speed and balance."),
                2 => FormatAnswer(Steps, "Mild impairment: Is able to step up onto curb cutout, may use rail, demonstrates reciprocal pattern, slower speed, mild imbalance."),  
                1 => FormatAnswer(Steps, "Moderate impairment: Is able to step up onto curb cutout but must use rail, markstep pattern (or reciprocal but with unsteadiness), slower speed, mild imbalance."),
                0 => FormatAnswer(Steps, "Severe impairment: Cannot perform or requires assistance, or will not attempt."),
                _ => string.Empty
            };
        }

        private string FormatAnswer(int? value, string text)
        {
            if (!value.HasValue) return string.Empty;
            return $"({value}) {text}";
        }
    }
}
