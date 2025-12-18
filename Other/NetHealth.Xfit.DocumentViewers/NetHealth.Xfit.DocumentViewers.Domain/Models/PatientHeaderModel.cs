using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PatientHeaderModel
    {
        public PatientHeaderType PatientHeaderType { get; set; }
        public bool ShowClinician { get; set; }
        public bool ShowSecondClinician { get; set; }
        public bool ShowAccountNumber { get; set; }


        [Display(Name = "Date of Service")]
        public string DocumentDate { get; set; }
        #region Person

        [Display(Name = "Patient Name")]
        public string PatientFormalName => Patient?.FormalName;


        [Display(Name = "Patient Name")]
        public string PatientFormalNameWithSuffix => Patient?.FormalNameWithSuffix;

        [Display(Name = "Medical Record Number")]
        public string PatientNumber => Patient?.PatientNumber;


        [Display(Name = "Date of Birth")]
        public string PatientDOB => Patient?.PatientDOB;
        public string AccountNumber { get; set; }


        public PatientModel Patient { get; set; }

        [Display(Name = "Physician/Extender")]
        public PersonModel Physician { get; set; }

        // ReDoc Only
        [Display(Name = "Referring Physician")]
        public PersonModel ReferringPhysician { get; set; } 

        // WoundExpert Only
        [Display(Name = "Supervising Physician")]
        public PersonModel SupervisingPhysician { get; set; }

        public PersonModel ThirdProvider { get; set; }

        public PersonModel Clinician { get; set; }

        public PersonModel SecondClinician { get; set; }

        public PersonModel PhysicalTherapist { get; set; }

        public PersonModel User { get; set; }

        public PersonModel LastUpdatedBy { get; set; }

        #endregion

        public string ComponentOfCare { get; set; }

        [Display(Name = "Reason for Treatment")]
        public string ReasonForTreatment { get; set; }

        #region Company

        [Display(Name = "Company")]
        public string CompanyName => Company?.Name;


        [Display(Name = "Department")]
        public string DepartmentName => Department?.Name;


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

        #region Labels
        public string ComponentOfCareLabel { get; set; }

        #endregion


        public PatientHeaderModel()
        { 
            PatientHeaderType = PatientHeaderType.Default;
            ShowClinician = true;
            ShowSecondClinician = true;
            ShowAccountNumber = true;
            ComponentOfCareLabel = "Component of Care";
        }
    }
}