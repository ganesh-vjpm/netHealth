
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class RegranexPatientInfoModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel SecondaryPhone { get; set; }
        public string Email { get; set; }

        public RegranexPatientInfoModel()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Gender = string.Empty;
            Address = new AddressModel();
            Phone = new PhoneNumberModel();
            SecondaryPhone = new PhoneNumberModel();
            Email = string.Empty;
        }
    }

    public class RegranexInsuranceInfoModel
    {
        public string InsuranceId { get; set; }
        public string Name { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupNumber { get; set; }
        public string PolicyHolderName { get; set; }
        public DateTime? InsuredDOB { get; set; }
        public string RelationToPatient { get; set; }
        public PhoneNumberModel InsuredPhone { get; set; }

        public RegranexInsuranceInfoModel()
        {
            Name = string.Empty;
            PolicyNumber = string.Empty;
            GroupNumber = string.Empty;
            PolicyHolderName = string.Empty;
            RelationToPatient = string.Empty;
            InsuredPhone = new PhoneNumberModel();
        }
    }

    public class RegranexFacilityInfoModel
    {
        public string FacilityName { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public string ClinicianFirstName { get; set; }
        public string ClinicianLastName { get; set; }
        public int? ClinicianID { get; set; }

        public RegranexFacilityInfoModel()
        {
            FacilityName = string.Empty;
            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            ClinicianFirstName = string.Empty;
            ClinicianLastName = string.Empty;
        }
    }

    public class RegranexPhysicianInfoModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string NPI { get; set; }
        public string TaxID { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel Fax { get; set; }
        public int? PhysicianID { get; set; }

        public RegranexPhysicianInfoModel()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            NPI = string.Empty;
            TaxID = string.Empty;
            Phone = new PhoneNumberModel();
            Fax = new PhoneNumberModel();
        }
    }

    public class RegranexPrescriptionInfoModel
    {
        public string Allergies { get; set; }
        public string WoundCarePlan { get; set; }
        public string Drug { get; set; }
        public int? Quantity { get; set; }
        public int? Refills { get; set; }
        public string PrescriptionDirections { get; set; }

        public RegranexPrescriptionInfoModel()
        {
            Allergies = string.Empty;
            WoundCarePlan = string.Empty;
            Drug = string.Empty;
            PrescriptionDirections = string.Empty;
        }
    }

    public class RegranexEnrollmentWoundModel
    {
        public int? WoundDocumentID { get; set; }
        public string WoundNumber { get; set; }
        public string WoundType { get; set; }
        public string WoundLocation { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string Area { get; set; }

        public RegranexEnrollmentWoundModel()
        {
            WoundNumber = string.Empty;
            WoundType = string.Empty;
            WoundLocation = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            Area = string.Empty;
        }
    }

    #endregion

   
    public class RegranexEnrollmentDocumentModel : BaseDocumentModel
    {
        #region Properties

        public RegranexPatientInfoModel PatientInfo { get; set; }
        public RegranexInsuranceInfoModel PrimaryInsurance { get; set; }
        public RegranexInsuranceInfoModel SecondaryInsurance { get; set; }
        public RegranexFacilityInfoModel FacilityInfo { get; set; }
        public RegranexPhysicianInfoModel PhysicianInfo { get; set; }
        public RegranexPrescriptionInfoModel PrescriptionInfo { get; set; }
        public List<RegranexEnrollmentWoundModel> Wounds { get; set; }

        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }


        #endregion

        #region Constructor

        public RegranexEnrollmentDocumentModel()
        {
            PatientInfo = new RegranexPatientInfoModel();
            PrimaryInsurance = new RegranexInsuranceInfoModel();
            SecondaryInsurance = new RegranexInsuranceInfoModel();
            FacilityInfo = new RegranexFacilityInfoModel();
            PhysicianInfo = new RegranexPhysicianInfoModel();
            PrescriptionInfo = new RegranexPrescriptionInfoModel();
            Wounds = new List<RegranexEnrollmentWoundModel>();

            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
        }

        #endregion
    }
}
