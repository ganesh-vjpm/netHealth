using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class MasterDocumentOptionSpecification : SpecificationBase<MasterDocumentOption>
    {
        public string DocumentType { get; set; }
        public override IQueryable<MasterDocumentOption> Filter(IQueryable<MasterDocumentOption> query)
        {
            if (!string.IsNullOrEmpty(DocumentType))
            {
                query = query.Where(d => d.DocumentType == DocumentType);
            }
            return query;
        }
    }
}
