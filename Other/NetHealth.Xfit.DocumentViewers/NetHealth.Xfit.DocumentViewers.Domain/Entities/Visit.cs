using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class Visit
    {
        public int? VisitID {get;set;}
        public int? PatientID { get; set; }
        public DateTime? VisitDate { get; set; }
        public int? VisitStatus { get; set; }
        public string Username { get; set; }
        public DateTime? DateAdded { get; set; }

        public byte? RecActive { get; set; }
        public DateTime? VisitTime { get; set; }

        public int? PhysicianID { get; set; }
        public int? ClinicianID { get; set; }
        public string RoomNumber { get; set; }
        public string Notes { get; set; }
        public int? PhysicianDelay { get; set; }
        public Int16? ReasonCancelled { get; set; }
        public int? FacilityID { get; set; }
        public bool? FromPalm { get; set; }
        public DateTime? TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        public int? RecurringScheduleID { get; set; }
        public int? VisitTypeID { get; set; }
        public int? Days { get; set; }
        public Int16? Billable { get; set; }
        public Int16? ReasonNonBillable { get; set; }
        public Int16? InPatientVisit { get; set; }
        public string AccountNumber { get; set; }
        public int? VisitLengthInMinutes { get; set; }
        public DateTime? VisitEndTime { get; set; }
        public int? UserID { get; set; }
        public DateTime? LastUpdated { get; set; }

        public int? LastUpdatedBy { get; set; }
        public int? SecondClinicianID { get; set; }
        public int? RoomNumberID { get; set; }
        public int? InsuranceAuthorizationID { get; set; }
        public int? SyncUserID { get; set; }
        public int? VisitAcuity { get; set; }
        public int? ComponentOfCare { get; set; }
        public int? ImportID { get; set; }
        public DateTime? OriginallyScheduledVisitTime { get; set; }

        public int? PhysicalTherapistID { get; set; }
        public bool? WoundCareVisit { get; set; }
        public bool? HBOVisit { get; set; }
        public bool? OtherVisit { get; set; }
        public decimal? AmountPaid{get;set;}
	    public string Comments { get; set; }
        public int? WeeksInTreatment { get; set; }
        public string FacilityAppointmentID { get; set; }
        public int? CompressionDocumentID { get; set; }

        public int? SkinSubstituteIVDocumentID { get; set; }

        public int? SkinSubstituteOrderDocumentID { get; set; }

        public int? PatientVisitStatusID { get; set; }
        public DateTime? VisitFinalDate { get; set; }
        public bool? EditorSubmit { get; set; }

        public DateTime? VisitMadeDate { get; set; }

        public int? TreatmentCycleID { get; set; }
        public string ReasonCancelledOther { get; set; }
        public bool? checkedIn { get; set; }
        public bool? IsBlocked { get; set; }
        public bool? IsReserved { get; set; }

        public string ReservedPatientFName { get; set; }
        public string ReservedPatientLName { get; set; }
        public int? CancelledPlan { get; set; }
        public Int16? ReasonDeleted { get; set; }
        public string ReasonDeletedOther { get; set; }
        public int? BillingPrimaryClaimId { get; set; }
        public int? IgnoreForBillingReview { get; set; }
        public string WhiteboardStatus { get; set; }
        public int? InRoomStatus { get; set; }
        public bool? IsWalkInVisit { get; set; }
        public bool? MedicareTherapyCapTrackingEnabled { get; set; }
        public string PatientStatedReasonForVisit { get; set; }
        public int? CategoryId { get; set; }
        public int? CompanyId { get; set; }
        public string CancelledComment { get; set; }
        public int? VisitClassificationId { get; set; }
        public DateTime? TimeInToProvider { get; set; }
        public DateTime? ProviderOutTime { get; set; }
        public int? FacilityProtocolId { get; set; }
        public int? SupervisingPhysicianID { get; set; }
        public int? ThirdProviderId { get; set; }
        public int? PatientInsuranceId { get; set; }
        public int? WorkersCompensationId { get; set; }
        public bool? SelfPay { get; set; }
        public bool? GenerateProgressReport { get; set; }
        public bool? GeneratePlanOfCareReport { get; set; }
        public bool? GenerateReEvalReport { get; set; }
        public Guid? ConferenceId { get; set; }
	    public bool? IsTelehealthVisit { get; set; }
        public DateTimeOffset? VisitDateTimeUTC { get; set; }
        public DateTimeOffset? VisitEndTimeUTC { get; set; }
        public DateTimeOffset? OriginallyScheduledVisitTimeUTC { get; set; }
        public int? PatientFeedbackInviteId { get; set; }
        public DateTime? PatientFeedbackInviteDateTime { get; set; }
        public string TelehealthCode { get; set; }
        public int? MissedVisitPrediction { get; set; }

        public Visit()
        {          
            IsTelehealthVisit = false;
        }

    }

}