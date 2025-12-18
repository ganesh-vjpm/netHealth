using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AncillaryServiceDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Patient Ancillary Services Instance ID")]
        public int? PatientAncillaryServicesInstanceID { get; set; }
        
        [Display(Name = "Physician Orders")]
        public bool PhysicianOrders { get; set; }
        
        [Display(Name = "Services")]
        public List<ServiceModel> Services { get; set; }

        public AncillaryServiceDocumentModel()
        {
            PhysicianOrders = false;
            Services = new List<ServiceModel>();
        }

        /// <summary>
        /// Left column services for two-column layout
        /// </summary>
        public List<ServiceModel> LeftColumnServices
        {
            get
            {
                if (Services?.Count == 0) return new List<ServiceModel>();
                
                var startAt = (int)Math.Ceiling((double)Services.Count / 2);
                return Services.Take(startAt).ToList();
            }
        }

        /// <summary>
        /// Right column services for two-column layout
        /// </summary>
        public List<ServiceModel> RightColumnServices
        {
            get
            {
                if (Services?.Count == 0) return new List<ServiceModel>();
                
                var startAt = (int)Math.Ceiling((double)Services.Count / 2);
                var rightServices = Services.Skip(startAt).ToList();
                
                // Handle group name continuation logic from WebForms
                if (LeftColumnServices.Count > 0 && rightServices.Count > 0)
                {
                    var lastLeftGroup = LeftColumnServices.Last().GroupName;
                    var firstRightGroup = rightServices.First().GroupName;
                    
                    if (lastLeftGroup == firstRightGroup)
                    {
                        foreach (var service in rightServices.Where(s => s.GroupName == lastLeftGroup))
                        {
                            service.GroupName += " (cont'd)";
                        }
                    }
                }
                
                return rightServices;
            }
        }
    }

    public class ServiceModel
    {
        public int? AncillaryServiceID { get; set; }
        public int? FacilityAncillaryServiceID { get; set; }
        
        [Display(Name = "Referred Away")]
        public int? ReferredAway { get; set; }
        
        [Display(Name = "Entered Text")]
        public string EnteredText { get; set; }
        
        [Display(Name = "Physician Orders Text")]
        public string PhysicianOrdersText { get; set; }
        
        [Display(Name = "Prescription")]
        public bool Prescription { get; set; }
        
        [Display(Name = "Title")]
        public string Title { get; set; }
        
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
        
        public int? GroupID { get; set; }
        
        [Display(Name = "Test Type")]
        public string TestType { get; set; }
        public int? ICD9ID { get; set; }
        public string ICD9Code { get; set; }
        public string ICD9Description { get; set; }
        public int? ICD10ID { get; set; }
        public string ICD10Code { get; set; }
        public string ICD10Description { get; set; }
        public bool DischargeInstruction { get; set; }
        public string LOINCNum { get; set; }
        public string CPT4Code { get; set; }
        public string Modifier { get; set; }
        public bool PQRSMeasure245 { get; set; }
        public string PQRSMeasure245Text { get; set; }
        public string LOINCLongName { get; set; }
        public string LOINCCommonName { get; set; }
        public string LOINCCustomName { get; set; }
        public int? AncillaryServiceOrderID { get; set; }
        public bool SpecimenSource { get; set; }
        public string SpecimenSourceDescription { get; set; }
        public string SpecimenSourceMnemonicID { get; set; }
        public int? SpecimenSourceMasterID { get; set; }
        public int? SpecimenSourceFacilityID { get; set; }
        public string ReferralReason { get; set; }
        public string ReferringPhysicianFName { get; set; }
        public string ReferringPhysicianLName { get; set; }
        public string ReferringPhysicianAddress1 { get; set; }
        public string ReferringPhysicianAddress2 { get; set; }
        public string ReferringPhysicianCity { get; set; }
        public string ReferringPhysicianState { get; set; }
        public string ReferringPhysicianZip { get; set; }
        public string ReferringPhysicianPhone { get; set; }

        /// <summary>
        /// Computed property for displaying service value based on WebForms logic
        /// </summary>
        [Display(Name = "Service Value")]
        public string ServiceDisplayValue
        {
            get
            {
                if (!string.IsNullOrEmpty(EnteredText))
                {
                    return EnteredText;
                }
                else if (ReferredAway.HasValue)
                {
                    return ReferredAway.Value == 1 ? "Referred Away" : "Yes";
                }
                return "No";
            }
        }

        public ServiceModel()
        {
            Prescription = false;
            EnteredText = string.Empty;
            PhysicianOrdersText = string.Empty;
            Title = string.Empty;
            GroupName = string.Empty;
            TestType = string.Empty;
            ICD9ID = null;
            ICD9Code = string.Empty;
            ICD9Description = string.Empty;
            ICD10ID = null;
            ICD10Code = string.Empty;
            ICD10Description = string.Empty;
            DischargeInstruction = false;
            LOINCNum = string.Empty;
            CPT4Code = string.Empty;
            Modifier = string.Empty;
            PQRSMeasure245 = false;
            PQRSMeasure245Text = string.Empty;
            LOINCLongName = string.Empty;
            LOINCCommonName = string.Empty;
            LOINCCustomName = string.Empty;
            SpecimenSource = false;
            SpecimenSourceDescription = string.Empty;
            SpecimenSourceMnemonicID = string.Empty;
            ReferralReason = string.Empty;
            ReferringPhysicianFName = string.Empty;
            ReferringPhysicianLName = string.Empty;
            ReferringPhysicianAddress1 = string.Empty;
            ReferringPhysicianAddress2 = string.Empty;
            ReferringPhysicianCity = string.Empty;
            ReferringPhysicianState = string.Empty;
            ReferringPhysicianZip = string.Empty;
            ReferringPhysicianPhone = string.Empty;
        }
    }
}
