using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentationViewModel
    {
        public string ShowDocumentHeader{get;set;}
        public string ShowDocumentFooter { get; set; }
        public string ShowDocumentSignatures { get; set; }
        public string Title { get; set; }
        public bool IsSimpleHtml { get; set; }

        public List<BaseDocumentModel> Documents{get;set;}
        public HeaderModel HeaderInfo { get; set; }
        public HeaderFooterModel FooterLayout { get; set; }
        public DocumentationViewModel()
        {
            Documents = new List<BaseDocumentModel>();
            HeaderInfo = new HeaderModel();
            FooterLayout = new HeaderFooterModel();
        }
    }
}
