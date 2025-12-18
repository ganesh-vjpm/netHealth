using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilityBarCodeSpecification : SpecificationBase<FacilityBarCode>
    {
        public int? FacilityId { get; set; }
    
        public override IQueryable<FacilityBarCode> Filter(IQueryable<FacilityBarCode> query)
        {
            if (FacilityId.HasValue && FacilityId != int.MinValue)
            {
                query = query.Where(d => d.FacilityId == FacilityId && d.recActive == 1);
            }
           
            return query;
        }
    }
}