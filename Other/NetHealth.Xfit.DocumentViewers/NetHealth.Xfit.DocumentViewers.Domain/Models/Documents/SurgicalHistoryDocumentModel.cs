using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SurgicalHistoryDocumentModel : BaseDocumentModel, IInformationObtained
    {
        #region Constructor
        public SurgicalHistoryDocumentModel()
        {
            SurgicalHistoryLines = new List<SurgicalHistoryLine>();
            HospitalHistoryLines = new List<HospitalHistoryLine>();
            UnableToObtainInformation = false;
            UnableToObtainDetail = string.Empty;
            InformationObtainedFrom = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
        }
        #endregion

        #region Properties
        [Display(Name = "Surgical Patient Instance ID")]
        public int? SurgicalPatientInstanceID { get; set; }
        
        [Display(Name = "Surgical History")]
        public List<SurgicalHistoryLine> SurgicalHistoryLines { get; set; }
        
        [Display(Name = "Hospital History")]
        public List<HospitalHistoryLine> HospitalHistoryLines { get; set; }
        
        [Display(Name = "Unable To Obtain Information")]
        public bool UnableToObtainInformation { get; set; }
        
        [Display(Name = "Unable To Obtain Detail")]
        public string UnableToObtainDetail { get; set; }
        
        [Display(Name = "Information Obtained From Patient")]
        public bool InformationObtainedFromPatient { get; set; }
        
        [Display(Name = "Information Obtained From Care Giver")]
        public bool InformationObtainedFromCareGiver { get; set; }
        
        [Display(Name = "Information Obtained From Chart")]
        public bool InformationObtainedFromChart { get; set; }
        
        [Display(Name = "Information Obtained From")]
        public string InformationObtainedFrom { get; set; }

        /// <summary>
        /// Determines if any surgical history line has an age value for conditional age column display
        /// </summary>
        public bool ShowAgeColumn => SurgicalHistoryLines?.Any(item => item.HistoryAge.HasValue) == true;

        #endregion


        public class SurgicalHistoryLine
        {
            [Display(Name = "Patient System ID")]
            public int? PatientSystemID { get; set; }
            
            [Display(Name = "Patient Surgical History Item ID")]
            public int? PatientSurgicalHistoryItemID { get; set; }
            
            [Display(Name = "Facility Surgical History Item ID")]
            public int? FacilitySurgicalHistoryItemID { get; set; }
            
            [Display(Name = "Master Surgical History Item ID")]
            public int? MasterSurgicalHistoryItemID { get; set; }
            
            [Display(Name = "Facility System ID")]
            public int? FacilitySystemID { get; set; }
            
            [Display(Name = "Date")]
            public DateTime? HistoryDate { get; set; }
            
            [Display(Name = "Surgical History")]
            public string Name { get; set; }
            
            [Display(Name = "Comment:")]
            public string Comment { get; set; }
            
            [Display(Name = "Age")]
            public int? HistoryAge { get; set; }
            
            //Used for sorting the elements for display
            [Display(Name = "Sort Order")]
            public int? ItemSortOrder { get; set; }
            
            [Display(Name = "Implantable Device")]
            public ImplantableDevice ImplantableDevices { get; set; }

            public SurgicalHistoryLine()
            {
                Name = string.Empty;
                Comment = string.Empty;
            }
        }

        public class HospitalHistoryLine
        {
            [Display(Name = "Hospitalization")]
            public string HospitalizationName { get; set; }
            
            [Display(Name = "Date")]
            public DateTime? HospitalizationDate { get; set; }
            
            [Display(Name = "Comment")]
            public string HospitalizationComment { get; set; }

            public HospitalHistoryLine()
            {
                HospitalizationName = string.Empty;
                HospitalizationComment = string.Empty;
            }
        }

        public class ImplantableDevice
        {
            [Display(Name = "Implantable Device ID")]
            public int? SurgicalHistoryImplantableDevicesID { get; set; }
            
            [Display(Name = "Patient Instance Items ID")]
            public int? SurgicalHistoryPatientInstanceItemsID { get; set; }
            
            [Display(Name = "UDI:")]
            public string Udi { get; set; }
            
            [Display(Name = "Description:")]
            public string Description { get; set; }
            
            [Display(Name = "Location")]
            public string Location { get; set; }
            
            [Display(Name = "Implant Date")]
            public DateTime? ImplantDate { get; set; }
            
            [Display(Name = "Device Status")]
            public string ImplantableDeviceStatus { get; set; }
            
            [Display(Name = "Reason Inactive")]
            public string ReasonInactive { get; set; }
            
            [Display(Name = "Device ID")]
            public string DeviceId { get; set; }
            
            [Display(Name = "Lot/Batch Number")]
            public string LotBatchNumber { get; set; }
            
            [Display(Name = "Serial Number")]
            public string SerialNumber { get; set; }
            
            [Display(Name = "Expiration Date")]
            public DateTime? ExpirationDate { get; set; }
            
            [Display(Name = "Manufacturer Date")]
            public DateTime? ManufacturerDate { get; set; }
            
            [Display(Name = "HCTP Device")]
            public string HctpDevice { get; set; }
            
            [Display(Name = "Device Description")]
            public string DeviceDescription { get; set; }
            
            [Display(Name = "Brand Name")]
            public string BrandName { get; set; }
            
            [Display(Name = "Version/Model")]
            public string VersionOrModel { get; set; }
            
            [Display(Name = "Company Name")]
            public string CompanyName { get; set; }
            
            [Display(Name = "MRI Safety Labeling")]
            public string MriSafetyLabeling { get; set; }
            
            [Display(Name = "Rubber/Latex Label")]
            public string RubberOrLatexLabel { get; set; }
            
            [Display(Name = "Active")]
            public string Active { get; set; }
        }
    }
}
