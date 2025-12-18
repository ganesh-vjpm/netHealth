using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilityHeaderSpecification : SpecificationBase<FacilityHeader>
    {
        public int? FacilityHeaderId { get; set; }
              public int? FacilityId { get; set; }

        public override IQueryable<FacilityHeader> Filter(IQueryable<FacilityHeader> query)
        {
            if (FacilityId.HasValue && FacilityId != int.MinValue)
            {
                query = query.Where(d => d.FacilityID == FacilityId);
            }
            return query;
        }

    }
    public class FacilityFooterSpecification : SpecificationBase<FacilityFooter>
    {
    
        public int? FacilityFooterId { get; set; }
        public int? FacilityId { get; set; }

        public override IQueryable<FacilityFooter> Filter(IQueryable<FacilityFooter> query)
        {
            if (FacilityId.HasValue && FacilityId != int.MinValue)
            {
                query = query.Where(d => d.FacilityID == FacilityId);
            }
            return query;
        }
    }
}
