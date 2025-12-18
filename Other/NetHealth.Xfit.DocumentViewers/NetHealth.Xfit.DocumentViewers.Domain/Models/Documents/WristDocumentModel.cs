using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WristDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        public int? WristId { get; set; }
        #region WRIST: OVERVIEW

        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        public string ScreeningComments { get; set; }
        public string Observations { get; set; }
        public string Palpation { get; set; }

        #endregion


        #region WRIST: RANGE OF MOTION

        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }

        public string FlexionInitialAromRight { get; set; }
        public string FlexionInitialPromRight { get; set; }
        public string FlexionInitialStrengthRight { get; set; }

        public string FlexionCurrentAromRight { get; set; }
        public string FlexionCurrentPromRight { get; set; }
        public string FlexionCurrentStrengthRight { get; set; }

        public string FlexionGoalAromRight { get; set; }
        public string FlexionGoalPromRight { get; set; }
        public string FlexionGoalStrengthRight { get; set; }

        public string ExtensionInitialAromRight { get; set; }
        public string ExtensionInitialPromRight { get; set; }
        public string ExtensionInitialStrengthRight { get; set; }

        public string ExtensionCurrentAromRight { get; set; }
        public string ExtensionCurrentPromRight { get; set; }
        public string ExtensionCurrentStrengthRight { get; set; }

        public string ExtensionGoalAromRight { get; set; }
        public string ExtensionGoalPromRight { get; set; }
        public string ExtensionGoalStrengthRight { get; set; }

        public string UlnarDeviationInitialAromRight { get; set; }
        public string UlnarDeviationInitialPromRight { get; set; }
        public string UlnarDeviationInitialStrengthRight { get; set; }

        public string UlnarDeviationCurrentAromRight { get; set; }
        public string UlnarDeviationCurrentPromRight { get; set; }
        public string UlnarDeviationCurrentStrengthRight { get; set; }

        public string UlnarDeviationGoalAromRight { get; set; }
        public string UlnarDeviationGoalPromRight { get; set; }
        public string UlnarDeviationGoalStrengthRight { get; set; }

        public string RadialDeviationInitialAromRight { get; set; }
        public string RadialDeviationInitialPromRight { get; set; }
        public string RadialDeviationInitialStrengthRight { get; set; }

        public string RadialDeviationCurrentAromRight { get; set; }
        public string RadialDeviationCurrentPromRight { get; set; }
        public string RadialDeviationCurrentStrengthRight { get; set; }

        public string RadialDeviationGoalAromRight { get; set; }
        public string RadialDeviationGoalPromRight { get; set; }
        public string RadialDeviationGoalStrengthRight { get; set; }

        public string FlexionInitialAromLeft { get; set; }
        public string FlexionInitialPromLeft { get; set; }
        public string FlexionInitialStrengthLeft { get; set; }

        public string FlexionCurrentAromLeft { get; set; }
        public string FlexionCurrentPromLeft { get; set; }
        public string FlexionCurrentStrengthLeft { get; set; }

        public string FlexionGoalAromLeft { get; set; }
        public string FlexionGoalPromLeft { get; set; }
        public string FlexionGoalStrengthLeft { get; set; }

        public string ExtensionInitialAromLeft { get; set; }
        public string ExtensionInitialPromLeft { get; set; }
        public string ExtensionInitialStrengthLeft { get; set; }

        public string ExtensionCurrentAromLeft { get; set; }
        public string ExtensionCurrentPromLeft { get; set; }
        public string ExtensionCurrentStrengthLeft { get; set; }

        public string ExtensionGoalAromLeft { get; set; }
        public string ExtensionGoalPromLeft { get; set; }
        public string ExtensionGoalStrengthLeft { get; set; }

        public string UlnarDeviationInitialAromLeft { get; set; }
        public string UlnarDeviationInitialPromLeft { get; set; }
        public string UlnarDeviationInitialStrengthLeft { get; set; }

        public string UlnarDeviationCurrentAromLeft { get; set; }
        public string UlnarDeviationCurrentPromLeft { get; set; }
        public string UlnarDeviationCurrentStrengthLeft { get; set; }

        public string UlnarDeviationGoalAromLeft { get; set; }
        public string UlnarDeviationGoalPromLeft { get; set; }
        public string UlnarDeviationGoalStrengthLeft { get; set; }

        public string RadialDeviationInitialAromLeft { get; set; }
        public string RadialDeviationInitialPromLeft { get; set; }
        public string RadialDeviationInitialStrengthLeft { get; set; }

        public string RadialDeviationCurrentAromLeft { get; set; }
        public string RadialDeviationCurrentPromLeft { get; set; }
        public string RadialDeviationCurrentStrengthLeft { get; set; }

        public string RadialDeviationGoalAromLeft { get; set; }
        public string RadialDeviationGoalPromLeft { get; set; }
        public string RadialDeviationGoalStrengthLeft { get; set; }

        public bool FlexionInitialAromRightInherited { get; set; }
        public bool FlexionInitialPromRightInherited { get; set; }
        public bool FlexionInitialStrengthRightInherited { get; set; }
        public bool ExtensionInitialAromRightInherited { get; set; }
        public bool ExtensionInitialPromRightInherited { get; set; }
        public bool ExtensionInitialStrengthRightInherited { get; set; }
        public bool FlexionInitialAromLeftInherited { get; set; }
        public bool FlexionInitialPromLeftInherited { get; set; }
        public bool FlexionInitialStrengthLeftInherited { get; set; }
        public bool ExtensionInitialAromLeftInherited { get; set; }
        public bool ExtensionInitialPromLeftInherited { get; set; }
        public bool ExtensionInitialStrengthLeftInherited { get; set; }
        public bool UlnarDeviationInitialAromRightInherited { get; set; }
        public bool UlnarDeviationInitialPromRightInherited { get; set; }
        public bool UlnarDeviationInitialStrengthRightInherited { get; set; }
        public bool RadialDeviationInitialAromRightInherited { get; set; }
        public bool RadialDeviationInitialPromRightInherited { get; set; }
        public bool RadialDeviationInitialStrengthRightInherited { get; set; }
        public bool UlnarDeviationInitialAromLeftInherited { get; set; }
        public bool UlnarDeviationInitialPromLeftInherited { get; set; }
        public bool UlnarDeviationInitialStrengthLeftInherited { get; set; }
        public bool RadialDeviationInitialAromLeftInherited { get; set; }
        public bool RadialDeviationInitialPromLeftInherited { get; set; }
        public bool RadialDeviationInitialStrengthLeftInherited { get; set; }

        [Display(Name = "Range of Motion and Strength Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this wrist document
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
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Ulnar Deviation",
                            Side = MovementSide.Right,
                            InitialArom = this.UlnarDeviationInitialAromRight,
                            InitialProm = this.UlnarDeviationInitialPromRight,
                            InitialStrength = this.UlnarDeviationInitialStrengthRight,
                            CurrentArom = this.UlnarDeviationCurrentAromRight,
                            CurrentProm = this.UlnarDeviationCurrentPromRight,
                            CurrentStrength = this.UlnarDeviationCurrentStrengthRight,
                            GoalArom = this.UlnarDeviationGoalAromRight,
                            GoalProm = this.UlnarDeviationGoalPromRight,
                            GoalStrength = this.UlnarDeviationGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Radial Deviation",
                            Side = MovementSide.Right,
                            InitialArom = this.RadialDeviationInitialAromRight,
                            InitialProm = this.RadialDeviationInitialPromRight,
                            InitialStrength = this.RadialDeviationInitialStrengthRight,
                            CurrentArom = this.RadialDeviationCurrentAromRight,
                            CurrentProm = this.RadialDeviationCurrentPromRight,
                            CurrentStrength = this.RadialDeviationCurrentStrengthRight,
                            GoalArom = this.RadialDeviationGoalAromRight,
                            GoalProm = this.RadialDeviationGoalPromRight,
                            GoalStrength = this.RadialDeviationGoalStrengthRight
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
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Ulnar Deviation",
                            Side = MovementSide.Left,
                            InitialArom = this.UlnarDeviationInitialAromLeft,
                            InitialProm = this.UlnarDeviationInitialPromLeft,
                            InitialStrength = this.UlnarDeviationInitialStrengthLeft,
                            CurrentArom = this.UlnarDeviationCurrentAromLeft,
                            CurrentProm = this.UlnarDeviationCurrentPromLeft,
                            CurrentStrength = this.UlnarDeviationCurrentStrengthLeft,
                            GoalArom = this.UlnarDeviationGoalAromLeft,
                            GoalProm = this.UlnarDeviationGoalPromLeft,
                            GoalStrength = this.UlnarDeviationGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Radial Deviation",
                            Side = MovementSide.Left,
                            InitialArom = this.RadialDeviationInitialAromLeft,
                            InitialProm = this.RadialDeviationInitialPromLeft,
                            InitialStrength = this.RadialDeviationInitialStrengthLeft,
                            CurrentArom = this.RadialDeviationCurrentAromLeft,
                            CurrentProm = this.RadialDeviationCurrentPromLeft,
                            CurrentStrength = this.RadialDeviationCurrentStrengthLeft,
                            GoalArom = this.RadialDeviationGoalAromLeft,
                            GoalProm = this.RadialDeviationGoalPromLeft,
                            GoalStrength = this.RadialDeviationGoalStrengthLeft
                        }
                    }
                };
            }
        }

        #endregion


        #region WRIST: EDEMA & SPECIAL TESTS
        public List<SpecialTestModel> SpecialTests { get; set; }
        #endregion

        public WristDocumentModel()
        {
            #region WRIST: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            #endregion


            #region WRIST: RANGE OF MOTION

            #endregion


            #region WRIST: EDEMA & SPECIAL TESTS
            SpecialTests = new List<SpecialTestModel>();
            #endregion
        }
    }

}
