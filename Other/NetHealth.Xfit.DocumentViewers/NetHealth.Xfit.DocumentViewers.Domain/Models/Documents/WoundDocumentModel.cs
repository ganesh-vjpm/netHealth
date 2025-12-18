
using System;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WoundDocumentModel : BaseDocumentModel
    {
        //Base Wound Properties
        public int? WoundID { get; set; }
        public string WoundNumber { get; set; }
        public int? WoundStatusCode { get; set; }
        public string WoundStatus { get; set; }
        public bool? AuditPerformed { get; set; }
        public string Anterior_Dorsal { get; set; }
        public string Anterior_Posterior { get; set; }
        public DateTime? DateAcquired { get; set; }
        public string Inferior_Superior { get; set; }
        public string Left_Right { get; set; }
        public int? LocationCode { get; set; }
        public string Location { get; set; }
        public string Medial_Lateral { get; set; }
        public string Proximal_Distal { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public int? WoundBurnTypeCode { get; set; }
        public string WoundBurnType { get; set; }
        public int? BiteTypeCode { get; set; }
        public string BiteType { get; set; }
        public int? InflammatoryUlcerTypeCode { get; set; }
        public string InflammatoryUlcerType { get; set; }

        public string WoundTypeOther { get; set; }
        public string BodyPartOther { get; set; }
        //WE-1988
        public int? PrimaryWoundEtiologyTypeCode { get; set; }
        public string PrimaryWoundEtiologyType { get; set; }
        /// <summary>Gets or sets whether this wound was acquired at the facility.</summary>
        /// <remarks>Saved value of yes / no codetable.</remarks>
        public int? AcquiredAtFacilityCode { get; set; }
        public string AcquiredAtFacility { get; set; }
        /// <summary>Gets or sets whether this wound is new or recurrent.</summary>
        /// <remarks>Saved value of yes / no codetable.</remarks>
        public int? NewOrRecurrentCode { get; set; }
        public string NewOrRecurrent { get; set; }
        /// <summary>Gets or sets the date the wound's state was assessed as healed.</summary>
        /// <remarks>When WoundStatus is set to an outcome state, this needs to be saved.</remarks>
        public DateTime? DateWoundHealed { get; set; }
        /// <summary>Gets or sets the date the wound was assessed.</summary>
        public DateTime? AssessmentDate { get; set; }
        public int? UnitAcquiredCode { get; set; }
        public string UnitAcquired { get; set; }
        /// <summary>Gets or sets whether this wound was avoidable.</summary>
        public int? AvoidableWoundCode { get; set; }
        public string AvoidableWound { get; set; }
        /// <summary>Gets or sets whether this wound is currently "active".</summary>
        public bool ActiveWound { get; set; }
        public DateTime? DateInactive { get; set; }
        /// <summary>Gets or sets a costom description of the location for a wound.</summary>
        public string CustomLocationDescription { get; set; }
        /// <summary>Gets or sets the original wound ID.</summary>
        /// <remarks>When a wound is considered a delayed reucrrence it is linked to the original wound.
        /// This is necessary since the system considers it a new wound even though it is not by the health care
        /// world.</remarks>
        public int? OriginalWoundID { get; set; }
        /// <summary>Gets or sets whether this wound was a delayed recurrence.</summary>
        /// <remarks>Delayed recurrence refers to wounds which were previosly thought to be healed but
        /// have recurred less than 30 days from the time the wound was thought to be healed.  Generally,
        /// if a wound reappears after 30 days it is considered a new wound in the Wound Care domain.  Within
        /// the system, all are "new wounds" but in the health care domain there is a distinction.</remarks>
        public int? DelayedRecurrence { get; set; }
        /// <summary>Gets or sets the discharge status for this patient.</summary>
        public int? PatientDischargeStatus { get; set; }
        public string PatientDischargeStatusDescription { get; set; }
        /// <summary>Gets or sets whether this wouund was the result of an accident.</summary>
        /// <remarks>This field was added to support KCI settings.</remarks>
        public int? ResultOfAccidentCode { get; set; }
        public string ResultOfAccident { get; set; }
        /// <summary>Gets or sets the date of the accident.</summary>
        /// <remarks>This field was added to support KCI settings.</remarks>
        public DateTime? DateOfAccident { get; set; }
        /// <summary>Gets or sets the accident type.</summary>
        /// <remarks>This field was added to support KCI settings.</remarks>
        public int? AccidentTypeCode { get; set; }
        public string AccidentType { get; set; }
        /// <summary>Gets or sets the party responsible for the accident.</summary>
        /// <remarks>This field was added to support KCI settings.</remarks>
        public string ResponsibleParty { get; set; }
        /// <summary>For National Healing Client</summary>
        public int? WoundingEventCode { get; set; }
        /// <summary>For National Healing Client</summary>
        public string WoundingEvent { get; set; }
        /// <summary>For National Healing Client</summary>
        public string WoundingEventNotes { get; set; }
        /// <summary>For National Healing Client</summary>
        public int? SecondaryTypeCode { get; set; }
        /// <summary>For National Healing Client</summary>
        public string SecondaryType { get; set; }
        /// <summary>Wound Condition</summary>
        public int? WoundConditionCode { get; set; }
        /// <summary>Wound Condition </summary>
        public string WoundCondition { get; set; }
        /// <summary>For National Healing Client</summary>
        public string TypeNotes { get; set; }
        /// <summary>For National Healing Client</summary>
        public string SecondaryTypeNotes { get; set; }
        /// <summary>For National Healing Client</summary>
        public int? DirectionalCode { get; set; }
        /// <summary>For National Healing Client</summary>
        public string Directional { get; set; }
        /// <summary>For National Healing Client</summary>
        public bool WoundRecurrence { get; set; }
        /// <summary>For National Healing Client</summary>
        public bool PendingAmputationOnPresentation { get; set; }
        /// <summary>For National Healing Client</summary>
        public bool ClusteredWound { get; set; }
        public int? OriginalResolvedWoundID { get; set; }
        public string OriginalResolvedWoundDescription { get; set; }
        public int? ResolvedRecurrence { get; set; }
        public int? TBSAPctCode { get; set; }
        public string TBSAPct { get; set; }
        public int? DischargedFromBurnCenterCode { get; set; }
        public string DischargedFromBurnCenter { get; set; }

        private DateTime? _firstAssessmentDate;
        private int? _firstAssessmentID;
        private DateTime? _lastAssessmentDate;
        private int? _lastAssessmentID;
        private bool _gotFirstAndLastMetaData = false;

    }

    public enum NationalHealingClientWoundEtiology
    {
        PressureUlcer = 1,
        Trauma = 12,
        Vasculitic = 13,
        Burn = 16,
        BacterialAbscess = 112,
        BacterialCellulitis = 113,
        BacterialOsteomyelitis = 114,
        DiabeticFootUlcerIschemic = 115,
        DiabeticFootUlcerNeuropathic = 116,
        DiabeticFootUlcerNeuroIschemic = 117,
        InflammatoryImmune = 118,
        InflamatoryPyodermaGangrenosum = 119,
        IschemicAterialUlcerAtherosclerosis = 120,
        Malignancy = 121,
        NeuropathicNondiabetic = 122,
        AtypicalFacticial = 123,
        AtypicalInfectionDeepSystemicFungal = 124,
        AtypicalInfectionMycobacterium = 125,
        AtypicalOther = 126,
        SickleCellUlcer = 127,
        SurgicalDehiscence = 128,
        SurgicalOpenSurgicalWound = 129,
        ToBeDetermined = 130,
        Vasculopathic = 131,
        VenousInsufficiency = 132
    }
}