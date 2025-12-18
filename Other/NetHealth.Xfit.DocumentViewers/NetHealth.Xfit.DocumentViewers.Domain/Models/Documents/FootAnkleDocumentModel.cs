using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FootAnkleDocumentModel : BaseDocumentModel, IRangeOfMotionDocument
    {
        public int? FootAnkleId { get; set; }
        #region FOOT/ANKLE: OVERVIEW

        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }
        
        [Display(Name = "Plantar Pressure")]
        public string PlantarPressure { get; set; }
        
        [Display(Name = "Orthosis")]
        public string Orthosis { get; set; }
        
        [Display(Name = "Orthosis None")]
        public bool OrthosisNone { get; set; }
        
        [Display(Name = "Orthosis Left Foot")]
        public bool OrthosisLeftFoot { get; set; }
        
        [Display(Name = "Orthosis Right Foot")]
        public bool OrthosisRightFoot { get; set; }

        #endregion


        #region FOOT/ANKLE: RANGE OF MOTION

        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }

        [Display(Name = "Ankle Dorsiflexion Initial Strength Right")]
        public string AnkleDorsiflexionInitialStrengthRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Initial AROM Right")]
        public string AnkleDorsiflexionInitialAromRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Initial PROM Right")]
        public string AnkleDorsiflexionInitialPromRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current Strength Right")]
        public string AnkleDorsiflexionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current AROM Right")]
        public string AnkleDorsiflexionCurrentAromRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current PROM Right")]
        public string AnkleDorsiflexionCurrentPromRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal Strength Right")]
        public string AnkleDorsiflexionGoalStrengthRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal AROM Right")]
        public string AnkleDorsiflexionGoalAromRight { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal PROM Right")]
        public string AnkleDorsiflexionGoalPromRight { get; set; }

        [Display(Name = "Ankle Plantarflexion Initial Strength Right")]
        public string AnklePlantarflexionInitialStrengthRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Initial AROM Right")]
        public string AnklePlantarflexionInitialAromRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Initial PROM Right")]
        public string AnklePlantarflexionInitialPromRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current Strength Right")]
        public string AnklePlantarflexionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current AROM Right")]
        public string AnklePlantarflexionCurrentAromRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current PROM Right")]
        public string AnklePlantarflexionCurrentPromRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal Strength Right")]
        public string AnklePlantarflexionGoalStrengthRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal AROM Right")]
        public string AnklePlantarflexionGoalAromRight { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal PROM Right")]
        public string AnklePlantarflexionGoalPromRight { get; set; }

        [Display(Name = "Ankle Eversion Initial Strength Right")]
        public string AnkleEversionInitialStrengthRight { get; set; }
        
        [Display(Name = "Ankle Eversion Initial AROM Right")]
        public string AnkleEversionInitialAromRight { get; set; }
        
        [Display(Name = "Ankle Eversion Initial PROM Right")]
        public string AnkleEversionInitialPromRight { get; set; }
        
        [Display(Name = "Ankle Eversion Current Strength Right")]
        public string AnkleEversionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Ankle Eversion Current AROM Right")]
        public string AnkleEversionCurrentAromRight { get; set; }
        
        [Display(Name = "Ankle Eversion Current PROM Right")]
        public string AnkleEversionCurrentPromRight { get; set; }
        
        [Display(Name = "Ankle Eversion Goal Strength Right")]
        public string AnkleEversionGoalStrengthRight { get; set; }
        
        [Display(Name = "Ankle Eversion Goal AROM Right")]
        public string AnkleEversionGoalAromRight { get; set; }
        
        [Display(Name = "Ankle Eversion Goal PROM Right")]
        public string AnkleEversionGoalPromRight { get; set; }

        [Display(Name = "Ankle Inversion Initial Strength Right")]
        public string AnkleInversionInitialStrengthRight { get; set; }
        
        [Display(Name = "Ankle Inversion Initial AROM Right")]
        public string AnkleInversionInitialAromRight { get; set; }
        
        [Display(Name = "Ankle Inversion Initial PROM Right")]
        public string AnkleInversionInitialPromRight { get; set; }
        
        [Display(Name = "Ankle Inversion Current Strength Right")]
        public string AnkleInversionCurrentStrengthRight { get; set; }
        
        [Display(Name = "Ankle Inversion Current AROM Right")]
        public string AnkleInversionCurrentAromRight { get; set; }
        
        [Display(Name = "Ankle Inversion Current PROM Right")]
        public string AnkleInversionCurrentPromRight { get; set; }
        
        [Display(Name = "Ankle Inversion Goal Strength Right")]
        public string AnkleInversionGoalStrengthRight { get; set; }
        
        [Display(Name = "Ankle Inversion Goal AROM Right")]
        public string AnkleInversionGoalAromRight { get; set; }
        
        [Display(Name = "Ankle Inversion Goal PROM Right")]
        public string AnkleInversionGoalPromRight { get; set; }

        [Display(Name = "Ankle Dorsiflexion Initial Strength Left")]
        public string AnkleDorsiflexionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Initial AROM Left")]
        public string AnkleDorsiflexionInitialAromLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Initial PROM Left")]
        public string AnkleDorsiflexionInitialPromLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current Strength Left")]
        public string AnkleDorsiflexionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current AROM Left")]
        public string AnkleDorsiflexionCurrentAromLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Current PROM Left")]
        public string AnkleDorsiflexionCurrentPromLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal Strength Left")]
        public string AnkleDorsiflexionGoalStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal AROM Left")]
        public string AnkleDorsiflexionGoalAromLeft { get; set; }
        
        [Display(Name = "Ankle Dorsiflexion Goal PROM Left")]
        public string AnkleDorsiflexionGoalPromLeft { get; set; }

        [Display(Name = "Ankle Plantarflexion Initial Strength Left")]
        public string AnklePlantarflexionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Initial AROM Left")]
        public string AnklePlantarflexionInitialAromLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Initial PROM Left")]
        public string AnklePlantarflexionInitialPromLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current Strength Left")]
        public string AnklePlantarflexionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current AROM Left")]
        public string AnklePlantarflexionCurrentAromLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Current PROM Left")]
        public string AnklePlantarflexionCurrentPromLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal Strength Left")]
        public string AnklePlantarflexionGoalStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal AROM Left")]
        public string AnklePlantarflexionGoalAromLeft { get; set; }
        
        [Display(Name = "Ankle Plantarflexion Goal PROM Left")]
        public string AnklePlantarflexionGoalPromLeft { get; set; }

        [Display(Name = "Ankle Eversion Initial Strength Left")]
        public string AnkleEversionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Initial AROM Left")]
        public string AnkleEversionInitialAromLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Initial PROM Left")]
        public string AnkleEversionInitialPromLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Current Strength Left")]
        public string AnkleEversionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Current AROM Left")]
        public string AnkleEversionCurrentAromLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Current PROM Left")]
        public string AnkleEversionCurrentPromLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Goal Strength Left")]
        public string AnkleEversionGoalStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Goal AROM Left")]
        public string AnkleEversionGoalAromLeft { get; set; }
        
        [Display(Name = "Ankle Eversion Goal PROM Left")]
        public string AnkleEversionGoalPromLeft { get; set; }

        [Display(Name = "Ankle Inversion Initial Strength Left")]
        public string AnkleInversionInitialStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Initial AROM Left")]
        public string AnkleInversionInitialAromLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Initial PROM Left")]
        public string AnkleInversionInitialPromLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Current Strength Left")]
        public string AnkleInversionCurrentStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Current AROM Left")]
        public string AnkleInversionCurrentAromLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Current PROM Left")]
        public string AnkleInversionCurrentPromLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Goal Strength Left")]
        public string AnkleInversionGoalStrengthLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Goal AROM Left")]
        public string AnkleInversionGoalAromLeft { get; set; }
        
        [Display(Name = "Ankle Inversion Goal PROM Left")]
        public string AnkleInversionGoalPromLeft { get; set; }

        public bool AnkleDorsiflexionInitialStrengthRightInherited { get; set; }
        public bool AnkleDorsiflexionInitialAromRightInherited { get; set; }
        public bool AnkleDorsiflexionInitialPromRightInherited { get; set; }
        public bool AnklePlantarflexionInitialStrengthRightInherited { get; set; }
        public bool AnklePlantarflexionInitialAromRightInherited { get; set; }
        public bool AnklePlantarflexionInitialPromRightInherited { get; set; }
        public bool AnkleEversionInitialStrengthRightInherited { get; set; }
        public bool AnkleEversionInitialAromRightInherited { get; set; }
        public bool AnkleEversionInitialPromRightInherited { get; set; }
        public bool AnkleInversionInitialStrengthRightInherited { get; set; }
        public bool AnkleInversionInitialAromRightInherited { get; set; }
        public bool AnkleInversionInitialPromRightInherited { get; set; }
        public bool AnkleDorsiflexionInitialStrengthLeftInherited { get; set; }
        public bool AnkleDorsiflexionInitialAromLeftInherited { get; set; }
        public bool AnkleDorsiflexionInitialPromLeftInherited { get; set; }
        public bool AnklePlantarflexionInitialStrengthLeftInherited { get; set; }
        public bool AnklePlantarflexionInitialAromLeftInherited { get; set; }
        public bool AnklePlantarflexionInitialPromLeftInherited { get; set; }
        public bool AnkleEversionInitialStrengthLeftInherited { get; set; }
        public bool AnkleEversionInitialAromLeftInherited { get; set; }
        public bool AnkleEversionInitialPromLeftInherited { get; set; }
        public bool AnkleInversionInitialStrengthLeftInherited { get; set; }
        public bool AnkleInversionInitialAromLeftInherited { get; set; }
        public bool AnkleInversionInitialPromLeftInherited { get; set; }

        [Display(Name = "Foot Supination PROM Right")]
        public string FootSupinationPromRight { get; set; }
        
        [Display(Name = "Foot Supination PROM Left")]
        public string FootSupinationPromLeft { get; set; }
        
        [Display(Name = "Foot Supination End Feel")]
        public string FootSupinationEndFeel { get; set; }
        
        [Display(Name = "Foot Pronation PROM Right")]
        public string FootPronationPromRight { get; set; }
        
        [Display(Name = "Foot Pronation PROM Left")]
        public string FootPronationPromLeft { get; set; }
        
        [Display(Name = "Foot Pronation End Feel")]
        public string FootPronationEndFeel { get; set; }
        
        [Display(Name = "Foot Calcaneal Inversion PROM Right")]
        public string FootCalcanealInversionPromRight { get; set; }
        
        [Display(Name = "Foot Calcaneal Inversion PROM Left")]
        public string FootCalcanealInversionPromLeft { get; set; }
        
        [Display(Name = "Foot Calcaneal Inversion End Feel")]
        public string FootCalcanealInversionEndFeel { get; set; }
        
        [Display(Name = "Foot Calcaneal Eversion PROM Right")]
        public string FootCalcanealEversionPromRight { get; set; }
        
        [Display(Name = "Foot Calcaneal Eversion PROM Left")]
        public string FootCalcanealEversionPromLeft { get; set; }
        
        [Display(Name = "Foot Calcaneal Eversion End Feel")]
        public string FootCalcanealEversionEndFeel { get; set; }
        
        [Display(Name = "Forefoot on Hindfoot in Subtalar Neutral PROM Right")]
        public string FootForefootOnHindfootInSubtalarNeutralPromRight { get; set; }
        
        [Display(Name = "Forefoot on Hindfoot in Subtalar Neutral PROM Left")]
        public string FootForefootOnHindfootInSubtalarNeutralPromLeft { get; set; }
        
        [Display(Name = "Forefoot on Hindfoot in Subtalar Neutral End Feel")]
        public string FootForefootOnHindfootInSubtalarNeutralEndFeel { get; set; }
        
        [Display(Name = "Great Toe Extension PROM Right")]
        public string FootGreatToeExtensionPromRight { get; set; }
        
        [Display(Name = "Great Toe Extension PROM Left")]
        public string FootGreatToeExtensionPromLeft { get; set; }
        
        [Display(Name = "Great Toe Extension End Feel")]
        public string FootGreatToeExtensionEndFeel { get; set; }

        [Display(Name = "Ankle, Foot and Toe Range of Motion, and Strength Comments")]
        public string RangeOfMotionComments { get; set; }
        
        /// <summary>
        /// Gets the range of motion view model for this foot/ankle document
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
                            MovementName = "Dorsiflexion",
                            Side = MovementSide.Right,
                            InitialArom = this.AnkleDorsiflexionInitialAromRight,
                            InitialProm = this.AnkleDorsiflexionInitialPromRight,
                            InitialStrength = this.AnkleDorsiflexionInitialStrengthRight,
                            CurrentArom = this.AnkleDorsiflexionCurrentAromRight,
                            CurrentProm = this.AnkleDorsiflexionCurrentPromRight,
                            CurrentStrength = this.AnkleDorsiflexionCurrentStrengthRight,
                            GoalArom = this.AnkleDorsiflexionGoalAromRight,
                            GoalProm = this.AnkleDorsiflexionGoalPromRight,
                            GoalStrength = this.AnkleDorsiflexionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Plantarflexion",
                            Side = MovementSide.Right,
                            InitialArom = this.AnklePlantarflexionInitialAromRight,
                            InitialProm = this.AnklePlantarflexionInitialPromRight,
                            InitialStrength = this.AnklePlantarflexionInitialStrengthRight,
                            CurrentArom = this.AnklePlantarflexionCurrentAromRight,
                            CurrentProm = this.AnklePlantarflexionCurrentPromRight,
                            CurrentStrength = this.AnklePlantarflexionCurrentStrengthRight,
                            GoalArom = this.AnklePlantarflexionGoalAromRight,
                            GoalProm = this.AnklePlantarflexionGoalPromRight,
                            GoalStrength = this.AnklePlantarflexionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Eversion",
                            Side = MovementSide.Right,
                            InitialArom = this.AnkleEversionInitialAromRight,
                            InitialProm = this.AnkleEversionInitialPromRight,
                            InitialStrength = this.AnkleEversionInitialStrengthRight,
                            CurrentArom = this.AnkleEversionCurrentAromRight,
                            CurrentProm = this.AnkleEversionCurrentPromRight,
                            CurrentStrength = this.AnkleEversionCurrentStrengthRight,
                            GoalArom = this.AnkleEversionGoalAromRight,
                            GoalProm = this.AnkleEversionGoalPromRight,
                            GoalStrength = this.AnkleEversionGoalStrengthRight
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Inversion",
                            Side = MovementSide.Right,
                            InitialArom = this.AnkleInversionInitialAromRight,
                            InitialProm = this.AnkleInversionInitialPromRight,
                            InitialStrength = this.AnkleInversionInitialStrengthRight,
                            CurrentArom = this.AnkleInversionCurrentAromRight,
                            CurrentProm = this.AnkleInversionCurrentPromRight,
                            CurrentStrength = this.AnkleInversionCurrentStrengthRight,
                            GoalArom = this.AnkleInversionGoalAromRight,
                            GoalProm = this.AnkleInversionGoalPromRight,
                            GoalStrength = this.AnkleInversionGoalStrengthRight
                        },
                        // Left side movements
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Dorsiflexion",
                            Side = MovementSide.Left,
                            InitialArom = this.AnkleDorsiflexionInitialAromLeft,
                            InitialProm = this.AnkleDorsiflexionInitialPromLeft,
                            InitialStrength = this.AnkleDorsiflexionInitialStrengthLeft,
                            CurrentArom = this.AnkleDorsiflexionCurrentAromLeft,
                            CurrentProm = this.AnkleDorsiflexionCurrentPromLeft,
                            CurrentStrength = this.AnkleDorsiflexionCurrentStrengthLeft,
                            GoalArom = this.AnkleDorsiflexionGoalAromLeft,
                            GoalProm = this.AnkleDorsiflexionGoalPromLeft,
                            GoalStrength = this.AnkleDorsiflexionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Plantarflexion",
                            Side = MovementSide.Left,
                            InitialArom = this.AnklePlantarflexionInitialAromLeft,
                            InitialProm = this.AnklePlantarflexionInitialPromLeft,
                            InitialStrength = this.AnklePlantarflexionInitialStrengthLeft,
                            CurrentArom = this.AnklePlantarflexionCurrentAromLeft,
                            CurrentProm = this.AnklePlantarflexionCurrentPromLeft,
                            CurrentStrength = this.AnklePlantarflexionCurrentStrengthLeft,
                            GoalArom = this.AnklePlantarflexionGoalAromLeft,
                            GoalProm = this.AnklePlantarflexionGoalPromLeft,
                            GoalStrength = this.AnklePlantarflexionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Eversion",
                            Side = MovementSide.Left,
                            InitialArom = this.AnkleEversionInitialAromLeft,
                            InitialProm = this.AnkleEversionInitialPromLeft,
                            InitialStrength = this.AnkleEversionInitialStrengthLeft,
                            CurrentArom = this.AnkleEversionCurrentAromLeft,
                            CurrentProm = this.AnkleEversionCurrentPromLeft,
                            CurrentStrength = this.AnkleEversionCurrentStrengthLeft,
                            GoalArom = this.AnkleEversionGoalAromLeft,
                            GoalProm = this.AnkleEversionGoalPromLeft,
                            GoalStrength = this.AnkleEversionGoalStrengthLeft
                        },
                        new RangeOfMotionMovementData
                        {
                            MovementName = "Inversion",
                            Side = MovementSide.Left,
                            InitialArom = this.AnkleInversionInitialAromLeft,
                            InitialProm = this.AnkleInversionInitialPromLeft,
                            InitialStrength = this.AnkleInversionInitialStrengthLeft,
                            CurrentArom = this.AnkleInversionCurrentAromLeft,
                            CurrentProm = this.AnkleInversionCurrentPromLeft,
                            CurrentStrength = this.AnkleInversionCurrentStrengthLeft,
                            GoalArom = this.AnkleInversionGoalAromLeft,
                            GoalProm = this.AnkleInversionGoalPromLeft,
                            GoalStrength = this.AnkleInversionGoalStrengthLeft
                        }
                    }
                };
            }
        }

        #endregion


        #region FOOT/ANKLE: SPECIAL TEST AND MEASURES
        
        [Display(Name = "Stance Unit")]
        public string StanceUnit { get; set; }
        
        [Display(Name = "Base of Support")]
        public string BaseOfSupport { get; set; }
        
        [Display(Name = "Calcaneal Resting Position Right")]
        public float? CalcanealRestingPositionRight { get; set; }
        
        [Display(Name = "Calcaneal Resting Position Left")]
        public float? CalcanealRestingPositionLeft { get; set; }
        
        [Display(Name = "Tibial Varum in Stance Right")]
        public float? TibialVaruminStanceRight { get; set; }
        
        [Display(Name = "Tibial Varum in Stance Left")]
        public float? TibialVaruminStanceLeft { get; set; }
        
        [Display(Name = "Relaxed Eversion Angle Right")]
        public float? RelaxedEversionAngleRight { get; set; }
        
        [Display(Name = "Relaxed Eversion Angle Left")]
        public float? RelaxedEversionAngleLeft { get; set; }
        
        [Display(Name = "Foot During Stance Comments")]
        public string StanceComments { get; set; }
        
        [Display(Name = "Foot During Gait")]
        public bool CalcaneusinNeutral { get; set; }
        
        [Display(Name = "Over Pronation of Forefoot")]
        public bool OverPronationofForefoot { get; set; }
        
        [Display(Name = "Weight is Posterior")]
        public bool WeightisPosterior { get; set; }
        
        [Display(Name = "Supination of Forefoot")]
        public bool SupinationofForefoot { get; set; }
        
        [Display(Name = "Foot During Ambulation Or Running Comments")]
        public string RunningComments { get; set; }
        
        [Display(Name = "Edema Unit")]
        public string EdemaUnit { get; set; }
        
        [Display(Name = "Figure 8 Measurement Right")]
        public float? Figure8MeasurementRight { get; set; }
        
        [Display(Name = "Figure 8 Measurement Left")]
        public float? Figure8MeasurementLeft { get; set; }
        
        [Display(Name = "Figure 8 Difference")]
        public float? Figure8Difference { get; set; }
        
        [Display(Name = "Metatarsal Phalangeal Girth Right")]
        public float? MetatarsalPhalangealGirthRight { get; set; }
        
        [Display(Name = "Metatarsal Phalangeal Girth Left")]
        public float? MetatarsalPhalangealGirthLeft { get; set; }
        
        [Display(Name = "Metatarsal Phalangeal Girth Difference")]
        public float? MetatarsalPhalangealGirthDiff { get; set; }
        
        [Display(Name = "Edema Comments")]
        public string EdemaComments { get; set; }
        
        [Display(Name = "Posterior Tibial Artery Pulse")]
        public float? PosteriorTibialArteryPulse { get; set; }
        
        [Display(Name = "Posterior Tibial Artery Pulse Text")]
        public string PosteriorTibialArteryPulseText { get; set; }
        
        [Display(Name = "Dorsalis Pedis Artery Pulse")]
        public float? DorsalisPedisArteryPulse { get; set; }
        
        [Display(Name = "Dorsalis Pedis Artery Pulse Text")]
        public string DorsalisPedisArteryPulseText { get; set; }
        
        public List<SpecialTestModel> SpecialTests { get; set; }

        #endregion

        public FootAnkleDocumentModel()
        {
            #region FOOT/ANKLE: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            PlantarPressure = string.Empty;
            Orthosis = string.Empty;
            #endregion


            #region FOOT/ANKLE: RANGE OF MOTION

            #endregion


            #region FOOT/ANKLE: SPECIAL TEST AND MEASURES
            StanceComments = string.Empty;
            RunningComments = string.Empty;
            EdemaComments = string.Empty;
            PosteriorTibialArteryPulseText = string.Empty;
            DorsalisPedisArteryPulseText = string.Empty;
            SpecialTests = new List<SpecialTestModel>();
            #endregion
        }
    }
}
