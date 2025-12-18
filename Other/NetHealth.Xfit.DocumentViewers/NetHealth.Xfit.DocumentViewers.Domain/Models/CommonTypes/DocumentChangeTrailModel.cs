using NetHealth.DocumentEntities;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{ 
    public class DocumentChangeTrailModel : ContributionModel
    {
        public DocumentID? DocumentID { get; set; }
        public DocumentID? ParentDocumentID { get; set; }
        public string DocumentType { get; set; }

    }

    public class ContributionModel
    {
        public PersonModel User { get; set; }
        public DateTime? ModificationDate { get; set; }

        public ContributionModel()
        {
            this.User = new PersonModel();
        }
    }
}
