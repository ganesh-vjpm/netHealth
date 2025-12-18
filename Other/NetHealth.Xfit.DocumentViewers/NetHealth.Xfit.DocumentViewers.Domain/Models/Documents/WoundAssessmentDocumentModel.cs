

using System;
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WoundAssessmentDocumentModel : BaseDocumentModel
    {
        #region Properties

        public int? WoundAssessmentID { get; set; }
        public bool IsTissueAnalyticsAssessment { get; set; }

        #region Wound Properties
        public int? WoundID { get; set; }
        public string WoundNumber { get; set; }
        public string WoundLocation { get; set; }
        public int? WoundTypeCode { get; set; }
        public string WoundType { get; set; }
        public int? PrimaryWoundEtiologyTypeCode { get; set; }
        public string PrimaryWoundEtiologyType { get; set; }
        public DateTime? DateAcquired { get; set; }
        public int? WoundStatusCode { get; set; }
        public string WoundStatus { get; set; }
        public string BurnType { get; set; }
        public string BiteType { get; set; }
        public string InflammatoryUlcerType { get; set; }
        public string ComorbidHistory { get; set; }
        public bool ClusteredWound { get; set; }
        public string WoundingEvent { get; set; }
        public int? WeeksTreated { get; set; }
        public bool PendingAmputationOnPresentation { get; set; }
        public string SecondaryType { get; set; }
        public string WoundCondition { get; set; }
        public int? WoundConditionCode { get; set; }
        public string WoundEncounter { get; set; }

        //BWAT Related Fields
        public int? BWATScore { get; set; }
        public string DepthDescription { get; set; }
        public string Edges { get; set; }
        public string NecroticTissueType { get; set; }
        public string NecroticTissueAmount { get; set; }
        public string ExudateType { get; set; }
        public string ExudateAmountBWAT { get; set; }
        public string SkinColorSurroundingWound { get; set; }
        public string PeripheralTissueEdema { get; set; }
        public string PeripheralTissueInduration { get; set; }
        public string GranulationTissueType { get; set; }
        public string EpithelializationBWAT { get; set; }

        #endregion

        #region Photo Properties
        public string PhotoFileExtension { get; set; }
        public int? NumberOfPhotos { get; set; }
        public PersonModel PhotoUser { get; set; }
        public DateTime PhotoDate { get; set; }
        #endregion

        #region PUSH tool Properties
        public int? PushScore { get; set; }
        public int? PushExudateAmountCode { get; set; }
        public string PushExudateAmount { get; set; }
        public int? PushTissueTypeCode { get; set; }
        public string PushTissueType { get; set; }
        public int? TreatmentDuration { get; set; }
        #endregion

        #region Measurement Properties
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public bool NoMeasurableDepth { get; set; }
        public float? Area { get; set; }
        public float? Volume { get; set; }

        public int? HypergranulatedCode { get; set; }
        public string Hypergranulated { get; set; }
        public int? TunnelingOrUnderminingCode { get; set; }
        public string TunnelingOrUndermining { get; set; }
        public int? TunnelingOrUnderminingPositionCode { get; set; }
        public string TunnelingOrUnderminingPosition { get; set; }
        public float? TunnelingUnderminingDistance { get; set; }
        public int? TunnelingCode { get; set; }
        public string Tunneling { get; set; }
        public int? UnderminingCode { get; set; }
        public string Undermining { get; set; }
        public int? SinusTractCode { get; set; }
        public string SinusTract { get; set; }
        public List<TunnelingLocationModel> TunnelingLocations;
        public List<UnderminingLocationModel> UnderminingLocations;
        public List<SinusTractLocationModel> SinusTractLocations;
        /// <summary>National Healing Specific Property</summary>
        public int? ClusteredQuantity { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? PercentOfInitialWoundArea { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? PercentOfInitialWoundVolume { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? EpithelializationCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string Epithelialization { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? PercentReductionFromInitialWoundArea { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? PercentReductionFromInitialWoundVolume { get; set; }
        /// <summary>Used on Physician Console for quick saving of measurements only </summary>
        public bool MeasurementOnlyAssessment { get; set; }
        /// <summary>Accelecare AWP Facility Specific Property</summary>
        public bool PerNursingAssessment { get; set; }

        #endregion

        #region Wound Description Properties
        public int? WoundProgressCode { get; set; }
        public string WoundProgress { get; set; }
        public int? StageCode { get; set; }
        public string Stage { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? WagnerVerificationCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string WagnerVerification { get; set; }
        public int? PulseCode { get; set; }
        public string Pulse { get; set; }
        public int? ExposedTendonCode { get; set; }
        public string ExposedTendon { get; set; }
        public int? ExposedTendonNecrosisCode { get; set; }
        public string ExposedTendonNecrosis { get; set; }
        public int? ExposedLigamentCode { get; set; }
        public string ExposedLigament { get; set; }
        public int? ExposedLigamentNecrosisCode { get; set; }
        public string ExposedLigamentNecrosis { get; set; }
        public int? ExposedMuscleCode { get; set; }
        public string ExposedMuscle { get; set; }
        public int? ExposedMuscleNecrosisCode { get; set; }
        public string ExposedMuscleNecrosis { get; set; }
        public int? ExposedJointCode { get; set; }
        public string ExposedJoint { get; set; }
        public int? ExposedJointNecrosisCode { get; set; }
        public string ExposedJointNecrosis { get; set; }
        public int? ExposedBoneCode { get; set; }
        public string ExposedBone { get; set; }
        public int? ExposedBoneNecrosisCode { get; set; }
        public string ExposedBoneNecrosis { get; set; }
        public int? CapsuleExposedCode { get; set; }
        public string CapsuleExposed { get; set; }
        public int? CapsuleExposedNecrosisCode { get; set; }
        public string CapsuleExposedNecrosis { get; set; }
        public int? ExposedAdiposeCode { get; set; }
        public string ExposedAdipose { get; set; }
        public int? ExposedAdiposeNecrosisCode { get; set; }
        public string ExposedAdiposeNecrosis { get; set; }
        public int? SuspectedOsteomyelitisCode { get; set; }
        public string SuspectedOsteomyelitis { get; set; }
        public int? PainCode { get; set; }
        public string Pain { get; set; }
        public int? ColorCode { get; set; }
        public string Color { get; set; }
        public int? SurroundingSkinColorCode { get; set; }
        public string SurroundingSkinColor { get; set; }
        public int? SurroundingSkinCode { get; set; }
        public string SurroundingSkin { get; set; }
        public int? CultureSentCode { get; set; }
        public string CultureSent { get; set; }
        public DateTime? DateSent { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? FoulOdorAfterCleansingCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string FoulOdorAfterCleansing { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool FoulOdorDueToProductUse { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? HBOClassificationCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string HBOClassification { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string WagnerVerification_Method { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string WagnerVerification_Rationale { get; set; }
        #endregion

        #region WoundBase Properties
        public int? ExudateCode { get; set; }
        public string Exudate { get; set; }
        public int? ExudateAmountCode { get; set; }
        public string ExudateAmount { get; set; }
        public int? OdorCode { get; set; }
        public string Odor { get; set; }
        public int? WoundMarginCode { get; set; }
        public string WoundMargin { get; set; }
        public int? SloughLessThan20Code { get; set; }
        public string SloughLessThan20 { get; set; }
        public int? PeriWoundSkinCode { get; set; }
        public string PeriWoundSkin { get; set; }
        public int? DryBlackEscharCode { get; set; }
        public string DryBlackEschar { get; set; }
        public int? BogginessCode { get; set; }
        public string Bogginess { get; set; }
        public int? DryEscharFluctuanceCode { get; set; }
        public string DryEscharFluctuance { get; set; }
        public int? MoistBlackEscharCode { get; set; }
        public string MoistBlackEschar { get; set; }
        public int? AdherentYellowSloughCode { get; set; }
        public string AdherentYellowSlough { get; set; }
        public int? MoistYellowSloughCode { get; set; }
        public string MoistYellowSlough { get; set; }
        public int? RedGranulationCode { get; set; }
        public string RedGranulation { get; set; }
        public int? GranulationColorGreyCode { get; set; }
        public string GranulationColorGrey { get; set; }
        public int? GranulationColorRedCode { get; set; }
        public string GranulationColorRed { get; set; }
        public int? GranulationColorPinkCode { get; set; }
        public string GranulationColorPink { get; set; }
        public int? GranulationHypergranulatedCode { get; set; }
        public string GranulationHypergranulated { get; set; }
        public int? NonGranulationCode { get; set; }
        public string NonGranulation { get; set; }
        public int? NonGranulationBiofilmCode { get; set; }
        public string NonGranulationBiofilm { get; set; }
        public int? NonGranulationDessicatedCode { get; set; }
        public string NonGranulationDessicated { get; set; }
        public int? SloughCode { get; set; }
        public string Slough { get; set; }
        public int? EscharCode { get; set; }
        public string Eschar { get; set; }
        public int? GranulationTextureCode { get; set; }
        public string GranulationTexture { get; set; }
        public int? EpithializationCode { get; set; }
        public string Epithialization { get; set; }
        public int? OtherCode { get; set; }
        public string Other { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? GranulationAmountCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string GranulationAmount { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool GranulationQualityRed { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool GranulationQualityPink { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool GranulationQualityPale { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool GranulationQualityHypertrophic { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? NecroticAmountCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string NecroticAmount { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool NecroticTypeBlackEschar { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool NecroticTypeYellowSlough { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool NecroticTypeWetHydrated { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool NecroticTypeDryDessicated { get; set; }

        #endregion

        #region Misc Properties
        public int? LowerExtremityEdemaCode { get; set; }
        public string LowerExtremityEdema { get; set; }
        public int? InadequateNutritionCode { get; set; }
        public string InadequateNutrition { get; set; }
        public int? ImmobilityCode { get; set; }
        public string Immobility { get; set; }
        public int? ProtectiveSensationCode { get; set; }
        public string ProtectiveSensation { get; set; }
        public int? DecreasedPerfusionCode { get; set; }
        public string DecreasedPerfusion { get; set; }
        public bool? NurseOnlyVisit { get; set; }
        public bool UseCentimeters { get; set; }
        #endregion

        #region Wound Procedures Properties
        public DateTime? DateNotifiedDietary { get; set; }
        public DateTime? DateNotifiedFamily { get; set; }
        public DateTime? DateNotifiedPhysician { get; set; }
        public int? PlanofCareUpdatedCode { get; set; }
        public string PlanofCareUpdated { get; set; }
        public int? TreatmentResponseCode { get; set; }
        public string TreatmentResponse { get; set; }
        public int? TreatmentCode { get; set; }
        public string Treatment { get; set; }
        public int? ParingCode { get; set; }
        public string Paring { get; set; }
        public int? HyperGranTreatedCode { get; set; }
        public string HyperGranTreated { get; set; }
        #endregion

        #region Texture Properties
        public bool? NormalTexture { get; set; }
        public int? EdemaCode { get; set; }
        public string Edema { get; set; }
        public int? EdemaNumericExtentCode { get; set; }
        public string EdemaNumericExtent { get; set; }
        public int? IndurationCode { get; set; }
        public string Induration { get; set; }
        public int? BrawnyIndurationCode { get; set; }
        public string BrawnyInduration { get; set; }
        public int? CallusCode { get; set; }
        public string Callus { get; set; }
        public int? FriableCode { get; set; }
        public string Friable { get; set; }
        public int? RashCode { get; set; }
        public string Rash { get; set; }
        public int? NecroticTissueCode { get; set; }
        public string NecroticTissue { get; set; }
        public int? ExcoriationCode { get; set; }
        public string Excoriation { get; set; }
        public int? CrepitusCode { get; set; }
        public string Crepitus { get; set; }
        public int? FluctuanceCode { get; set; }
        public string Fluctuance { get; set; }
        public int? CellulitisCode { get; set; }
        public string Cellulitis { get; set; }
        // formerly WoundPath Only, but WTN has requested "Scar Tissue."  Using this field.
        public int? ScarringCode { get; set; }
        public string Scarring { get; set; }
        public int? ShinyCode { get; set; }
        public string Shiny { get; set; }
        public int? DenudedCode { get; set; }
        public string Denuded { get; set; }

        #endregion

        #region Moisture Properties
        public bool? NormalMoisture { get; set; }
        public int? MacerationCode { get; set; }
        public string Maceration { get; set; }
        public int? DryScalyCode { get; set; }
        public string DryScaly { get; set; }
        public int? MoistCode { get; set; }
        public string Moist { get; set; }
        #endregion

        #region Color Properties
        public bool? NormalColor { get; set; }
        public int? RuborCode { get; set; }
        public string Rubor { get; set; }
        public int? ErythemaCode { get; set; }
        public string Erythema { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool ErythemaLocCircumferential { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool ErythemaLocRedStreaks { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? ErythemaMeasurementTypeCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string ErythemaMeasurementType { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public decimal? ErythemaMeasurement { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? ErythemaChangeCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string ErythemaChange { get; set; }
        public int? PallorCode { get; set; }
        public string Pallor { get; set; }
        public int? CyanosisCode { get; set; }
        public string Cyanosis { get; set; }
        public int? AtrophieBlancheCode { get; set; }
        public string AtrophieBlanche { get; set; }
        public int? HemosiderosisCode { get; set; }
        public string Hemosiderosis { get; set; }
        public int? EcchymosisCode { get; set; }
        public string Ecchymosis { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public int? MottledCode { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string Mottled { get; set; }

        #endregion

        #region Temperature Properties
        public int? TemperatureCode { get; set; }
        public string Temperature { get; set; }
        public bool TendernessOnPalpation { get; set; }
        #endregion

        #region Signs & Symptoms of Infection Properties

        public int? SystematicInfectionCode { get; set; }
        public string SystematicInfection { get; set; }
        public bool? SSSignsAndSymptoms { get; set; }
        public bool? SSCAndSPending { get; set; }
        public bool? SSXRay { get; set; }
        public bool? SSConfirmedLocal { get; set; }
        public bool? SSConfirmedSystemic { get; set; }
        public bool? SSSystemicAntibiotics { get; set; }
        public bool? SSTopicalAntibiotics { get; set; }

        // WTN Signs and Symptoms - only available when Signs and Symptoms is selected.
        public bool? SSAbscess { get; set; }
        public bool? SSInflammationExtendingToBone { get; set; }
        public bool? SSPoorlyDefinedErythemalBorder { get; set; }
        public bool? SSWarmthExtendingBeyondLocalPeriWound { get; set; }
        public bool? SSFever { get; set; }
        public bool? SSIncreasedEdema { get; set; }
        public bool? SSNewOnset { get; set; }
        public bool? SSMalaise { get; set; }
        public bool? SSDrainageDisproportionate { get; set; }
        public bool? SSDrainageThick { get; set; }
        public bool? SSFoulWoundOdor { get; set; }
        public bool? SSWoundStalling { get; set; }
        public bool? SSPocketing { get; set; }
        public bool? SSChangesInGranulationTissue { get; set; }
        public int? SSInfectionSeverityCode { get; set; }
        public string SSInfectionSeverity { get; set; }
        public bool? SSOther { get; set; }
        public string SSOtherDescription { get; set; }

        #endregion

        #region Adherence Properties
        public int? GeneralComplianceCode { get; set; }
        public string GeneralCompliance { get; set; }
        public int? ComplianceExerciseCode { get; set; }
        public string ComplianceExercise { get; set; }
        public int? ComplianceCompressionCode { get; set; }
        public string ComplianceCompression { get; set; }
        public int? ComplianceHBOVisitsCode { get; set; }
        public string ComplianceHBOVisits { get; set; }
        public int? ComplianceWoundVisitsCode { get; set; }
        public string ComplianceWoundVisits { get; set; }
        public int? ComplianceDietCode { get; set; }
        public string ComplianceDiet { get; set; }
        public int? ComplianceOffloadCode { get; set; }
        public string ComplianceOffload { get; set; }
        public int? ComplianceMedicationCode { get; set; }
        public string ComplianceMedication { get; set; }
        public int? ComplianceDressingCode { get; set; }
        public string ComplianceDressing { get; set; }
        public int? ComplianceLimbCode { get; set; }
        public string ComplianceLimb { get; set; }
        public string ComplianceOther { get; set; }
        public int? ComplianceSmokingCode { get; set; }
        public string ComplianceSmoking { get; set; }
        #endregion

        #region Products Used
        /// <summary>National Healing Specific Property</summary>
        public bool UlcerCleansingRinsedSaline { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool UlcerCleansingIrrigatedSaline { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool UlcerCleansingWoundCleanser { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool UlcerCleansingOther { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string UlcerCleansingOtherDesc { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool UlcerCleansingNotCleansed { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string UlcerCleansingNotCleansedDesc { get; set; }

        /// <summary>National Healing Specific Property</summary>
        public bool TopicalAnestheticNone { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool TopicalAnestheticLidocaine4Percent { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool TopicalAnestheticLidocaine5Percent { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public bool TopicalAnestheticOther { get; set; }
        /// <summary>National Healing Specific Property</summary>
        public string TopicalAnestheticOtherDesc { get; set; }
        #endregion

        #region Advanced Products Properties
        public List<AdvancedProductModel> ProductsUsed;
        #endregion

        public bool? PainPatientIsNotEligible { get; set; }
        public string PainPatientIsNotEligibleReason { get; set; }
        public string PainPatientIsNotEligibleReasonOther { get; set; }

        #endregion

        #region Constructors

        public WoundAssessmentDocumentModel()
        {

            WoundNumber = string.Empty;
            WoundLocation = string.Empty;
            WoundType = string.Empty;
            WoundStatus = string.Empty;
            ComorbidHistory = string.Empty;
            ClusteredWound = false;
            WoundingEvent = string.Empty;
            PendingAmputationOnPresentation = false;
            SecondaryType = string.Empty;
            PhotoFileExtension = string.Empty;
            PhotoUser = new PersonModel();
            PushExudateAmount = string.Empty;
            PushTissueType = string.Empty;
            Hypergranulated = string.Empty;
            TunnelingOrUndermining = string.Empty;
            TunnelingOrUnderminingPosition = string.Empty;
            Tunneling = string.Empty;
            Undermining = string.Empty;
            SinusTract = string.Empty;
            WoundProgress = string.Empty;
            Stage = string.Empty;
            Pulse = string.Empty;
            ExposedTendon = string.Empty;
            ExposedTendonNecrosis = string.Empty;
            ExposedLigament = string.Empty;
            ExposedLigamentNecrosis = string.Empty;
            ExposedMuscle = string.Empty;
            ExposedMuscleNecrosis = string.Empty;
            ExposedJoint = string.Empty;
            ExposedJointNecrosis = string.Empty;
            ExposedBone = string.Empty;
            ExposedBoneNecrosis = string.Empty;
            CapsuleExposed = string.Empty;
            CapsuleExposedNecrosis = string.Empty;
            ExposedAdipose = string.Empty;
            ExposedAdiposeNecrosis = string.Empty;
            SuspectedOsteomyelitis = string.Empty;
            Pain = string.Empty;
            PainPatientIsNotEligibleReason = string.Empty;
            PainPatientIsNotEligibleReasonOther = string.Empty;
            Color = string.Empty;
            SurroundingSkinColor = string.Empty;
            SurroundingSkin = string.Empty;
            CultureSent = string.Empty;
            Exudate = string.Empty;
            ExudateAmount = string.Empty;
            Odor = string.Empty;
            WoundMargin = string.Empty;
            SloughLessThan20 = string.Empty;
            PeriWoundSkin = string.Empty;
            DryBlackEschar = string.Empty;
            Bogginess = string.Empty;
            Fluctuance = string.Empty;
            MoistBlackEschar = string.Empty;
            AdherentYellowSlough = string.Empty;
            MoistYellowSlough = string.Empty;
            RedGranulation = string.Empty;
            GranulationColorGrey = string.Empty;
            GranulationColorRed = string.Empty;
            GranulationColorPink = string.Empty;
            GranulationHypergranulated = string.Empty;
            NonGranulation = string.Empty;
            NonGranulationBiofilm = string.Empty;
            NonGranulationDessicated = string.Empty;
            Slough = string.Empty;
            Eschar = string.Empty;
            GranulationTexture = string.Empty;
            Epithialization = string.Empty;
            Other = string.Empty;
            LowerExtremityEdema = string.Empty;
            InadequateNutrition = string.Empty;
            Immobility = string.Empty;
            ProtectiveSensation = string.Empty;
            DecreasedPerfusion = string.Empty;
            PlanofCareUpdated = string.Empty;
            TreatmentResponse = string.Empty;
            Treatment = string.Empty;
            Paring = string.Empty;
            HyperGranTreated = string.Empty;
            Edema = string.Empty;
            EdemaNumericExtent = string.Empty;
            Induration = string.Empty;
            BrawnyInduration = string.Empty;
            Callus = string.Empty;
            Friable = string.Empty;
            Rash = string.Empty;
            NecroticTissue = string.Empty;
            Excoriation = string.Empty;
            Crepitus = string.Empty;
            Fluctuance = string.Empty;
            Cellulitis = string.Empty;
            Shiny = string.Empty;
            Denuded = string.Empty;
            Maceration = string.Empty;
            DryScaly = string.Empty;
            Moist = string.Empty;
            Rubor = string.Empty;
            Erythema = string.Empty;
            Pallor = string.Empty;
            Cyanosis = string.Empty;
            AtrophieBlanche = string.Empty;
            Hemosiderosis = string.Empty;
            Ecchymosis = string.Empty;
            Temperature = string.Empty;
            SystematicInfection = string.Empty;
            GeneralCompliance = string.Empty;
            ComplianceExercise = string.Empty;
            ComplianceCompression = string.Empty;
            ComplianceHBOVisits = string.Empty;
            ComplianceWoundVisits = string.Empty;
            ComplianceDiet = string.Empty;
            ComplianceOffload = string.Empty;
            ComplianceMedication = string.Empty;
            ComplianceDressing = string.Empty;
            ComplianceLimb = string.Empty;
            ComplianceOther = string.Empty;
            ComplianceSmoking = string.Empty;
            Scarring = string.Empty;
            ErythemaMeasurementType = string.Empty;
            ErythemaChange = string.Empty;
            Mottled = string.Empty;
            HBOClassification = string.Empty;
            WagnerVerification_Method = string.Empty;
            WagnerVerification_Rationale = string.Empty;
            TunnelingLocations = new List<TunnelingLocationModel>();
            UnderminingLocations = new List<UnderminingLocationModel>();
            SinusTractLocations = new List<SinusTractLocationModel>();
            UlcerCleansingOtherDesc = string.Empty;
            UlcerCleansingNotCleansedDesc = string.Empty;
            TopicalAnestheticOtherDesc = string.Empty;
            SSOtherDescription = string.Empty;
            ProductsUsed = new List<AdvancedProductModel>();
            PerNursingAssessment = false;
            PhotoMeasurementData = new List<PhotoMeasurementDataModel>();
            WoundEncounter = string.Empty;

            //BWAT related fields
            DepthDescription = string.Empty;
            Edges = string.Empty;
            NecroticTissueType = string.Empty;
            NecroticTissueAmount = string.Empty;
            ExudateAmountBWAT = string.Empty;
            ExudateType = string.Empty;
            SkinColorSurroundingWound = string.Empty;
            PeripheralTissueEdema = string.Empty;
            PeripheralTissueInduration = string.Empty;
            GranulationTissueType = string.Empty;
            EpithelializationBWAT = string.Empty;
        }
        public WoundAssessmentDocumentModel(BaseDocumentModel inheritDocument)
           : this()
        {
            var woundDocument = inheritDocument as WoundDocumentModel;
            WoundID = woundDocument.WoundID;
            WoundNumber = woundDocument.WoundNumber;
            //WoundLocation = woundDocument.WoundLocationDescription;
            WoundType = woundDocument.Type;
            PrimaryWoundEtiologyType = woundDocument.PrimaryWoundEtiologyType;
            PrimaryWoundEtiologyTypeCode = woundDocument.PrimaryWoundEtiologyTypeCode;
            WoundTypeCode = woundDocument.TypeCode;
            DateAcquired = woundDocument.DateAcquired;
            WoundStatusCode = woundDocument.WoundStatusCode;
            WoundStatus = woundDocument.WoundStatus;
            BurnType = woundDocument.WoundBurnType;
            BiteType = woundDocument.BiteType;
            InflammatoryUlcerType = woundDocument.InflammatoryUlcerType;
        }

        #endregion



        #region Member Classes

        public class AdvancedProductModel
        {
            public int? AdvancedProductID;
            public string AdvancedProductName;

            public AdvancedProductModel()
            {
                AdvancedProductName = string.Empty;
            }
        }

        public class TunnelingLocationModel
        {
            /// <summary>Gets or sets the position of this tunneling location.</summary>
            public int? PositionCode { get; set; }
            public string Position { get; set; }
            /// <summary>Gets or sets the distances of this tunneling location.</summary>
            public float? Distance { get; set; }
            public TunnelingLocationModel()
            {
                Position = string.Empty;
            }
        }

        public class UnderminingLocationModel
        {
            /// <summary>Gets or sets the position of this undermining location.</summary>
            public int? StartingPositionCode { get; set; }
            public string StartingPosition { get; set; }
            /// <summary>Gets or sets the ending position of this underminging location</summary>
            public int? EndingPositionCode { get; set; }
            public string EndingPosition { get; set; }
            /// <summary>Gets or sets the distances of this undermining location.</summary>
            public float? Distance { get; set; }
            public string UnderminingWoundMargin { get; set; }

            public UnderminingLocationModel()
            {
                StartingPosition = string.Empty;
                EndingPosition = string.Empty;
                UnderminingWoundMargin = string.Empty;
            }
        }

        public class SinusTractLocationModel
        {
            /// <summary>Gets or sets the position of this tunneling location.</summary>
            public int? PositionCode { get; set; }
            public string Position { get; set; }
            /// <summary>Gets or sets the distances of this tunneling location.</summary>
            public float? Distance { get; set; }

            public SinusTractLocationModel()
            {
                Position = string.Empty;
            }
        }

        #endregion

        #region IPhotoDocument Members

        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }

        #endregion

    }
}