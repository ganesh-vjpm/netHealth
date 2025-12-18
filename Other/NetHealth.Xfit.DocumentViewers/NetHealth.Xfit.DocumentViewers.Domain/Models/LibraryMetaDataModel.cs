using NetHealth.DocumentEntities;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public  class LibraryMetaDataModel: DocumentMetaData
    {
        public int? PatientID { get; set; }
        public int? PhysicianID { get; set; }
        public int? SupervisingPhysicianID { get; set; }
        public int? ThirdProviderID { get; set; }
        public int? ClinicianID { get; set; }
        public int? SecondClinicianID { get; set; }
        public int? PhysicalTherapistID { get; set; }
        public DocumentStatus Status { get; set; }
        public bool Signed { get; set; }
        public int? FacilitySettingsInstanceID { get; set; }

        public int? DepartmentID { get; set; }
        public int? JobClassID { get; set; }
        public int? DivisionID { get; set; }
        public int? LocationID { get; set; }
        public int? CompanyID { get; set; }

        public new DateTime? DocumentDate { get; set; }
    }
}
