using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class Physician
    {
        public int PhysicianID { get; set; }
        public string PhysicianLName { get; set; }
        public string PhysicianFName { get; set; }
        public string PhysicianMName { get; set; }
        public string PhysicianSuffix { get; set; }

        public int? FacilityID { get; set; }
        [Column("PhysicianTitle")]
        public int? PhysicianTitleID { get; set; }
        public bool? recActive { get; set; }
        public int? PhysicianUserID { get; set; }
        public int? BillingProviderID { get; set; }
        public string PhysicianFax { get; set; }
        public bool? WoundCare { get; set; }
        public bool? Referring { get; set; }
        public bool? PrimaryCare { get; set; }
        public bool? Attending { get; set; }
        public bool? ExternalProvider { get; set; }
        public bool? SupervisingPhysician { get; set; }
        public string PhysicianEmail { get; set; }
        public string PhysicianPager { get; set; }
        public string PhysicianPhone { get; set; }
        public int? UserID { get; set; }
        public DateTime? DateAdded { get; set; }

        public virtual PhysicianTitle PhysicianTitle { get; set; }
    }
}
