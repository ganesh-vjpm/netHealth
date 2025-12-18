

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NonComplianceDocumentModel : BaseDocumentModel
    {
        public int? NonComplianceInstanceID { get; set; }
        public int? Exercise { get; set; }
        public int? GlucoseControl { get; set; }
        public int? Compression { get; set; }
        public int? WoundVisits { get; set; }
        public int? DietOrSupplements { get; set; }
        public int? OffLoadingOrProtection { get; set; }
        public int? Medication { get; set; }
        public int? DressingChanges { get; set; }
        public int? LimbElevation { get; set; }
        public string Other { get; set; }
        public int? GeneralCompliance { get; set; }
        public int? SmokingCessation { get; set; }
        public int? HBOVisits { get; set; }
        public int? CompletionOfOrderedTestsOrStudies { get; set; }

        public NonComplianceDocumentModel()
        {
            Other = string.Empty;
        }
    }
}
