using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    public class SpineRangeOfMotionViewModel
    {
        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }
        public bool ShowRomCervical { get; set; }
        public bool ShowRomThoracic { get; set; }
        public bool ShowRomLumbar { get; set; }
        
        public string RangeOfMotionComments { get; set; }
        public string CervicalStrengthComments { get; set; }
        public string FunctionalCoreAndStrengthComments { get; set; }
        
        public SpineCervicalRangeOfMotionData CervicalData { get; set; }
        public SpineThoracicRangeOfMotionData ThoracicData { get; set; }
        public SpineLumbarRangeOfMotionData LumbarData { get; set; }
        
        public bool ShouldShowSection => ShouldShowCervicalSection || ShouldShowThoracicSection || ShouldShowLumbarSection || RangeOfMotionComments.HasValue();
        public bool ShouldShowCervicalSection => ShowRomCervical && CervicalData?.HasAnyData() == true;
        public bool ShouldShowThoracicSection => ShowRomThoracic && ThoracicData?.HasAnyData() == true;
        public bool ShouldShowLumbarSection => ShowRomLumbar && LumbarData?.HasAnyData() == true;
    }
    
    public class SpineCervicalRangeOfMotionData
    {
        // Flexion
        public string FlexionInitialArom { get; set; }
        public string FlexionInitialProm { get; set; }
        public string FlexionCurrentArom { get; set; }
        public string FlexionCurrentProm { get; set; }
        public string FlexionGoalArom { get; set; }
        public string FlexionGoalProm { get; set; }
        
        // Extension
        public string ExtensionInitialArom { get; set; }
        public string ExtensionInitialProm { get; set; }
        public string ExtensionCurrentArom { get; set; }
        public string ExtensionCurrentProm { get; set; }
        public string ExtensionGoalArom { get; set; }
        public string ExtensionGoalProm { get; set; }
        
        // Right Lateral Flexion
        public string LateralFlexionRightInitialArom { get; set; }
        public string LateralFlexionRightInitialProm { get; set; }
        public string LateralFlexionRightCurrentArom { get; set; }
        public string LateralFlexionRightCurrentProm { get; set; }
        public string LateralFlexionRightGoalArom { get; set; }
        public string LateralFlexionRightGoalProm { get; set; }
        
        // Left Lateral Flexion
        public string LateralFlexionLeftInitialArom { get; set; }
        public string LateralFlexionLeftInitialProm { get; set; }
        public string LateralFlexionLeftCurrentArom { get; set; }
        public string LateralFlexionLeftCurrentProm { get; set; }
        public string LateralFlexionLeftGoalArom { get; set; }
        public string LateralFlexionLeftGoalProm { get; set; }
        
        // Right Lateral Rotation
        public string LateralRotationRightInitialArom { get; set; }
        public string LateralRotationRightInitialProm { get; set; }
        public string LateralRotationRightCurrentArom { get; set; }
        public string LateralRotationRightCurrentProm { get; set; }
        public string LateralRotationRightGoalArom { get; set; }
        public string LateralRotationRightGoalProm { get; set; }
        
        // Left Lateral Rotation
        public string LateralRotationLeftInitialArom { get; set; }
        public string LateralRotationLeftInitialProm { get; set; }
        public string LateralRotationLeftCurrentArom { get; set; }
        public string LateralRotationLeftCurrentProm { get; set; }
        public string LateralRotationLeftGoalArom { get; set; }
        public string LateralRotationLeftGoalProm { get; set; }
        
        // Protraction
        public string ProtractionInitialArom { get; set; }
        public string ProtractionInitialProm { get; set; }
        public string ProtractionCurrentArom { get; set; }
        public string ProtractionCurrentProm { get; set; }
        public string ProtractionGoalArom { get; set; }
        public string ProtractionGoalProm { get; set; }
        
        // Retraction
        public string RetractionInitialArom { get; set; }
        public string RetractionInitialProm { get; set; }
        public string RetractionCurrentArom { get; set; }
        public string RetractionCurrentProm { get; set; }
        public string RetractionGoalArom { get; set; }
        public string RetractionGoalProm { get; set; }
        
        public bool HasAnyData()
        {
            return !string.IsNullOrWhiteSpace(FlexionInitialArom) ||
                   !string.IsNullOrWhiteSpace(FlexionInitialProm) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalArom) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm) ||
                   !string.IsNullOrWhiteSpace(ProtractionInitialArom) ||
                   !string.IsNullOrWhiteSpace(ProtractionInitialProm) ||
                   !string.IsNullOrWhiteSpace(ProtractionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(ProtractionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(ProtractionGoalArom) ||
                   !string.IsNullOrWhiteSpace(ProtractionGoalProm) ||
                   !string.IsNullOrWhiteSpace(RetractionInitialArom) ||
                   !string.IsNullOrWhiteSpace(RetractionInitialProm) ||
                   !string.IsNullOrWhiteSpace(RetractionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(RetractionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(RetractionGoalArom) ||
                   !string.IsNullOrWhiteSpace(RetractionGoalProm);
        }
        
        public bool HasFlexionData() => !string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm);
        
        public bool HasExtensionData() => !string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm);
        
        public bool HasLateralFlexionRightData() => !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm);
        
        public bool HasLateralFlexionLeftData() => !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm);
        
        public bool HasLateralRotationRightData() => !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm);
        
        public bool HasLateralRotationLeftData() => !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm);
        
        public bool HasProtractionData() => !string.IsNullOrWhiteSpace(ProtractionInitialArom) || !string.IsNullOrWhiteSpace(ProtractionInitialProm) || 
                                           !string.IsNullOrWhiteSpace(ProtractionCurrentArom) || !string.IsNullOrWhiteSpace(ProtractionCurrentProm) || 
                                           !string.IsNullOrWhiteSpace(ProtractionGoalArom) || !string.IsNullOrWhiteSpace(ProtractionGoalProm);
        
        public bool HasRetractionData() => !string.IsNullOrWhiteSpace(RetractionInitialArom) || !string.IsNullOrWhiteSpace(RetractionInitialProm) || 
                                          !string.IsNullOrWhiteSpace(RetractionCurrentArom) || !string.IsNullOrWhiteSpace(RetractionCurrentProm) || 
                                          !string.IsNullOrWhiteSpace(RetractionGoalArom) || !string.IsNullOrWhiteSpace(RetractionGoalProm);

        // Row-level checking methods for Flexion
        public bool ShouldShowFlexionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm));
        public bool ShouldShowFlexionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm));
        public bool ShouldShowFlexionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm));

        // Row-level checking methods for Extension
        public bool ShouldShowExtensionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm));
        public bool ShouldShowExtensionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm));
        public bool ShouldShowExtensionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm));

        // Row-level checking methods for Lateral Flexion Right
        public bool ShouldShowLateralFlexionRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm));
        public bool ShouldShowLateralFlexionRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm));
        public bool ShouldShowLateralFlexionRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm));

        // Row-level checking methods for Lateral Flexion Left
        public bool ShouldShowLateralFlexionLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm));
        public bool ShouldShowLateralFlexionLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm));
        public bool ShouldShowLateralFlexionLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm));

        // Row-level checking methods for Lateral Rotation Right
        public bool ShouldShowLateralRotationRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm));
        public bool ShouldShowLateralRotationRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm));
        public bool ShouldShowLateralRotationRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm));

        // Row-level checking methods for Lateral Rotation Left
        public bool ShouldShowLateralRotationLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm));
        public bool ShouldShowLateralRotationLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm));
        public bool ShouldShowLateralRotationLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm));

        // Row-level checking methods for Protraction
        public bool ShouldShowProtractionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(ProtractionInitialArom) || !string.IsNullOrWhiteSpace(ProtractionInitialProm));
        public bool ShouldShowProtractionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(ProtractionCurrentArom) || !string.IsNullOrWhiteSpace(ProtractionCurrentProm));
        public bool ShouldShowProtractionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(ProtractionGoalArom) || !string.IsNullOrWhiteSpace(ProtractionGoalProm));

        // Row-level checking methods for Retraction
        public bool ShouldShowRetractionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(RetractionInitialArom) || !string.IsNullOrWhiteSpace(RetractionInitialProm));
        public bool ShouldShowRetractionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(RetractionCurrentArom) || !string.IsNullOrWhiteSpace(RetractionCurrentProm));
        public bool ShouldShowRetractionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(RetractionGoalArom) || !string.IsNullOrWhiteSpace(RetractionGoalProm));
    }
    
    public class SpineThoracicRangeOfMotionData
    {
        // Flexion
        public string FlexionInitialArom { get; set; }
        public string FlexionInitialProm { get; set; }
        public string FlexionCurrentArom { get; set; }
        public string FlexionCurrentProm { get; set; }
        public string FlexionGoalArom { get; set; }
        public string FlexionGoalProm { get; set; }
        
        // Extension
        public string ExtensionInitialArom { get; set; }
        public string ExtensionInitialProm { get; set; }
        public string ExtensionCurrentArom { get; set; }
        public string ExtensionCurrentProm { get; set; }
        public string ExtensionGoalArom { get; set; }
        public string ExtensionGoalProm { get; set; }
        
        // Right Lateral Flexion
        public string LateralFlexionRightInitialArom { get; set; }
        public string LateralFlexionRightInitialProm { get; set; }
        public string LateralFlexionRightCurrentArom { get; set; }
        public string LateralFlexionRightCurrentProm { get; set; }
        public string LateralFlexionRightGoalArom { get; set; }
        public string LateralFlexionRightGoalProm { get; set; }
        
        // Left Lateral Flexion
        public string LateralFlexionLeftInitialArom { get; set; }
        public string LateralFlexionLeftInitialProm { get; set; }
        public string LateralFlexionLeftCurrentArom { get; set; }
        public string LateralFlexionLeftCurrentProm { get; set; }
        public string LateralFlexionLeftGoalArom { get; set; }
        public string LateralFlexionLeftGoalProm { get; set; }
        
        // Right Lateral Rotation
        public string LateralRotationRightInitialArom { get; set; }
        public string LateralRotationRightInitialProm { get; set; }
        public string LateralRotationRightCurrentArom { get; set; }
        public string LateralRotationRightCurrentProm { get; set; }
        public string LateralRotationRightGoalArom { get; set; }
        public string LateralRotationRightGoalProm { get; set; }
        
        // Left Lateral Rotation
        public string LateralRotationLeftInitialArom { get; set; }
        public string LateralRotationLeftInitialProm { get; set; }
        public string LateralRotationLeftCurrentArom { get; set; }
        public string LateralRotationLeftCurrentProm { get; set; }
        public string LateralRotationLeftGoalArom { get; set; }
        public string LateralRotationLeftGoalProm { get; set; }
        
        public bool HasAnyData()
        {
            return !string.IsNullOrWhiteSpace(FlexionInitialArom) ||
                   !string.IsNullOrWhiteSpace(FlexionInitialProm) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalArom) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm);
        }
        
        public bool HasFlexionData() => !string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm);
        
        public bool HasExtensionData() => !string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm);
        
        public bool HasLateralFlexionRightData() => !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm);
        
        public bool HasLateralFlexionLeftData() => !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm);
        
        public bool HasLateralRotationRightData() => !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm);
        
        public bool HasLateralRotationLeftData() => !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm);

        // Row-level checking methods for Flexion
        public bool ShouldShowFlexionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm));
        public bool ShouldShowFlexionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm));
        public bool ShouldShowFlexionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm));

        // Row-level checking methods for Extension
        public bool ShouldShowExtensionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm));
        public bool ShouldShowExtensionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm));
        public bool ShouldShowExtensionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm));

        // Row-level checking methods for Lateral Flexion Right
        public bool ShouldShowLateralFlexionRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm));
        public bool ShouldShowLateralFlexionRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm));
        public bool ShouldShowLateralFlexionRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm));

        // Row-level checking methods for Lateral Flexion Left
        public bool ShouldShowLateralFlexionLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm));
        public bool ShouldShowLateralFlexionLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm));
        public bool ShouldShowLateralFlexionLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm));

        // Row-level checking methods for Lateral Rotation Right
        public bool ShouldShowLateralRotationRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm));
        public bool ShouldShowLateralRotationRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm));
        public bool ShouldShowLateralRotationRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm));

        // Row-level checking methods for Lateral Rotation Left
        public bool ShouldShowLateralRotationLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm));
        public bool ShouldShowLateralRotationLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm));
        public bool ShouldShowLateralRotationLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm));
    }
    
    public class SpineLumbarRangeOfMotionData
    {
        // Flexion
        public string FlexionInitialArom { get; set; }
        public string FlexionInitialProm { get; set; }
        public string FlexionCurrentArom { get; set; }
        public string FlexionCurrentProm { get; set; }
        public string FlexionGoalArom { get; set; }
        public string FlexionGoalProm { get; set; }
        
        // Extension
        public string ExtensionInitialArom { get; set; }
        public string ExtensionInitialProm { get; set; }
        public string ExtensionCurrentArom { get; set; }
        public string ExtensionCurrentProm { get; set; }
        public string ExtensionGoalArom { get; set; }
        public string ExtensionGoalProm { get; set; }
        
        // Right Lateral Flexion
        public string LateralFlexionRightInitialArom { get; set; }
        public string LateralFlexionRightInitialProm { get; set; }
        public string LateralFlexionRightCurrentArom { get; set; }
        public string LateralFlexionRightCurrentProm { get; set; }
        public string LateralFlexionRightGoalArom { get; set; }
        public string LateralFlexionRightGoalProm { get; set; }
        
        // Left Lateral Flexion
        public string LateralFlexionLeftInitialArom { get; set; }
        public string LateralFlexionLeftInitialProm { get; set; }
        public string LateralFlexionLeftCurrentArom { get; set; }
        public string LateralFlexionLeftCurrentProm { get; set; }
        public string LateralFlexionLeftGoalArom { get; set; }
        public string LateralFlexionLeftGoalProm { get; set; }
        
        // Right Lateral Rotation
        public string LateralRotationRightInitialArom { get; set; }
        public string LateralRotationRightInitialProm { get; set; }
        public string LateralRotationRightCurrentArom { get; set; }
        public string LateralRotationRightCurrentProm { get; set; }
        public string LateralRotationRightGoalArom { get; set; }
        public string LateralRotationRightGoalProm { get; set; }
        
        // Left Lateral Rotation
        public string LateralRotationLeftInitialArom { get; set; }
        public string LateralRotationLeftInitialProm { get; set; }
        public string LateralRotationLeftCurrentArom { get; set; }
        public string LateralRotationLeftCurrentProm { get; set; }
        public string LateralRotationLeftGoalArom { get; set; }
        public string LateralRotationLeftGoalProm { get; set; }
        
        public bool HasAnyData()
        {
            return !string.IsNullOrWhiteSpace(FlexionInitialArom) ||
                   !string.IsNullOrWhiteSpace(FlexionInitialProm) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(FlexionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalArom) ||
                   !string.IsNullOrWhiteSpace(FlexionGoalProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionInitialProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionCurrentProm) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalArom) ||
                   !string.IsNullOrWhiteSpace(ExtensionGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) ||
                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm);
        }
        
        public bool HasFlexionData() => !string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm) || 
                                       !string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm);
        
        public bool HasExtensionData() => !string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm) || 
                                         !string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm);
        
        public bool HasLateralFlexionRightData() => !string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm);
        
        public bool HasLateralFlexionLeftData() => !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm) || 
                                                  !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm);
        
        public bool HasLateralRotationRightData() => !string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm) || 
                                                    !string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm);
        
        public bool HasLateralRotationLeftData() => !string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm) || 
                                                   !string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm);

        // Row-level checking methods for Flexion
        public bool ShouldShowFlexionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(FlexionInitialArom) || !string.IsNullOrWhiteSpace(FlexionInitialProm));
        public bool ShouldShowFlexionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(FlexionCurrentArom) || !string.IsNullOrWhiteSpace(FlexionCurrentProm));
        public bool ShouldShowFlexionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(FlexionGoalArom) || !string.IsNullOrWhiteSpace(FlexionGoalProm));

        // Row-level checking methods for Extension
        public bool ShouldShowExtensionInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(ExtensionInitialArom) || !string.IsNullOrWhiteSpace(ExtensionInitialProm));
        public bool ShouldShowExtensionCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(ExtensionCurrentArom) || !string.IsNullOrWhiteSpace(ExtensionCurrentProm));
        public bool ShouldShowExtensionGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(ExtensionGoalArom) || !string.IsNullOrWhiteSpace(ExtensionGoalProm));

        // Row-level checking methods for Lateral Flexion Right
        public bool ShouldShowLateralFlexionRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightInitialProm));
        public bool ShouldShowLateralFlexionRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightCurrentProm));
        public bool ShouldShowLateralFlexionRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionRightGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionRightGoalProm));

        // Row-level checking methods for Lateral Flexion Left
        public bool ShouldShowLateralFlexionLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftInitialProm));
        public bool ShouldShowLateralFlexionLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftCurrentProm));
        public bool ShouldShowLateralFlexionLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralFlexionLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralFlexionLeftGoalProm));

        // Row-level checking methods for Lateral Rotation Right
        public bool ShouldShowLateralRotationRightInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationRightInitialProm));
        public bool ShouldShowLateralRotationRightCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationRightCurrentProm));
        public bool ShouldShowLateralRotationRightGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationRightGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationRightGoalProm));

        // Row-level checking methods for Lateral Rotation Left
        public bool ShouldShowLateralRotationLeftInitialRow(bool showInitial) => showInitial && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftInitialArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftInitialProm));
        public bool ShouldShowLateralRotationLeftCurrentRow(bool showCurrent) => showCurrent && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftCurrentArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftCurrentProm));
        public bool ShouldShowLateralRotationLeftGoalRow(bool showGoal) => showGoal && 
            (!string.IsNullOrWhiteSpace(LateralRotationLeftGoalArom) || !string.IsNullOrWhiteSpace(LateralRotationLeftGoalProm));
    }
}
