using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ClinicLevelOfCareDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Clinic Level Of Care Instance ID")]
        public int? ClinicLevelOfCareInstanceID { get; set; }
        
        [Display(Name = "Level Of Care ID")]
        public int? LevelOfCareID { get; set; }
        
        [Display(Name = "Level Of Care")]
        public string LevelOfCareDescription { get; set; }
        
        [Display(Name = "Total Score")]
        public int? Score { get; set; }
        
        [Display(Name = "Is this the patient's first visit")]
        public bool FirstVisit { get; set; }
        
        [Display(Name = "Plan Of Care")]
        public string PlanOfCare { get; set; }
        
        [Display(Name = "Assessment Items")]
        public List<ClinicLevelOfCareItemModel> Items { get; set; }

        // National Healing Property
        [Display(Name = "Has it been 3 years or more since the patient's last registration in the hospital (inpatient or outpatient)?")]
        public bool PatientSeenAtHospitalInLastThreeYears { get; set; }

        /// <summary>
        /// Gets the appropriate label for the first visit question based on facility settings
        /// </summary>
        public string FirstVisitLabel
        {
            get
            {
                if (HasCurrentFacilitySetting("AccelecareClient"))
                    return "Has it been 3 years or more since the patient's last registration in the hospital (inpatient or outpatient)?";
                else
                    return "Is this the patient's first visit";
            }
        }

        /// <summary>
        /// Gets the appropriate boolean value to display based on facility settings
        /// </summary>
        public bool FirstVisitValue
        {
            get
            {
                if (HasCurrentFacilitySetting("AccelecareClient"))
                    return PatientSeenAtHospitalInLastThreeYears;
                else
                    return FirstVisit;
            }
        }

        [Display(Name = "Total Score")]
        public string ScoreFormatted => Score.HasValue ? Score.ToString() : string.Empty;

        public ClinicLevelOfCareDocumentModel()
        {
            LevelOfCareDescription = string.Empty;
            FirstVisit = false;
            PatientSeenAtHospitalInLastThreeYears = false;
            PlanOfCare = string.Empty;
            Items = new List<ClinicLevelOfCareItemModel>();
        }
    }
}
