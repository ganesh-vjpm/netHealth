
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class SkinSubstituteIVDocumentHelperModel
    {
        public SkinSubstituteIVPatientInfoModel PatientInfo { get; set; }
        public SkinSubstituteIVInsuranceInfoModel PrimaryInsurance { get; set; }
        public SkinSubstituteIVInsuranceInfoModel SecondaryInsurance { get; set; }
        public SkinSubstituteIVInsuranceInfoModel TertiaryInsurance { get; set; }
        public SkinSubstituteIVFacilityInfoModel FacilityInfo { get; set; }
        public SkinSubstituteIVPhysicianInfoModel PhysicianInfo { get; set; }
        public List<SkinSubstituteIVWoundModel> Wounds { get; set; }

        public SkinSubstituteIVProcedureInfoModel ProcedureInfo { get; set; }
        public SkinSubstituteIVLabResultsModel LabResults { get; set; }

        public SkinSubstituteIVProductInfoModel ProductInfo { get; set; }
        //research section
        public List<SkinSubstituteIVWoundModel> ResearchWounds { get; set; }
        public SkinSubstituteIVProductOrderModel ProductOrder { get; set; }
        public SkinSubstituteIVResearchInfoModel ResearchInfo { get; set; }
        public SkinSubstituteIVNotesModel Notes { get; set; }
        public SkinSubstituteIVSignatureModel Signature { get; set; }

        public List<SupportingDocumentationTOModel> SupportingDocuments { get; set; }
        public List<TunnelingLocationModel> TunnelingLocations { get; set; }
        public List<UnderminingLocationModel> UnderminingLocations { get; set; }

        public List<ICD9Model> ICD9Codes { get; set; }
        public ICD9Model PrimaryICD9Code { get; set; }
        public ICD9Model SecondaryICD9Code { get; set; }
        public string VendorName { get; set; }
        public string ProductName { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool AlreadySent { get; set; }
        public bool? Acknowledgement { get; set; }
        public string MissingRequiredFields { get; set; }
        public string MissingRecommendedFields { get; set; }
        public bool PreliminaryOrderSent { get; set; }

        public List<ICD10Model> ICD10Codes { get; set; }
        public ICD10Model PrimaryICD10Code { get; set; }
        public ICD10Model SecondaryICD10Code { get; set; }

        public SkinSubstituteIVDocumentHelperModel()
        {
            PatientInfo = new SkinSubstituteIVPatientInfoModel();
            PrimaryInsurance = new SkinSubstituteIVInsuranceInfoModel();
            SecondaryInsurance = new SkinSubstituteIVInsuranceInfoModel();
            TertiaryInsurance = new SkinSubstituteIVInsuranceInfoModel();
            FacilityInfo = new SkinSubstituteIVFacilityInfoModel();
            PhysicianInfo = new SkinSubstituteIVPhysicianInfoModel();
            Wounds = new List<SkinSubstituteIVWoundModel>();
            //research section
            ResearchWounds = new List<SkinSubstituteIVWoundModel>();
            ProductOrder = new SkinSubstituteIVProductOrderModel();
            ResearchInfo = new SkinSubstituteIVResearchInfoModel();
            ProcedureInfo = new SkinSubstituteIVProcedureInfoModel();
            LabResults = new SkinSubstituteIVLabResultsModel();
            ProductInfo = new SkinSubstituteIVProductInfoModel();
            Notes = new SkinSubstituteIVNotesModel();
            Signature = new SkinSubstituteIVSignatureModel();
            ICD9Codes = new List<ICD9Model>();
            PrimaryICD9Code = new ICD9Model();
            SecondaryICD9Code = new ICD9Model();

            ICD10Codes = new List<ICD10Model>();
            PrimaryICD10Code = new ICD10Model();
            SecondaryICD10Code = new ICD10Model();

            // procedure section 
            ProcedureInfo = new SkinSubstituteIVProcedureInfoModel();
            ProductInfo = new SkinSubstituteIVProductInfoModel();

            VendorName = string.Empty;
            ProductName = string.Empty;
            MissingRequiredFields = string.Empty;
            MissingRecommendedFields = string.Empty;

            
            TunnelingLocations = new List<TunnelingLocationModel>();
            UnderminingLocations = new List<UnderminingLocationModel>();


        }
    }

    public class SkinSubstituteIVPatientInfoModel
    {
        public string Name { get; set; }
       
        public string SSN { get; set; }
        public DateTime? DOB { get; set; }
        public string Sex { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public AddressModel Address { get; set; }
        public string EmergencyContact { get; set; }
        public PhoneNumberModel EmergencyContactPhone { get; set; }
        public bool? PowerOfAttorney { get; set; }
        public string PowerOfAttorneyName { get; set; }
        public PhoneNumberModel PowerOfAttorneyPhone { get; set; }
        public bool? PatientInNursingHome { get; set; }
        public bool? PatientInSurgicalGlobalPeriod { get; set; }
        public string NursingHomePlaceOfService { get; set; }
        public bool? InNursingHomeOver100Days { get; set; }
        public string PatientHeight { get; set; }
        public string PatientWeight { get; set; }
        public string PatientBP { get; set; }
        public string PatientPulse { get; set; }
        public string Caregiver { get; set; }
        public PhoneNumberModel CaregiverPhone { get; set; }
        public string ProcedureInformation { get; set; }
        public bool? PriorAuthorizationServices { get; set; }

        public SkinSubstituteIVPatientInfoModel()
        {
            Name = string.Empty;
            SSN = string.Empty;
            Sex = string.Empty;
            Phone = new PhoneNumberModel();
            Address = new AddressModel();
            EmergencyContact = string.Empty;
            EmergencyContactPhone = new PhoneNumberModel();
            PowerOfAttorneyName = string.Empty;
            PowerOfAttorneyPhone = new PhoneNumberModel();
            NursingHomePlaceOfService = string.Empty;
            PatientHeight = string.Empty;
            PatientWeight = string.Empty;
            PatientBP = string.Empty;
            PatientPulse = string.Empty;
            Caregiver = string.Empty;
            CaregiverPhone = new PhoneNumberModel();
            ProcedureInformation = string.Empty;
        }
    }

    public class SkinSubstituteIVInsuranceInfoModel
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupName { get; set; }
        public string GroupNumber { get; set; }
        public bool? PreferredProvider { get; set; }
        public string NameOfPolicyHolder { get; set; }
        public DateTime? PolicyHolderDOB { get; set; }
        public string RelationToPatient { get; set; }
        public string ParticipatingStatus { get; set; }
        public string PatientEmployer { get; set; }
        public bool? PrimaryInsuranceMedicaid { get; set; }
        public string MedicaidProviderNumber { get; set; }
        public string ProviderAndFacilityInNetwork { get; set; }

        public SkinSubstituteIVInsuranceInfoModel()
        {
            Name = string.Empty;
            Address = new AddressModel();
            Phone = new PhoneNumberModel();
            PolicyNumber = string.Empty;
            GroupName = string.Empty;
            GroupNumber = string.Empty;
            NameOfPolicyHolder = string.Empty;
            RelationToPatient = string.Empty;
            ParticipatingStatus = string.Empty;
            PatientEmployer = string.Empty;
            MedicaidProviderNumber = string.Empty;
            ProviderAndFacilityInNetwork = string.Empty;
        }
    }

    public class SkinSubstituteIVFacilityInfoModel
    {
        public string FacilityName { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public string FacilityNPI { get; set; }
        public string FacilityTaxID { get; set; }
        public string ContactName { get; set; }

        public string FacilityRequestorcontactName { get; set; }
        public PhoneNumberModel FacilityRequestorcontactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string FacilityMedicaidProviderNumber { get; set; }
        public string FacilityPlaceOfService { get; set; }
        public string FacilityMedicareContractor { get; set; }
        public string FacilityTreatmentSetting { get; set; }
        public string FacilityTreatmentSettingOther { get; set; }
        public string FacilityAdministrator { get; set; }

        public string FacilityComponentOfCare { get; set; }

        public string FacilityCustomerAccount { get; set; }


        public SkinSubstituteIVFacilityInfoModel()
        {
            FacilityName = string.Empty;
            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            FacilityNPI = string.Empty;
            FacilityTaxID = string.Empty;
            ContactName = string.Empty;
            ContactEmail = string.Empty;
            FacilityMedicaidProviderNumber = string.Empty;
            FacilityPlaceOfService = string.Empty;
            FacilityMedicareContractor = string.Empty;
            FacilityTreatmentSetting = string.Empty;
            FacilityTreatmentSettingOther = string.Empty;
            FacilityAdministrator = string.Empty;
            FacilityComponentOfCare = string.Empty;
            FacilityCustomerAccount = string.Empty;
            FacilityRequestorcontactName = string.Empty;
            FacilityRequestorcontactPhone = new PhoneNumberModel();
        }
    }

    public class SkinSubstituteIVPhysicianInfoModel
    {
        public string PhysicianTitle { get; set; }
        public string PhysicianFullName { get; set; }
        public string PhysicianName { get; set; }
        public string PhysicianSpeciality { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianEmail { get; set; }
        public string PhysicianNPI { get; set; }
        public string PhysicianTaxID { get; set; }
        public int? PhysicianUserID { get; set; }

        public SkinSubstituteIVPhysicianInfoModel()
        {
            PhysicianTitle = string.Empty;
            PhysicianFullName = string.Empty;
            PhysicianName = string.Empty;
            PhysicianSpeciality = string.Empty;
            PhysicianAddress = new AddressModel();
            PhysicianPhone = new PhoneNumberModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianEmail = string.Empty;
            PhysicianNPI = string.Empty;
            PhysicianTaxID = string.Empty;
        }
    }

    public class SkinSubstituteIVLabResultsModel
    {
        public string HbA1C { get; set; }
        public DateTime? HbA1CDate { get; set; }
        public string ABI { get; set; }
        public DateTime? ABIDate { get; set; }
        public string SerumCreatinine { get; set; }
        public DateTime? SerumCreatinineDate { get; set; }
        public string Albumin { get; set; }
        public DateTime? AlbuminDate { get; set; }
        public SkinSubstituteIVLabResultsModel()
        {
            HbA1C = string.Empty;
            ABI = string.Empty;
            SerumCreatinine = string.Empty;
            Albumin = string.Empty;
        }
    }

    public class SkinSubstituteIVProcedureInfoModel
    {
        public DateTime? ProcedureDate { get; set; }
        public bool? WorkRelated { get; set; }
        public string ProcedureSetting { get; set; }
        public string ProcedureSettingOther { get; set; }
        public List<DateTime> ProcedureDates { get; set; }
        public string WorkerCompensationName { get; set; }
        public PhoneNumberModel WorkerCompensationPhone { get; set; }
        public string WorkerCompensationNotification { get; set; }
        public string PrimaryCarePhysicianName { get; set; }
        public PhoneNumberModel PrimaryCarePhysicianPhone { get; set; }

        public SkinSubstituteIVProcedureInfoModel()
        {
            ProcedureSetting = string.Empty;
            ProcedureSettingOther = string.Empty;
            ProcedureDates = new List<DateTime>();
            WorkerCompensationName = string.Empty;
            WorkerCompensationPhone = new PhoneNumberModel();
            WorkerCompensationNotification = string.Empty;
            PrimaryCarePhysicianName = string.Empty;
            PrimaryCarePhysicianPhone = new PhoneNumberModel();
        }
    }

    public class SkinSubstituteIVProductInfoModel
    {
        public bool? PriorAuthorization { get; set; }
        public string ProductSelected { get; set; }
        public string EstimatedNumberOfApplications { get; set; }
        public bool? PotentialCostSharing { get; set; }
        public bool? EpiFix { get; set; }
        public bool? EpiCord { get; set; }
        public bool? AmnioFix { get; set; }
        public bool? GrafixPlPrime { get; set; }
        public bool? GrafixPrime { get; set; }
        public bool? GrafixCore { get; set; }
        public bool? OasisWoundMatrix { get; set; }
        public bool? OasisBurnMatrix { get; set; }
        public bool? OasisUltraLayerMatrix { get; set; }
        public string GrafixPlPrimeCptCodes { get; set; }
        public string GrafixPrimeCptCodes { get; set; }
        public string GrafixCoreCptCodes { get; set; }
        public string OasisWoundCptCodes { get; set; }
        public string OasisBurnCptCodes { get; set; }
        public string OasisUltraCptCodes { get; set; }
        public SkinSubstituteIVProductInfoModel()
        {
            ProductSelected = string.Empty;
            EstimatedNumberOfApplications = string.Empty;
        }
    }


    public class SkinSubstituteIVWoundModel
    {
        public int? WoundDocumentID { get; set; }
        public string WoundNumber { get; set; }
        public string WoundType { get; set; }
        public string WoundLocation { get; set; }
        public int? DurationOfWound { get; set; }
        public bool? ResultOfAccident { get; set; }
        public DateTime? DateOfAccident { get; set; }
        public string AccidentType { get; set; }
        public string ResponsibleParty { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string GradeStageThickness { get; set; }
        public string ExudateAmount { get; set; }
        public string Tunneling { get; set; }
        public string Undermining { get; set; }
        public string DebridementPerformed { get; set; }
        public string DebridementType { get; set; }
        public DateTime? DateAcquired { get; set; }
        public string Area { get; set; }
        public string Volume { get; set; }
        public bool? WoundTreatedPreviously { get; set; }
        public DateTime? DebridementDate { get; set; }
        public string ProductUsedToTreatWound { get; set; }
        public string NumberOfPreviousApplications { get; set; }
        public string WoundPrimaryICD10Code { get; set; }
        public string WoundPrimaryICD10CodeDescription { get; set; }
        public string WoundSecondaryICD10Code { get; set; }
        public string WoundSecondaryICD10CodeDescription { get; set; }
        public List<UnderminingLocationModel> UnderminingLocations { get; set; }
        public List<TunnelingLocationModel> TunnelingLocations { get; set; }

        public SkinSubstituteIVWoundModel()
        {
            WoundNumber = string.Empty;
            WoundType = string.Empty;
            WoundLocation = string.Empty;
            AccidentType = string.Empty;
            ResponsibleParty = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            GradeStageThickness = string.Empty;
            ExudateAmount = string.Empty;
            Tunneling = string.Empty;
            Undermining = string.Empty;
            DebridementPerformed = string.Empty;
            DebridementType = string.Empty;
            Area = string.Empty;
            Volume = string.Empty;
            ProductUsedToTreatWound = string.Empty;
            NumberOfPreviousApplications = string.Empty;
            WoundPrimaryICD10Code = string.Empty;
            WoundPrimaryICD10CodeDescription = string.Empty;
            WoundSecondaryICD10Code = string.Empty;
            WoundSecondaryICD10CodeDescription = string.Empty;
            TunnelingLocations = new List<TunnelingLocationModel>();
            UnderminingLocations = new List<UnderminingLocationModel>();
        }
    }

    public class SkinSubstituteIVProductOrderModel
    {
        public string ProductRequested { get; set; }
        public DateTime? DateOfProcedure { get; set; }
        public int? NumberOfUnits { get; set; }
        public bool? TreatedWithProductPreviously { get; set; }
        public string ProcedureSetting { get; set; }
        public bool? ContactAboutCostSharing { get; set; }


        public SkinSubstituteIVProductOrderModel()
        {
            ProductRequested = string.Empty;
            ProcedureSetting = string.Empty;
        }
    }

    public class SkinSubstituteIVResearchInfoModel
    {
        public string ProductSelection { get; set; }
        public bool? AppCode_15271 { get; set; }
        public bool? AppCode_15272 { get; set; }
        public bool? AppCode_15273 { get; set; }
        public bool? AppCode_15274 { get; set; }
        public bool? AppCode_15275 { get; set; }
        public bool? AppCode_15276 { get; set; }
        public bool? AppCode_15277 { get; set; }
        public bool? AppCode_15278 { get; set; }
        public DateTime? TreatmentStartDate { get; set; }
        public string Frequency { get; set; }
        public string NumberOfApplications { get; set; }

        public SkinSubstituteIVResearchInfoModel()
        {
            ProductSelection = string.Empty;
            Frequency = string.Empty;
        }
    }

    public class SkinSubstituteIVNotesModel
    {
        public string Note { get; set; }

        public SkinSubstituteIVNotesModel()
        {
            Note = string.Empty;
        }
    }
    public class SkinSubstituteIVSignatureModel
    {
        public string Signature { get; set; }

        public SkinSubstituteIVSignatureModel()
        {
            Signature = string.Empty;
        }
    }

    public class UnderminingLocationModel
    {
        public float? Distance { get; set; }
        public int? StartingPosition { get; set; }
        public int? EndingPosition { get; set; }
    }

    public class TunnelingLocationModel
    {
        public float? Distance { get; set; }
        public int? Position { get; set; }
    }
    #endregion

   
    public class SkinSubstituteIVDocumentModel : ConnectionsDocumentModel
    {
        #region Properties

        public SkinSubstituteIVDocumentHelperModel IVProperties { get; set; }        

  

        #endregion

        #region Constructor

        public SkinSubstituteIVDocumentModel()
        {
            IVProperties = new SkinSubstituteIVDocumentHelperModel();

        }

        #endregion
    }

}
