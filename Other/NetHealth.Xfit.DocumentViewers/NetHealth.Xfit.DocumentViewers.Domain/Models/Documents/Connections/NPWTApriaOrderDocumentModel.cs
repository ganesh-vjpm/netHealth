using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTApriaOrderDocumentModel : NPWTConnectionsOrderDocumentModel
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

        public string PrimaryInsuranceName { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupName { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }
        public string SecondaryInsuranceName { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupName { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }

        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public int? ClinicianID { get; set; }
        public string PhysicianName { get; set; }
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

        public List<NPWTApriaWound> Wounds { get; set; }
        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }       
        public bool IsByramApriaOrder { get; set; }


        #region Constructor

        public NPWTApriaOrderDocumentModel()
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
            Wounds = new List<NPWTApriaWound>();
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            ;
        }

        #endregion
    }


    public class NPWTApriaWoundModel
    {
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public bool? PrimaryWound { get; set; }
        public string Description { get; set; }
        public string WoundType { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public string ExudateAmount { get; set; }
        public string ExudateType { get; set; }
        public bool Debridement { get; set; }
        public string DebridementDate { get; set; }
        public string DebridementType { get; set; }
        public float? DebridementLength { get; set; }
        public float? DebridementWidth { get; set; }
        public float? DebridementDepth { get; set; }
        public int? WoundAssessmentDate { get; set; }
        public string WoundLocation { get; set; }
        public string WoundID { get; set; }
        public string MeasurementUnit { get; set; }
        public string DebridementMeasurementUnit { get; set; }
       
        public bool? DressingsUsed { get; set; }
        public bool? NecroticTissue { get; set; }
        public bool? NecroticTissueDebrided { get; set; }
        public bool? AdequateNutrition { get; set; }
        public bool? AdditionalMeasures { get; set; }
        public bool? UntreatedOsteomyelitis { get; set; }
        public bool? Cancer { get; set; }
        public bool? OpenFistula { get; set; }
        public DateTime? DateOfSurgery { get; set; }
        public string DateOfSurgeryString { get; set; }
        public bool? NPWTMedicallyNecessary { get; set; }
        public bool? AchievedByTopicalWoundTreatments { get; set; }
        public bool? TurnedRegularly { get; set; }
        public bool? MoistureAndIncontinenceProcedures { get; set; }
        public bool? GroupSupportSurfaces { get; set; }
        public string DeviceMakeModel { get; set; }
        public bool? OffloadingMeasures { get; set; }
        public bool? ComprehensiveDiabeticManagementProgram { get; set; }
        public bool? CompressionBandagesConsistentlyApplied { get; set; }
        public bool? ElevationEncouraged { get; set; }

    }
}