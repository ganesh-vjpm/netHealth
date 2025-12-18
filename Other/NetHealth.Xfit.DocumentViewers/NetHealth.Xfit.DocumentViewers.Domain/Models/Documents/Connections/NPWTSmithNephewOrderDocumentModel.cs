using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTSmithNephewOrderDocumentModel : NPWTConnectionsOrderDocumentModel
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
        public string Gender { get; set; }
        public string Email { get; set; }

        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }

        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }

        public string RequestorFName { get; set; }
        public string RequestorLName { get; set; }
        public string RequestorEmail { get; set; }
        public string RequestorTitle { get; set; }
        public string PhysicianFName { get; set; }
        public string PhysicianLName { get; set; }
        public string PhysicianEmail { get; set; }
        public string PhysicianTitle { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianNPI { get; set; }
        public string FacilityName { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public bool FifteenKitsPerWound { get; set; }
        public string FifteenKitsPerWoundText { get; set; }
        public bool TenCanisterSetsPerWound { get; set; }
        public string TenCanisterSetsPerWoundText { get; set; }
        public DateTime? OrderDate { get; set; }
        public string NumberOfMonths { get; set; }
        public string NumberOfMonthsOtherText { get; set; }
        public string PressureSetting { get; set; }
        public string FrequencyOfDressingChanges { get; set; }
        public string PumpBrand { get; set; }
        public bool SmallFoam { get; set; }
        public bool MediumFoam { get; set; }
        public bool LargeFoam { get; set; }
        public bool SmallGauze { get; set; }
        public bool MediumGauze { get; set; }
        public bool LargeGauze { get; set; }
        public bool SmallOther { get; set; }
        public string SmallOtherText { get; set; }
        public bool MediumOther { get; set; }
        public string MediumOtherText { get; set; }
        public bool LargeOther { get; set; }
        public string LargeOtherText { get; set; }
        public DateTime? RequestedDeliveryDate { get; set; }
        public DateTime? RequestedDeliveryTime { get; set; }
        public bool PatientsHome { get; set; }
        public bool HospitalDelivery { get; set; }
        public bool AlternateAddress { get; set; }
        public bool UtilizingConsignmentPump { get; set; }
        public string DeliveryFacilityName { get; set; }
        public string DeliveryRoomNumber { get; set; }
        public AddressModel DeliveryAddress { get; set; }
        public PhoneNumberModel DeliveryPhone { get; set; }
        public DateTime? DeliveryDischargeDate { get; set; }
        public bool WoundCareClinic { get; set; }
        public bool HomeHealthAgency { get; set; }
        public string FollowUpName { get; set; }
        public PhoneNumberModel FollowUpPhone { get; set; }
        public PhoneNumberModel FollowUpFax { get; set; }
        public string DressingKitsPerWoundText { get; set; }
        public bool CustomSetsPerWound { get; set; }
        public string CaninsterSetsPerWoundText { get; set; }
        public string PressureSettingText { get; set; }
        public string OtherSuppliesKitSize { get; set; }
        public List<NPWTSmithNephewWoundModel> Wounds { get; set; }
        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }        


        #region Constructor

        public NPWTSmithNephewOrderDocumentModel()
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

            DeliveryAddress = new AddressModel();
            DeliveryPhone = new PhoneNumberModel();

            FollowUpPhone = new PhoneNumberModel();
            FollowUpFax = new PhoneNumberModel();

            Notes = string.Empty;
            Wounds = new List<NPWTSmithNephewWoundModel>();
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();

        }

        #endregion

    }

    public class NPWTSmithNephewWoundModel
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
        //Smith and Nephew Wound Questions Properties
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
        public List<AssessmentInfo> Assessments { get; set; }

        public NPWTSmithNephewWoundModel()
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
