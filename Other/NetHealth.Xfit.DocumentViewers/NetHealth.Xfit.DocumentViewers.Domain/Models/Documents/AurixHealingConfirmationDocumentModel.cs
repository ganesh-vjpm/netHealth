using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AurixHealingConfirmationDocumentModel : BaseDocumentModel
    {
        #region Properties

        public AurixWoundModel Wound { get; set; }

        public bool? WoundHealed { get; set; }
        public bool? PatientAntibiotics { get; set; }
        public string PatientAntibioticList { get; set; }

        public bool? TEAE { get; set; }
        public string TEAEDescription { get; set; }
        public DateTime? TEAEStartDate { get; set; }
        public DateTime? TEAEStopDate { get; set; }
        public bool? TEAESerious { get; set; }
        public string TEAEActionTaken { get; set; }
        public string TEAEOutcome { get; set; }
        public string TEAERelationship { get; set; }

        public int? PhysicianID { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }

        //[NonSerialized]
        //private bool SentBeforeSigned;

        #endregion

        #region Constructor

        public AurixHealingConfirmationDocumentModel()
        {
            Wound = new AurixWoundModel();
        }

        #endregion
    }
}
