
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class StandardContactModel : PersonModel
    {
        public StandardContactModel()
        {
            PhoneNumber = new PhoneNumberModel();
            Address = new AddressModel();
        }
        public PhoneNumberModel PhoneNumber { get; set; }
        public AddressModel Address { get; set; }
        public string DOB { get; set; }
        public string Email { get; set; }
    }
    public class StandardInsuranceModel
    {
        public StandardInsuranceModel()
        {
            Telephone = new PhoneNumberModel();
            Address = new AddressModel();
        }
        public string InsuranceName { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupNumber { get; set; }
        public string RelationToPatient { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Telephone { get; set; }
        public string PolicyHolder { get; set; }
        public string PolicyHolderFirstName { get; set; }
        public string PolicyHolderLastName { get; set; }
        public int? InsuranceIdNew { get; set; }
    }
    public class RequestorInformationModel
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
    }
    public class ProviderModel
    {
        public ProviderModel()
        {
            PrimaryPhone = new PhoneNumberModel();
            SecondaryPhone = new PhoneNumberModel();
            Fax = new PhoneNumberModel();
            Address = new AddressModel();
        }
        public string Id { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel PrimaryPhone { get; set; }
        public PhoneNumberModel SecondaryPhone { get; set; }
        public PhoneNumberModel Fax { get; set; }
        public string Npi { get; set; }
        public string Email { get; set; }
        public int? TitleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? PhysicianUserId { get; set; }
    }
    public class PatientInformationModel : PersonModel
    {
        public PatientInformationModel()
        {
            Address = new AddressModel();
            PrimaryTelephone = new PhoneNumberModel();
            SecondaryTelephone = new PhoneNumberModel();
            FamilyEmergencyContact = new StandardContactModel();
            CaregiverContact = new StandardContactModel();
            HomeHealthTelephone = new PhoneNumberModel();
            NursingHomePhone = new PhoneNumberModel();
        }
        public string Sex { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel PrimaryTelephone { get; set; }
        public PhoneNumberModel SecondaryTelephone { get; set; }
        public string EmailAddress { get; set; }
        public StandardContactModel FamilyEmergencyContact { get; set; }
        public StandardContactModel CaregiverContact { get; set; }
        public int? IsInHomeHealth { get; set; }
        public string PatientCurrentlySeenBy { get; set; }
        public string HomeHealthNurse { get; set; }
        public string HomeHealthCompany { get; set; }
        public PhoneNumberModel HomeHealthTelephone { get; set; }

        public string FamilyEmergencyContactRelationship { get; set; }
        public string AccountNumber { get; set; }
        public int? PatientLocation { get; set; }
        public string NewOrderOrRefill { get; set; }
        public int? ConfirmRefillQuestion { get; set; }
        public int? SuppliesExhaustStatusQuestion { get; set; }
        public string PatientAdviceMessage { get; set; }
        public string ExpectedDurationOfTreatment { get; set; }
        public string ExpectedDurationOfTreatmentOther { get; set; }
        public string NursingHomeName { get; set; }
        public string NursingHomeCity { get; set; }
        public PhoneNumberModel NursingHomePhone { get; set; }
    }
    public class InsuranceInformationModel
    {
        public InsuranceInformationModel()
        {
            PrimaryInsurance = new StandardInsuranceModel();
            SecondaryInsurance = new StandardInsuranceModel();
            TertiaryInsurance = new StandardInsuranceModel();
        }
        public StandardInsuranceModel PrimaryInsurance { get; set; }
        public StandardInsuranceModel SecondaryInsurance { get; set; }
        public StandardInsuranceModel TertiaryInsurance { get; set; }
    }
    public class FacilityInformationModel
    {
        public FacilityInformationModel()
        {
            Address = new AddressModel();
            Telephone = new PhoneNumberModel();
            Fax = new PhoneNumberModel();
            Requestor = new RequestorInformationModel();
        }
        public string Name { get; set; }
        public string ComponentOfCare { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Telephone { get; set; }
        public PhoneNumberModel Fax { get; set; }
        public RequestorInformationModel Requestor { get; set; }
    }
    public class CompressionMeasurementInformationModel
    {
        public CompressionMeasurementInformationModel()
        {
            RightLegMeasurements = new LegMeasurementModel();
            LeftLegMeasurements = new LegMeasurementModel();
        }
        public LegMeasurementModel RightLegMeasurements { get; set; }
        public LegMeasurementModel LeftLegMeasurements { get; set; }
        public string MillimetersHg { get; set; }
        public string MillimetersHgOther { get; set; }
        public int? IsOrderForCompressionGarment { get; set; }
        public string CustomNotificationMessage { get; set; }
        public string Measurement { get; set; }
        public string Wraps { get; set; }
        public string Stockings { get; set; }
    }
    public class OrderAttestationInformationModel
    {
        public AttestationModel CoordinationOfCare { get; set; } = new AttestationModel();
        public AttestationModel Physician { get; set; } = new AttestationModel();
        public AttestationModel Custom { get; set; } = new AttestationModel();
    }
    public class OrderDetailModel
    {
        public int? OrderInfoId { get; set; }
        public int? OrderFormId { get; set; }
        public int? DmeProductId { get; set; }
        public string ProductCategory { get; set; }
        public string ProductText { get; set; }
        public bool IsSubstitutionAllowed { get; set; }
        public bool? IndependentOfPhysicianOrders { get; set; }
        public List<OrderWoundDetailModel> WoundInformation { get; set; }
        public OrderDetailModel()
        {
            IndependentOfPhysicianOrders = true;
            WoundInformation = new List<OrderWoundDetailModel>();
        }
    }
    public class OrderWoundDetailModel
    {
        public int WoundDocumentId { get; set; }
        public string WoundId { get; set; }
        public string WoundType { get; set; }
        public string FrequencyOfChange { get; set; }
        public string DispensingFrequency { get; set; }
        public string UnitsPerChange { get; set; }
        public string UnitsPerChangeOther { get; set; }
        public string FrequencyOfChangeOther { get; set; }
        public string DispensingFrequencyOther { get; set; }
        public string WoundNumber { get; set; }
        public string DressingSize { get; set; }
        public string DressingSizeOther { get; set; }
        public string DurationOfNeedOther { get; set; }
        public string DurationOfNeed { get; set; }
        public string LayerOther { get; set; }
        public string Layer { get; set; }
        public string MaxAllowableAmount { get; set; }
        public string NumberOfRefillsText { get; set; }
        public string QuantityDispensedText { get; set; }
        public string HCPCSCode { get; set; }
        public string DrainageRequiredText { get; set; }
        public string ClinicalRationale { get; set; }
        public string QuantityPerMonth { get; set; }
        public string QuantityPerMonthOther { get; set; }

    }
    public class AdditionalQuestionsModel
    {
        public string ShowSection { get; set; }
        public string ShownHowToApplyChanges { get; set; }
        public string ProvidedSupplierAlternative { get; set; }
        public string MedicalNecessaryItems { get; set; }
        public bool Saline { get; set; }
        public bool Gloves { get; set; }
        public bool SkinPrep { get; set; }
        public bool SterileWater { get; set; }
        public bool CottonTipApplication { get; set; }
        public bool AdhesiveRemover { get; set; }

    }
    public class OrderInformationModel
    {
        public DateTime PrescriptionDate { get; set; }
        public string StarterKitName { get; set; }
        public string DurationOfNeed { get; set; }
        public string DurationOfNeedOther { get; set; }
        public string DispensingFrequency { get; set; }
        public string DispensingFrequencyOther { get; set; }
        public string CustomNotificationMessage { get; set; }
        public string NumberOfRefillsText { get; set; }
        public List<OrderDetailModel> Orders { get; set; }
        public OrderInformationModel()
        {
            Orders = new List<OrderDetailModel>();
            Wounds = new List<WoundDetailsModel>();
        }
      
        public List<WoundDetailsModel> Wounds { get; set; }
        public AdditionalQuestionsModel AdditionalQuestions { get; set; }
    }
    public class Icd10CodeModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string CodeWithDescription
        {
            get { return Code + " " + Description; }
        }
        public DateTime? ActiveDate { get; set; }
    }

    //Common Classes
    public class LegMeasurementModel
    {
        public float? AnkleCircumference { get; set; }
        public float? CalfCircumference { get; set; }
        public float? HeelToBackOfKnee { get; set; }
    }
    public class AttestationModel
    {
        public bool IsAttestationConfirmed { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public string TreatingPhysician { get; set; }
        public DateTime? Date { get; set; }
    }

    public class WoundDetailsModel
    {
        public int? WoundDocumentId { get; set; }
        public string WoundType { get; set; }
        public string WoundNumber { get; set; }
        public string WoundOrientation { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string GradeStageThickness { get; set; }
        public string DrainageAmount { get; set; }
        public string WoundColor { get; set; }
        public bool DebridementPerformed { get; set; }
        public DateTime? DebridementDate { get; set; }
        public string DebridementType { get; set; }
        public string PostDebridementLength { get; set; }
        public string PostDebridementWidth { get; set; }
        public string PostDebridementDepth { get; set; }
        public string HasTunneling { get; set; }
        public string HasUndermining { get; set; }
        public List<WoundTunnelingLocationModel> TunnelingLocations { get; set; }
        public List<WoundUnderminingLocationModel> UnderminingLocations { get; set; }
        public string WoundStatus { get; set; }
        public string Pain { get; set; }
        public string AcquiredAtFacility { get; set; }
        public int? PushScore { get; set; }
        public string ExudateType { get; set; }
        public string Area { get; set; }
        public string Notes { get; set; }
        public string Slough { get; set; }
        public string Eschar { get; set; }
        public string RedGranulation { get; set; }
        public string Epithialization { get; set; }
        public string NecroticTissueType { get; set; }
        public string PushTissueType { get; set; }
        public string WoundMargin { get; set; }
        public string Edges { get; set; }
        public string SystematicInfection { get; set; }
        public bool? SSSignsAndSymptoms { get; set; }
        public bool? SSCAndSPending { get; set; }
        public bool? SSXRay { get; set; }
        public bool? SSConfirmedLocal { get; set; }
        public bool? SSConfirmedSystemic { get; set; }
        public bool? SSSystemicAntibiotics { get; set; }
        public bool? SSTopicalAntibiotics { get; set; }
        public DateTime? AssessmentDate { get; set; }
        public DateTime? LastAssessmentDate { get; set; }
        public int? WoundId { get; set; }
        public string TreatmentNote { get; set; }
        public string SurroundingSkin { get; set; }
    }

    public class WoundTunnelingLocationModel
    {
        public int? Position { get; set; }
        public float? Distance { get; set; }

    }

    public class WoundUnderminingLocationModel
    {
        public int? StartingPosition { get; set; }
        public int? EndingPosition { get; set; }
        public float? Distance { get; set; }

    }
    #endregion
   
    public class WpsStandardizeVendorOrderDocumentModel : StandardizedConnectionDocumentModel
    {
        #region Properties
        public PatientInformationModel Patient { get; set; }
        public CompressionMeasurementInformationModel CompressionMeasurements { get; set; }
        public FacilityInformationModel Facility { get; set; }
        public ProviderModel Physician { get; set; }
        public ProviderModel Clinician { get; set; }
        public InsuranceInformationModel Insurance { get; set; }
        public OrderInformationModel OrderInformation { get; set; }
        public List<Icd10CodeModel> ICD10Codes { get; set; }
        public OrderAttestationInformationModel OrderAttestations { get; set; }
        public bool IsDraft { get { return base.isDraft; } set { base.isDraft = value; } }


        #endregion
        public WpsStandardizeVendorOrderDocumentModel()
        {
            Patient = new PatientInformationModel();
            CompressionMeasurements = new CompressionMeasurementInformationModel();
            Facility = new FacilityInformationModel();
            Physician = new ProviderModel();
            Clinician = new ProviderModel();
            Insurance = new InsuranceInformationModel();
            OrderInformation = new OrderInformationModel();
            ICD10Codes = new List<Icd10CodeModel>();
            OrderAttestations = new OrderAttestationInformationModel();
       
        }
    }
}
