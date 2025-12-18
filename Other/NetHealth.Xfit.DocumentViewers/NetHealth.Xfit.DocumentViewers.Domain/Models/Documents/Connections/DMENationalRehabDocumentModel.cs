
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DMENationalRehabDocumentModel : BaseDocumentModel
    {
        public int? DMENationalRehabID { get; set; }
        public string OrderType { get; set; }
        public List<ICD9Model> Diagnoses { get; set; }
        public List<ICD10Model> ICD10Diagnoses { get; set; }
        public List<DMENationalRehabProductInfoModel> Products { get; set; }
        public List<DMENationalRehabWoundInfoModel> Wounds { get; set; }
        public DMENationalRehabPatientInfoModel PatientInfo { get; set; }
        public DMENationalRehabInsuranceInfoModel InsuranceInfo { get; set; }
        public DMENationalRehabClinicInfoModel ClinicInfo { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }
        public List<SupportingDocumentationTOHelperModel> SupportingDocuments { get; set; }
        public Boolean RequiredFieldsMissing { get; set; }
        public List<DMENewOrderDescFacilityItemTOModel> NewOrderDescrpitions { get; set; }

        [NonSerialized]
        private bool SentBeforeSigned;

        public DMENationalRehabDocumentModel()
        {
            Diagnoses = new List<ICD9Model>();
            ICD10Diagnoses = new List<ICD10Model>();
            Products = new List<DMENationalRehabProductInfoModel>();
            Wounds = new List<DMENationalRehabWoundInfoModel>();
            RequiredFieldsMissing = false;
            PatientInfo = new DMENationalRehabPatientInfoModel();
            InsuranceInfo = new DMENationalRehabInsuranceInfoModel();
            ClinicInfo = new DMENationalRehabClinicInfoModel();
            AlreadySent = false;
            PreliminaryOrderSent = false;
            SupportingDocuments = new List<SupportingDocumentationTOHelperModel>();
            SentBeforeSigned = false;
            NewOrderDescrpitions = new List<DMENewOrderDescFacilityItemTOModel>();
            }
    }

    #region Supporting Classes

    public class DMENationalRehabProductInfoModel
    {
        public int? DMENationalRehabProductInfoID { get; set; }
        public int? DMENationalRehabID { get; set; }
        public string Layer { get; set; }
        public string LayerOther { get; set; }
        public string ProductText { get; set; }
        public List<DMENationalRehabWoundInfoModel> Wounds { get; set; }
        public PhysicianOrdersCategoryItemModel PhysicianOrdersCategoryDetails { get; set; }
        public bool? IndependentOfPhysicianOrders { get; set; }

        public DMENationalRehabProductInfoModel()
        {
            Layer = string.Empty;
            LayerOther = string.Empty;
            ProductText = string.Empty;
            Wounds = new List<DMENationalRehabWoundInfoModel>();
            PhysicianOrdersCategoryDetails = new PhysicianOrdersCategoryItemModel();
            IndependentOfPhysicianOrders = false;
        }
    }

    public class DMENationalRehabWoundInfoModel : IComparable
    {
        public int? DMENationalRehabWoundInfoID { get; set; }
        public int? DMENationalRehabID { get; set; }
        public int? WoundDocumentID { get; set; }
        public string WoundDescription { get; set; }
        public string WoundType { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string StageLabel { get; set; }
        public string StageDescription { get; set; }
        public string DrainageAmount { get; set; }
        public string Frequency { get; set; }
        public string Tunneling { get; set; }
        public string TunnelingLocation { get; set; }
        public string Undermining { get; set; }
        public string WoundDebrided { get; set; }
        public string WoundDebridedWhen { get; set; }
        public string Infection { get; set; }
        public string Duration { get; set; }
        public string DurationOther { get; set; }
        public string PreviousTreatmentNotes { get; set; }
        public string QuantityPerChange { get; set; }
        public int? WoundIndex { get; set; }

        public DMENationalRehabWoundInfoModel()
        {
            WoundDescription = string.Empty;
            WoundType = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            StageLabel = string.Empty;
            StageDescription = string.Empty;
            DrainageAmount = string.Empty;
            Frequency = string.Empty;
            Tunneling = string.Empty;
            TunnelingLocation = string.Empty;
            Undermining = string.Empty;
            WoundDebrided = string.Empty;
            WoundDebridedWhen = string.Empty;
            Infection = string.Empty;
            Duration = string.Empty;
            DurationOther = string.Empty;
            PreviousTreatmentNotes = string.Empty;
            QuantityPerChange = string.Empty;
        }

        public int CompareTo(object obj)
        {
            DMENationalRehabWoundInfoModel otherWound = obj as DMENationalRehabWoundInfoModel;
            if (otherWound != null)
                return WoundDescription.CompareTo(otherWound.WoundDescription);
            else
                throw new ArgumentException("Object is not a class type of DMENationalRehabWoundInfo");
        }
    }

    public class DMEPatientInfoModel
    {
        public string Gender { get; set; }
        public string Name { get; set; }
        public string DOB { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel AlternatePhone { get; set; }
        public bool Email { get; set; }
        public string EmailAddress { get; set; }
        public string EmergencyContactName { get; set; }
        public PhoneNumberModel EmergencyContactPhone { get; set; }
        public string CaregiverName { get; set; }
        public PhoneNumberModel CaregiverPhone { get; set; }
        public string ResponsiblePartyName { get; set; }
        public PhoneNumberModel ResponsiblePartyPhone { get; set; }
        public int? InNursingHome { get; set; }
        public int? InHomeHealth { get; set; }
        public int? WoundsDebrided { get; set; }
        public int? IsBurnPatient { get; set; }

        public DMEPatientInfoModel()
        {
            Gender = string.Empty;
            Name = string.Empty;
            DOB = string.Empty;
            Address = new AddressModel();
            Phone = new PhoneNumberModel();
            AlternatePhone = new PhoneNumberModel();
            EmailAddress = string.Empty;
            EmergencyContactName = string.Empty;
            EmergencyContactPhone = new PhoneNumberModel();
            CaregiverName = string.Empty;
            CaregiverPhone = new PhoneNumberModel();
            ResponsiblePartyName = string.Empty;
            ResponsiblePartyPhone = new PhoneNumberModel();
        }
    }

    public class DMEInsuranceInfoModel
    {
        public string InsuranceId { get; set; }
        public string NamePrimary { get; set; }
        public string TypePrimary { get; set; }
        public AddressModel AddressPrimary { get; set; }
        public PhoneNumberModel PhonePrimary { get; set; }
        public PhoneNumberModel FaxPrimary { get; set; }
        public string PolicyHolderPrimary { get; set; }
        public string RelationshipPrimary { get; set; }
        public string DOBPrimary { get; set; }
        public PhoneNumberModel InsuredPhonePrimary { get; set; }
        public string PolicyNumberPrimary { get; set; }
        public string GroupNamePrimary { get; set; }
        public string GroupNumberPrimary { get; set; }

        public string NameSecondary { get; set; }
        public string TypeSecondary { get; set; }
        public AddressModel AddressSecondary { get; set; }
        public PhoneNumberModel PhoneSecondary { get; set; }
        public PhoneNumberModel FaxSecondary { get; set; }
        public string PolicyHolderSecondary { get; set; }
        public string RelationshipSecondary { get; set; }
        public string DOBSecondary { get; set; }
        public PhoneNumberModel InsuredPhoneSecondary { get; set; }
        public string PolicyNumberSecondary { get; set; }
        public string GroupNameSecondary { get; set; }
        public string GroupNumberSecondary { get; set; }

        public string NameTertiary { get; set; }
        public string TypeTertiary { get; set; }
        public AddressModel AddressTertiary { get; set; }
        public PhoneNumberModel PhoneTertiary { get; set; }
        public PhoneNumberModel FaxTertiary { get; set; }
        public string PolicyHolderTertiary { get; set; }
        public string RelationshipTertiary { get; set; }
        public string DOBTertiary { get; set; }
        public PhoneNumberModel InsuredPhoneTertiary { get; set; }
        public string PolicyNumberTertiary { get; set; }
        public string GroupNameTertiary { get; set; }
        public string GroupNumberTertiary { get; set; }

        public DMEInsuranceInfoModel()
        {
            AddressPrimary = new AddressModel();
            AddressSecondary = new AddressModel();
            AddressTertiary = new AddressModel();
            DOBPrimary = string.Empty;
            DOBSecondary = string.Empty;
            DOBTertiary = string.Empty;
            FaxPrimary = new PhoneNumberModel();
            FaxSecondary = new PhoneNumberModel();
            FaxTertiary = new PhoneNumberModel();
            GroupNamePrimary = string.Empty;
            GroupNameSecondary = string.Empty;
            GroupNameTertiary = string.Empty;
            GroupNumberPrimary = string.Empty;
            GroupNumberSecondary = string.Empty;
            GroupNumberTertiary = string.Empty;
            InsuredPhonePrimary = new PhoneNumberModel();
            InsuredPhoneSecondary = new PhoneNumberModel();
            InsuredPhoneTertiary = new PhoneNumberModel();
            InsuranceId = string.Empty;
            NamePrimary = string.Empty;
            NameSecondary = string.Empty;
            NameTertiary = string.Empty;
            PhonePrimary = new PhoneNumberModel();
            PhoneSecondary = new PhoneNumberModel();
            PhoneTertiary = new PhoneNumberModel();
            PolicyHolderPrimary = string.Empty;
            PolicyHolderSecondary = string.Empty;
            PolicyHolderTertiary = string.Empty;
            PolicyNumberPrimary = string.Empty;
            PolicyNumberSecondary = string.Empty;
            PolicyNumberTertiary = string.Empty;
            RelationshipPrimary = string.Empty;
            RelationshipSecondary = string.Empty;
            RelationshipTertiary = string.Empty;
            TypePrimary = string.Empty;
            TypeSecondary = string.Empty;
            TypeTertiary = string.Empty;
        }
    }

    public class DMEClinicInfoModel
    {
        public string Name { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel Fax { get; set; }
        public string ClinicianName { get; set; }
        public string NursingHome { get; set; }
        public AddressModel NursingHomeAddress { get; set; }
        public PhoneNumberModel NursingHomePhone { get; set; }
        public string OrderingPhysicianName { get; set; }
        public AddressModel OrderingPhysicianAddress { get; set; }
        public PhoneNumberModel OrderingPhysicianPhone { get; set; }
        public PhoneNumberModel OrderingPhysicianFax { get; set; }
        public string PhysicianUPN { get; set; }
        public string PhysicianNPI { get; set; }
        public int? PhysicianUserID { get; set; }

        public DMEClinicInfoModel()
        {
            Address = new AddressModel();
            Fax = new PhoneNumberModel();
            ClinicianName = string.Empty;
            Name = string.Empty;
            NursingHome = string.Empty;
            NursingHomeAddress = new AddressModel();
            NursingHomePhone = new PhoneNumberModel();
            OrderingPhysicianName = string.Empty;
            OrderingPhysicianAddress = new AddressModel();
            OrderingPhysicianFax = new PhoneNumberModel();
            OrderingPhysicianPhone = new PhoneNumberModel();
            Phone = new PhoneNumberModel();
            PhysicianNPI = string.Empty;
            PhysicianUPN = string.Empty;
        }
    }

    public class DMENationalRehabPatientInfoModel : DMEPatientInfoModel
    {
        public Boolean CaregiverEmail { get; set; }
        public string CaregiverEmailAddress { get; set; }
        public int? Notified { get; set; }
        public int? Educated { get; set; }

        public DMENationalRehabPatientInfoModel()
        {
            CaregiverEmailAddress = string.Empty;
        }
    }

    public class DMENationalRehabInsuranceInfoModel : DMEInsuranceInfoModel
    {

    }

    public class DMENationalRehabClinicInfoModel : DMEClinicInfoModel
    {

    }

    #endregion

}
