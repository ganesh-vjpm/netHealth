
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DischargeInfoDocumentModel : BaseDocumentModel
    {
        public int? DischargeInfoInstanceID { get; set; }
        
        public int? AmbulatoryStatusCode { get; set; }
        [Display(Name = "Ambulatory Status")]
        public string AmbulatoryStatus { get; set; }
        
        public int? DestinationCode { get; set; }
        [Display(Name = "Discharge Destination")]
        public string Destination { get; set; }
        
        public int? TransportationCode { get; set; }
        [Display(Name = "Transportation")]
        public string Transportation { get; set; }
        
        [Display(Name = "Accompanied By")]
        public string DischargeAccompaniedBy { get; set; }
        
        public int? DischargeConditionCode { get; set; }
        [Display(Name = "Discharge Condition")]
        public string DischargeCondition { get; set; }
        
        public int? FacilityTypeCode { get; set; }
        [Display(Name = "Facility Type")]
        public string FacilityType { get; set; }
        
        public int? TelephonedCode { get; set; }
        [Display(Name = "Telephoned")]
        public string Telephoned { get; set; }
        
        [Display(Name = "Spoke With")]
        public string SpokeWith { get; set; }
        
        public int? OrdersFaxedCode { get; set; }
        [Display(Name = "Orders Sent")]
        public string OrdersFaxed { get; set; }
        
        public int? FollowUpAppt { get; set; }
        public int? LettersSent { get; set; }
        
        [Display(Name = "Sent To")]
        public string SentTo { get; set; }
        
        [Display(Name = "Schedule Follow-up Appointment")]
        public bool ScheduleFollowUp { get; set; }
        
        [Display(Name = "Follow Up Scheduled")]
        public bool FollowUpScheduled { get; set; }
        
        public int? AnFacilityTypeCode { get; set; }
        [Display(Name = "Facility Type")]
        public string AnFacilityType { get; set; }
        
        public int? AnTelephonedCode { get; set; }
        [Display(Name = "Telephoned")]
        public string AnTelephoned { get; set; }
        
        [Display(Name = "Spoke With")]
        public string AnSpokeWith { get; set; }
        
        public int? AnOrdersFaxedCode { get; set; }
        [Display(Name = "Orders Sent")]
        public string AnOrdersFaxed { get; set; }
        
        [Display(Name = "Medication Reconciliation completed and provided to Patient/Care Provider")]
        public bool ReceivedMedicationReport { get; set; }
        
        public int? ClinicalSummaryProvided { get; set; }
        public DateTime? ClinicalSummaryProvidedDate { get; set; }
        
        public List<ClinicalSummaryRecipientModel> ClinicalSummaryRecipients { get; set; }

        public int? DischargePainLevelCode { get; set; }
        [Display(Name = "Discharge Pain Level")]
        public string DischargePainLevel { get; set; }

        public CompanyModel HomeHealth { get; set; }
        [Display(Name = "Home Health Nurse")]
        public string HomeHealthNurse { get; set; }

        // Computed properties for complex display logic
        [Display(Name = "Clinical Summary of Care")]
        public string ClinicalSummaryDisplay
        {
            get
            {
                switch (ClinicalSummaryProvided)
                {
                    case -1:
                        return "Patient Declined";
                    case 1:
                        var result = "Provided";
                        if (ClinicalSummaryProvidedDate.HasValue)
                            result += " on " + ClinicalSummaryProvidedDate.Value.Date.ToShortDateString();
                        return result;
                    default:
                        return "";
                }
            }
        }

        // Business logic properties
        public bool ShouldShowAdditionalNotification => !string.IsNullOrEmpty(AnFacilityType);
        public bool ShouldShowHomeHealthCompany => FacilityTypeCode == 1 || (FacilityTypeCode == 1 && AnFacilityTypeCode == 1);
        public bool ShouldShowAnHomeHealthCompany => AnFacilityTypeCode == 1 && FacilityTypeCode != 1;

        // Home Health Company display properties
        public string HomeHealthCompanyName => HomeHealth?.Name ?? string.Empty;
        
        public string HomeHealthAddressLine1 => HomeHealth?.Address?.AddressLine1 ?? string.Empty;
        
        public string HomeHealthAddressLine2 => HomeHealth?.Address?.AddressLine2 ?? string.Empty;
        
        public string HomeHealthCityStateZip
        {
            get
            {
                var parts = new List<string>();
                var city = HomeHealth?.Address?.City;
                var state = HomeHealth?.Address?.State;
                var zip = HomeHealth?.Address?.ZipCode;
                
                if (!string.IsNullOrEmpty(city))
                    parts.Add(city);
                
                if (!string.IsNullOrEmpty(state))
                {
                    if (parts.Any())
                        parts.Add($", {state}");
                    else
                        parts.Add(state);
                }
                
                if (!string.IsNullOrEmpty(zip))
                    parts.Add(zip);
                
                return string.Join(" ", parts);
            }
        }
        
        public string HomeHealthPhone => HomeHealth?.PhoneNumber?.FormattedNumber ?? string.Empty;
        
        public string HomeHealthFax => HomeHealth?.FaxNumber?.FormattedNumber ?? string.Empty;
        
        public string HomeHealthContactName
        {
            get
            {
                var firstName = HomeHealth?.Contact?.FirstName;
                var lastName = HomeHealth?.Contact?.LastName;
                if (!string.IsNullOrEmpty(firstName) || !string.IsNullOrEmpty(lastName))
                    return $"{firstName} {lastName}".Trim();
                return string.Empty;
            }
        }
        
        public string HomeHealthContactPhone => HomeHealth?.Contact?.PhoneNumber?.FormattedNumber ?? string.Empty;
        public DischargeInfoDocumentModel()
        {
            AmbulatoryStatus = string.Empty;
            Destination = string.Empty;
            Transportation = string.Empty;
            DischargeAccompaniedBy = string.Empty;
            DischargeCondition = string.Empty;
            FacilityType = string.Empty;
            Telephoned = string.Empty;
            SpokeWith = string.Empty;
            OrdersFaxed = string.Empty;
            SentTo = string.Empty;
            ScheduleFollowUp = false;
            FollowUpScheduled = false;
            AnFacilityType = string.Empty;
            AnTelephoned = string.Empty;
            AnSpokeWith = string.Empty;
            AnOrdersFaxed = string.Empty;
            ReceivedMedicationReport = false;
            ClinicalSummaryRecipients = new List<ClinicalSummaryRecipientModel>();

            DischargePainLevel = string.Empty;
            HomeHealth = new CompanyModel();
            HomeHealthNurse = string.Empty;
        }

     

        #region Member Classes

        public class ClinicalSummaryRecipientModel
		{
            [Display(Name = "Form")]
            public string DocumentForm { get; set; }
            
            [Display(Name = "Type")]
            public string RecipientType { get; set; }
            
            [Display(Name = "Recipient")]
            public string RecipientName { get; set; }
        }

        #endregion
    }
}
