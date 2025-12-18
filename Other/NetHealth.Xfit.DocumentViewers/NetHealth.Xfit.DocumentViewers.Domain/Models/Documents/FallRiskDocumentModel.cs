

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FallRiskDocumentModel : BaseDocumentModel
    {
        public int? PatientFallAssessmentInstanceID { get; set; }
        public int? RiskLevelID { get; set; }
        
        [Display(Name = "Risk Level")]
        public string RiskLevel { get; set; }
        
        [Display(Name = "Plan of Care")]
        public string PlanOfCare { get; set; }
        
        [Display(Name = "Total Score")]
        public float? Score { get; set; }
        
        public List<FallAssessmentItemModel> AssessmentItems { get; set; }
        
        [Display(Name = "Unable to Obtain")]
        public bool UnableToObtain { get; set; }
        
        public string UnableToObtainCode { get; set; }
        
        [Display(Name = "Unable to Perform Assessment")]
        public string UnableToObtainReason { get; set; }

        // Computed property for formatted score display
        [Display(Name = "Score")]
        public string ScoreDisplay
        {
            get
            {
                return Score?.ToString() ?? "";
            }
        }

        public FallRiskDocumentModel()
        {
            RiskLevel = string.Empty;
            PlanOfCare = string.Empty;
            AssessmentItems = new List<FallAssessmentItemModel>();
            UnableToObtain = false;
            UnableToObtainCode = string.Empty;
            UnableToObtainReason = string.Empty;
        }
    }

    public class FallAssessmentItemModel
    {
        public int? FallAssessmentID { get; set; }
        public int? GroupID { get; set; }

		public string GroupName { get; set; }

		public string Question { get; set; }
        
        [Display(Name = "Score")]
        public float? Score { get; set; }
        
        [Display(Name = "Answer")]
        public string Answer { get; set; }
        
        public int? AnswerCode { get; set; }
        public List<MasterCPT4Model> Codes { get; set; }

        // Computed property for score display (hides when score is 0 and answer is empty)
        [Display(Name = "Score")]
        public string ScoreDisplay
        {
            get
            {
                if (Score == 0 && string.IsNullOrEmpty(Answer))
                {
                    return "";
                }
                return Score?.ToString() ?? "";
            }
        }

        public FallAssessmentItemModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Answer = string.Empty;
            Codes = new List<MasterCPT4Model>();
        }
    }
}
