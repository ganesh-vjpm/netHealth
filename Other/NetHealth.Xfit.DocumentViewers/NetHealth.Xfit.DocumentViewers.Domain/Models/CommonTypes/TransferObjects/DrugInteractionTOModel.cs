using System;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DrugInteractionTOModel : FacilitySpecificTOModel
    {
        public int? InteractionID { get; set; }
        public int? PatientID { get; set; }
        public int? VisitID { get; set; }
        public int? AdmissionID { get; set; }
        public int? UserID { get; set; }
        public DateTime? InteractionDate { get; set; }
        public string InteractionType { get; set; }
        public string InteractionWarning { get; set; }
        public string PhysicianRationale { get; set; }
        public string WarningDisplayedOn { get; set; }
        public string WarningResult { get; set; }
        public bool ActiveWarning { get; set; }

        public DrugInteractionTOModel()
        {
            InteractionType = "";
            InteractionWarning = "";
            PhysicianRationale = "";
            WarningDisplayedOn = "";
            WarningResult = "";
            ActiveWarning = false;
        }
    }
}