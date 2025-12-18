
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MiniBESTestDocumentModel : BaseDocumentModel
    {
        public int? MiniBESTestId { get; set; }

        [Display(Name = "Mini BESTest Score")]
        public int? MiniBESManualScore { get; set; }
        
        [Display(Name = "Sit to Stand")]
        public int? SitToStand { get; set; }
        
        [Display(Name = "Rise to Toes")]
        public int? RiseToToes { get; set; }
        
        [Display(Name = "Stand on Left Leg")]
        public int? StandOnLeftLeg { get; set; }
        public float? StandOnLeftLegTrial1 { get; set; }
        public float? StandOnLeftLegTrial2 { get; set; }
        
        [Display(Name = "Stand on Right Leg")]
        public int? StandOnRightLeg { get; set; }
        public float? StandOnRightLegTrial1 { get; set; }
        public float? StandOnRightLegTrial2 { get; set; }
        
        [Display(Name = "Anticipatory Sub Score")]
        public int? AnticipatorySubScore { get; set; }
        
        [Display(Name = "Compensatory Stepping Correction - Forward")]
        public int? CompensatorySteppingCorrectionForward { get; set; }
        
        [Display(Name = "Compensatory Stepping Correction - Backward")]
        public int? CompensatorySteppingCorrectionBackward { get; set; }
        
        [Display(Name = "Compensatory Stepping Correction - Lateral Left")]
        public int? CompensatorySteppingCorrectionLateralLeft { get; set; }
        
        [Display(Name = "Compensatory Stepping Correction - Lateral Right")]
        public int? CompensatorySteppingCorrectionLateralRight { get; set; }
        
        [Display(Name = "Reactive Postural Control Sub Score")]
        public int? ReactivePosturalControlSubScore { get; set; }
        
        [Display(Name = "Stance (Feet Together); Eyes Open, Firm Surface")]
        public int? EyesOpenFirmSurface { get; set; }
        public float? EyesOpenFirmSurfaceTime { get; set; }
        
        [Display(Name = "Stance (Feet Together); Eyes Closed, Firm Surface")]
        public int? EyesClosedFirmSurface { get; set; }
        public float? EyesClosedFirmSurfaceTime { get; set; }
        
        [Display(Name = "Incline - Eyes Closed")]
        public int? InclineEyesClosed { get; set; }
        public float? InclineEyesClosedTime { get; set; }
        
        [Display(Name = "Sensory Orientation Sub Score")]
        public int? SensoryOrientationSubScore { get; set; }
        
        [Display(Name = "Change in Gait Speed")]
        public int? ChangeInGaitSpeed { get; set; }
        
        [Display(Name = "Walking with Head Turns - Horizontal")]
        public int? WalkingWithHeadTurnsHorizontal { get; set; }
        
        [Display(Name = "Walk with Pivot Turns")]
        public int? WalkWithPivotTurns { get; set; }
        
        [Display(Name = "Steps over Obstacles")]
        public int? StepsOverObstacles { get; set; }
        
        [Display(Name = "Timed Up & Go with Dual Task [3 Meter Walk]")]
        public int? TimedUpandGowithDualTasks { get; set; }
        public float? TimedUpandGoTUG { get; set; }
        public float? TimedUpandGoDualTaskTUG { get; set; }
        
        [Display(Name = "Dynamic Gait Sub Score")]
        public int? DynamicGaitSubScore { get; set; }
        
        [Display(Name = "Mini BESTest Score")]
        public int? MiniBESTestScore { get; set; }
        
        [Display(Name = "Assistive Device Used During Test")]
        public string AssistiveDeviceUsed { get; set; }
        
        [Display(Name = "Mini-BESTest Comments")]
        public string MiniBESComments { get; set; }

        public MiniBESTestDocumentModel()
        {
            AssistiveDeviceUsed = string.Empty;
            MiniBESComments = string.Empty;
        }

        // Computed properties for formatted displays
        public string SitToStandDisplay => FormatSitToStand(SitToStand);
        public string RiseToToesDisplay => FormatRiseToToes(RiseToToes);
        public string StandOnLeftLegDisplay => FormatStandOnLeg(StandOnLeftLeg, StandOnLeftLegTrial1, StandOnLeftLegTrial2);
        public string StandOnRightLegDisplay => FormatStandOnLeg(StandOnRightLeg, StandOnRightLegTrial1, StandOnRightLegTrial2);
        public string CompensatorySteppingCorrectionForwardDisplay => FormatCompensatorySteppingForward(CompensatorySteppingCorrectionForward);
        public string CompensatorySteppingCorrectionBackwardDisplay => FormatCompensatorySteppingBackward(CompensatorySteppingCorrectionBackward);
        public string CompensatorySteppingCorrectionLateralLeftDisplay => FormatCompensatorySteppingLateral(CompensatorySteppingCorrectionLateralLeft);
        public string CompensatorySteppingCorrectionLateralRightDisplay => FormatCompensatorySteppingLateral(CompensatorySteppingCorrectionLateralRight);
        public string EyesOpenFirmSurfaceDisplay => FormatEyesStance(EyesOpenFirmSurface, EyesOpenFirmSurfaceTime);
        public string EyesClosedFirmSurfaceDisplay => FormatEyesStance(EyesClosedFirmSurface, EyesClosedFirmSurfaceTime);
        public string InclineEyesClosedDisplay => FormatInclineEyesClosed(InclineEyesClosed, InclineEyesClosedTime);
        public string ChangeInGaitSpeedDisplay => FormatChangeInGaitSpeed(ChangeInGaitSpeed);
        public string WalkingWithHeadTurnsHorizontalDisplay => FormatWalkingWithHeadTurns(WalkingWithHeadTurnsHorizontal);
        public string WalkWithPivotTurnsDisplay => FormatWalkWithPivotTurns(WalkWithPivotTurns);
        public string StepsOverObstaclesDisplay => FormatStepsOverObstacles(StepsOverObstacles);
        public string TimedUpandGowithDualTasksDisplay => FormatTimedUpAndGo(TimedUpandGowithDualTasks);

        // Document visibility properties
        public bool HasAnyData => SitToStand.HasValue || RiseToToes.HasValue || StandOnLeftLeg.HasValue || StandOnRightLeg.HasValue ||
                                 CompensatorySteppingCorrectionForward.HasValue || CompensatorySteppingCorrectionBackward.HasValue || 
                                 CompensatorySteppingCorrectionLateralLeft.HasValue || CompensatorySteppingCorrectionLateralRight.HasValue ||
                                 EyesOpenFirmSurface.HasValue || EyesClosedFirmSurface.HasValue || InclineEyesClosed.HasValue ||
                                 ChangeInGaitSpeed.HasValue || WalkingWithHeadTurnsHorizontal.HasValue || WalkWithPivotTurns.HasValue || 
                                 StepsOverObstacles.HasValue || TimedUpandGowithDualTasks.HasValue ||
                                 !string.IsNullOrWhiteSpace(AssistiveDeviceUsed) || !string.IsNullOrWhiteSpace(MiniBESComments);
        
        public bool HasAssistiveDevice => !string.IsNullOrWhiteSpace(AssistiveDeviceUsed);
        public bool HasComments => !string.IsNullOrWhiteSpace(MiniBESComments);

        private string FormatSitToStand(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Comes to stand without use of hands and stabilizes independently",
                1 => $"({value}) - Moderate: Comes to stand WITH use of hands on first attempt", 
                0 => $"({value}) - Severe: Impossible to stand up from chair without OR several attempts with use of hands",
                _ => value.ToString()
            };
        }

        private string FormatRiseToToes(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Stable for 3 seconds with maximum height",
                1 => $"({value}) - Moderate: Heels up, but not full range (smaller that with holding hands) OR noticeable instability for 3 seconds",
                0 => $"({value}) - Severe: ≤ 3 seconds",
                _ => value.ToString()
            };
        }

        private string FormatStandOnLeg(int? value, float? trial1, float? trial2)
        {
            if (!value.HasValue) return string.Empty;
            
            var baseText = value.Value switch
            {
                2 => $"({value}) - Normal: 20 seconds",
                1 => $"({value}) - Moderate: < 20 seconds",
                0 => $"({value}) - Severe: Unable",
                _ => value.ToString()
            };

            if (trial1.HasValue || trial2.HasValue)
            {
                var trial1Text = trial1?.ToString() ?? "—";
                var trial2Text = trial2?.ToString() ?? "—";
                baseText += $" [ Trial 1: {trial1Text}s   Trial 2: {trial2Text}s ]";
            }

            return baseText;
        }

        private string FormatCompensatorySteppingForward(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Recovers independently, one single large step (second realignment step is allowed)",
                1 => $"({value}) - Moderate: More than one step used to recover equilibrium",
                0 => $"({value}) - Severe: No step, OR would fall if not caught, OR falls spontaneously",
                _ => value.ToString()
            };
        }

        private string FormatCompensatorySteppingBackward(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Recovers independently, one single large step",
                1 => $"({value}) - Moderate: More than one step used to recover equilibrium",
                0 => $"({value}) - Severe: No step, OR would fall if not caught, OR falls spontaneously",
                _ => value.ToString()
            };
        }

        private string FormatCompensatorySteppingLateral(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Recovers independently with 1 step (crossover or lateral OK)",
                1 => $"({value}) - Moderate: Several steps to recover equilibrium",
                0 => $"({value}) - Severe: Falls, or cannot step",
                _ => value.ToString()
            };
        }

        private string FormatEyesStance(int? value, float? time)
        {
            if (!value.HasValue) return string.Empty;
            
            var baseText = value.Value switch
            {
                2 => $"({value}) - Normal: 30 seconds",
                1 => $"({value}) - Moderate: < 30 seconds",
                0 => $"({value}) - Severe: Unable",
                _ => value.ToString()
            };

            if (time.HasValue)
            {
                baseText += $"   [{time}s]";
            }

            return baseText;
        }

        private string FormatInclineEyesClosed(int? value, float? time)
        {
            if (!value.HasValue) return string.Empty;
            
            var baseText = value.Value switch
            {
                2 => $"({value}) - Normal: Stands independently 30 seconds and aligns with gravity",
                1 => $"({value}) - Moderate: Stands independently < 30 seconds OR aligns with surface",
                0 => $"({value}) - Severe: Unable",
                _ => value.ToString()
            };

            if (time.HasValue)
            {
                baseText += $"   [{time}s]";
            }

            return baseText;
        }

        private string FormatChangeInGaitSpeed(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Significantly changes walking speed without imbalance",
                1 => $"({value}) - Moderate: Unable to change walking speed or signs of imbalance",
                0 => $"({value}) - Severe: Unable to achieve significant change in walking speed AND signs of imbalance",
                _ => value.ToString()
            };
        }

        private string FormatWalkingWithHeadTurns(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Performs head turns with no change in gait speed and good balance",
                1 => $"({value}) - Moderate: Performs head turns with reduction in gait speed",
                0 => $"({value}) - Severe: Performs head turns with imbalance",
                _ => value.ToString()
            };
        }

        private string FormatWalkWithPivotTurns(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Turns with feet close FAST (≤ 3 steps) with good balance",
                1 => $"({value}) - Moderate: Turns with feet close SLOW (≥ 4 steps) with good balance",
                0 => $"({value}) - Severe: Cannot turn with feet close at any speed without imbalance",
                _ => value.ToString()
            };
        }

        private string FormatStepsOverObstacles(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: Able to step over box with minimal change of gait speed and with good balance",
                1 => $"({value}) - Moderate: Steps over box but touches box OR displays cautious behavior by slowing gait",
                0 => $"({value}) - Severe: Unable to step over box OR steps around box",
                _ => value.ToString()
            };
        }

        private string FormatTimedUpAndGo(int? value)
        {
            if (!value.HasValue) return string.Empty;
            return value.Value switch
            {
                2 => $"({value}) - Normal: No noticeable change in sitting, standing or walking while backward counting when compared to TUG without Dual Task",
                1 => $"({value}) - Moderate: Dual Task affects either counting OR walking (> 10%) when compared to the TUG without Dual Task",
                0 => $"({value}) - Severe: Stops counting while walking OR stops walking while counting",
                _ => value.ToString()
            };
        }
    }

}
