using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ReDocLegacyClinicalDocumentSpecification : SpecificationBase<ReDocLegacyClinicalDocument>
    {
        public int? ReDocLegacyClinicalId { get; set; }
        public override IQueryable<ReDocLegacyClinicalDocument> Filter(IQueryable<ReDocLegacyClinicalDocument> query)
        {
            if (this.ReDocLegacyClinicalId.HasValue && this.ReDocLegacyClinicalId != int.MinValue)
            {
                query = query.Where(d => d.ReDocLegacyClinicalId == ReDocLegacyClinicalId);
            }
            return query;
        }

    }
}
