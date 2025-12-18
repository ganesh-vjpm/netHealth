using System;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PatientCommunicationDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Patient Communication ID")]
        public int? PatientCommunicationID { get; set; }
        
        [Display(Name = "Date")]
        public DateTime? Date { get; set; }
        
        [Display(Name = "Time")]
        public DateTime? Time { get; set; }
        
        [Display(Name = "Contact Made By")]
        public PersonModel ContactMadeBy { get; set; }
        
        [Display(Name = "Call Type Code")]
        public int? CallTypeCode { get; set; }
        
        [Display(Name = "Communication Type")]
        public string CallType { get; set; }
        
        [Display(Name = "Read Back")]
        public bool ReadBack { get; set; }
        
        [Display(Name = "Log")]
        public string Log { get; set; }
        
        [Display(Name = "Amendment Request ID")]
        public int? AmendmentRequestID { get; set; }
        
        [Display(Name = "Amendment Request")]
        public bool AmendmentRequest { get; set; }
        
        [Display(Name = "Request Date")]
        public DateTime? AmendmentRequestDateTime { get; set; }
        
        [Display(Name = "Request Submitted By")]
        public string AmendmentRequestSubmittedBy { get; set; }
        
        [Display(Name = "Response to Request")]
        public int? AmendmentRequestResponse { get; set; }
        
        [Display(Name = "Amendment Request Reason")]
        public string AmendmentRequestReason { get; set; }
        
        [Display(Name = "Patient Reminder Provided via Preferred Communication Method")]
        public bool? ReminderProvided { get; set; }
        
        [Display(Name = "Associated Incident ID")]
        public int? AssociatedIncidentId { get; set; }
        
        [Display(Name = "Associated Incident")]
        public string AssociatedIncidentTitle { get; set; }
        
        [Display(Name = "Summary")]
        public string Label { get; set; }

        // Computed properties for complex display logic
        [Display(Name = "Date & Time")]
        public string FormattedDateTime 
        { 
            get 
            {
                if (!Date.HasValue) return string.Empty;
                
                if (Time.HasValue)
                    return $"{Date.Value.ToLongDateString()} {Time.Value.ToString("h:mm tt")}";
                else
                    return Date.Value.ToShortDateString();
            }
        }

        [Display(Name = "Request Time")]
        public string FormattedAmendmentRequestTime
        {
            get
            {
                return AmendmentRequestDateTime.HasValue ? 
                    AmendmentRequestDateTime.Value.ToString("h:mm tt") : string.Empty;
            }
        }

        [Display(Name = "Response to Request")]
        public string AmendmentRequestResponseText
        {
            get
            {
                if (!AmendmentRequestResponse.HasValue) return string.Empty;
                return AmendmentRequestResponse.Value == 1 ? "Approved" : "Denied";
            }
        }

        public PatientCommunicationDocumentModel()
        {
            ContactMadeBy = new PersonModel();
            CallType = string.Empty;
            ReadBack = false;
            Log = string.Empty;
            AmendmentRequest = false;
            AmendmentRequestReason = string.Empty;
        }
    }
}

