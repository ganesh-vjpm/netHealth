using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class TreatmentCycle
    {
        public int? TreatmentCycleID { get; set; }
        public string ReasonForTreatment { get; set; }
        public int? PatientID { get; set; }
        public int? FacilityId { get; set; }
        public int? AdmissionID { get; set; }
        public int? ReferringPhysicianID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public DateTime? InjuryDate { get; set; }
        public int? InsuranceID { get; set; }
        public string Discipline { get; set; }
       // public int? UserID { get; set; }
      // public DateTime? DateAdded { get; set; }
      //  public int? LastUpdatedBy { get; set; }
       // public DateTime? LastUpdated { get; set; }
        public bool UseFLR { get; set; }
        public int? ImportID { get; set; }
        public bool? MedicareTherapyCapTrackingEnabled { get; set; }
        public string FacilityTreatmentCycleID { get; set; }
       // public bool? IsInsuranceMedicare { get; set; }
        public bool? Pediatric { get; set; }
        public int? BillingProviderId { get; set; }
        public int? ClinicianId { get; set; }
        public DateTime? ReasonForVisitDate { get; set; }
        public DateTime? ReportedDate { get; set; }
        public TimeSpan? StartWorkTime { get; set; }
        public string ReasonType { get; set; }
       // public int? WorkersCompensationId { get; set; }
        public int? PriorNumberOfVisits { get; set; }
        public bool? OnHold { get; set; }
    }
}
