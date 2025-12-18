using System;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain.Entities
{
    public class AuditLog
    {
        [Key]
        public int LogID { get; set; }

        [Required]
        public DateTime? LogDateTime { get; set; }
       
        public int? LoginID { get; set; }

        public int? UserID { get; set; }

        public int? FacilityID { get; set; }

        public int? PatientID { get; set; }

        public int? VisitID { get; set; }
        public DateTime? VisitDate { get; set; }

        public int? SyncUserID { get; set; }

        public int? DocumentID { get; set; }

        [MaxLength(250)]
        public string LoggingDescription { get; set; }

        [MaxLength(50)]
        public string LoggingType { get; set; }

        [MaxLength(100)]
        public string ParentDocumentDescription { get; set; }
    }
}
