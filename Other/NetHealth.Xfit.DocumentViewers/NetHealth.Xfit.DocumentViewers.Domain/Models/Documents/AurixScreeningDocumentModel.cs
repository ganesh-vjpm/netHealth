using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class AurixWoundModel
    {
        public int? WoundDocumentID { get; set; }
        public int? WoundAssessmentDocumentID { get; set; }
        public int? WoundID { get; set; }
        public string WoundNumber { get; set; }
        public string WoundType { get; set; }
        public string WoundLocation { get; set; }
        public string Stage { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public DateTime? DateAcquired { get; set; }
        public string Tunneling { get; set; }
        public string Undermining { get; set; }
        public string SinusTract { get; set; }
        public List<WoundAssessmentDocumentModel.UnderminingLocationModel> CurrentWoundUnderminingLocations { get; set; }
        public List<WoundAssessmentDocumentModel.TunnelingLocationModel> CurrentWoundTunnelingLocations { get; set; }
        public List<WoundAssessmentDocumentModel.SinusTractLocationModel> CurrentWoundSinusTractLocations { get; set; }
        public string DrainageAmount { get; set; }
        public string DigitalPictureTaken { get; set; }
        public string WoundDebrided { get; set; }

        public AurixWoundModel()
        {
            WoundNumber = string.Empty;
            WoundType = string.Empty;
            WoundLocation = string.Empty;
            Stage = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            Tunneling = string.Empty;
            Undermining = string.Empty;
            SinusTract = string.Empty;
            CurrentWoundTunnelingLocations = new List<WoundAssessmentDocumentModel.TunnelingLocationModel>();
            CurrentWoundUnderminingLocations = new List<WoundAssessmentDocumentModel.UnderminingLocationModel>();
            CurrentWoundSinusTractLocations = new List<WoundAssessmentDocumentModel.SinusTractLocationModel>();
            DrainageAmount = string.Empty;
            WoundDebrided = string.Empty;
        }
    }

    #endregion

   
    public class AurixScreeningDocumentModel : BaseDocumentModel
    {
        #region Properties

        public bool? PatientSignedConsentForm { get; set; }
        public DateTime? ConsentDate { get; set; }
        public int? PatientAge { get; set; }
        public DateTime? PatientBirthdate { get; set; }
        public string PatientHeight { get; set; }
        public string PatientWeight { get; set; }
        public string PatientGender { get; set; }
        public List<string> PatientRaceList { get; set; }
        public string PatientEthnicity { get; set; }
        public bool? PatientPrimaryInsuranceMedicare { get; set; }
        public bool? PatientWillingToComplyWithProtocol { get; set; }
        public string PatientTemperature { get; set; }
        public string PatientPulse { get; set; }
        public string PatientBloodPressure { get; set; }
        public string PatientRespirations { get; set; }
        public bool? PatientAntibiotics { get; set; }
        public string PatientAntibioticList { get; set; }
        public AurixWoundModel Wound { get; set; }

        public bool? FourCMBetweenIndexAndOtherUlcers { get; set; }
        public bool? MalignancyInWoundBed { get; set; }
        public bool? ActiveClinicalInfection { get; set; }
        public bool? UlcerAge30Days { get; set; }
        public bool? TreatedFor2Weeks { get; set; }
        public bool? SerumAlbuminLevels { get; set; }
        public bool? PlasmaPlateletLevels { get; set; }
        public bool? HemoglobinLevels { get; set; }

        //co-morbidiities
        public bool Diabetes { get; set; }
        public bool? InsulinDependent { get; set; }
        public bool HistorySmoking { get; set; }
        public bool RenalFailure { get; set; }
        public bool? RenalTransplant { get; set; }
        public bool PeripheralArterialDisease { get; set; }
        public bool RheumatoidArthritis { get; set; }
        public bool TransplantReceived { get; set; }
        public bool CollagenVascularDisease { get; set; }
        public bool Immunosuppressed { get; set; }
        public bool SpinalCordInjury { get; set; }

        //physical exam
        public bool? PhysicalExamPerformed { get; set; }
        public string GeneralHealth { get; set; }
        public string GeneralHealthSpecify { get; set; }
        public string Skin { get; set; }
        public string SkinSpecify { get; set; }
        public string ENT { get; set; }
        public string ENTSpecify { get; set; }
        public string Endocrine { get; set; }
        public string EndocrineSpecify { get; set; }
        public string Cardiovascular { get; set; }
        public string CardiovascularSpecify { get; set; }
        public string CardiovascularPeripheral { get; set; }
        public string CardiovascularPeripheralSpecify { get; set; }
        public string Eyes { get; set; }
        public string EyesSpecify { get; set; }
        public string Respiratory { get; set; }
        public string RespiratorySpecify { get; set; }
        public string Abdomen { get; set; }
        public string AbdomenSpecify { get; set; }
        public string Immunological { get; set; }
        public string ImmunologicalSpecify { get; set; }
        public string Genitalia { get; set; }
        public string GenitaliaSpecify { get; set; }
        public string LymphNodes { get; set; }
        public string LymphNodesSpecify { get; set; }
        public string Musculoskeletal { get; set; }
        public string MusculoskeletalSpecify { get; set; }
        public string Psychiatric { get; set; }
        public string PsychiatricSpecify { get; set; }
        public string SystemOther { get; set; }
        public string SystemOtherSpecify { get; set; }
        public string OtherSystemAssessed { get; set; }

        //lab results
        public DateTime? DateLabsPerformed { get; set; }
        public string SerumAlbuminAmount { get; set; }
        public string PlateletCountAmount { get; set; }
        public string HemoglobinAmount { get; set; }

        //vascular results
        public bool? VascularAssessment { get; set; }
        public DateTime? VascularAssessmentDate { get; set; }
        public bool? VascularPeripheralArterialDisease { get; set; }

        //index ulcer assessment
        public bool? PriorUlcer { get; set; }
        public DateTime? PriorUlcerOnsetDate { get; set; }
        public string PriorUlcerLocation { get; set; }
        public string PriorUlcerWagner { get; set; }
        public string PriorUlcerStage { get; set; }
        public bool? IndexUlcerInfection { get; set; }
        public bool? ClinicallyInfected { get; set; }
        public bool? TreatedWithAntibiotics { get; set; }

        //additional Information Section  
        public bool? EducatedAboutProtocol { get; set; }
        public bool OffloadWheelchair { get; set; }
        public bool OffloadCrutches { get; set; }
        public bool OffloadWalker { get; set; }
        public bool OffloadScooter { get; set; }
        public bool OffloadPostOpShoe { get; set; }
        public bool OffloadShoeModify { get; set; }
        public bool OffloadHalfShoe { get; set; }
        public bool OffloadInsert { get; set; }
        public bool OffloadKneeHigh { get; set; }
        public bool OffloadAnkleHigh { get; set; }
        public bool OffloadCast { get; set; }
        public bool OffloadLegBrace { get; set; }
        public bool OffloadFeltFoam { get; set; }
        public bool OffloadOther { get; set; }
        public string OffloadOtherSpecify { get; set; }
        public bool PressureAvoidPosition { get; set; }
        public bool PressureShiftPosition { get; set; }
        public bool PressureWheelchairCushion { get; set; }
        public string WheelchairCushionType { get; set; }
        public bool PressureOther { get; set; }
        public string PressureOtherSpecify { get; set; }
        public bool PressureTurn2Hours { get; set; }
        public bool Pressure30DegreeLift { get; set; }
        public bool PressureHeelOffloading { get; set; }
        public bool PressureBedMattress { get; set; }
        public string PressureBedMattressType { get; set; }
        public bool PressureOtherBed { get; set; }
        public string PressureOtherBedSpecify { get; set; }
        public bool Profore { get; set; }
        public bool Stockings { get; set; }
        public bool ShortStretch { get; set; }
        public bool CobanLayer { get; set; }
        public bool ProforeLight { get; set; }
        public bool UnnasBoot { get; set; }
        public bool OtherCompressionMethodType { get; set; }
        public string CompressionMethodTypeSpecify { get; set; }
        public bool? QolCompleted { get; set; }


        public bool? AllergyToAurix { get; set; }
        public bool? ConcurrentlyTreatedWound { get; set; }
        public bool? AdequateVenousAccess { get; set; }
        public bool? CognitivelyImpaired { get; set; }
        public bool? HasDiabetes { get; set; }
        public bool? DiabeticFootUlcer { get; set; }
        public bool? OffloadingRegimen { get; set; }
        public bool? VenousDisease { get; set; }
        public bool? UlcerBetweenKneeAndAnkle { get; set; }
        public bool? VenousUlcerSize { get; set; }
        public bool? DemonstratedCompressionRegimen { get; set; }
        public bool? PressureUlcerOverStageOne { get; set; }
        public bool? PressureUlcerLocatedHeel { get; set; }
        public bool? DiabeticUlcerSize { get; set; }
        public bool? DiabeticUlcerNotDfu { get; set; }
        public bool? VenousUlcerNotVlu { get; set; }
        public bool? PressureUlcerNotPu { get; set; }
        public bool? PressureUlcerLifeExpect { get; set; }
        public bool? PressureUlcerSize { get; set; }
        public bool? PressureReliefRegimen { get; set; }
        public bool PassedScreening { get; set; }
        public bool CreateTreatmentForm { get; set; }
        public int? PhysicianID { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }

        public string TreatmentName { get; set; }
        public string TreatmentCode { get; set; }
        public DateTime? RandomizationDate { get; set; }
        public int? RandomizationNumber { get; set; }

        //Debridement Measurements
        public float? PostDebridementLength { get; set; }
        public float? PostDebridementWidth { get; set; }
        public float? PostDebridementDepth { get; set; }

        #endregion

        #region Constructor

        public AurixScreeningDocumentModel()
        {
            PatientRaceList = new List<string>();
            Wound = new AurixWoundModel();
        }

        #endregion

    }
}
