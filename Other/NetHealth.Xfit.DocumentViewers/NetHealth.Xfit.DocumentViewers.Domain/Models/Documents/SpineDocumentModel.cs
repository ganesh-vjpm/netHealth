using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SpineDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Spine ID")]
        public int? SpineId { get; set; }

        #region Overview

        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }
        #endregion

        #region Range of motion / Strength

        public bool ShowInitial { get; set; }
        public bool ShowCurrent { get; set; }
        public bool ShowGoal { get; set; }
        public bool ShowRomCervical { get; set; }
        public bool ShowRomThoracic { get; set; }
        public bool ShowRomLumbar { get; set; }

        [Display(Name = "Cervical Flexion Initial AROM")]
        public string CervicalFlexionInitialArom { get; set; }
        
        [Display(Name = "Cervical Flexion Initial PROM")]
        public string CervicalFlexionInitialProm { get; set; }
        
        [Display(Name = "Cervical Flexion Current AROM")]
        public string CervicalFlexionCurrentArom { get; set; }
        
        [Display(Name = "Cervical Flexion Current PROM")]
        public string CervicalFlexionCurrentProm { get; set; }
        
        [Display(Name = "Cervical Flexion Goal AROM")]
        public string CervicalFlexionGoalArom { get; set; }
        
        [Display(Name = "Cervical Flexion Goal PROM")]
        public string CervicalFlexionGoalProm { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Initial AROM Right")]
        public string CervicalLateralFlexionInitialAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Initial PROM Right")]
        public string CervicalLateralFlexionInitialPromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Current AROM Right")]
        public string CervicalLateralFlexionCurrentAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Current PROM Right")]
        public string CervicalLateralFlexionCurrentPromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Goal AROM Right")]
        public string CervicalLateralFlexionGoalAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Flexion Goal PROM Right")]
        public string CervicalLateralFlexionGoalPromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Initial AROM Right")]
        public string CervicalLateralRotationInitialAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Initial PROM Right")]
        public string CervicalLateralRotationInitialPromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Current AROM Right")]
        public string CervicalLateralRotationCurrentAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Current PROM Right")]
        public string CervicalLateralRotationCurrentPromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Goal AROM Right")]
        public string CervicalLateralRotationGoalAromRight { get; set; }
        
        [Display(Name = "Cervical Lateral Rotation Goal PROM Right")]
        public string CervicalLateralRotationGoalPromRight { get; set; }
        
        [Display(Name = "Protraction Initial AROM")]
        public string ProtractionInitialArom { get; set; }
        
        [Display(Name = "Protraction Initial PROM")]
        public string ProtractionInitialProm { get; set; }
        
        [Display(Name = "Protraction Current AROM")]
        public string ProtractionCurrentArom { get; set; }
        
        [Display(Name = "Protraction Current PROM")]
        public string ProtractionCurrentProm { get; set; }
        [Display(Name = "Protraction Goal AROM")]
        public string ProtractionGoalArom { get; set; }
        [Display(Name = "Protraction Goal PROM")]
        public string ProtractionGoalProm { get; set; }
        [Display(Name = "Cervical Extension Initial AROM")]
        public string CervicalExtensionInitialArom { get; set; }
        [Display(Name = "Cervical Extension Initial PROM")]
        public string CervicalExtensionInitialProm { get; set; }
        [Display(Name = "Cervical Extension Current AROM")]
        public string CervicalExtensionCurrentArom { get; set; }
        [Display(Name = "Cervical Extension Current PROM")]
        public string CervicalExtensionCurrentProm { get; set; }
        [Display(Name = "Cervical Extension Goal AROM")]
        public string CervicalExtensionGoalArom { get; set; }
        [Display(Name = "Cervical Extension Goal PROM")]
        public string CervicalExtensionGoalProm { get; set; }
        [Display(Name = "Cervical Lateral Flexion Initial AROM Left")]
        public string CervicalLateralFlexionInitialAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Flexion Initial PROM Left")]
        public string CervicalLateralFlexionInitialPromLeft { get; set; }
        [Display(Name = "Cervical Lateral Flexion Current AROM Left")]
        public string CervicalLateralFlexionCurrentAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Flexion Current PROM Left")]
        public string CervicalLateralFlexionCurrentPromLeft { get; set; }
        [Display(Name = "Cervical Lateral Flexion Goal AROM Left")]
        public string CervicalLateralFlexionGoalAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Flexion Goal PROM Left")]
        public string CervicalLateralFlexionGoalPromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Initial AROM Left")]
        public string CervicalLateralRotationInitialAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Initial PROM Left")]
        public string CervicalLateralRotationInitialPromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Current AROM Left")]
        public string CervicalLateralRotationCurrentAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Current PROM Left")]
        public string CervicalLateralRotationCurrentPromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Goal AROM Left")]
        public string CervicalLateralRotationGoalAromLeft { get; set; }
        [Display(Name = "Cervical Lateral Rotation Goal PROM Left")]
        public string CervicalLateralRotationGoalPromLeft { get; set; }
        [Display(Name = "Retraction Initial AROM")]
        public string RetractionInitialArom { get; set; }
        [Display(Name = "Retraction Initial PROM")]
        public string RetractionInitialProm { get; set; }
        [Display(Name = "Retraction Current AROM")]
        public string RetractionCurrentArom { get; set; }
        [Display(Name = "Retraction Current PROM")]
        public string RetractionCurrentProm { get; set; }
        [Display(Name = "Retraction Goal AROM")]
        public string RetractionGoalArom { get; set; }
        [Display(Name = "Retraction Goal PROM")]
        public string RetractionGoalProm { get; set; }

        [Display(Name = "Thoracic Flexion Initial AROM")]
        public string ThoracicFlexionInitialArom { get; set; }
        public string ThoracicFlexionInitialProm { get; set; }
        public string ThoracicFlexionCurrentArom { get; set; }
        public string ThoracicFlexionCurrentProm { get; set; }
        public string ThoracicFlexionGoalArom { get; set; }
        public string ThoracicFlexionGoalProm { get; set; }
        public string ThoracicLateralFlexionInitialAromRight { get; set; }
        public string ThoracicLateralFlexionInitialPromRight { get; set; }
        public string ThoracicLateralFlexionCurrentAromRight { get; set; }
        public string ThoracicLateralFlexionCurrentPromRight { get; set; }
        public string ThoracicLateralFlexionGoalAromRight { get; set; }
        public string ThoracicLateralFlexionGoalPromRight { get; set; }
        public string ThoracicLateralRotationInitialAromRight { get; set; }
        public string ThoracicLateralRotationInitialPromRight { get; set; }
        public string ThoracicLateralRotationCurrentAromRight { get; set; }
        public string ThoracicLateralRotationCurrentPromRight { get; set; }
        public string ThoracicLateralRotationGoalAromRight { get; set; }
        public string ThoracicLateralRotationGoalPromRight { get; set; }
        public string ThoracicExtensionInitialArom { get; set; }
        public string ThoracicExtensionInitialProm { get; set; }
        public string ThoracicExtensionCurrentArom { get; set; }
        public string ThoracicExtensionCurrentProm { get; set; }
        public string ThoracicExtensionGoalArom { get; set; }
        public string ThoracicExtensionGoalProm { get; set; }
        public string ThoracicLateralFlexionInitialAromLeft { get; set; }
        public string ThoracicLateralFlexionInitialPromLeft { get; set; }
        public string ThoracicLateralFlexionCurrentAromLeft { get; set; }
        public string ThoracicLateralFlexionCurrentPromLeft { get; set; }
        public string ThoracicLateralFlexionGoalAromLeft { get; set; }
        public string ThoracicLateralFlexionGoalPromLeft { get; set; }
        public string ThoracicLateralRotationInitialAromLeft { get; set; }
        public string ThoracicLateralRotationInitialPromLeft { get; set; }
        public string ThoracicLateralRotationCurrentAromLeft { get; set; }
        public string ThoracicLateralRotationCurrentPromLeft { get; set; }
        public string ThoracicLateralRotationGoalAromLeft { get; set; }
        public string ThoracicLateralRotationGoalPromLeft { get; set; }

        public string LumbarFlexionInitialArom { get; set; }
        public string LumbarFlexionInitialProm { get; set; }
        public string LumbarFlexionCurrentArom { get; set; }
        public string LumbarFlexionCurrentProm { get; set; }
        public string LumbarFlexionGoalArom { get; set; }
        public string LumbarFlexionGoalProm { get; set; }
        public string LumbarLateralFlexionInitialAromRight { get; set; }
        public string LumbarLateralFlexionInitialPromRight { get; set; }
        public string LumbarLateralFlexionCurrentAromRight { get; set; }
        public string LumbarLateralFlexionCurrentPromRight { get; set; }
        public string LumbarLateralFlexionGoalAromRight { get; set; }
        public string LumbarLateralFlexionGoalPromRight { get; set; }
        public string LumbarLateralRotationInitialAromRight { get; set; }
        public string LumbarLateralRotationInitialPromRight { get; set; }
        public string LumbarLateralRotationCurrentAromRight { get; set; }
        public string LumbarLateralRotationCurrentPromRight { get; set; }
        public string LumbarLateralRotationGoalAromRight { get; set; }
        public string LumbarLateralRotationGoalPromRight { get; set; }
        public string LumbarExtensionInitialArom { get; set; }
        public string LumbarExtensionInitialProm { get; set; }
        public string LumbarExtensionCurrentArom { get; set; }
        public string LumbarExtensionCurrentProm { get; set; }
        public string LumbarExtensionGoalArom { get; set; }
        public string LumbarExtensionGoalProm { get; set; }
        public string LumbarLateralFlexionInitialAromLeft { get; set; }
        public string LumbarLateralFlexionInitialPromLeft { get; set; }
        public string LumbarLateralFlexionCurrentAromLeft { get; set; }
        public string LumbarLateralFlexionCurrentPromLeft { get; set; }
        public string LumbarLateralFlexionGoalAromLeft { get; set; }
        public string LumbarLateralFlexionGoalPromLeft { get; set; }
        public string LumbarLateralRotationInitialAromLeft { get; set; }
        public string LumbarLateralRotationInitialPromLeft { get; set; }
        public string LumbarLateralRotationCurrentAromLeft { get; set; }
        public string LumbarLateralRotationCurrentPromLeft { get; set; }
        public string LumbarLateralRotationGoalAromLeft { get; set; }
        public string LumbarLateralRotationGoalPromLeft { get; set; }

        public bool CervicalFlexionInitialAromInherited { get; set; }
        public bool CervicalFlexionInitialPromInherited { get; set; }
        public bool CervicalLateralFlexionInitialAromRightInherited { get; set; }
        public bool CervicalLateralFlexionInitialPromRightInherited { get; set; }
        public bool CervicalLateralRotationInitialAromRightInherited { get; set; }
        public bool CervicalLateralRotationInitialPromRightInherited { get; set; }
        public bool ProtractionInitialAromInherited { get; set; }
        public bool ProtractionInitialPromInherited { get; set; }
        public bool CervicalExtensionInitialAromInherited { get; set; }
        public bool CervicalExtensionInitialPromInherited { get; set; }
        public bool CervicalLateralFlexionInitialAromLeftInherited { get; set; }
        public bool CervicalLateralFlexionInitialPromLeftInherited { get; set; }
        public bool CervicalLateralRotationInitialAromLeftInherited { get; set; }
        public bool CervicalLateralRotationInitialPromLeftInherited { get; set; }
        public bool RetractionInitialAromInherited { get; set; }
        public bool RetractionInitialPromInherited { get; set; }
        public bool ThoracicFlexionInitialAromInherited { get; set; }
        public bool ThoracicFlexionInitialPromInherited { get; set; }
        public bool ThoracicLateralFlexionInitialAromRightInherited { get; set; }
        public bool ThoracicLateralFlexionInitialPromRightInherited { get; set; }
        public bool ThoracicLateralRotationInitialAromRightInherited { get; set; }
        public bool ThoracicLateralRotationInitialPromRightInherited { get; set; }
        public bool ThoracicExtensionInitialAromInherited { get; set; }
        public bool ThoracicExtensionInitialPromInherited { get; set; }
        public bool ThoracicLateralFlexionInitialAromLeftInherited { get; set; }
        public bool ThoracicLateralFlexionInitialPromLeftInherited { get; set; }
        public bool ThoracicLateralRotationInitialAromLeftInherited { get; set; }
        public bool ThoracicLateralRotationInitialPromLeftInherited { get; set; }
        public bool LumbarFlexionInitialAromInherited { get; set; }
        public bool LumbarFlexionInitialPromInherited { get; set; }
        public bool LumbarLateralFlexionInitialAromRightInherited { get; set; }
        public bool LumbarLateralFlexionInitialPromRightInherited { get; set; }
        public bool LumbarLateralRotationInitialAromRightInherited { get; set; }
        public bool LumbarLateralRotationInitialPromRightInherited { get; set; }
        public bool LumbarExtensionInitialAromInherited { get; set; }
        public bool LumbarExtensionInitialPromInherited { get; set; }
        public bool LumbarLateralFlexionInitialAromLeftInherited { get; set; }
        public bool LumbarLateralFlexionInitialPromLeftInherited { get; set; }
        public bool LumbarLateralRotationInitialAromLeftInherited { get; set; }
        public bool LumbarLateralRotationInitialPromLeftInherited { get; set; }

        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }
        
        [Display(Name = "Cervical Strength Comments")]
        public string CervicalStrengthComments { get; set; }
        
        [Display(Name = "Trunk Strength Abdominals")]
        public string TrunkStrengthAbdominals { get; set; }
        
        [Display(Name = "Trunk Strength Spinal Extensors")]
        public string TrunkStrengthSpinalExtensors { get; set; }
        
        [Display(Name = "Functional Core And Strength Comments")]
        public string FunctionalCoreAndStrengthComments { get; set; }

        /// <summary>
        /// Creates the Range of Motion ViewModel for Spine documents
        /// </summary>
        public SpineRangeOfMotionViewModel CreateSpineRangeOfMotionViewModel()
        {
            return new SpineRangeOfMotionViewModel
            {
                ShowInitial = ShowInitial,
                ShowCurrent = ShowCurrent,
                ShowGoal = ShowGoal,
                ShowRomCervical = ShowRomCervical,
                ShowRomThoracic = ShowRomThoracic,
                ShowRomLumbar = ShowRomLumbar,
                RangeOfMotionComments = RangeOfMotionComments,
                CervicalStrengthComments = CervicalStrengthComments,
                FunctionalCoreAndStrengthComments = FunctionalCoreAndStrengthComments,
                CervicalData = CreateCervicalRangeOfMotionData(),
                ThoracicData = CreateThoracicRangeOfMotionData(),
                LumbarData = CreateLumbarRangeOfMotionData()
            };
        }

        private SpineCervicalRangeOfMotionData CreateCervicalRangeOfMotionData()
        {
            return new SpineCervicalRangeOfMotionData
            {
                // Flexion
                FlexionInitialArom = CervicalFlexionInitialArom,
                FlexionInitialProm = CervicalFlexionInitialProm,
                FlexionCurrentArom = CervicalFlexionCurrentArom,
                FlexionCurrentProm = CervicalFlexionCurrentProm,
                FlexionGoalArom = CervicalFlexionGoalArom,
                FlexionGoalProm = CervicalFlexionGoalProm,
                
                // Extension
                ExtensionInitialArom = CervicalExtensionInitialArom,
                ExtensionInitialProm = CervicalExtensionInitialProm,
                ExtensionCurrentArom = CervicalExtensionCurrentArom,
                ExtensionCurrentProm = CervicalExtensionCurrentProm,
                ExtensionGoalArom = CervicalExtensionGoalArom,
                ExtensionGoalProm = CervicalExtensionGoalProm,
                
                // Right Lateral Flexion
                LateralFlexionRightInitialArom = CervicalLateralFlexionInitialAromRight,
                LateralFlexionRightInitialProm = CervicalLateralFlexionInitialPromRight,
                LateralFlexionRightCurrentArom = CervicalLateralFlexionCurrentAromRight,
                LateralFlexionRightCurrentProm = CervicalLateralFlexionCurrentPromRight,
                LateralFlexionRightGoalArom = CervicalLateralFlexionGoalAromRight,
                LateralFlexionRightGoalProm = CervicalLateralFlexionGoalPromRight,
                
                // Left Lateral Flexion
                LateralFlexionLeftInitialArom = CervicalLateralFlexionInitialAromLeft,
                LateralFlexionLeftInitialProm = CervicalLateralFlexionInitialPromLeft,
                LateralFlexionLeftCurrentArom = CervicalLateralFlexionCurrentAromLeft,
                LateralFlexionLeftCurrentProm = CervicalLateralFlexionCurrentPromLeft,
                LateralFlexionLeftGoalArom = CervicalLateralFlexionGoalAromLeft,
                LateralFlexionLeftGoalProm = CervicalLateralFlexionGoalPromLeft,
                
                // Right Lateral Rotation
                LateralRotationRightInitialArom = CervicalLateralRotationInitialAromRight,
                LateralRotationRightInitialProm = CervicalLateralRotationInitialPromRight,
                LateralRotationRightCurrentArom = CervicalLateralRotationCurrentAromRight,
                LateralRotationRightCurrentProm = CervicalLateralRotationCurrentPromRight,
                LateralRotationRightGoalArom = CervicalLateralRotationGoalAromRight,
                LateralRotationRightGoalProm = CervicalLateralRotationGoalPromRight,
                
                // Left Lateral Rotation
                LateralRotationLeftInitialArom = CervicalLateralRotationInitialAromLeft,
                LateralRotationLeftInitialProm = CervicalLateralRotationInitialPromLeft,
                LateralRotationLeftCurrentArom = CervicalLateralRotationCurrentAromLeft,
                LateralRotationLeftCurrentProm = CervicalLateralRotationCurrentPromLeft,
                LateralRotationLeftGoalArom = CervicalLateralRotationGoalAromLeft,
                LateralRotationLeftGoalProm = CervicalLateralRotationGoalPromLeft,
                
                // Protraction
                ProtractionInitialArom = ProtractionInitialArom,
                ProtractionInitialProm = ProtractionInitialProm,
                ProtractionCurrentArom = ProtractionCurrentArom,
                ProtractionCurrentProm = ProtractionCurrentProm,
                ProtractionGoalArom = ProtractionGoalArom,
                ProtractionGoalProm = ProtractionGoalProm,
                
                // Retraction
                RetractionInitialArom = RetractionInitialArom,
                RetractionInitialProm = RetractionInitialProm,
                RetractionCurrentArom = RetractionCurrentArom,
                RetractionCurrentProm = RetractionCurrentProm,
                RetractionGoalArom = RetractionGoalArom,
                RetractionGoalProm = RetractionGoalProm
            };
        }

        private SpineThoracicRangeOfMotionData CreateThoracicRangeOfMotionData()
        {
            return new SpineThoracicRangeOfMotionData
            {
                // Flexion
                FlexionInitialArom = ThoracicFlexionInitialArom,
                FlexionInitialProm = ThoracicFlexionInitialProm,
                FlexionCurrentArom = ThoracicFlexionCurrentArom,
                FlexionCurrentProm = ThoracicFlexionCurrentProm,
                FlexionGoalArom = ThoracicFlexionGoalArom,
                FlexionGoalProm = ThoracicFlexionGoalProm,
                
                // Extension
                ExtensionInitialArom = ThoracicExtensionInitialArom,
                ExtensionInitialProm = ThoracicExtensionInitialProm,
                ExtensionCurrentArom = ThoracicExtensionCurrentArom,
                ExtensionCurrentProm = ThoracicExtensionCurrentProm,
                ExtensionGoalArom = ThoracicExtensionGoalArom,
                ExtensionGoalProm = ThoracicExtensionGoalProm,
                
                // Right Lateral Flexion
                LateralFlexionRightInitialArom = ThoracicLateralFlexionInitialAromRight,
                LateralFlexionRightInitialProm = ThoracicLateralFlexionInitialPromRight,
                LateralFlexionRightCurrentArom = ThoracicLateralFlexionCurrentAromRight,
                LateralFlexionRightCurrentProm = ThoracicLateralFlexionCurrentPromRight,
                LateralFlexionRightGoalArom = ThoracicLateralFlexionGoalAromRight,
                LateralFlexionRightGoalProm = ThoracicLateralFlexionGoalPromRight,
                
                // Left Lateral Flexion
                LateralFlexionLeftInitialArom = ThoracicLateralFlexionInitialAromLeft,
                LateralFlexionLeftInitialProm = ThoracicLateralFlexionInitialPromLeft,
                LateralFlexionLeftCurrentArom = ThoracicLateralFlexionCurrentAromLeft,
                LateralFlexionLeftCurrentProm = ThoracicLateralFlexionCurrentPromLeft,
                LateralFlexionLeftGoalArom = ThoracicLateralFlexionGoalAromLeft,
                LateralFlexionLeftGoalProm = ThoracicLateralFlexionGoalPromLeft,
                
                // Right Lateral Rotation
                LateralRotationRightInitialArom = ThoracicLateralRotationInitialAromRight,
                LateralRotationRightInitialProm = ThoracicLateralRotationInitialPromRight,
                LateralRotationRightCurrentArom = ThoracicLateralRotationCurrentAromRight,
                LateralRotationRightCurrentProm = ThoracicLateralRotationCurrentPromRight,
                LateralRotationRightGoalArom = ThoracicLateralRotationGoalAromRight,
                LateralRotationRightGoalProm = ThoracicLateralRotationGoalPromRight,
                
                // Left Lateral Rotation
                LateralRotationLeftInitialArom = ThoracicLateralRotationInitialAromLeft,
                LateralRotationLeftInitialProm = ThoracicLateralRotationInitialPromLeft,
                LateralRotationLeftCurrentArom = ThoracicLateralRotationCurrentAromLeft,
                LateralRotationLeftCurrentProm = ThoracicLateralRotationCurrentPromLeft,
                LateralRotationLeftGoalArom = ThoracicLateralRotationGoalAromLeft,
                LateralRotationLeftGoalProm = ThoracicLateralRotationGoalPromLeft
            };
        }

        private SpineLumbarRangeOfMotionData CreateLumbarRangeOfMotionData()
        {
            return new SpineLumbarRangeOfMotionData
            {
                // Flexion
                FlexionInitialArom = LumbarFlexionInitialArom,
                FlexionInitialProm = LumbarFlexionInitialProm,
                FlexionCurrentArom = LumbarFlexionCurrentArom,
                FlexionCurrentProm = LumbarFlexionCurrentProm,
                FlexionGoalArom = LumbarFlexionGoalArom,
                FlexionGoalProm = LumbarFlexionGoalProm,
                
                // Extension
                ExtensionInitialArom = LumbarExtensionInitialArom,
                ExtensionInitialProm = LumbarExtensionInitialProm,
                ExtensionCurrentArom = LumbarExtensionCurrentArom,
                ExtensionCurrentProm = LumbarExtensionCurrentProm,
                ExtensionGoalArom = LumbarExtensionGoalArom,
                ExtensionGoalProm = LumbarExtensionGoalProm,
                
                // Right Lateral Flexion
                LateralFlexionRightInitialArom = LumbarLateralFlexionInitialAromRight,
                LateralFlexionRightInitialProm = LumbarLateralFlexionInitialPromRight,
                LateralFlexionRightCurrentArom = LumbarLateralFlexionCurrentAromRight,
                LateralFlexionRightCurrentProm = LumbarLateralFlexionCurrentPromRight,
                LateralFlexionRightGoalArom = LumbarLateralFlexionGoalAromRight,
                LateralFlexionRightGoalProm = LumbarLateralFlexionGoalPromRight,
                
                // Left Lateral Flexion
                LateralFlexionLeftInitialArom = LumbarLateralFlexionInitialAromLeft,
                LateralFlexionLeftInitialProm = LumbarLateralFlexionInitialPromLeft,
                LateralFlexionLeftCurrentArom = LumbarLateralFlexionCurrentAromLeft,
                LateralFlexionLeftCurrentProm = LumbarLateralFlexionCurrentPromLeft,
                LateralFlexionLeftGoalArom = LumbarLateralFlexionGoalAromLeft,
                LateralFlexionLeftGoalProm = LumbarLateralFlexionGoalPromLeft,
                
                // Right Lateral Rotation
                LateralRotationRightInitialArom = LumbarLateralRotationInitialAromRight,
                LateralRotationRightInitialProm = LumbarLateralRotationInitialPromRight,
                LateralRotationRightCurrentArom = LumbarLateralRotationCurrentAromRight,
                LateralRotationRightCurrentProm = LumbarLateralRotationCurrentPromRight,
                LateralRotationRightGoalArom = LumbarLateralRotationGoalAromRight,
                LateralRotationRightGoalProm = LumbarLateralRotationGoalPromRight,
                
                // Left Lateral Rotation
                LateralRotationLeftInitialArom = LumbarLateralRotationInitialAromLeft,
                LateralRotationLeftInitialProm = LumbarLateralRotationInitialPromLeft,
                LateralRotationLeftCurrentArom = LumbarLateralRotationCurrentAromLeft,
                LateralRotationLeftCurrentProm = LumbarLateralRotationCurrentPromLeft,
                LateralRotationLeftGoalArom = LumbarLateralRotationGoalAromLeft,
                LateralRotationLeftGoalProm = LumbarLateralRotationGoalPromLeft
            };
        }

        #endregion

        #region Static and Repeated Motion Testing
        public bool ShowSrmCervical { get; set; }
        public bool ShowSrmThoracic { get; set; }
        public bool ShowSrmLumbar { get; set; }
        
        [Display(Name = "Cervical Initial Flexion")]
        public int? CervicalInitialFlexion { get; set; }
        
        [Display(Name = "Cervical Initial Extension")]
        public int? CervicalInitialExtension { get; set; }
        
        [Display(Name = "Cervical Initial Rotation Right")]
        public int? CervicalInitialRotationRight { get; set; }
        
        [Display(Name = "Cervical Initial Rotation Left")]
        public int? CervicalInitialRotationLeft { get; set; }
        
        [Display(Name = "Cervical Initial Sidebending Right")]
        public int? CervicalInitialSidebendingRight { get; set; }
        
        [Display(Name = "Cervical Initial Sidebending Left")]
        public int? CervicalInitialSidebendingLeft { get; set; }
        
        [Display(Name = "Cervical Initial Protraction")]
        public int? CervicalInitialProtraction { get; set; }
        
        [Display(Name = "Cervical Initial Retraction")]
        public int? CervicalInitialRetraction { get; set; }
        
        [Display(Name = "Cervical Repeated Flexion")]
        public int? CervicalRepeatedFlexion { get; set; }
        
        [Display(Name = "Cervical Repeated Extension")]
        public int? CervicalRepeatedExtension { get; set; }
        
        [Display(Name = "Cervical Repeated Rotation Right")]
        public int? CervicalRepeatedRotationRight { get; set; }
        
        [Display(Name = "Cervical Repeated Rotation Left")]
        public int? CervicalRepeatedRotationLeft { get; set; }
        
        [Display(Name = "Cervical Repeated Sidebending Right")]
        public int? CervicalRepeatedSidebendingRight { get; set; }
        
        [Display(Name = "Cervical Repeated Sidebending Left")]
        public int? CervicalRepeatedSidebendingLeft { get; set; }
        
        [Display(Name = "Cervical Repeated Protraction")]
        public int? CervicalRepeatedProtraction { get; set; }
        
        [Display(Name = "Cervical Repeated Retraction")]
        public int? CervicalRepeatedRetraction { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Flexion")]
        public int? CervicalRepeatedRepsFlexion { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Extension")]
        public int? CervicalRepeatedRepsExtension { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Rotation Right")]
        public int? CervicalRepeatedRepsRotationRight { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Rotation Left")]
        public int? CervicalRepeatedRepsRotationLeft { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Sidebending Right")]
        public int? CervicalRepeatedRepsSidebendingRight { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Sidebending Left")]
        public int? CervicalRepeatedRepsSidebendingLeft { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Protraction")]
        public int? CervicalRepeatedRepsProtraction { get; set; }
        
        [Display(Name = "Cervical Repeated Reps Retraction")]
        public int? CervicalRepeatedRepsRetraction { get; set; }
        
        [Display(Name = "Cervical Static and Repeated Motion Comments")]
        public string CervicalSrmComments { get; set; }
        
        [Display(Name = "Thoracic Initial Flexion")]
        public int? ThoracicInitialFlexion { get; set; }
        
        [Display(Name = "Thoracic Initial Extension")]
        public int? ThoracicInitialExtension { get; set; }
        
        [Display(Name = "Thoracic Initial Rotation Right")]
        public int? ThoracicInitialRotationRight { get; set; }
        
        [Display(Name = "Thoracic Initial Rotation Left")]
        public int? ThoracicInitialRotationLeft { get; set; }
        
        [Display(Name = "Thoracic Initial Sidebending Right")]
        public int? ThoracicInitialSidebendingRight { get; set; }
        
        [Display(Name = "Thoracic Initial Sidebending Left")]
        public int? ThoracicInitialSidebendingLeft { get; set; }
        
        [Display(Name = "Thoracic Repeated Flexion")]
        public int? ThoracicRepeatedFlexion { get; set; }
        
        [Display(Name = "Thoracic Repeated Extension")]
        public int? ThoracicRepeatedExtension { get; set; }
        
        [Display(Name = "Thoracic Repeated Rotation Right")]
        public int? ThoracicRepeatedRotationRight { get; set; }
        
        [Display(Name = "Thoracic Repeated Rotation Left")]
        public int? ThoracicRepeatedRotationLeft { get; set; }
        
        [Display(Name = "Thoracic Repeated Sidebending Right")]
        public int? ThoracicRepeatedSidebendingRight { get; set; }
        [Display(Name = "Thoracic Repeated Sidebending Left")]
        public int? ThoracicRepeatedSidebendingLeft { get; set; }
        [Display(Name = "Thoracic Repeated Reps Flexion")]
        public int? ThoracicRepeatedRepsFlexion { get; set; }
        [Display(Name = "Thoracic Repeated Reps Extension")]
        public int? ThoracicRepeatedRepsExtension { get; set; }
        [Display(Name = "Thoracic Repeated Reps Rotation Right")]
        public int? ThoracicRepeatedRepsRotationRight { get; set; }
        [Display(Name = "Thoracic Repeated Reps Rotation Left")]
        public int? ThoracicRepeatedRepsRotationLeft { get; set; }
        [Display(Name = "Thoracic Repeated Reps Sidebending Right")]
        public int? ThoracicRepeatedRepsSidebendingRight { get; set; }
        [Display(Name = "Thoracic Repeated Reps Sidebending Left")]
        public int? ThoracicRepeatedRepsSidebendingLeft { get; set; }
        [Display(Name = "Thoracic Static and Repeated Motion Comments")]
        public string ThoracicSrmComments { get; set; }
        [Display(Name = "Lumbar Initial Standing Flexion")]
        public int? LumbarInitialStandingFlexion { get; set; }
        [Display(Name = "Lumbar Initial Standing Extension")]
        public int? LumbarInitialStandingExtension { get; set; }
        [Display(Name = "Lumbar Initial Rotation Right")]
        public int? LumbarInitialRotationRight { get; set; }
        [Display(Name = "Lumbar Initial Rotation Left")]
        public int? LumbarInitialRotationLeft { get; set; }
        [Display(Name = "Lumbar Initial Sidebending Right")]
        public int? LumbarInitialSidebendingRight { get; set; }
        [Display(Name = "Lumbar Initial Sidebending Left")]
        public int? LumbarInitialSidebendingLeft { get; set; }
        [Display(Name = "Lumbar Initial Supine Flexion")]
        public int? LumbarInitialSupineFlexion { get; set; }
        [Display(Name = "Lumbar Initial Prone Extension")]
        public int? LumbarInitialProneExtension { get; set; }

        [Display(Name = "Lumbar Repeated Standing Flexion")]
        public int? LumbarRepeatedStandingFlexion { get; set; }
        [Display(Name = "Lumbar Repeated Standing Extension")]
        public int? LumbarRepeatedStandingExtension { get; set; }
        [Display(Name = "Lumbar Repeated Rotation Right")]
        public int? LumbarRepeatedRotationRight { get; set; }
        [Display(Name = "Lumbar Repeated Rotation Left")]
        public int? LumbarRepeatedRotationLeft { get; set; }
        [Display(Name = "Lumbar Repeated Sidebending Right")]
        public int? LumbarRepeatedSidebendingRight { get; set; }
        [Display(Name = "Lumbar Repeated Sidebending Left")]
        public int? LumbarRepeatedSidebendingLeft { get; set; }
        [Display(Name = "Lumbar Repeated Supine Flexion")]
        public int? LumbarRepeatedSupineFlexion { get; set; }
        [Display(Name = "Lumbar Repeated Prone Extension")]
        public int? LumbarRepeatedProneExtension { get; set; }

        [Display(Name = "Lumbar Repeated Reps Standing Flexion")]
        public int? LumbarRepeatedRepsStandingFlexion { get; set; }
        [Display(Name = "Lumbar Repeated Standing Reps Extension")]
        public int? LumbarRepeatedStandingRepsExtension { get; set; }
        [Display(Name = "Lumbar Repeated Reps Rotation Right")]
        public int? LumbarRepeatedRepsRotationRight { get; set; }
        [Display(Name = "Lumbar Repeated Reps Rotation Left")]
        public int? LumbarRepeatedRepsRotationLeft { get; set; }
        [Display(Name = "Lumbar Repeated Reps Sidebending Right")]
        public int? LumbarRepeatedRepsSidebendingRight { get; set; }
        [Display(Name = "Lumbar Repeated Reps Sidebending Left")]
        public int? LumbarRepeatedRepsSidebendingLeft { get; set; }
        [Display(Name = "Lumbar Repeated Reps Supine Flexion")]
        public int? LumbarRepeatedRepsSupineFlexion { get; set; }
        [Display(Name = "Lumbar Repeated Reps Prone Extension")]
        public int? LumbarRepeatedRepsProneExtension { get; set; }
        [Display(Name = "Lumbar Static and Repeated Motion Comments")]
        public string LumbarSrmComments { get; set; }

        // Helper methods for Static & Repeated Motion Testing visibility
        public bool ShouldShowCervicalSrmTable()
        {
            return HasCervicalFlexionSrmData() || HasCervicalExtensionSrmData() || HasCervicalRotationRightSrmData() ||
                   HasCervicalRotationLeftSrmData() || HasCervicalSidebendingRightSrmData() || HasCervicalSidebendingLeftSrmData() ||
                   HasCervicalProtractionSrmData() || HasCervicalRetractionSrmData();
        }

        public bool HasCervicalFlexionSrmData() => CervicalInitialFlexion.HasValue || CervicalRepeatedFlexion.HasValue || CervicalRepeatedRepsFlexion.HasValue;
        public bool HasCervicalExtensionSrmData() => CervicalInitialExtension.HasValue || CervicalRepeatedExtension.HasValue || CervicalRepeatedRepsExtension.HasValue;
        public bool HasCervicalRotationRightSrmData() => CervicalInitialRotationRight.HasValue || CervicalRepeatedRotationRight.HasValue || CervicalRepeatedRepsRotationRight.HasValue;
        public bool HasCervicalRotationLeftSrmData() => CervicalInitialRotationLeft.HasValue || CervicalRepeatedRotationLeft.HasValue || CervicalRepeatedRepsRotationLeft.HasValue;
        public bool HasCervicalSidebendingRightSrmData() => CervicalInitialSidebendingRight.HasValue || CervicalRepeatedSidebendingRight.HasValue || CervicalRepeatedRepsSidebendingRight.HasValue;
        public bool HasCervicalSidebendingLeftSrmData() => CervicalInitialSidebendingLeft.HasValue || CervicalRepeatedSidebendingLeft.HasValue || CervicalRepeatedRepsSidebendingLeft.HasValue;
        public bool HasCervicalProtractionSrmData() => CervicalInitialProtraction.HasValue || CervicalRepeatedProtraction.HasValue || CervicalRepeatedRepsProtraction.HasValue;
        public bool HasCervicalRetractionSrmData() => CervicalInitialRetraction.HasValue || CervicalRepeatedRetraction.HasValue || CervicalRepeatedRepsRetraction.HasValue;

        public bool ShouldShowThoracicSrmTable()
        {
            return HasThoracicFlexionSrmData() || HasThoracicExtensionSrmData() || HasThoracicRotationRightSrmData() ||
                   HasThoracicRotationLeftSrmData() || HasThoracicSidebendingRightSrmData() || HasThoracicSidebendingLeftSrmData();
        }

        public bool HasThoracicFlexionSrmData() => ThoracicInitialFlexion.HasValue || ThoracicRepeatedFlexion.HasValue || ThoracicRepeatedRepsFlexion.HasValue;
        public bool HasThoracicExtensionSrmData() => ThoracicInitialExtension.HasValue || ThoracicRepeatedExtension.HasValue || ThoracicRepeatedRepsExtension.HasValue;
        public bool HasThoracicRotationRightSrmData() => ThoracicInitialRotationRight.HasValue || ThoracicRepeatedRotationRight.HasValue || ThoracicRepeatedRepsRotationRight.HasValue;
        public bool HasThoracicRotationLeftSrmData() => ThoracicInitialRotationLeft.HasValue || ThoracicRepeatedRotationLeft.HasValue || ThoracicRepeatedRepsRotationLeft.HasValue;
        public bool HasThoracicSidebendingRightSrmData() => ThoracicInitialSidebendingRight.HasValue || ThoracicRepeatedSidebendingRight.HasValue || ThoracicRepeatedRepsSidebendingRight.HasValue;
        public bool HasThoracicSidebendingLeftSrmData() => ThoracicInitialSidebendingLeft.HasValue || ThoracicRepeatedSidebendingLeft.HasValue || ThoracicRepeatedRepsSidebendingLeft.HasValue;

        public bool ShouldShowLumbarSrmTable()
        {
            return HasLumbarStandingFlexionSrmData() || HasLumbarStandingExtensionSrmData() || HasLumbarRotationRightSrmData() ||
                   HasLumbarRotationLeftSrmData() || HasLumbarSidebendingRightSrmData() || HasLumbarSidebendingLeftSrmData() ||
                   HasLumbarSupineFlexionSrmData() || HasLumbarProneExtensionSrmData();
        }

        public bool HasLumbarStandingFlexionSrmData() => LumbarInitialStandingFlexion.HasValue || LumbarRepeatedStandingFlexion.HasValue || LumbarRepeatedRepsStandingFlexion.HasValue;
        public bool HasLumbarStandingExtensionSrmData() => LumbarInitialStandingExtension.HasValue || LumbarRepeatedStandingExtension.HasValue || LumbarRepeatedStandingRepsExtension.HasValue;
        public bool HasLumbarRotationRightSrmData() => LumbarInitialRotationRight.HasValue || LumbarRepeatedRotationRight.HasValue || LumbarRepeatedRepsRotationRight.HasValue;
        public bool HasLumbarRotationLeftSrmData() => LumbarInitialRotationLeft.HasValue || LumbarRepeatedRotationLeft.HasValue || LumbarRepeatedRepsRotationLeft.HasValue;
        public bool HasLumbarSidebendingRightSrmData() => LumbarInitialSidebendingRight.HasValue || LumbarRepeatedSidebendingRight.HasValue || LumbarRepeatedRepsSidebendingRight.HasValue;
        public bool HasLumbarSidebendingLeftSrmData() => LumbarInitialSidebendingLeft.HasValue || LumbarRepeatedSidebendingLeft.HasValue || LumbarRepeatedRepsSidebendingLeft.HasValue;
        public bool HasLumbarSupineFlexionSrmData() => LumbarInitialSupineFlexion.HasValue || LumbarRepeatedSupineFlexion.HasValue || LumbarRepeatedRepsSupineFlexion.HasValue;
        public bool HasLumbarProneExtensionSrmData() => LumbarInitialProneExtension.HasValue || LumbarRepeatedProneExtension.HasValue || LumbarRepeatedRepsProneExtension.HasValue;

        // Helper method to determine if the entire Static & Repeated Motion Testing section should be shown
        public bool ShouldShowStaticAndRepeatedMotionSection()
        {
            // Show if any table has data OR if any comments have values
            return (ShowSrmCervical && ShouldShowCervicalSrmTable()) ||
                   (ShowSrmThoracic && ShouldShowThoracicSrmTable()) ||
                   (ShowSrmLumbar && ShouldShowLumbarSrmTable()) ||
                   !string.IsNullOrWhiteSpace(CervicalSrmComments) ||
                   !string.IsNullOrWhiteSpace(ThoracicSrmComments) ||
                   !string.IsNullOrWhiteSpace(LumbarSrmComments);
        }

        // Helper method to determine if the Spinal Strength section should be shown
        public bool ShouldShowSpinalStrengthSection()
        {
            // Show if any of the spinal strength fields have values
            return !string.IsNullOrWhiteSpace(CervicalStrengthComments) ||
                   !string.IsNullOrWhiteSpace(TrunkStrengthAbdominals) ||
                   !string.IsNullOrWhiteSpace(TrunkStrengthSpinalExtensors) ||
                   !string.IsNullOrWhiteSpace(FunctionalCoreAndStrengthComments);
        }

        // Helper method to determine if the Spine Mobility Testing section should be shown
        public bool ShouldShowSpineMobilityTestingSection()
        {
            // Show if any segmental mobility tests exist OR comments have values OR any loss of motion tables are visible
            return GetSegmentalMobilityTestsText().Any() ||
                   !string.IsNullOrWhiteSpace(SegmentalMobilityComments) ||
                   !string.IsNullOrWhiteSpace(LossofMotionComments) ||
                   (ShowCervical && ShouldShowCervicalLossTable()) ||
                   (ShowThoracic && ShouldShowThoracicLossTable()) ||
                   (ShowLumbar && ShouldShowLumbarLossTable());
        }

        // Helper method to determine if the Medical Concerns subsection should be shown
        public bool ShouldShowMedicalConcerns()
        {
            return SaddleAnesthesia.HasValue ||
                   BladderIncontinence.HasValue ||
                   BowelIncontinence.HasValue ||
                   PainWorseAtNight.HasValue ||
                   UnexplainedWeightLoss.HasValue ||
                   DifficultySwallowing.HasValue;
        }

        // Helper method to determine if the Neuro & Special Tests section should be shown
        public bool ShouldShowNeuroAndSpecialTestsSection()
        {
            return (Myotomes?.Count > 0) ||
                   (Dermatomes?.Count > 0) ||
                   (DeepTendonReflexes?.Count > 0) ||
                   !string.IsNullOrWhiteSpace(NeurologicComments) ||
                   ShouldShowMedicalConcerns() ||
                   (SpecialTests?.Count > 0) ||
                   !string.IsNullOrWhiteSpace(SpinalTestingComments);
        }

        // Column visibility helper methods for Static & Repeated Motion Testing tables
        public bool ShouldShowCervicalSrmInitialColumn()
        {
            // Initial column always shows when table has data
            return ShouldShowCervicalSrmTable();
        }

        public bool ShouldShowCervicalSrmRepeatedColumn()
        {
            // Show if either repeated response OR reps columns have data
            return CervicalRepeatedFlexion.HasValue || CervicalRepeatedExtension.HasValue || CervicalRepeatedRotationRight.HasValue ||
                   CervicalRepeatedRotationLeft.HasValue || CervicalRepeatedSidebendingRight.HasValue || CervicalRepeatedSidebendingLeft.HasValue ||
                   CervicalRepeatedProtraction.HasValue || CervicalRepeatedRetraction.HasValue ||
                   CervicalRepeatedRepsFlexion.HasValue || CervicalRepeatedRepsExtension.HasValue || CervicalRepeatedRepsRotationRight.HasValue ||
                   CervicalRepeatedRepsRotationLeft.HasValue || CervicalRepeatedRepsSidebendingRight.HasValue || CervicalRepeatedRepsSidebendingLeft.HasValue ||
                   CervicalRepeatedRepsProtraction.HasValue || CervicalRepeatedRepsRetraction.HasValue;
        }

        public bool ShouldShowCervicalSrmRepsColumn()
        {
            // Show if either repeated response OR reps columns have data (same logic as repeated column)
            return ShouldShowCervicalSrmRepeatedColumn();
        }

        public bool ShouldShowThoracicSrmInitialColumn()
        {
            // Initial column always shows when table has data
            return ShouldShowThoracicSrmTable();
        }

        public bool ShouldShowThoracicSrmRepeatedColumn()
        {
            // Show if either repeated response OR reps columns have data
            return ThoracicRepeatedFlexion.HasValue || ThoracicRepeatedExtension.HasValue || ThoracicRepeatedRotationRight.HasValue ||
                   ThoracicRepeatedRotationLeft.HasValue || ThoracicRepeatedSidebendingRight.HasValue || ThoracicRepeatedSidebendingLeft.HasValue ||
                   ThoracicRepeatedRepsFlexion.HasValue || ThoracicRepeatedRepsExtension.HasValue || ThoracicRepeatedRepsRotationRight.HasValue ||
                   ThoracicRepeatedRepsRotationLeft.HasValue || ThoracicRepeatedRepsSidebendingRight.HasValue || ThoracicRepeatedRepsSidebendingLeft.HasValue;
        }

        public bool ShouldShowThoracicSrmRepsColumn()
        {
            // Show if either repeated response OR reps columns have data (same logic as repeated column)
            return ShouldShowThoracicSrmRepeatedColumn();
        }

        public bool ShouldShowLumbarSrmInitialColumn()
        {
            // Initial column always shows when table has data
            return ShouldShowLumbarSrmTable();
        }

        public bool ShouldShowLumbarSrmRepeatedColumn()
        {
            // Show if either repeated response OR reps columns have data
            return LumbarRepeatedStandingFlexion.HasValue || LumbarRepeatedStandingExtension.HasValue || LumbarRepeatedRotationRight.HasValue ||
                   LumbarRepeatedRotationLeft.HasValue || LumbarRepeatedSidebendingRight.HasValue || LumbarRepeatedSidebendingLeft.HasValue ||
                   LumbarRepeatedSupineFlexion.HasValue || LumbarRepeatedProneExtension.HasValue ||
                   LumbarRepeatedRepsStandingFlexion.HasValue || LumbarRepeatedStandingRepsExtension.HasValue || LumbarRepeatedRepsRotationRight.HasValue ||
                   LumbarRepeatedRepsRotationLeft.HasValue || LumbarRepeatedRepsSidebendingRight.HasValue || LumbarRepeatedRepsSidebendingLeft.HasValue ||
                   LumbarRepeatedRepsSupineFlexion.HasValue || LumbarRepeatedRepsProneExtension.HasValue;
        }

        public bool ShouldShowLumbarSrmRepsColumn()
        {
            // Show if either repeated response OR reps columns have data (same logic as repeated column)
            return ShouldShowLumbarSrmRepeatedColumn();
        }

        // Helper methods for calculating column widths in Static & Repeated Motion Testing tables
        public string GetCervicalSrmColumnWidth()
        {
            int visibleColumns = 2; // Movement and Initial columns are always visible when table shows
            if (ShouldShowCervicalSrmRepeatedColumn()) visibleColumns += 2; // Both Repeated and Reps show together
            
            return visibleColumns switch
            {
                2 => "50%",   // Movement + Initial only
                4 => "25%",   // All columns
                _ => "100%"   // Fallback (shouldn't happen)
            };
        }

        public string GetThoracicSrmColumnWidth()
        {
            int visibleColumns = 2; // Movement and Initial columns are always visible when table shows
            if (ShouldShowThoracicSrmRepeatedColumn()) visibleColumns += 2; // Both Repeated and Reps show together
            
            return visibleColumns switch
            {
                2 => "50%",   // Movement + Initial only
                4 => "25%",   // All columns
                _ => "100%"   // Fallback (shouldn't happen)
            };
        }

        public string GetLumbarSrmColumnWidth()
        {
            int visibleColumns = 2; // Movement and Initial columns are always visible when table shows
            if (ShouldShowLumbarSrmRepeatedColumn()) visibleColumns += 2; // Both Repeated and Reps show together
            
            return visibleColumns switch
            {
                2 => "50%",   // Movement + Initial only
                4 => "25%",   // All columns
                _ => "100%"   // Fallback (shouldn't happen)
            };
        }

        // Helper methods for Loss of Range of Motion visibility
        public bool ShouldShowCervicalLossTable()
        {
            return CervicalFlexion.HasValue || CervicalExtension.HasValue || CervicalRotationRight.HasValue ||
                   CervicalRotationLeft.HasValue || CervicalSideBendingRight.HasValue || CervicalSidebendingLeft.HasValue ||
                   CervicalProtraction.HasValue || CervicalRetraction.HasValue;
        }

        public bool ShouldShowThoracicLossTable()
        {
            return ThoracicFlexion.HasValue || ThoracicExtension.HasValue || ThoracicRotationRight.HasValue ||
                   ThoracicRotationLeft.HasValue || ThoracicSideBendingRight.HasValue || ThoracicSidebendingLeft.HasValue;
        }

        public bool ShouldShowLumbarLossTable()
        {
            return LumbarFlexion.HasValue || LumbarExtension.HasValue || LumbarRotationRight.HasValue ||
                   LumbarRotationLeft.HasValue || LumbarSideBendingRight.HasValue || LumbarSidebendingLeft.HasValue ||
                   LumbarSideGlidingRight.HasValue || LumbarSideGlidingLeft.HasValue;
        }

        #region Computed Text Properties

        /// <summary>
        /// Computed properties for displaying text values using DisplayValueOnlySpan
        /// These replace the need for specialized HTML helpers
        /// </summary>

        // Symptom Response Text Properties
        public string CervicalInitialFlexionText => GetSymptomResponseText(CervicalInitialFlexion);
        public string CervicalRepeatedFlexionText => GetSymptomResponseText(CervicalRepeatedFlexion);
        public string CervicalInitialExtensionText => GetSymptomResponseText(CervicalInitialExtension);
        public string CervicalRepeatedExtensionText => GetSymptomResponseText(CervicalRepeatedExtension);
        public string CervicalInitialRotationRightText => GetSymptomResponseText(CervicalInitialRotationRight);
        public string CervicalRepeatedRotationRightText => GetSymptomResponseText(CervicalRepeatedRotationRight);
        public string CervicalInitialRotationLeftText => GetSymptomResponseText(CervicalInitialRotationLeft);
        public string CervicalRepeatedRotationLeftText => GetSymptomResponseText(CervicalRepeatedRotationLeft);
        public string CervicalInitialSidebendingRightText => GetSymptomResponseText(CervicalInitialSidebendingRight);
        public string CervicalRepeatedSidebendingRightText => GetSymptomResponseText(CervicalRepeatedSidebendingRight);
        public string CervicalInitialSidebendingLeftText => GetSymptomResponseText(CervicalInitialSidebendingLeft);
        public string CervicalRepeatedSidebendingLeftText => GetSymptomResponseText(CervicalRepeatedSidebendingLeft);
        public string CervicalInitialProtractionText => GetSymptomResponseText(CervicalInitialProtraction);
        public string CervicalRepeatedProtractionText => GetSymptomResponseText(CervicalRepeatedProtraction);
        public string CervicalInitialRetractionText => GetSymptomResponseText(CervicalInitialRetraction);
        public string CervicalRepeatedRetractionText => GetSymptomResponseText(CervicalRepeatedRetraction);

        public string ThoracicInitialFlexionText => GetSymptomResponseText(ThoracicInitialFlexion);
        public string ThoracicRepeatedFlexionText => GetSymptomResponseText(ThoracicRepeatedFlexion);
        public string ThoracicInitialExtensionText => GetSymptomResponseText(ThoracicInitialExtension);
        public string ThoracicRepeatedExtensionText => GetSymptomResponseText(ThoracicRepeatedExtension);
        public string ThoracicInitialRotationRightText => GetSymptomResponseText(ThoracicInitialRotationRight);
        public string ThoracicRepeatedRotationRightText => GetSymptomResponseText(ThoracicRepeatedRotationRight);
        public string ThoracicInitialRotationLeftText => GetSymptomResponseText(ThoracicInitialRotationLeft);
        public string ThoracicRepeatedRotationLeftText => GetSymptomResponseText(ThoracicRepeatedRotationLeft);
        public string ThoracicInitialSidebendingRightText => GetSymptomResponseText(ThoracicInitialSidebendingRight);
        public string ThoracicRepeatedSidebendingRightText => GetSymptomResponseText(ThoracicRepeatedSidebendingRight);
        public string ThoracicInitialSidebendingLeftText => GetSymptomResponseText(ThoracicInitialSidebendingLeft);
        public string ThoracicRepeatedSidebendingLeftText => GetSymptomResponseText(ThoracicRepeatedSidebendingLeft);

        public string LumbarInitialStandingFlexionText => GetSymptomResponseText(LumbarInitialStandingFlexion);
        public string LumbarRepeatedStandingFlexionText => GetSymptomResponseText(LumbarRepeatedStandingFlexion);
        public string LumbarInitialStandingExtensionText => GetSymptomResponseText(LumbarInitialStandingExtension);
        public string LumbarRepeatedStandingExtensionText => GetSymptomResponseText(LumbarRepeatedStandingExtension);
        public string LumbarInitialRotationRightText => GetSymptomResponseText(LumbarInitialRotationRight);
        public string LumbarRepeatedRotationRightText => GetSymptomResponseText(LumbarRepeatedRotationRight);
        public string LumbarInitialRotationLeftText => GetSymptomResponseText(LumbarInitialRotationLeft);
        public string LumbarRepeatedRotationLeftText => GetSymptomResponseText(LumbarRepeatedRotationLeft);
        public string LumbarInitialSidebendingRightText => GetSymptomResponseText(LumbarInitialSidebendingRight);
        public string LumbarRepeatedSidebendingRightText => GetSymptomResponseText(LumbarRepeatedSidebendingRight);
        public string LumbarInitialSidebendingLeftText => GetSymptomResponseText(LumbarInitialSidebendingLeft);
        public string LumbarRepeatedSidebendingLeftText => GetSymptomResponseText(LumbarRepeatedSidebendingLeft);
        public string LumbarInitialSupineFlexionText => GetSymptomResponseText(LumbarInitialSupineFlexion);
        public string LumbarRepeatedSupineFlexionText => GetSymptomResponseText(LumbarRepeatedSupineFlexion);
        public string LumbarInitialProneExtensionText => GetSymptomResponseText(LumbarInitialProneExtension);
        public string LumbarRepeatedProneExtensionText => GetSymptomResponseText(LumbarRepeatedProneExtension);

        // Loss of Range of Motion Text Properties
        public string CervicalFlexionText => GetLossOfRangeOfMotionText(CervicalFlexion);
        public string CervicalExtensionText => GetLossOfRangeOfMotionText(CervicalExtension);
        public string CervicalRotationRightText => GetLossOfRangeOfMotionText(CervicalRotationRight);
        public string CervicalRotationLeftText => GetLossOfRangeOfMotionText(CervicalRotationLeft);
        public string CervicalSideBendingRightText => GetLossOfRangeOfMotionText(CervicalSideBendingRight);
        public string CervicalSidebendingLeftText => GetLossOfRangeOfMotionText(CervicalSidebendingLeft);
        public string CervicalProtractionText => GetLossOfRangeOfMotionText(CervicalProtraction);
        public string CervicalRetractionText => GetLossOfRangeOfMotionText(CervicalRetraction);

        public string ThoracicFlexionText => GetLossOfRangeOfMotionText(ThoracicFlexion);
        public string ThoracicExtensionText => GetLossOfRangeOfMotionText(ThoracicExtension);
        public string ThoracicRotationRightText => GetLossOfRangeOfMotionText(ThoracicRotationRight);
        public string ThoracicRotationLeftText => GetLossOfRangeOfMotionText(ThoracicRotationLeft);
        public string ThoracicSideBendingRightText => GetLossOfRangeOfMotionText(ThoracicSideBendingRight);
        public string ThoracicSidebendingLeftText => GetLossOfRangeOfMotionText(ThoracicSidebendingLeft);

        public string LumbarFlexionText => GetLossOfRangeOfMotionText(LumbarFlexion);
        public string LumbarExtensionText => GetLossOfRangeOfMotionText(LumbarExtension);
        public string LumbarRotationRightText => GetLossOfRangeOfMotionText(LumbarRotationRight);
        public string LumbarRotationLeftText => GetLossOfRangeOfMotionText(LumbarRotationLeft);
        public string LumbarSideBendingRightText => GetLossOfRangeOfMotionText(LumbarSideBendingRight);
        public string LumbarSidebendingLeftText => GetLossOfRangeOfMotionText(LumbarSidebendingLeft);
        public string LumbarSideGlidingRightText => GetLossOfRangeOfMotionText(LumbarSideGlidingRight);
        public string LumbarSideGlidingLeftText => GetLossOfRangeOfMotionText(LumbarSideGlidingLeft);

        // Segmental Mobility Test Text Properties (computed from the collection)
        public IEnumerable<string> GetSegmentalMobilityTestsText()
        {
            return SegmentalMobilityTests?.Where(test => test.TestResult.HasValue && !string.IsNullOrWhiteSpace(test.SegmentalMobilityTestText))
                .Select(test => GetSegmentalMobilityTestText(test.SegmentalMobilityTestText, test.TestResult))
                .Where(text => !string.IsNullOrEmpty(text)) ?? Enumerable.Empty<string>();
        }

        /// <summary>
        /// Helper methods for text conversion
        /// </summary>
        private static string GetSymptomResponseText(int? value)
        {
            return value switch
            {
                1 => "Increases",
                2 => "No Change",
                3 => "Decreases",
                _ => string.Empty
            };
        }

        private static string GetLossOfRangeOfMotionText(int? value)
        {
            return value switch
            {
                1 => "Major",
                2 => "Moderate",
                3 => "Minimal",
                4 => "Negligible",
                _ => string.Empty
            };
        }

        private static string GetSegmentalMobilityTestText(string testName, int? testResult)
        {
            if (!testResult.HasValue || string.IsNullOrWhiteSpace(testName))
                return string.Empty;

            string resultText = testResult.Value switch
            {
                0 => "Immobile",
                1 => "Significantly hypomobile",
                2 => "Slightly hypomobile",
                3 => "Normal",
                4 => "Slightly hypermobile",
                5 => "Significantly hypermobile",
                6 => "Unstable",
                _ => string.Empty
            };

            return string.IsNullOrEmpty(resultText) ? string.Empty : $"{testName}: {resultText}.";
        }

        #endregion

        #endregion

        #region Mobility Testing

        public List<SegmentalMobilityTestModel> SegmentalMobilityTests { get; set; }
        [Display(Name = "Segmental Mobility Comments")]
        public string SegmentalMobilityComments { get; set; }
        public bool ShowCervical { get; set; }
        public bool ShowThoracic { get; set; }
        public bool ShowLumbar { get; set; }
        [Display(Name = "Cervical Flexion")]
        public int? CervicalFlexion { get; set; }
        [Display(Name = "Cervical Extension")]
        public int? CervicalExtension { get; set; }
        [Display(Name = "Cervical Rotation Right")]
        public int? CervicalRotationRight { get; set; }
        [Display(Name = "Cervical Rotation Left")]
        public int? CervicalRotationLeft { get; set; }
        [Display(Name = "Cervical Side Bending Right")]
        public int? CervicalSideBendingRight { get; set; }
        [Display(Name = "Cervical Side Bending Left")]
        public int? CervicalSidebendingLeft { get; set; }
        [Display(Name = "Cervical Protraction")]
        public int? CervicalProtraction { get; set; }
        [Display(Name = "Cervical Retraction")]
        public int? CervicalRetraction { get; set; }
        
        [Display(Name = "Thoracic Flexion")]
        public int? ThoracicFlexion { get; set; }
        [Display(Name = "Thoracic Extension")]
        public int? ThoracicExtension { get; set; }
        [Display(Name = "Thoracic Rotation Right")]
        public int? ThoracicRotationRight { get; set; }
        [Display(Name = "Thoracic Rotation Left")]
        public int? ThoracicRotationLeft { get; set; }
        [Display(Name = "Thoracic Side Bending Right")]
        public int? ThoracicSideBendingRight { get; set; }
        [Display(Name = "Thoracic Side Bending Left")]
        public int? ThoracicSidebendingLeft { get; set; }
        
        [Display(Name = "Lumbar Flexion")]
        public int? LumbarFlexion { get; set; }
        [Display(Name = "Lumbar Extension")]
        public int? LumbarExtension { get; set; }
        [Display(Name = "Lumbar Rotation Right")]
        public int? LumbarRotationRight { get; set; }
        [Display(Name = "Lumbar Rotation Left")]
        public int? LumbarRotationLeft { get; set; }
        [Display(Name = "Lumbar Side Bending Right")]
        public int? LumbarSideBendingRight { get; set; }
        [Display(Name = "Lumbar Side Bending Left")]
        public int? LumbarSidebendingLeft { get; set; }
        [Display(Name = "Lumbar Side Gliding Right")]
        public int? LumbarSideGlidingRight { get; set; }
        [Display(Name = "Lumbar Side Gliding Left")]
        public int? LumbarSideGlidingLeft { get; set; }
        [Display(Name = "Loss of Motion Comments")]
        public string LossofMotionComments { get; set; }
        #endregion

        #region Neuro & Special Tests

        public List<MyotomeModel> Myotomes { get; set; }
        public List<DermatomeModel> Dermatomes { get; set; }
        public List<DeepTendonReflexModel> DeepTendonReflexes { get; set; }
        [Display(Name = "Neurologic Comments")]
        public string NeurologicComments { get; set; }
        
        [Display(Name = "Saddle Anesthesia")]
        public int? SaddleAnesthesia { get; set; }
        [Display(Name = "Bladder Incontinence")]
        public int? BladderIncontinence { get; set; }
        [Display(Name = "Bowel Incontinence")]
        public int? BowelIncontinence { get; set; }
        [Display(Name = "Pain Worse at Night")]
        public int? PainWorseAtNight { get; set; }
        [Display(Name = "Unexplained Weight Loss")]
        public int? UnexplainedWeightLoss { get; set; }
        [Display(Name = "Difficulty Swallowing")]
        public int? DifficultySwallowing { get; set; }
        [Display(Name = "Medical Concerns Comments")]
        public string MedicalConcernsComments { get; set; }
        public List<SpecialTestModel> SpecialTests { get; set; }
        [Display(Name = "Spinal Testing Comments")]
        public string SpinalTestingComments { get; set; }

        #endregion


        public SpineDocumentModel()
        {
            #region Overview

            #endregion

            #region Range of motion / Strength

            #endregion

            #region Static and Repeated Motion Testing

            #endregion

            #region Mobility Testing
            SegmentalMobilityTests = new List<SegmentalMobilityTestModel>();
            SegmentalMobilityComments = string.Empty;
            LossofMotionComments = string.Empty;
            #endregion

            #region Neuro & Special Tests

            Myotomes = new List<MyotomeModel>();
            Dermatomes = new List<DermatomeModel>();
            DeepTendonReflexes = new List<DeepTendonReflexModel>();
            NeurologicComments = string.Empty;
            MedicalConcernsComments = string.Empty;
            SpecialTests = new List<SpecialTestModel>();
            SpinalTestingComments = string.Empty;

            #endregion
        }
    }

    public class MyotomeModel
    {
        public int? MyotomeId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SpinalLevelCode { get; set; }
        public string SpinalLevelText { get; set; }
        public int? ResponseCode { get; set; }
        public string ResponseText { get; set; }
    }

    public class DermatomeModel
    {
        public int? DermatomeId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SpinalLevelCode { get; set; }
        public string SpinalLevelText { get; set; }
        public int? ResponseCode { get; set; }
        public string ResponseText { get; set; }
    }

    public class DeepTendonReflexModel
    {
        public int? DeepTendonReflexId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SpinalLevelCode { get; set; }
        public string SpinalLevelText { get; set; }
        public int? ResponseCode { get; set; }
        public string ResponseText { get; set; }
    }

    public class SegmentalMobilityTestModel
    {
        public int? SegmentalMobilityTestId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SegmentalMobilityTestCode { get; set; }
        public string SegmentalMobilityTestText { get; set; }
        public int? TestResult { get; set; }
        public string TestResultText { get; set; }
    }
}