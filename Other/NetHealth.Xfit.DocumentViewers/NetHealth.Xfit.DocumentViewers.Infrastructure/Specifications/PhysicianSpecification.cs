using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class PhysicianSpecification : SpecificationBase<Physician>
    {
        public int? PhysicianId { get; set; }
        public override IQueryable<Physician> Filter(IQueryable<Physician> query)
        {
            if (this.PhysicianId.HasValue && this.PhysicianId != int.MinValue)
            {
                query = query.Where(d => d.PhysicianID == this.PhysicianId);
            }
            return query;
        }

    }
}
