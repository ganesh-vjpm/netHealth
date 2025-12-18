using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTRehabTechnologiesOrderDocumentModel : NPWTConnectionsOrderDocumentModel
    {
        public string MissingRequiredFields { get; set; }
        public bool AlreadySent { get; set; }

        public string PatientFirstName { get; set; }
        public string PatientLastName { get; set; }
        public DateTime? PatientDOB { get; set; }
        
        public AddressModel PatientAddress { get; set; }
        public PhoneNumberModel PatientPhone { get; set; }
        public PhoneNumberModel PatientSecondaryPhone { get; set; }
        public string PatientEmergencyContact { get; set; }
        public PhoneNumberModel PatientEmergencyContactPhone { get; set; }

        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupName { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }

        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupName { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }

        public string FacilityName { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public int? ClinicianID { get; set; }
        public int? PrescribingPhysicianID { get; set; }
        public string PhysicianName { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianNPI { get; set; }

        public bool? NPWTInPast60Days { get; set; }
        public DateTime? NPWTDateInitiated { get; set; }
        public string NPWTFacilityName { get; set; }
        public string NPWTFacilityCity { get; set; }
        public string NPWTFacilityState { get; set; }

        public bool? PatientNutritionalStatusCompromised { get; set; }
        public bool ActionProtienSupplements { get; set; }
        public bool ActionEnteralNGFeeding { get; set; }
        public bool ActionTPN { get; set; }
        public bool ActionVitaminTherapy { get; set; }
        public bool ActionSpecialDiet { get; set; }

        public bool PreviousTherapySalineGauze { get; set; }
        public bool PreviousTherapyHydrogel { get; set; }
        public bool PreviousTherapyAlginate { get; set; }
        public bool PreviousTherapyHydrocolloid { get; set; }
        public bool PreviousTherapyAbsorptive { get; set; }
        public bool PreviousTherapyNone { get; set; }
        public bool PreviousTherapyOther { get; set; }
        public string PreviousTherapyOtherText { get; set; }

        public bool PreventedConditionPresenceOfCoMorbidities { get; set; }
        public bool PreventedConditionHighRiskOfInfection { get; set; }
        public bool PreventedConditionAcceleratedGranulationTissue { get; set; }
        public bool PreventedConditionDelayedOfWoundHealing { get; set; }
        public bool PreventedConditionOther { get; set; }
        public string PreventedConditionOtherText { get; set; }

        public bool CoMorbiditiesDaibetes { get; set; }
        public string CoMorbiditiesDiabeticManagementProgram { get; set; }
        public bool CoMorbiditiesImmobility { get; set; }
        public bool CoMorbiditiesImmunocompromised { get; set; }
        public bool CoMorbiditiesESRD { get; set; }
        public bool CoMorbiditiesPVD { get; set; }
        public bool CoMorbiditiesPAD { get; set; }
        public bool CoMorbiditiesObesity { get; set; }
        public bool CoMorbiditiesSmoking { get; set; }
        public bool CoMorbiditiesDepression { get; set; }
        public bool CoMorbiditiesOther { get; set; }
        public string CoMorbiditiesOtherText { get; set; }

        public bool? OsteomyelitisInWound { get; set; }
        public bool OsteomyelitisAntibiotic { get; set; }
        public string OsteomyelitisAntibioticText { get; set; }
        public bool OsteomyelitisIVAntibiotic { get; set; }
        public string OsteomyelitisIVAntibioticText { get; set; }
        public bool OsteomyelitisHyperbaricOxygen { get; set; }
        public string OsteomyelitisHyperbaricOxygenText { get; set; }
        public bool? OsteomyelitisUnderlyingBoneInfection { get; set; }

        public string NPWTNotUsedConsequences { get; set; }

        //Wound specific questions
        //Pressure
        public string PressureUlcerStage { get; set; }
        public bool? PressureUlcerPositioned { get; set; }
        public bool? PressureUlcerGroup2or3SupportSurface { get; set; }
        public bool? PressureUlcerMoistureManaged { get; set; }
        public bool? PressureUlcerGreaterThan30Days { get; set; }
        //Diabetic or Neuropathic 
        public bool? DiabeticOrNeuropathicReductionOfPressure { get; set; }
        //Venous Stasis Ulcer
        public bool? VenousUlcerCompressionBadgesApplied { get; set; }
        public bool? VenousUlcerLegElevationEncouraged { get; set; }
        //Arterial 
        public bool? ArterialUlcerPressureRelieved { get; set; }
        //Surgical
        public bool? SurgicalUlcerSurgicallyCreated { get; set; }
        public string SurgicalUlcerProcedureDescription { get; set; }
        public DateTime? SurgicalUlcerProcedureDate { get; set; }
        //None of the above types
        public string OtherUlcerDescription { get; set; }

        //Product Order Tab 
        public List<ICD10Model> ICD10Codes { get; set; }
        public bool PrescribeNPWTTherapyToVenousUlcer { get; set; }
        public bool PrescribeNPWTTherapyToArterialUlcer { get; set; }
        public bool PrescribeNPWTTherapyToSurgicalUlcer { get; set; }
        public bool PrescribeNPWTTherapyToPressureUlcer { get; set; }
        public bool PrescribeNPWTTherapyToDiabeticUlcer { get; set; }
        public bool PrescribeNPWTTherapyToOther { get; set; }
        public string PrescribeNPWTTherapyToOtherText { get; set; }

        public string NarrativeDescriptionForWoundEtiology { get; set; }
        public bool LengthOfNeed1Month { get; set; }
        public bool LengthOfNeed2Months { get; set; }
        public bool LengthOfNeed3Months { get; set; }
        public bool LengthOfNeed4Months { get; set; }
        public bool LengthOfNeedOtherWeeks { get; set; }
        public string LengthOfNeedOtherWeeksText { get; set; }
        public DateTime? NPWTStartDate { get; set; }
        public string NPWTGoalCompletion { get; set; }
        public string NPWTMode { get; set; }
        public bool NPWTModeOtherPressureSetting { get; set; }
        public string NPWTModeOtherPressureSettingText { get; set; }

        //Supply and delivery
        public bool Frequency3DressingChangesPerWeek { get; set; }
        public bool FrequencyOtherDressingChangesPerWeek { get; set; }
        public string FrequencyOtherDressingChangesPerWeekText { get; set; }
        public bool DressingKitNPWTBlackGreenFoam { get; set; }
        public bool DressingKitOtherDressingSupplies { get; set; }
        public string DressingKitOtherDressingSuppliesText { get; set; }
        public string AdditionalSupplies { get; set; }
        public string AdditionalInformation { get; set; }

        public bool DeliveryToResidence { get; set; }
        public bool DeliveryToWoundCareCenter { get; set; }
        public bool DeliveryToSNFLTC { get; set; }
        public bool DeliveryToHospital { get; set; }
        public bool DeliveryToOther { get; set; }
        public string DeliveryToOtherText { get; set; }
        public AddressModel DeliveryToAddress { get; set; }

        public string HomeHealthCompanyName { get; set; }
        public AddressModel HomeHealthAddress { get; set; }
        public PhoneNumberModel HomeHealthPhone { get; set; }
        public PhoneNumberModel HomeHealthFax { get; set; }
        public string HomeHealthContactFirstName { get; set; }
        public string HomeHealthContactLastName { get; set; }
        public PhoneNumberModel HomeHealthContactPhone { get; set; }
        public string HomeHealthContactEmail { get; set; }

        public List<NPWTRehabTechnologiesWoundModel> Wounds { get; set; }        

        #region Constructor

        public NPWTRehabTechnologiesOrderDocumentModel()
        {
            PatientAddress = new AddressModel();
            PatientPhone = new PhoneNumberModel();
            PatientSecondaryPhone = new PhoneNumberModel();
            PatientEmergencyContactPhone = new PhoneNumberModel();

            PrimaryInsurancePhone = new PhoneNumberModel();
            PrimaryInsuranceAddress = new AddressModel();
            SecondaryInsurancePhone = new PhoneNumberModel();
            SecondaryInsuranceAddress = new AddressModel();

            ICD10Codes = new List<ICD10Model>();

            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianPhone = new PhoneNumberModel();

            DeliveryToAddress = new AddressModel();
            HomeHealthAddress = new AddressModel();
            HomeHealthPhone = new PhoneNumberModel();

            HomeHealthFax = new PhoneNumberModel();
            HomeHealthContactPhone = new PhoneNumberModel();

            Notes = string.Empty;
            Wounds = new List<NPWTRehabTechnologiesWoundModel>();
        }

        #endregion

    }


    public class NPWTRehabTechnologiesWoundModel
    {
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public string WoundID { get; set; }
        public bool? PrimaryWound { get; set; }
        public string Description { get; set; }
        public string WoundType { get; set; }
        public string WoundLocation { get; set; }
        public string OnsetDate { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public string Undermining { get; set; }
        public string Tunneling { get; set; }
        public string SinusTract { get; set; }
        public string ExudateAmount { get; set; }
        public string ExudateType { get; set; }
        public bool Debridement { get; set; }
        public string DebridementDate { get; set; }
        public string DebridementType { get; set; }
        public float? DebridementLength { get; set; }
        public float? DebridementWidth { get; set; }
        public float? DebridementDepth { get; set; }
        public bool IsBWATChecked { get; set; }
        public string Eschar { get; set; }
        public string MoistBlackEschar { get; set; }
        public string DryBlackEschar { get; set; }
        public string WoundResultOfAccident { get; set; }
        public string AccidentType { get; set; }
        public string AccidentDate { get; set; }
        public string MeasurementUnit { get; set; }
        public string DebridementMeasurementUnit { get; set; }
 
        public NPWTRehabTechnologiesWoundModel()
        {

        }
    }

}