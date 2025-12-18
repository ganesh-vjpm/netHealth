using System;



namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public enum ScreeningOptions
    {
        RuledOut,
        PendingDecision,
        WaitList,
        Initiated
    }

    public enum RuledOutOptions
    {
        ContraindicationIdentified,
        NoAppropriateIndication,
        MedicallyUnstable,
        WoundImproving,
        PatientRefused
    }

    public enum PatientRefusedOptions
    {
        Financial,
        ConfinementAnxiety,
        Transportation,
        WorkSchedule
    }

    public enum WaitListOptions
    {
        PendingChamberAvailability,
        Other
    }

   
    public class HBOScreeningChecklistDocumentModel : BaseDocumentModel
    {
        #region Properties 

        public int? HBOScreeningCheckListID { get; set; }

        public bool HBOConsult { get; set; }
        public DateTime? HBOConsultDate { get; set; }

        public ScreeningOptions? ScreeningOption { get; set; }
        public string ScreeningOptionDescription { get; set; }

        public RuledOutOptions? RuledOutOption { get; set; }
        public string RuledOutOptionDescription { get; set; }

        public PatientRefusedOptions? PatientRefusedOption { get; set; }
        public string PatientRefusedOptionDescription { get; set; }

        public string PendingDecisionOptionDescription { get; set; }

        public bool FurtherDiagnosticTesting { get; set; }
        public bool InsuranceApproval { get; set; }

        public WaitListOptions? WaitListOption { get; set; }
        public string WaitListOptionDescription { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? NumberOfTreatments { get; set; }
        public string WaitListDescription { get; set; }
        public string WaitListNotes { get; set; }

        #endregion

        #region Constructor

        public HBOScreeningChecklistDocumentModel()
        {
            ScreeningOptionDescription = string.Empty;
            RuledOutOptionDescription = string.Empty;
            PatientRefusedOptionDescription = string.Empty;
            WaitListOptionDescription = string.Empty;
            WaitListDescription = string.Empty;
            WaitListNotes = string.Empty;
            PendingDecisionOptionDescription = string.Empty;
        }

        #endregion

    }
}
