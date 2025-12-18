using NetHealth.Xfit.DocumentViewers.Domain.Models;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class VisitModel
    {
        public int? VisitID { get; set; }
        public int? PatientID { get; set; }
        public string AccountNumber { get; set; }
        public DateTime? VisitTime { get; set; }
        public DateTime? VisitEndTime { get; set; }
        public DateTimeOffset? VisitEndTimeUtc { get; set; }
        public DateTime? VisitDate { get; set; }
        public DateTimeOffset? VisitDateTimeUtc { get; set; }
       // public int? VisitLength { get; set; }
        public int? VisitStatus { get; set; }
        public string VisitType { get; set; }

        public string RoomNumber { get; set; }
        public string Notes { get; set; }
       // public int? RecurringVisitID { get; set; }

        public DateTime? TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        public int UserID { get; set; }
        public int? RoomNumberID { get; set; }
        public DateTime? DateAdded { get; set; }
        public int? VisitAcuity { get; set; }
        public int? ReasonCancelled { get; set; }
        //public string ReasonCancelledValue { get; set; }
        public string ReasonCancelledOther { get; set; }
        //public string PatientPhotoFileExtension { get; set; }
        public int? ComponentOfCareId { get; set; }
        public string ComponentOfCare { get; set; }
        
        public DateTime? OriginallyScheduledVisitTime { get; set; }
        public DateTimeOffset? OriginallyScheduledVisitTimeUtc { get; set; }

        public bool? WoundCareVisit { get; set; }
        public bool? HboVisit { get; set; }
        public bool? OtherVisit { get; set; }
        public decimal? AmountPaid { get; set; }
        public string Comments { get; set; }
        public string CancelledComment { get; set; }
        public DateTime? VisitFinalDate { get; set; }
        public int? BillingPrimaryClaimId { get; set; }
        //public string FacilityLocationBannerId { get; set; }
      
        public int? SupervisingPhysicianID { get; set; }

        public int? ThirdProviderID { get; set; }

        public int? PatientInsuranceId { get; set; }

        public int? WorkersCompensationId { get; set; }

        public bool? SelfPay { get; set; }
        public bool? GenerateProgressReport { get; set; }
        public bool? GenerateReEvalReport { get; set; }
        public bool? GeneratePlanOfCareReport { get; set; }
        //public bool? IsSigned { get; set; }

        //public string PatientPortalViewName { get; set; }
        public Guid? ConferenceId { get; set; }
        public bool? IsTelehealthVisit { get; set; }
        public TreatmentCycleModel TreatmentCycle { get; set; }
    }
}
