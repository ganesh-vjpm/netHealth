using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTCardinalHealthSupplyOrderDocumentModel : NPWTConnectionsOrderDocumentModel 
    {
        public string MissingRequiredFields { get; set; }
        public bool AlreadySent { get; set; }

        #region PatientTab

        public string PatientFirstName { get; set; }
        public string PatientLastName { get; set; }
        public string PatientMiddleInitial { get; set; }
        public DateTime? PatientDOB { get; set; }
        public AddressModel PatientAddress { get; set; }
        public PhoneNumberModel PatientPhone { get; set; }
        public PhoneNumberModel PatientSecondaryPhone { get; set; }

        public bool? PatientNutritionalStatusDocumented { get; set; }
        public bool? PatientNutritionalStatusCompromised { get; set; }
        public string ProvisionsMadeToImproveStatus { get; set; }
        public bool? NPWTInitiatedInpatientSetting { get; set; }
        public DateTime? InpatientHomeTherapryStartDate { get; set; }
        public DateTime? InpatientNPWTInitiatedDate { get; set; }
        public bool? PatientTreatedRegularly { get; set; }
        public DateTime? HomeTherapryStartDate { get; set; }
        public string DurationOfNeed { get; set; }
        public string DurationOfNeedOtherText { get; set; }

        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }

        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }

        public string TertiaryInsuranceName { get; set; }
        public string TertiaryInsurancePolicyNumber { get; set; }
        public string TertiaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel TertiaryInsurancePhone { get; set; }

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

        #endregion

        #region WoundTab

        public bool? OsteomyelitisInWound { get; set; }
        public bool? NecroticTissueWithEschar { get; set; }
        public bool? CancerInWound { get; set; }
        public bool? FistulaToOrgan { get; set; }

        public bool PreviousTherapySaline { get; set; }
        public bool PreviousTherapyGauze { get; set; }
        public bool PreviousTherapyHydrogel { get; set; }
        public bool PreviousTherapyAlginate { get; set; }
        public bool PreviousTherapyHydrocolloid { get; set; }
        public bool PreviousTherapyAbsorptive { get; set; }
        public bool PreviousTherapyNone { get; set; }
        public bool PreviousTherapyOther { get; set; }
        public string PreviousTherapyOtherText { get; set; }
        public string TherapyRuledOutCondition { get; set; }

        public bool? VenousUlcerCompressionBadgesApplied { get; set; }
        public bool? VenousUlcerLegElevationEncouraged { get; set; }
        public string PressureUlcerStage { get; set; }
        public bool? PressureUlcerPositioned { get; set; }
        public bool? PressureUlcerGroup2or3SupportSurface { get; set; }
        public bool? PressureUlcerMoistureManaged { get; set; }
        public bool? DiabeticOrNeuropathicDiabeticComprehensiveManagementProgram { get; set; }
        public bool? DiabeticOrNeuropathicReductionOfPressure { get; set; }
        public bool? ArterialUlcerPressureRelieved { get; set; }
        public bool? SurgicalOrTraumaticWoundEncounteredInInpatient { get; set; }

        #endregion

        #region Product Order Tab 

        public List<ICD10Model> ICD10Codes { get; set; }

        public bool NPWTElectricPump { get; set; }
        public string NPWTElectricPumpFrequencyOfUse { get; set; }
        public bool NPWTElectricPumpWoundCare { get; set; }
        public bool NPWTElectricPumpWoundCare15DressingKits { get; set; }
        public bool NPWTElectricPumpWoundCareDressingKitOther { get; set; }
        public string NPWTElectricPumpWoundCareDressingKitOtherText { get; set; }
        public string NPWTElectricPumpWoundCareDressingKitCustomQuantity { get; set; }
        public bool FrequencyOfUseEvery2Days { get; set; }
        public bool FrequencyOfUseOther { get; set; }
        public string FrequencyOfUseOtherText { get; set; }
        public string FrequencyOfUseOtherTextEvery { get; set; }
        public string FrequencyOfUseOtherTextDays { get; set; }
        public bool DisposableCanisterPump { get; set; }
        public bool DisposableCanisters10 { get; set; }
        public bool DisposableCanistersOther { get; set; }
        public string DisposableCanistersOtherText { get; set; }
        public string DisposableCanistersCustomQuantity { get; set; }
        public bool DisposableCanisterFrequencyOfUse1Every3Days { get; set; }
        public bool DisposableCanisterFrequencyOfUseOther { get; set; }
        public string DisposableCanistersOtherTextEvery { get; set; }
        public string DisposableCanistersOtherTextDays { get; set; }
        public string DisposableCanisterFrequencyOfUseOtherText { get; set; }

        #endregion

        public List<NPWTCardinalHealthSupplyOrderWoundModel> Wounds { get; set; }        

       
        #region Constructor

        public NPWTCardinalHealthSupplyOrderDocumentModel()
        {
            PatientAddress = new AddressModel();
            PatientPhone = new PhoneNumberModel();
            PatientSecondaryPhone = new PhoneNumberModel();

            PrimaryInsurancePhone = new PhoneNumberModel();
            SecondaryInsurancePhone = new PhoneNumberModel();
            TertiaryInsurancePhone = new PhoneNumberModel();

            ICD10Codes = new List<ICD10Model>();

            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianPhone = new PhoneNumberModel();

            Notes = string.Empty;
            Wounds = new List<NPWTCardinalHealthSupplyOrderWoundModel>();
            
        }

        #endregion

    }


    public class NPWTCardinalHealthSupplyOrderWoundModel
    {
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public string WoundID { get; set; }
        public bool? PrimaryWound { get; set; }
        public string Description { get; set; }
        public string WoundType { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public string Thickness { get; set; }
        public string Stage { get; set; }
        public string Grade { get; set; }
        public string ExudateAmount { get; set; }
        public string ExudateType { get; set; }
        public bool Debridement { get; set; }
        public string DebridementDate { get; set; }
        public string DebridementType { get; set; }
        public string MeasurementUnit { get; set; }
       
    }

}