using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class HomeHealthCompanySpecification : SpecificationBase<HomeHealthCompany>
    {
        public int HomeHealthCompanyId { get; set; }
        public override IQueryable<HomeHealthCompany> Filter(IQueryable<HomeHealthCompany> query)
        {
            if (this.HomeHealthCompanyId != int.MinValue)
            {
                query = query.Where(d => d.HomeHealthCompanyID == this.HomeHealthCompanyId);
            }
            return query;
        }
    }
}
