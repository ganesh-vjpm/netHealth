using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class SupportingDocumentationTOModel
    {
        public int? BaseDocumentID { get; set; }
        public int? DocumentID { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public int? UserID { get; set; }
        public DateTime? DocumentDate { get; set; }
        public int? SupportingDocumentationLogID { get; set; }
        public int? PatientID { get; set; }
        public bool DocumentSigned { get; set; }
        public string BaseDocumentType { get; set; }
        public int? BaseDocumentVisitID { get; set; }
        public string SupportingDocumentPdfUrl { get; set; }

        public SupportingDocumentationTOModel()
        {
            DocumentType = string.Empty;
            DocumentName = string.Empty;
            BaseDocumentType = string.Empty;
        }
    }
    public class SupportingDocumentationTOHelperModel
    {
        public string encBaseDocumentID { get; set; }
        public string encDocumentID { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public string encUserID { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string encPatientID { get; set; }
        public bool DocumentSigned { get; set; }
    }
}
