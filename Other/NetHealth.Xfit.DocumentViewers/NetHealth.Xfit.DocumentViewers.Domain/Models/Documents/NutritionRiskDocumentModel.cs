using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NutritionRiskDocumentModel : BaseDocumentModel
    {
        public int? PatientNutritionAssessmentInstanceID { get; set; }
        public int? RiskLevelID { get; set; }
        public string RiskLevel { get; set; }
        public string PlanOfCare { get; set; }
        public int? PatientAgreement { get; set; }
        public float? Score { get; set; }
        public string Height { get; set; }
        public string Weight { get; set; }
        public float? BMI { get; set; }
        public float? HeightMetric { get; set; }
        public float? WeightMetric { get; set; }

        public List<NutritionAssessmentItemModel> AssessmentItems { get; set; }

        public NutritionRiskDocumentModel()
        {
            RiskLevel = string.Empty;
            PlanOfCare = string.Empty;
            Height = string.Empty;
            Weight = string.Empty;
            AssessmentItems = new List<NutritionAssessmentItemModel>();
        }
    }

    public class NutritionAssessmentItemModel
    {
        public int? NutritionAssessmentID { get; set; }
        public int? GroupID { get; set; }
        public string GroupName { get; set; }
        public string Question { get; set; }
        public float? Score { get; set; }
        public string Answer { get; set; }
        public int? AnswerCode { get; set; }

        public NutritionAssessmentItemModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Answer = string.Empty;
        }
    }
}
