
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentFacilityOptionModel
    {
        public string DocumentLabel { get; set; }
        public bool? ShowMultipleSignatures { get; set; }
        public bool? PrintPatientSignatureLine { get; set; }
        public bool? RemotePhysicianEditable { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public bool? InheritInformation { get; set; }
        public bool? Signable { get; set; }
        public bool? AllowInheritInfo { get; set; }
        public string DocumentSetupURL { get; set; }
        public string DocumentSetupURLOneUi { get; set; }
        //public LockingOptions LockingOptions { get; set; }
        public int? AllowedAddendums { get; set; }
        public string CustomQuestionsAdminURL { get; set; }
        public bool? AllowCustomQuestions { get; set; }

    }
}
