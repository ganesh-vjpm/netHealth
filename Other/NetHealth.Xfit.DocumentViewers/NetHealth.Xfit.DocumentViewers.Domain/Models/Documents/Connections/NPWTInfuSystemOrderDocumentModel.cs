using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTInfuSystemOrderDocumentModel : NPWTConnectionsOrderDocumentModel
    {
        public string MissingRequiredFields { get; set; }
        public string MissingRecommendedFields { get; set; }
        public bool AlreadySent { get; set; }
        public string PatientFirstName { get; set; }
        public string PatientLastName { get; set; }
        public string PatientMiddleInitial { get; set; }
        public DateTime? PatientDOB { get; set; }
        
        public AddressModel PatientAddress { get; set; }
        public PhoneNumberModel PatientPhone { get; set; }
        public PhoneNumberModel PatientSecondaryPhone { get; set; }
        public string PatientEmergencyContact { get; set; }
        public PhoneNumberModel PatientEmergencyContactPhone { get; set; }
        public string PatientEmergencyContactRelationship { get; set; }
        public string PatientEmergencyContactEmail { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public bool? PatientNutritionalStatus { get; set; }
        public DateTime? InpatientNPWTInitiatedDate { get; set; }
        public bool? PatientTreatedRegularly { get; set; }
        public bool? NPWTInitiatedInpatientSetting { get; set; }
        public string ProvisionsMadeToImproveStatus { get; set; }
        public bool PreviousTherapySaline { get; set; }
        public bool PreviousTherapyGauze { get; set; }
        public bool PreviousTherapyHydrogel { get; set; }
        public bool PreviousTherapyAlginate { get; set; }
        public bool PreviousTherapyHydrocolloid { get; set; }
        public bool PreviousTherapyAbsorptive { get; set; }
        public bool PreviousTherapyNone { get; set; }
        public bool PreviousTherapyOther { get; set; }
        public string PreviousTherapyOtherText { get; set; }

        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupName { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }

        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupName { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }


        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string RequestorTitle { get; set; }
        public string PhysicianName { get; set; }
        public string PhysicianEmail { get; set; }
        public string PhysicianTitle { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianNPI { get; set; }
        public int? PrescribingPhysicianID { get; set; }
        public string FacilityName { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public List<NPWTInfuSystemWound> Wounds { get; set; }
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
        public string DurationOfNeed { get; set; }
        public string DurationOfNeedOtherText { get; set; }
     
        #region Constructor

        public NPWTInfuSystemOrderDocumentModel()
        {
            PatientAddress = new AddressModel();
            PatientPhone = new PhoneNumberModel();
            PatientSecondaryPhone = new PhoneNumberModel();
            PatientEmergencyContactPhone = new PhoneNumberModel();

            PrimaryInsurancePhone = new PhoneNumberModel();
            PrimaryInsuranceAddress = new AddressModel();
            SecondaryInsurancePhone = new PhoneNumberModel();
            SecondaryInsuranceAddress = new AddressModel();

            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianPhone = new PhoneNumberModel();

            Notes = string.Empty;
            Wounds = new List<NPWTInfuSystemWound>();
            ICD10Codes = new List<ICD10Model>();
        }

        #endregion

    }

    public class NPWTInfuSystemWoundModel
    {
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public bool? PrimaryWound { get; set; }
        public string Description { get; set; }
        public string WoundType { get; set; }
        public int? WoundAge { get; set; }
        public string Location { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public DateTime? WoundAssessmentDate { get; set; }
        public string WoundLocation { get; set; }
        public string WoundID { get; set; }
        public string MeasurementUnit { get; set; }
        public string DebridementMeasurementUnit { get; set; }
      
        public bool? HasNecroticTissue { get; set; }
        public bool? HasNPWTInitiated { get; set; }
        public DateTime? NPWTInitiatedOn { get; set; }
        public bool? HasNutritionalStatus { get; set; }
        public string NutritionalMeasures { get; set; }
        public string HasDiabeticProgram { get; set; }
        public bool? HasChronicWound { get; set; }
        public string ChronicWound { get; set; }
        public bool? HasSupportiveSurface { get; set; }
        public bool? HasTurningSchedule { get; set; }
        public bool? HasMoistureAndIncontinenceProcedures { get; set; }
        public bool? HasPressureFootModalities { get; set; }
        public string Tunneling { get; set; }
        public string Undermining { get; set; }
        public string WoundStage { get; set; }
        public string TunnelingLocation { get; set; }
        public string TunnelingDescription { get; set; }
        public string UnderminingLocation { get; set; }
        public string UnderminingDescription { get; set; }
        public bool? HasDiabeticManagementProgram { get; set; }
        public bool? HasCompressionBandages { get; set; }
        public bool? HasLegElevation { get; set; }
        public bool? HasPressureRelieved { get; set; }
        public bool? HasInpatientSetting { get; set; }
        public bool? PressureStageIII { get; set; }
        public bool? PressureStageIV { get; set; }

        public List<AssessmentInfo> Assessments { get; set; }
        public string PrimaryICD10Code { get; set; }
        public string PrimaryICD10CodeDescription { get; set; }
        public string SecondaryICD10Code { get; set; }
        public string SecondaryICD10CodeDescription { get; set; }

        public NPWTInfuSystemWoundModel()
        {
            Assessments = new List<AssessmentInfo>();
        }

        public struct AssessmentInfo
        {
            public string date;
            public string id;
        }
    }
}
