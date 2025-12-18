using NetHealth.Data.General.Standard.Specification;
using NetHealth.DocumentEntities;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class FacilitySettingsInstanceSpecification : SpecificationBase<FacilitySettingsInstance>
    {
        public int? FacilityInstanceId { get; set; }
        public int? FacilityId { get; set; }
        public byte? Recactive { get; set; }

        public override IQueryable<FacilitySettingsInstance> Filter(IQueryable<FacilitySettingsInstance> query)
        {
            if (this.FacilityInstanceId.HasValue && this.FacilityInstanceId != int.MinValue)
                query = query.Where(f => f.FacilityInstanceID == this.FacilityInstanceId);

            if (this.FacilityId.HasValue && this.FacilityId != int.MinValue)
            {
                query = query.Where(f => f.FacilityID == this.FacilityId);
            }

            if (this.Recactive.HasValue &&this.Recactive != byte.MinValue)
            {
                query = query.Where(f => f.Recactive == this.Recactive);
            }

            return query;
        }
    }
}
