using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AbuseScreeningAssessmentDocumentModel : BaseDocumentModel, IInformationObtained
    {
        public List<AbuseScreeningAssessmentModel> Assessments { get; set; }
        public List<AbuseScreeningAssessmentResponseModel> Responses { get; set; }
        public string InformationObtainedFrom { get; set; }
        public string UnableToObtainDetail { get; set; }
        public bool InformationObtainedFromPatient { get; set; }
        public bool InformationObtainedFromCareGiver { get; set; }
        public bool InformationObtainedFromChart { get; set; }
        public bool UnableToObtainInformation { get; set; }

        //PQRS Measure 181 Data Points
        [Display(Name = "Patient is not eligible for Abuse Screening for the following reason")]
        public string PQRSMeasure181PatientNotEligibleForAbuseScreening { get; set; }
        [Display(Name = "Follow-up plan not documented")]
        public bool? FollowUpNotDocumented { get; set; }
        public string FollowUpNotDocumentedReason { get; set; }
        [Display(Name = "Name of Abuse Screening Tool")]
        public string ScreeningTool { get;set; }

        public AbuseScreeningAssessmentDocumentModel()
        {
            Assessments = new List<AbuseScreeningAssessmentModel>();
            Responses = new List<AbuseScreeningAssessmentResponseModel>();
            UnableToObtainDetail = string.Empty;
            InformationObtainedFrom = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
            PQRSMeasure181PatientNotEligibleForAbuseScreening = string.Empty;
        }
    }

    public class AbuseScreeningAssessmentModel
    {
        public int? AbuseScreeningAssessmentID { get; set; }
        public int? SortOrder { get; set; }
        public string GroupName { get; set; }
        public List<AbuseScreeningAssessmentQuestionModel> Questions { get; set; }

        public AbuseScreeningAssessmentModel()
        {
            GroupName = string.Empty;
            Questions = new List<AbuseScreeningAssessmentQuestionModel>();
        }
    }

    public class AbuseScreeningAssessmentQuestionModel
    {
        public int? QuestionID { get; set; }
        public int? SortOrder { get; set; }
        public string Question { get; set; }
        public bool? Response { get; set; }
        public string ResponseText { get; set; }

        public AbuseScreeningAssessmentQuestionModel()
        {
            Question = string.Empty;
            ResponseText = string.Empty;
        }
    }

    public class AbuseScreeningAssessmentResponseModel
    {
        public int? ResponseID { get; set; }
        public int? SortOrder { get; set; }
        public string Response { get; set; }
        public string ResponseText { get; set; }
        public bool Selected { get; set; }

        public AbuseScreeningAssessmentResponseModel()
        {
            Response = string.Empty;
            ResponseText = string.Empty;
            Selected = false;
        }
    }
}
