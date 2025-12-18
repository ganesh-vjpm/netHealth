using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    /// <summary>
    /// Shared view model for range of motion data that encapsulates display logic
    /// </summary>
    public class RangeOfMotionViewModel
    {
        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }
        
        public List<RangeOfMotionMovementData> Movements { get; set; } = new List<RangeOfMotionMovementData>();
        
        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets movements for the right side
        /// </summary>
        public List<RangeOfMotionMovementData> RightSideMovements => 
            Movements.FindAll(m => m.Side == MovementSide.Right);
        
        /// <summary>
        /// Gets movements for the left side
        /// </summary>
        public List<RangeOfMotionMovementData> LeftSideMovements => 
            Movements.FindAll(m => m.Side == MovementSide.Left);
        
        /// <summary>
        /// Determines if any right side tables should be displayed
        /// </summary>
        public bool ShouldShowRightSide => 
            RightSideMovements.Exists(m => m.HasAnyData(ShowInitial, ShowCurrent, ShowGoal));
        
        /// <summary>
        /// Determines if any left side tables should be displayed
        /// </summary>
        public bool ShouldShowLeftSide => 
            LeftSideMovements.Exists(m => m.HasAnyData(ShowInitial, ShowCurrent, ShowGoal));
        
        /// <summary>
        /// Determines if the entire range of motion section should be displayed
        /// </summary>
        public bool ShouldShowSection => 
            (ShowInitial || ShowCurrent || ShowGoal) && (ShouldShowRightSide || ShouldShowLeftSide);
    }
    
    /// <summary>
    /// Represents a single movement type (e.g., Flexion, Extension) with all its measurement data
    /// </summary>
    public class RangeOfMotionMovementData
    {
        public string MovementName { get; set; }
        public MovementSide Side { get; set; }
        
        // Initial measurements
        public string InitialArom { get; set; }
        public string InitialProm { get; set; }
        public string InitialStrength { get; set; }
        
        // Current measurements
        public string CurrentArom { get; set; }
        public string CurrentProm { get; set; }
        public string CurrentStrength { get; set; }
        
        // Goal measurements
        public string GoalArom { get; set; }
        public string GoalProm { get; set; }
        public string GoalStrength { get; set; }
        
        /// <summary>
        /// Determines if this movement has any data to display
        /// </summary>
        public bool HasAnyData(bool showInitial, bool showCurrent, bool showGoal)
        {
            return (showInitial && HasInitialData()) ||
                   (showCurrent && HasCurrentData()) ||
                   (showGoal && HasGoalData());
        }
        
        /// <summary>
        /// Determines if initial row should be displayed
        /// </summary>
        public bool ShouldShowInitialRow(bool showInitial) => 
            showInitial && HasInitialData();
        
        /// <summary>
        /// Determines if current row should be displayed
        /// </summary>
        public bool ShouldShowCurrentRow(bool showCurrent) => 
            showCurrent && HasCurrentData();
        
        /// <summary>
        /// Determines if goal row should be displayed
        /// </summary>
        public bool ShouldShowGoalRow(bool showGoal) => 
            showGoal && HasGoalData();
        
        private bool HasInitialData() => 
            !string.IsNullOrWhiteSpace(InitialArom) || 
            !string.IsNullOrWhiteSpace(InitialProm) || 
            !string.IsNullOrWhiteSpace(InitialStrength);
        
        private bool HasCurrentData() => 
            !string.IsNullOrWhiteSpace(CurrentArom) || 
            !string.IsNullOrWhiteSpace(CurrentProm) || 
            !string.IsNullOrWhiteSpace(CurrentStrength);
        
        private bool HasGoalData() => 
            !string.IsNullOrWhiteSpace(GoalArom) || 
            !string.IsNullOrWhiteSpace(GoalProm) || 
            !string.IsNullOrWhiteSpace(GoalStrength);
    }
    
    /// <summary>
    /// Represents the side of the body for bilateral movements
    /// </summary>
    public enum MovementSide
    {
        Right,
        Left
    }
}
