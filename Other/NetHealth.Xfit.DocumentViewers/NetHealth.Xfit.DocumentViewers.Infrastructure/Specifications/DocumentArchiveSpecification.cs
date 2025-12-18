using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentArchiveSpecification : SpecificationBase<DocumentArchive>
    {
        public int? DocumentId { get; set; }
        public override IQueryable<DocumentArchive> Filter(IQueryable<DocumentArchive> query)
        {
            if (this.DocumentId.HasValue && this.DocumentId !=int.MinValue)
            {
                query = query.Where(d => d.DocumentId == this.DocumentId);
            }
            return query;
        }

    }
}
