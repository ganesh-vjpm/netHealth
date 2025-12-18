using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentPropertiesModel
    {
        #region MetaData
        public Dictionary<string, string> Settings { get; set; }
        public int? DocumentID { get; set; }


        public string Title { get; set; }

        public int? VisitID { get; set; }

        public int? TreatmentCycleID { get; set; }

        public int? ParentDocumentID { get; set; }


        public int? PreviousDocumentID { get; set; }


        public PatientModel Patient { get; set; }

        [Display(Name = "Date")]
        public string DocumentDate { get; set; }


        public int FacilityID { get; set; }
        public string FacilityIDEncryptedString { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime LastUpdated { get; set; }
        public DateTime? DateAddedUtc { get; set; }
        public int? HoursFromPittsburgh { get; set; }
        public string TimeZoneId { get; set; }
        public int? SyncUserID { get; set; }

        public int FacilitySettingsInstanceID { get; set; }

        /// <summary>
        /// DocumentDate return as a DateTime type. Needed because of Sql Server 2005 not supporting all DateTime types in xml schemas. 
        /// </summary>
        public DateTime DocumentDateTime
        {
            get
            {
                if (string.IsNullOrWhiteSpace(this.DocumentDate) || !DateTime.TryParse(this.DocumentDate, out var docDate))
                    return new DateTime();
                else return docDate;
            }
        }

        public string ShortDate
        {
            get { return this.DocumentDateTime.ToShortDateString(); }
        }
        #endregion

        #region Settings

        public bool ShowMultipleSignatures => HasSetting("MultipleSignatures");
        public bool PrintPatientSignatureLine { get; set; }
        public bool RemotePhysicianEditable { get; set; }

        /// <summary>
        /// Helper Property to determine whether to use Centimeters or not.
        /// </summary>
        public bool UseCentimeters
        {
            get { return HasSetting("Measurement"); }
        }

        /// <summary>
        /// Helper Property to determine whether to used Centimeters for Stomas/Ostomy or not.
        /// </summary>
        public bool UseCentimetersForStomas
        {
            get { return HasSetting("OstomyStomaMeasurementUnit"); }
        }

        /// <summary>
        /// Dumb helper property to help determine what the facility is using to label visits.
        /// </summary>
        public string VisitLabel
        {
            get
            {
                return HasSetting("UseEncounter") ? "Encounter" : "Visit";
            }
        }

        /// <summary>
        /// Returns the string value of a setting
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public string GetSetting(string key, string defaultValue)
        {
            return Settings.TryGetValue(key, out var setting) ? setting : defaultValue;
        }

        /// <summary>
        /// Check if a setting is enabled
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public bool HasSetting(string setting)
        {
            return Settings.ContainsKey(setting);
        }

        #endregion
       

        #region Person
      
      
        public string AccountNumber { get; set; }
       
        public PersonModel Physician { get; set; }
       
        public PersonModel SupervisingPhysician { get; set; }
       
        public PersonModel ThirdProvider { get; set; }
       
        public PersonModel Clinician { get; set; }
       
        public PersonModel SecondClinician { get; set; }
       
        public PersonModel PhysicalTherapist { get; set; }
       
        public PersonModel User { get; set; }
       
        public PersonModel LastUpdatedBy { get; set; }

        #endregion

      
        public string ComponentOfCare { get; set; }
        #region Company


      
        [Display(Name = "Company")]
        public string CompanyName =>Company?.Name;

      
        [Display(Name = "Department")]
        public string DepartmentName =>Department?.Name;

      
        [Display(Name = "Job Class")]
        public string JobClassName => JobClass?.Name; 

      
        [Display(Name = "Division")]
        public string DivisionName => Division?.Name;

      
        [Display(Name = "Location")]
        public string LocationName => Location?.Name;

        public DepartmentModel Department { get; set; }
        public JobClassModel JobClass { get; set; }
        public DivisionModel Division { get; set; }
        public LocationModel Location { get; set; }
        public CompanyModel Company { get; set; }
        #endregion

        public DocumentPropertiesModel()
        {
            Settings = new Dictionary<string, string>();
        }

    }
}
