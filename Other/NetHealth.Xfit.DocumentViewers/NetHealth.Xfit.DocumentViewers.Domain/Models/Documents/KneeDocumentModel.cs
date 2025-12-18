using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class KneeDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        [Display(Name = "Knee ID")]
        public int? KneeId { get; set; }

        #region KNEE: OVERVIEW

        [Display(Name = "Associated Joints")]
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }

        #endregion


        #region KNEE: RANGE OF MOTION

        [Display(Name = "Show Initial")]
        public bool ShowInitial { get; set; }
        
        [Display(Name = "Show Current")]
        public bool ShowCurrent { get; set; }
        
        [Display(Name = "Show Goal")]
        public bool ShowGoal { get; set; }

        [Display(Name = "Flexion Initial AROM Right")]
        public string FlexionInitialAromRight { get; set; }
        
        [Display(Name = "Flexion Initial PROM Right")]
        public string FlexionInitialPromRight { get; set; }
        
        [Display(Name = "Flexion Initial Strength Right")]
        public string FlexionInitialStrengthRight { get; set; }
        
        [Display(Name = "Flexion Current AROM Right")]
        public string FlexionCurrentAromRight { get; set; }
        
        [Display(Name = "Flexion Current PROM Right")]
        public string FlexionCurrentPromRight { get; set; }
        
        [Display(Name = "Flexion Current Strength Right")]
        public string FlexionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Flexion Goal AROM Right")]
        public string FlexionGoalAromRight { get; set; }
        
        [Display(Name = "Flexion Goal PROM Right")]
        public string FlexionGoalPromRight { get; set; }
        
        [Display(Name = "Flexion Goal Strength Right")]
        public string FlexionGoalStrengthRight { get; set; }
        
        [Display(Name = "Extension Initial AROM Right")]
        public string ExtensionInitialAromRight { get; set; }
        
        [Display(Name = "Extension Initial PROM Right")]
        public string ExtensionInitialPromRight { get; set; }
        
        [Display(Name = "Extension Initial Strength Right")]
        public string ExtensionInitialStrengthRight { get; set; }
        
        [Display(Name = "Extension Current AROM Right")]
        public string ExtensionCurrentAromRight { get; set; }
        
        [Display(Name = "Extension Current PROM Right")]
        public string ExtensionCurrentPromRight { get; set; }
        
        [Display(Name = "Extension Current Strength Right")]
        public string ExtensionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Extension Goal AROM Right")]
        public string ExtensionGoalAromRight { get; set; }
        
        [Display(Name = "Extension Goal PROM Right")]
        public string ExtensionGoalPromRight { get; set; }
        
        [Display(Name = "Extension Goal Strength Right")]
        public string ExtensionGoalStrengthRight { get; set; }

        [Display(Name = "Flexion Initial AROM Left")]
        public string FlexionInitialAromLeft { get; set; }
        
        [Display(Name = "Flexion Initial PROM Left")]
        public string FlexionInitialPromLeft { get; set; }
        
        [Display(Name = "Flexion Initial Strength Left")]
        public string FlexionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Flexion Current AROM Left")]
        public string FlexionCurrentAromLeft { get; set; }
        
        [Display(Name = "Flexion Current PROM Left")]
        public string FlexionCurrentPromLeft { get; set; }
        
        [Display(Name = "Flexion Current Strength Left")]
        public string FlexionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Flexion Goal AROM Left")]
        public string FlexionGoalAromLeft { get; set; }
        
        [Display(Name = "Flexion Goal PROM Left")]
        public string FlexionGoalPromLeft { get; set; }
        
        [Display(Name = "Flexion Goal Strength Left")]
        public string FlexionGoalStrengthLeft { get; set; }
        
        [Display(Name = "Extension Initial AROM Left")]
        public string ExtensionInitialAromLeft { get; set; }
        
        [Display(Name = "Extension Initial PROM Left")]
        public string ExtensionInitialPromLeft { get; set; }
        
        [Display(Name = "Extension Initial Strength Left")]
        public string ExtensionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Extension Current AROM Left")]
        public string ExtensionCurrentAromLeft { get; set; }
        
        [Display(Name = "Extension Current PROM Left")]
        public string ExtensionCurrentPromLeft { get; set; }
        
        [Display(Name = "Extension Current Strength Left")]
        public string ExtensionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Extension Goal AROM Left")]
        public string ExtensionGoalAromLeft { get; set; }
        
        [Display(Name = "Extension Goal PROM Left")]
        public string ExtensionGoalPromLeft { get; set; }
        
        [Display(Name = "Extension Goal Strength Left")]
        public string ExtensionGoalStrengthLeft { get; set; }

        [Display(Name = "Flexion Initial AROM Right Inherited")]
        public bool FlexionInitialAromRightInherited { get; set; }
        
        [Display(Name = "Flexion Initial PROM Right Inherited")]
        public bool FlexionInitialPromRightInherited { get; set; }
        
        [Display(Name = "Flexion Initial Strength Right Inherited")]
        public bool FlexionInitialStrengthRightInherited { get; set; }
        
        [Display(Name = "Extension Initial AROM Right Inherited")]
        public bool ExtensionInitialAromRightInherited { get; set; }
        
        [Display(Name = "Extension Initial PROM Right Inherited")]
        public bool ExtensionInitialPromRightInherited { get; set; }
        
        [Display(Name = "Extension Initial Strength Right Inherited")]
        public bool ExtensionInitialStrengthRightInherited { get; set; }
        
        [Display(Name = "Flexion Initial AROM Left Inherited")]
        public bool FlexionInitialAromLeftInherited { get; set; }
        
        [Display(Name = "Flexion Initial PROM Left Inherited")]
        public bool FlexionInitialPromLeftInherited { get; set; }
        
        [Display(Name = "Flexion Initial Strength Left Inherited")]
        public bool FlexionInitialStrengthLeftInherited { get; set; }
        
        [Display(Name = "Extension Initial AROM Left Inherited")]
        public bool ExtensionInitialAromLeftInherited { get; set; }
        
        [Display(Name = "Extension Initial PROM Left Inherited")]
        public bool ExtensionInitialPromLeftInherited { get; set; }
        
        [Display(Name = "Extension Initial Strength Left Inherited")]
        public bool ExtensionInitialStrengthLeftInherited { get; set; }

        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this knee document
        /// </summary>
        public RangeOfMotionViewModel RangeOfMotion
        {
            get
            {
                return new RangeOfMotionViewModel
                {
                    ShowInitial = this.ShowInitial,
                    ShowCurrent = this.ShowCurrent,
                    ShowGoal = this.ShowGoal,
                    RangeOfMotionComments = this.RangeOfMotionComments,
                    Movements = new List<RangeOfMotionMovementData>
                    {
                        // Right side movements
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Flexion",
                            Side = MovementSide.Right,
                            InitialArom = this.FlexionInitialAromRight,
                            InitialProm = this.FlexionInitialPromRight,
                            InitialStrength = this.FlexionInitialStrengthRight,
                            CurrentArom = this.FlexionCurrentAromRight,
                            CurrentProm = this.FlexionCurrentPromRight,
                            CurrentStrength = this.FlexionCurrentStrengthRight,
                            GoalArom = this.FlexionGoalAromRight,
                            GoalProm = this.FlexionGoalPromRight,
                            GoalStrength = this.FlexionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Extension",
                            Side = MovementSide.Right,
                            InitialArom = this.ExtensionInitialAromRight,
                            InitialProm = this.ExtensionInitialPromRight,
                            InitialStrength = this.ExtensionInitialStrengthRight,
                            CurrentArom = this.ExtensionCurrentAromRight,
                            CurrentProm = this.ExtensionCurrentPromRight,
                            CurrentStrength = this.ExtensionCurrentStrengthRight,
                            GoalArom = this.ExtensionGoalAromRight,
                            GoalProm = this.ExtensionGoalPromRight,
                            GoalStrength = this.ExtensionGoalStrengthRight
                        },
                        // Left side movements
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Flexion",
                            Side = MovementSide.Left,
                            InitialArom = this.FlexionInitialAromLeft,
                            InitialProm = this.FlexionInitialPromLeft,
                            InitialStrength = this.FlexionInitialStrengthLeft,
                            CurrentArom = this.FlexionCurrentAromLeft,
                            CurrentProm = this.FlexionCurrentPromLeft,
                            CurrentStrength = this.FlexionCurrentStrengthLeft,
                            GoalArom = this.FlexionGoalAromLeft,
                            GoalProm = this.FlexionGoalPromLeft,
                            GoalStrength = this.FlexionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Extension",
                            Side = MovementSide.Left,
                            InitialArom = this.ExtensionInitialAromLeft,
                            InitialProm = this.ExtensionInitialPromLeft,
                            InitialStrength = this.ExtensionInitialStrengthLeft,
                            CurrentArom = this.ExtensionCurrentAromLeft,
                            CurrentProm = this.ExtensionCurrentPromLeft,
                            CurrentStrength = this.ExtensionCurrentStrengthLeft,
                            GoalArom = this.ExtensionGoalAromLeft,
                            GoalProm = this.ExtensionGoalPromLeft,
                            GoalStrength = this.ExtensionGoalStrengthLeft
                        }
                    }
                };
            }
        }

        #endregion

        #region SPECIAL TESTS
        
        [Display(Name = "Special Tests")]
        public List<SpecialTestModel> SpecialTests { get; set; }
        
        #endregion

        public KneeDocumentModel()
        {
            AssociatedJoints = new List<AssociatedJointModel>();
            SpecialTests = new List<SpecialTestModel>();
            FlexionInitialAromRight = string.Empty;
            FlexionInitialPromRight = string.Empty;
            FlexionInitialStrengthRight = string.Empty;
            FlexionCurrentAromRight = string.Empty;
            FlexionCurrentPromRight = string.Empty;
            FlexionCurrentStrengthRight = string.Empty;
            FlexionGoalAromRight = string.Empty;
            FlexionGoalPromRight = string.Empty;
            FlexionGoalStrengthRight = string.Empty;
            ExtensionInitialAromRight = string.Empty;
            ExtensionInitialPromRight = string.Empty;
            ExtensionInitialStrengthRight = string.Empty;
            ExtensionCurrentAromRight = string.Empty;
            ExtensionCurrentPromRight = string.Empty;
            ExtensionCurrentStrengthRight = string.Empty;
            ExtensionGoalAromRight = string.Empty;
            ExtensionGoalPromRight = string.Empty;
            ExtensionGoalStrengthRight = string.Empty;
            FlexionInitialAromLeft = string.Empty;
            FlexionInitialPromLeft = string.Empty;
            FlexionInitialStrengthLeft = string.Empty;
            FlexionCurrentAromLeft = string.Empty;
            FlexionCurrentPromLeft = string.Empty;
            FlexionCurrentStrengthLeft = string.Empty;
            FlexionGoalAromLeft = string.Empty;
            FlexionGoalPromLeft = string.Empty;
            FlexionGoalStrengthLeft = string.Empty;
            ExtensionInitialAromLeft = string.Empty;
            ExtensionInitialPromLeft = string.Empty;
            ExtensionInitialStrengthLeft = string.Empty;
            ExtensionCurrentAromLeft = string.Empty;
            ExtensionCurrentPromLeft = string.Empty;
            ExtensionCurrentStrengthLeft = string.Empty;
            ExtensionGoalAromLeft = string.Empty;
            ExtensionGoalPromLeft = string.Empty;
            ExtensionGoalStrengthLeft = string.Empty;
            RangeOfMotionComments = string.Empty;
        }
    }
}
