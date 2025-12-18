using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SocialHistoryDocumentModel : BaseDocumentModel, IInformationObtained
    {
        [Display(Name = "Social History Items")]
        public List<FamilySocialHistoryDirectiveItemModel> SocialHistoryItems { get; set; }
        
        [Display(Name = "Social History Patient Instance ID")]
        public int? SocialHistoryPatientInstanceID { get; set; }
        
        [Display(Name = "Information Obtained From")]
        public string InformationObtainedFrom { get; set; }
        
        [Display(Name = "Smoking Status")]
        public int? SmokingStatus { get; set; }
        
        [Display(Name = "Smoking Status Text")]
        public string SmokingStatusText { get; set; }
        
        [Display(Name = "Smoking Status Value")]
        public string SmokingStatusValue { get; set; }
        
        [Display(Name = "Unable to Obtain Smoking Status")]
        public bool UnableToObtainSmokingStatus { get; set; }
        
        [Display(Name = "Unable to Obtain Detail")]
        public string UnableToObtainDetail { get; set; }
        
        [Display(Name = "Information Obtained From Patient")]
        public bool InformationObtainedFromPatient { get; set; }
        
        [Display(Name = "Information Obtained From Care Giver")]
        public bool InformationObtainedFromCareGiver { get; set; }
        
        [Display(Name = "Information Obtained From Chart")]
        public bool InformationObtainedFromChart { get; set; }
        
        [Display(Name = "Unable to Obtain Information")]
        public bool UnableToObtainInformation { get; set; }

        //PQRS Measure 47 Data Points
        [Display(Name = "PQRS Measure 47 Unable to Discuss Plan")]
        public bool PQRSMeasure47UnableToDiscussPlan { get; set; }
        
        [Display(Name = "PQRS Measure 47 Plan Discussed")]
        public bool PQRSMeasure47PlanDiscussed { get; set; }

        [Display(Name = "Unable to discuss Advanced Care Plan")]
        public string PQRSMeasure47UnableToDiscussPlanAnswer { get; set; }
        
        [Display(Name = "Advanced Care Plan was discussed with the patient and/or surrogate decision maker")]
        public string PQRSMeasure47PlanDiscussedAnswer { get; set; }
        
        [Display(Name = "Use Social Document")]
        public bool useSocDoc { get; set; }

        // Depression Screening Properties
        [Display(Name = "Unable to Obtain Depression Screening")]
        public bool UnableToObtainDepressionScreening { get; set; }
        
        [Display(Name = "Unable to Obtain Depression Screening Reason")]
        public string UnableToObtainDepressionScreeningReason { get; set; }
        
        [Display(Name = "Home Care Visit")]
        public bool HomeCare { get; set; }
        
        [Display(Name = "Depression Screening Tool")]
        public string DepressionScreeningTool { get; set; }
        
        [Display(Name = "Date of Screening")]
        public DateTime? DateOfScreening { get; set; }
        
        [Display(Name = "Positive/Negative for Depression")]
        public int? DepressionDiagnosis { get; set; }
        
        [Display(Name = "Follow-Up Plan")]
        public string DepressionFollowUpPlan { get; set; }

        // HRSN Screening Properties
        [Display(Name = "Unable to Obtain HRSN Status")]
        public bool? UnableToObtainHrsnStatus { get; set; }
        
        [Display(Name = "Unable to Obtain HRSN Screening Reason")]
        public string UnableToObtainHrsnScreeningReason { get; set; }
        
        [Display(Name = "HRSN Screening Tool")]
        public string HrsnScreeningTool { get; set; }
        
        [Display(Name = "Date of Screening")]
        public DateTime? HrsnScreenDate { get; set; }
        
        [Display(Name = "Positive/Negative for HRSN")]
        public int? HrsnPatientDiagnosis { get; set; }
        
        [Display(Name = "Follow-Up Plan")]
        public string HrsnFollowUpPlan { get; set; }
        
        [Display(Name = "Follow-Up Date")]
        public DateTime? HrsnFollowUpDate { get; set; }

        [Display(Name = "Social History")]
        public string SocialHistoryItemsDisplay
        {
            get
            {
                if ((SocialHistoryItems?.Count ?? 0) == 0 && !SmokingStatus.HasValue)
                    return null;

                var sb = new StringBuilder();

                // Smoking status
                if (SmokingStatus.HasValue)
                {
                    sb.Append(SmokingStatusValue);
                    if (!string.IsNullOrEmpty(SmokingStatusText))
                        sb.Append(" - " + SmokingStatusText);
                    sb.Append(", ");
                }

                // Social history items
                if (SocialHistoryItems?.Count > 0)
                {
                    foreach (var item in SocialHistoryItems)
                    {
                        if (item.ItemType == FamilySocialHistoryItemTypes.SocialHistoryItem)
                        {
                            sb.Append(item.ItemTypeName);
                            if (!string.IsNullOrEmpty(item.Answer))
                                sb.Append(" - " + item.Answer);
                            sb.Append(", ");
                        }
                    }
                }

                if (sb.Length >= 2)
                    sb.Remove(sb.Length - 2, 2);

                return sb.ToString();
            }
        }

        [Display(Name = "Depression Screening Result")]
        public string DepressionDiagnosisDisplay
        {
            get
            {
                if (!DepressionDiagnosis.HasValue) return null;
                return DepressionDiagnosis.Value == 1 
                    ? "Patient is positive for depression" 
                    : "Patient is negative for depression, no follow-up is required";
            }
        }

        [Display(Name = "HRSN Screening Result")]
        public string HrsnPatientDiagnosisDisplay
        {
            get
            {
                if (!HrsnPatientDiagnosis.HasValue) return null;
                return HrsnPatientDiagnosis.Value == 1 
                    ? "Patient is positive for health-related social need" 
                    : "Patient is negative for health-related social need, no follow-up required";
            }
        }

        [Display(Name = "Unable to Obtain Depression Screening Reason")]
        public string UnableToObtainDepressionScreeningDisplay
        {
            get
            {
                if (!UnableToObtainDepressionScreening) return null;
                return !string.IsNullOrEmpty(UnableToObtainDepressionScreeningReason) 
                    ? "Unable to Obtain - " + UnableToObtainDepressionScreeningReason 
                    : "Unable to Obtain";
            }
        }

        [Display(Name = "Unable to Obtain HRSN Screening Reason")]
        public string UnableToObtainHrsnScreeningDisplay
        {
            get
            {
                if (!UnableToObtainHrsnStatus.HasValue || !UnableToObtainHrsnStatus.Value) return null;
                return !string.IsNullOrEmpty(UnableToObtainHrsnScreeningReason) 
                    ? "Unable to Obtain - " + UnableToObtainHrsnScreeningReason 
                    : "Unable to Obtain";
            }
        }

        [Display(Name = "Date of Screening")]
        public string DateOfScreeningFormatted =>
            DateOfScreening.HasValue
                ? DateOfScreening.Value.ToShortDateString()
                : string.Empty;

        [Display(Name = "Date of Screening")]
        public string HrsnScreenDateFormatted =>
            HrsnScreenDate.HasValue
                ? HrsnScreenDate.Value.ToShortDateString()
                : string.Empty;

        [Display(Name = "Follow-Up Date")]
        public string HrsnFollowUpDateFormatted =>
            HrsnFollowUpDate.HasValue
                ? HrsnFollowUpDate.Value.ToShortDateString()
                : string.Empty;

        public bool HasDepressionData =>
            UnableToObtainDepressionScreening ||
            HomeCare ||
            !string.IsNullOrEmpty(DepressionScreeningTool) ||
            DateOfScreening.HasValue ||
            DepressionDiagnosis.HasValue ||
            !string.IsNullOrEmpty(DepressionFollowUpPlan);

        public bool HasHrsnData =>
            (UnableToObtainHrsnStatus.HasValue && UnableToObtainHrsnStatus.Value) ||
                     !string.IsNullOrEmpty(HrsnScreeningTool) ||
                     HrsnScreenDate.HasValue ||
                     HrsnPatientDiagnosis.HasValue ||
                     !string.IsNullOrEmpty(HrsnFollowUpPlan) ||
                     HrsnFollowUpDate.HasValue;

        #region Constructors

        public SocialHistoryDocumentModel()
        {
            SocialHistoryItems = new List<FamilySocialHistoryDirectiveItemModel>();
            SmokingStatusText = string.Empty;
            InformationObtainedFrom = string.Empty;
            UnableToObtainDetail = string.Empty;
            UnableToObtainSmokingStatus = false;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
            PQRSMeasure47UnableToDiscussPlanAnswer = string.Empty;
            
            // Initialize new properties
            UnableToObtainDepressionScreening = false;
            UnableToObtainDepressionScreeningReason = string.Empty;
            HomeCare = false;
            DepressionScreeningTool = string.Empty;
            DepressionFollowUpPlan = string.Empty;
            UnableToObtainHrsnScreeningReason = string.Empty;
            HrsnScreeningTool = string.Empty;
            HrsnFollowUpPlan = string.Empty;
        }

        #endregion
    }
}
