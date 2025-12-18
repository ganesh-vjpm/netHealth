using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    /// <summary>
    /// View model for hand-specific range of motion data that encapsulates display logic
    /// </summary>
    public class HandRangeOfMotionViewModel
    {
        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }
        public bool ShowThumb { get; set; }
        public bool ShowIndex { get; set; }
        public bool ShowMiddle { get; set; }
        public bool ShowRing { get; set; }
        public bool ShowSmall { get; set; }
        
        // Thumb data
        public HandThumbData ThumbData { get; set; } = new HandThumbData();
        
        // Finger data
        public HandFingerData IndexData { get; set; } = new HandFingerData();
        public HandFingerData MiddleData { get; set; } = new HandFingerData();
        public HandFingerData RingData { get; set; } = new HandFingerData();
        public HandFingerData SmallData { get; set; } = new HandFingerData();
        
        // Flexion data
        public HandFlexionData FlexionData { get; set; } = new HandFlexionData();
        
        // Opposition data
        public HandOppositionData OppositionData { get; set; } = new HandOppositionData();
        
        // Dynamometer data
        public HandDynamometerData DynamometerData { get; set; } = new HandDynamometerData();
        
        // Discrimination data (Two Point Discrimination)
        public HandDiscriminationData DiscriminationData { get; set; } = new HandDiscriminationData();
        
        // Monofilament data
        public HandMonofilamentData MonofilamentData { get; set; } = new HandMonofilamentData();
        
        // Nerve testing data
        public HandNerveTestingData NerveTestingData { get; set; } = new HandNerveTestingData();
        
        // Edema data
        public HandEdemaData EdemaData { get; set; } = new HandEdemaData();
        
        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Determines if the entire finger range of motion section should be displayed
        /// </summary>
        public bool ShouldShowFingerRangeOfMotionSection => 
            ShouldShowRightHandTable || ShouldShowLeftHandTable;
            
        /// <summary>
        /// Determines if the right hand table should be displayed
        /// </summary>
        public bool ShouldShowRightHandTable => 
            (ShowThumb && ThumbData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowIndex && IndexData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowMiddle && MiddleData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowRing && RingData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowSmall && SmallData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal));
            
        /// <summary>
        /// Determines if the left hand table should be displayed
        /// </summary>
        public bool ShouldShowLeftHandTable => 
            (ShowThumb && ThumbData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowIndex && IndexData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowMiddle && MiddleData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowRing && RingData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowSmall && SmallData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal));
            
        /// <summary>
        /// Determines if finger headers should be shown for right side
        /// </summary>
        public bool ShouldShowFingerHeadersRight => 
            (ShowIndex && IndexData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowMiddle && MiddleData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowRing && RingData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowSmall && SmallData.HasRightSideData(ShowInitial, ShowCurrent, ShowGoal));
            
        /// <summary>
        /// Determines if finger headers should be shown for left side
        /// </summary>
        public bool ShouldShowFingerHeadersLeft => 
            (ShowIndex && IndexData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowMiddle && MiddleData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowRing && RingData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal)) ||
            (ShowSmall && SmallData.HasLeftSideData(ShowInitial, ShowCurrent, ShowGoal));
            
        /// <summary>
        /// Determines if flexion section should be displayed
        /// </summary>
        public bool ShouldShowFlexionSection => FlexionData.HasAnyData();
        
        /// <summary>
        /// Determines if opposition section should be displayed
        /// </summary>
        public bool ShouldShowOppositionSection => OppositionData.HasAnyData();
        
        public bool ShouldShowDynamometerSection => DynamometerData.HasAnyData();
        
        /// <summary>
        /// Determines if digit pad tables section should be displayed
        /// </summary>
        public bool ShouldShowDigitPadTables => DiscriminationData.HasAnyData() || MonofilamentData.HasAnyData();
        
        /// <summary>
        /// Determines if specific hand nerve testing section should be displayed
        /// </summary>
        public bool ShowSpecificHandNerveTesting { get; set; }
        
        /// <summary>
        /// Determines if edema measurements section should be displayed
        /// </summary>
        public bool ShowEdemaMeasurements { get; set; }
        
        /// <summary>
        /// Determines if metacarpal phalanges measurements should be displayed
        /// </summary>
        public bool ShowMetacarpalPhalanges { get; set; }
        
        /// <summary>
        /// Determines if volumetric displacement section should be displayed
        /// </summary>
        public bool ShowVolumetricDisplacement { get; set; }
        
        /// <summary>
        /// Determines if dexterity results section should be displayed
        /// </summary>
        public bool ShowDexterityResults { get; set; }
    }
    
    /// <summary>
    /// Represents thumb-specific movement data
    /// </summary>
    public class HandThumbData
    {
        // Right side
        public string InitialMpjAromRight { get; set; }
        public string InitialMpjPromRight { get; set; }
        public string InitialIpjAromRight { get; set; }
        public string InitialIpjPromRight { get; set; }
        public string InitialRadialAbdRight { get; set; }
        public string InitialPalmarAbdRight { get; set; }
        
        public string CurrentMpjAromRight { get; set; }
        public string CurrentMpjPromRight { get; set; }
        public string CurrentIpjAromRight { get; set; }
        public string CurrentIpjPromRight { get; set; }
        public string CurrentRadialAbdRight { get; set; }
        public string CurrentPalmarAbdRight { get; set; }
        
        public string GoalMpjAromRight { get; set; }
        public string GoalMpjPromRight { get; set; }
        public string GoalIpjAromRight { get; set; }
        public string GoalIpjPromRight { get; set; }
        public string GoalRadialAbdRight { get; set; }
        public string GoalPalmarAbdRight { get; set; }
        
        // Left side
        public string InitialMpjAromLeft { get; set; }
        public string InitialMpjPromLeft { get; set; }
        public string InitialIpjAromLeft { get; set; }
        public string InitialIpjPromLeft { get; set; }
        public string InitialRadialAbdLeft { get; set; }
        public string InitialPalmarAbdLeft { get; set; }
        
        public string CurrentMpjAromLeft { get; set; }
        public string CurrentMpjPromLeft { get; set; }
        public string CurrentIpjAromLeft { get; set; }
        public string CurrentIpjPromLeft { get; set; }
        public string CurrentRadialAbdLeft { get; set; }
        public string CurrentPalmarAbdLeft { get; set; }
        
        public string GoalMpjAromLeft { get; set; }
        public string GoalMpjPromLeft { get; set; }
        public string GoalIpjAromLeft { get; set; }
        public string GoalIpjPromLeft { get; set; }
        public string GoalRadialAbdLeft { get; set; }
        public string GoalPalmarAbdLeft { get; set; }
        
        public bool HasRightSideData(bool showInitial, bool showCurrent, bool showGoal) => 
            (showInitial && HasInitialRightData()) ||
            (showCurrent && HasCurrentRightData()) ||
            (showGoal && HasGoalRightData());
            
        public bool HasLeftSideData(bool showInitial, bool showCurrent, bool showGoal) => 
            (showInitial && HasInitialLeftData()) ||
            (showCurrent && HasCurrentLeftData()) ||
            (showGoal && HasGoalLeftData());
            
        public bool ShouldShowInitialRowRight(bool showInitial) => showInitial && HasInitialRightData();
        public bool ShouldShowCurrentRowRight(bool showCurrent) => showCurrent && HasCurrentRightData();
        public bool ShouldShowGoalRowRight(bool showGoal) => showGoal && HasGoalRightData();
        
        public bool ShouldShowInitialRowLeft(bool showInitial) => showInitial && HasInitialLeftData();
        public bool ShouldShowCurrentRowLeft(bool showCurrent) => showCurrent && HasCurrentLeftData();
        public bool ShouldShowGoalRowLeft(bool showGoal) => showGoal && HasGoalLeftData();
        
        public bool HasInitialRightData() => 
            !string.IsNullOrWhiteSpace(InitialMpjAromRight) || !string.IsNullOrWhiteSpace(InitialMpjPromRight) ||
            !string.IsNullOrWhiteSpace(InitialIpjAromRight) || !string.IsNullOrWhiteSpace(InitialIpjPromRight) ||
            !string.IsNullOrWhiteSpace(InitialRadialAbdRight) || !string.IsNullOrWhiteSpace(InitialPalmarAbdRight);
            
        public bool HasCurrentRightData() => 
            !string.IsNullOrWhiteSpace(CurrentMpjAromRight) || !string.IsNullOrWhiteSpace(CurrentMpjPromRight) ||
            !string.IsNullOrWhiteSpace(CurrentIpjAromRight) || !string.IsNullOrWhiteSpace(CurrentIpjPromRight) ||
            !string.IsNullOrWhiteSpace(CurrentRadialAbdRight) || !string.IsNullOrWhiteSpace(CurrentPalmarAbdRight);
            
        public bool HasGoalRightData() => 
            !string.IsNullOrWhiteSpace(GoalMpjAromRight) || !string.IsNullOrWhiteSpace(GoalMpjPromRight) ||
            !string.IsNullOrWhiteSpace(GoalIpjAromRight) || !string.IsNullOrWhiteSpace(GoalIpjPromRight) ||
            !string.IsNullOrWhiteSpace(GoalRadialAbdRight) || !string.IsNullOrWhiteSpace(GoalPalmarAbdRight);
            
        public bool HasInitialLeftData() => 
            !string.IsNullOrWhiteSpace(InitialMpjAromLeft) || !string.IsNullOrWhiteSpace(InitialMpjPromLeft) ||
            !string.IsNullOrWhiteSpace(InitialIpjAromLeft) || !string.IsNullOrWhiteSpace(InitialIpjPromLeft) ||
            !string.IsNullOrWhiteSpace(InitialRadialAbdLeft) || !string.IsNullOrWhiteSpace(InitialPalmarAbdLeft);
            
        public bool HasCurrentLeftData() => 
            !string.IsNullOrWhiteSpace(CurrentMpjAromLeft) || !string.IsNullOrWhiteSpace(CurrentMpjPromLeft) ||
            !string.IsNullOrWhiteSpace(CurrentIpjAromLeft) || !string.IsNullOrWhiteSpace(CurrentIpjPromLeft) ||
            !string.IsNullOrWhiteSpace(CurrentRadialAbdLeft) || !string.IsNullOrWhiteSpace(CurrentPalmarAbdLeft);
            
        public bool HasGoalLeftData() => 
            !string.IsNullOrWhiteSpace(GoalMpjAromLeft) || !string.IsNullOrWhiteSpace(GoalMpjPromLeft) ||
            !string.IsNullOrWhiteSpace(GoalIpjAromLeft) || !string.IsNullOrWhiteSpace(GoalIpjPromLeft) ||
            !string.IsNullOrWhiteSpace(GoalRadialAbdLeft) || !string.IsNullOrWhiteSpace(GoalPalmarAbdLeft);
    }
    
    /// <summary>
    /// Represents finger-specific movement data (Index, Middle, Ring, Small)
    /// </summary>
    public class HandFingerData
    {
        // Right side
        public string InitialMcpAromRight { get; set; }
        public string InitialMcpPromRight { get; set; }
        public string InitialPipAromRight { get; set; }
        public string InitialPipPromRight { get; set; }
        public string InitialDipAromRight { get; set; }
        public string InitialDipPromRight { get; set; }
        public string InitialTotalMotionAromRight { get; set; }
        public string InitialTotalMotionPromRight { get; set; }
        
        public string CurrentMcpAromRight { get; set; }
        public string CurrentMcpPromRight { get; set; }
        public string CurrentPipAromRight { get; set; }
        public string CurrentPipPromRight { get; set; }
        public string CurrentDipAromRight { get; set; }
        public string CurrentDipPromRight { get; set; }
        public string CurrentTotalMotionAromRight { get; set; }
        public string CurrentTotalMotionPromRight { get; set; }
        
        public string GoalMcpAromRight { get; set; }
        public string GoalMcpPromRight { get; set; }
        public string GoalPipAromRight { get; set; }
        public string GoalPipPromRight { get; set; }
        public string GoalDipAromRight { get; set; }
        public string GoalDipPromRight { get; set; }
        public string GoalTotalMotionAromRight { get; set; }
        public string GoalTotalMotionPromRight { get; set; }
        
        // Left side
        public string InitialMcpAromLeft { get; set; }
        public string InitialMcpPromLeft { get; set; }
        public string InitialPipAromLeft { get; set; }
        public string InitialPipPromLeft { get; set; }
        public string InitialDipAromLeft { get; set; }
        public string InitialDipPromLeft { get; set; }
        public string InitialTotalMotionAromLeft { get; set; }
        public string InitialTotalMotionPromLeft { get; set; }
        
        public string CurrentMcpAromLeft { get; set; }
        public string CurrentMcpPromLeft { get; set; }
        public string CurrentPipAromLeft { get; set; }
        public string CurrentPipPromLeft { get; set; }
        public string CurrentDipAromLeft { get; set; }
        public string CurrentDipPromLeft { get; set; }
        public string CurrentTotalMotionAromLeft { get; set; }
        public string CurrentTotalMotionPromLeft { get; set; }
        
        public string GoalMcpAromLeft { get; set; }
        public string GoalMcpPromLeft { get; set; }
        public string GoalPipAromLeft { get; set; }
        public string GoalPipPromLeft { get; set; }
        public string GoalDipAromLeft { get; set; }
        public string GoalDipPromLeft { get; set; }
        public string GoalTotalMotionAromLeft { get; set; }
        public string GoalTotalMotionPromLeft { get; set; }
        
        public bool HasRightSideData(bool showInitial, bool showCurrent, bool showGoal) => 
            (showInitial && HasInitialRightData()) ||
            (showCurrent && HasCurrentRightData()) ||
            (showGoal && HasGoalRightData());
            
        public bool HasLeftSideData(bool showInitial, bool showCurrent, bool showGoal) => 
            (showInitial && HasInitialLeftData()) ||
            (showCurrent && HasCurrentLeftData()) ||
            (showGoal && HasGoalLeftData());
            
        public bool ShouldShowInitialRowRight(bool showInitial) => showInitial && HasInitialRightData();
        public bool ShouldShowCurrentRowRight(bool showCurrent) => showCurrent && HasCurrentRightData();
        public bool ShouldShowGoalRowRight(bool showGoal) => showGoal && HasGoalRightData();
        
        public bool ShouldShowInitialRowLeft(bool showInitial) => showInitial && HasInitialLeftData();
        public bool ShouldShowCurrentRowLeft(bool showCurrent) => showCurrent && HasCurrentLeftData();
        public bool ShouldShowGoalRowLeft(bool showGoal) => showGoal && HasGoalLeftData();
        
        public bool HasInitialRightData() => 
            !string.IsNullOrWhiteSpace(InitialMcpAromRight) || !string.IsNullOrWhiteSpace(InitialMcpPromRight) ||
            !string.IsNullOrWhiteSpace(InitialPipAromRight) || !string.IsNullOrWhiteSpace(InitialPipPromRight) ||
            !string.IsNullOrWhiteSpace(InitialDipAromRight) || !string.IsNullOrWhiteSpace(InitialDipPromRight) ||
            !string.IsNullOrWhiteSpace(InitialTotalMotionAromRight) || !string.IsNullOrWhiteSpace(InitialTotalMotionPromRight);
            
        public bool HasCurrentRightData() => 
            !string.IsNullOrWhiteSpace(CurrentMcpAromRight) || !string.IsNullOrWhiteSpace(CurrentMcpPromRight) ||
            !string.IsNullOrWhiteSpace(CurrentPipAromRight) || !string.IsNullOrWhiteSpace(CurrentPipPromRight) ||
            !string.IsNullOrWhiteSpace(CurrentDipAromRight) || !string.IsNullOrWhiteSpace(CurrentDipPromRight) ||
            !string.IsNullOrWhiteSpace(CurrentTotalMotionAromRight) || !string.IsNullOrWhiteSpace(CurrentTotalMotionPromRight);
            
        public bool HasGoalRightData() => 
            !string.IsNullOrWhiteSpace(GoalMcpAromRight) || !string.IsNullOrWhiteSpace(GoalMcpPromRight) ||
            !string.IsNullOrWhiteSpace(GoalPipAromRight) || !string.IsNullOrWhiteSpace(GoalPipPromRight) ||
            !string.IsNullOrWhiteSpace(GoalDipAromRight) || !string.IsNullOrWhiteSpace(GoalDipPromRight) ||
            !string.IsNullOrWhiteSpace(GoalTotalMotionAromRight) || !string.IsNullOrWhiteSpace(GoalTotalMotionPromRight);
            
        public bool HasInitialLeftData() => 
            !string.IsNullOrWhiteSpace(InitialMcpAromLeft) || !string.IsNullOrWhiteSpace(InitialMcpPromLeft) ||
            !string.IsNullOrWhiteSpace(InitialPipAromLeft) || !string.IsNullOrWhiteSpace(InitialPipPromLeft) ||
            !string.IsNullOrWhiteSpace(InitialDipAromLeft) || !string.IsNullOrWhiteSpace(InitialDipPromLeft) ||
            !string.IsNullOrWhiteSpace(InitialTotalMotionAromLeft) || !string.IsNullOrWhiteSpace(InitialTotalMotionPromLeft);
            
        public bool HasCurrentLeftData() => 
            !string.IsNullOrWhiteSpace(CurrentMcpAromLeft) || !string.IsNullOrWhiteSpace(CurrentMcpPromLeft) ||
            !string.IsNullOrWhiteSpace(CurrentPipAromLeft) || !string.IsNullOrWhiteSpace(CurrentPipPromLeft) ||
            !string.IsNullOrWhiteSpace(CurrentDipAromLeft) || !string.IsNullOrWhiteSpace(CurrentDipPromLeft) ||
            !string.IsNullOrWhiteSpace(CurrentTotalMotionAromLeft) || !string.IsNullOrWhiteSpace(CurrentTotalMotionPromLeft);
            
        public bool HasGoalLeftData() => 
            !string.IsNullOrWhiteSpace(GoalMcpAromLeft) || !string.IsNullOrWhiteSpace(GoalMcpPromLeft) ||
            !string.IsNullOrWhiteSpace(GoalPipAromLeft) || !string.IsNullOrWhiteSpace(GoalPipPromLeft) ||
            !string.IsNullOrWhiteSpace(GoalDipAromLeft) || !string.IsNullOrWhiteSpace(GoalDipPromLeft) ||
            !string.IsNullOrWhiteSpace(GoalTotalMotionAromLeft) || !string.IsNullOrWhiteSpace(GoalTotalMotionPromLeft);
    }
    
    /// <summary>
    /// Represents flexion measurement data
    /// </summary>
    public class HandFlexionData
    {
        public string IndexAromRight { get; set; }
        public string IndexPromRight { get; set; }
        public string MiddleAromRight { get; set; }
        public string MiddlePromRight { get; set; }
        public string RingAromRight { get; set; }
        public string RingPromRight { get; set; }
        public string SmallAromRight { get; set; }
        public string SmallPromRight { get; set; }
        
        public string IndexAromLeft { get; set; }
        public string IndexPromLeft { get; set; }
        public string MiddleAromLeft { get; set; }
        public string MiddlePromLeft { get; set; }
        public string RingAromLeft { get; set; }
        public string RingPromLeft { get; set; }
        public string SmallAromLeft { get; set; }
        public string SmallPromLeft { get; set; }
        
        public bool HasAnyData() => 
            !string.IsNullOrWhiteSpace(IndexAromRight) || !string.IsNullOrWhiteSpace(IndexPromRight) ||
            !string.IsNullOrWhiteSpace(MiddleAromRight) || !string.IsNullOrWhiteSpace(MiddlePromRight) ||
            !string.IsNullOrWhiteSpace(RingAromRight) || !string.IsNullOrWhiteSpace(RingPromRight) ||
            !string.IsNullOrWhiteSpace(SmallAromRight) || !string.IsNullOrWhiteSpace(SmallPromRight) ||
            !string.IsNullOrWhiteSpace(IndexAromLeft) || !string.IsNullOrWhiteSpace(IndexPromLeft) ||
            !string.IsNullOrWhiteSpace(MiddleAromLeft) || !string.IsNullOrWhiteSpace(MiddlePromLeft) ||
            !string.IsNullOrWhiteSpace(RingAromLeft) || !string.IsNullOrWhiteSpace(RingPromLeft) ||
            !string.IsNullOrWhiteSpace(SmallAromLeft) || !string.IsNullOrWhiteSpace(SmallPromLeft);

        // Individual finger data checks
        public bool HasIndexRightData() =>
            !string.IsNullOrWhiteSpace(IndexAromRight) || !string.IsNullOrWhiteSpace(IndexPromRight);
        public bool HasIndexLeftData() =>
            !string.IsNullOrWhiteSpace(IndexAromLeft) || !string.IsNullOrWhiteSpace(IndexPromLeft);

        public bool HasMiddleRightData() =>
            !string.IsNullOrWhiteSpace(MiddleAromRight) || !string.IsNullOrWhiteSpace(MiddlePromRight);
        public bool HasMiddleLeftData() =>
            !string.IsNullOrWhiteSpace(MiddleAromLeft) || !string.IsNullOrWhiteSpace(MiddlePromLeft);

        public bool HasRingRightData() =>
            !string.IsNullOrWhiteSpace(RingAromRight) || !string.IsNullOrWhiteSpace(RingPromRight);
        public bool HasRingLeftData() =>
            !string.IsNullOrWhiteSpace(RingAromLeft) || !string.IsNullOrWhiteSpace(RingPromLeft);

        public bool HasSmallRightData() =>
            !string.IsNullOrWhiteSpace(SmallAromRight) || !string.IsNullOrWhiteSpace(SmallPromRight);
        public bool HasSmallLeftData() =>
            !string.IsNullOrWhiteSpace(SmallAromLeft) || !string.IsNullOrWhiteSpace(SmallPromLeft);
        
        // Side-specific data checks
        public bool HasRightSideData() => 
            !string.IsNullOrWhiteSpace(IndexAromRight) || !string.IsNullOrWhiteSpace(IndexPromRight) ||
            !string.IsNullOrWhiteSpace(MiddleAromRight) || !string.IsNullOrWhiteSpace(MiddlePromRight) ||
            !string.IsNullOrWhiteSpace(RingAromRight) || !string.IsNullOrWhiteSpace(RingPromRight) ||
            !string.IsNullOrWhiteSpace(SmallAromRight) || !string.IsNullOrWhiteSpace(SmallPromRight);
            
        public bool HasLeftSideData() => 
            !string.IsNullOrWhiteSpace(IndexAromLeft) || !string.IsNullOrWhiteSpace(IndexPromLeft) ||
            !string.IsNullOrWhiteSpace(MiddleAromLeft) || !string.IsNullOrWhiteSpace(MiddlePromLeft) ||
            !string.IsNullOrWhiteSpace(RingAromLeft) || !string.IsNullOrWhiteSpace(RingPromLeft) ||
            !string.IsNullOrWhiteSpace(SmallAromLeft) || !string.IsNullOrWhiteSpace(SmallPromLeft);
    }
    
    /// <summary>
    /// Represents opposition testing data
    /// </summary>
    public class HandOppositionData
    {
        public bool IndexTipRight { get; set; }
        public bool IndexBaseRight { get; set; }
        public bool MiddleTipRight { get; set; }
        public bool MiddleBaseRight { get; set; }
        public bool RingTipRight { get; set; }
        public bool RingBaseRight { get; set; }
        public bool SmallTipRight { get; set; }
        public bool SmallBaseRight { get; set; }
        
        public bool IndexTipLeft { get; set; }
        public bool IndexBaseLeft { get; set; }
        public bool MiddleTipLeft { get; set; }
        public bool MiddleBaseLeft { get; set; }
        public bool RingTipLeft { get; set; }
        public bool RingBaseLeft { get; set; }
        public bool SmallTipLeft { get; set; }
        public bool SmallBaseLeft { get; set; }
        
        public bool HasAnyData() => 
            IndexTipRight || IndexBaseRight || MiddleTipRight || MiddleBaseRight ||
            RingTipRight || RingBaseRight || SmallTipRight || SmallBaseRight ||
            IndexTipLeft || IndexBaseLeft || MiddleTipLeft || MiddleBaseLeft ||
            RingTipLeft || RingBaseLeft || SmallTipLeft || SmallBaseLeft;
        
        // Individual finger data checks
        public bool HasIndexData() => 
            IndexTipRight || IndexBaseRight || IndexTipLeft || IndexBaseLeft;
            
        public bool HasMiddleData() => 
            MiddleTipRight || MiddleBaseRight || MiddleTipLeft || MiddleBaseLeft;
            
        public bool HasRingData() => 
            RingTipRight || RingBaseRight || RingTipLeft || RingBaseLeft;
            
        public bool HasSmallData() => 
            SmallTipRight || SmallBaseRight || SmallTipLeft || SmallBaseLeft;
        
        // Side-specific data checks
        public bool HasRightSideData() => 
            IndexTipRight || IndexBaseRight || MiddleTipRight || MiddleBaseRight ||
            RingTipRight || RingBaseRight || SmallTipRight || SmallBaseRight;
            
        public bool HasLeftSideData() => 
            IndexTipLeft || IndexBaseLeft || MiddleTipLeft || MiddleBaseLeft ||
            RingTipLeft || RingBaseLeft || SmallTipLeft || SmallBaseLeft;
    }
    
    /// <summary>
    /// Represents dynamometer strength testing data
    /// </summary>
    public class HandDynamometerData
    {
        // Right side properties
        public decimal? Pos1Trial1Right { get; set; }
        public decimal? Pos1Trial2Right { get; set; }
        public decimal? Pos1Trial3Right { get; set; }
        public decimal? Pos1AverageRight { get; set; }
        
        public decimal? Pos2Trial1Right { get; set; }
        public decimal? Pos2Trial2Right { get; set; }
        public decimal? Pos2Trial3Right { get; set; }
        public decimal? Pos2AverageRight { get; set; }
        
        public decimal? Pos3Trial1Right { get; set; }
        public decimal? Pos3Trial2Right { get; set; }
        public decimal? Pos3Trial3Right { get; set; }
        public decimal? Pos3AverageRight { get; set; }
        
        public decimal? Pos4Trial1Right { get; set; }
        public decimal? Pos4Trial2Right { get; set; }
        public decimal? Pos4Trial3Right { get; set; }
        public decimal? Pos4AverageRight { get; set; }
        
        public decimal? Pos5Trial1Right { get; set; }
        public decimal? Pos5Trial2Right { get; set; }
        public decimal? Pos5Trial3Right { get; set; }
        public decimal? Pos5AverageRight { get; set; }
        
        public decimal? TwoPointTrial1Right { get; set; }
        public decimal? TwoPointTrial2Right { get; set; }
        public decimal? TwoPointTrial3Right { get; set; }
        public decimal? TwoPointAverageRight { get; set; }
        
        public decimal? LateralTrial1Right { get; set; }
        public decimal? LateralTrial2Right { get; set; }
        public decimal? LateralTrial3Right { get; set; }
        public decimal? LateralAverageRight { get; set; }
        
        public decimal? ThreePointTrial1Right { get; set; }
        public decimal? ThreePointTrial2Right { get; set; }
        public decimal? ThreePointTrial3Right { get; set; }
        public decimal? ThreePointAverageRight { get; set; }
        
        // Left side properties
        public decimal? Pos1Trial1Left { get; set; }
        public decimal? Pos1Trial2Left { get; set; }
        public decimal? Pos1Trial3Left { get; set; }
        public decimal? Pos1AverageLeft { get; set; }
        
        public decimal? Pos2Trial1Left { get; set; }
        public decimal? Pos2Trial2Left { get; set; }
        public decimal? Pos2Trial3Left { get; set; }
        public decimal? Pos2AverageLeft { get; set; }
        
        public decimal? Pos3Trial1Left { get; set; }
        public decimal? Pos3Trial2Left { get; set; }
        public decimal? Pos3Trial3Left { get; set; }
        public decimal? Pos3AverageLeft { get; set; }
        
        public decimal? Pos4Trial1Left { get; set; }
        public decimal? Pos4Trial2Left { get; set; }
        public decimal? Pos4Trial3Left { get; set; }
        public decimal? Pos4AverageLeft { get; set; }
        
        public decimal? Pos5Trial1Left { get; set; }
        public decimal? Pos5Trial2Left { get; set; }
        public decimal? Pos5Trial3Left { get; set; }
        public decimal? Pos5AverageLeft { get; set; }
        
        public decimal? TwoPointTrial1Left { get; set; }
        public decimal? TwoPointTrial2Left { get; set; }
        public decimal? TwoPointTrial3Left { get; set; }
        public decimal? TwoPointAverageLeft { get; set; }
        
        public decimal? LateralTrial1Left { get; set; }
        public decimal? LateralTrial2Left { get; set; }
        public decimal? LateralTrial3Left { get; set; }
        public decimal? LateralAverageLeft { get; set; }
        
        public decimal? ThreePointTrial1Left { get; set; }
        public decimal? ThreePointTrial2Left { get; set; }
        public decimal? ThreePointTrial3Left { get; set; }
        public decimal? ThreePointAverageLeft { get; set; }
        
        public bool HasAnyData() => 
            HasPos1RightData() || HasPos1LeftData() || HasPos2RightData() || HasPos2LeftData() || HasPos3RightData() || HasPos3LeftData() || HasPos4RightData() || HasPos4LeftData() || HasPos5RightData() || HasPos5LeftData() ||
            HasTwoPointRightData() || HasTwoPointLeftData() || HasLateralRightData() || HasLateralLeftData() || HasThreePointRightData() || HasThreePointLeftData();

        // Individual position data checks
        public bool HasPos1RightData() => 
            Pos1Trial1Right.HasValue || Pos1Trial2Right.HasValue || Pos1Trial3Right.HasValue || Pos1AverageRight.HasValue;
        public bool HasPos1LeftData() => 
            Pos1Trial1Left.HasValue || Pos1Trial2Left.HasValue || Pos1Trial3Left.HasValue || Pos1AverageLeft.HasValue;

        public bool HasPos2RightData() => 
            Pos2Trial1Right.HasValue || Pos2Trial2Right.HasValue || Pos2Trial3Right.HasValue || Pos2AverageRight.HasValue;
        public bool HasPos2LeftData() => 
            Pos2Trial1Left.HasValue || Pos2Trial2Left.HasValue || Pos2Trial3Left.HasValue || Pos2AverageLeft.HasValue;

        public bool HasPos3RightData() => 
            Pos3Trial1Right.HasValue || Pos3Trial2Right.HasValue || Pos3Trial3Right.HasValue || Pos3AverageRight.HasValue;
        public bool HasPos3LeftData() => 
            Pos3Trial1Left.HasValue || Pos3Trial2Left.HasValue || Pos3Trial3Left.HasValue || Pos3AverageLeft.HasValue;

        public bool HasPos4RightData() => 
            Pos4Trial1Right.HasValue || Pos4Trial2Right.HasValue || Pos4Trial3Right.HasValue || Pos4AverageRight.HasValue;

        public bool HasPos4LeftData() => 
            Pos4Trial1Left.HasValue || Pos4Trial2Left.HasValue || Pos4Trial3Left.HasValue || Pos4AverageLeft.HasValue;
            
        public bool HasPos5RightData() => 
            Pos5Trial1Right.HasValue || Pos5Trial2Right.HasValue || Pos5Trial3Right.HasValue || Pos5AverageRight.HasValue;
        public bool HasPos5LeftData() => 
            Pos5Trial1Left.HasValue || Pos5Trial2Left.HasValue || Pos5Trial3Left.HasValue || Pos5AverageLeft.HasValue;

        public bool HasTwoPointRightData() =>
            TwoPointTrial1Right.HasValue || TwoPointTrial2Right.HasValue || TwoPointTrial3Right.HasValue || TwoPointAverageRight.HasValue;
        public bool HasTwoPointLeftData() => 
            TwoPointTrial1Left.HasValue || TwoPointTrial2Left.HasValue || TwoPointTrial3Left.HasValue || TwoPointAverageLeft.HasValue;

        public bool HasLateralRightData() =>
            LateralTrial1Right.HasValue || LateralTrial2Right.HasValue || LateralTrial3Right.HasValue || LateralAverageRight.HasValue;
        public bool HasLateralLeftData() =>
            LateralTrial1Left.HasValue || LateralTrial2Left.HasValue || LateralTrial3Left.HasValue || LateralAverageLeft.HasValue;

        public bool HasThreePointRightData() =>
            ThreePointTrial1Right.HasValue || ThreePointTrial2Right.HasValue || ThreePointTrial3Right.HasValue || ThreePointAverageRight.HasValue;
        public bool HasThreePointLeftData() =>
            ThreePointTrial1Left.HasValue || ThreePointTrial2Left.HasValue || ThreePointTrial3Left.HasValue || ThreePointAverageLeft.HasValue;
        
        // Side-specific data checks
        public bool HasRightSideData() => 
            Pos1Trial1Right.HasValue || Pos1Trial2Right.HasValue || Pos1Trial3Right.HasValue || Pos1AverageRight.HasValue ||
            Pos2Trial1Right.HasValue || Pos2Trial2Right.HasValue || Pos2Trial3Right.HasValue || Pos2AverageRight.HasValue ||
            Pos3Trial1Right.HasValue || Pos3Trial2Right.HasValue || Pos3Trial3Right.HasValue || Pos3AverageRight.HasValue ||
            Pos4Trial1Right.HasValue || Pos4Trial2Right.HasValue || Pos4Trial3Right.HasValue || Pos4AverageRight.HasValue ||
            Pos5Trial1Right.HasValue || Pos5Trial2Right.HasValue || Pos5Trial3Right.HasValue || Pos5AverageRight.HasValue ||
            TwoPointTrial1Right.HasValue || TwoPointTrial2Right.HasValue || TwoPointTrial3Right.HasValue || TwoPointAverageRight.HasValue ||
            LateralTrial1Right.HasValue || LateralTrial2Right.HasValue || LateralTrial3Right.HasValue || LateralAverageRight.HasValue ||
            ThreePointTrial1Right.HasValue || ThreePointTrial2Right.HasValue || ThreePointTrial3Right.HasValue || ThreePointAverageRight.HasValue;
            
        public bool HasLeftSideData() => 
            Pos1Trial1Left.HasValue || Pos1Trial2Left.HasValue || Pos1Trial3Left.HasValue || Pos1AverageLeft.HasValue ||
            Pos2Trial1Left.HasValue || Pos2Trial2Left.HasValue || Pos2Trial3Left.HasValue || Pos2AverageLeft.HasValue ||
            Pos3Trial1Left.HasValue || Pos3Trial2Left.HasValue || Pos3Trial3Left.HasValue || Pos3AverageLeft.HasValue ||
            Pos4Trial1Left.HasValue || Pos4Trial2Left.HasValue || Pos4Trial3Left.HasValue || Pos4AverageLeft.HasValue ||
            Pos5Trial1Left.HasValue || Pos5Trial2Left.HasValue || Pos5Trial3Left.HasValue || Pos5AverageLeft.HasValue ||
            TwoPointTrial1Left.HasValue || TwoPointTrial2Left.HasValue || TwoPointTrial3Left.HasValue || TwoPointAverageLeft.HasValue ||
            LateralTrial1Left.HasValue || LateralTrial2Left.HasValue || LateralTrial3Left.HasValue || LateralAverageLeft.HasValue ||
            ThreePointTrial1Left.HasValue || ThreePointTrial2Left.HasValue || ThreePointTrial3Left.HasValue || ThreePointAverageLeft.HasValue;
    }
    
    /// <summary>
    /// Represents discrimination (two-point discrimination) sensibility data
    /// </summary>
    public class HandDiscriminationData
    {
        // Thumb
        public string ThumbRadialRight { get; set; }
        public string ThumbRadialLeft { get; set; }
        public string ThumbUlnarRight { get; set; }
        public string ThumbUlnarLeft { get; set; }
        
        // Index
        public string IndexRadialRight { get; set; }
        public string IndexRadialLeft { get; set; }
        public string IndexUlnarRight { get; set; }
        public string IndexUlnarLeft { get; set; }
        
        // Middle
        public string MiddleRadialRight { get; set; }
        public string MiddleRadialLeft { get; set; }
        public string MiddleUlnarRight { get; set; }
        public string MiddleUlnarLeft { get; set; }
        
        // Ring
        public string RingRadialRight { get; set; }
        public string RingRadialLeft { get; set; }
        public string RingUlnarRight { get; set; }
        public string RingUlnarLeft { get; set; }
        
        // Small
        public string SmallRadialRight { get; set; }
        public string SmallRadialLeft { get; set; }
        public string SmallUlnarRight { get; set; }
        public string SmallUlnarLeft { get; set; }
        
        // Palmar
        public string PalmarRadialRight { get; set; }
        public string PalmarRadialLeft { get; set; }
        public string PalmarUlnarRight { get; set; }
        public string PalmarUlnarLeft { get; set; }
        
        // Dorsal
        public string DorsalRadialRight { get; set; }
        public string DorsalRadialLeft { get; set; }
        public string DorsalUlnarRight { get; set; }
        public string DorsalUlnarLeft { get; set; }
        
        public bool HasAnyData() => HasRightData() || HasLeftData();
        
        public bool HasRightData() =>
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbUlnarRight) ||
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexUlnarRight) ||
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleUlnarRight) ||
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingUlnarRight) ||
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallUlnarRight) ||
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarUlnarRight) ||
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalUlnarRight);
            
        public bool HasLeftData() =>
            !string.IsNullOrWhiteSpace(ThumbRadialLeft) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft) ||
            !string.IsNullOrWhiteSpace(IndexRadialLeft) || !string.IsNullOrWhiteSpace(IndexUlnarLeft) ||
            !string.IsNullOrWhiteSpace(MiddleRadialLeft) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft) ||
            !string.IsNullOrWhiteSpace(RingRadialLeft) || !string.IsNullOrWhiteSpace(RingUlnarLeft) ||
            !string.IsNullOrWhiteSpace(SmallRadialLeft) || !string.IsNullOrWhiteSpace(SmallUlnarLeft) ||
            !string.IsNullOrWhiteSpace(PalmarRadialLeft) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft) ||
            !string.IsNullOrWhiteSpace(DorsalRadialLeft) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
            
        // Individual finger/location data checks
        public bool HasThumbData() => 
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbRadialLeft) ||
            !string.IsNullOrWhiteSpace(ThumbUlnarRight) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft);
            
        public bool HasIndexData() => 
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexRadialLeft) ||
            !string.IsNullOrWhiteSpace(IndexUlnarRight) || !string.IsNullOrWhiteSpace(IndexUlnarLeft);
            
        public bool HasMiddleData() => 
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleRadialLeft) ||
            !string.IsNullOrWhiteSpace(MiddleUlnarRight) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft);
            
        public bool HasRingData() => 
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingRadialLeft) ||
            !string.IsNullOrWhiteSpace(RingUlnarRight) || !string.IsNullOrWhiteSpace(RingUlnarLeft);
            
        public bool HasSmallData() => 
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallRadialLeft) ||
            !string.IsNullOrWhiteSpace(SmallUlnarRight) || !string.IsNullOrWhiteSpace(SmallUlnarLeft);
            
        public bool HasPalmarData() => 
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarRadialLeft) ||
            !string.IsNullOrWhiteSpace(PalmarUlnarRight) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft);
            
        public bool HasDorsalData() => 
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalRadialLeft) ||
            !string.IsNullOrWhiteSpace(DorsalUlnarRight) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
            
        // Individual Radial/Ulnar data checks for granular row hiding
        public bool HasThumbRadialData() => 
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbRadialLeft);
            
        public bool HasThumbUlnarData() => 
            !string.IsNullOrWhiteSpace(ThumbUlnarRight) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft);
            
        public bool HasIndexRadialData() => 
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexRadialLeft);
            
        public bool HasIndexUlnarData() => 
            !string.IsNullOrWhiteSpace(IndexUlnarRight) || !string.IsNullOrWhiteSpace(IndexUlnarLeft);
            
        public bool HasMiddleRadialData() => 
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleRadialLeft);
            
        public bool HasMiddleUlnarData() => 
            !string.IsNullOrWhiteSpace(MiddleUlnarRight) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft);
            
        public bool HasRingRadialData() => 
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingRadialLeft);
            
        public bool HasRingUlnarData() => 
            !string.IsNullOrWhiteSpace(RingUlnarRight) || !string.IsNullOrWhiteSpace(RingUlnarLeft);
            
        public bool HasSmallRadialData() => 
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallRadialLeft);
            
        public bool HasSmallUlnarData() => 
            !string.IsNullOrWhiteSpace(SmallUlnarRight) || !string.IsNullOrWhiteSpace(SmallUlnarLeft);
            
        public bool HasPalmarRadialData() => 
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarRadialLeft);
            
        public bool HasPalmarUlnarData() => 
            !string.IsNullOrWhiteSpace(PalmarUlnarRight) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft);
            
        public bool HasDorsalRadialData() => 
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalRadialLeft);
            
        public bool HasDorsalUlnarData() => 
            !string.IsNullOrWhiteSpace(DorsalUlnarRight) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
    }
    
    /// <summary>
    /// Represents monofilament sensibility data
    /// </summary>
    public class HandMonofilamentData
    {
        // Thumb
        public string ThumbRadialRight { get; set; }
        public string ThumbRadialLeft { get; set; }
        public string ThumbUlnarRight { get; set; }
        public string ThumbUlnarLeft { get; set; }
        
        // Index
        public string IndexRadialRight { get; set; }
        public string IndexRadialLeft { get; set; }
        public string IndexUlnarRight { get; set; }
        public string IndexUlnarLeft { get; set; }
        
        // Middle
        public string MiddleRadialRight { get; set; }
        public string MiddleRadialLeft { get; set; }
        public string MiddleUlnarRight { get; set; }
        public string MiddleUlnarLeft { get; set; }
        
        // Ring
        public string RingRadialRight { get; set; }
        public string RingRadialLeft { get; set; }
        public string RingUlnarRight { get; set; }
        public string RingUlnarLeft { get; set; }
        
        // Small
        public string SmallRadialRight { get; set; }
        public string SmallRadialLeft { get; set; }
        public string SmallUlnarRight { get; set; }
        public string SmallUlnarLeft { get; set; }
        
        // Palmar
        public string PalmarRadialRight { get; set; }
        public string PalmarRadialLeft { get; set; }
        public string PalmarUlnarRight { get; set; }
        public string PalmarUlnarLeft { get; set; }
        
        // Dorsal
        public string DorsalRadialRight { get; set; }
        public string DorsalRadialLeft { get; set; }
        public string DorsalUlnarRight { get; set; }
        public string DorsalUlnarLeft { get; set; }
        
        public bool HasAnyData() => HasRightData() || HasLeftData();
        
        public bool HasRightData() =>
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbUlnarRight) ||
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexUlnarRight) ||
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleUlnarRight) ||
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingUlnarRight) ||
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallUlnarRight) ||
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarUlnarRight) ||
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalUlnarRight);
            
        public bool HasLeftData() =>
            !string.IsNullOrWhiteSpace(ThumbRadialLeft) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft) ||
            !string.IsNullOrWhiteSpace(IndexRadialLeft) || !string.IsNullOrWhiteSpace(IndexUlnarLeft) ||
            !string.IsNullOrWhiteSpace(MiddleRadialLeft) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft) ||
            !string.IsNullOrWhiteSpace(RingRadialLeft) || !string.IsNullOrWhiteSpace(RingUlnarLeft) ||
            !string.IsNullOrWhiteSpace(SmallRadialLeft) || !string.IsNullOrWhiteSpace(SmallUlnarLeft) ||
            !string.IsNullOrWhiteSpace(PalmarRadialLeft) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft) ||
            !string.IsNullOrWhiteSpace(DorsalRadialLeft) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
            
        // Individual finger/location data checks
        public bool HasThumbData() => 
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbRadialLeft) ||
            !string.IsNullOrWhiteSpace(ThumbUlnarRight) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft);
            
        public bool HasIndexData() => 
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexRadialLeft) ||
            !string.IsNullOrWhiteSpace(IndexUlnarRight) || !string.IsNullOrWhiteSpace(IndexUlnarLeft);
            
        public bool HasMiddleData() => 
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleRadialLeft) ||
            !string.IsNullOrWhiteSpace(MiddleUlnarRight) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft);
            
        public bool HasRingData() => 
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingRadialLeft) ||
            !string.IsNullOrWhiteSpace(RingUlnarRight) || !string.IsNullOrWhiteSpace(RingUlnarLeft);
            
        public bool HasSmallData() => 
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallRadialLeft) ||
            !string.IsNullOrWhiteSpace(SmallUlnarRight) || !string.IsNullOrWhiteSpace(SmallUlnarLeft);
            
        public bool HasPalmarData() => 
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarRadialLeft) ||
            !string.IsNullOrWhiteSpace(PalmarUlnarRight) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft);
            
        public bool HasDorsalData() => 
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalRadialLeft) ||
            !string.IsNullOrWhiteSpace(DorsalUlnarRight) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
            
        // Individual Radial/Ulnar data checks for granular row hiding
        public bool HasThumbRadialData() => 
            !string.IsNullOrWhiteSpace(ThumbRadialRight) || !string.IsNullOrWhiteSpace(ThumbRadialLeft);
            
        public bool HasThumbUlnarData() => 
            !string.IsNullOrWhiteSpace(ThumbUlnarRight) || !string.IsNullOrWhiteSpace(ThumbUlnarLeft);
            
        public bool HasIndexRadialData() => 
            !string.IsNullOrWhiteSpace(IndexRadialRight) || !string.IsNullOrWhiteSpace(IndexRadialLeft);
            
        public bool HasIndexUlnarData() => 
            !string.IsNullOrWhiteSpace(IndexUlnarRight) || !string.IsNullOrWhiteSpace(IndexUlnarLeft);
            
        public bool HasMiddleRadialData() => 
            !string.IsNullOrWhiteSpace(MiddleRadialRight) || !string.IsNullOrWhiteSpace(MiddleRadialLeft);
            
        public bool HasMiddleUlnarData() => 
            !string.IsNullOrWhiteSpace(MiddleUlnarRight) || !string.IsNullOrWhiteSpace(MiddleUlnarLeft);
            
        public bool HasRingRadialData() => 
            !string.IsNullOrWhiteSpace(RingRadialRight) || !string.IsNullOrWhiteSpace(RingRadialLeft);
            
        public bool HasRingUlnarData() => 
            !string.IsNullOrWhiteSpace(RingUlnarRight) || !string.IsNullOrWhiteSpace(RingUlnarLeft);
            
        public bool HasSmallRadialData() => 
            !string.IsNullOrWhiteSpace(SmallRadialRight) || !string.IsNullOrWhiteSpace(SmallRadialLeft);
            
        public bool HasSmallUlnarData() => 
            !string.IsNullOrWhiteSpace(SmallUlnarRight) || !string.IsNullOrWhiteSpace(SmallUlnarLeft);
            
        public bool HasPalmarRadialData() => 
            !string.IsNullOrWhiteSpace(PalmarRadialRight) || !string.IsNullOrWhiteSpace(PalmarRadialLeft);
            
        public bool HasPalmarUlnarData() => 
            !string.IsNullOrWhiteSpace(PalmarUlnarRight) || !string.IsNullOrWhiteSpace(PalmarUlnarLeft);
            
        public bool HasDorsalRadialData() => 
            !string.IsNullOrWhiteSpace(DorsalRadialRight) || !string.IsNullOrWhiteSpace(DorsalRadialLeft);
            
        public bool HasDorsalUlnarData() => 
            !string.IsNullOrWhiteSpace(DorsalUlnarRight) || !string.IsNullOrWhiteSpace(DorsalUlnarLeft);
    }

    /// <summary>
    /// Encapsulates hand nerve testing data with granular detection methods for conditional rendering
    /// </summary>
    public class HandNerveTestingData
    {
        // Radial nerve testing properties
        public string RadialLightTouchRight { get; set; }
        public string RadialLightTouchLeft { get; set; }
        public string RadialDeepPressureRight { get; set; }
        public string RadialDeepPressureLeft { get; set; }
        public string RadialPinPrickRight { get; set; }
        public string RadialPinPrickLeft { get; set; }
        public string RadialTemperatureRight { get; set; }
        public string RadialTemperatureLeft { get; set; }
        
        // Median nerve testing properties
        public string MedianLightTouchRight { get; set; }
        public string MedianLightTouchLeft { get; set; }
        public string MedianDeepPressureRight { get; set; }
        public string MedianDeepPressureLeft { get; set; }
        public string MedianPinPrickRight { get; set; }
        public string MedianPinPrickLeft { get; set; }
        public string MedianTemperatureRight { get; set; }
        public string MedianTemperatureLeft { get; set; }
        
        // Ulnar nerve testing properties
        public string UlnarLightTouchRight { get; set; }
        public string UlnarLightTouchLeft { get; set; }
        public string UlnarDeepPressureRight { get; set; }
        public string UlnarDeepPressureLeft { get; set; }
        public string UlnarPinPrickRight { get; set; }
        public string UlnarPinPrickLeft { get; set; }
        public string UlnarTemperatureRight { get; set; }
        public string UlnarTemperatureLeft { get; set; }
        
        /// <summary>
        /// Determines if any nerve testing data exists for display purposes
        /// </summary>
        public bool HasAnyData() =>
            HasRadialData() || HasMedianData() || HasUlnarData();
            
        /// <summary>
        /// Determines if any Radial nerve data exists
        /// </summary>
        public bool HasRadialData() =>
            !string.IsNullOrWhiteSpace(RadialLightTouchRight) || !string.IsNullOrWhiteSpace(RadialLightTouchLeft) ||
            !string.IsNullOrWhiteSpace(RadialDeepPressureRight) || !string.IsNullOrWhiteSpace(RadialDeepPressureLeft) ||
            !string.IsNullOrWhiteSpace(RadialPinPrickRight) || !string.IsNullOrWhiteSpace(RadialPinPrickLeft) ||
            !string.IsNullOrWhiteSpace(RadialTemperatureRight) || !string.IsNullOrWhiteSpace(RadialTemperatureLeft);
            
        /// <summary>
        /// Determines if any Median nerve data exists
        /// </summary>
        public bool HasMedianData() =>
            !string.IsNullOrWhiteSpace(MedianLightTouchRight) || !string.IsNullOrWhiteSpace(MedianLightTouchLeft) ||
            !string.IsNullOrWhiteSpace(MedianDeepPressureRight) || !string.IsNullOrWhiteSpace(MedianDeepPressureLeft) ||
            !string.IsNullOrWhiteSpace(MedianPinPrickRight) || !string.IsNullOrWhiteSpace(MedianPinPrickLeft) ||
            !string.IsNullOrWhiteSpace(MedianTemperatureRight) || !string.IsNullOrWhiteSpace(MedianTemperatureLeft);
            
        /// <summary>
        /// Determines if any Ulnar nerve data exists
        /// </summary>
        public bool HasUlnarData() =>
            !string.IsNullOrWhiteSpace(UlnarLightTouchRight) || !string.IsNullOrWhiteSpace(UlnarLightTouchLeft) ||
            !string.IsNullOrWhiteSpace(UlnarDeepPressureRight) || !string.IsNullOrWhiteSpace(UlnarDeepPressureLeft) ||
            !string.IsNullOrWhiteSpace(UlnarPinPrickRight) || !string.IsNullOrWhiteSpace(UlnarPinPrickLeft) ||
            !string.IsNullOrWhiteSpace(UlnarTemperatureRight) || !string.IsNullOrWhiteSpace(UlnarTemperatureLeft);
            
        /// <summary>
        /// Determines if any Light Touch test data exists
        /// </summary>
        public bool HasLightTouchData() =>
            !string.IsNullOrWhiteSpace(RadialLightTouchRight) || !string.IsNullOrWhiteSpace(RadialLightTouchLeft) ||
            !string.IsNullOrWhiteSpace(MedianLightTouchRight) || !string.IsNullOrWhiteSpace(MedianLightTouchLeft) ||
            !string.IsNullOrWhiteSpace(UlnarLightTouchRight) || !string.IsNullOrWhiteSpace(UlnarLightTouchLeft);
            
        /// <summary>
        /// Determines if any Deep Pressure test data exists
        /// </summary>
        public bool HasDeepPressureData() =>
            !string.IsNullOrWhiteSpace(RadialDeepPressureRight) || !string.IsNullOrWhiteSpace(RadialDeepPressureLeft) ||
            !string.IsNullOrWhiteSpace(MedianDeepPressureRight) || !string.IsNullOrWhiteSpace(MedianDeepPressureLeft) ||
            !string.IsNullOrWhiteSpace(UlnarDeepPressureRight) || !string.IsNullOrWhiteSpace(UlnarDeepPressureLeft);
            
        /// <summary>
        /// Determines if any Pin Prick test data exists
        /// </summary>
        public bool HasPinPrickData() =>
            !string.IsNullOrWhiteSpace(RadialPinPrickRight) || !string.IsNullOrWhiteSpace(RadialPinPrickLeft) ||
            !string.IsNullOrWhiteSpace(MedianPinPrickRight) || !string.IsNullOrWhiteSpace(MedianPinPrickLeft) ||
            !string.IsNullOrWhiteSpace(UlnarPinPrickRight) || !string.IsNullOrWhiteSpace(UlnarPinPrickLeft);
            
        /// <summary>
        /// Determines if any Temperature test data exists
        /// </summary>
        public bool HasTemperatureData() =>
            !string.IsNullOrWhiteSpace(RadialTemperatureRight) || !string.IsNullOrWhiteSpace(RadialTemperatureLeft) ||
            !string.IsNullOrWhiteSpace(MedianTemperatureRight) || !string.IsNullOrWhiteSpace(MedianTemperatureLeft) ||
            !string.IsNullOrWhiteSpace(UlnarTemperatureRight) || !string.IsNullOrWhiteSpace(UlnarTemperatureLeft);
    }
    
    /// <summary>
    /// Represents edema measurement data for hands
    /// </summary>
    public class HandEdemaData
    {
        // Right side edema measurements
        public float? P1IndexRight { get; set; }
        public float? P1MiddleRight { get; set; }
        public float? P1RingRight { get; set; }
        public float? P1SmallRight { get; set; }
        public float? P1ThumbRight { get; set; }
        
        public float? PipIndexRight { get; set; }
        public float? PipMiddleRight { get; set; }
        public float? PipRingRight { get; set; }
        public float? PipSmallRight { get; set; }
        public float? IpjThumbRight { get; set; }
        
        public float? P2IndexRight { get; set; }
        public float? P2MiddleRight { get; set; }
        public float? P2RingRight { get; set; }
        public float? P2SmallRight { get; set; }
        public float? P2ThumbRight { get; set; }
        
        public float? DipIndexRight { get; set; }
        public float? DipMiddleRight { get; set; }
        public float? DipRingRight { get; set; }
        public float? DipSmallRight { get; set; }
        
        public float? P3IndexRight { get; set; }
        public float? P3MiddleRight { get; set; }
        public float? P3RingRight { get; set; }
        public float? P3SmallRight { get; set; }
        
        // Left side edema measurements
        public float? P1IndexLeft { get; set; }
        public float? P1MiddleLeft { get; set; }
        public float? P1RingLeft { get; set; }
        public float? P1SmallLeft { get; set; }
        public float? P1ThumbLeft { get; set; }
        
        public float? PipIndexLeft { get; set; }
        public float? PipMiddleLeft { get; set; }
        public float? PipRingLeft { get; set; }
        public float? PipSmallLeft { get; set; }
        public float? IpjThumbLeft { get; set; }
        
        public float? P2IndexLeft { get; set; }
        public float? P2MiddleLeft { get; set; }
        public float? P2RingLeft { get; set; }
        public float? P2SmallLeft { get; set; }
        public float? P2ThumbLeft { get; set; }
        
        public float? DipIndexLeft { get; set; }
        public float? DipMiddleLeft { get; set; }
        public float? DipRingLeft { get; set; }
        public float? DipSmallLeft { get; set; }
        
        public float? P3IndexLeft { get; set; }
        public float? P3MiddleLeft { get; set; }
        public float? P3RingLeft { get; set; }
        public float? P3SmallLeft { get; set; }
        
        /// <summary>
        /// Determines if any edema data exists
        /// </summary>
        public bool HasAnyData() =>
            HasRightSideData() || HasLeftSideData();
            
        /// <summary>
        /// Determines if any right side edema data exists
        /// </summary>
        public bool HasRightSideData() =>
            HasP1RightData() || HasPipRightData() || HasP2RightData() || HasDipRightData() || HasP3RightData();
            
        /// <summary>
        /// Determines if any left side edema data exists
        /// </summary>
        public bool HasLeftSideData() =>
            HasP1LeftData() || HasPipLeftData() || HasP2LeftData() || HasDipLeftData() || HasP3LeftData();
            
        // Row-level data detection methods for RIGHT side
        /// <summary>
        /// Determines if any P1 row data exists for right side
        /// </summary>
        public bool HasP1RightData() =>
            P1IndexRight.HasValue || P1MiddleRight.HasValue || P1RingRight.HasValue || P1SmallRight.HasValue || P1ThumbRight.HasValue;
            
        /// <summary>
        /// Determines if any PIP row data exists for right side
        /// </summary>
        public bool HasPipRightData() =>
            PipIndexRight.HasValue || PipMiddleRight.HasValue || PipRingRight.HasValue || PipSmallRight.HasValue || IpjThumbRight.HasValue;
            
        /// <summary>
        /// Determines if any P2 row data exists for right side
        /// </summary>
        public bool HasP2RightData() =>
            P2IndexRight.HasValue || P2MiddleRight.HasValue || P2RingRight.HasValue || P2SmallRight.HasValue || P2ThumbRight.HasValue;
            
        /// <summary>
        /// Determines if any DIP row data exists for right side
        /// </summary>
        public bool HasDipRightData() =>
            DipIndexRight.HasValue || DipMiddleRight.HasValue || DipRingRight.HasValue || DipSmallRight.HasValue;
            
        /// <summary>
        /// Determines if any P3 row data exists for right side
        /// </summary>
        public bool HasP3RightData() =>
            P3IndexRight.HasValue || P3MiddleRight.HasValue || P3RingRight.HasValue || P3SmallRight.HasValue;
            
        // Row-level data detection methods for LEFT side
        /// <summary>
        /// Determines if any P1 row data exists for left side
        /// </summary>
        public bool HasP1LeftData() =>
            P1IndexLeft.HasValue || P1MiddleLeft.HasValue || P1RingLeft.HasValue || P1SmallLeft.HasValue || P1ThumbLeft.HasValue;
            
        /// <summary>
        /// Determines if any PIP row data exists for left side
        /// </summary>
        public bool HasPipLeftData() =>
            PipIndexLeft.HasValue || PipMiddleLeft.HasValue || PipRingLeft.HasValue || PipSmallLeft.HasValue || IpjThumbLeft.HasValue;
            
        /// <summary>
        /// Determines if any P2 row data exists for left side
        /// </summary>
        public bool HasP2LeftData() =>
            P2IndexLeft.HasValue || P2MiddleLeft.HasValue || P2RingLeft.HasValue || P2SmallLeft.HasValue || P2ThumbLeft.HasValue;
            
        /// <summary>
        /// Determines if any DIP row data exists for left side
        /// </summary>
        public bool HasDipLeftData() =>
            DipIndexLeft.HasValue || DipMiddleLeft.HasValue || DipRingLeft.HasValue || DipSmallLeft.HasValue;
            
        /// <summary>
        /// Determines if any P3 row data exists for left side
        /// </summary>
        public bool HasP3LeftData() =>
            P3IndexLeft.HasValue || P3MiddleLeft.HasValue || P3RingLeft.HasValue || P3SmallLeft.HasValue;
    }
}
