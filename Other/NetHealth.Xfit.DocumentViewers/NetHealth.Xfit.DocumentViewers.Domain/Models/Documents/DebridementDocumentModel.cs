
using System;
using System.Collections.Generic;
using System.Linq;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DebridementDocumentModel : ProcedureDocumentModel
    {
        public int? DebridementPatientInstanceID { get; set; }
        public int? AreaCode { get; set; }
        public string Area { get; set; }
        public float? AreaMeasurement { get; set; }
        public int? BleedingCode { get; set; }
        public string Bleeding { get; set; }
        public int? DebridementLevelCode { get; set; }
        public string DebridementLevel { get; set; }
        public int? DescriptionCode { get; set; }
        public string Description { get; set; }
        public int? HemostasisAchievedCode { get; set; }
        public string HemostasisAchieved { get; set; }
        public int? MethodCode { get; set; }
        public string Method { get; set; }
        public string NegativeTreatmentResponseReason { get; set; }
        public int? PainControlCode { get; set; }
        public string PainControl { get; set; }
        public int? PostProceduralPainCode { get; set; }
        public string PostProceduralPain { get; set; }
        public int? ProceduralPainCode { get; set; }
        public string ProceduralPain { get; set; }
        public int? TimeOutTakenCode { get; set; }
        public string TimeOutTaken { get; set; }
        public bool TissueDebridedBone { get; set; }
        public bool TissueDebridedCallus { get; set; }
        public bool TissueDebridedCartilage { get; set; }
        public bool TissueDebridedClots { get; set; }
        public bool TissueDebridedEscharReadOnly { get; set; }
        public bool TissueDebridedExudate { get; set; }
        public bool TissueDebridedFat { get; set; }
        public bool TissueDebridedFibrin { get; set; }
        public bool TissueDebridedJointCapsule { get; set; }
        public bool TissueDebridedLigament { get; set; }
        public bool TissueDebridedMuscle { get; set; }
        public bool TissueDebridedNecroticEschar { get; set; }
        public bool TissueDebridedOther { get; set; }
        public bool TissueDebridedDevitalizedOther { get; set; }
        public bool TissueDebridedSkin { get; set; }
        public bool TissueDebridedSkinCallous { get; set; }
        public bool TissueDebridedSlough { get; set; }
        public bool TissueDebridedSubcutaneous { get; set; }
        public bool TissueDebridedTendon { get; set; }
        public bool TissueDebridedHypergranulation { get; set; }
        public bool TissueDebridedDermis { get; set; }
        public bool TissueDebridedEpidermis { get; set; }
        public bool TissueDebridedFascia { get; set; }
        public bool TissueDebridedBiofilm { get; set; }
        public bool TissueDebridedAdipose { get; set; }
        public int? TreatmentResponseCode { get; set; }
        public string TreatmentResponse { get; set; }
        public float? PostDebridementLength { get; set; }
        public float? PostDebridementWidth { get; set; }
        public float? PostDebridementDepth { get; set; }
        public float? PostDebridementArea { get; set; }
        public float? PostDebridementVolume { get; set; }
        public int? PostDebridementStageCode { get; set; }
        public string PostDebridementStage { get; set; }
        public float? PostDebridementTotalAreaDebrided { get; set; }
        public bool UseCentimeters { get; set; }
        public List<ProcedureInstrumentModel> Instruments { get; set; }
        public float? LidocaineInjPercentage { get; set; }
        public string PainControlOther { get; set; }
        public string InstrumentOther { get; set; }
        public string HemostatisOther { get; set; }
        public int? PercentageDebrided { get; set; }
        public bool PostDebridementTotalAreaManuallyOverridden { get; set; }
        public List<MedicalNecessityItemModel> MedicalNecessityItems { get; set; }
        public string MedicalNecessityItemOther { get; set; }
        public string TissueDebridedOtherText { get; set; }
        public string TissueDebridedDevitalizedOtherText { get; set; }
        public int? TissueAnalyticsEvalID { get; set; }
        public int? IsThisBurn { get; set; }
        public int? BurnSizeCode { get; set; }
        public string BurnSizeDescription { get; set; }

        #region Photo Properties
        public string PhotoFileExtension { get; set; }
        public int? NumberOfPhotos { get; set; }
        public PersonModel PhotoUser { get; set; }
        public DateTime PhotoDate { get; set; }
        #endregion

        public bool HasPostDebridementMeasurementsFilledOut
        {
            get { return (PostDebridementLength.HasValue || PostDebridementWidth.HasValue || PostDebridementDepth.HasValue || PostDebridementArea.HasValue || PostDebridementVolume.HasValue || PostDebridementStageCode.HasValue || PercentageDebrided.HasValue || PostDebridementTotalAreaDebrided.HasValue); }
        }

        #region Constructor

        public DebridementDocumentModel()
            : base()
        {
            Area = string.Empty;
            Bleeding = string.Empty;
            DebridementLevel = string.Empty;
            Description = string.Empty;
            HemostasisAchieved = string.Empty;
            Method = string.Empty;
            NegativeTreatmentResponseReason = string.Empty;
            PainControl = string.Empty;
            PostDebridementStage = string.Empty;
            PostProceduralPain = string.Empty;
            ProceduralPain = string.Empty;
            TimeOutTaken = string.Empty;
            TreatmentResponse = string.Empty;
            TissueDebridedBone = false;
            TissueDebridedCallus = false;
            TissueDebridedCartilage = false;
            TissueDebridedClots = false;
            TissueDebridedEscharReadOnly = false;
            TissueDebridedExudate = false;
            TissueDebridedFat = false;
            TissueDebridedFibrin = false;
            TissueDebridedJointCapsule = false;
            TissueDebridedLigament = false;
            TissueDebridedMuscle = false;
            TissueDebridedNecroticEschar = false;
            TissueDebridedOther = false;
            TissueDebridedDevitalizedOther = false;
            TissueDebridedSkin = false;
            TissueDebridedSkinCallous = false;
            TissueDebridedSlough = false;
            TissueDebridedSubcutaneous = false;
            TissueDebridedTendon = false;
            TissueDebridedHypergranulation = false;
            TissueDebridedDermis = false;
            TissueDebridedEpidermis = false;
            TissueDebridedFascia = false;
            TissueDebridedBiofilm = false;
            TissueDebridedAdipose = false;
            UseCentimeters = false;
            Instruments = new List<ProcedureInstrumentModel>();
            PostDebridementTotalAreaManuallyOverridden = false;
            MedicalNecessityItems = new List<MedicalNecessityItemModel>();
            MedicalNecessityItemOther = string.Empty;
            TissueDebridedOtherText = string.Empty;
            TissueDebridedDevitalizedOtherText = string.Empty;
            PhotoFileExtension = string.Empty;
            PhotoUser = new PersonModel();
            PhotoMeasurementData = new List<PhotoMeasurementDataModel>();
        }

        #endregion


        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }


    }
}