using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class AuthorizedRepresentativeModel
    {
        public int? ID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Relationship { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel PhoneNumber { get; set; }

        public AuthorizedRepresentativeModel()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            EmailAddress = string.Empty;
            Relationship = string.Empty;
            Address = new AddressModel();
            PhoneNumber = new PhoneNumberModel();
        }
    }

    public class RemoveAuthorizedRepresentativeModel
    {
        public int? ID { get; set; }

    }
    public class PatientTherapyCapEstimateModel
    {
        public int? ID { get; set; }
        public string Discipline { get; set; }
        public int? Year { get; set; }
        public decimal? Amount { get; set; }
        public decimal? CapLimit { get; set; }
        public string Comment { get; set; }

        public PatientTherapyCapEstimateModel()
        {
            Discipline = string.Empty;
            Comment = string.Empty;
        }
    }
    public class EthnicityModel
    {
        public string EthnicityText { get; set; }
        public string EthnicityCdcCode { get; set; }
    }

    public class CompanyLeaveDatesModel
    {
        public DateTime? LeaveFrom { get; set; }
        public DateTime? LeaveThrough { get; set; }
    }

    public class CompanyPatientModel
    {
        public int? CompanyId { get; set; }
        public string AlternativeId { get; set; }
        public string PhoneWork { get; set; }
        public DateTime? HireDate { get; set; }
        public bool EmployeeNotHired { get; set; }
        public string WorkStatus { get; set; }
        public string Employment { get; set; }
        public int? JobClassId { get; set; }
        public int? DeptUnitId { get; set; }
        public int? DivisionId { get; set; }
        public int? LocationId { get; set; }
        public int? NormalShift { get; set; }
        public int? DaysPerWeek { get; set; }
        public int? HoursPerDay { get; set; }
        public int? HoursPerWeek { get; set; }
        public decimal? SalaryOrWage { get; set; }
        public string PayBasis { get; set; }
        public string WorkEmail { get; set; }
        public DateTime? TermDate { get; set; }
        public DateTime? AsOf { get; set; }
        public DateTime? WorkHistoryStarted { get; set; }
        public DateTime? WorkHistoryCompleted { get; set; }
        public string WorkHistoryJobClass { get; set; }
        public string WorkHistoryDeptUnit { get; set; }
        public string WorkHistoryDivision { get; set; }
        public string WorkHistoryLocation { get; set; }
        public DateTime? PayPeriodStartDate { get; set; }
        public DateTime? PayPeriodEndDate { get; set; }
        public int? TotalWorkHours { get; set; }
        public string PayBasisOther { get; set; }
        public List<CompanyLeaveDatesModel> CompanyLeaveDates { get; set; }
    }
    public class PatientGenderIdentificationModel
    {
        public string GenderIdentification { get; set; }
        public string GenderIdentificationCode { get; set; }
        public string GenderIdentificationOther { get; set; }
    }


    public class PatientDocumentModel : BaseDocumentModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string MiddleNameFull { get; set; }
        public string PreferredName { get; set; }
        public string PreviousFirstName { get; set; }
        public string PreviousLastName { get; set; }
        public string PreviousMiddleName { get; set; }
        public string PreviousMiddleNameFull { get; set; }

        [Display(Name = "Date Name Was Changed")]
        public DateTime? DateNameChanged { get; set; }
        [Display(Name = "Patient #")]
        public string PatientNumber { get; set; }
        [Display(Name = "Address")]
        public AddressModel Address { get; set; }
        public AddressModel SecondaryAddress { get; set; }
        public AddressModel PreviousAddress { get; set; }
        public PhoneNumberModel PhoneNumber { get; set; }
        public PhoneNumberModel SecondaryPhoneNumber { get; set; }
        public bool DoNotSendAppointmentReminders { get; set; }

        [Display(Name = "DOB")]
        public DateTime? DateOfBirth { get; set; }

        public string Gender { get; set; }

        [Display(Name = "Sex")]
        public string GenderText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Gender))
                {
                    return string.Empty;
                }
                return Gender.Replace("M", "Male").Replace("F", "Female").Replace("U", "Unknown");
            }
        }
        public string Ethnicity { get; set; }
        public int? EthnicityCode { get; set; }
        public string EthnicityCdcCode { get; set; }
        [Display(Name = "Primary Ethnicities")]
        public List<EthnicityModel> Ethnicities { get; set; }
        [Display(Name = "Secondary Ethnicities")]
        public List<EthnicityModel> SecondaryEthnicities { get; set; }
        public List<CompanyPatientModel> PatientCompanies { get; set; }

        public string Race { get; set; }
        public int? RaceCode { get; set; }

        [Display(Name = "Primary Race(s)")]
        public List<string> raceList { get; set; }
        [Display(Name = "Secondary Race(s)")]
        public List<string> SecondaryRaceList { get; set; }

        public List<string> RaceCdcCodes { get; set; }
        public List<string> SecondaryRaceCdcCodes { get; set; }
        public string Religion { get; set; }
        public int? ReligionCode { get; set; }
        public string TribalAffiliation { get; set; }
        public string TribalAffiliationCode { get; set; }
        public string OccupationCode { get; set; }
        public string Occupation { get; set; }
        public string OccupationIndustry { get; set; }
        public string OccupationIndustryCode { get; set; }
        public string PreferredLanguage { get; set; }
        public string LanguageCode { get; set; }
        public string EmailAddress { get; set; }

        [Display(Name = "No patient email address")]
        public bool NoPatientEmailAddress { get; set; }
        public string CareCenter { get; set; }
        public int? CareCenterCode { get; set; }
        public string Unit { get; set; }
        public int? UnitCode { get; set; }
        public string Room { get; set; }
        public string Bed { get; set; }
        public string HowHeard { get; set; }
        public int? HowHeardCode { get; set; }
        public string HowHeardInfo { get; set; }
        public string HowHeardPart { get; set; }
        public string HowHeardDetails { get; set; }
        public int? HowHeardDetailsCode { get; set; }
        public string AdditionalHowHeard { get; set; }
        public int? AdditionalHowHeardCode { get; set; }
        public string AdditionalHowHeardInfo { get; set; }
        public string AdditionalHowHeardPart { get; set; }
        public string NewToHospital { get; set; }
        public int? NewToHospitalCode { get; set; }
        public string NewToWoundCenter { get; set; }
        public int? NewToWoundCenterCode { get; set; }
        public DateTime? DateOfInquiry { get; set; }
        public PersonModel WoundCarePhysician { get; set; }
        public PersonModel ReferringPhysician { get; set; }
        public PersonModel PrimaryCarePhysician { get; set; }
        public PersonModel SupervisingPhysician { get; set; }
        public PersonModel ThirdProvider { get; set; }
        [Display(Name = "Patient Corporate #")]
        public string CorporateNumber { get; set; }
        public DateTime? DateOfDeath { get; set; }
        public string CauseOfDeath { get; set; }
        [Display(Name = "IPA")]
        public string IPA { get; set; }
        public int? IPACode { get; set; }
        [Display(Name = "MSO")]
        public string MSO { get; set; }
        public int? MSOCode { get; set; }
        public string PrimaryPayer { get; set; }
        public int? PrimaryPayerCode { get; set; }
        public string PrimaryPayerOtherText { get; set; }
        public PersonModel CaseManager { get; set; }
        public PersonModel PatientCareCoordinator { get; set; }
        public PersonModel CallCenterStaff { get; set; }
        public PersonModel ExternalCaseManager { get; set; }
        public int? ClinicID { get; set; }
        [Display(Name = "Clinic")]
        public string ClinicName { get; set; }
        public string PharmacyName { get; set; }
        public PhoneNumberModel PharmacyPhone { get; set; }
        public string AdvancedDirectives { get; set; }
        public int? AdvancedDirectivesCode { get; set; }
        [Display(Name = "Advanced Directives Materials Provided?")]
        public string AdvancedDirectivesMaterialsProvided { get; set; }
        public int? AdvancedDirectivesMaterialsProvidedCode { get; set; }
        [Display(Name ="Durable power of attorney for healthcare")]
        public string DurablePowerOfAttorney { get; set; }
        public int? DurablePowerOfAttorneyCode { get; set; }
        public string PowerOfAttorneyName { get; set; }
        [Display(Name = "Do not resuscitate")]
        public string DoNotResuscitate { get; set; }
        public int? DoNotResuscitateCode { get; set; }
        public string LivingWill { get; set; }
        public int? LivingWillCode { get; set; }
        [Display(Name = "Copy of Living Will Provided to Facility")]
        public string LivingWillProvidedToFacility { get; set; }
        public int? LivingWillProvidedToFacilityCode { get; set; }
        public ContactModel EmergencyContact { get; set; }
        public AddressModel EmergencyContactAddress { get; set; }
        [Display(Name = "Contact Relationship")]
        public string EmergencyContactRelationship { get; set; }
        public bool EmergencyContactGuardian { get; set; }
        [Display(Name = "Patient Guardian Ad Litem?")]
        public bool EmergencyContactGuardianAdLitem { get; set; }
        public int? DMEVendorID { get; set; }

        [Display(Name = "Durable Medical Equipment Vendor")]
        public string DMEVendorName { get; set; }
        [Display(Name = "Capable of Self Care")]
        public string CapableOfSelfCare { get; set; }
        public int? CapableOfSelfCareCode { get; set; }
        public string HasCareGiver { get; set; }
        public int? HasCareGiverCode { get; set; }
        public ContactModel CareGiver { get; set; }
        public string MotherMaidenFirstName { get; set; }
        public string MotherMaidenLastName { get; set; }

        /// <summary>
        public PhoneNumberModel HomeHealthPhoneNumber { get; set; }
        public PhoneNumberModel HomeHealthFaxNumber { get; set; }
        public int? HomeHealthID { get; set; }
        [Display(Name = "Company Name")]
        public string HomeHealthCompany { get; set; }
        [Display(Name = "Nurse")]
        public string HomeHealthNurse { get; set; }

        [Display(Name = "Number of hospitalizations in the past year")]
        public int? HospitalizationsInPastYear { get; set; }

        [Display(Name = "Number of wound related hospitalizations in the past year")]
        public int? WoundRelatedHospitalizationsInPastYear { get; set; }

        [Display(Name = "How many months has a home health program been used prior to this?")]
        public int? MonthsHomeHealthHasBeenUsed { get; set; }

        [Display(Name = "How many visits did the patient receive monthly?")]
        public int? VisitsPerMonth { get; set; }

        [Display(Name = " Risk Assessment performed within 24hrs of admission?")]
        public string RiskAssessmentPerformed { get; set; }
        public int? RiskAssessmentPerformedCode { get; set; }
        public string PhotoFileName { get; set; }
        public WoundExpertFileType PhotoType => WoundExpertFileType.Patient;
        public string PhotoFileExtension { get; set; }

        [Display(Name = "Preferred Confidential Communication")]
        public string PreferredConfidentialCommunicationMethod { get; set; }
        public int? PreferredConfidentialCommunicationMethodCode { get; set; }
        public int? PharmacyID { get; set; }
        public string PharmacyNCPDPID { get; set; }
        public List<AuthorizedRepresentativeModel> AuthorizedRepresentatives { get; set; }
        public List<RemoveAuthorizedRepresentativeModel> RemoveAuthorizedRepresentatives { get; set; }
        public List<PatientTherapyCapEstimateModel> PatientTherapyCapEstimates { get; set; }
        public int? BillingPatientID { get; set; }

        public int? ImportID { get; set; }
        public string MedicareNumber { get; set; }
        public DateTime? MedicareStartDate { get; set; }
        public string SexualOrientation { get; set; }
        public string SexualOrientationCode { get; set; }
        public string SexualOrientationOther { get; set; }
        public List<PatientGenderIdentificationModel> PatientGenderIdentifications { get; set; }
        public string PatientIdentifier { get; set; }
        public string Mpi { get; set; }
        public string DriversLicenseNumber { get; set; }
        public string DriversLicenseClass { get; set; }
        public string DriversLicenseState { get; set; }
        public DateTime? DriversLicenseCertificationExpirationDate { get; set; }
        public string DriversLicenseCommercialLicenseType { get; set; }
        public bool? DriversLicenseIntrastateOnly { get; set; }
        public bool? DriversLicenseDrugPixDOT { get; set; }
        public bool? DriversLicenseDrugPixNonDOT { get; set; }

        public bool? SsnNotTrue { get; set; }
        public string PatientSuffix { get; set; }
        public string SecondLanguage { get; set; }
        public string SecondLanguageCode { get; set; }
        public bool? EnglishSpeaking { get; set; }
        public string NoticeCommunicationMethod { get; set; }
        public string ConfidentialNotes { get; set; }

        public int? PreferredProviderId { get; set; }
        public string PatientType { get; set; }
        public string FotoAlias { get; set; }
        public bool? EnablePatientMessaging { get; set; }
        public bool? PatientMessagingSynced { get; set; }


        public int? TransportationAgencyId { get; set; }


        // Billing fields
        public byte MaritalStatusId { get; set; }
        public bool HasGuarantor { get; set; }
        public byte? EmploymentStatusId { get; set; }
        public int? DiscountTypeId { get; set; }
        public string DiscountDescription { get; set; }
        public decimal? IncomeAmount { get; set; }
        public int? FamilySize { get; set; }
        public bool IsDeceased { get; set; }
        public DateTime? DateDeceased { get; set; }
        public int? BillingFacilityGroupId { get; set; }
        public bool? MilitaryVeteran { get; set; }
        public string Suffix { get; set; }
        public int? BillingRaceId { get; set; }
        public int? BillingEthnicityId { get; set; }
        public int? BillingReferringProviderId { get; set; }
        public int? BillingProviderId { get; set; }
        public ResponsiblePartyModel Guarantor { get; set; }
        public List<PatientEmployerModel> Employers { get; set; }
        public List<PatientWorkersCompModel> WorkersComp { get; set; }
        public bool SignatureOnFile { get; set; }
        public DateTime? SignatureDate { get; set; }
        public PhoneNumberModel FaxNumber { get; set; }
        public string FatherFirstName { get; set; }
        public string FatherLastName { get; set; }

        [Display(Name = "Father's Name")]
        public string FatherFullName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(FatherFirstName) && string.IsNullOrWhiteSpace(FatherLastName))
                {
                    return string.Empty;
                }
                return $"{FatherLastName.Sanitize()}, {FatherFirstName.Sanitize()}".Trim();
            }
        }

        [Display(Name = "Mother's Maiden Name")]
        public string MotherMaidenName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(MotherMaidenFirstName) && string.IsNullOrWhiteSpace(MotherMaidenLastName))
                {
                    return string.Empty;
                }
                return $"{MotherMaidenFirstName.Sanitize()} {MotherMaidenLastName.Sanitize()}".Trim();
            }
        }

        private string FormatName(string firstName, string lastName, string middleName, string suffix = "")
        {
            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
                return string.Empty;

            bool hasSuffix = !string.IsNullOrWhiteSpace(suffix) &&
            System.Text.RegularExpressions.Regex.IsMatch(suffix.Trim(), @"^(Jr\.?|Sr\.?|I{1,3}V?|IV)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            string nameFormat = hasSuffix ? "{0}, {1} {2}, {3}" : "{0}, {1} {2} {3}";
            return string.Format(nameFormat, lastName ?? "", firstName ?? "", middleName ?? "", suffix ?? "").Trim().TrimEnd(',');
        }

        [Display(Name = "Name")]
        public string Name
        {
            get
            {
                return FormatName(FirstName, LastName, MiddleName, Suffix);
            }
        }

        [Display(Name = "Previous Name")]
        public string PreviousName
        {
            get
            {
                return FormatName(PreviousFirstName, PreviousLastName, PreviousMiddleName);
            }
        }

        [Display(Name = "Primary Ethnicities")]
        public string EthnicityList
        {
            get
            {
                return string.Join(", ", Ethnicities?.Select(eth => eth.EthnicityText) ?? Enumerable.Empty<string>());
            }
        }

        [Display(Name = "Secondary Ethnicities")]
        public string SecondaryEthnicityList
        {
            get
            {
                return string.Join(", ", SecondaryEthnicities?.Select(eth => eth.EthnicityText) ?? Enumerable.Empty<string>());
            }
        }

        [Display(Name = "Primary Race(s)")]
        public string RaceList
        {
            get
            {
                return string.Join(", ", raceList ?? Enumerable.Empty<string>());
            }
        }

        [Display(Name = "Secondary Races")]
        public string SecondaryRaceListDisplay
        {
            get
            {
                return string.Join(", ", SecondaryRaceList ?? Enumerable.Empty<string>());
            }
        }

        public bool ShowHomeHealthSection
        {
            get
            {
                return HomeHealthID.HasValue || !string.IsNullOrWhiteSpace(HomeHealthCompany);
            }
        }

        public bool ShowAdditionalInformationSection
        {
            get
            {
                return HospitalizationsInPastYear.HasValue ||
                       WoundRelatedHospitalizationsInPastYear.HasValue ||
                       MonthsHomeHealthHasBeenUsed.HasValue ||
                       VisitsPerMonth.HasValue ||
                       !string.IsNullOrWhiteSpace(RiskAssessmentPerformed);
            }
        }

        public bool ShowCareGiverSection
        {
            get
            {
                return (CareGiver != null && (!string.IsNullOrWhiteSpace(CareGiver.FirstName) || !string.IsNullOrWhiteSpace(CareGiver.LastName) || !string.IsNullOrWhiteSpace(CareGiver?.PhoneNumber?.FormattedNumber)));
            }
        }

        public bool ShowEmergencyContactSection
        {
            get
            {
                return (EmergencyContact != null && (!string.IsNullOrWhiteSpace(EmergencyContact.FirstName) 
                    || !string.IsNullOrWhiteSpace(EmergencyContact.LastName)
                    || !string.IsNullOrWhiteSpace(EmergencyContact?.PhoneNumber?.FormattedNumber))
                    || !string.IsNullOrWhiteSpace(EmergencyContactRelationship)
                    || (EmergencyContactAddress != null && !string.IsNullOrWhiteSpace(EmergencyContactAddress.AddressLine1))
                    || EmergencyContactGuardian 
                    || EmergencyContactGuardianAdLitem);
            }
        }


        public PatientDocumentModel()
        {

            FirstName = string.Empty;
            LastName = string.Empty;
            MiddleName = string.Empty;
            PreviousFirstName = string.Empty;
            PreviousLastName = string.Empty;
            PreviousMiddleName = string.Empty;
            PatientNumber = string.Empty;
            Address = new AddressModel();
            SecondaryAddress = new AddressModel();
            PreviousAddress = new AddressModel();
            PhoneNumber = new PhoneNumberModel();
            SecondaryPhoneNumber = new PhoneNumberModel();
            Gender = string.Empty;
            Ethnicity = string.Empty;
            Ethnicities = new List<EthnicityModel>();
            SecondaryEthnicities = new List<EthnicityModel>();
            Race = string.Empty;
            raceList = new List<string>();
            SecondaryRaceList = new List<string>();
            RaceCdcCodes = new List<string>();
            SecondaryRaceCdcCodes = new List<string>();
            Religion = string.Empty;
            PreferredLanguage = string.Empty;
            EmailAddress = string.Empty;
            CareCenter = string.Empty;
            Unit = string.Empty;
            HowHeard = string.Empty;
            HowHeardDetails = string.Empty;
            NewToHospital = string.Empty;
            NewToWoundCenter = string.Empty;
            WoundCarePhysician = new PersonModel();
            ReferringPhysician = new PersonModel();
            PrimaryCarePhysician = new PersonModel();
            SupervisingPhysician = new PersonModel();
            ThirdProvider = new PersonModel();
            CorporateNumber = string.Empty;
            CauseOfDeath = string.Empty;
            IPA = string.Empty;
            MSO = string.Empty;
            PrimaryPayer = string.Empty;
            CaseManager = new PersonModel();
            PatientCareCoordinator = new PersonModel();
            CallCenterStaff = new PersonModel();
            ExternalCaseManager = new PersonModel();

            PharmacyName = string.Empty;
            PharmacyPhone = new PhoneNumberModel();
            AdvancedDirectives = string.Empty;
            AdvancedDirectivesMaterialsProvided = string.Empty;
            DurablePowerOfAttorney = string.Empty;
            PowerOfAttorneyName = string.Empty;
            DoNotResuscitate = string.Empty;
            LivingWill = string.Empty;
            LivingWillProvidedToFacility = string.Empty;
            EmergencyContact = new ContactModel();
            EmergencyContactRelationship = string.Empty;
            EmergencyContactAddress = new AddressModel();
            MotherMaidenFirstName = string.Empty;
            MotherMaidenLastName = string.Empty;
            DMEVendorName = string.Empty;
            CapableOfSelfCare = string.Empty;
            HasCareGiver = string.Empty;
            CareGiver = new ContactModel();
            CaseManager = new PersonModel();
            HomeHealthCompany = string.Empty;
            HomeHealthNurse = string.Empty;
            HomeHealthPhoneNumber = new PhoneNumberModel();
            HomeHealthFaxNumber = new PhoneNumberModel();
            RiskAssessmentPerformed = string.Empty;
            PhotoFileName = string.Empty;
            PhotoFileExtension = string.Empty;
            PreferredConfidentialCommunicationMethod = string.Empty;
            PharmacyNCPDPID = string.Empty;
            AuthorizedRepresentatives = new List<AuthorizedRepresentativeModel>();
            RemoveAuthorizedRepresentatives = new List<RemoveAuthorizedRepresentativeModel>();
            PatientTherapyCapEstimates = new List<PatientTherapyCapEstimateModel>();
            Guarantor = new ResponsiblePartyModel();
            Employers = new List<PatientEmployerModel>();
            WorkersComp = new List<PatientWorkersCompModel>();
            FaxNumber = new PhoneNumberModel();
            PatientCompanies = new List<CompanyPatientModel>();
            PatientGenderIdentifications = new List<PatientGenderIdentificationModel>();
            FotoAlias = string.Empty;
        }
    }
}
