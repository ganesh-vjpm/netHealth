using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BarriersToGoalsDocumentModel : BaseDocumentModel
    {
        public int? Version { get; set; }
        public int? BarriersToGoalsId { get; set; }

        public List<BarrierModel> BarriersToIndependence { get; set; }
        public List<BarrierModel> FunctionalProblems { get; set; }
        public List<BarrierModel> Impairments { get; set; }
        public List<BarrierModel> OutcomeInfluencingFactors { get; set; }
        public List<BarrierModel> StrengthPositiveExpectations { get; set; }
        public List<GoalsContentModel> PatientCaregiverGoals { get; set; }
        public List<GoalsContentModel> ClinicianLongTermGoals { get; set; }
        public List<GoalsContentModel> ClinicianShortTermGoals { get; set; }
        public List<GoalsContentModel> CompletedPatientCaregiverGoals { get; set; }
        public List<GoalsContentModel> CompletedClinicianLongTermGoals { get; set; }
        public List<GoalsContentModel> CompletedClinicianShortTermGoals { get; set; }
        public List<GoalsContentModel> ArchivedPatientCaregiverGoals { get; set; }
        public List<GoalsContentModel> ArchivedClinicianLongTermGoals { get; set; }
        public List<GoalsContentModel> ArchivedClinicianShortTermGoals { get; set; }
        public string GoalComments { get; set; }

        public BarriersToGoalsDocumentModel()
        {
            BarriersToIndependence = new List<BarrierModel>();
            PatientCaregiverGoals = new List<GoalsContentModel>();
            ClinicianLongTermGoals = new List<GoalsContentModel>();
            ClinicianShortTermGoals = new List<GoalsContentModel>();
            CompletedPatientCaregiverGoals = new List<GoalsContentModel>();
            CompletedClinicianLongTermGoals = new List<GoalsContentModel>();
            CompletedClinicianShortTermGoals = new List<GoalsContentModel>();
            ArchivedPatientCaregiverGoals = new List<GoalsContentModel>();
            ArchivedClinicianLongTermGoals = new List<GoalsContentModel>();
            ArchivedClinicianShortTermGoals = new List<GoalsContentModel>();
            FunctionalProblems = new List<BarrierModel>();
            Impairments = new List<BarrierModel>();
            OutcomeInfluencingFactors = new List<BarrierModel>();
            StrengthPositiveExpectations = new List<BarrierModel>();
        }
    }


    public class BarrierModel
    {
        public int? BarrierId { get; set; }
        public int? ParentInstanceId { get; set; }
        public string BarrierDescription { get; set; }
        public bool ShowComment { get; set; }
        public string BarrierComment { get; set; }
        public bool? Print { get; set; }
        public bool? IsNew { get; set; }
        public string Category { get; set; }
        public int? Library { get; set; }
    }

    public class GoalsContentModel
    {
        public int? GoalId { get; set; }
        public string GoalNumber { get; set; }
        public int? ParentInstanceId { get; set; }
        public string GoalDescription { get; set; }
        public string GoalCategory { get; set; }
        public DateTime? GoalDate { get; set; }
        public bool PatientWill { get; set; }
        public bool CaregiverWill { get; set; }
        public bool ClinicianWill { get; set; }
        public bool ShowComment { get; set; }

        [Display(Name = "Comments")]
        public string GoalComment { get; set; }

        public bool? Print { get; set; }
        public bool? PrintUnmodified { get; set; }

        public string Status { get; set; }
        public DateTime? StatusDate { get; set; }
        public string MetStatus { get; set; }

        public string UnmodifiedName { get; set; }
        public bool? UnmodifiedPatientWill { get; set; }
        public bool? UnmodifiedCaregiverWill { get; set; }
        public bool? UnmodifiedClinicianWill { get; set; }
        public DateTime? UnmodifiedGoalDate { get; set; }

        public bool? IsNewGoal { get; set; }
        public bool? IsGoalModified { get; set; } //Only true if row has both new and old goal

        public string FormatGoalDescription(string goalDescription, int? version = null)
        {
            goalDescription = Formatting.ReplaceLineBreaksForHTML(goalDescription.TrimEnd('.')).Sanitize();
            goalDescription = Formatting.SetFirstLetterToLower(goalDescription);
            if (version >= 2)
            {
                if (goalDescription.StartsWith("will "))
                {
                    return goalDescription;
                }
                return "will " + goalDescription;
            }
            return goalDescription;
        }
    }

   
}


