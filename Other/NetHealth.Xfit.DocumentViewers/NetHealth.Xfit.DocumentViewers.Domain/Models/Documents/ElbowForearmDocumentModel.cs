using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ElbowForearmDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        [Display(Name = "Elbow/Forearm ID")]
        public int? ElbowForearmId { get; set; }
        
        #region ELBOW/FOREARM: OVERVIEW

        [Display(Name = "Associated Joints")]
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }

        #endregion


        #region ELBOW/FOREARM: RANGE OF MOTION

        [Display(Name = "Show Initial")]
        public bool ShowInitial { get; set; }
        
        [Display(Name = "Show Current")]
        public bool ShowCurrent { get; set; }
        
        [Display(Name = "Show Goal")]
        public bool ShowGoal { get; set; }

        // Right Side - Flexion
        [Display(Name = "Flexion Initial AROM (Right)")]
        public string FlexionInitialAromRight { get; set; }
        
        [Display(Name = "Flexion Initial PROM (Right)")]
        public string FlexionInitialPromRight { get; set; }
        
        [Display(Name = "Flexion Initial Strength (Right)")]
        public string FlexionInitialStrengthRight { get; set; }

        [Display(Name = "Flexion Current AROM (Right)")]
        public string FlexionCurrentAromRight { get; set; }
        
        [Display(Name = "Flexion Current PROM (Right)")]
        public string FlexionCurrentPromRight { get; set; }
        
        [Display(Name = "Flexion Current Strength (Right)")]
        public string FlexionCurrentStrengthRight { get; set; }

        [Display(Name = "Flexion Goal AROM (Right)")]
        public string FlexionGoalAromRight { get; set; }
        
        [Display(Name = "Flexion Goal PROM (Right)")]
        public string FlexionGoalPromRight { get; set; }
        
        [Display(Name = "Flexion Goal Strength (Right)")]
        public string FlexionGoalStrengthRight { get; set; }

        // Right Side - Extension
        [Display(Name = "Extension Initial AROM (Right)")]
        public string ExtensionInitialAromRight { get; set; }
        
        [Display(Name = "Extension Initial PROM (Right)")]
        public string ExtensionInitialPromRight { get; set; }
        
        [Display(Name = "Extension Initial Strength (Right)")]
        public string ExtensionInitialStrengthRight { get; set; }

        [Display(Name = "Extension Current AROM (Right)")]
        public string ExtensionCurrentAromRight { get; set; }
        
        [Display(Name = "Extension Current PROM (Right)")]
        public string ExtensionCurrentPromRight { get; set; }
        
        [Display(Name = "Extension Current Strength (Right)")]
        public string ExtensionCurrentStrengthRight { get; set; }

        [Display(Name = "Extension Goal AROM (Right)")]
        public string ExtensionGoalAromRight { get; set; }
        
        [Display(Name = "Extension Goal PROM (Right)")]
        public string ExtensionGoalPromRight { get; set; }
        
        [Display(Name = "Extension Goal Strength (Right)")]
        public string ExtensionGoalStrengthRight { get; set; }

        // Right Side - Supination
        [Display(Name = "Supination Initial AROM (Right)")]
        public string SupinationInitialAromRight { get; set; }
        
        [Display(Name = "Supination Initial PROM (Right)")]
        public string SupinationInitialPromRight { get; set; }
        
        [Display(Name = "Supination Initial Strength (Right)")]
        public string SupinationInitialStrengthRight { get; set; }

        [Display(Name = "Supination Current AROM (Right)")]
        public string SupinationCurrentAromRight { get; set; }
        
        [Display(Name = "Supination Current PROM (Right)")]
        public string SupinationCurrentPromRight { get; set; }
        
        [Display(Name = "Supination Current Strength (Right)")]
        public string SupinationCurrentStrengthRight { get; set; }

        [Display(Name = "Supination Goal AROM (Right)")]
        public string SupinationGoalAromRight { get; set; }
        
        [Display(Name = "Supination Goal PROM (Right)")]
        public string SupinationGoalPromRight { get; set; }
        
        [Display(Name = "Supination Goal Strength (Right)")]
        public string SupinationGoalStrengthRight { get; set; }

        // Right Side - Pronation
        [Display(Name = "Pronation Initial AROM (Right)")]
        public string PronationInitialAromRight { get; set; }
        
        [Display(Name = "Pronation Initial PROM (Right)")]
        public string PronationInitialPromRight { get; set; }
        
        [Display(Name = "Pronation Initial Strength (Right)")]
        public string PronationInitialStrengthRight { get; set; }

        [Display(Name = "Pronation Current AROM (Right)")]
        public string PronationCurrentAromRight { get; set; }
        
        [Display(Name = "Pronation Current PROM (Right)")]
        public string PronationCurrentPromRight { get; set; }
        
        [Display(Name = "Pronation Current Strength (Right)")]
        public string PronationCurrentStrengthRight { get; set; }

        [Display(Name = "Pronation Goal AROM (Right)")]
        public string PronationGoalAromRight { get; set; }
        
        [Display(Name = "Pronation Goal PROM (Right)")]
        public string PronationGoalPromRight { get; set; }
        
        [Display(Name = "Pronation Goal Strength (Right)")]
        public string PronationGoalStrengthRight { get; set; }

        // Left Side - Flexion
        [Display(Name = "Flexion Initial AROM (Left)")]
        public string FlexionInitialAromLeft { get; set; }
        
        [Display(Name = "Flexion Initial PROM (Left)")]
        public string FlexionInitialPromLeft { get; set; }
        
        [Display(Name = "Flexion Initial Strength (Left)")]
        public string FlexionInitialStrengthLeft { get; set; }

        [Display(Name = "Flexion Current AROM (Left)")]
        public string FlexionCurrentAromLeft { get; set; }
        
        [Display(Name = "Flexion Current PROM (Left)")]
        public string FlexionCurrentPromLeft { get; set; }
        
        [Display(Name = "Flexion Current Strength (Left)")]
        public string FlexionCurrentStrengthLeft { get; set; }

        [Display(Name = "Flexion Goal AROM (Left)")]
        public string FlexionGoalAromLeft { get; set; }
        
        [Display(Name = "Flexion Goal PROM (Left)")]
        public string FlexionGoalPromLeft { get; set; }
        
        [Display(Name = "Flexion Goal Strength (Left)")]
        public string FlexionGoalStrengthLeft { get; set; }

        // Left Side - Extension
        [Display(Name = "Extension Initial AROM (Left)")]
        public string ExtensionInitialAromLeft { get; set; }
        
        [Display(Name = "Extension Initial PROM (Left)")]
        public string ExtensionInitialPromLeft { get; set; }
        
        [Display(Name = "Extension Initial Strength (Left)")]
        public string ExtensionInitialStrengthLeft { get; set; }

        [Display(Name = "Extension Current AROM (Left)")]
        public string ExtensionCurrentAromLeft { get; set; }
        
        [Display(Name = "Extension Current PROM (Left)")]
        public string ExtensionCurrentPromLeft { get; set; }
        
        [Display(Name = "Extension Current Strength (Left)")]
        public string ExtensionCurrentStrengthLeft { get; set; }

        [Display(Name = "Extension Goal AROM (Left)")]
        public string ExtensionGoalAromLeft { get; set; }
        
        [Display(Name = "Extension Goal PROM (Left)")]
        public string ExtensionGoalPromLeft { get; set; }
        
        [Display(Name = "Extension Goal Strength (Left)")]
        public string ExtensionGoalStrengthLeft { get; set; }

        // Left Side - Supination
        [Display(Name = "Supination Initial AROM (Left)")]
        public string SupinationInitialAromLeft { get; set; }
        
        [Display(Name = "Supination Initial PROM (Left)")]
        public string SupinationInitialPromLeft { get; set; }
        
        [Display(Name = "Supination Initial Strength (Left)")]
        public string SupinationInitialStrengthLeft { get; set; }

        [Display(Name = "Supination Current AROM (Left)")]
        public string SupinationCurrentAromLeft { get; set; }
        public string SupinationCurrentPromLeft { get; set; }
        public string SupinationCurrentStrengthLeft { get; set; }

        public string SupinationGoalAromLeft { get; set; }
        public string SupinationGoalPromLeft { get; set; }
        public string SupinationGoalStrengthLeft { get; set; }

        public string PronationInitialAromLeft { get; set; }
        public string PronationInitialPromLeft { get; set; }
        public string PronationInitialStrengthLeft { get; set; }

        public string PronationCurrentAromLeft { get; set; }
        public string PronationCurrentPromLeft { get; set; }
        public string PronationCurrentStrengthLeft { get; set; }

        public string PronationGoalAromLeft { get; set; }
        public string PronationGoalPromLeft { get; set; }
        public string PronationGoalStrengthLeft { get; set; }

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
        [Display(Name = "Supination Initial AROM Right Inherited")]
        public bool SupinationInitialAromRightInherited { get; set; }
        [Display(Name = "Supination Initial PROM Right Inherited")]
        public bool SupinationInitialPromRightInherited { get; set; }
        [Display(Name = "Supination Initial Strength Right Inherited")]
        public bool SupinationInitialStrengthRightInherited { get; set; }
        [Display(Name = "Pronation Initial AROM Right Inherited")]
        public bool PronationInitialAromRightInherited { get; set; }
        [Display(Name = "Pronation Initial PROM Right Inherited")]
        public bool PronationInitialPromRightInherited { get; set; }
        [Display(Name = "Pronation Initial Strength Right Inherited")]
        public bool PronationInitialStrengthRightInherited { get; set; }
        [Display(Name = "Supination Initial AROM Left Inherited")]
        public bool SupinationInitialAromLeftInherited { get; set; }
        [Display(Name = "Supination Initial PROM Left Inherited")]
        public bool SupinationInitialPromLeftInherited { get; set; }
        [Display(Name = "Supination Initial Strength Left Inherited")]
        public bool SupinationInitialStrengthLeftInherited { get; set; }
        [Display(Name = "Pronation Initial AROM Left Inherited")]
        public bool PronationInitialAromLeftInherited { get; set; }
        [Display(Name = "Pronation Initial PROM Left Inherited")]
        public bool PronationInitialPromLeftInherited { get; set; }
        [Display(Name = "Pronation Initial Strength Left Inherited")]
        public bool PronationInitialStrengthLeftInherited { get; set; }

        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this elbow/forearm document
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
                            MovementName = "Supination",
                            Side = MovementSide.Right,
                            InitialArom = this.SupinationInitialAromRight,
                            InitialProm = this.SupinationInitialPromRight,
                            InitialStrength = this.SupinationInitialStrengthRight,
                            CurrentArom = this.SupinationCurrentAromRight,
                            CurrentProm = this.SupinationCurrentPromRight,
                            CurrentStrength = this.SupinationCurrentStrengthRight,
                            GoalArom = this.SupinationGoalAromRight,
                            GoalProm = this.SupinationGoalPromRight,
                            GoalStrength = this.SupinationGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Pronation",
                            Side = MovementSide.Right,
                            InitialArom = this.PronationInitialAromRight,
                            InitialProm = this.PronationInitialPromRight,
                            InitialStrength = this.PronationInitialStrengthRight,
                            CurrentArom = this.PronationCurrentAromRight,
                            CurrentProm = this.PronationCurrentPromRight,
                            CurrentStrength = this.PronationCurrentStrengthRight,
                            GoalArom = this.PronationGoalAromRight,
                            GoalProm = this.PronationGoalPromRight,
                            GoalStrength = this.PronationGoalStrengthRight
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
                            MovementName = "Supination",
                            Side = MovementSide.Left,
                            InitialArom = this.SupinationInitialAromLeft,
                            InitialProm = this.SupinationInitialPromLeft,
                            InitialStrength = this.SupinationInitialStrengthLeft,
                            CurrentArom = this.SupinationCurrentAromLeft,
                            CurrentProm = this.SupinationCurrentPromLeft,
                            CurrentStrength = this.SupinationCurrentStrengthLeft,
                            GoalArom = this.SupinationGoalAromLeft,
                            GoalProm = this.SupinationGoalPromLeft,
                            GoalStrength = this.SupinationGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Pronation",
                            Side = MovementSide.Left,
                            InitialArom = this.PronationInitialAromLeft,
                            InitialProm = this.PronationInitialPromLeft,
                            InitialStrength = this.PronationInitialStrengthLeft,
                            CurrentArom = this.PronationCurrentAromLeft,
                            CurrentProm = this.PronationCurrentPromLeft,
                            CurrentStrength = this.PronationCurrentStrengthLeft,
                            GoalArom = this.PronationGoalAromLeft,
                            GoalProm = this.PronationGoalPromLeft,
                            GoalStrength = this.PronationGoalStrengthLeft
                        }
                    }
                };
            }
        }

        #endregion


        #region ELBOW/FOREARM: EDEMA & SPECIAL TESTS
        [Display(Name = "Special Tests")]
        public List<SpecialTestModel> SpecialTests { get; set; }
        #endregion

        public ElbowForearmDocumentModel()
        {
            #region ELBOW/FOREARM: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            #endregion


            #region ELBOW/FOREARM: RANGE OF MOTION

            #endregion


            #region ELBOW/FOREARM: EDEMA & SPECIAL TESTS
            SpecialTests = new List<SpecialTestModel>();
            #endregion
        }
    }
}
