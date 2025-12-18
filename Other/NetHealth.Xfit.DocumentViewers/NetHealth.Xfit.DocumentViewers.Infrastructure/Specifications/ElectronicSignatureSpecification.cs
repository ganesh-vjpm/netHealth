using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ElectronicSignatureSpecification : SpecificationBase<ElectronicSignature>
    {
        public int? DocumentId { get; set; }
        public override IQueryable<ElectronicSignature> Filter(IQueryable<ElectronicSignature> query)
        {
            if (this.DocumentId.HasValue && this.DocumentId != int.MinValue)
                query = query.Where(e => e.DocumentID == this.DocumentId);

            return query;
        }

    }
}
