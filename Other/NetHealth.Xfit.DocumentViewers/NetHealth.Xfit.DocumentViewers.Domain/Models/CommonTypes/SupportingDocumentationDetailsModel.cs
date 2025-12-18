using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class SupportingDocumentationDetailsModel
    {
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public bool IsSuggestedDocument { get; set; }
        public int DocumentId { get; set; }
        public DateTime? DocumentDate { get; set; }
        public bool? Signed { get; set; }
        public bool Enabled { get; set; }
        public string FacilitySetting { get; set; }
        public bool Selected { get; set; }
        public int? BaseDocumentId { get; set; }
    }
}
