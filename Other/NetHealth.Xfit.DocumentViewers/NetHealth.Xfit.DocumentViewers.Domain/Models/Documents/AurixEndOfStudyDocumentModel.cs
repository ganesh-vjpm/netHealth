using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class AurixEndOfStudyDocumentModel : BaseDocumentModel
    {
        #region Properties
        public AurixWoundModel Wound { get; set; }

        public bool? IsSubjectCompleteStudy { get; set; }


        public bool IsSubjectWithdrewConsent { get; set; }
        public bool IsInvestigatorDecision { get; set; }
        public bool IsAdverseSeriousAdverseEvent { get; set; }
        public bool IsSubjectNotCompliant { get; set; }
        public bool IsDeath { get; set; }
        public bool IsOtherReason { get; set; }
        public string OtherReasonForNotComepletedStudy { get; set; }

        public bool? TEAE { get; set; }
        public string TEAEDescription { get; set; }
        public DateTime? TEAEStartDate { get; set; }
        public DateTime? TEAEStopDate { get; set; }
        public bool? TEAESerious { get; set; }
        public string TEAEActionTaken { get; set; }
        public string TEAEOutcome { get; set; }
        public string TEAERelationship { get; set; }

        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }

        #endregion

        #region Constructor

        public AurixEndOfStudyDocumentModel()
        {
            Wound = new AurixWoundModel();
            IsSubjectWithdrewConsent = false;
            IsInvestigatorDecision = false;
            IsAdverseSeriousAdverseEvent = false;
            IsSubjectNotCompliant = false;
            IsDeath = false;
            IsOtherReason = false;
            OtherReasonForNotComepletedStudy = string.Empty;
        }

        #endregion
    }
}
