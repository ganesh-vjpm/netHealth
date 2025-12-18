using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MultiDisciplinaryCarePlanDocumentModel : BaseDocumentModel
    {
        public int? MutliDisciplinaryCarePlanID { get; set; }
        public List<MultiDisciplinaryCarePlanProblemModel> Problems { get; set; }

        public MultiDisciplinaryCarePlanDocumentModel()
        {
            Problems = new List<MultiDisciplinaryCarePlanProblemModel>();
        }
    }

    public class MultiDisciplinaryCarePlanProblemModel
    {
        public int? FacilityProblemID { get; set; }
        public int? OrderNumber { get; set; }
        public string ProblemName { get; set; }
        public List<MultiDisciplinaryNursingDiagnosisModel> NursingDiagnoses { get; set; }
        public List<MultiDisciplinaryGoalModel> Goals { get; set; }
        public List<MultiDisciplinaryInterventionModel> Interventions { get; set; }
        public List<MultiDisciplinaryTreatmentActivityModel> TreatmentActivities { get; set; }
        public bool ActiveProblem { get; set; }
        public string Notes { get; set; }

        public MultiDisciplinaryCarePlanProblemModel()
        {
            ProblemName = string.Empty;
            NursingDiagnoses = new List<MultiDisciplinaryNursingDiagnosisModel>();
            Goals = new List<MultiDisciplinaryGoalModel>();
            Interventions = new List<MultiDisciplinaryInterventionModel>();
            TreatmentActivities = new List<MultiDisciplinaryTreatmentActivityModel>();
            ActiveProblem = true;
            Notes = string.Empty;
        }
    }

    public class MultiDisciplinaryNursingDiagnosisModel
    {
        public int? FacilityNursingDiagnosisID { get; set; }
        public int? OrderNumber { get; set; }
        public string NursingDiagnosisName { get; set; }
        public Guid UniqueID { get; set; }

        public MultiDisciplinaryNursingDiagnosisModel()
        {
            NursingDiagnosisName = string.Empty;
            UniqueID = Guid.NewGuid();
        }
    }

    public class MultiDisciplinaryGoalModel
    {
        public int? FacilityGoalID { get; set; }
        public int? OrderNumber { get; set; }
        public string GoalName { get; set; }
        public Guid UniqueID { get; set; }
        public int? StatusCode { get; set; }
        public string StatusText { get; set; }
        public DateTime DateInitiated { get; set; }
        public DateTime? DateInactivated { get; set; }
        public string UnmetReason { get; set; }

        public MultiDisciplinaryGoalModel()
        {
            GoalName = string.Empty;
            UniqueID = Guid.NewGuid();
            StatusText = string.Empty;
            DateInitiated = DateTime.Today;
            DateInactivated = null;
            UnmetReason = string.Empty;
        }
    }

    public class MultiDisciplinaryInterventionModel
    {
        public int? FacilityInterventionID { get; set; }
        public int? OrderNumber { get; set; }
        public string InterventionName { get; set; }
        public Guid UniqueID { get; set; }

        public MultiDisciplinaryInterventionModel()
        {
            InterventionName = string.Empty;
            UniqueID = Guid.NewGuid();
        }
    }

    public class MultiDisciplinaryTreatmentActivityModel
    {
        public int? FacilityTreatmentActivityID { get; set; }
        public int? OrderNumber { get; set; }
        public string TreatmentActivityName { get; set; }
        public TreatmentActivityType TreatmentActivityType { get; set; }
        public Guid UniqueID { get; set; }
        public DateTime? Date { get; set; }
        public bool ResultsReceived { get; set; }

        public MultiDisciplinaryTreatmentActivityModel()
        {
            TreatmentActivityName = string.Empty;
            UniqueID = Guid.NewGuid();
            TreatmentActivityType = TreatmentActivityType.None;
            ResultsReceived = false;
        }
    }

    public enum TreatmentActivityType
    {
        None = 0,
        Manual = 1,
        TestOutsideOfClinic = 2,
        AncillaryService = 3,
        Other = 4,
        Education = 5
    }
}
