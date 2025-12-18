
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ProgressNoteDocumentModel : BaseDocumentModel
    {
        public int? ProgressNoteID { get; set; }

        public string SubjectiveSection { get; set; }
        public string ObjectiveSection { get; set; }
        public string AssessmentSection { get; set; }
        public string DiagnosisSection { get; set; }
        public string ProceduresSection { get; set; }
        public string PlanSection { get; set; }
        public List<DocumentChangeTrailModel> AssessmentSectionDocumentContributions { get; set; }
        public List<DocumentChangeTrailModel> ObjectiveSectionDocumentContributions { get; set; }
        public List<DocumentChangeTrailModel> PlanSectionDocumentContributions { get; set; }
        public List<DocumentChangeTrailModel> ProcedureSectionDocumentContributions { get; set; }
        public List<DocumentChangeTrailModel> SubjectiveSectionDocumentContributions { get; set; }

        public string PhysicianSubjectiveSection { get; set; }
        public string PhysicianObjectiveSection { get; set; }
        public string PhysicianAssessmentSection { get; set; }
        public string PhysicianPlanSection { get; set; }
        public string PhysicianProceduresSection { get; set; }

        public List<PatientMedicationDetailTOModel> ProgressNoteMedications { get; set; }
        public List<ContributionModel> AssessmentManualContributions { get; set; }
        public List<ContributionModel> ObjectiveManualContributions { get; set; }
        public List<ContributionModel> PlanManualContributions { get; set; }
        public List<ContributionModel> ProceduresManualContributions { get; set; }
        public List<ContributionModel> SubjectiveManualContributions { get; set; }

        public ProgressNoteDocumentModel()
        {
            SubjectiveSection = string.Empty;
            ObjectiveSection = string.Empty;
            AssessmentSection = string.Empty;
            DiagnosisSection = string.Empty;
            ProceduresSection = string.Empty;
            PlanSection = string.Empty;
            PhysicianAssessmentSection = string.Empty;
            PhysicianObjectiveSection = string.Empty;
            PhysicianPlanSection = string.Empty;
            PhysicianProceduresSection = string.Empty;
            PhysicianSubjectiveSection = string.Empty;
            ProgressNoteMedications = new List<PatientMedicationDetailTOModel>();
            AssessmentSectionDocumentContributions = new List<DocumentChangeTrailModel>();
            ObjectiveSectionDocumentContributions = new List<DocumentChangeTrailModel>();
            SubjectiveSectionDocumentContributions = new List<DocumentChangeTrailModel>();
            PlanSectionDocumentContributions = new List<DocumentChangeTrailModel>();
            ProcedureSectionDocumentContributions = new List<DocumentChangeTrailModel>();

            AssessmentManualContributions = new List<ContributionModel>();
            ObjectiveManualContributions = new List<ContributionModel>();
            PlanManualContributions = new List<ContributionModel>();
            ProceduresManualContributions = new List<ContributionModel>();
            SubjectiveManualContributions = new List<ContributionModel>();
        }
    }
}
