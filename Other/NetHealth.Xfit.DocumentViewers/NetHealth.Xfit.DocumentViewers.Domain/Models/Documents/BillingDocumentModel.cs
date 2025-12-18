using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BillingDocumentModel:BaseDocumentModel
    {
        [Display(Name = "Billing Instance ID")]
        public int BillingInstanceId { get; set; }
        
        [Display(Name = "Claim ID")]
        public int? ClaimId { get; set; }
        
        [Display(Name = "Update Claim")]
        public bool UpdateClaim { get; set; }
        
        [Display(Name = "Visit Start Time")]
        public DateTime? VisitStartTime { get; set; }
        
        [Display(Name = "Visit End Time")]
        public DateTime? VisitEndTime { get; set; }
        
        [Display(Name = "Time Zone")]
        public string VisitTimeZone { get; set; }
        
        [Display(Name = "Ignore Time Offset")]
        public bool? IgnoreTimeOffset { get; set; }
        
        public List<BillingInterventionModel> Interventions { get; set; }
        public List<BillingDiagnosisModel> Diagnoses { get; set; }
        
        [Display(Name = "Total Timed Minutes")]
        public int TotalTimedMinutes { get; set; }
        
        [Display(Name = "Total Treatment Minutes")]
        public int TotalTreatmentMinutes { get; set; }
        
        public List<BillingFLRGCodeCategoryModel> FLRGCodeCategories { get; set; }
        public List<BillingMessageModel> BillingMessages { get; set; }
        
        [Display(Name = "Visit Type")]
        public string VisitType { get; set; }

        [Display(Name = "PQRS 128 Met for Reporting Year")]
        public bool Pqrs128MetForReportingYear { get; set; }
        
        [Display(Name = "PQRS 128 Facility Procedure ID")]
        public int? PQRS128FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 128 Procedure ID")]
        public int? PQRS128ProcedureId { get; set; }
        
        [Display(Name = "PQRS 128 Text")]
        public string PQRS128Text { get; set; }
        
        [Display(Name = "PQRS 128 Code")]
        public string PQRS128Code { get; set; }
        
        [Display(Name = "PQRS 128 Description")]
        public string PQRS128Description { get; set; }

        [Display(Name = "PQRS 130 Facility Procedure ID")]
        public int? PQRS130FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 130 Procedure ID")]
        public int? PQRS130ProcedureId { get; set; }
        
        [Display(Name = "PQRS 130 Text")]
        public string PQRS130Text { get; set; }
        
        [Display(Name = "PQRS 130 Code")]
        public string PQRS130Code { get; set; }
        
        [Display(Name = "PQRS 130 Description")]
        public string PQRS130Description { get; set; }

        [Display(Name = "PQRS 131 Facility Procedure ID")]
        public int? PQRS131FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 131 Procedure ID")]
        public int? PQRS131ProcedureId { get; set; }
        
        [Display(Name = "PQRS 131 Text")]
        public string PQRS131Text { get; set; }
        
        [Display(Name = "PQRS 131 Code")]
        public string PQRS131Code { get; set; }
        
        [Display(Name = "PQRS 131 Description")]
        public string PQRS131Description { get; set; }

        [Display(Name = "PQRS 154 Met for Reporting Year")]
        public bool Pqrs154MetForReportingYear { get; set; }
        
        [Display(Name = "PQRS 154 Facility Procedure ID")]
        public int? PQRS154FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 154 Procedure ID")]
        public int? PQRS154ProcedureId { get; set; }
        
        [Display(Name = "PQRS 154 Text")]
        public string PQRS154Text { get; set; }
        
        [Display(Name = "PQRS 154 Code")]
        public string PQRS154Code { get; set; }
        
        [Display(Name = "PQRS 154 Description")]
        public string PQRS154Description { get; set; }

        [Display(Name = "PQRS 155 Met for Reporting Year")]
        public bool Pqrs155MetForReportingYear { get; set; }
        
        [Display(Name = "PQRS 155 Facility Procedure ID")]
        public int? PQRS155FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 155 Procedure ID")]
        public int? PQRS155ProcedureId { get; set; }
        
        [Display(Name = "PQRS 155 Text")]
        public string PQRS155Text { get; set; }
        
        [Display(Name = "PQRS 155 Code")]
        public string PQRS155Code { get; set; }
        
        [Display(Name = "PQRS 155 Description")]
        public string PQRS155Description { get; set; }

        [Display(Name = "PQRS 182 Facility Procedure ID")]
        public int? PQRS182FacilityProcedureId { get; set; }
        
        [Display(Name = "PQRS 182 Procedure ID")]
        public int? PQRS182ProcedureId { get; set; }
        
        [Display(Name = "PQRS 182 Text")]
        public string PQRS182Text { get; set; }
        
        [Display(Name = "PQRS 182 Code")]
        public string PQRS182Code { get; set; }
        
        [Display(Name = "PQRS 182 Description")]
        public string PQRS182Description { get; set; }

        [Display(Name = "Facility ID")]
        public int? FacilityId { get; set; }
        
        [Display(Name = "Sync User ID")]
        public int? SyncUserId { get; set; }
        
        [Display(Name = "User ID")]
        public int? UserId { get; set; }
        
        [Display(Name = "Date Added")]
        public DateTime? DateAdded { get; set; }
        
        [Display(Name = "Last Updated By")]
        public int? LastUpdatedBy { get; set; }
        
        [Display(Name = "Last Updated")]
        public DateTime? LastUpdated { get; set; }
        
        [Display(Name = "Apply Eight Minute Rule")]
        public bool ApplyEightMinuteRule { get; set; }
        
        [Display(Name = "Discipline")]
        public new string Discipline { get; set; }
        
        [Display(Name = "One Time Discharge Code")]
        public bool OneTimeDischargeCode { get; set; }

        // for viewer
        [Display(Name = "Time Difference")]
        public int TimeDifference
        {
            get
            {
                int timeDifference = 0;
                if (IgnoreTimeOffset.HasValue && IgnoreTimeOffset.Value)
                    timeDifference = Properties.HoursFromPittsburgh ?? timeDifference;

                return timeDifference;
            }
        }

        [Display(Name = "Visit Duration")]
        public string VisitDurationMinutes
        {
            get
            {
                return VisitStartTime.HasValue && VisitEndTime.HasValue ? 
                    string.Format((VisitEndTime.Value - VisitStartTime.Value).TotalMinutes.ToString() + " Minutes") :
                    string.Empty;
            }
        }

        public bool HasTimeData
        {
            get
            {
                return (VisitStartTime.HasValue && VisitStartTime.Value != DateTime.MinValue) ||
                       (VisitEndTime.HasValue && VisitEndTime.Value != DateTime.MinValue) ||
                       !string.IsNullOrWhiteSpace(VisitTimeZone) ||
                       !string.IsNullOrWhiteSpace(VisitDurationMinutes);
            }
        }

        [Display(Name = "Has Valid Interventions")]
        public bool ValidInterventions
        {
            get
            {
                return Interventions.Count > 0 &&
                    (Interventions.Count(intervention => (!string.IsNullOrWhiteSpace(intervention.Modifier) || intervention.Minutes.HasValue || intervention.Units.HasValue)) > 0);
            }
        }

        [Display(Name = "Has PQRS Data")]
        public bool HasPQRSData
        {
            get
            {
                return !string.IsNullOrWhiteSpace(PQRS128Text) ||
                       !string.IsNullOrWhiteSpace(PQRS130Text) ||
                       !string.IsNullOrWhiteSpace(PQRS131Text) ||
                       !string.IsNullOrWhiteSpace(PQRS154Text) ||
                       !string.IsNullOrWhiteSpace(PQRS155Text) ||
                       !string.IsNullOrWhiteSpace(PQRS182Text);
            }
        }

        public BillingDocumentModel()
        {
            Interventions = new List<BillingInterventionModel>();
            Diagnoses = new List<BillingDiagnosisModel>();
            FLRGCodeCategories = new List<BillingFLRGCodeCategoryModel>();
            BillingMessages = new List<BillingMessageModel>();
        }
    }

    public class BillingInterventionModel
    {
        [Display(Name = "Billing Intervention ID")]
        public int BillingInterventionId { get; set; }
        
        [Display(Name = "Billing Instance ID")]
        public int? BillingInstanceId { get; set; }
        
        [Display(Name = "Procedure ID")]
        public int? ProcedureId { get; set; }
        
        [Display(Name = "CPT4 Code")]
        public string Cpt4Code { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Facility Procedure ID")]
        public int? FacilityProcedureId { get; set; }
        
        [Display(Name = "Facility CPT4 Code")]
        public string FacilityCPT4Code { get; set; }
        
        [Display(Name = "Facility Description")]
        public string FacilityDescription { get; set; }
        
        [Display(Name = "Modifier")]
        public string Modifier { get; set; }
        
        [Display(Name = "Modifier Code")]
        public int? ModifierCode { get; set; }
        
        [Display(Name = "Minutes")]
        public int? Minutes { get; set; }
        
        [Display(Name = "Units")]
        public int? Units { get; set; }
        
        [Display(Name = "Quantity")]
        public float? Quantity { get; set; }
        
        [Display(Name = "Fee")]
        public decimal? Fee { get; set; }
        
        [Display(Name = "Is Timed Procedure")]
        public bool IsTimedProcedure { get; set; }
        
        [Display(Name = "Facility ID")]
        public int? FacilityId { get; set; }
        
        [Display(Name = "Sync User ID")]
        public int? SyncUserId { get; set; }
        
        [Display(Name = "User ID")]
        public int? UserId { get; set; }
        
        [Display(Name = "Not Billable")]
        public bool? NotBillable { get; set; }
        
        [Display(Name = "Date Added")]
        public DateTime? DateAdded { get; set; }
        
        [Display(Name = "Last Updated By")]
        public int? LastUpdatedBy { get; set; }
        
        [Display(Name = "Last Updated")]
        public DateTime? LastUpdated { get; set; }
        
        [Display(Name = "Import ID")]
        public int? ImportID { get; set; }
        
        [Display(Name = "Discipline")]
        public string Discipline { get; set; }
        
        [Display(Name = "Is FLR")]
        public bool? IsFLR { get; set; }
        
        [Display(Name = "Is Assistant")]
        public bool? IsAssistant { get; set; }
    }

    public class BillingDiagnosisModel
    {
        [Display(Name = "Billing Diagnosis ID")]
        public int BillingDiagnosisId { get; set; }
        
        [Display(Name = "Code")]
        public string Code { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Onset Date")]
        public DateTime? OnsetDate { get; set; }
        
        [Display(Name = "Comment")]
        public string Comment { get; set; }
    }

    public class BillingFLRGCodeCategoryModel
    {
        [Display(Name = "FLR G-Code Category ID")]
        public int FLRGCodeCategoryId { get; set; }
        
        [Display(Name = "Billing Instance ID")]
        public int? BillingInstanceId { get; set; }
        
        [Display(Name = "G-Code Category ID")]
        public int? GCodeCategoryId { get; set; }
        
        [Display(Name = "G-Code Category Text")]
        public string GCodeCategoryText { get; set; }
        
        [Display(Name = "Current Code Procedure ID")]
        public int? CurrentCodeProcedureId { get; set; }
        
        [Display(Name = "Current Code")]
        public string CurrentCode { get; set; }
        
        [Display(Name = "Current Code Facility Procedure ID")]
        public int? CurrentCodeFacilityProcedureId { get; set; }
        
        [Display(Name = "Current Code Facility Code")]
        public string CurrentCodeFacilityCode { get; set; }
        
        [Display(Name = "Current Code Modifier")]
        public int? CurrentCodeModifier { get; set; }
        
        [Display(Name = "Goal Code Procedure ID")]
        public int? GoalCodeProcedureId { get; set; }
        
        [Display(Name = "Goal Code")]
        public string GoalCode { get; set; }
        
        [Display(Name = "Goal Code Facility Procedure ID")]
        public int? GoalCodeFacilityProcedureId { get; set; }
        
        [Display(Name = "Goal Code Facility Code")]
        public string GoalCodeFacilityCode { get; set; }
        
        [Display(Name = "Goal Code Modifier")]
        public int? GoalCodeModifier { get; set; }
        
        [Display(Name = "Discharge Code Procedure ID")]
        public int? DischargeCodeProcedureId { get; set; }
        
        [Display(Name = "Discharge Code")]
        public string DischargeCode { get; set; }
        
        [Display(Name = "Discharge Code Facility Procedure ID")]
        public int? DischargeCodeFacilityProcedureId { get; set; }
        
        [Display(Name = "Discharge Code Facility Code")]
        public string DischargeCodeFacilityCode { get; set; }
        
        [Display(Name = "Discharge Code Modifier")]
        public int? DischargeCodeModifier { get; set; }
        
        [Display(Name = "Discharge Date")]
        public DateTime? DischargeDate { get; set; }
        
        [Display(Name = "Discharge Visit ID")]
        public int? DischargeVisitId { get; set; }
        
        [Display(Name = "Determined by Tool")]
        public bool DeterminedByTool { get; set; }
        
        [Display(Name = "Determined by Tool Description")]
        public string DeterminedByToolDescription { get; set; }
        
        [Display(Name = "Determined by Judgement")]
        public bool DeterminedByJudgement { get; set; }
        
        [Display(Name = "Category Complete")]
        public bool CategoryComplete { get; set; }
        
        [Display(Name = "Facility ID")]
        public int? FacilityId { get; set; }
        
        [Display(Name = "Sync User ID")]
        public int? SyncUserId { get; set; }
        
        [Display(Name = "User ID")]
        public int? UserId { get; set; }
        
        [Display(Name = "Date Added")]
        public DateTime? DateAdded { get; set; }
        
        [Display(Name = "Last Updated By")]
        public int? LastUpdatedBy { get; set; }
        
        [Display(Name = "Last Updated")]
        public DateTime? LastUpdated { get; set; }
        
        [Display(Name = "Sixty Day Discharge")]
        public bool SixtyDayDischarge { get; set; }
        
        [Display(Name = "Imported Category")]
        public bool ImportedCategory { get; set; }
        
        [Display(Name = "Treatment Cycle ID")]
        public int TreatmentCycleId { get; set; }
        
        [Display(Name = "For Reference on Editor")]
        public bool? ForReferenceOnEditor { get; set; }
        
        [Display(Name = "Imported from FOTO")]
        public bool ImportedFromFOTO { get; set; }

        // For viewer
        private string _currentCodeForDisplay;
        [Display(Name = "Current Code for Display")]
        public string CurrentCodeForDisplay
        {
            get { return _currentCodeForDisplay ?? CurrentCodeFacilityCode; }
            set { _currentCodeForDisplay = value; }
        }

        private string _goalCodeForDisplay;
        [Display(Name = "Goal Code for Display")]
        public string GoalCodeForDisplay
        {
            get { return _goalCodeForDisplay ?? GoalCodeFacilityCode; }
            set { _goalCodeForDisplay = value; }
        }

        private string _dischargeCodeForDisplay;
        [Display(Name = "Discharge Code for Display")]
        public string DischargeCodeForDisplay
        {
            get { return _dischargeCodeForDisplay ?? DischargeCodeFacilityCode; }
            set { _dischargeCodeForDisplay = value; }
        }
        
        [Display(Name = "Visit ID")]
        public string VisitId { get; set; }

        /// <summary>
        /// Gets the G-Code modifier text for display based on modifier value
        /// </summary>
        public static string GetGCodeModifierText(int? modifier)
        {
            if (!modifier.HasValue) return string.Empty;

            return modifier.Value switch
            {
                1 => "CH: 0%",
                2 => "CI: At least 1% but less than 20%",
                3 => "CJ: At least 20% but less than 40%",
                4 => "CK: At least 40% but less than 60%",
                5 => "CL: At least 60% but less than 80%",
                6 => "CM: At least 80% but less than 100%",
                7 => "CN: 100%",
                _ => string.Empty
            };
        }

        [Display(Name = "Current Code Modifier Text")]
        public string CurrentCodeModifierText => GetGCodeModifierText(CurrentCodeModifier);

        [Display(Name = "Goal Code Modifier Text")]
        public string GoalCodeModifierText => GetGCodeModifierText(GoalCodeModifier);

        [Display(Name = "Discharge Code Modifier Text")]
        public string DischargeCodeModifierText => GetGCodeModifierText(DischargeCodeModifier);
    }

    public class BillingMessageModel
    {
        [Display(Name = "Error Message")]
        public string ErrorMessage { get; set; }
        
        [Display(Name = "Severity")]
        public string Severity { get; set; }
        
        [Display(Name = "Code")]
        public string Code { get; set; }
    }
}
