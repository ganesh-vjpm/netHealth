
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes 
    public class AdvancedLabProviderModel
    {
        public AdvancedLabProviderModel()
        {

        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string PracticeName { get; set; }
        public string Npi { get; set; }
        public int? ProviderFacilityID { get; set; }
    }

    public class AdvancedLabPatientInformationModel : PersonModel
    {
        public AdvancedLabPatientInformationModel()
        {
            Address = new AddressModel();
            PrimaryTelephone = new PhoneNumberModel();
        }
        public string Sex { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel PrimaryTelephone { get; set; }
     
        public string Ethnicity { get; set; }
        public string EthnicityOther { get; set; }
        public string AccountNumber { get; set; }
    }

    public class AdvancedLabSpecimenInformationModel
    {
        public DateTime SpecimenDate { get; set; }
        public DateTime SpecimenTime { get; set; }
        public bool Fasting { get; set; }
        public bool Catheter { get; set; }
        public string CollectorName { get; set; }
        public string SelectedSampleType { get; set; }
        public List<AdvancedLabSpecimenSampleTypesModel> SampleTypes { get; set; }
        public AdvancedLabSpecimenInformationModel()
        {
            SelectedSampleType = string.Empty;
            SampleTypes = new List<AdvancedLabSpecimenSampleTypesModel>();
        }
    }

    public class AdvancedLabSpecimenSampleTypesModel
    {
        public string Name { get; set; }
        public List<AdvancedLabTestPCRPanelModel> Panels { get; set; }
        public AdvancedLabSpecimenSampleTypesModel()
        {
            Name = string.Empty;
            Panels = new List<AdvancedLabTestPCRPanelModel>();
        }
    }

    public class AdvancedLabTestPCRPanelModel
    {
        public string PanelName { get; set; }
        public bool IsLocationOfWoundVisible { get; set; }
        public string LocationOfWound { get; set; }
        public string LocationOfWoundId { get; set; }
        public bool IsChecked { get; set; }
    }

    public class AdvancedLabBillingInformationModel
    {
        public string SelectedBillToType { get; set; }
        public AdvancedLabInsuranceModel Insurance { get; set; }
        public AdvancedLabInsuranceModel AutoPopulateInsuranceOption { get; set; }
    }

    public class AdvancedLabInsuranceModel : WPSInsuranceModel
    {
        public string PolicyHolderFullName { get; set; }
        public DateTime? InsuredDateOfBirth { get; set; }
    }

    #endregion

    public class AdvancedLabVendorOrderDocumentModel : StandardizedConnectionDocumentModel
    {
        #region Properties
        public AdvancedLabPatientInformationModel Patient { get; set; }
        public AdvancedLabProviderModel Physician { get; set; }
        public AdvancedLabSpecimenInformationModel SpecimenInformation { get; set; }
        public List<Icd10CodeModel> ICD10Codes { get; set; }
        public AdvancedLabBillingInformationModel BillingInformation { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool IsDraft { get { return base.isDraft; } set { base.isDraft = value; } }
        
        #endregion
        public AdvancedLabVendorOrderDocumentModel()
        {
            Patient = new AdvancedLabPatientInformationModel();
            Physician = new AdvancedLabProviderModel();
            ICD10Codes = new List<Icd10CodeModel>();
            SpecimenInformation = new AdvancedLabSpecimenInformationModel();
        } 
    }
}
