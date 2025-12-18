using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PressureUlcerRiskDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Patient Pressure Ulcer Instance ID")]
        public int? PatientPressureUlcerInstanceID { get; set; }
        
        [Display(Name = "Risk Level ID")]
        public int? RiskLevelID { get; set; }
        
        [Display(Name = "Level")]
        public string RiskLevel { get; set; }
        
        [Display(Name = "Plan of Care")]
        public string PlanOfCare { get; set; }
        
        [Display(Name = "Score")]
        public float? Score { get; set; }
        
        [Display(Name = "Assessment Items")]
        public List<PressureUlcerAssessmentItemModel> AssessmentItems { get; set; }
        
        [Display(Name = "Braden Scale")]
        public bool BradenScale { get; set; }

        public PressureUlcerRiskDocumentModel()
        {
            RiskLevel = string.Empty;
            PlanOfCare = string.Empty;
            AssessmentItems = new List<PressureUlcerAssessmentItemModel>();
        }
    }

    public class PressureUlcerAssessmentItemModel
    {
        [Display(Name = "Assessment ID")]
        public int? PressureUlcerAssessmentID { get; set; }
        
        [Display(Name = "Group ID")]
        public int? GroupID { get; set; }
        
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }
        
        [Display(Name = "Question")]
        public string Question { get; set; }
        
        [Display(Name = "Score")]
        public float? Score { get; set; }
        
        [Display(Name = "Answer")]
        public string Answer { get; set; }
        
        [Display(Name = "Answer Code")]
        public int? AnswerCode { get; set; }

        public PressureUlcerAssessmentItemModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Answer = string.Empty;
        }
    }
}
