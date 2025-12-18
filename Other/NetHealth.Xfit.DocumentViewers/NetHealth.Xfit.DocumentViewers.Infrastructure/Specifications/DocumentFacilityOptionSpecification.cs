using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
   public class DocumentFacilityOptionSpecification : SpecificationBase<DocumentFacilityOption>
    {
        public int FacilityId { get; set; }
        public string DocumentType { get; set; }
        public override IQueryable<DocumentFacilityOption> Filter(IQueryable<DocumentFacilityOption> query)
        {
            if (FacilityId != int.MinValue && !string.IsNullOrEmpty(DocumentType))
            {
                query = query.Where(d => d.FacilityID == FacilityId && d.DocumentType == DocumentType);
            }
            return query;
        }

    }
}
