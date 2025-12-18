using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AurixEndOfTreatmentDocumentModel : BaseDocumentModel
    {
        #region Properties

        public AurixWoundModel Wound { get; set; }

        public string VisitType { get; set; }
        public bool? WoundHealed { get; set; }

        //patient data
        public string PatientBloodPressure { get; set; }
        public string PatientTemperature { get; set; }
        public string PatientRespirations { get; set; }
        public string PatientPulse { get; set; }
        public bool? PatientAntibiotics { get; set; }
        public string PatientAntibioticList { get; set; }

        //index ulcer
        public bool? UlcerBifurcated { get; set; }
        public bool? EvidenceOfBioburden { get; set; }
        public bool Erythema { get; set; }
        public bool Purulent { get; set; }
        public bool GreenColor { get; set; }
        public bool Malodorous { get; set; }
        public bool Periwound { get; set; }
        public bool Tenderness { get; set; }
        public bool Warmth { get; set; }
        public bool? PriorAurixTreatment { get; set; }

        //TEAE
        public bool? TEAE { get; set; }
        public string TEAEDescription { get; set; }
        public DateTime? TEAEStartDate { get; set; }
        public DateTime? TEAEStopDate { get; set; }
        public bool? TEAESerious { get; set; }
        public string TEAEActionTaken { get; set; }
        public string TEAERelationship { get; set; }
        public string TEAEOutcome { get; set; }

        //usual and customary care
        public bool? PatientCompliant { get; set; }
        public bool? PatientEducation { get; set; }

        //concomitant care
        public bool NoConcomitant { get; set; }
        public bool HBO { get; set; }
        public bool NPWT { get; set; }
        public bool CTP { get; set; }
        public bool ConcomitantOther { get; set; }
        public string ConcomitantOtherSpecify { get; set; }

        //ulcer specified methods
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

        //physical exam
        public bool? PhysicalExamPerformed { get; set; }
        public string GeneralHealth { get; set; }
        public string GeneralHealthSpecify { get; set; }
        public string Skin { get; set; }
        public string SkinSpecify { get; set; }
        public string ENT { get; set; }
        public string ENTSpecify { get; set; }
        public string Immunological { get; set; }
        public string ImmunologicalSpecify { get; set; }
        public string Cardiovascular { get; set; }
        public string CardiovascularSpecify { get; set; }
        public string Respiratory { get; set; }
        public string RespiratorySpecify { get; set; }
        public string Abdomen { get; set; }
        public string AbdomenSpecify { get; set; }
        public string CardiovascularPeripheral { get; set; }
        public string CardiovascularPeripheralSpecify { get; set; }
        public string Genitalia { get; set; }
        public string GenitaliaSpecify { get; set; }
        public string Endocrine { get; set; }
        public string EndocrineSpecify { get; set; }
        public string LymphNodes { get; set; }
        public string LymphNodesSpecify { get; set; }
        public string Musculoskeletal { get; set; }
        public string MusculoskeletalSpecify { get; set; }
        public string Psychiatric { get; set; }
        public string PsychiatricSpecify { get; set; }
        public string Eyes { get; set; }
        public string EyesSpecify { get; set; }
        public string SystemOther { get; set; }
        public string SystemOtherSpecify { get; set; }
        public string OtherSystemAssessed { get; set; }
        public bool? QolCompleted { get; set; }

        public int? PhysicianID { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }


        public string TreatmentName { get; set; }

        #endregion

        #region Constructor

        public AurixEndOfTreatmentDocumentModel()
        {
            Wound = new AurixWoundModel();

        }

        #endregion

    }
}
