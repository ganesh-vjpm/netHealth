using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ComponentOfCareInfoSpecification :  SpecificationBase<ComponentOfCareInfo>
    {
        public int? ComponentOfCareId { get; set; }
        public int? FacilityId { get; set; }
        public override IQueryable<ComponentOfCareInfo> Filter(IQueryable<ComponentOfCareInfo> query)
        {
            if (ComponentOfCareId.HasValue && ComponentOfCareId != int.MinValue)
            {
                query = query.Where(d => d.ComponentOfCareInfoID == this.ComponentOfCareId);
            }
            if (FacilityId.HasValue && FacilityId != int.MinValue)
            {
                query = query.Where(d => d.FacilityId == this.FacilityId);
            }
            return query;
        }

      
    }
}
