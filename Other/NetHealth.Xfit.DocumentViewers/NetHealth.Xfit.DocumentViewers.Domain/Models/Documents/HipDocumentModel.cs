using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HipDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        [Display(Name = "Hip ID")]
        public int? HipId { get; set; }
        
        #region HIP: OVERVIEW

        [Display(Name = "Associated Joint(s) Screened")]
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }

        #endregion


        #region HIP: RANGE OF MOTION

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

        [Display(Name = "Abduction Initial AROM Right")]
        public string AbductionInitialAromRight { get; set; }
        
        [Display(Name = "Abduction Initial PROM Right")]
        public string AbductionInitialPromRight { get; set; }
        
        [Display(Name = "Abduction Initial Strength Right")]
        public string AbductionInitialStrengthRight { get; set; }

        [Display(Name = "Abduction Current AROM Right")]
        public string AbductionCurrentAromRight { get; set; }
        
        [Display(Name = "Abduction Current PROM Right")]
        public string AbductionCurrentPromRight { get; set; }
        
        [Display(Name = "Abduction Current Strength Right")]
        public string AbductionCurrentStrengthRight { get; set; }

        [Display(Name = "Abduction Goal AROM Right")]
        public string AbductionGoalAromRight { get; set; }
        
        [Display(Name = "Abduction Goal PROM Right")]
        public string AbductionGoalPromRight { get; set; }
        
        [Display(Name = "Abduction Goal Strength Right")]
        public string AbductionGoalStrengthRight { get; set; }

        [Display(Name = "Adduction Initial AROM Right")]
        public string AdductionInitialAromRight { get; set; }
        
        [Display(Name = "Adduction Initial PROM Right")]
        public string AdductionInitialPromRight { get; set; }
        
        [Display(Name = "Adduction Initial Strength Right")]
        public string AdductionInitialStrengthRight { get; set; }

        [Display(Name = "Adduction Current AROM Right")]
        public string AdductionCurrentAromRight { get; set; }
        
        [Display(Name = "Adduction Current PROM Right")]
        public string AdductionCurrentPromRight { get; set; }
        
        [Display(Name = "Adduction Current Strength Right")]
        public string AdductionCurrentStrengthRight { get; set; }

        [Display(Name = "Adduction Goal AROM Right")]
        public string AdductionGoalAromRight { get; set; }
        
        [Display(Name = "Adduction Goal PROM Right")]
        public string AdductionGoalPromRight { get; set; }
        
        [Display(Name = "Adduction Goal Strength Right")]
        public string AdductionGoalStrengthRight { get; set; }

        [Display(Name = "External Rotation Initial AROM Right")]
        public string ExternalRotationInitialAromRight { get; set; }
        
        [Display(Name = "External Rotation Initial PROM Right")]
        public string ExternalRotationInitialPromRight { get; set; }
        
        [Display(Name = "External Rotation Initial Strength Right")]
        public string ExternalRotationInitialStrengthRight { get; set; }

        [Display(Name = "External Rotation Current AROM Right")]
        public string ExternalRotationCurrentAromRight { get; set; }
        
        [Display(Name = "External Rotation Current PROM Right")]
        public string ExternalRotationCurrentPromRight { get; set; }
        
        [Display(Name = "External Rotation Current Strength Right")]
        public string ExternalRotationCurrentStrengthRight { get; set; }

        [Display(Name = "External Rotation Goal AROM Right")]
        public string ExternalRotationGoalAromRight { get; set; }
        
        [Display(Name = "External Rotation Goal PROM Right")]
        public string ExternalRotationGoalPromRight { get; set; }
        
        [Display(Name = "External Rotation Goal Strength Right")]
        public string ExternalRotationGoalStrengthRight { get; set; }

        [Display(Name = "Internal Rotation Initial AROM Right")]
        public string InternalRotationInitialAromRight { get; set; }
        
        [Display(Name = "Internal Rotation Initial PROM Right")]
        public string InternalRotationInitialPromRight { get; set; }
        
        [Display(Name = "Internal Rotation Initial Strength Right")]
        public string InternalRotationInitialStrengthRight { get; set; }

        [Display(Name = "Internal Rotation Current AROM Right")]
        public string InternalRotationCurrentAromRight { get; set; }
        
        [Display(Name = "Internal Rotation Current PROM Right")]
        public string InternalRotationCurrentPromRight { get; set; }
        
        [Display(Name = "Internal Rotation Current Strength Right")]
        public string InternalRotationCurrentStrengthRight { get; set; }

        [Display(Name = "Internal Rotation Goal AROM Right")]
        public string InternalRotationGoalAromRight { get; set; }
        
        [Display(Name = "Internal Rotation Goal PROM Right")]
        public string InternalRotationGoalPromRight { get; set; }
        
        [Display(Name = "Internal Rotation Goal Strength Right")]
        public string InternalRotationGoalStrengthRight { get; set; }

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

        [Display(Name = "Abduction Initial AROM Left")]
        public string AbductionInitialAromLeft { get; set; }
        
        [Display(Name = "Abduction Initial PROM Left")]
        public string AbductionInitialPromLeft { get; set; }
        
        [Display(Name = "Abduction Initial Strength Left")]
        public string AbductionInitialStrengthLeft { get; set; }

        [Display(Name = "Abduction Current AROM Left")]
        public string AbductionCurrentAromLeft { get; set; }
        
        [Display(Name = "Abduction Current PROM Left")]
        public string AbductionCurrentPromLeft { get; set; }
        
        [Display(Name = "Abduction Current Strength Left")]
        public string AbductionCurrentStrengthLeft { get; set; }

        [Display(Name = "Abduction Goal AROM Left")]
        public string AbductionGoalAromLeft { get; set; }
        
        [Display(Name = "Abduction Goal PROM Left")]
        public string AbductionGoalPromLeft { get; set; }
        
        [Display(Name = "Abduction Goal Strength Left")]
        public string AbductionGoalStrengthLeft { get; set; }

        [Display(Name = "Adduction Initial AROM Left")]
        public string AdductionInitialAromLeft { get; set; }
        
        [Display(Name = "Adduction Initial PROM Left")]
        public string AdductionInitialPromLeft { get; set; }
        
        [Display(Name = "Adduction Initial Strength Left")]
        public string AdductionInitialStrengthLeft { get; set; }

        [Display(Name = "Adduction Current AROM Left")]
        public string AdductionCurrentAromLeft { get; set; }
        
        [Display(Name = "Adduction Current PROM Left")]
        public string AdductionCurrentPromLeft { get; set; }
        
        [Display(Name = "Adduction Current Strength Left")]
        public string AdductionCurrentStrengthLeft { get; set; }

        [Display(Name = "Adduction Goal AROM Left")]
        public string AdductionGoalAromLeft { get; set; }
        
        [Display(Name = "Adduction Goal PROM Left")]
        public string AdductionGoalPromLeft { get; set; }
        
        [Display(Name = "Adduction Goal Strength Left")]
        public string AdductionGoalStrengthLeft { get; set; }

        [Display(Name = "External Rotation Initial AROM Left")]
        public string ExternalRotationInitialAromLeft { get; set; }
        
        [Display(Name = "External Rotation Initial PROM Left")]
        public string ExternalRotationInitialPromLeft { get; set; }
        
        [Display(Name = "External Rotation Initial Strength Left")]
        public string ExternalRotationInitialStrengthLeft { get; set; }

        [Display(Name = "External Rotation Current AROM Left")]
        public string ExternalRotationCurrentAromLeft { get; set; }
        
        [Display(Name = "External Rotation Current PROM Left")]
        public string ExternalRotationCurrentPromLeft { get; set; }
        
        [Display(Name = "External Rotation Current Strength Left")]
        public string ExternalRotationCurrentStrengthLeft { get; set; }

        [Display(Name = "External Rotation Goal AROM Left")]
        public string ExternalRotationGoalAromLeft { get; set; }
        
        [Display(Name = "External Rotation Goal PROM Left")]
        public string ExternalRotationGoalPromLeft { get; set; }
        
        [Display(Name = "External Rotation Goal Strength Left")]
        public string ExternalRotationGoalStrengthLeft { get; set; }

        [Display(Name = "Internal Rotation Initial AROM Left")]
        public string InternalRotationInitialAromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Initial PROM Left")]
        public string InternalRotationInitialPromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Initial Strength Left")]
        public string InternalRotationInitialStrengthLeft { get; set; }

        [Display(Name = "Internal Rotation Current AROM Left")]
        public string InternalRotationCurrentAromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Current PROM Left")]
        public string InternalRotationCurrentPromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Current Strength Left")]
        public string InternalRotationCurrentStrengthLeft { get; set; }

        [Display(Name = "Internal Rotation Goal AROM Left")]
        public string InternalRotationGoalAromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Goal PROM Left")]
        public string InternalRotationGoalPromLeft { get; set; }
        
        [Display(Name = "Internal Rotation Goal Strength Left")]
        public string InternalRotationGoalStrengthLeft { get; set; }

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
        
        [Display(Name = "Abduction Initial AROM Right Inherited")]
        public bool AbductionInitialAromRightInherited { get; set; }
        
        [Display(Name = "Abduction Initial PROM Right Inherited")]
        public bool AbductionInitialPromRightInherited { get; set; }
        
        [Display(Name = "Abduction Initial Strength Right Inherited")]
        public bool AbductionInitialStrengthRightInherited { get; set; }
        
        [Display(Name = "Adduction Initial AROM Right Inherited")]
        public bool AdductionInitialAromRightInherited { get; set; }
        
        [Display(Name = "Adduction Initial PROM Right Inherited")]
        public bool AdductionInitialPromRightInherited { get; set; }
        
        [Display(Name = "Adduction Initial Strength Right Inherited")]
        public bool AdductionInitialStrengthRightInherited { get; set; }
        
        [Display(Name = "External Rotation Initial AROM Right Inherited")]
        public bool ExternalRotationInitialAromRightInherited { get; set; }
        
        [Display(Name = "External Rotation Initial PROM Right Inherited")]
        public bool ExternalRotationInitialPromRightInherited { get; set; }
        
        [Display(Name = "External Rotation Initial Strength Right Inherited")]
        public bool ExternalRotationInitialStrengthRightInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial AROM Right Inherited")]
        public bool InternalRotationInitialAromRightInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial PROM Right Inherited")]
        public bool InternalRotationInitialPromRightInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial Strength Right Inherited")]
        public bool InternalRotationInitialStrengthRightInherited { get; set; }
        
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
        
        [Display(Name = "Abduction Initial AROM Left Inherited")]
        public bool AbductionInitialAromLeftInherited { get; set; }
        
        [Display(Name = "Abduction Initial PROM Left Inherited")]
        public bool AbductionInitialPromLeftInherited { get; set; }
        
        [Display(Name = "Abduction Initial Strength Left Inherited")]
        public bool AbductionInitialStrengthLeftInherited { get; set; }
        
        [Display(Name = "Adduction Initial AROM Left Inherited")]
        public bool AdductionInitialAromLeftInherited { get; set; }
        
        [Display(Name = "Adduction Initial PROM Left Inherited")]
        public bool AdductionInitialPromLeftInherited { get; set; }
        
        [Display(Name = "Adduction Initial Strength Left Inherited")]
        public bool AdductionInitialStrengthLeftInherited { get; set; }
        
        [Display(Name = "External Rotation Initial AROM Left Inherited")]
        public bool ExternalRotationInitialAromLeftInherited { get; set; }
        
        [Display(Name = "External Rotation Initial PROM Left Inherited")]
        public bool ExternalRotationInitialPromLeftInherited { get; set; }
        
        [Display(Name = "External Rotation Initial Strength Left Inherited")]
        public bool ExternalRotationInitialStrengthLeftInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial AROM Left Inherited")]
        public bool InternalRotationInitialAromLeftInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial PROM Left Inherited")]
        public bool InternalRotationInitialPromLeftInherited { get; set; }
        
        [Display(Name = "Internal Rotation Initial Strength Left Inherited")]
        public bool InternalRotationInitialStrengthLeftInherited { get; set; }

        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this hip document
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
                            MovementName = "Adduction",
                            Side = MovementSide.Right,
                            InitialArom = this.AdductionInitialAromRight,
                            InitialProm = this.AdductionInitialPromRight,
                            InitialStrength = this.AdductionInitialStrengthRight,
                            CurrentArom = this.AdductionCurrentAromRight,
                            CurrentProm = this.AdductionCurrentPromRight,
                            CurrentStrength = this.AdductionCurrentStrengthRight,
                            GoalArom = this.AdductionGoalAromRight,
                            GoalProm = this.AdductionGoalPromRight,
                            GoalStrength = this.AdductionGoalStrengthRight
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
                            MovementName = "Adduction",
                            Side = MovementSide.Left,
                            InitialArom = this.AdductionInitialAromLeft,
                            InitialProm = this.AdductionInitialPromLeft,
                            InitialStrength = this.AdductionInitialStrengthLeft,
                            CurrentArom = this.AdductionCurrentAromLeft,
                            CurrentProm = this.AdductionCurrentPromLeft,
                            CurrentStrength = this.AdductionCurrentStrengthLeft,
                            GoalArom = this.AdductionGoalAromLeft,
                            GoalProm = this.AdductionGoalPromLeft,
                            GoalStrength = this.AdductionGoalStrengthLeft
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
                        }
                    }
                };
            }
        }

        #endregion


        #region HIP: EDEMA & SPECIAL TESTS
        [Display(Name = "Special Tests")]
        public List<SpecialTestModel> SpecialTests { get; set; }
        #endregion

        public HipDocumentModel()
        {
            #region HIP: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            #endregion


            #region HIP: RANGE OF MOTION

            #endregion


            #region HIP: EDEMA & SPECIAL TESTS
            SpecialTests = new List<SpecialTestModel>();
            #endregion
        }
    }
}
