using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ShoulderDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        [Display(Name = "Shoulder ID")]
        public int? ShoulderId { get; set; }
        
        #region SHOULDER: OVERVIEW

        [Display(Name = "Associated Joint(s) Screened")]
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }

        #endregion


        #region SHOULDER: RANGE OF MOTION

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
        public string AbductionInitialAromRight { get; set; }
        public string AbductionInitialPromRight { get; set; }
        public string AbductionInitialStrengthRight { get; set; }
        public string AbductionCurrentAromRight { get; set; }
        public string AbductionCurrentPromRight { get; set; }
        public string AbductionCurrentStrengthRight { get; set; }
        public string AbductionGoalAromRight { get; set; }
        public string AbductionGoalPromRight { get; set; }
        public string AbductionGoalStrengthRight { get; set; }
        public string HorizontalAbductionInitialAromRight { get; set; }
        public string HorizontalAbductionInitialPromRight { get; set; }
        public string HorizontalAbductionInitialStrengthRight { get; set; }
        public string HorizontalAbductionCurrentAromRight { get; set; }
        public string HorizontalAbductionCurrentPromRight { get; set; }
        public string HorizontalAbductionCurrentStrengthRight { get; set; }
        public string HorizontalAbductionGoalAromRight { get; set; }
        public string HorizontalAbductionGoalPromRight { get; set; }
        public string HorizontalAbductionGoalStrengthRight { get; set; }
        public string HorizontalAdductionInitialAromRight { get; set; }
        public string HorizontalAdductionInitialPromRight { get; set; }
        public string HorizontalAdductionInitialStrengthRight { get; set; }
        public string HorizontalAdductionCurrentAromRight { get; set; }
        public string HorizontalAdductionCurrentPromRight { get; set; }
        public string HorizontalAdductionCurrentStrengthRight { get; set; }
        public string HorizontalAdductionGoalAromRight { get; set; }
        public string HorizontalAdductionGoalPromRight { get; set; }
        public string HorizontalAdductionGoalStrengthRight { get; set; }
        public string InternalRotationInitialAromRight { get; set; }
        public string InternalRotationInitialPromRight { get; set; }
        public string InternalRotationInitialStrengthRight { get; set; }
        public string InternalRotationCurrentAromRight { get; set; }
        public string InternalRotationCurrentPromRight { get; set; }
        public string InternalRotationCurrentStrengthRight { get; set; }
        public string InternalRotationGoalAromRight { get; set; }
        public string InternalRotationGoalPromRight { get; set; }
        public string InternalRotationGoalStrengthRight { get; set; }
        public string ExternalRotationInitialAromRight { get; set; }
        public string ExternalRotationInitialPromRight { get; set; }
        public string ExternalRotationInitialStrengthRight { get; set; }
        public string ExternalRotationCurrentAromRight { get; set; }
        public string ExternalRotationCurrentPromRight { get; set; }
        public string ExternalRotationCurrentStrengthRight { get; set; }
        public string ExternalRotationGoalAromRight { get; set; }
        public string ExternalRotationGoalPromRight { get; set; }
        public string ExternalRotationGoalStrengthRight { get; set; }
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
        public string AbductionInitialAromLeft { get; set; }
        public string AbductionInitialPromLeft { get; set; }
        public string AbductionInitialStrengthLeft { get; set; }
        public string AbductionCurrentAromLeft { get; set; }
        public string AbductionCurrentPromLeft { get; set; }
        public string AbductionCurrentStrengthLeft { get; set; }
        public string AbductionGoalAromLeft { get; set; }
        public string AbductionGoalPromLeft { get; set; }
        public string AbductionGoalStrengthLeft { get; set; }
        public string HorizontalAbductionInitialAromLeft { get; set; }
        public string HorizontalAbductionInitialPromLeft { get; set; }
        public string HorizontalAbductionInitialStrengthLeft { get; set; }
        public string HorizontalAbductionCurrentAromLeft { get; set; }
        public string HorizontalAbductionCurrentPromLeft { get; set; }
        public string HorizontalAbductionCurrentStrengthLeft { get; set; }
        public string HorizontalAbductionGoalAromLeft { get; set; }
        public string HorizontalAbductionGoalPromLeft { get; set; }
        public string HorizontalAbductionGoalStrengthLeft { get; set; }
        public string HorizontalAdductionInitialAromLeft { get; set; }
        public string HorizontalAdductionInitialPromLeft { get; set; }
        public string HorizontalAdductionInitialStrengthLeft { get; set; }
        public string HorizontalAdductionCurrentAromLeft { get; set; }
        public string HorizontalAdductionCurrentPromLeft { get; set; }
        public string HorizontalAdductionCurrentStrengthLeft { get; set; }
        public string HorizontalAdductionGoalAromLeft { get; set; }
        public string HorizontalAdductionGoalPromLeft { get; set; }
        public string HorizontalAdductionGoalStrengthLeft { get; set; }
        public string InternalRotationInitialAromLeft { get; set; }
        public string InternalRotationInitialPromLeft { get; set; }
        public string InternalRotationInitialStrengthLeft { get; set; }
        public string InternalRotationCurrentAromLeft { get; set; }
        public string InternalRotationCurrentPromLeft { get; set; }
        public string InternalRotationCurrentStrengthLeft { get; set; }
        public string InternalRotationGoalAromLeft { get; set; }
        public string InternalRotationGoalPromLeft { get; set; }
        public string InternalRotationGoalStrengthLeft { get; set; }
        public string ExternalRotationInitialAromLeft { get; set; }
        public string ExternalRotationInitialPromLeft { get; set; }
        public string ExternalRotationInitialStrengthLeft { get; set; }
        public string ExternalRotationCurrentAromLeft { get; set; }
        public string ExternalRotationCurrentPromLeft { get; set; }
        public string ExternalRotationCurrentStrengthLeft { get; set; }
        public string ExternalRotationGoalAromLeft { get; set; }
        public string ExternalRotationGoalPromLeft { get; set; }
        public string ExternalRotationGoalStrengthLeft { get; set; }

        public bool FlexionInitialAromRightInherited { get; set; }
        public bool FlexionInitialPromRightInherited { get; set; }
        public bool FlexionInitialStrengthRightInherited { get; set; }
        public bool ExtensionInitialAromRightInherited { get; set; }
        public bool ExtensionInitialPromRightInherited { get; set; }
        public bool ExtensionInitialStrengthRightInherited { get; set; }
        public bool AbductionInitialAromRightInherited { get; set; }
        public bool AbductionInitialPromRightInherited { get; set; }
        public bool AbductionInitialStrengthRightInherited { get; set; }
        public bool HorizontalAbductionInitialAromRightInherited { get; set; }
        public bool HorizontalAbductionInitialPromRightInherited { get; set; }
        public bool HorizontalAbductionInitialStrengthRightInherited { get; set; }
        public bool HorizontalAdductionInitialAromRightInherited { get; set; }
        public bool HorizontalAdductionInitialPromRightInherited { get; set; }
        public bool HorizontalAdductionInitialStrengthRightInherited { get; set; }
        public bool InternalRotationInitialAromRightInherited { get; set; }
        public bool InternalRotationInitialPromRightInherited { get; set; }
        public bool InternalRotationInitialStrengthRightInherited { get; set; }
        public bool ExternalRotationInitialAromRightInherited { get; set; }
        public bool ExternalRotationInitialPromRightInherited { get; set; }
        public bool ExternalRotationInitialStrengthRightInherited { get; set; }
        public bool FlexionInitialAromLeftInherited { get; set; }
        public bool FlexionInitialPromLeftInherited { get; set; }
        public bool FlexionInitialStrengthLeftInherited { get; set; }
        public bool ExtensionInitialAromLeftInherited { get; set; }
        public bool ExtensionInitialPromLeftInherited { get; set; }
        public bool ExtensionInitialStrengthLeftInherited { get; set; }
        public bool AbductionInitialAromLeftInherited { get; set; }
        public bool AbductionInitialPromLeftInherited { get; set; }
        public bool AbductionInitialStrengthLeftInherited { get; set; }
        public bool HorizontalAbductionInitialAromLeftInherited { get; set; }
        public bool HorizontalAbductionInitialPromLeftInherited { get; set; }
        public bool HorizontalAbductionInitialStrengthLeftInherited { get; set; }
        public bool HorizontalAdductionInitialAromLeftInherited { get; set; }
        public bool HorizontalAdductionInitialPromLeftInherited { get; set; }
        public bool HorizontalAdductionInitialStrengthLeftInherited { get; set; }
        public bool InternalRotationInitialAromLeftInherited { get; set; }
        public bool InternalRotationInitialPromLeftInherited { get; set; }
        public bool InternalRotationInitialStrengthLeftInherited { get; set; }
        public bool ExternalRotationInitialAromLeftInherited { get; set; }
        public bool ExternalRotationInitialPromLeftInherited { get; set; }
        public bool ExternalRotationInitialStrengthLeftInherited { get; set; }

        [Display(Name = "Range of Motion and Strength Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this shoulder document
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
                            MovementName = "Abduction",
                            Side = MovementSide.Right,
                            InitialArom = this.AbductionInitialAromRight,
                            InitialProm = this.AbductionInitialPromRight,
                            InitialStrength = this.AbductionInitialStrengthRight,
                            CurrentArom = this.AbductionCurrentAromRight,
                            CurrentProm = this.AbductionCurrentPromRight,
                            CurrentStrength = this.AbductionCurrentStrengthRight,
                            GoalArom = this.AbductionGoalAromRight,
                            GoalProm = this.AbductionGoalPromRight,
                            GoalStrength = this.AbductionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Horizontal Abduction",
                            Side = MovementSide.Right,
                            InitialArom = this.HorizontalAbductionInitialAromRight,
                            InitialProm = this.HorizontalAbductionInitialPromRight,
                            InitialStrength = this.HorizontalAbductionInitialStrengthRight,
                            CurrentArom = this.HorizontalAbductionCurrentAromRight,
                            CurrentProm = this.HorizontalAbductionCurrentPromRight,
                            CurrentStrength = this.HorizontalAbductionCurrentStrengthRight,
                            GoalArom = this.HorizontalAbductionGoalAromRight,
                            GoalProm = this.HorizontalAbductionGoalPromRight,
                            GoalStrength = this.HorizontalAbductionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Horizontal Adduction",
                            Side = MovementSide.Right,
                            InitialArom = this.HorizontalAdductionInitialAromRight,
                            InitialProm = this.HorizontalAdductionInitialPromRight,
                            InitialStrength = this.HorizontalAdductionInitialStrengthRight,
                            CurrentArom = this.HorizontalAdductionCurrentAromRight,
                            CurrentProm = this.HorizontalAdductionCurrentPromRight,
                            CurrentStrength = this.HorizontalAdductionCurrentStrengthRight,
                            GoalArom = this.HorizontalAdductionGoalAromRight,
                            GoalProm = this.HorizontalAdductionGoalPromRight,
                            GoalStrength = this.HorizontalAdductionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Internal Rotation",
                            Side = MovementSide.Right,
                            InitialArom = this.InternalRotationInitialAromRight,
                            InitialProm = this.InternalRotationInitialPromRight,
                            InitialStrength = this.InternalRotationInitialStrengthRight,
                            CurrentArom = this.InternalRotationCurrentAromRight,
                            CurrentProm = this.InternalRotationCurrentPromRight,
                            CurrentStrength = this.InternalRotationCurrentStrengthRight,
                            GoalArom = this.InternalRotationGoalAromRight,
                            GoalProm = this.InternalRotationGoalPromRight,
                            GoalStrength = this.InternalRotationGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "External Rotation",
                            Side = MovementSide.Right,
                            InitialArom = this.ExternalRotationInitialAromRight,
                            InitialProm = this.ExternalRotationInitialPromRight,
                            InitialStrength = this.ExternalRotationInitialStrengthRight,
                            CurrentArom = this.ExternalRotationCurrentAromRight,
                            CurrentProm = this.ExternalRotationCurrentPromRight,
                            CurrentStrength = this.ExternalRotationCurrentStrengthRight,
                            GoalArom = this.ExternalRotationGoalAromRight,
                            GoalProm = this.ExternalRotationGoalPromRight,
                            GoalStrength = this.ExternalRotationGoalStrengthRight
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
                            MovementName = "Abduction",
                            Side = MovementSide.Left,
                            InitialArom = this.AbductionInitialAromLeft,
                            InitialProm = this.AbductionInitialPromLeft,
                            InitialStrength = this.AbductionInitialStrengthLeft,
                            CurrentArom = this.AbductionCurrentAromLeft,
                            CurrentProm = this.AbductionCurrentPromLeft,
                            CurrentStrength = this.AbductionCurrentStrengthLeft,
                            GoalArom = this.AbductionGoalAromLeft,
                            GoalProm = this.AbductionGoalPromLeft,
                            GoalStrength = this.AbductionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Horizontal Abduction",
                            Side = MovementSide.Left,
                            InitialArom = this.HorizontalAbductionInitialAromLeft,
                            InitialProm = this.HorizontalAbductionInitialPromLeft,
                            InitialStrength = this.HorizontalAbductionInitialStrengthLeft,
                            CurrentArom = this.HorizontalAbductionCurrentAromLeft,
                            CurrentProm = this.HorizontalAbductionCurrentPromLeft,
                            CurrentStrength = this.HorizontalAbductionCurrentStrengthLeft,
                            GoalArom = this.HorizontalAbductionGoalAromLeft,
                            GoalProm = this.HorizontalAbductionGoalPromLeft,
                            GoalStrength = this.HorizontalAbductionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Horizontal Adduction",
                            Side = MovementSide.Left,
                            InitialArom = this.HorizontalAdductionInitialAromLeft,
                            InitialProm = this.HorizontalAdductionInitialPromLeft,
                            InitialStrength = this.HorizontalAdductionInitialStrengthLeft,
                            CurrentArom = this.HorizontalAdductionCurrentAromLeft,
                            CurrentProm = this.HorizontalAdductionCurrentPromLeft,
                            CurrentStrength = this.HorizontalAdductionCurrentStrengthLeft,
                            GoalArom = this.HorizontalAdductionGoalAromLeft,
                            GoalProm = this.HorizontalAdductionGoalPromLeft,
                            GoalStrength = this.HorizontalAdductionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Internal Rotation",
                            Side = MovementSide.Left,
                            InitialArom = this.InternalRotationInitialAromLeft,
                            InitialProm = this.InternalRotationInitialPromLeft,
                            InitialStrength = this.InternalRotationInitialStrengthLeft,
                            CurrentArom = this.InternalRotationCurrentAromLeft,
                            CurrentProm = this.InternalRotationCurrentPromLeft,
                            CurrentStrength = this.InternalRotationCurrentStrengthLeft,
                            GoalArom = this.InternalRotationGoalAromLeft,
                            GoalProm = this.InternalRotationGoalPromLeft,
                            GoalStrength = this.InternalRotationGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "External Rotation",
                            Side = MovementSide.Left,
                            InitialArom = this.ExternalRotationInitialAromLeft,
                            InitialProm = this.ExternalRotationInitialPromLeft,
                            InitialStrength = this.ExternalRotationInitialStrengthLeft,
                            CurrentArom = this.ExternalRotationCurrentAromLeft,
                            CurrentProm = this.ExternalRotationCurrentPromLeft,
                            CurrentStrength = this.ExternalRotationCurrentStrengthLeft,
                            GoalArom = this.ExternalRotationGoalAromLeft,
                            GoalProm = this.ExternalRotationGoalPromLeft,
                            GoalStrength = this.ExternalRotationGoalStrengthLeft
                        }
                    }
                };
            }
        }

        #endregion


        #region SHOULDER: EDEMA & SPECIAL TESTS
        public List<SpecialTestModel> SpecialTests { get; set; }
        #endregion

        public ShoulderDocumentModel()
        {
            #region SHOULDER: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            #endregion


            #region SHOULDER: RANGE OF MOTION

            #endregion


            #region SHOULDER: EDEMA & SPECIAL TESTS
            SpecialTests = new List<SpecialTestModel>();
            #endregion
        }     
    }
}
