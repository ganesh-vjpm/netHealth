using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ClinicalAssessmentDocumentModel : BaseDocumentModel
    {
        public int? ClinicalAssessmentId { get; set; }
        public List<ClinicalAssessmentModel> ClinicalAssessments { get; set; }

        public ClinicalAssessmentDocumentModel()
        {
            ClinicalAssessments = new List<ClinicalAssessmentModel>();
        }
    }

    public class ClinicalAssessmentModel
    {
        public string InjuryId { get; set; }
        public string InjuryName { get; set; }
        public string ConditionId { get; set; }
        public string ConditionName { get; set; }
        public string BodyPartId { get; set; }
        public string BodyPartName { get; set; }
        public string Cause { get; set; }
        public string Activity { get; set; }
        public string Location { get; set; }
        public string InjuryConditionNotes { get; set; }
    }
}
