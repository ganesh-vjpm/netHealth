using NetHealth.Data.General.Standard.Specification;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class TreatmentCycleSpecification : SpecificationBase<TreatmentCycle>
    {
        public int? TreatmentCycleId { get; set; }
        public override IQueryable<TreatmentCycle> Filter(IQueryable<TreatmentCycle> query)
        {
            if (this.TreatmentCycleId.HasValue && this.TreatmentCycleId != int.MinValue)
            {
                query = query.Where(d => d.TreatmentCycleID == this.TreatmentCycleId);
            }
            return query;
        }
    }
}
