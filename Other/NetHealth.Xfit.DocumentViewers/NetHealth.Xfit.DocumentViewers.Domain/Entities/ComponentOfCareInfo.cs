using NetHealth.DocumentEntities;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ComponentOfCareInfo
    {
        public int FacilityId { get; set; }
        public int? ComponentOfCareInfoID { get; set; }
        public int? ComponentOfCareCode { get; set; }
       // public string ComponentOfCare { get; set; }
        public int? BillingFacilityId { get; set; }
      
        public string FotoKey { get; set; }
        public string FotoPassphrase { get; set; }
        public string FotoClinicId { get; set; }
        public string FotoPrefix { get; set; }
        public string Email { get; set; }
        public string Address2 { get; set; }
        public string Address1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Zip2 { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdated { get; set; }
//public AddressTO Address { get; set; }
//public PhoneNumberTO Phone { get; set; }
//public PhoneNumberTO Fax { get; set; }
public bool? IsInpatientLocation { get; set; }
        public string MpprReductionPercentage { get; set; }
        public string TaxId { get; set; }
        public string FacilityNpiId { get; set; }
        public string GroupNpiId { get; set; }
        public Guid? ReputationManagementGuid { get; set; }
        public string PccOrgId { get; set; }
        public string PccFacilityId { get; set; }
        public string PccDocumentTypeCategory { get; set; }
        public byte RecActive { get; set; }
        public ComponentOfCareInfo()
        {
            //Address = new AddressTO();
            //Phone = new PhoneNumberTO();
            //Fax = new PhoneNumberTO();
        }
    }
}
