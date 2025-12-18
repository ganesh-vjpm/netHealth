


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ProgressNoteDictationDocumentModel : PhysicianDictationDocumentModel
    {
        public string SubjectiveSection { get; set; }
        public string ObjectiveSection { get; set; }
        public string AssessmentSection { get; set; }
        public string PlanSection { get; set; }
        public string ProcedureSection { get; set; }

        public ProgressNoteDictationDocumentModel()
        {
            SubjectiveSection = string.Empty;
            ObjectiveSection = string.Empty;
            AssessmentSection = string.Empty;
            PlanSection = string.Empty;
            ProcedureSection = string.Empty;

            ProgressNoteMModalWorkTypeValue = "12345";
            DictationType = "Progress Note";
        } 
    }
}
